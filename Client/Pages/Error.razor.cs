using Microsoft.AspNetCore.Components;
using System.Diagnostics;

namespace CsharpBlazorTemplate.Client.Pages;

public partial class ErrorBase : ComponentBase
{
    protected string? RequestId { get; set; }
    protected bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    protected string? UserAgent { get; set; }

    protected override void OnInitialized()
    {
        // For client-side, we can use Activity ID or generate a simple request ID
        RequestId = Activity.Current?.Id ?? Guid.NewGuid().ToString("N")[..8];
        
        // In a real application, you might want to get this from IJSRuntime
        UserAgent = "Blazor WebAssembly Client";
    }
}
