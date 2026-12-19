using Expense_Tracker.Models;
using Expense_Tracker.Services;

namespace Expense_Tracker.Views;

public partial class CategoriesPage : ContentPage
{
    private readonly IApiService _apiService;
    private List<Category> _allCategories = new();
    private string? _currentType = null;
    private string _popupSelectedType = "expense";
    private bool _isSavingCategory = false;

    public CategoriesPage() : this(new ApiService())
    {
    }

    public CategoriesPage(IApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCategoriesAsync();
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadCategoriesAsync();
        Refresher.IsRefreshing = false;
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            var res = await _apiService.GetCategoriesAsync();
            if (res != null && res.Success && res.Data != null)
            {
                _allCategories = res.Data;
                ApplyFiltersAndSummary();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not load categories: {ex.Message}", "OK");
        }
    }

    private void ApplyFiltersAndSummary()
    {
        var search = (TxtSearch.Text ?? string.Empty).Trim();

        IEnumerable<Category> filtered = _allCategories;

        if (!string.IsNullOrWhiteSpace(_currentType))
        {
            filtered = filtered.Where(c => c.Type.Equals(_currentType, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            filtered = filtered.Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var filteredList = filtered.ToList();
        CvCategories.ItemsSource = filteredList;

        var totalVolume = filteredList.Sum(c => c.TotalAmount);
        var expenseCount = _allCategories.Count(c => c.IsExpense);
        var incomeCount = _allCategories.Count(c => !c.IsExpense);

        LblCatCount.Text = filteredList.Count == 1 ? "1 category" : $"{filteredList.Count} categories";
        LblTotalVolume.Text = $"₹{totalVolume:N0}";
        LblExpenseCatSummary.Text = expenseCount == 1 ? "1 group" : $"{expenseCount} groups";
        LblIncomeCatSummary.Text = incomeCount == 1 ? "1 group" : $"{incomeCount} groups";
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        BtnClearSearch.IsVisible = !string.IsNullOrEmpty(e.NewTextValue);
        ApplyFiltersAndSummary();
    }

    private void OnClearSearchClicked(object sender, EventArgs e)
    {
        TxtSearch.Text = string.Empty;
        BtnClearSearch.IsVisible = false;
        ApplyFiltersAndSummary();
    }

    private void OnFilterAllClicked(object sender, EventArgs e)
    {
        _currentType = null;
        UpdateFilterTabStyles(BtnFilterAll);
        ApplyFiltersAndSummary();
    }

    private void OnFilterExpenseClicked(object sender, EventArgs e)
    {
        _currentType = "expense";
        UpdateFilterTabStyles(BtnFilterExpense);
        ApplyFiltersAndSummary();
    }

    private void OnFilterIncomeClicked(object sender, EventArgs e)
    {
        _currentType = "income";
        UpdateFilterTabStyles(BtnFilterIncome);
        ApplyFiltersAndSummary();
    }

    private void UpdateFilterTabStyles(Button activeButton)
    {
        var surfaceCard = (Color)Application.Current!.Resources["SurfaceCard"];
        var accent = (Color)Application.Current.Resources["AccentPrimary"];
        var textSub = (Color)Application.Current.Resources["TextSub"];

        var tabs = new[] { BtnFilterAll, BtnFilterExpense, BtnFilterIncome };
        foreach (var tab in tabs)
        {
            bool isActive = tab == activeButton;
            tab.BackgroundColor = isActive ? surfaceCard : Colors.Transparent;
            tab.TextColor = isActive ? accent : textSub;
            tab.FontAttributes = isActive ? FontAttributes.Bold : FontAttributes.None;
        }
    }

    private async void OnOpenAddPopupTapped(object sender, TappedEventArgs e)
    {
        await OpenAddPopupAsync();
    }

    private async Task OpenAddPopupAsync()
    {
        TxtNewCategoryName.Text = string.Empty;
        LblPopupError.IsVisible = false;
        _popupSelectedType = string.Equals(_currentType, "income", StringComparison.OrdinalIgnoreCase)
            ? "income"
            : "expense";

        UpdatePopupTypeStyles();
        UpdatePopupPreview();

        AddCategoryPopupOverlay.Opacity = 0;
        AddCategoryPopupCard.Scale = 0.92;
        AddCategoryPopupOverlay.IsVisible = true;

        await Task.WhenAll(
            AddCategoryPopupOverlay.FadeTo(1, 180, Easing.CubicOut),
            AddCategoryPopupCard.ScaleTo(1, 200, Easing.CubicOut)
        );

        TxtNewCategoryName.Focus();
    }

    private async void OnCloseAddPopupClicked(object sender, EventArgs e)
    {
        await CloseAddPopupAsync();
    }

    private async void OnBackdropTapped(object sender, TappedEventArgs e)
    {
        if (!_isSavingCategory)
        {
            await CloseAddPopupAsync();
        }
    }

    private async Task CloseAddPopupAsync()
    {
        TxtNewCategoryName.Unfocus();

        await Task.WhenAll(
            AddCategoryPopupOverlay.FadeTo(0, 140, Easing.CubicIn),
            AddCategoryPopupCard.ScaleTo(0.94, 140, Easing.CubicIn)
        );

        AddCategoryPopupOverlay.IsVisible = false;
    }

    private void OnPopupTypeExpenseClicked(object sender, EventArgs e)
    {
        _popupSelectedType = "expense";
        UpdatePopupTypeStyles();
        UpdatePopupPreview();
    }

    private void OnPopupTypeIncomeClicked(object sender, EventArgs e)
    {
        _popupSelectedType = "income";
        UpdatePopupTypeStyles();
        UpdatePopupPreview();
    }

    private void UpdatePopupTypeStyles()
    {
        var negative = (Color)Application.Current!.Resources["Negative"];
        var positive = (Color)Application.Current.Resources["Positive"];
        var textSub = (Color)Application.Current.Resources["TextSub"];

        bool isExpense = _popupSelectedType == "expense";

        BtnPopupTypeExpense.BackgroundColor = isExpense ? negative : Colors.Transparent;
        BtnPopupTypeExpense.TextColor = isExpense ? Colors.White : textSub;
        BtnPopupTypeExpense.FontAttributes = isExpense ? FontAttributes.Bold : FontAttributes.None;

        BtnPopupTypeIncome.BackgroundColor = !isExpense ? positive : Colors.Transparent;
        BtnPopupTypeIncome.TextColor = !isExpense ? Colors.White : textSub;
        BtnPopupTypeIncome.FontAttributes = !isExpense ? FontAttributes.Bold : FontAttributes.None;

        PreviewBadgeBorder.BackgroundColor = isExpense ? Color.FromArgb("#FFF1F2") : Color.FromArgb("#ECFDF5");
        LblPreviewType.Text = isExpense ? "EXPENSE" : "INCOME";
        LblPreviewType.TextColor = isExpense ? negative : positive;
    }

    private void OnNewCategoryNameChanged(object sender, TextChangedEventArgs e)
    {
        LblPopupError.IsVisible = false;
        UpdatePopupPreview();
    }

    private void OnSuggestionChipClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: string param })
        {
            var parts = param.Split('|');
            if (parts.Length >= 1)
            {
                TxtNewCategoryName.Text = parts[0];
            }
            if (parts.Length >= 2)
            {
                _popupSelectedType = parts[1];
                UpdatePopupTypeStyles();
            }
            LblPopupError.IsVisible = false;
            UpdatePopupPreview();
        }
    }

    private void UpdatePopupPreview()
    {
        var name = (TxtNewCategoryName.Text ?? string.Empty).Trim();
        var displayName = string.IsNullOrEmpty(name) ? "New Category" : name;

        LblPreviewName.Text = displayName;
        LblPreviewIcon.Text = Category.GetFaIcon(name);
        PreviewIconBorder.BackgroundColor = Color.FromArgb(Category.GetIconTint(name));
        LblPreviewIcon.TextColor = Color.FromArgb(Category.GetIconAccentColor(name));
    }

    private void OnPopupEntryCompleted(object sender, EventArgs e)
    {
        OnSaveCategoryClicked(sender, e);
    }

    private async void OnSaveCategoryClicked(object sender, EventArgs e)
    {
        if (_isSavingCategory) return;

        var name = (TxtNewCategoryName.Text ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            LblPopupError.Text = "Please enter a category name.";
            LblPopupError.IsVisible = true;
            return;
        }

        _isSavingCategory = true;
        BtnSaveCategory.IsEnabled = false;
        BtnSaveCategory.Text = "Saving...";
        LblPopupError.IsVisible = false;

        try
        {
            var req = new CreateCategoryRequest
            {
                Name = name,
                Type = _popupSelectedType
            };

            var res = await _apiService.CreateCategoryAsync(req);
            if (res != null && res.Success)
            {
                await CloseAddPopupAsync();
                await LoadCategoriesAsync();
            }
            else
            {
                LblPopupError.Text = res?.Message ?? "Could not create category.";
                LblPopupError.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            LblPopupError.Text = $"Error: {ex.Message}";
            LblPopupError.IsVisible = true;
        }
        finally
        {
            _isSavingCategory = false;
            BtnSaveCategory.IsEnabled = true;
            BtnSaveCategory.Text = "Save Category";
        }
    }

    private async void OnDeleteCategoryClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: Category cat })
        {
            bool confirm = await DisplayAlert("Delete Category?", $"Are you sure you want to remove '{cat.Name}'?", "Delete", "Cancel");
            if (confirm)
            {
                var res = await _apiService.DeleteCategoryAsync(cat.Id);
                if (res != null && res.Success)
                {
                    await LoadCategoriesAsync();
                }
                else
                {
                    await DisplayAlert("Notice", res?.Message ?? "Category cannot be deleted.", "OK");
                }
            }
        }
    }
}
