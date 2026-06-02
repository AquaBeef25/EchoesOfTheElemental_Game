using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GateHintPopup : MonoBehaviour
{
    [TextArea]
    [SerializeField] private string hintText = "Find the correct elemental switch.";
    [SerializeField] private Vector3 popupOffset = new Vector3(0f, 70f, 0f);
    [SerializeField] private float triggerRadius = 1.75f;
    [SerializeField] private Vector2 popupSize = new Vector2(220f, 70f);
    [SerializeField] private Color backgroundColor = new Color(0f, 0f, 0f, 0.75f);

    private Canvas canvas;
    private RectTransform popupRect;
    private TextMeshProUGUI text;
    private Transform playerTransform;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
        BuildPopup();
        Hide();
    }

    private void Update()
    {
        if (playerTransform == null)
        {
            Player player = FindObjectOfType<Player>();
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        if (playerTransform == null)
        {
            Hide();
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= triggerRadius)
        {
            FollowGate();
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void BuildPopup()
    {
        GameObject canvasObject = new GameObject("HintPopupCanvas");
        canvasObject.transform.SetParent(transform, false);

        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 60;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject popupObject = new GameObject("HintPopup");
        popupObject.transform.SetParent(canvasObject.transform, false);

        popupRect = popupObject.AddComponent<RectTransform>();
        popupRect.sizeDelta = popupSize;

        Image background = popupObject.AddComponent<Image>();
        background.color = backgroundColor;

        GameObject textObject = new GameObject("HintText");
        textObject.transform.SetParent(popupObject.transform, false);

        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = hintText;
        text.fontSize = 18f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.enableWordWrapping = true;
    }

    private void FollowGate()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null || popupRect == null)
        {
            return;
        }

        Vector3 screenPosition = mainCamera.WorldToScreenPoint(transform.position);
        popupRect.position = screenPosition + popupOffset;
    }

    private void Show()
    {
        canvas.gameObject.SetActive(true);
    }

    private void Hide()
    {
        canvas.gameObject.SetActive(false);
    }
}
