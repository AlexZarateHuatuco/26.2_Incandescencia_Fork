using System;
using Unity.GraphToolkit.Editor;

[Serializable]
public class HideUINode : GenericNode
{
    public const string DIALOGUE_TEXT_PORT = "Dialogue Text";
    public const string DIALOGUE_PANEL_PORT = "Dialogue Panel";
    public const string IMAGE_PORT = "Image";
    public const string FADE_DURATION_PORT = "Fade Duration";

    protected override void OnDefinePorts(IPortDefinitionContext context)
    {
        context.AddInputPort(INPUT_PORT_NAME).Build();

        context.AddInputPort<bool>(DIALOGUE_TEXT_PORT).Build();
        context.AddInputPort<bool>(DIALOGUE_PANEL_PORT).Build();
        context.AddInputPort<bool>(IMAGE_PORT).Build();

        context.AddInputPort<float>(FADE_DURATION_PORT).Build();

        context.AddOutputPort(OUTPUT_PORT_NAME).Build();
    }
}