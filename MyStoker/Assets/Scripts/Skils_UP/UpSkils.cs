using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpSkils : MonoBehaviour
{
    [SerializeField] private Button[] btnUps;
    [SerializeField] private Text txtGold;
    [SerializeField] private Text txtHint;
    [SerializeField] private GameObject hintPanel;

    private Color colGreen = new Color(0.7f, 1f, 0.7f);
    private Color colRose = new Color(1f, 0.7f, 0.7f);

    private int[] priceFuel = { 50, 100, 200, 500, 1000, 2000, 3000 };  //  1x
    private int[] priceLenta = { 200, 500, 2000 };  //  3x
    private int[] priceSize = { 500, 1000 };    // 5x
    private int[] priceBox = { 1000, 2000 };    // 4x
    private int[] priceClick = { 100, 200, 300, 400, 500 }; //  2x

    private string[] names = { "", "вид топлива    ", "дополни- тельный сбор", "лента конвейера", "контейнер     ", "ширина лопаты  ", "длина лопаты   "};

    private int gold;
    private int countFuel = 3;
    private int countLenta = 2;
    private int countDopClick = 0;
    private int countBox = 2;
    private int countSize = 1;
    private int minFuel = 3;
    private int minLenta = 2;
    private int minDopClick = 0;
    private int minBox = 2;
    private int minSize = 1;

    private List<HintButton> hintBtns = new List<HintButton>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gold = GameManager.Instance.currentPlayer.totalGold;        
        for (int i = 0; i < btnUps.Length; i++)
        {
            HintButton hb = btnUps[i].gameObject.GetComponent<HintButton>();
            if (hb != null)
            {
                hb.SetUpSkils(this);
                hintBtns.Add(hb);
            }
        }
        ViewCurrentBtnStatus();
    }

    private void ViewCurrentBtnStatus()
    {
        ViewGold();
        countFuel = GameManager.Instance.currentPlayer.skils.countFuel;
        countDopClick = GameManager.Instance.currentPlayer.skils.countDopClick;
        countLenta = GameManager.Instance.currentPlayer.skils.countLenta;
        countBox = GameManager.Instance.currentPlayer.skils.countBox;
        countSize = GameManager.Instance.currentPlayer.skils.countSize;

        UpdateBtnStatus();
    }

    private void ViewGold()
    {
        txtGold.text = $"Монеты : {gold}";
    }

    // Update is called once per frame
    void UpdateBtnStatus()
    {
        int i, val;
        
        for (i = 0; i < hintBtns.Count; i++)
        {
            val = hintBtns[i].ValueBtn;
            hintBtns[i].ClearStatus();
            switch(hintBtns[i].TypeBtn)
            {
                case 1:
                    if (countFuel > minFuel + val) hintBtns[i].SetStudied(colGreen);
                    break;
                case 2:
                    if (countDopClick > minDopClick + val) hintBtns[i].SetStudied(colGreen);
                    break;
                case 3:
                    if (countLenta > minLenta + val) hintBtns[i].SetStudied(colGreen);
                    break;
                case 4:
                    if (countBox > minBox + val) hintBtns[i].SetStudied(colGreen);
                    break;
                case 5:
                    if (countSize > minSize + val) hintBtns[i].SetStudied(colGreen);
                    break;
            }
        }
        if (hintBtns[0].IsStudied == false) hintBtns[0].SetInteractable();
        int[] linksNumBtns = null;
        int price = 0;
        HintButton hb = null;
        for (i = 0; i < hintBtns.Count; i++)
        {
            if (hintBtns[i].IsStudied)
            {
                linksNumBtns = hintBtns[i].LinksBtn;
                if ((linksNumBtns != null) && (linksNumBtns.Length > 0))
                {
                    foreach(int linkBtnID in linksNumBtns)
                    {
                        hb = GetHintButton(linkBtnID);
                        if (hb != null)
                        {
                            //print($"i={i} ({hintBtns[i].ID}) : ID={hb.ID}  IsStudied={hb.IsStudied}");
                            if (hb.IsStudied == false)
                            {
                                price = GetPrice(linkBtnID);
                                //print($"i={i} ({hintBtns[i].ID}) : ID={hb.ID}  IsStudied={hb.IsStudied}  price={price}  gold={gold}");
                                if (price <= gold) hb.SetInteractable();
                                else hb.SetColorBtn(colRose);
                            }
                        }
                    }
                }
            }
        }
    }

    private HintButton GetHintButton(int id)
    {
        for (int i = 0; i < hintBtns.Count; i++)
        {
            if (id == hintBtns[i].ID)
            {
                return hintBtns[i];
            }
        }
        return null;
    }

    public void OnUpBtnClick(int tp_lv)
    {
        int zn = 0;
        int tp = tp_lv / 10;
        int lev = tp_lv % 10;
        switch (tp)
        {
            case 1:
                if (lev < priceFuel.Length) zn = priceFuel[lev];
                if (gold >= zn) { gold -= zn; countFuel++; UpdateButton(tp_lv); }
                break;
            case 2:
                if (lev < priceClick.Length) zn = priceClick[lev];
                if (gold >= zn) { gold -= zn; countDopClick++; UpdateButton(tp_lv); }
                break;
            case 3:
                if (lev < priceLenta.Length) zn = priceLenta[lev];
                if (gold >= zn) { gold -= zn; countLenta++; UpdateButton(tp_lv); }
                break;
            case 4:
                if (lev < priceBox.Length) zn = priceBox[lev];
                if (gold >= zn) { gold -= zn; countBox++; UpdateButton(tp_lv); }
                break;
            case 5:
                if (lev < priceSize.Length) zn = priceSize[lev];
                if (gold >= zn) { gold -= zn; countSize++; UpdateButton(tp_lv); }
                break;
        }
        ViewGold();
        UpdateBtnStatus();
    }

    private void UpdateButton(int id)
    {
        for (int i = 0; i < hintBtns.Count; i++) 
        {
            if (hintBtns[i].ID == id)
            {
                hintBtns[i].SetColorBtn(colGreen);
                //hintBtns[i].gameObject.GetComponent<Image>().color = colGreen;
                break;
            }
        }
    }

    public void ViewHint(int type_lev)
    {
        hintPanel.SetActive(true);
        txtHint.text = GetName(type_lev, GetPrice(type_lev));
    }

    public void HideHint()
    {
        hintPanel.SetActive(false);
    }

    private int GetPrice(int tp_lv)
    {
        int tp = tp_lv / 10;
        int lev = tp_lv % 10;
        int zn = 0;
        switch(tp)
        {
            case 1:
                if (lev < priceFuel.Length) zn = priceFuel[lev];
                break;
            case 2:
                if (lev < priceClick.Length) zn = priceClick[lev];
                break;
            case 3:
                if (lev < priceLenta.Length) zn = priceLenta[lev];
                break;
            case 4:
                if (lev < priceBox.Length) zn = priceBox[lev];
                break;
            case 5:
                if (lev < priceSize.Length) zn = priceSize[lev];
                break;
        }
        return zn;
    }

    private string GetName(int tp_lv, int price)
    {
        int index = tp_lv / 10;
        if ((index == 5) && ((tp_lv % 10) == 1)) index = 6;
        string dop = "\n(изучено)";
        HintButton hb = GetHintButton(tp_lv);
        return $"+ {names[index]} за {price} монет{(hb != null && hb.IsStudied ? dop : "")}";
    }

    public void EndEdit()
    {
        GameManager.Instance.currentPlayer.totalGold = gold;  //  debug
        GameManager.Instance.currentPlayer.skils.countFuel = countFuel;
        GameManager.Instance.currentPlayer.skils.countDopClick = countDopClick;
        GameManager.Instance.currentPlayer.skils.countLenta = countLenta;
        GameManager.Instance.currentPlayer.skils.countBox = countBox;
        GameManager.Instance.currentPlayer.skils.countSize = countSize;
        GameManager.Instance.SaveGame();
    }
}

[Serializable]
public class PlayerSkils
{
    public int countFuel = 3;
    public int countLenta = 2;
    public int countDopClick = 0;
    public int countBox = 2;
    public int countSize = 1;

    public PlayerSkils() { }
    public PlayerSkils(string csv)
    {
        string[] ar = csv.Split('#', StringSplitOptions.RemoveEmptyEntries);
        if (ar.Length >= 5)
        {
            if (int.TryParse(ar[0], out int cntFuel)) countFuel = cntFuel; else countFuel = 3;
            if (int.TryParse(ar[1], out int cntClick)) countDopClick = cntClick; else countDopClick = 0;
            if (int.TryParse(ar[2], out int cntLenta)) countLenta = cntLenta; else countLenta = 2;
            if (int.TryParse(ar[3], out int cntBox)) countBox = cntBox; else countBox = 2;
            if (int.TryParse(ar[4], out int cntSize)) countSize = cntSize; else countSize = 1;
        }
        else
        {
            countFuel = 3;
            countLenta = 2;
            countDopClick = 0;
            countBox = 2;
            countSize = 1;
        }
    }

    public string ToCsvString(char sim = '#')
    {
        return $"{countFuel}{sim}{countDopClick}{sim}{countLenta}{sim}{countBox}{sim}{countSize}{sim}";
    }


}
