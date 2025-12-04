using LabDashboard.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);


// --- 添加 Blazor 组件相关服务 ---
builder.Services.AddRazorComponents().AddInteractiveServerComponents(); // 启用交互式服务器组件

// --- 添加 MudBlazor 服务 ---
builder.Services.AddMudServices();

// ========== 2. 构建应用 (Build the app) ==========
var app = builder.Build();


// --- 开发环境特定配置 ---
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint(); // 启用数据库迁移端点，方便开发时应用迁移
}
else
{
    // --- 生产环境配置 ---
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts(); // 启用 HTTP 严格传输安全协议
}

app.UseRouting();

app.UseAntiforgery();

// --- 映射 Razor 组件 (包括页面和布局) ---
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode(); // 设置全局交互模式为 Server

// ========== 4. 运行应用 (Run the app) ==========
app.Run();