using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CompletionScreen : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private string levelCompletedText = "LEVEL COMPLETED!";
    [SerializeField] private string allQuestsCompletedText = "ALL QUESTS COMPLETED!";
    [SerializeField] private string nextButtonText = "Next Scene";
    [SerializeField] private string finalButtonText = "Main Menu";
    [SerializeField] private string mainMenuSceneName = "StartScene";

    private Panel completionPanel;
    private CanvasGroup canvasGroup;
    private TextMeshProUGUI levelText;
    private TextMeshProUGUI buttonText;
    private Canvas completionCanvas;

    private void Awake()
    {
        CreateOverlayCanvas();
        CreateCompletionScreen();
        HideCompletionScreen();
    }

    private void CreateOverlayCanvas()
    {
        GameObject canvasObject = new GameObject("CompletionOverlayCanvas");
        canvasObject.transform.SetParent(transform, false);

        completionCanvas = canvasObject.AddComponent<Canvas>();
        completionCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        completionCanvas.overrideSorting = true;
        completionCanvas.sortingOrder = 5000;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();
    }

    private void CreateCompletionScreen()
    {
        if (completionPanel != null)
        {
            return;
        }

        GameObject panelObj = new GameObject("CompletionPanel");
        panelObj.transform.SetParent(completionCanvas.transform, false);
        panelObj.transform.SetAsLastSibling();

        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.8f);

        RectTransform panelRect = panelObj.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        canvasGroup = panelObj.AddComponent<CanvasGroup>();
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        completionPanel = panelObj.AddComponent<Panel>();

        GameObject textObj = new GameObject("LevelText");
        textObj.transform.SetParent(panelObj.transform, false);

        levelText = textObj.AddComponent<TextMeshProUGUI>();
        levelText.text = GetCompletionText();
        levelText.fontSize = 60;
        levelText.alignment = TextAlignmentOptions.Center;
        levelText.color = Color.yellow;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = new Vector2(0, 100);
        textRect.sizeDelta = new Vector2(800, 200);

        GameObject buttonObj = new GameObject("NextButton");
        buttonObj.transform.SetParent(panelObj.transform, false);

        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.7f, 0.2f);

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(0, -100);
        buttonRect.sizeDelta = new Vector2(300, 80);

        Button nextButton = buttonObj.AddComponent<Button>();
        nextButton.onClick.AddListener(GoToNextScene);

        GameObject buttonTextObj = new GameObject("Text");
        buttonTextObj.transform.SetParent(buttonObj.transform, false);

        buttonText = buttonTextObj.AddComponent<TextMeshProUGUI>();
        buttonText.text = GetButtonText();
        buttonText.fontSize = 40;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.color = Color.white;

        RectTransform buttonTextRect = buttonTextObj.GetComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.offsetMin = Vector2.zero;
        buttonTextRect.offsetMax = Vector2.zero;
    }

    public void TryShowIfAllRequiredMonumentsActivated()
    {
        Monument[] allMonuments = FindObjectsOfType<Monument>();
        int requiredCount = 0;
        int activatedCount = 0;

        foreach (Monument monument in allMonuments)
        {
            if (!monument.requiredForCompletion)
            {
                continue;
            }

            requiredCount++;

            if (monument.IsActivated)
            {
                activatedCount++;
            }
            else
            {
                Debug.Log($"Monument progress: {activatedCount}/{requiredCount} complete. Still missing {monument.name} ({monument.requiredElement}).");
                return;
            }
        }

        if (requiredCount == 0)
        {
            Debug.LogWarning("No required monuments found for level completion.");
            return;
        }

        Debug.Log($"ALL MONUMENTS ACTIVATED! LEVEL COMPLETE! ({activatedCount}/{requiredCount})");
        ShowCompletionScreen();
    }

    public void ShowCompletionScreen()
    {
        if (completionPanel == null || canvasGroup == null)
        {
            if (completionCanvas == null)
            {
                CreateOverlayCanvas();
            }

            CreateCompletionScreen();
        }

        completionCanvas.enabled = true;
        levelText.text = GetCompletionText();
        buttonText.text = GetButtonText();
        completionPanel.gameObject.SetActive(true);
        completionPanel.transform.SetAsLastSibling();
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        Debug.Log($"Level Completed! Showing completion UI on {completionCanvas.name}.");
    }

    private void HideCompletionScreen()
    {
        if (completionPanel == null || canvasGroup == null)
        {
            return;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        completionPanel.gameObject.SetActive(false);
    }

    private void GoToNextScene()
    {
        Debug.Log("Button clicked! Loading next scene...");

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        Debug.Log($"Current scene: {currentSceneIndex}, Next scene: {nextSceneIndex}");

        if (HasNextScene())
        {
            Debug.Log($"Loading scene {nextSceneIndex}");
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("No more scenes! Returning to main menu.");
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    private bool HasNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        return nextSceneIndex < SceneManager.sceneCountInBuildSettings;
    }

    private string GetCompletionText()
    {
        return HasNextScene() ? levelCompletedText : allQuestsCompletedText;
    }

    private string GetButtonText()
    {
        return HasNextScene() ? nextButtonText : finalButtonText;
    }
}

public class Panel : MonoBehaviour { }

