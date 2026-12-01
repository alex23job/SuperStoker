using UnityEngine;
using UnityEngine.UI;

public class FuelBonusInfo : MonoBehaviour
{
    [SerializeField] private Image fuelImage;
    [SerializeField] private Text fuelName;
    [SerializeField] private Text fuelDescr;
    [SerializeField] private Image bonusImage;
    [SerializeField] private Text bonusName;
    [SerializeField] private Text bonusDescr;

    [SerializeField] private Sprite[] fuelSprites;
    [SerializeField] private Sprite[] bonusSprites;

    private string[] bonusesDescr = { "Дополнительный бонус\nмонет :  + 50", "Дополнительные попытки сбора\nтоплива :  + 2", "Мгновенно снижает температуру\nводы :  - 20 градусов", "Мгновенно тушит огонь \nв котле  ...  ", "Медленнее остывают угли \nв котле :  * 0.1", "Усоренный разогрев котла\n+ 3 градуса следующие 15 сек" };
    private string[] fuelsDescr = { "Поджог  1 с, Горит  5 с\nНагрев 0.25 гр, Остывание *1",    //  сосна
        "Поджог  1.5 с, Горит  8 с\nНагрев 0.25 гр, Остывание *0.95",   //  берёза
        "Поджог  3 с, Горит  15 с\nНагрев 0.3 гр, Остывание *0.9",  //  дуб
        "Поджог  2 с, Горит  12 с\nНагрев 0.3 гр, Остывание *0.8",    //  бурый уголь    
        "Поджог  4 с, Горит  10 с\nНагрев 0.25 гр, Остывание *0.7",    //  торф
        "Поджог  4 с, Горит  20 с\nНагрев 0.35 гр, Остывание *0.6",    //  антрацит
        "Поджог  2 с, Горит  25 с\nНагрев 0.25 гр, Остывание *0.8", //  нефть
        "Поджог  6 с, Горит  30 с\nНагрев 0.3 гр, Остывание *0.8",  //  мазут
        "Поджог  1 с, Горит  10 с\nНагрев 0.5 гр, Остывание *1",    //  бензин
        "Поджог  2 с, Горит  40 с\nНагрев 0.25 гр, Остывание *0.2" };  //  сланец
    private string[] fuelsName = { "Дрова\nСосна", "Дрова\nБерёза", "Дрова\nДуб", "Уголь\nБурый", "Уголь\nТорф", "Уголь\nАнтрацит", "Бутыль\nНефть", "Бутыль\nМазут", "Бутыль\nБензин", "Бутыль\nСланец" };
    private string[] bonusesName = { "Золотой\nключик", "Стальной\nлом", "Пакет\nльда", "Огнету-\nшитель", "Простой\nкирпич", "Керо-\nсин" };

    private int numFuel = 0;
    private int numBonus = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ViewCurrentBonus();
        ViewCurrentFuel();
    }

    public void NextFuel()
    {
        numFuel++;
        numFuel %= fuelSprites.Length;
        ViewCurrentFuel();
    }

    void ViewCurrentFuel()
    {
        fuelImage.sprite = fuelSprites[numFuel];
        fuelName.text = fuelsName[numFuel];
        fuelDescr.text = fuelsDescr[numFuel];
    }

    public void NextBonus()
    {
        numBonus++;
        numBonus %= bonusSprites.Length;
        ViewCurrentBonus();
    }

    void ViewCurrentBonus()
    {
        bonusImage.sprite = bonusSprites[numBonus];
        bonusName.text = bonusesName[numBonus];
        bonusDescr.text = bonusesDescr[numBonus];
    }
}
