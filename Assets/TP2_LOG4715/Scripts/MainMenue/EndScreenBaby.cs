using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;
using PrimeTween;

public class EndScreenBaby : MonoBehaviour
{
    private static EndScreenBaby instance;
    [HideInInspector] public static EndScreenBaby Instance { get => instance; }

    [SerializeField] private GameObject endGameUi;

    [SerializeField] private float tubeTargetSpeed = 60;
    [SerializeField] private float maxAcce = 20;

    private GameObject controlledGB;
    private Rigidbody2D rg2d;
    private PlatformerCharacter2D pc2d;

    private SplineContainer mySpline;
    private Action sequence;
    void Awake()
    {
        sequence = null;
        if (instance == null)
        {
            instance = this;
            ZoneTriggerEnd.EndTrigger += HandleEndTrigger;
        }
        else
        {
            Destroy(this);
            return;
        }
        mySpline = this.gameObject.GetComponentInChildren<SplineContainer>();
        if (mySpline == null)
        {
            Debug.LogError($"Could not found {typeof(SplineContainer)} in this gameobject: {this.gameObject.name}.");
            return;
        }
    }
    private void OnDestroy()
    {
        ZoneTriggerEnd.EndTrigger -= HandleEndTrigger;
    }

    private void HandleEndTrigger(GameObject obj)
    {
        //
        //1. prends control des input (desactive)
        //2. Fade in black screen.
        //3. une fois fade in, on téléporte le joeur à spline. Puis on fait un fade out.
        //4. Le joeur suis la spline (script).
        //5. Une fois J atteind fin spline, on fait apparaitre les robot avec un scale up sauve 1 a 1.
        //   et les faire tourné autour du joeur également séparé.
        //6. Fait apparaitre le score, avec bouton mainmenu ou retry et quit.
        //7. $$$
        if (obj == null)
        {
            return;
        }
        if (obj.gameObject.CompareTag("Player"))
        {
            controlledGB = obj;
        }
        else
        {
            return;
        }

        var rg2d = controlledGB.GetComponent<Rigidbody2D>();
        var pc2d = controlledGB.GetComponent<PlatformerCharacter2D>();
        if (rg2d == null || pc2d == null)
        {
            return;
        }
        float vy = rg2d.linearVelocityY;
        rg2d.simulated = false;
        pc2d.Disable();
        TubeSequenceSetup();
    }
    // Update is called once per frame
    void Update()
    {
        if (sequence != null)
        {
            sequence?.Invoke();
        }
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            if (sequence != null)
            {
                sequence = null;
            }
            SetupRobotSequence();
        }
    }

    private void TubeSequenceSetup()
    {
        if (controlledGB == null)
        {
            return;
        }
        rg2d = controlledGB.GetComponent<Rigidbody2D>();
        pc2d = controlledGB.GetComponent<PlatformerCharacter2D>();
        if (rg2d == null || pc2d == null)
        {
            return;
        }
        tubeVy = rg2d.linearVelocityY;
        rg2d.simulated = false;
        pc2d.Disable();
        sequence = TubeSequence;
        //UIFader.
        //Susbcribe quadn fini de fader.
        StartCoroutine(TimerTempo());
    }

    float tubeVy;
    private void TubeSequence()
    {
        var idealAcc = (tubeTargetSpeed - tubeVy) / Time.deltaTime;
        if (Mathf.Abs(idealAcc) > maxAcce)
        {
            idealAcc = Mathf.Sign(idealAcc) * maxAcce;
        }
        tubeVy += (idealAcc * Time.deltaTime);
        Vector3 pos = controlledGB.transform.position;
        pos.y += (tubeVy * Time.deltaTime);
        controlledGB.transform.position = pos;
    }


    [SerializeField] Transform volcanTransform;
    private void TPGameObjAuVolcan()
    {
        sequence = null;
        controlledGB.transform.position = volcanTransform.transform.position;
        PlayerSplineSetupSequence();
    }

    private IEnumerator TimerTempo()
    {
        yield return new WaitForSecondsRealtime(0.1f);//2);
        TPGameObjAuVolcan();
    }

    float progress = 0f;
    [SerializeField] private float splineMaxSpeed = 0.7f;
    [SerializeField] private float startZoomOutPos = -20f;
    [SerializeField] private float endZoomOutPos = -100f;
    [SerializeField] private float maxScale = 7f;
    Camera mainCam;
    private void PlayerSplineSetupSequence()
    {
        progress = 0;
        mainCam = Camera.main;
        var posCam = mainCam.gameObject.transform.position;
        posCam.z = startZoomOutPos;
        mainCam.gameObject.transform.position = posCam;
        sequence = PlayerSplineSequence;
    }
    private void PlayerSplineSequence()
    {
        float idealVel = Mathf.Lerp(splineMaxSpeed, 0, progress);
        progress += (idealVel * Time.deltaTime);
        progress = Mathf.Clamp01(progress);
        controlledGB.transform.position = mySpline.EvaluatePosition(progress);
        var scale = Mathf.Lerp(1f, maxScale, progress);
        float ratio = scale / controlledGB.transform.localScale.x;
        controlledGB.transform.localScale *= ratio;
        var posCam = mainCam.gameObject.transform.position;
        posCam.z = Mathf.Lerp(startZoomOutPos, endZoomOutPos, progress);
        mainCam.gameObject.transform.position = posCam;

        if (progress > 0.96f)
        {
            sequence = null;
            SetupRobotSequence();
        }
    }

    float angleRepartition = 360;
    [SerializeField] private int nbRobotCollecte = 2;
    [SerializeField] float r = 20;
    [SerializeField] GameObject robotprefab;
    List<GameObject> mesRobots;
    private void SetupRobotSequence()
    {
        if (mesRobots != null)
        {
            for (int i = 0; i < mesRobots.Count; i++)
            {
                if (mesRobots[i] != null)
                {
                    Destroy(mesRobots[i]);
                }
            }
            mesRobots.Clear();
        }
        else
        {
            mesRobots = new List<GameObject>();
        }
        var rbrh = controlledGB.GetComponent<RobotRescueHandler>();
        if (rbrh == null)
        {
            indexRb = 0;
            sequence = RobotSequence;
            return;
        }
        angleRepartition = 360;
        //nbRobotCollecte = rbrh.RescueAmount;
        if (nbRobotCollecte > 0)
        {
            angleRepartition /= nbRobotCollecte;
            for (int i = 0; i < nbRobotCollecte; i++)
            {
                float angle = Mathf.Deg2Rad * (angleRepartition * i);
                Vector3 spawnPoint = new Vector3(r * Mathf.Cos(angle), r * Mathf.Sin(angle), 0f);
                spawnPoint += controlledGB.transform.position;
                var gb = Instantiate(robotprefab, spawnPoint, Quaternion.identity);
                mesRobots.Add(gb);
                var scale = maxScale;
                float ratio = scale / gb.transform.localScale.z;
                gb.transform.localScale *= ratio;
                gb.SetActive(false);
            }
        }
        indexRb = 0;
        dtAccumulation = 1;
        endGameUi.SetActive(false);
        sequence = RobotSequence;
    }
    [SerializeField] float angularSpeedDeg = 10f;
    private int indexRb = 0;
    private float dtAccumulation = 1;
    [SerializeField] TweenSettings<float> t;
    [SerializeField] ShakeSettings ui;
    private void RobotSequence()
    {
        float angulaAngle = angularSpeedDeg * Mathf.Deg2Rad * Time.deltaTime;
        float cos = Mathf.Cos(angulaAngle);
        float sin = Mathf.Sin(angulaAngle);
        for (int i = 0; i < mesRobots.Count; i++)
        {
            Vector3 pts = mesRobots[i].transform.position - controlledGB.transform.position;
            float x = pts.x * cos - pts.y * sin;
            float y = pts.x * sin + pts.y * cos;
            pts = new Vector3(x, y, pts.z);
            pts += controlledGB.transform.position;
            mesRobots[i].transform.position = pts;
        }

        dtAccumulation += Time.deltaTime;
        if (indexRb >= mesRobots.Count)
        {
            if (dtAccumulation > 2)
            {
                endGameUi.SetActive(true);
                Tween.PunchScale(endGameUi.transform, ui);
            }
            if (endGameUi.activeSelf)
                dtAccumulation = float.MinValue;
            return;
        }
        if (dtAccumulation >= 1)
        {
            mesRobots[indexRb].SetActive(true);
            Tween.Custom<Transform>(mesRobots[indexRb].transform, t, this.CustumScale);
            dtAccumulation = 0;
            indexRb++;
        }
    }

    private void CustumScale(Transform tra, float scale)
    {
        float ratio = scale / tra.localScale.z;
        tra.localScale *= ratio;
    }
}
