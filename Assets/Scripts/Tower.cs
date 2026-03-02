using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] Transform towerTop;

    [SerializeField] Transform targetEnemy;

    private void Update()
    {
        towerTop.LookAt(targetEnemy); 
    }
}
