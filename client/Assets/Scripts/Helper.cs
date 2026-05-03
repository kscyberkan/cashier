using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class Helper
{
    public static string PathCombine(params string[] paths)
    {
        return Path.Combine(paths).Replace("\\", "/");
    }

    private static Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
    public static Sprite Base64ToSprite(this string str)
    {
        if (cache.ContainsKey(str))
        {
            return cache[str];
        }

        byte[] imageBytes = Convert.FromBase64String(str);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(imageBytes);
        return Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100.0f);
    }
}
