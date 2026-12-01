using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameObject[] fuelPieces;
    [SerializeField] private GameObject[] bonusPrefabs;
    [SerializeField] private GameObject[] boxPrefabs;
    [SerializeField] private Transform kotelLoadPoint;
    [SerializeField] private Transform kotel;
    [SerializeField] private Transform buttonPanel;
    [SerializeField] private int bonusDropFrequency = 2;
    [SerializeField] private LevelUI levelUI;

    private List<IMoving> listMovings = new List<IMoving>();
    private List<BoxControl> boxControls = new List<BoxControl>();
    private int currentMaxPieces = 3;
    private int currentBoxCount = 2;
    private int currentBoxMax = 2;

    private List<BoxControl> fullBoxes = new List<BoxControl>();
    private bool isFullBoxMoved = false;

    private int currentGold = 0;
    private int current100grad = 0;
    private int conditionWinTermo = 10;

    private SimpleLevel level = null;

    private bool isLoss = false;
    private bool isWin = false;

    public Vector3 KotelLoadPoint { get { return kotelLoadPoint.position; } }
    public Vector3 KotelPoint { get { return kotel.position; } }
    public Vector3 PanelPoint { get { return buttonPanel.position; } }

    private void OnEnable()
    {
        EffectSignals.OnSendMovObject += RemoveMoveObject;
    }

    private void OnDisable()
    {
        EffectSignals.OnSendMovObject -= RemoveMoveObject;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentBoxCount = GameManager.Instance.currentPlayer.skils.countBox;
        currentMaxPieces = GameManager.Instance.currentPlayer.skils.countFuel;

        level = LevelInfo.GetLevel(GameManager.Instance.currentPlayer.currentLevel);
        if (level != null)
        {
            conditionWinTermo = level.TermoTime;
            bonusDropFrequency += level.Level / 2;
        }
        Invoke("GenerateBox", 0.5f);
        levelUI.ViewConditions(1, $"Tемп. воды {current100grad}/{conditionWinTermo}");
        levelUI.ViewConditions(2, "");
    }

    private void GenerateBox()
    {
        int i, num = 0;
        Vector3 pos;
        switch(currentBoxCount)
        {
            case 2:
                for (i = 0; i < currentBoxCount; i++)
                {
                    if (i == 1 && currentBoxMax > 1) num = 1;
                    pos = new Vector3(-6f + i * 2.5f + num, 2f, -1.55f);
                    GameObject box = Instantiate(boxPrefabs[num], pos, Quaternion.identity);
                    BoxControl bc = box.GetComponent<BoxControl>();
                    if (bc != null)
                    {
                        bc.SetParams(new Vector3[] { new Vector3(-6f + i * 2.5f + num, 2f, -2.55f) });
                        bc.SetLevelManager(this);
                        bc.SetID(i);
                        AddMoveObject(bc);
                        boxControls.Add(bc);
                    }
                }
                break;
            case 3:
                for (i = 0; i < currentBoxCount; i++)
                {
                    if (i == 1 && currentBoxMax > 1) num = 1;
                    if (i == 2 && currentBoxMax > 1) num = Random.Range(0, 2);
                    pos = new Vector3(-6f + i * 2.5f + num, 2f, -1.55f);
                    if (i == 2 && currentBoxMax > 1) pos.x += 1.5f + (1 - num);
                    GameObject box = Instantiate(boxPrefabs[num], pos, Quaternion.identity);
                    BoxControl bc = box.GetComponent<BoxControl>();
                    if (bc != null)
                    {
                        bc.SetParams(new Vector3[] { new Vector3(pos.x, 2f, -2.55f) });
                        bc.SetLevelManager(this);
                        bc.SetID(i);
                        AddMoveObject(bc);
                        boxControls.Add(bc);
                    }
                }
                break;
            case 4:
                for (i = 0; i < currentBoxCount; i++)
                {
                    pos = new Vector3(-6f + i * 2.5f, 2f, -1.55f);
                    GameObject box = Instantiate(boxPrefabs[0], pos, Quaternion.identity);
                    BoxControl bc = box.GetComponent<BoxControl>();
                    if (bc != null)
                    {
                        bc.SetParams(new Vector3[] { new Vector3(-6f + i * 2.5f, 2f, -2.55f) });
                        bc.SetLevelManager(this);
                        bc.SetID(i);
                        AddMoveObject(bc);
                        boxControls.Add(bc);
                    }
                }
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        for(int i = listMovings.Count; i > 0; i--)
        {
            if (listMovings[i - 1] != null) listMovings[i - 1].Move();
        }
        //foreach (IMoving moving in listMovings)
        //{
        //    if (moving != null) moving.Move();
        //}
    }

    public void AddMoveObject(IMoving movOb)
    {
        listMovings.Add(movOb);
    }

    public void RemoveMoveObject(IMoving movOb)
    {
        listMovings.Remove(movOb); 
    }

    public bool CheckFuelBox(FuelData fuel, out Vector3 point)
    {
        point = Vector3.zero;
        //bool isNew = false;
        int i;
        for (i = 0; i < boxControls.Count; i++) 
        {
            if (boxControls[i].IsFull) continue;
            if (boxControls[i].FuelID == fuel.ID)
            {
                point = boxControls[i].GetEndPoint();
                return point != Vector3.zero;
                //return true;
            }
        }
        for (i = 0; i < boxControls.Count; i++)
        {
            if (boxControls[i].IsFull) continue;
            if (boxControls[i].CountPieces == 0)
            {
                boxControls[i].SetFuelID(fuel.ID);
                point = boxControls[i].GetEndPoint();
                return point != Vector3.zero;
                //return true;
            }
        }
        return false;
    }

    public void ModifyFullBoxes(BoxControl box, bool isAdd = true)
    {
        if (isAdd)
        {
            fullBoxes.Add(box);
            if (isFullBoxMoved == false)
            {
                if (fullBoxes.Count > 0) fullBoxes[0].StartMoving();
                isFullBoxMoved = true;
            }
        }
        else
        {
            isFullBoxMoved = false;
            if (fullBoxes.Count == 1) fullBoxes.Clear();
            else
            {
                for (int i = fullBoxes.Count; i > 0; i--)
                {
                    if (fullBoxes[i - 1] == box) fullBoxes.RemoveAt(i - 1);
                }
                // fullBoxes.Remove(box);
                if (fullBoxes.Count > 0)
                {
                    fullBoxes[0].StartMoving(0);
                    isFullBoxMoved = true;
                }
            }
        }
    }

    public GameObject[] GetPiecesFuels()
    {
        List<GameObject> pieces = new List<GameObject>();
        int num, i;
        int rndBonus = Random.Range(0, bonusDropFrequency);
        int rndIndexBonus = -1;
        if (rndBonus == 0) rndIndexBonus = Random.Range(0, 6);
        GameObject piec;
        for (i = 0; i < 6; i++)
        {
            if ((rndIndexBonus != -1) && (rndIndexBonus == i))
            {
                num = Random.Range(0, bonusPrefabs.Length);
                piec = Instantiate(bonusPrefabs[num]);
                AddMoveObject(piec.GetComponent<BonusControl>());
            }
            else
            {
                num = Random.Range(0, currentMaxPieces);
                piec = Instantiate(fuelPieces[num]);
                AddMoveObject(piec.GetComponent<FuelData>());
            }
            pieces.Add(piec);
        }
        return pieces.ToArray();
    }

    public void SetGold(int zn)
    {
        currentGold = zn; 
    }

    public void CheckWin(int count100gradus)
    {
        current100grad = count100gradus;
        levelUI.ViewConditions(1, $"Tемп. воды {current100grad}/{conditionWinTermo}");
        if (current100grad > conditionWinTermo)
        {
            if (isLoss) return;
            if (isWin == false)
            {
                if (level != null) currentGold += level.Gold;
                levelUI.ViewWinPanel(currentGold);
                GameManager.Instance.currentPlayer.totalGold += currentGold;
                if (GameManager.Instance.currentPlayer.maxLevel < level.Level + 1) GameManager.Instance.currentPlayer.maxLevel = level.Level + 1;
                GameManager.Instance.SaveGame();
                isWin = true;
            }
        }
    }

    public void ViewLoss(int zn)
    {
        if (isWin) return;
        if (isLoss == false)
        {
            GameManager.Instance.currentPlayer.totalGold += currentGold;
            GameManager.Instance.SaveGame();
            levelUI.ViewLossPanel(current100grad, currentGold, zn);
            isLoss = true;
        }
    }

    public void ViewCondition(int n, string s)
    {
        levelUI.ViewConditions(n, s);
    }
}
