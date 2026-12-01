using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Text;

public class HintButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private int id;
    [SerializeField] private string links;
    
    private UpSkils upSkils;

    private Button myButton;
    private Image myImage;
    private List<int> numLinksBtn = new List<int>();
    private Color oldColor;
    private bool isStudied = false;

    public int ID {  get { return id; } }
    public int TypeBtn { get { return id / 10; } }
    public int ValueBtn { get { return id % 10; } }
    public bool IsStudied { get { return isStudied; } }

    public int[] LinksBtn { get { return numLinksBtn.ToArray(); } }

    private void Awake()
    {
        myButton = gameObject.GetComponent<Button>();
        myImage = gameObject.GetComponent<Image>();
        oldColor = myImage.color;

        if (string.IsNullOrEmpty(links) == false)
        {
            string[] ar = links.Split(',', System.StringSplitOptions.RemoveEmptyEntries);
            //StringBuilder sb = new StringBuilder($"{ar.Length} : ");
            for (int i = 0, zn; i < ar.Length; i++)
            {
                if (int.TryParse(ar[i], out zn)) numLinksBtn.Add(zn);
                //sb.Append($" {numLinksBtn[numLinksBtn.Count - 1]} ");
            }
            //print(sb.ToString());
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        upSkils.ViewHint(id);
        transform.localScale = new Vector3(1.05f, 1.05f, 1.05f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        upSkils.HideHint();
        transform.localScale = new Vector3(1f, 1f, 1f);
    }

    public void SetUpSkils(UpSkils us)
    {
        upSkils = us;
    }

    public void SetStudied(Color col)
    {
        isStudied = true;
        myButton.interactable = false;
        SetColorBtn(col);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //myButton.interactable = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetColorBtn(Color col)
    {
        myImage.color = col;
    }

    public void SetInteractable()
    {
        //print($"SetInteractable  ID={id}");
        myButton.interactable = true;
    }

    public void ClearStatus()
    {
        myButton.interactable = false;
        myImage.color = oldColor;
    }
}
