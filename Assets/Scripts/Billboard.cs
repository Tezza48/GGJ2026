using UnityEngine;

[ExecuteAlways]
public class Billboard : MonoBehaviour
{
    public Texture2D texture;

    private Renderer r;
    private MaterialPropertyBlock mpb;

    void OnEnable()
    {
        r = GetComponent<Renderer>();
        mpb = new MaterialPropertyBlock();
    }

    void OnValidate()
    {
        Apply();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Apply()
    {
        if (!r || !texture) return;

        r.GetPropertyBlock(mpb);
        mpb.SetTexture("_MainTex", texture);
        r.SetPropertyBlock(mpb);
    }

    // Update is called once per frame
    void Update()
    {
        var cam = Camera.main;
        var toCam = transform.position - cam.transform.position;
        toCam.y = 0.0f;
        toCam.Normalize();

        transform.rotation = Quaternion.LookRotation(toCam, Vector3.up);
    }
}
