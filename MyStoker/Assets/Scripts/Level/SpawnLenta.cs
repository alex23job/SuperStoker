using System;
using System.Numerics;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

public class SpawnLenta : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private GameObject lentaPrefab;

    private int countLenta = 2;

    private void OnEnable()
    {
        EffectSignals.OnSendPos += ReceivePosSpawn;
    }

    private void OnDisable()
    {
        EffectSignals.OnSendPos -= ReceivePosSpawn;
    }

    private void ReceivePosSpawn(Vector3 vector)
    {
        Vector3 pos = vector;
        pos.x -= 6f;
        GameObject lenta = Instantiate(lentaPrefab, pos, UnityEngine.Quaternion.identity);
        LentaControl lc = lenta.GetComponent<LentaControl>();
        if (lc != null )
        {
            lc.SetParams(1f + GetDopSpeed(pos.z), levelManager.GetPiecesFuels());
            levelManager.AddMoveObject(lc);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countLenta = GameManager.Instance.currentPlayer.skils.countLenta;
        Invoke("BeginGenerate", 1f);
    }

    private void BeginGenerate()
    {
        Vector3 pos = transform.position;
        Vector3 freePos1 = transform.position;
        freePos1.x += 6f;
        Vector3 freePos2 = transform.position;
        freePos2.x += 12f;
        Vector3 freePos3 = transform.position;
        freePos3.x += 18f;
        for (int i = 0; i < countLenta; i++)
        {
            //pos.z = -1f + i;
            //ReceivePosSpawn(pos);
            freePos1.z = -1f + i;
            FreeLentaSpawn(freePos1);
            freePos2.z = -1f + i;
            FreeLentaSpawn(freePos2);
            freePos3.z = -1f + i;
            FreeLentaSpawn(freePos3);
        }
    }

    private void FreeLentaSpawn(Vector3 vector)
    {
        Vector3 pos = vector;
        pos.x -= 6f;
        GameObject lenta = Instantiate(lentaPrefab, pos, UnityEngine.Quaternion.identity);
        LentaControl lc = lenta.GetComponent<LentaControl>();
        if (lc != null)
        {
            lc.SetParams(1f + GetDopSpeed(pos.z), new GameObject[0]);
            levelManager.AddMoveObject(lc);
        }
    }

    private float GetDopSpeed(float zn)
    {
        return (int)zn * 0.2f;
    }
}
