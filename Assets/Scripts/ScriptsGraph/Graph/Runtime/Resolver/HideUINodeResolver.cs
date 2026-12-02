using System.Threading.Tasks;

public class HideUINodeResolver : INodeResolver<HideUIRuntimeNode>
{
    public async Task Resolve(DialogController controller, HideUIRuntimeNode node)
    {
        await controller.HideUI(node.dialogueText, node.dialoguePanel, node.image, node.fadeDuration);
    }
}