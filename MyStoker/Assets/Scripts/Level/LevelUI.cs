using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;


public class LevelUI : MonoBehaviour
{
    [SerializeField] private PlaySounds _playFone;
    [SerializeField] private PlaySounds _playSounds;

    [SerializeField] private Image imgTime;
    [SerializeField] private Image imgTemp;
    [SerializeField] private Image imgClick;

    [SerializeField] private Text txtTime;
    [SerializeField] private Text txtTemp;
    [SerializeField] private Text txtClick;
    [SerializeField] private Text txtMany;
    [SerializeField] private Text txtCond1;
    [SerializeField] private Text txtCond2;

    [SerializeField] private Text txtGold;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private Text txtNotTime;
    [SerializeField] private Text txtMonet;
    [SerializeField] private GameObject lossPanel;

    private int maxClickDelay = 1;

    private void OnEnable()
    {
        EffectSignals.OnSendPairUI += ReceivePair;
        EffectSignals.OnPlaySound += PlayEffect;
    }

    private void OnDisable()
    {
        EffectSignals.OnSendPairUI -= ReceivePair;
        EffectSignals.OnPlaySound -= PlayEffect;
    }

    private void PlayEffect(int numClip)
    {
        if (GameManager.Instance.currentPlayer.isSoundEffects != false) _playSounds.PlayClip(numClip);
    }

    private void ReceivePair(Pair pair)
    {
        switch(pair.ID)
        {
            case 1: //  температура
                ViewTemp(pair.Value);
                break;
            case 2: //  время горения
                ViewTime(pair.Value);
                break;
            case 3: //  число кликов
                ViewClick(pair.Value);
                break;
            case 4: //  время до клика
                ViewTimeClick(pair.Value);
                break;
            case 5: //  максимальное время до клика
                maxClickDelay = pair.Value;
                break;
            case 6: //  число монет
                ViewMany(pair.Value);
                break;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("SetPlaySounds", 0.5f);
    }

    private void SetPlaySounds()
    {
        if (_playSounds != null)
        {
            _playSounds.SetVolume(GameManager.Instance.currentPlayer.volumeEffects);
            if (GameManager.Instance.currentPlayer.isSoundEffects == false) _playSounds.PauseSounds();
            //else _playSounds.PlayClip(0);
        }
        if (_playFone != null)
        {
            _playFone.SetVolume(GameManager.Instance.currentPlayer.volumeFone);
            if (GameManager.Instance.currentPlayer.isSoundFone == false) _playFone.PauseSounds();
            else _playFone.PlayClip(0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ViewTime(int tm)
    {
        imgTime.fillAmount = (float)tm / 150f;
        txtTime.text = $"{tm} c";
    }

    public void ViewTemp(int temp)
    {
        imgTemp.fillAmount = (float)temp / 150f;
        txtTemp.text = $"{temp}*";
    }

    public void ViewClick(int cnt)
    {
        txtClick.text = cnt.ToString();
    }

    public void ViewMany(int cnt)
    {
        txtMany.text = cnt.ToString();
    }

    public void ViewTimeClick(int millisec)
    {
        imgClick.fillAmount = (maxClickDelay - (float)millisec) / (float)maxClickDelay;
    }

    public void ViewConditions(int num, string str)
    {
        if (num == 1)
        {
            txtCond1.text = str;
        }
        if (num == 2)
        {
            txtCond2.text = str;
        }
    }

    public void ViewWinPanel(int gold)
    {
        winPanel.SetActive(true);
        txtGold.text = $"Заработано монет : {gold}";
    }

    public void ViewLossPanel(int tm, int gold, int pr)
    {
        lossPanel.SetActive(true);
        string prichina = "";
        if (pr == 1) prichina = "Кончились попытки.";
        if (pr == 2) prichina = "Котёл перегрет.";
        if (tm > 0) txtNotTime.text = $"{prichina} Котел выдавал пар только {tm} сек.";
        else txtNotTime.text = $"{prichina} Котел не выдавал пар нужное время.";
        txtMonet.text = $"Заработано монет : {gold}";
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
