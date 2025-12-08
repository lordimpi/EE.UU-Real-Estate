using Microsoft.AspNetCore.Identity;
using RealState.Common.Entities;

namespace RealState.DataAccess.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context, UserManager<OwnerEntity> userManager)
    {
        await context.Database.EnsureCreatedAsync();

        var usersToCreate = new List<(string Email, string Name, string LastName, string Password)>
        {
            ("admin@realstate.com", "Administrador", "General", "Admin123!"),
            ("santiago@realstate.com", "Santiago", "Acuña", "123456"),
            ("erika@realstate.com", "Erika", "Córdoba", "123456"),
            ("cliente@realstate.com", "Cliente", "Demo", "123456")
        };

        var createdUsers = new List<OwnerEntity>();

        foreach (var u in usersToCreate)
        {
            var existing = await userManager.FindByEmailAsync(u.Email);

            if (existing is null)
            {
                var newUser = new OwnerEntity
                {
                    UserName = u.Email,
                    Email = u.Email,
                    Name = u.Name,
                    LastName = u.LastName,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(newUser, u.Password);
                if (!result.Succeeded)
                    throw new Exception($"No se pudo crear el usuario {u.Email}");

                createdUsers.Add(newUser);
            }
            else
            {
                createdUsers.Add(existing);
            }
        }

        if (!context.Properties.Any())
        {
            var rnd = new Random();

            foreach (var user in createdUsers)
            {
                var userProperties = new List<PropertyEntity>();

                for (int i = 1; i <= 3; i++)
                {
                    var price = rnd.Next(120000, 900000);
                    var code = $"RS-{user.UserName![..3].ToUpper()}-{i:000}";

                    var property = new PropertyEntity
                    {
                        Name = $"Propiedad {i} de {user.Name}",
                        Address = $"Calle {rnd.Next(1, 60)} #{rnd.Next(1, 50)}-{rnd.Next(1, 90)}",
                        Price = price,
                        CodeInternal = code,
                        Year = rnd.Next(2015, 2024),
                        IdOwner = user.Id,
                        Images = new List<PropertyImageEntity>
                        {
                            new()
                            {
                                File = $"archivos/properties/{Guid.NewGuid()}.jpg",
                                Enabled = true,
                                Order = 1
                            }
                        },
                        Traces = new List<PropertyTraceEntity>
                        {
                            new()
                            {
                                Name = "Venta inicial",
                                Notes = "Registro generado automáticamente por el seeder",
                                Value = price,
                                Tax = price * 0.05m,
                                DateSale = DateTime.UtcNow
                            }
                        }
                    };

                    userProperties.Add(property);
                }

                context.Properties.AddRange(userProperties);
            }

            await context.SaveChangesAsync();
        }
    }
}