using System.Collections.Generic;
using UnityEngine;

public class KotelControl : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;

    [SerializeField] private ParticleSystem ps_Par;
    [SerializeField] private HingeJoint hinge;

    [SerializeField] private PlaySounds _playWater;
    [SerializeField] private PlaySounds _playFire;

    private int fireTime = 0;
    private int waterTemp = 30;

    private float timer = 1f;
    private List<FireTail> tails = new List<FireTail>();
    private float cool = 0;
    private float coolCoef = 1f;

    private int count100gradus = 0;

    private bool isFire = false;
    private bool isWater = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SendFireTime();
        SendWaterTemp();
        ps_Par.Stop();
        hinge.useMotor = false;

        Invoke("SetPlaySounds", 0.5f);
    }

    private void SetPlaySounds()
    {
        if (_playWater != null)
        {
            _playWater.SetVolume(GameManager.Instance.currentPlayer.volumeEffects);
            if (GameManager.Instance.currentPlayer.isSoundEffects == false) _playWater.PauseSounds();
        }
        if (_playFire != null)
        {
            _playFire.SetVolume(GameManager.Instance.currentPlayer.volumeEffects);
            if (GameManager.Instance.currentPlayer.isSoundEffects == false) _playFire.PauseSounds();
        }
    }

    private void PlayFireSound(bool value)
    {
        if ((_playFire != null) && (GameManager.Instance.currentPlayer.isSoundEffects))
        {
            if (value) _playFire.PlayClip(0);
            else _playFire.PauseSounds();
        }
    }

    private void PlayWaterSound(bool value)
    {
        if ((_playWater != null) && (GameManager.Instance.currentPlayer.isSoundEffects))
        {
            if (value) _playWater.PlayClip(0);
            else _playWater.PauseSounds();
        }
    }

    private void PlayAqwaToFireSound()
    {
        EffectSignals.RaisePlaySound(3);
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0) timer -= Time.deltaTime;
        else
        {
            timer = 1f;
            UpdateParams();
        }
    }

    private void UpdateParams()
    {
        float deltaGradus = 1f;
        int maxFireTime = 0;
        if (waterTemp >= 100)
        {
            deltaGradus = 0.25f;
        }
        float deltaTemp = 0;
        for (int i = 0; i < tails.Count; i++)
        {
            if (tails[i].IgnitionTimer > 0) tails[i].IgnitionTimer--;
            else
            {
                if (tails[i].BurnTimer > 0)
                {
                    tails[i].BurnTimer--;
                    deltaTemp += tails[i].GradusMult * deltaGradus;
                    if (maxFireTime < tails[i].BurnTimer) maxFireTime = tails[i].BurnTimer;
                }
            }
        }
        int delta = Mathf.RoundToInt(deltaTemp);
        if (delta > 0) cool = 0;
        if (delta == 0)
        {
            if (waterTemp > 100) delta = -1;
            else
            {
                cool += 0.25f * coolCoef;
                if (cool >= 1f)
                {
                    cool = 0;
                    delta = -1;
                }
            }
        }
        waterTemp += delta;
        EffectSignals.RaiseSendPairUI(new Pair(1, waterTemp));
        if (waterTemp >= 100)
        {                        
            hinge.useMotor = true;
            count100gradus++;
            
            if (waterTemp > 135)
            {   //  перегрев - проигрыш?
                levelManager.ViewLoss(2);
            }
        }
        else
        {
            hinge.useMotor = false;
            count100gradus = 0;
        }
        levelManager.CheckWin(count100gradus);
        if (waterTemp >= 100)
        { 
            if (isWater == false)
            {
                isWater = true;
                ps_Par.Play();
                PlayWaterSound(isWater);
            }
        }
        else
        {
            if (isWater == true)
            {
                isWater = false;
                ps_Par.Stop();
                PlayWaterSound(isWater);
            }
        }

        fireTime = maxFireTime;
        if (maxFireTime > 0)
        {
            if (isFire == false)
            {
                isFire = true;
                PlayFireSound(isFire);
            }
        }
        else
        {
            if (isFire == true)
            {
                isFire = false;
                PlayFireSound(isFire);
            }
        }

        EffectSignals.RaiseSendPairUI(new Pair(2, fireTime));
        RemoveTails();
    }

    private void RemoveTails()
    {
        for (int i = tails.Count; i > 0; i--)
        {
            if (tails[i - 1].BurnTimer <= 0)
            {
                coolCoef = (coolCoef + tails[i - 1].CoolCoef) / 2f;
                tails.RemoveAt(i - 1);
            }
        }
    }

    private void RemoveAllTails()
    {
        for (int i = tails.Count; i > 0; i--)
        {
            coolCoef = (coolCoef + tails[i - 1].CoolCoef) / 2f;
            tails.RemoveAt(i - 1);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fuel"))
        {
            FuelData fd = other.gameObject.GetComponent<FuelData>();
            if (fd != null)
            {   //  передать параметры топлива в levelManager
                //print($"KOTEL : Destoy {fd.name}");
                tails.Add(new FireTail((int)fd.TimeIgnition, (int)fd.TimeFire, fd.MultGradus, fd.CoolCoef));

                levelManager.RemoveMoveObject(fd);
                Destroy(fd.gameObject);
            }
        }
        if (other.CompareTag("Bonus"))
        {
            BonusControl bc = other.gameObject.GetComponent<BonusControl>();
            if (bc != null)
            {
                switch(bc.ID)
                {
                    case 2: //  лёд
                        waterTemp -= 20;
                        if (waterTemp < 0) waterTemp = 0;
                        EffectSignals.RaiseSendPairUI(new Pair(1, waterTemp));
                        EffectSignals.RaisePlaySound(4);
                        break;
                    case 3: //  огнетушитель
                        isFire = false;
                        PlayFireSound(isFire);
                        PlayAqwaToFireSound();
                        EffectSignals.RaiseSendPairUI(new Pair(2, fireTime));
                        RemoveAllTails();
                        break;
                    case 4: //  кирпич
                        tails.Add(new FireTail(0, 0, 1f, 0.1f));
                        EffectSignals.RaisePlaySound(1);
                        break;
                    case 5: //  керосин
                        isFire = true;
                        PlayFireSound(isFire);
                        tails.Add(new FireTail(0, 15, 3f, 1f));
                        break;
                }
            }
        }
    }

    private void SendFireTime()
    {
        EffectSignals.RaiseSendPairUI(new Pair(2, fireTime));
    }

    private void SendWaterTemp()
    {
        EffectSignals.RaiseSendPairUI(new Pair(1, waterTemp));
    }
}

public class FireTail
{
    /// <summary>
    /// таймер розжига
    /// </summary>
    public int IgnitionTimer;
    /// <summary>
    /// таймер горения
    /// </summary>
    public int BurnTimer;
    /// <summary>
    /// множитель для увеличения температуры воды к стандартному 1
    /// </summary>
    public float GradusMult;
    /// <summary>
    /// коэффициент замедления остывания
    /// </summary>
    public float CoolCoef;

    public FireTail() { }
    public FireTail(int ignitionTimer, int burnTimer, float gradusMult, float coef)
    {
        IgnitionTimer = ignitionTimer;
        BurnTimer = burnTimer;
        GradusMult = gradusMult;
        CoolCoef = coef;
    }
}
