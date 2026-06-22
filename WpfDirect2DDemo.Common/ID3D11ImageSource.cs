namespace WpfDirect2DDemo.Common;

public interface ID3D11ImageSource
{
    int SurfaceWidth { get; }
    int SurfaceHeight { get; }
    void SetSurface(nint surface9Ptr);
    void Invalidate();
    void Invalidate(IntRect dirtyRect);

}
