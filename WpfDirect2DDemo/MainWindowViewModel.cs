using System;
using System.Numerics;
using System.Windows.Media;
using Vortice;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using WpfDirect2DDemo.Direct2D;

namespace WpfDirect2DDemo;

internal partial class MainWindowViewModel : IDisposable
{
    public Direct2DImageSourceWrapper Direct2DImageSourceWrapper { get; } = new Direct2DImageSourceWrapper();

    private ID2D1SolidColorBrush? _gridBrush;
    private ID2D1SolidColorBrush? _borderBrush;
    private ID2D1SolidColorBrush? _fillBrush;
    private ID2D1SolidColorBrush? _accentBrush;
    private TimeSpan _lastRenderTime;
    private bool _isRendering;
    private bool _autoRenderStarted;
    private int _frameIndex;

    public MainWindowViewModel()
    {
        Direct2DImageSourceWrapper.SizeChanged += Direct2DImageSourceWrapper_SizeChanged;
        StartAutoRender();
    }

    private void Direct2DImageSourceWrapper_SizeChanged(object? sender, EventArgs e)
    {
        Render();
    }
    private void StartAutoRender()
    {
        if (_autoRenderStarted)
            return;

        CompositionTarget.Rendering += CompositionTarget_Rendering;
        _autoRenderStarted = true;
    }

    private void StopAutoRender()
    {
        if (!_autoRenderStarted)
            return;

        CompositionTarget.Rendering -= CompositionTarget_Rendering;
        _autoRenderStarted = false;
    }

    private void CompositionTarget_Rendering(object? sender, EventArgs e)
    {
        if (e is RenderingEventArgs args)
        {
            // 同一帧可能回调多次，避免重复画
            if (_lastRenderTime == args.RenderingTime)
                return;

            _lastRenderTime = args.RenderingTime;
        }

        Render();
    }
    public void Render()
    {
        if (_isRendering)
            return;

        // surface 还没设置时，不抛异常，直接跳过
        if (!Direct2DImageSourceWrapper.IsTargetReady)
            return;

        var context = Direct2DImageSourceWrapper.Context;
        if (context == null)
            return;

        _isRendering = true;

        try
        {
            Direct2DImageSourceWrapper.BeginDraw();

            try
            {
                _frameIndex++;

                EnsureBrushes(context);

                context.Transform = Matrix3x2.Identity;
                context.Clear(new Color4(0.035f, 0.045f, 0.060f, 1.0f));

                DrawGrid(context);
                DrawDemoContent(context);

                context.Transform = Matrix3x2.Identity;
            }
            finally
            {
                Direct2DImageSourceWrapper.EndDraw();
            }
        }
        finally
        {
            _isRendering = false;
        }
    }
    private void EnsureBrushes(ID2D1DeviceContext context)
    {
        if (_gridBrush != null)
            return;

        _gridBrush = context.CreateSolidColorBrush(new Color4(1.00f, 1.00f, 1.00f, 0.12f));
        _borderBrush = context.CreateSolidColorBrush(new Color4(0.30f, 0.75f, 1.00f, 1.00f));
        _fillBrush = context.CreateSolidColorBrush(new Color4(0.10f, 0.48f, 0.95f, 0.35f));
        _accentBrush = context.CreateSolidColorBrush(new Color4(1.00f, 0.72f, 0.25f, 1.00f));
    }

    private void DrawGrid(ID2D1DeviceContext context)
    {
        float width = Direct2DImageSourceWrapper.Width;
        float height = Direct2DImageSourceWrapper.Height;

        if (width <= 0 || height <= 0 || _gridBrush == null)
            return;

        const float gridSize = 40.0f;

        for (float x = 0.5f; x < width; x += gridSize)
        {
            context.DrawLine(
                new Vector2(x, 0.0f),
                new Vector2(x, height),
                _gridBrush,
                1.0f);
        }

        for (float y = 0.5f; y < height; y += gridSize)
        {
            context.DrawLine(
                new Vector2(0.0f, y),
                new Vector2(width, y),
                _gridBrush,
                1.0f);
        }
    }

    private void DrawDemoContent(ID2D1DeviceContext context)
    {
        if (_borderBrush == null || _fillBrush == null || _accentBrush == null)
            return;

        float width = Direct2DImageSourceWrapper.Width;
        float height = Direct2DImageSourceWrapper.Height;

        if (width <= 0 || height <= 0)
            return;

        Vector2 center = new Vector2(width * 0.5f, height * 0.5f);

        float angle = _frameIndex * 0.025f;
        float scale = 1.0f + (float)Math.Sin(_frameIndex * 0.015f) * 0.08f;

        Matrix3x2 transform =
            Matrix3x2.CreateScale(scale, center) *
            Matrix3x2.CreateRotation(angle * 0.35f, center);

        context.Transform = transform;

        float boxWidth = Math.Min(420.0f, width * 0.55f);
        float boxHeight = Math.Min(260.0f, height * 0.45f);

        float left = center.X - boxWidth * 0.5f;
        float top = center.Y - boxHeight * 0.5f;
        float right = center.X + boxWidth * 0.5f;
        float bottom = center.Y + boxHeight * 0.5f;

        RawRectF rect = new RawRectF(left, top, right, bottom);

        context.FillRectangle(rect, _fillBrush);
        context.DrawRectangle(rect, _borderBrush, 3.0f);

        context.DrawLine(
            new Vector2(left, top),
            new Vector2(right, bottom),
            _accentBrush,
            3.0f);

        context.DrawLine(
            new Vector2(right, top),
            new Vector2(left, bottom),
            _accentBrush,
            3.0f);

        float cx = center.X + (float)Math.Sin(_frameIndex * 0.05f) * boxWidth * 0.35f;
        float cy = center.Y + (float)Math.Cos(_frameIndex * 0.05f) * boxHeight * 0.25f;

        RawRectF marker = new RawRectF(
            cx - 14.0f,
            cy - 14.0f,
            cx + 14.0f,
            cy + 14.0f);

        context.FillRectangle(marker, _accentBrush);
    }

    private void ReleaseBrushes()
    {
        _gridBrush?.Dispose();
        _gridBrush = null;

        _borderBrush?.Dispose();
        _borderBrush = null;

        _fillBrush?.Dispose();
        _fillBrush = null;

        _accentBrush?.Dispose();
        _accentBrush = null;
    }

    public void Dispose()
    {
        Direct2DImageSourceWrapper.SizeChanged -= Direct2DImageSourceWrapper_SizeChanged;

        ReleaseBrushes();
        Direct2DImageSourceWrapper.Dispose();
    }
}