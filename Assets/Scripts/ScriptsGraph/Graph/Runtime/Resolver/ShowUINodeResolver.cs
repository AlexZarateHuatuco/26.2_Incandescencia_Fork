using System.Threading.Tasks;

public class ShowUINodeResolver : INodeResolver<ShowUIRuntimeNode>
{
    public async Task Resolve(DialogController controller, ShowUIRuntimeNode node)
    {
        await controller.ShowUI(node.dialogueText, node.dialoguePanel, node.image, node.fadeDuration);
    }
}