using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    static private Pathfinder pathfinder;


    [SerializeField] Waypoint startPoint, endPoint;

    Dictionary<Vector2Int, Waypoint> grid = new Dictionary<Vector2Int, Waypoint>();
    Queue<Waypoint> queue = new Queue<Waypoint>();
    Waypoint searchPoint;
    [SerializeField] private List<Waypoint> path = new List<Waypoint> ();
    public List<Waypoint> getPath()
    {   
        return path;
    }

    Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.right,
        Vector2Int.left
    };

    bool isRunning = true;

    // Start is called before the first frame update
    void Awake()
    {
        InitPathfinder();
        LoadBlocks();
        Pathfind();
        CreatePath();
    }

    private void InitPathfinder()
    {
        if (pathfinder == null)
        {
            pathfinder = this;
        }
        else
        {
            Destroy(this);
        }
    }
    static public Pathfinder GetPathfinder()
    {
        return pathfinder;
    }

    private void CreatePath()
    {
        path.Add(endPoint);
        Waypoint previousPoint = endPoint.GetPreviousPoint();
        while (previousPoint != startPoint)
        {
            previousPoint.SetTopColor(Color.grey);
            path.Add(previousPoint);
            previousPoint = previousPoint.GetPreviousPoint();
        }
        path.Add(startPoint);
        path.Reverse();

    }

    private void Pathfind()
    {
        queue.Enqueue(startPoint);  
        while (queue.Count > 0)
        {
            searchPoint = queue.Dequeue();
            searchPoint.SetIsChecked(true);
            CheckForEnd();
            if (!isRunning)
            {
                break;
            }
            ExploreNearPoints();
        }
    }
    private void CheckForEnd()
    {
        if (searchPoint == endPoint)
        {
            isRunning = false;
        }
    }

    private void ExploreNearPoints()
    {
        foreach (Vector2Int direction in directions)
        {
            Vector2Int nearPointCord = searchPoint.GetGridPos() + direction;
            if (grid.ContainsKey(nearPointCord) && !grid[nearPointCord].GetIsCheched())
            {
                grid[nearPointCord].SetTopColor(Color.cyan);
                queue.Enqueue(grid[nearPointCord]);
                grid[nearPointCord].SetPreviousPoint(searchPoint);
            }
        }
    }

    private void LoadBlocks()
    {
        var waypoints = FindObjectsOfType<Waypoint>();
        foreach (Waypoint waypoint in waypoints)
        {
            Vector2Int gridPos = waypoint.GetGridPos();
            if (grid.ContainsKey(gridPos))
            {
                Debug.LogWarning($"повтор {waypoint}");
            }
            else
            {
                grid.Add(gridPos, waypoint);
                waypoint.SetTopColor(Color.black);
            }
        }
    }
}
