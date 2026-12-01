using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RectMovement : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;

    [SerializeField] private Camera _playerCamera;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference clickAction;
    [SerializeField] private float speed = 1f;
    [SerializeField] private LayerMask _fuelLayerMask;
    [SerializeField] private float clickDelay = 2f;

    private Vector2 inputVector;
    private Rigidbody rb;
    private List<FuelData> fuels = new List<FuelData>();
    private List<BonusControl> bonuses = new List<BonusControl>();

    private Collider[] _hitColliders = new Collider[50];
    private Vector3 _selectionBoxSize;

    private float timer = 1f;
    private bool isNotClick = false;
    private int countClick = 20;
    private int countCoins = 0;
    private int[] ManyForTail = { 0, 1, 3, 5, 8, 10, 15, 20, 30, 50, 100};

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (moveAction != null) moveAction.action.Enable();
        if (clickAction != null)
        {
            clickAction.action.Enable(); // Подписываемся на событие нажатия
            clickAction.action.performed += OnMouseClick;
        }
        timer = clickDelay;
    }
    private void OnDestroy()
    { // Отписываемся, чтобы не было утечек памяти
      if (clickAction != null)
      {
            clickAction.action.performed -= OnMouseClick;
        }
    }

    private void OnMouseClick(InputAction.CallbackContext context)
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        if (isNotClick) return;

        if (countClick <= 0)
        {   //  проигрыш ?
            levelManager.SetGold(countCoins);
            levelManager.ViewLoss(1);
            return;
        }
        
        isNotClick = true;
        timer = clickDelay;
        countClick--;
        SendCountClick();

        EffectSignals.RaisePlaySound(0);

        CheckFuelTails();
        //print($"MouseClick fuels => {fuels.Count}   selBoxSz={_selectionBoxSize}");
        if (bonuses.Count > 0)
        {
            foreach(BonusControl bc in bonuses)
            {
                switch(bc.ID)
                {
                    case 0:
                        countCoins += 50;
                        bc.SetPath(new Vector3[] { levelManager.PanelPoint });
                        EffectSignals.RaiseSendPairUI(new Pair(6, countCoins));
                        levelManager.SetGold(countCoins);
                        break;
                    case 1:
                        countClick += 2;
                        SendCountClick();
                        bc.SetPath(new Vector3[] { levelManager.PanelPoint });
                        break;
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        bc.SetPath(new Vector3[] { levelManager.KotelPoint });
                        break;
                }
                
                LentaControl lc = bc.transform.parent.gameObject.GetComponent<LentaControl>();                
                if (lc != null)
                {
                    lc.RemoveTail(bc.gameObject);
                }
                bc.transform.parent = null;
            }
        }
        if (fuels.Count > 0)
        {
            Vector3 endPoint;
            List<StatCounter> counts = new List<StatCounter>();
            bool isNew = true;
            int currentMany = 0;
            foreach(FuelData fd in fuels)
            {
                //print($"{fd.name} id={fd.ID} pos={fd.transform.position}");
                if (levelManager.CheckFuelBox(fd, out endPoint))
                {
                    if (fd != null)
                    {
                        LentaControl lc = null;
                        if (fd.transform.parent != null) lc = fd.transform.parent.gameObject.GetComponent<LentaControl>();
                        if (lc != null)
                        {
                            lc.RemoveTail(fd.gameObject);
                        }
                        fd.transform.parent = null;
                        fd.SetPath(new Vector3[] { endPoint });
                        //print($"EndPoint => {endPoint}");
                        foreach (StatCounter sc in counts)
                        {
                            if (sc.id == fd.ID)
                            {
                                sc.count++;
                                isNew = false;
                                break;
                            }
                        }
                        if (isNew) counts.Add(new StatCounter(fd.ID, 1));
                    }
                }
            }
            foreach (StatCounter sc in counts)
            {
                if (sc.count >= 0 && sc.count < ManyForTail.Length) currentMany += ManyForTail[sc.count];
            }
            countCoins += currentMany;
            EffectSignals.RaiseSendPairUI(new Pair(6, countCoins));
            levelManager.SetGold(countCoins);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countClick = 20 + GameManager.Instance.currentPlayer.skils.countDopClick;
        int numSize = GameManager.Instance.currentPlayer.skils.countSize;
        if (numSize == 1) transform.localScale = new Vector3(1f, 1f, 1f);
        if (numSize == 2) transform.localScale = new Vector3(1.5f, 1f, 1f);
        if (numSize == 3) transform.localScale = new Vector3(1.5f, 1f, 1.5f);
        Invoke("SendDelay", 1f);
    }

    private void SendCountClick()
    {
        EffectSignals.RaiseSendPairUI(new Pair(3, countClick));
    }

    private void SendDelay()
    {
        //  Узнать текущее число попыток и отправить в UI
        // countClick = ...
        SendCountClick();
        EffectSignals.RaiseSendPairUI(new Pair(5, (int)(clickDelay * 100)));
        EffectSignals.RaiseSendPairUI(new Pair(6, countCoins));
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            EffectSignals.RaiseSendPairUI(new Pair(4, (int)(timer * 100)));
        }
        else
        {
            isNotClick = false;
        }
    }

    private void CheckFuelTails()
    {
        // 1. Получаем позицию и ориентацию рамки
        Vector3 center = transform.position;
        Quaternion rotation = transform.rotation;
        _selectionBoxSize = transform.localScale * 1.5f;

        // 2. Physics.OverlapBox находит ВСЕ коллайдеры, которые пересекаются с объемом рамки
        int count = Physics.OverlapBoxNonAlloc( center,
            _selectionBoxSize / 2f, // OverlapBox требует half-extents (половину размера)                             
            _hitColliders,
            rotation,
            _fuelLayerMask // Проверяем только слой с топливом
        );
        
        // Временный список для хранения подходящих кусков
        List<FuelData> validFuel = new List<FuelData>();
        bonuses.Clear();
        
        // 3. Проверяем КАЖДЫЙ найденный кусок
        for (int i = 0; i < count; i++)
        {
            Collider col = _hitColliders[i];
            // ВАЖНО: Проверяем именно центр коллайдера топлива
            if (IsPointInsideBox(col.bounds.center, center, _selectionBoxSize, rotation))
            {
                FuelData fuel = col.GetComponent<FuelData>();
                if (fuel != null) 
                {
                    validFuel.Add(fuel);
                }
                BonusControl bc = col.GetComponent<BonusControl>();
                if (bc != null)
                {
                    bonuses.Add(bc);
                }
            }
        }

        fuels = validFuel;
    }
    private bool IsPointInsideBox(Vector3 point, Vector3 boxCenter, Vector3 boxSize, Quaternion boxRotation)
    {
        // Находим вектор от центра рамки до точки
        Vector3 localVec = point - boxCenter;
        // "Разворачиваем" этот вектор в локальное пространство рамки
        // (убираем влияние поворота рамки)
        Vector3 localPoint = Quaternion.Inverse(boxRotation) * localVec;
        // Проверяем, не выходит ли точка за половину размера по каждой оси
        return (Mathf.Abs(localPoint.x) <= boxSize.x / 2f) && (Mathf.Abs(localPoint.y) <= boxSize.y / 2f) && (Mathf.Abs(localPoint.z) <= boxSize.z / 2f);
    }
    private void HandleInput()
    {
        if (moveAction != null)
        {
            inputVector = moveAction.action.ReadValue<Vector2>();
            Vector3 mousePos = new Vector3(inputVector.x, inputVector.y, _playerCamera.transform.position.z);
            Vector3 mouseWordPos = _playerCamera.ScreenToWorldPoint(mousePos);

            Vector3 dir = mouseWordPos - transform.position;
            dir = dir.normalized;
            dir.y = 0;
            //dir -= transform.position;
            rb.AddForce(dir * speed, ForceMode.VelocityChange);
            //print($"InputVector => {inputVector}     mouseWordPos => {mouseWordPos}    dir => {dir}");
        }
    }
}

public class StatCounter
{
    public int id;
    public int count;

    public StatCounter() { }
    public StatCounter(int id, int count)
    {
        this.id = id;
        this.count = count;
    }
}
