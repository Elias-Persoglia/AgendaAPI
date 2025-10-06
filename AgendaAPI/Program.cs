using AgendaAPI.Data;
using AgendaAPI.Repositories.Implementations;
using AgendaAPI.Repositories.Interfaces;
using AgendaAPI.Services.Implementations;
using AgendaAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IContactService, ContactService>();
