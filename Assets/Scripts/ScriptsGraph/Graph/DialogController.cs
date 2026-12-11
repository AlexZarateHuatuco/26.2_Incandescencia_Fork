using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogController : MonoBehaviour
{
    private readonly HashSet<string> activatedTriggers = new HashSet<string>();
    private readonly Dictionary<string, TaskCompletionSource<bool>> pendingTriggers = new Dictionary<string, TaskCompletionSource<bool>>();
    
    [SerializeField] private TextMeshProUGUI dialogText;

    [SerializeField] private Image tutorialImage;

    [SerializeField] private GenericRuntimeGraph graph;
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private CanvasGroup imageGroup;
    [SerializeField] private CanvasGroup dialogueTextGroup;

    [SerializeField] private CanvasGroup dialoguePanelGroup;

    private INodeResolver<TextRuntimeNode> textResolver;
    private INodeResolver<ImageRuntimeNode> imageResolver;
    private INodeResolver<TutorialRuntimeNode> tutorialResolver;
    private INodeResolver<WaitForTriggerRuntimeNode> triggerResolver;
    private INodeResolver<ShowUIRuntimeNode> showUIResolver;
    private INodeResolver<HideUIRuntimeNode> hideUIResolver;
    public CanvasGroup DialoguePanelGroup => dialoguePanelGroup;
    public CanvasGroup ImageGroup => imageGroup;
    private void Awake()
    {
        InitializeHidden(dialogueTextGroup);
        InitializeHidden(dialoguePanelGroup);
        InitializeHidden(imageGroup);

        if (dialogText != null)
            dialogText.text = string.Empty;
    }
    private void Start()
    {
        textResolver = new TextNodeResolver();
        imageResolver = new ImageNodeResolver();
        tutorialResolver = new TutorialNodeResolver();
        triggerResolver = new WaitForTriggerResolver();
        showUIResolver = new ShowUINodeResolver();
        hideUIResolver = new HideUINodeResolver();


        Resolve();
    }
    private void InitializeHidden(CanvasGroup group)
    {
        if (group == null)
            return;

        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
    }

    public async void Resolve()
    {
        if (graph == null)
        {
            Debug.LogError("No se ha asignado el RuntimeGraph.");
            return;
        }

        await Task.Yield();

        foreach (GenericRuntimeNode node in graph.nodes)
        {
            switch (node)
            {
                case TextRuntimeNode textNode:
                    await textResolver.Resolve(this, textNode);
                    break;

                case ImageRuntimeNode imageNode:
                    await imageResolver.Resolve(this, imageNode);
                    break;

                case TutorialRuntimeNode tutorialNode:
                    await tutorialResolver.Resolve(this, tutorialNode);
                    break;

                case WaitForTriggerRuntimeNode triggerNode:
                    await triggerResolver.Resolve(this, triggerNode);
                    break;

                case ShowUIRuntimeNode showNode:
                    await showUIResolver.Resolve(this, showNode);
                    break;

                case HideUIRuntimeNode hideNode:
                    await hideUIResolver.Resolve(this, hideNode);
                    break;

                default:
                    Debug.LogWarning(
                        $"No existe un resolver para: {node.GetType().Name}"
                    );
                    break;
            }
        }
    }

    public void DisplayText(string text)
    {
        if (dialogText != null)
            dialogText.text = text;
    }

    public void DisplayImage(Sprite image)
    {
        if (tutorialImage == null)
            return;

        tutorialImage.sprite = image;
        tutorialImage.enabled = image != null;
    }

    public async Task ExecuteTutorialStep(TutorialRuntimeNode node)
    {
        if (tutorialManager == null)
        {
            Debug.LogError("No se ha asignado TutorialManager.");
            return;
        }

        await tutorialManager.ExecuteStep(node);
    }

    public async Task WaitForTrigger(string colliderTag)
    {
        if (string.IsNullOrWhiteSpace(colliderTag))
        {
            Debug.LogError("WaitForTrigger: El Collider Tag está vacío.");
            return;
        }

        if (activatedTriggers.Contains(colliderTag))
        {
            activatedTriggers.Remove(colliderTag);
            return;
        }

        if (pendingTriggers.ContainsKey(colliderTag))
        {
            Debug.LogError($"Ya existe una espera activa para el tag: {colliderTag}");
            return;
        }

        TaskCompletionSource<bool> completion =
            new TaskCompletionSource<bool>();

        pendingTriggers.Add(colliderTag, completion);

        Debug.Log($"Esperando al collider con tag: {colliderTag}");

        await completion.Task;

        pendingTriggers.Remove(colliderTag);
        activatedTriggers.Remove(colliderTag);

        Debug.Log($"Collider activado: {colliderTag}. Continuando secuencia.");
    }

    public async Task ShowUI(
        bool showDialogueText,
        bool showDialoguePanel,
        bool showImage,
        float duration)
    {
        List<CanvasGroup> selectedGroups = GetSelectedGroups(
            showDialogueText,
            showDialoguePanel,
            showImage
        );

        await FadeGroups(selectedGroups, true, duration);
    }

    public async Task HideUI(
        bool hideDialogueText,
        bool hideDialoguePanel,
        bool hideImage,
        float duration)
    {
        List<CanvasGroup> selectedGroups = GetSelectedGroups(
            hideDialogueText,
            hideDialoguePanel,
            hideImage
        );

        await FadeGroups(selectedGroups, false, duration);
    }

    private List<CanvasGroup> GetSelectedGroups(
        bool dialogueText,
        bool dialoguePanel,
        bool image)
    {
        List<CanvasGroup> groups = new List<CanvasGroup>();

        if (dialogueText && dialogueTextGroup != null)
            groups.Add(dialogueTextGroup);

        if (dialoguePanel && dialoguePanelGroup != null)
            groups.Add(dialoguePanelGroup);

        if (image && imageGroup != null)
            groups.Add(imageGroup);

        return groups;
    }

    private async Task FadeGroups(
        List<CanvasGroup> groups,
        bool show,
        float duration)
    {
        if (groups.Count == 0)
            return;

        foreach (CanvasGroup group in groups)
        {
            if (show)
            {
                group.gameObject.SetActive(true);
                group.alpha = 0f;
                group.interactable = false;
                group.blocksRaycasts = false;
            }
            else
            {
                group.interactable = false;
                group.blocksRaycasts = false;
            }
        }

        if (duration <= 0f)
        {
            foreach (CanvasGroup group in groups)
            {
                group.alpha = show ? 1f : 0f;

                if (show)
                {
                    group.interactable = true;
                    group.blocksRaycasts = true;
                }
                else
                {
                    group.gameObject.SetActive(false);
                }
            }

            return;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);
            float alpha = show ? progress : 1f - progress;

            foreach (CanvasGroup group in groups)
            {
                group.alpha = alpha;
            }

            await Task.Yield();
        }

        foreach (CanvasGroup group in groups)
        {
            group.alpha = show ? 1f : 0f;

            if (show)
            {
                group.interactable = true;
                group.blocksRaycasts = true;
            }
            else
            {
                group.gameObject.SetActive(false);
            }
        }
    }

    public void ActivateTrigger(string colliderTag)
    {
        if (string.IsNullOrWhiteSpace(colliderTag))
            return;

        if (pendingTriggers.TryGetValue(colliderTag, out TaskCompletionSource<bool> completion))
        {
            completion.TrySetResult(true);
        }
        else
        {
            activatedTriggers.Add(colliderTag);
        }
    }
}