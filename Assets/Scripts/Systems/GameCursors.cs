using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameCursors : MonoBehaviour
{
    [System.Serializable]
    public class TheCursor
    {
        public string tag;
        public Texture2D cursorTexture;
    }

    public List<TheCursor> cursorList = new List<TheCursor>();

    void Start()
    {
        setCursorTexture(cursorList[0].cursorTexture);
    }

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 1000))
        {

            for (int i = 0; i < cursorList.Count; i++)
            {
                if (hit.collider.tag == cursorList[i].tag)
                {
                    setCursorTexture(cursorList[i].cursorTexture);
                    return;
                }                
            }
        }
        setCursorTexture(cursorList[0].cursorTexture);
    }
    
    void setCursorTexture(Texture2D tex)
    {
        int targetSize = Mathf.RoundToInt(32 * (Screen.dpi / 96f));
        targetSize = Mathf.Clamp(targetSize, 24, 64);

        Texture2D scaled = scaleCursor(tex, targetSize);

        Vector2 hotspot = new Vector2(scaled.width / 2, scaled.height / 2);
        Cursor.SetCursor(scaled, hotspot, CursorMode.Auto);
    }

    Texture2D scaleCursor(Texture2D source, int targetSize)
    {
        RenderTexture rt = RenderTexture.GetTemporary(targetSize, targetSize);
        Graphics.Blit(source, rt);

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;

        Texture2D newTex = new Texture2D(targetSize, targetSize, TextureFormat.RGBA32, false);
        newTex.ReadPixels(new Rect(0, 0, targetSize, targetSize), 0, 0);
        newTex.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);

        return newTex;
    }


}
