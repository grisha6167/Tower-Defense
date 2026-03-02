using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[ExecuteInEditMode]

public class CubeEditor : MonoBehaviour
{
    TextMesh text;
    Vector2Int gridPos;

    void Awake() { }

    void Update()
    {
        SnapToGrid();
        UpdateLable();

    }

    private void SnapToGrid()
    {
        gridPos = new Vector2Int(
            Mathf.FloorToInt(transform.position.x / Constants.getGridSize()),
            Mathf.FloorToInt(transform.position.z / Constants.getGridSize())
        );
        int gridSize = Constants.getGridSize();
        transform.position = new Vector3(gridPos.x * gridSize, 0f, gridPos.y * gridSize);
    }

    private void UpdateLable()
    {
        text = GetComponentInChildren<TextMesh>();
        if (text != null)
        {
            string labelName = $"{(gridPos.x)},{(gridPos.y)}";
            text.text = labelName;
            gameObject.name = labelName;
        }
    }
}
