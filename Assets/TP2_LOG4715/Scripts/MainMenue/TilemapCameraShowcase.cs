using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class TilemapCameraShowcase : MonoBehaviour
{
    [Header("Tilemap Sources (Inside Grid)")]
    [Tooltip("Drag your Lasers, Lava, Wall, and Background Deco - Far tilemaps here.")]
    [SerializeField] private List<Tilemap> targetTilemaps = new List<Tilemap>();

    [Tooltip("Optional: weight layers differently (matches targetTilemaps index). Default = 1.")]
    [SerializeField] private List<float> layerWeights = new List<float>();

    [Header("Timing (Seconds)")]
    [SerializeField] private float fadeInDuration = 1.25f;
    [SerializeField] private float holdDriftDuration = 3.0f;
    [SerializeField] private float fadeOutDuration = 1.25f;

    [Header("Pan / Translation Settings")]
    [SerializeField] private float panSpeed = 1.2f;
    [SerializeField] private float cameraZ = -20f;

    [Tooltip("Optional: keep picked points inside a world-space bounds box (e.g., playable/visible map area).")]
    [SerializeField] private bool useWorldBounds = false;
    [SerializeField] private Rect worldBounds = new Rect(-30f, -20f, 60f, 40f);

    [Header("Optional Fade Overlay")]
    [Tooltip("Full-screen UI Image (black) with alpha 0..1. If left null, a runtime overlay is created.")]
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private int sortingOrder = 9;

    private readonly List<Vector3> _cachedWorldPoints = new List<Vector3>();
    private Coroutine _loopRoutine;

    private void Awake()
    {
        if (fadeOverlay == null)
        {
            CreateRuntimeFadeOverlay();
        }
        SetOverlayAlpha(1f);
    }

    private void OnEnable()
    {
        RebuildTilePointCache();
        _loopRoutine = StartCoroutine(ShowcaseLoop());
    }

    private void OnDisable()
    {
        if (_loopRoutine != null)
        {
            StopCoroutine(_loopRoutine);
            _loopRoutine = null;
        }
    }

    /// <summary>
    /// Collects the world-space center of every non-empty tile across the assigned tilemaps.
    /// Call this at runtime if your tilemaps change dynamically.
    /// </summary>
    public void RebuildTilePointCache()
    {
        _cachedWorldPoints.Clear();

        for (int i = 0; i < targetTilemaps.Count; i++)
        {
            Tilemap map = targetTilemaps[i];
            if (map == null) continue;

            float weight = (i < layerWeights.Count && layerWeights[i] > 0f) ? layerWeights[i] : 1f;
            int copies = Mathf.Max(1, Mathf.RoundToInt(weight));

            BoundsInt cellBounds = map.cellBounds;
            foreach (Vector3Int cellPos in cellBounds.allPositionsWithin)
            {
                if (!map.HasTile(cellPos)) continue;

                Vector3 worldPos = map.GetCellCenterWorld(cellPos);
                worldPos.z = cameraZ;

                if (useWorldBounds && !worldBounds.Contains(new Vector2(worldPos.x, worldPos.y)))
                    continue;

                for (int c = 0; c < copies; c++)
                {
                    _cachedWorldPoints.Add(worldPos);
                }
            }
        }
    }

    private IEnumerator ShowcaseLoop()
    {
        if (_cachedWorldPoints.Count == 0)
        {
            RebuildTilePointCache();
        }

        while (true)
        {
            Vector3 startPos = PickNextPoint();
            Vector2 driftDir = Random.insideUnitCircle.normalized;
            if (driftDir.sqrMagnitude < 0.01f)
                driftDir = Vector2.right;

            transform.position = new Vector3(startPos.x, startPos.y, cameraZ);

            // 1. Fade in while translating
            yield return StartCoroutine(FadeAndPan(1f, 0f, fadeInDuration, driftDir));

            // 2. Maintain translation while visible
            yield return StartCoroutine(PanOnly(holdDriftDuration, driftDir));

            // 3. Fade out while continuing translation
            yield return StartCoroutine(FadeAndPan(0f, 1f, fadeOutDuration, driftDir));
        }
    }

    private Vector3 PickNextPoint()
    {
        if (_cachedWorldPoints.Count > 0)
        {
            int idx = Random.Range(0, _cachedWorldPoints.Count);
            return _cachedWorldPoints[idx];
        }

        // Fallback if no tiles are found
        if (useWorldBounds)
        {
            return new Vector3(
                Random.Range(worldBounds.xMin, worldBounds.xMax),
                Random.Range(worldBounds.yMin, worldBounds.yMax),
                cameraZ
            );
        }

        return new Vector3(transform.position.x, transform.position.y, cameraZ);
    }

    private IEnumerator FadeAndPan(float fromAlpha, float toAlpha, float duration, Vector2 direction)
    {
        if (duration <= 0f)
        {
            SetOverlayAlpha(toAlpha);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            SetOverlayAlpha(Mathf.Lerp(fromAlpha, toAlpha, t));
            TranslateCamera(direction);

            yield return null;
        }

        SetOverlayAlpha(toAlpha);
    }

    private IEnumerator PanOnly(float duration, Vector2 direction)
    {
        if (duration <= 0f) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            TranslateCamera(direction);
            yield return null;
        }
    }

    private void TranslateCamera(Vector2 direction)
    {
        Vector3 delta = new Vector3(direction.x, direction.y, 0f) * (panSpeed * Time.deltaTime);
        transform.position += delta;
    }

    private void SetOverlayAlpha(float alpha)
    {
        if (fadeOverlay == null) return;
        Color c = fadeOverlay.color;
        c.a = Mathf.Clamp01(alpha);
        fadeOverlay.color = c;
    }

    private void CreateRuntimeFadeOverlay()
    {
        GameObject canvasObj = new GameObject("ShowcaseFadeCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject imgObj = new GameObject("FadeImage");
        imgObj.transform.SetParent(canvasObj.transform, false);

        fadeOverlay = imgObj.AddComponent<Image>();
        fadeOverlay.color = Color.black;
        fadeOverlay.raycastTarget = false;

        RectTransform rt = fadeOverlay.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private void OnDrawGizmosSelected()
    {
        if (!useWorldBounds) return;
        Gizmos.color = Color.cyan;
        Vector3 center = new Vector3(worldBounds.center.x, worldBounds.center.y, 0f);
        Vector3 size = new Vector3(worldBounds.size.x, worldBounds.size.y, 1f);
        Gizmos.DrawWireCube(center, size);
    }
}
