using System.Collections.Generic;
using UnityEngine;

public class Highlightable : MonoBehaviour
{
    [Header("Outline Look")]
    [SerializeField] private Material outlineMaterial;   // M_Outline (uses Custom/Outline)

    [Tooltip("Soft gold. The A (alpha) value controls how faint it is.")]
    [SerializeField] private Color outlineColor = new Color(1f, 0.9f, 0.6f, 0.5f);

    [Tooltip("How far the outline sticks out. Smaller = thinner line.")]
    [Range(0.001f, 0.03f)]
    [SerializeField] private float thickness = 0.008f;

    [Header("When to Show")]
    [Tooltip("The outline only appears when the player is within this many meters.")]
    [Range(0.5f, 5f)]
    [SerializeField] private float nearDistance = 1.5f;

    [Tooltip("ON = shows just from being close. OFF = you must also aim at it.")]
    [SerializeField] private bool showWhenNear = true;

    [Tooltip("Shows when the crosshair is on the item (still limited by Near Distance).")]
    [SerializeField] private bool showWhenLookedAt = true;

    private readonly List<MeshRenderer> ghosts = new List<MeshRenderer>();
    private Material mat;
    private Transform player;
    private bool lookedAt;
    private bool visible;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        else if (Camera.main != null) player = Camera.main.transform;

        if (outlineMaterial == null)
        {
            Debug.LogWarning($"[Highlightable] No outline material on {name}");
            enabled = false;
            return;
        }

        mat = new Material(outlineMaterial);   // own copy so items don't share settings
        mat.SetColor("_Color", outlineColor);
        mat.SetFloat("_Thickness", thickness);

        BuildOutlines();
    }

    private void BuildOutlines()
    {
        foreach (MeshRenderer r in GetComponentsInChildren<MeshRenderer>())
        {
            MeshFilter src = r.GetComponent<MeshFilter>();
            if (src == null || src.sharedMesh == null) continue;

            GameObject ghost = new GameObject(r.name + "_Outline");
            ghost.transform.SetParent(r.transform, false);
            ghost.AddComponent<MeshFilter>().sharedMesh = src.sharedMesh;

            MeshRenderer mr = ghost.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.enabled = false;

            ghosts.Add(mr);
        }
    }

    private void Update()
    {
        bool show = false;

        if (player != null && Vector3.Distance(player.position, transform.position) <= nearDistance)
        {
            show = showWhenNear || (showWhenLookedAt && lookedAt);
        }

        if (show != visible)
        {
            visible = show;
            foreach (MeshRenderer g in ghosts) g.enabled = show;
        }
    }

    // Called by PlayerInteractor when the crosshair lands on / leaves this item
    public void SetLookedAt(bool value) => lookedAt = value;
}