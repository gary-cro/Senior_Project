using Senior_Project_NHL;
using Senior_Project_NHL.Components;

var builder = WebApplication.CreateBuilder(args);

/* Lines that I added */
builder.Services.AddSingleton<Database>();
builder.Services.AddSingleton<ApiNHL>();
builder.Services.AddHostedService<Updater>();
builder.Services.AddScoped<AuthState>();
/* Rest of the file is default template code */

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

