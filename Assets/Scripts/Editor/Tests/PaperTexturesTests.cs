using NUnit.Framework;
using UnityEngine;

public class PaperTexturesTests
{
    [Test]
    public void Ghost_MirrorsAndFades()
    {
        var src = new Texture2D(4, 1, TextureFormat.RGBA32, false);
        src.SetPixels(new[] { Color.black, Color.white, Color.white, Color.white });
        src.Apply(false, true);   // okunmaz: Ghost yine de çalışmalı
        var g = PaperTextures.Ghost(src, Color.white, 0.5f, 512);
        Assert.AreEqual(4, g.width);
        Assert.AreEqual(0.5f, g.GetPixel(3, 0).r, 0.05f);   // siyah piksel sağa aynalandı, yarı solgun
        Assert.AreEqual(1f, g.GetPixel(0, 0).r, 0.05f);
    }

    [Test]
    public void Ghost_KeepsTornEdgesTransparent()
    {
        var src = new Texture2D(2, 1, TextureFormat.RGBA32, false);
        src.SetPixels(new[] { new Color(1f, 1f, 1f, 0f), Color.white });
        src.Apply(false, true);
        var g = PaperTextures.Ghost(src, Color.white, 0.1f, 512);
        Assert.AreEqual(0f, g.GetPixel(1, 0).a, 0.05f);   // saydam piksel aynalanıp sağa geçti
        Assert.AreEqual(1f, g.GetPixel(0, 0).a, 0.05f);
    }

    [Test]
    public void Ghost_DownscalesLargeTextures()
    {
        var src = new Texture2D(1024, 512);
        var g = PaperTextures.Ghost(src, Color.white, 0.1f, 512);
        Assert.AreEqual(512, g.width);
        Assert.AreEqual(256, g.height);
    }
}
