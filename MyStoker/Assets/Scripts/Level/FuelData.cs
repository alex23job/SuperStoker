using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class FuelData : MonoBehaviour, IMoving
{
    [SerializeField] private int id;
    [SerializeField] private float timeFire;
    [SerializeField] private float timeIgnition;
    [SerializeField] private float multGradus = 1f;
    [SerializeField] private float coolCoef = 1f;

    [SerializeField] private float speed = 5f;
    [SerializeField] private float distance = 0.1f;

    private bool isMoving = false;
    private bool inKotel = false;
    private List<Vector3> _path = new List<Vector3>();
    private Vector3 target;
    private int currentPoint = 0;

    public int ID { get { return id; } }
    public float TimeFire { get { return timeFire; } }
    public float TimeIgnition { get { return timeIgnition; } }
    public float CoolCoef { get { return coolCoef; } }
    public float MultGradus { get { return multGradus; } }
    public bool InKotel { get { return inKotel; } }

    public void Move()
    {
        if (isMoving)
        {
            Vector3 dir = target - transform.position;
            dir.y = 0;
            if (dir.magnitude < distance)
            {
                transform.position = target;
                currentPoint++;
                if (currentPoint < _path.Count) target = _path[currentPoint];
                else
                {   //  маршрут завершён
                    isMoving = false;
                }
            }
            else transform.position += dir * speed * Time.deltaTime;
        }
    }

    public void SetPath(Vector3[] path)
    {
        _path.Clear();
        for (int i = 0; i < path.Length; i++)
        {
            _path.Add(path[i]);
        }
        target = _path[0];
        currentPoint = 0;
        isMoving = true;
    }

    public void SetToKotel()
    {
        inKotel = true;
    }
}
