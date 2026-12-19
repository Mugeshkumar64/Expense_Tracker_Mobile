using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Expense_Tracker.Models;

namespace Expense_Tracker.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public static string DefaultBaseUrl => AppConfigService.GetDefaultBaseUrl();

    public string BaseUrl
    {
        get => NormalizeBaseUrl(Preferences.Default.Get("ApiBaseUrl", DefaultBaseUrl));
        set
        {
            var url = NormalizeBaseUrl(value);
            Preferences.Default.Set("ApiBaseUrl", url);
            _httpClient.BaseAddress = new Uri(url);
            Debug.WriteLine($"[API] Updated BaseUrl: {url}");
        }
    }

    private static string NormalizeBaseUrl(string value)
    {
        var url = value.Trim();
        if (url.EndsWith("/index.html", StringComparison.OrdinalIgnoreCase))
            url = url[..^"/index.html".Length];
        else if (url.EndsWith("/swagger", StringComparison.OrdinalIgnoreCase))
            url = url[..^"/swagger".Length];

        if (!url.EndsWith('/')) url += "/";
        return url;
    }

    public ApiService()
    {
        var baseUrl = BaseUrl;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
        };

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        Debug.WriteLine($"[API] Initialized ApiService with BaseUrl: {baseUrl}");
    }

    // Auth
    public async Task<ApiResponse<UserDto>?> RegisterAsync(RegisterRequest request) =>
        await PostAsync<RegisterRequest, UserDto>("api/auth/register", request);

    public async Task<ApiResponse<UserDto>?> LoginAsync(LoginRequest request) =>
        await PostAsync<LoginRequest, UserDto>("api/auth/login", request);

    public async Task<ApiResponse<UserDto>?> GetCurrentUserAsync(string email) =>
        await GetAsync<UserDto>($"api/auth/me?email={Uri.EscapeDataString(email)}");

    // Dashboard
    public async Task<ApiResponse<DashboardSummary>?> GetDashboardSummaryAsync() =>
        await GetAsync<DashboardSummary>("api/dashboard/summary");

    // Transactions
    public async Task<ApiResponse<List<Transaction>>?> GetTransactionsAsync(
        string? type = null, string? category = null, string? shop = null,
        string? dateRange = null, string? search = null, string? sort = null)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(type)) query.Add($"type={Uri.EscapeDataString(type)}");
        if (!string.IsNullOrWhiteSpace(category)) query.Add($"category={Uri.EscapeDataString(category)}");
        if (!string.IsNullOrWhiteSpace(shop)) query.Add($"shop={Uri.EscapeDataString(shop)}");
        if (!string.IsNullOrWhiteSpace(dateRange)) query.Add($"dateRange={Uri.EscapeDataString(dateRange)}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        if (!string.IsNullOrWhiteSpace(sort)) query.Add($"sort={Uri.EscapeDataString(sort)}");

        var path = "api/transactions" + (query.Any() ? "?" + string.Join("&", query) : "");
        return await GetAsync<List<Transaction>>(path);
    }

    public async Task<ApiResponse<Transaction>?> GetTransactionByIdAsync(int id) =>
        await GetAsync<Transaction>($"api/transactions/{id}");

    public async Task<ApiResponse<Transaction>?> CreateTransactionAsync(CreateTransactionRequest request) =>
        await PostAsync<CreateTransactionRequest, Transaction>("api/transactions", request);

    public async Task<ApiResponse<Transaction>?> UpdateTransactionAsync(int id, CreateTransactionRequest request) =>
        await PutAsync<CreateTransactionRequest, Transaction>($"api/transactions/{id}", request);

    public async Task<ApiResponse?> DeleteTransactionAsync(int id) =>
        await DeleteAsync($"api/transactions/{id}");

    // Categories
    public async Task<ApiResponse<List<Category>>?> GetCategoriesAsync(string? type = null, string? search = null)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(type)) query.Add($"type={Uri.EscapeDataString(type)}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        var path = "api/categories" + (query.Any() ? "?" + string.Join("&", query) : "");
        return await GetAsync<List<Category>>(path);
    }

    public async Task<ApiResponse<Category>?> CreateCategoryAsync(CreateCategoryRequest request) =>
        await PostAsync<CreateCategoryRequest, Category>("api/categories", request);

    public async Task<ApiResponse?> DeleteCategoryAsync(int id) =>
        await DeleteAsync($"api/categories/{id}");

    public async Task<ApiResponse?> DeleteCategoryByNameAsync(string name) =>
        await DeleteAsync($"api/categories/by-name/{Uri.EscapeDataString(name)}");

    // Purchases (Smart Shopping)
    public async Task<ApiResponse<List<Purchase>>?> GetPurchasesAsync(string? search = null)
    {
        var path = "api/purchases" + (!string.IsNullOrWhiteSpace(search) ? $"?search={Uri.EscapeDataString(search)}" : "");
        return await GetAsync<List<Purchase>>(path);
    }

    public async Task<ApiResponse<Purchase>?> CreatePurchaseAsync(CreatePurchaseRequest request, int? listItemId = null)
    {
        var path = "api/purchases" + (listItemId.HasValue ? $"?listItemId={listItemId.Value}" : "");
        return await PostAsync<CreatePurchaseRequest, Purchase>(path, request);
    }

    public async Task<ApiResponse?> DeletePurchaseAsync(int id) =>
        await DeleteAsync($"api/purchases/{id}");

    // Shopping List
    public async Task<ApiResponse<ShoppingListSummary>?> GetShoppingListSummaryAsync() =>
        await GetAsync<ShoppingListSummary>("api/shoppinglist");

    public async Task<ApiResponse<ShoppingListItem>?> AddShoppingListItemAsync(CreateShoppingListItemRequest request) =>
        await PostAsync<CreateShoppingListItemRequest, ShoppingListItem>("api/shoppinglist", request);

    public async Task<ApiResponse?> DeleteShoppingListItemAsync(int id) =>
        await DeleteAsync($"api/shoppinglist/{id}");

    public async Task<ApiResponse<Purchase>?> BuyShoppingListItemAsync(int id, CreatePurchaseRequest purchaseRequest) =>
        await PostAsync<CreatePurchaseRequest, Purchase>($"api/shoppinglist/{id}/buy", purchaseRequest);

    // Price Comparison
    public async Task<ApiResponse<PriceComparisonResult>?> ComparePricesAsync(string product, decimal quantity = 1) =>
        await GetAsync<PriceComparisonResult>($"api/price-comparison?product={Uri.EscapeDataString(product)}&quantity={quantity}");

    // Savings
    public async Task<ApiResponse<SavingsSummary>?> GetSavingsSummaryAsync() =>
        await GetAsync<SavingsSummary>("api/savings/summary");

    // Shops
    public async Task<ApiResponse<List<Shop>>?> GetShopsAsync() =>
        await GetAsync<List<Shop>>("api/shops");

    public async Task<ApiResponse<Shop>?> CreateShopAsync(CreateShopRequest request) =>
        await PostAsync<CreateShopRequest, Shop>("api/shops", request);

    public async Task<ApiResponse?> DeleteShopAsync(int id) =>
        await DeleteAsync($"api/shops/{id}");

    // Products
    public async Task<ApiResponse<List<string>>?> GetProductNamesAsync() =>
        await GetAsync<List<string>>("api/products/names");

    // Settings
    public async Task<ApiResponse<UserSettings>?> GetSettingsAsync() =>
        await GetAsync<UserSettings>("api/settings");

    public async Task<ApiResponse<UserSettings>?> UpdateSettingsAsync(UpdateSettingsRequest request) =>
        await PutAsync<UpdateSettingsRequest, UserSettings>("api/settings", request);

    public async Task<ApiResponse?> LoadDemoDataAsync() =>
        await PostEmptyAsync("api/settings/demo/load");

    public async Task<ApiResponse?> ClearDemoDataAsync() =>
        await PostEmptyAsync("api/settings/demo/clear");

    public async Task<ApiResponse?> ResetDatabaseAsync() =>
        await PostEmptyAsync("api/settings/reset");

    // Internal HTTP Helpers
    private Task<ApiResponse<T>?> GetAsync<T>(string uri) =>
        SendAsync<T>(HttpMethod.Get, uri);

    private Task<ApiResponse<TResponse>?> PostAsync<TRequest, TResponse>(string uri, TRequest request) =>
        SendAsync<TResponse>(HttpMethod.Post, uri, request);

    private Task<ApiResponse?> PostEmptyAsync(string uri) =>
        SendNoDataAsync(HttpMethod.Post, uri);

    private Task<ApiResponse<TResponse>?> PutAsync<TRequest, TResponse>(string uri, TRequest request) =>
        SendAsync<TResponse>(HttpMethod.Put, uri, request);

    private Task<ApiResponse?> DeleteAsync(string uri) =>
        SendNoDataAsync(HttpMethod.Delete, uri);

    private Task<ApiResponse<T>?> SendAsync<T>(HttpMethod method, string uri, object? request = null) =>
        SendCoreAsync(method, uri, request, msg => new ApiResponse<T> { Success = false, Message = msg });

    private Task<ApiResponse?> SendNoDataAsync(HttpMethod method, string uri, object? request = null) =>
        SendCoreAsync(method, uri, request, msg => new ApiResponse { Success = false, Message = msg });

    private async Task<TResult?> SendCoreAsync<TResult>(
        HttpMethod method,
        string uri,
        object? request,
        Func<string, TResult> createError)
        where TResult : class
    {
        var (content, error) = await ExecuteHttpAsync(method, uri, request);
        if (error != null)
        {
            return createError($"Network error: {error.Message}");
        }

        try
        {
            return JsonSerializer.Deserialize<TResult>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[API DESERIALIZE ERROR] {method.Method} {uri} -> {ex.Message}");
            return createError($"Invalid server response: {ex.Message}");
        }
    }

    private async Task<(string Content, Exception? Error)> ExecuteHttpAsync(HttpMethod method, string uri, object? request = null)
    {
        var baseUrl = _httpClient.BaseAddress?.ToString() ?? BaseUrl;
        var fullUrl = Uri.TryCreate(new Uri(baseUrl), uri, out var combined) ? combined.ToString() : $"{baseUrl}{uri}";
        string? requestJson = request != null ? JsonSerializer.Serialize(request, _jsonOptions) : null;

        Debug.WriteLine("==================================================");
        Debug.WriteLine($"[API BASE URL] {baseUrl}");
        Debug.WriteLine($"[API REQUEST]  {method.Method} {fullUrl}");
        Debug.WriteLine($"[API PAYLOAD]  {requestJson ?? "<none>"}");

        try
        {
            using var httpRequest = new HttpRequestMessage(method, uri);
            if (requestJson != null)
            {
                httpRequest.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");
            }

            using var response = await _httpClient.SendAsync(httpRequest);
            var content = await response.Content.ReadAsStringAsync();

            Debug.WriteLine($"[API RESPONSE] {(int)response.StatusCode} {response.StatusCode} ({uri})");
            Debug.WriteLine($"[API BODY]     {(string.IsNullOrWhiteSpace(content) ? "<empty>" : content)}");
            Debug.WriteLine("==================================================");

            return (content, null);
        }
        catch (Exception ex)
        {
            var detail = ex.InnerException != null
                ? $"{ex.Message} ({ex.InnerException.GetType().Name}: {ex.InnerException.Message})"
                : ex.Message;

            Debug.WriteLine($"[API ERROR]    {method.Method} {fullUrl} -> {ex.GetType().Name}: {detail}");
            Debug.WriteLine("==================================================");
            return (string.Empty, new Exception(detail, ex));
        }
    }
}
