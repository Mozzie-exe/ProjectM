using UnityEngine;

// Okuma ekranındaki 3B kağıt: bölmeli, iki yüzlü ağ. Katlar ve esneme PaperFoldMath.Deform ile uygulanır.
// Ön yüz ön resmi, arka yüz arka resmi (ya da ön resmin soluk izini) gösterir.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PaperSheet : MonoBehaviour
{
    const int SegX = 12, SegPerStrip = 6;

    Mesh mesh;
    Vector2[] uvs;          // ön yüz uv'leri (arka yüz aynı noktalar, aynalı doku)
    Vector3[] verts;
    float width, height;
    int folds;
    Material frontMat, backMat;

    public void Build(Texture front, Texture back, float width, float height, PaperStyle style)
    {
        this.width = width;
        this.height = height;
        folds = style != null ? Mathf.Clamp(style.folds, 0, 3) : 1;

        int segY = (folds + 1) * SegPerStrip;   // kat çizgileri satırlara denk gelir
        int cols = SegX + 1, rows = segY + 1, count = cols * rows;
        uvs = new Vector2[count * 2];
        var tex = new Vector2[count * 2];
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                int i = y * cols + x;
                var uv = new Vector2((float)x / SegX, (float)y / segY);
                uvs[i] = uv;
                uvs[count + i] = uv;
                tex[i] = uv;
                tex[count + i] = new Vector2(1f - uv.x, uv.y);   // arka yüz: döndürünce düz okunur
            }

        var front3 = new int[SegX * segY * 6];
        var back3 = new int[SegX * segY * 6];
        int t = 0;
        for (int y = 0; y < segY; y++)
            for (int x = 0; x < SegX; x++)
            {
                int a = y * cols + x, b = a + 1, c = a + cols, d = c + 1;
                // ön yüz −z'ye (kameraya) bakar
                front3[t] = a; front3[t + 1] = c; front3[t + 2] = b;
                front3[t + 3] = b; front3[t + 4] = c; front3[t + 5] = d;
                back3[t] = count + a; back3[t + 1] = count + b; back3[t + 2] = count + c;
                back3[t + 3] = count + b; back3[t + 4] = count + d; back3[t + 5] = count + c;
                t += 6;
            }

        if (mesh == null)
        {
            mesh = new Mesh { name = "PaperSheet" };
            mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }
        mesh.Clear();
        verts = new Vector3[count * 2];
        mesh.vertices = verts;
        mesh.uv = tex;
        mesh.subMeshCount = 2;
        mesh.SetTriangles(front3, 0);
        mesh.SetTriangles(back3, 1);

        if (frontMat == null) frontMat = MakeMaterial();
        if (backMat == null) backMat = MakeMaterial();
        frontMat.SetTexture("_BaseMap", front);
        backMat.SetTexture("_BaseMap", back);
        GetComponent<MeshRenderer>().sharedMaterials = new[] { frontMat, backMat };

        Pose(new float[folds], 0f);
    }

    public void Pose(float[] hinges, float bend)
    {
        if (mesh == null) return;
        for (int i = 0; i < uvs.Length; i++)
            verts[i] = PaperFoldMath.Deform(uvs[i], hinges, width, height, bend);
        mesh.vertices = verts;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    // Resources/ReadablePaper: URP Lit, alpha clip açık (yırtık kenarlı resimler saydam kalsın). Asset olarak
    // durduğu için alpha clip varyantı build'e girer.
    static Material MakeMaterial()
    {
        var src = Resources.Load<Material>("ReadablePaper");
        if (src != null) return new Material(src);
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetFloat("_Smoothness", 0.1f);
        m.SetColor("_BaseColor", Color.white);
        return m;
    }

    void OnDestroy()
    {
        if (mesh) Destroy(mesh);
        if (frontMat) Destroy(frontMat);
        if (backMat) Destroy(backMat);
    }
}
