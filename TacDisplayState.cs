namespace PanelLoop.Core.Tac;

public sealed class TacDisplayState
{
    public int Width { get; set; } = -1;

    public int Height { get; set; } = -1;

    public int Dpi { get; set; } = -1;

    public int FrameRate { get; set; } = -1;

    public int DefaultFrameRate { get; set; } = -1;

    public int MaxFrameRate { get; set; } = -1;

    public bool VulkanPreferred { get; set; }

    public int RenderMode { get; set; }

    public bool AutoSize { get; set; }

    public bool Pinned =>
        Width > 0 &&
        Height > 0 &&
        Dpi > 0 &&
        !AutoSize &&
        MaxFrameRate >= 240;
}
