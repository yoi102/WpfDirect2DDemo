using System.Windows;
using System.Windows.Controls;
using WpfDirect2DDemo.Direct2D;

namespace WpfDirect2DDemo.Controls;

/// <summary>
/// D3DCanvas.xaml 的交互逻辑
/// </summary>
public partial class D3DCanvas : Image
{
    public D3DCanvas()
    {
        InitializeComponent();

        Loaded += CadCanvas_Loaded;
        SizeChanged += CadCanvas_SizeChanged;
        Unloaded += CadCanvas_Unloaded;
        MouseDown += CadCanvas_MouseDown;
    }

    private void CadCanvas_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
    }

    private void CadCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        d3d11ImageSource.SetSize((int)ActualWidth, (int)ActualHeight);
        Direct2DImageSourceWrapper?.SetSize((int)ActualWidth, (int)ActualHeight);
    }

    private void CadCanvas_Loaded(object sender, RoutedEventArgs e)
    {
        InvalidateArrange();

        d3d11ImageSource.SetSize((int)ActualWidth, (int)ActualHeight);
        Direct2DImageSourceWrapper?.SetSize((int)ActualWidth, (int)ActualHeight);
    }

    private void CadCanvas_Unloaded(object sender, RoutedEventArgs e)
    {
        d3d11ImageSource.Dispose();
    }

    public Direct2DImageSourceWrapper Direct2DImageSourceWrapper
    {
        get { return (Direct2DImageSourceWrapper)GetValue(Direct2DImageSourceWrapperProperty); }
        set { SetValue(Direct2DImageSourceWrapperProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Direct2DImageSourceWrapper.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty Direct2DImageSourceWrapperProperty =
        DependencyProperty.Register(nameof(Direct2DImageSourceWrapper), typeof(Direct2DImageSourceWrapper), typeof(D3DCanvas), new PropertyMetadata(null, OnDirect2DImageSourceWrapperChanged));

    private static void OnDirect2DImageSourceWrapperChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not D3DCanvas cadCanvas)
            return;

        if (e.NewValue is Direct2DImageSourceWrapper newRender)
        {
            newRender.SetTarget(cadCanvas.d3d11ImageSource);
            newRender.SetSize((int)cadCanvas.ActualWidth, (int)cadCanvas.ActualHeight);
        }
    }
}