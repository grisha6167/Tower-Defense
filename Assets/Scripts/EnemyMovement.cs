using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    Pathfinder _pathfinder;
    // Start is called before the first frame update

    void Start()
    {
        _pathfinder = Pathfinder.GetPathfinder();
        StartCoroutine(Walk());
    }

    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator Walk()
    {
        for (int i = 0; i < _pathfinder.getPath().Count; i++)
        {
            transform.position = _pathfinder.getPath()[i].transform.position;

            yield return new WaitForSeconds(1f);
        }
    }
}
