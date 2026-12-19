using Expense_Tracker.Models;
using Expense_Tracker.Services;

namespace Expense_Tracker.Views;

public sealed class CategoryChoice
{
    public Category Category { get; init; } = new();
    public string Name => Category.Name;
    public string FaIcon => Category.FaIcon;
    public string IconTint => Category.IconTint;
    public string IconAccentColor => Category.IconAccentColor;
    public bool IsSelected { get; init; }
    public string CardBg => IsSelected ? "#EFF6FF" : "#F8FAFC";
    public string CardBorder => IsSelected ? "#2563EB" : "#E4E9F2";
}

public partial class AddTransactionPage : ContentPage
{
    private readonly IApiService _apiService;
    private string _currentType = "expense";
    private List<Category> _allCategories = new();
    private Category? _selectedCategory;
    private bool _isAddingQuickCategory = false;

    public AddTransactionPage() : this(new ApiService())
    {
    }

    public AddTransactionPage(IApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
        PickerDate.Date = DateTime.Now;
        PickerPayment.SelectedIndex = 0; // UPI
        UpdateSelectedCategoryDisplay();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCategoriesAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            var res = await _apiService.GetCategoriesAsync();
            if (res != null && res.Success && res.Data != null)
            {
                _allCategories = res.Data;
                SyncSelectedCategoryForType();
            }
        }
        catch
        {
            // Ignore error
        }
    }

    private List<Category> GetCategoriesForCurrentType()
    {
        return _allCategories
            .Where(c => c.Type.Equals(_currentType, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private void SyncSelectedCategoryForType()
    {
        var filtered = GetCategoriesForCurrentType();

        if (_selectedCategory == null || !filtered.Any(c => c.Name.Equals(_selectedCategory.Name, StringComparison.OrdinalIgnoreCase)))
        {
            _selectedCategory = filtered.FirstOrDefault();
        }

        UpdateSelectedCategoryDisplay();

        if (CategoryPopupOverlay.IsVisible)
        {
            RefreshPopupCategories();
        }
    }

    private void UpdateSelectedCategoryDisplay()
    {
        var textMain = (Color)Application.Current!.Resources["TextMain"];
        var textDim = (Color)Application.Current.Resources["TextDim"];
        var accentSoft = (Color)Application.Current.Resources["AccentSoft"];
        var accentPrimary = (Color)Application.Current.Resources["AccentPrimary"];

        var typeLabel = _currentType == "expense" ? "Expense category" : "Income category";

        if (_selectedCategory != null)
        {
            LblSelectedCategory.Text = _selectedCategory.Name;
            LblSelectedCategory.TextColor = textMain;
            LblSelectedCategorySub.Text = typeLabel;
            LblSelectedCatIcon.Text = _selectedCategory.FaIcon;
            SelectedCatIconBorder.BackgroundColor = Color.FromArgb(_selectedCategory.IconTint);
            LblSelectedCatIcon.TextColor = Color.FromArgb(_selectedCategory.IconAccentColor);
        }
        else
        {
            LblSelectedCategory.Text = "Select category";
            LblSelectedCategory.TextColor = textDim;
            LblSelectedCategorySub.Text = $"Tap to choose {typeLabel.ToLowerInvariant()}";
            LblSelectedCatIcon.Text = "\uf02c";
            SelectedCatIconBorder.BackgroundColor = accentSoft;
            LblSelectedCatIcon.TextColor = accentPrimary;
        }
    }

    private void OnTypeExpenseTapped(object sender, TappedEventArgs e)
    {
        _currentType = "expense";
        var negative = (Color)Application.Current!.Resources["Negative"];
        var textSub = (Color)Application.Current.Resources["TextSub"];

        BtnTypeExpense.BackgroundColor = negative;
        LblTypeExpenseIcon.TextColor = Colors.White;
        LblTypeExpenseText.TextColor = Colors.White;

        BtnTypeIncome.BackgroundColor = Colors.Transparent;
        LblTypeIncomeIcon.TextColor = textSub;
        LblTypeIncomeText.TextColor = textSub;

        SyncSelectedCategoryForType();
    }

    private void OnTypeIncomeTapped(object sender, TappedEventArgs e)
    {
        _currentType = "income";
        var positive = (Color)Application.Current!.Resources["Positive"];
        var textSub = (Color)Application.Current.Resources["TextSub"];

        BtnTypeIncome.BackgroundColor = positive;
        LblTypeIncomeIcon.TextColor = Colors.White;
        LblTypeIncomeText.TextColor = Colors.White;

        BtnTypeExpense.BackgroundColor = Colors.Transparent;
        LblTypeExpenseIcon.TextColor = textSub;
        LblTypeExpenseText.TextColor = textSub;

        SyncSelectedCategoryForType();
    }

    private async void OnOpenCategoryPopupTapped(object sender, TappedEventArgs e)
    {
        TxtCatPopupSearch.Text = string.Empty;
        BtnClearCatSearch.IsVisible = false;
        QuickAddCatPanel.IsVisible = false;
        BtnToggleQuickAddCat.IsVisible = true;
        TxtQuickCatName.Text = string.Empty;
        LblQuickCatError.IsVisible = false;

        LblCatPopupSubtitle.Text = _currentType == "expense"
            ? "Choose an expense category"
            : "Choose an income category";

        RefreshPopupCategories();

        CategoryPopupOverlay.Opacity = 0;
        CategoryPopupCard.Scale = 0.92;
        CategoryPopupOverlay.IsVisible = true;

        await Task.WhenAll(
            CategoryPopupOverlay.FadeTo(1, 180, Easing.CubicOut),
            CategoryPopupCard.ScaleTo(1, 200, Easing.CubicOut)
        );
    }

    private void RefreshPopupCategories()
    {
        var query = (TxtCatPopupSearch.Text ?? string.Empty).Trim();
        var filtered = GetCategoriesForCurrentType()
            .Where(c => string.IsNullOrEmpty(query) || c.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Select(c => new CategoryChoice
            {
                Category = c,
                IsSelected = _selectedCategory != null && c.Name.Equals(_selectedCategory.Name, StringComparison.OrdinalIgnoreCase)
            })
            .ToList();

        CvCategoryOptions.ItemsSource = filtered;
    }

    private void OnCatPopupSearchChanged(object sender, TextChangedEventArgs e)
    {
        BtnClearCatSearch.IsVisible = !string.IsNullOrEmpty(e.NewTextValue);
        RefreshPopupCategories();
    }

    private void OnClearCatPopupSearchClicked(object sender, EventArgs e)
    {
        TxtCatPopupSearch.Text = string.Empty;
        BtnClearCatSearch.IsVisible = false;
        RefreshPopupCategories();
    }

    private async void OnCategoryTileTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is CategoryChoice choice)
        {
            _selectedCategory = choice.Category;
            UpdateSelectedCategoryDisplay();
            await CloseCategoryPopupAsync();
        }
    }

    private async void OnCloseCategoryPopupClicked(object sender, EventArgs e)
    {
        await CloseCategoryPopupAsync();
    }

    private async void OnCategoryBackdropTapped(object sender, TappedEventArgs e)
    {
        if (!_isAddingQuickCategory)
        {
            await CloseCategoryPopupAsync();
        }
    }

    private async Task CloseCategoryPopupAsync()
    {
        TxtCatPopupSearch.Unfocus();
        TxtQuickCatName.Unfocus();

        await Task.WhenAll(
            CategoryPopupOverlay.FadeTo(0, 140, Easing.CubicIn),
            CategoryPopupCard.ScaleTo(0.94, 140, Easing.CubicIn)
        );

        CategoryPopupOverlay.IsVisible = false;
    }

    private void OnToggleQuickAddCatTapped(object sender, TappedEventArgs e)
    {
        BtnToggleQuickAddCat.IsVisible = false;
        QuickAddCatPanel.IsVisible = true;
        LblQuickCatError.IsVisible = false;
        TxtQuickCatName.Focus();
    }

    private async void OnQuickAddCatSaveClicked(object sender, EventArgs e)
    {
        if (_isAddingQuickCategory) return;

        var name = (TxtQuickCatName.Text ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            LblQuickCatError.Text = "Please enter a category name.";
            LblQuickCatError.IsVisible = true;
            return;
        }

        _isAddingQuickCategory = true;
        BtnQuickAddSave.IsEnabled = false;
        BtnQuickAddSave.Text = "...";
        LblQuickCatError.IsVisible = false;

        try
        {
            var res = await _apiService.CreateCategoryAsync(new CreateCategoryRequest
            {
                Name = name,
                Type = _currentType
            });

            if (res != null && res.Success)
            {
                await LoadCategoriesAsync();
                _selectedCategory = _allCategories.FirstOrDefault(c =>
                    c.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                    c.Type.Equals(_currentType, StringComparison.OrdinalIgnoreCase))
                    ?? new Category { Name = name, Type = _currentType };

                UpdateSelectedCategoryDisplay();
                await CloseCategoryPopupAsync();
            }
            else
            {
                LblQuickCatError.Text = res?.Message ?? "Could not create category.";
                LblQuickCatError.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            LblQuickCatError.Text = $"Error: {ex.Message}";
            LblQuickCatError.IsVisible = true;
        }
        finally
        {
            _isAddingQuickCategory = false;
            BtnQuickAddSave.IsEnabled = true;
            BtnQuickAddSave.Text = "Add";
        }
    }

    private void OnQuickAmountClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && decimal.TryParse(btn.CommandParameter?.ToString(), out var addVal))
        {
            decimal.TryParse(TxtAmount.Text?.Trim(), out var curr);
            TxtAmount.Text = (curr + addVal).ToString("0.##");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var title = TxtTitle.Text?.Trim() ?? string.Empty;
        var amountText = TxtAmount.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title) || title.Length < 2)
        {
            await DisplayAlert("Validation", "Please enter a valid title (at least 2 characters).", "OK");
            return;
        }

        if (!decimal.TryParse(amountText, out var amount) || amount <= 0)
        {
            await DisplayAlert("Validation", "Please enter a valid positive amount.", "OK");
            return;
        }

        string? category = _selectedCategory?.Name;
        if (string.IsNullOrWhiteSpace(category))
        {
            await DisplayAlert("Validation", "Please select a category.", "OK");
            return;
        }

        var payment = PickerPayment.SelectedIndex >= 0 ? (string)PickerPayment.SelectedItem : "UPI";

        BtnSave.IsEnabled = false;

        try
        {
            var req = new CreateTransactionRequest
            {
                Title = title,
                Amount = amount,
                Type = _currentType,
                CategoryName = category,
                Date = PickerDate.Date,
                PaymentMethod = payment,
                Notes = TxtNotes.Text?.Trim()
            };

            var res = await _apiService.CreateTransactionAsync(req);
            if (res != null && res.Success)
            {
                await DisplayAlert("Success", "Transaction recorded successfully.", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", res?.Message ?? "Failed to save transaction.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not save transaction: {ex.Message}", "OK");
        }
        finally
        {
            BtnSave.IsEnabled = true;
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
