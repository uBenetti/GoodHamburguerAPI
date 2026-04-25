using GoodHamburguer.API.Models;
using GoodHamburguer.API.Services;

var builder = WebApplication.CreateBuilder(args);

//registro dos services para o asp.Net saber cria-los quando o Controller requerir
builder.Services.AddSingleton<MenuService>();
builder.Services.AddSingleton<DiscountService>();
builder.Services.AddSingleton<OrderService>();

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
