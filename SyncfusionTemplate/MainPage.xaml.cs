using Microsoft.Maui.Controls;
using Syncfusion.Maui.Toolkit.BottomSheet;

namespace SyncfusionTemplate;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void BtnAbrir_Clicked(object sender, EventArgs e)
    {
        if(MyBottomSheet != null) MyBottomSheet.IsOpen = true;
        
    }

    private void FecharBottomSheet_Clicked(object sender, EventArgs e)
    {
        if (MyBottomSheet != null) MyBottomSheet.IsOpen = false;

    }

    private void MyBottomSheet_StateChanged(object sender, StateChangedEventArgs e)
    {
        if (MyBottomSheet.State == BottomSheetState.Collapsed) MyBottomSheet.IsOpen = false;
    }
}
