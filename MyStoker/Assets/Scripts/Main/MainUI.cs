using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainUI : MonoBehaviour
{
    [SerializeField] private Button[] btnLevels;

    [SerializeField] private PlaySounds _playSounds;

    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private Slider _sliderFone;
    [SerializeField] private Slider _sliderEffects;
    [SerializeField] private Toggle _togleFone;
    [SerializeField] private Toggle _togleEffects;

    [SerializeField] private GameObject _upPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("SetPlaySounds", 0.5f);
        Invoke("SetSelectedButtons", 0.1f);
        Application.targetFrameRate = 60;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SetSelectedButtons()
    {
        int i, maxLevel = GameManager.Instance.currentPlayer.maxLevel;
        for (i = 0; i < btnLevels.Length; i++)
        {
            btnLevels[i].interactable = i < maxLevel;
        }
    }

    private void SetPlaySounds()
    {
        if (_playSounds != null)
        {
            _playSounds.SetVolume(GameManager.Instance.currentPlayer.volumeFone);
            if (GameManager.Instance.currentPlayer.isSoundFone == false) _playSounds.PauseSounds();
            else _playSounds.PlayClip(0);
        }
    }

    public void NewGame()
    {
        GameManager.Instance.currentPlayer = new PlayerInfo();
        GameManager.Instance.SaveGame();
        LoadScene(0);
    }

    public void Settings()
    {
        _settingsPanel.SetActive(true);
        _togleFone.isOn = GameManager.Instance.currentPlayer.isSoundFone;
        _togleEffects.isOn = GameManager.Instance.currentPlayer.isSoundEffects;
        _sliderFone.value = GameManager.Instance.currentPlayer.volumeFone / 100f;
        _sliderEffects.value = GameManager.Instance.currentPlayer.volumeEffects / 100f;
        _sliderFone.interactable = _togleFone.isOn;
        _sliderEffects.interactable = _togleEffects.isOn;
    }
    public void ChangeSoundFone()
    {
        GameManager.Instance.currentPlayer.isSoundEffects = _togleFone.isOn;
        _sliderFone.interactable = _togleFone.isOn;
        if (_togleFone.isOn) _playSounds.PlayClip(0);
        else _playSounds.PauseSounds();
    }

    public void ChangeSoundEffects()
    {
        GameManager.Instance.currentPlayer.isSoundEffects = _togleEffects.isOn;
        _sliderEffects.interactable = _togleEffects.isOn;
    }

    public void ChangeVolumeFone()
    {
        GameManager.Instance.currentPlayer.volumeFone = (int)(_sliderFone.value * 100);
        _playSounds.SetVolume(GameManager.Instance.currentPlayer.volumeFone);
    }

    public void ChangeVolumeEffects()
    {
        GameManager.Instance.currentPlayer.volumeEffects = (int)(_sliderEffects.value * 100);
    }

    public void CloseSettings()
    {
        GameManager.Instance.SaveGame();
        _settingsPanel.SetActive(false);
    }

    public void LoadScene(int num)
    {
        GameManager.Instance.currentPlayer.currentLevel = num;
        SceneManager.LoadScene("LevelScene");
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void ViewUpPanel()
    {
        _upPanel.SetActive(true);
    }

    public void CloseUpPanel()
    {
        _upPanel.SetActive(false);
    }
}
