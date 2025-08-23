using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LayoutGeneratorRoom : MonoBehaviour
{
    [SerializeField] int width = 64;
    [SerializeField] int height = 64;

    [SerializeField] int roomWidthMin = 3;
    [SerializeField] int roomWidthMax = 5;
    [SerializeField] int roomHeightMin = 3;
    [SerializeField] int roomHeightMax = 5;

    [SerializeField] GameObject levelLayoutDisplay;

    System.Random random;

    [ContextMenu("Generate Level Layout")]
    public void GenerateLevel()
    {
        random = new System.Random();
        RectInt roomRect = GetStartRoomRect();
        Debug.Log(roomRect);
        DrawLayout(roomRect);

    }

    RectInt GetStartRoomRect()
    {
        int roomWidth = random.Next(roomWidthMin, roomWidthMax);
        int availbleWidthX = width / 2 - roomWidth;
        int randomX = random.Next(0, availbleWidthX);
        int roomX = randomX + (width / 4);

        int roomHeight = random.Next(roomHeightMin, roomHeightMax);
        int availableHeightY = height / 2 - roomHeight;
        int randomY = random.Next(0, availableHeightY);
        int roomY = randomY + (height / 4);

        return new RectInt(roomX, roomY, roomWidth, roomHeight);
    }

    void DrawLayout(RectInt roomCandidateRect = new RectInt())
    {
        Renderer renderer = levelLayoutDisplay.GetComponent<Renderer>();

        Texture2D layoutTexture = (Texture2D)renderer.sharedMaterial.mainTexture;

        layoutTexture.Reinitialize(width, height);
        levelLayoutDisplay.transform.localScale = new Vector3(width, height, 1);
        layoutTexture.FillWithColor(Color.black);
        layoutTexture.DrawRectangle(roomCandidateRect, Color.blue);
        layoutTexture.SaveAsset();
    }
}
