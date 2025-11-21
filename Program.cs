using Tickets.Web.Components;
using Tickets.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Adiciona servi?os do Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configura HttpClient com a base da API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5276/") // URL da sua API
});

// Registra os servi?os da aplica??o
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<UserCreateService>();
builder.Services.AddScoped<UserListService>(); // ? Adicionado
builder.Services.AddScoped<UserEditService>();
builder.Services.AddScoped<TicketListService>();
builder.Services.AddScoped<DepartamentService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<StatusService>();
builder.Services.AddScoped<CurrentUserState>();




var app = builder.Build();

// Configura o pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

// Mapear componentes Razor
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
