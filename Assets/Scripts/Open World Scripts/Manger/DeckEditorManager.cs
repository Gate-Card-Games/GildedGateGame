using TMPro;
using UnityEngine;

public class DeckEditorManager : MonoBehaviour
{
    [SerializeField] Deck deck;
    [SerializeField] GameObject cardsUI;
    [SerializeField] GameObject unSelectableUI;
    [SerializeField] GameObject[] slotButtons;
    private GameObject[] cards;
    private int valueIndex;
    
    private void Start()
    {
        cards = new GameObject[5];
        //slotButtons = new GameObject[5];

    }
    public void FixCheckUI()
    {
        unSelectableUI.SetActive(true);
        cardsUI.SetActive(false);
    }
    public void IndexValue(int _index)
    {
        valueIndex = _index;
        unSelectableUI.SetActive(false);
        cardsUI.SetActive(true);
    }
    public void AddtoArray(GameObject card)
    {
        cards[valueIndex] = card;
        unSelectableUI.SetActive(true);
        cardsUI.SetActive(false);
    }
    public void SlotText(string text)
    {
        slotButtons[valueIndex].GetComponent<TextMeshProUGUI>().SetText(text);
    }
    public void AddCardToDeck(GameObject newCard)
    {
        //DontDestroyOnLoad(newCard);
        ICardBase card = newCard.GetComponent<ICardBase>();
        if (card != null)
        {
            for(int i = 0; i < 6; i++)
            {
                deck.addCard(card);
            }
            
        }
        
    }
    public void SetCardsToDeck()
    {
        for(int i = 0; i < 5; i++)
        {
            AddCardToDeck(cards[i]);
        }
    }
    private static DeckEditorManager _instance;
    public static DeckEditorManager Instance
    {
        get
        {
            if (!_instance)
                _instance = FindAnyObjectByType<DeckEditorManager>();
            if (_instance == null)
                _instance = new GameObject("LevelManager").AddComponent<DeckEditorManager>();
            return _instance;
        }
    }
}
