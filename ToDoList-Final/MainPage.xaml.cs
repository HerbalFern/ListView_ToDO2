using System.Collections.ObjectModel; 

namespace ToDoList_Final;

public partial class MainPage : ContentPage
{
    int idcnt = 1;
    public ObservableCollection<Todoitems> items { get; set; } = new();
        
    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }
    
    private void Addbtn_OnClicked(object? sender, EventArgs e)
    {
        var rtitle = EnterTitle.Text?.Trim();
        var deets = EnterDeets.Text?.Trim();

        items.Add(new Todoitems { id = idcnt++, title = rtitle, deets = deets });
        EnterTitle.Text = String.Empty;
        EnterDeets.Text = String.Empty;
        // throw new NotImplementedException();
    }

    private async void editbtn_OnClicked(object? sender, EventArgs e)
    {
        var btn = sender as Button;
        if (btn == null) return;
        
        var item = btn.CommandParameter as Todoitems;
        if (item == null) return;    
        
        var titleres = await DisplayPromptAsync(title: "Edit", 
            message: "Wanna Edit the Title?", 
            initialValue: item.title, 
            placeholder: "Enter New Title", 
            accept: "Save", 
            cancel: "Cancel");
        
        if (titleres == null) return;
        
        var detailres = await DisplayPromptAsync(title: "Edit", 
            message: "Wanna Edit the Details?", 
            initialValue: item.deets, 
            placeholder: "Enter New Details", 
            accept: "Save", 
            cancel: "Cancel");
        
        if (detailres == null) return;
        var res1 = titleres.Trim(); // should be for the title
        var res2 = detailres.Trim(); // details

        int idx = items.IndexOf(item);
        if (idx >= 0)
        {
            items[idx] = new Todoitems
            {
                id = item.id,
                title = res1,
                deets = res2,
                isComplete = item.isComplete
            };
        }
    }
    
    
    private async void deletebtn_OnClicked(object? sender, EventArgs e)
    {
        var btn = sender as Button;
        if (btn == null) return;
        
        var item = btn.CommandParameter as Todoitems;
        if (item == null) return;
         
        bool confirm = await DisplayAlert("Delete?", "Are you sure?", "Yes", "No");
        if (confirm) items.Remove(item);
    }
}