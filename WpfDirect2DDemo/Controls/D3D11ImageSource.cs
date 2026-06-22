using System.Windows;
using System.Windows.Interop;
using WpfDirect2DDemo.Common;

namespace WpfDirect2DDemo.Controls;


public sealed class D3D11ImageSource : D3DImage, IDisposable, ID3D11ImageSource
{
    private IntPtr _surface9Ptr;
    private int _surfaceWidth;
    private int _surfaceHeight;
    private bool _hasBackBuffer;
    private bool _disposed;

    public int SurfaceWidth => _surfaceWidth;
    public int SurfaceHeight => _surfaceHeight;

    public void SetSurface(nint surface9Ptr)
    {
        ThrowIfDisposed();

        if (_surface9Ptr == surface9Ptr)
            return;

        _surface9Ptr = surface9Ptr;

        Lock();
        try
        {
            if (surface9Ptr == IntPtr.Zero)
            {
                SetBackBuffer(D3DResourceType.IDirect3DSurface9, IntPtr.Zero);
                _hasBackBuffer = false;
            }
            else
            {
                SetBackBuffer(D3DResourceType.IDirect3DSurface9, surface9Ptr);
                _hasBackBuffer = true;
            }
        }
        finally
        {
            Unlock();
        }
    }

    public void SetSize(int width, int height)
    {
        ThrowIfDisposed();

        if (width <= 0 || height <= 0)
            return;

        if (_surfaceWidth == width && _surfaceHeight == height)
            return;

        _surfaceWidth = width;
        _surfaceHeight = height;
    }

    public void SetSurface(nint surface9Ptr, int width, int height)
    {
        SetSize(width, height);
        SetSurface(surface9Ptr);
    }

    public void Invalidate()
    {
        if (!_hasBackBuffer)
            return;

        if (_surfaceWidth <= 0 || _surfaceHeight <= 0)
            return;

        Lock();
        try
        {
            AddDirtyRect(new Int32Rect(0, 0, _surfaceWidth, _surfaceHeight));
        }
        finally
        {
            Unlock();
        }
    }

    public void Invalidate(IntRect dirtyRect)
    {
        Invalidate(new Int32Rect(dirtyRect.X, dirtyRect.Y, dirtyRect.Width, dirtyRect.Height));
    }

    public void Invalidate(Int32Rect dirtyRect)
    {
        if (!_hasBackBuffer)
            return;

        if (_surfaceWidth <= 0 || _surfaceHeight <= 0)
            return;

        if (dirtyRect.Width <= 0 || dirtyRect.Height <= 0)
            return;

        Lock();
        try
        {
            AddDirtyRect(dirtyRect);
        }
        finally
        {
            Unlock();
        }
    }

    public void Detach()
    {
        if (_disposed)
            return;

        Lock();
        try
        {
            SetBackBuffer(D3DResourceType.IDirect3DSurface9, IntPtr.Zero);
        }
        finally
        {
            Unlock();
        }

        _surface9Ptr = IntPtr.Zero;
        _surfaceWidth = 0;
        _surfaceHeight = 0;
        _hasBackBuffer = false;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        Detach();
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(D3D11ImageSource));
    }
}
