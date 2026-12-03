using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class EndScreenBaby : MonoBehaviour
{
    private static EndScreenBaby instance;
    [HideInInspector] public static EndScreenBaby Instance { get => instance; }

    [SerializeField] private float tubeTargetSpeed = 60;
    [SerializeField] private float maxAcce = 20;
    [SerializeField] private float volcanoOutputSpeed = 60;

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
    }

    private IEnumerator TimerTempo()
    {
        yield return new WaitForSecondsRealtime(2);
        TPGameObjAuVolcan();
    }

    int splineindex = 0;
    private void PlayerSplineSequence()
    {
        //var pts = mySpline.Spline.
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
}
