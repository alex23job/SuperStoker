using System.Collections.Generic;
using UnityEngine;

public class LentaControl : MonoBehaviour, IMoving
{
    private float _speed = 1f;
    private List<GameObject> _tails = new List<GameObject>();
    bool isDead = false;
    bool isSpawn = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetParams(float speed, GameObject[] tails)
    {
        _speed = speed;
        Vector3 pos = new Vector3(0, 1f, 0);
        pos.z = 0.2f;
        if (tails.Length > 0)
        {
            for (int i = 0; i < 6; i++)
            {
                pos.x = -2.5f + i;
                tails[i].transform.parent = transform;
                tails[i].transform.localPosition = pos;
                _tails.Add(tails[i]);
            }
        }
    }

    public void RemoveTail(GameObject tail)
    {
        _tails.Remove(tail);
    }

    public void Move()
    {
        transform.position += Vector3.right * _speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DeadTrigger") && isDead == false)
        {
            isDead = true;
            for (int i = _tails.Count; i > 0; i--)
            {
                FuelData fd = _tails[i - 1].GetComponent<FuelData>();
                if (fd != null) { EffectSignals.RaiseSendMovObject(fd); }
                BonusControl bc = _tails[i - 1].GetComponent<BonusControl>();
                if (bc != null) { EffectSignals.RaiseSendMovObject(bc); }
                Destroy(_tails[i - 1]);
            }
            EffectSignals.RaiseSendMovObject(this);
            Destroy(gameObject);
        }
        if (other.CompareTag("SpawnTrigger") && isSpawn == false)
        {
            isSpawn = true;
            EffectSignals.RaiseSendPos(transform.position);
        }
    }
}
