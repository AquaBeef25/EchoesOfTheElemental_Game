using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ElementSkillBar : MonoBehaviour
{
    [SerializeField] private Vector2 anchoredPosition = new Vector2(0f, 42f);
    [SerializeField] private Vector2 slotSize = new Vector2(92f, 54f);
    [SerializeField] private Color inactiveColor = new Color(0.08f, 0.08f, 0.08f, 0.75f);
    [SerializeField] private Color selectedColor = new Color(1f, 0.9f, 0.25f, 0.95f);

    private readonly ElementType[] elements = { ElementType.Fire, ElementType.Water, ElementType.Earth };
    private Image[] slotImages;
    private TextMeshProUGUI[] slotLabels;
    private Player player;

    private void Awake()
    {
        BuildUi();
    }

    private void Update()
    {
        if (player == null)
        {
            player = FindObjectOfType<Player>();
        }

        UpdateSelection();
    }

    private void BuildUi()
    {
        Canvas canvas = GetComponentInChildren<Canvas>();

        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("SkillBarCanvas");
            canvasObject.transform.SetParent(transform, false);

            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        GameObject root = new GameObject("SkillBar");
        root.transform.SetParent(canvas.transform, false);

        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0.5f, 0f);
        rootRect.anchorMax = new Vector2(0.5f, 0f);
        rootRect.pivot = new Vector2(0.5f, 0f);
        rootRect.anchoredPosition = anchoredPosition;
        rootRect.sizeDelta = new Vector2((slotSize.x + 8f) * elements.Length, slotSize.y);

        HorizontalLayoutGroup layout = root.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 8f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;

        slotImages = new Image[elements.Length];
        slotLabels = new TextMeshProUGUI[elements.Length];

        for (int i = 0; i < elements.Length; i++)
        {
            CreateSlot(root.transform, i);
        }
    }

    private void CreateSlot(Transform parent, int index)
    {
        GameObject slot = new GameObject($"{elements[index]}Slot");
        slot.transform.SetParent(parent, false);

        RectTransform slotRect = slot.AddComponent<RectTransform>();
        slotRect.sizeDelta = slotSize;

        Image slotImage = slot.AddComponent<Image>();
        slotImage.color = inactiveColor;
        slotImages[index] = slotImage;

        GameObject textObject = new GameObject("Label");
        textObject.transform.SetParent(slot.transform, false);

        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI label = textObject.AddComponent<TextMeshProUGUI>();
        label.text = $"{index + 1}\n{elements[index]}";
        label.fontSize = 18f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        slotLabels[index] = label;
    }

    private void UpdateSelection()
    {
        if (player == null || slotImages == null)
        {
            return;
        }

        for (int i = 0; i < elements.Length; i++)
        {
            bool selected = player.currentElement == elements[i];
            slotImages[i].color = selected ? selectedColor : inactiveColor;
            slotLabels[i].fontStyle = selected ? FontStyles.Bold : FontStyles.Normal;
        }
    }
}
