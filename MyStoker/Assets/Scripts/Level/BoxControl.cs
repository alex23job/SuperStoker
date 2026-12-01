using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class BoxControl : MonoBehaviour, IMoving
{
    [SerializeField] private int size = 4;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float distance = 0.1f;

    private LevelManager levelManager;
    private int boxID = -1;
    private int fuelID = -1;
    private int countPiece = 0;
    private Vector3[] pointsFuel = null;
    private bool isMoving = false;
    private List<Vector3> _path = new List<Vector3>();
    private Vector3 target;
    private int currentPoint = 0;
    private bool isFull = false;
    private List<FuelData> fuels = new List<FuelData>();
    private float x_pos;
    private Vector3 boxPos;

    public int CountPieces { get { return countPiece; } }
    public int FuelID { get { return fuelID; } }
    public int BoxID { get { return boxID; } }
    public Pair ID_SZ { get { return new Pair(boxID, size); } }

    public bool IsFull { get { return isFull; } }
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
                    if (isFull)
                    {
                        Vector3 delta = transform.position - boxPos;
                        if (delta.magnitude < 0.1f)
                        {
                            levelManager.ModifyFullBoxes(this, false);
                            Invoke("ClearFull", 0.2f); //  box вернулся на исходное место - можно заполнять
                        }
                        else
                        {
                            EffectSignals.RaiseDoorOpen(0.5f * size);
                            Invoke("TransmiteTails", 0.5f);
                        }
                    }
                }
            }
            else transform.position += dir * speed * Time.deltaTime;
        }
    }

    private void ClearFull()
    {
        isFull = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("FillPoints", 1.5f);
    }

    private void FillPoints()
    {
        int i;
        x_pos = transform.position.x;
        boxPos = transform.position;
        Vector3 nullPoint = Vector3.zero;
        nullPoint.x -= 0.5f;
        nullPoint.y -= 0.5f;
        nullPoint.z += 0.4f;
        if (size == 6) nullPoint.x -= 0.5f;

        pointsFuel = new Vector3[size];
        switch(size)
        {
            case 4:
                for (i = 0; i < size; i++)
                {
                    pointsFuel[i] = new Vector3(nullPoint.x + i % 2, nullPoint.y + i / 2, nullPoint.z);
                    //print($"4x i={i} point={pointsFuel[i]}");
                }
                break;
            case 6:
                for (i = 0; i < size; i++)
                {
                    pointsFuel[i] = new Vector3(nullPoint.x + i % 3, nullPoint.y + i / 3, nullPoint.z);
                    //print($"6x i={i} point={pointsFuel[i]}");
                }
                break;
        }
    }

    public void SetLevelManager(LevelManager lm)
    {
        levelManager = lm;
    }

    public void SetFuelID(int id)
    {
        fuelID = id;
    }

    public void SetID(int id)
    {
        boxID = id;
    }

    public void SetParams(Vector3[] path)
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

    public void AddPiece(FuelData fd)
    {
        if (fuelID == -1)
        {
            fuelID = fd.ID;            
        }
        fuels.Add(fd);
        //countPiece++;
        fd.gameObject.transform.parent = transform;
        if (countPiece == size)
        {   //  контейнер заполнен
            levelManager.ModifyFullBoxes(this);
        }
    }

    public void StartMoving(float delay = 0.8f)
    {
        Invoke("BeginTransmiteBox", delay);
    }

    private void BeginTransmiteBox()
    {
        isFull = true;
        Vector3 pos = transform.position;
        SetParams(new Vector3[] { new Vector3(pos.x, levelManager.KotelLoadPoint.y, pos.z), levelManager.KotelLoadPoint });
    }

    public Vector3 GetEndPoint()
    {
        //print($"GetEndPoint boxID={boxID} countPiece={countPiece}  fuelID={fuelID}    point={pointsFuel[countPiece] + transform.position}");
        if (countPiece < size && isFull == false)
        {
            Vector3 point = pointsFuel[countPiece] + transform.position;
            countPiece++;
            return point;
        }
        else return Vector3.zero;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fuel") && isFull == false)
        {
            EffectSignals.RaisePlaySound(1);
            FuelData fd = other.gameObject.GetComponent<FuelData>();
            if (fd.gameObject.transform.parent == transform || fd.InKotel) return;
            //print($"Box => {name} id={boxID}     fuel => {other.name}    count={countPiece}");
            AddPiece(fd);
        }
    }

    private void TransmiteTails()
    {
        Vector3 tail_target = levelManager.KotelPoint;
        for (int i = fuels.Count; i > 0; i--)
        {
            if (fuels[i - 1] != null)
            {
                fuels[i - 1].SetToKotel();
                fuels[i - 1].SetPath(new Vector3[] { tail_target });
                fuels[i - 1].gameObject.transform.parent = null;
                fuels.RemoveAt(i - 1);
            }
            new WaitForSeconds(0.25f);
        }
        EffectSignals.RaisePlaySound(2);

        countPiece = 0;
        //isFull = false;
        fuelID = -1;
        Vector3 pos = transform.position;
        SetParams(new Vector3[] { new Vector3(x_pos, pos.y, pos.z), boxPos });
    }

}
