using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    int _gridSize = Constants.getGridSize();
    private bool _isChecked = false;
    Waypoint _previousPoint;

    public Boolean GetIsCheched()
    {
        return _isChecked;
    }
    public void SetIsChecked(bool value)
    {
        _isChecked = value;
    }

    public Waypoint GetPreviousPoint()
    {
        return _previousPoint;
    }
    public void SetPreviousPoint(Waypoint previousPoint)
    {
        _previousPoint = previousPoint;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }


    public Vector2Int GetGridPos()
    {
        return new Vector2Int(
            Mathf.FloorToInt(transform.position.x / _gridSize),
            Mathf.FloorToInt(transform.position.z / _gridSize)
            );
    }

    // Update is called once per frame
    public void SetTopColor(Color color)
    {

        Transform[] childArray = GetComponentsInChildren<Transform>();
        Transform highestChild = childArray[0];
        foreach (Transform child in childArray)
        {
            if (child.position.y > highestChild.position.y)
            {
                highestChild = child;
            }
        }
        MeshRenderer topMeshRenderer = highestChild.GetComponent<MeshRenderer>();


        //MeshRenderer topMeshRenderer = this.transform.GetChild(0).GetComponent<MeshRenderer>();
        //topMeshRenderer.material.color = color;
    }
}
        