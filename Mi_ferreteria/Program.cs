var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// Repositorios
builder.Services.AddScoped<Mi_ferreteria.Repository.IUsuarioRepository, Mi_ferreteria.Repository.UsuarioRepository>();
builder.Services.AddScoped<Mi_ferreteria.Repository.IRolRepository, Mi_ferreteria.Repository.RolRepository>();
builder.Services.AddScoped<Mi_ferreteria.Repository.IUsuarioRolRepository, Mi_ferreteria.Repository.UsuarioRolRepository>();
// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// API controllers
app.MapControllers();


app.Run();
