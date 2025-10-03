using BlazorR508.Models;
using BlazorR508.Service;

namespace BlazorR508.ViewModels;

public class GenericPageViewModel<TItem> where TItem : class, IModels, new()
{
    private readonly IService<TItem> _dataService;

    public List<TItem>? Items { get; private set; }
    public TItem CurrentItem { get; private set; } = new();
    public string CurrentName { get; set; } = string.Empty;
    public bool IsEditing { get; private set; }

    private Func<TItem, string>? _getName;
    private Action<TItem, string>? _setName;

    public GenericPageViewModel(IService<TItem> dataService)
    {
        _dataService = dataService;
    }

    public async Task InitializeAsync(Func<TItem, string> getName, Action<TItem, string> setName)
    {
        _getName = getName;
        _setName = setName;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Items = (await _dataService.GetAllAsync()).ToList();
    }

    public async Task AddItemAsync()
    {
        if (!string.IsNullOrWhiteSpace(CurrentName) && _setName != null)
        {
            _setName(CurrentItem, CurrentName);
            await _dataService.CreateAsync(CurrentItem);

            ResetForm();
            await LoadAsync();
        }
    }

    public void EditItem(TItem item, Func<TItem, string> getName, Action<TItem, string> setName)
    {
        CurrentItem = new TItem();
        _setName = setName;
        _getName = getName;

        CurrentItem = item;
        CurrentName = getName(item);
        IsEditing = true;
    }

    public async Task UpdateItemAsync()
    {
        if (CurrentItem.GetId() != 0 && !string.IsNullOrWhiteSpace(CurrentName) && _setName != null)
        {
            _setName(CurrentItem, CurrentName);
            await _dataService.UpdateAsync(CurrentItem.GetId(), CurrentItem);

            ResetForm();
            await LoadAsync();
        }
    }

    public async Task DeleteItemAsync(int id)
    {
        await _dataService.DeleteAsync(id);
        await LoadAsync();
    }

    public void CancelEdit() => ResetForm();

    private void ResetForm()
    {
        CurrentItem = new TItem();
        CurrentName = string.Empty;
        IsEditing = false;
    }
}