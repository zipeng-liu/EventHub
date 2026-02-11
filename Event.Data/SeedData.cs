using Event.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Event.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ILogger? logger = null)
        {
            try
            {
                // Ensure database is created
                await context.Database.EnsureCreatedAsync();

                // Log seeding start
                logger?.LogInformation("Starting database seeding");

                // Seed roles
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    logger?.LogInformation("Creating Admin role");
                    var result = await roleManager.CreateAsync(new IdentityRole("Admin"));
                    if (!result.Succeeded)
                    {
                        logger?.LogError("Failed to create Admin role");
                        foreach (var error in result.Errors)
                        {
                            logger?.LogError($"Error: {error.Description}");
                        }
                    }
                }

                if (!await roleManager.RoleExistsAsync("User"))
                {
                    logger?.LogInformation("Creating User role");
                    await roleManager.CreateAsync(new IdentityRole("User"));
                }

                // Seed admin user
                var adminUser = await userManager.FindByEmailAsync("admin@example.com");
                if (adminUser == null)
                {
                    logger?.LogInformation("Creating admin user");
                    adminUser = new User
                    {
                        UserName = "admin@example.com",
                        Email = "admin@example.com",
                        EmailConfirmed = true,
                        Gender = "Prefer not to say",
                        City = "Admin City",
                        PostalCode = "12345"
                    };

                    var result = await userManager.CreateAsync(adminUser, "Admin@123");
                    if (result.Succeeded)
                    {
                        logger?.LogInformation("Admin user created successfully");

                        // Add admin to Admin role
                        var roleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
                        if (!roleResult.Succeeded)
                        {
                            logger?.LogError("Failed to add user to Admin role");
                            foreach (var error in roleResult.Errors)
                            {
                                logger?.LogError($"Error: {error.Description}");
                            }
                        }
                    }
                    else
                    {
                        logger?.LogError("Failed to create admin user");
                        foreach (var error in result.Errors)
                        {
                            logger?.LogError($"Error: {error.Description}");
                        }
                    }
                }
                else
                {
                    // Ensure existing admin user is in Admin role
                    if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                    }
                }

                // Seed regular user
                var regularUser = await userManager.FindByEmailAsync("user@example.com");
                if (regularUser == null)
                {
                    logger?.LogInformation("Creating regular user");
                    regularUser = new User
                    {
                        UserName = "user@example.com",
                        Email = "user@example.com",
                        EmailConfirmed = true,
                        Gender = "Male",
                        City = "User City",
                        PostalCode = "54321"
                    };

                    var result = await userManager.CreateAsync(regularUser, "User@123");
                    if (result.Succeeded)
                    {
                        logger?.LogInformation("Regular user created successfully");

                        // Add user to User role
                        await userManager.AddToRoleAsync(regularUser, "User");
                    }
                    else
                    {
                        logger?.LogError("Failed to create regular user");
                        foreach (var error in result.Errors)
                        {
                            logger?.LogError($"Error: {error.Description}");
                        }
                    }
                }
                else
                {
                    // Ensure existing regular user is in User role
                    if (!await userManager.IsInRoleAsync(regularUser, "User"))
                    {
                        await userManager.AddToRoleAsync(regularUser, "User");
                    }
                }

                // Seed categories
                if (!context.Categories.Any())
                {
                    logger?.LogInformation("Seeding categories");
                    var categories = new List<Category>
                    {
                        new Category { Name = "Conference", Description = "Professional gatherings and conferences" },
                        new Category { Name = "Workshop", Description = "Hands-on learning and skill-building sessions" },
                        new Category { Name = "Concert", Description = "Live music performances" },
                        new Category { Name = "Exhibition", Description = "Art, science, and cultural exhibitions" },
                        new Category { Name = "Networking", Description = "Business and social networking events" }
                    };

                    await context.Categories.AddRangeAsync(categories);
                    await context.SaveChangesAsync();
                }

                // Seed tags
                if (!context.Tags.Any())
                {
                    logger?.LogInformation("Seeding tags");
                    var tags = new List<Tag>
                    {
                        new Tag { Name = "Tech" },
                        new Tag { Name = "Business" },
                        new Tag { Name = "Entertainment" },
                        new Tag { Name = "Education" },
                        new Tag { Name = "Art" },
                        new Tag { Name = "Music" },
                        new Tag { Name = "Science" },
                        new Tag { Name = "Health" }
                    };

                    await context.Tags.AddRangeAsync(tags);
                    await context.SaveChangesAsync();
                }

                // Seed events
                if (!context.Events.Any())
                {
                    logger?.LogInformation("Seeding events");
                    var categories = await context.Categories.ToListAsync();
                    var tags = await context.Tags.ToListAsync();

                    var events = new List<EventItem>
                    {
                        new EventItem
                        {
                            Title = "Tech Conference 2025",
                            Description = "The biggest tech conference of the year featuring the latest innovations and industry leaders.",
                            StartDate = DateTime.Now.AddMonths(2),
                            EndDate = DateTime.Now.AddMonths(2).AddDays(3),
                            Location = "Convention Center, Tech City",
                            Price = 299.99m,
                            MaxAttendees = 500,
                            ImageUrl = "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&h=400&fit=crop",
                            CategoryId = categories.First(c => c.Name == "Conference").Id
                        },
                        new EventItem
                        {
                            Title = "JavaScript Workshop",
                            Description = "Hands-on workshop to master modern JavaScript frameworks and practices.",
                            StartDate = DateTime.Now.AddDays(14),
                            EndDate = DateTime.Now.AddDays(15),
                            Location = "Coding Academy, Dev Street",
                            Price = 149.99m,
                            MaxAttendees = 30,
                            ImageUrl = "https://images.unsplash.com/photo-1517694712202-14dd9538aa97?w=800&h=400&fit=crop",
                            CategoryId = categories.First(c => c.Name == "Workshop").Id
                        },
                        new EventItem
                        {
                            Title = "Summer Music Festival",
                            Description = "Annual summer festival featuring top artists and bands from around the world.",
                            StartDate = DateTime.Now.AddMonths(3),
                            EndDate = DateTime.Now.AddMonths(3).AddDays(2),
                            Location = "Central Park",
                            Price = 89.99m,
                            MaxAttendees = 2000,
                            ImageUrl = "https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd3?w=800&h=400&fit=crop",
                            CategoryId = categories.First(c => c.Name == "Concert").Id
                        },
                        new EventItem
                        {
                            Title = "Modern Art Exhibition",
                            Description = "Showcase of contemporary art from emerging and established artists.",
                            StartDate = DateTime.Now.AddDays(7),
                            EndDate = DateTime.Now.AddMonths(1),
                            Location = "Modern Art Gallery",
                            Price = 15.00m,
                            MaxAttendees = 200,
                            ImageUrl = "https://images.unsplash.com/photo-1531058020387-3be344556be6?w=800&h=400&fit=crop",
                            CategoryId = categories.First(c => c.Name == "Exhibition").Id
                        },
                        new EventItem
                        {
                            Title = "Business Networking Dinner",
                            Description = "Network with industry professionals and entrepreneurs over dinner.",
                            StartDate = DateTime.Now.AddDays(21),
                            EndDate = DateTime.Now.AddDays(21).AddHours(4),
                            Location = "Grand Hotel",
                            Price = 75.00m,
                            MaxAttendees = 100,
                            ImageUrl = "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=800&h=400&fit=crop",
                            CategoryId = categories.First(c => c.Name == "Networking").Id
                        }
                    };

                    await context.Events.AddRangeAsync(events);
                    await context.SaveChangesAsync();

                    // Add tags to events
                    var techConference = await context.Events.FirstAsync(e => e.Title == "Tech Conference 2025");
                    var jsWorkshop = await context.Events.FirstAsync(e => e.Title == "JavaScript Workshop");
                    var musicFestival = await context.Events.FirstAsync(e => e.Title == "Summer Music Festival");
                    var artExhibition = await context.Events.FirstAsync(e => e.Title == "Modern Art Exhibition");
                    var networkingDinner = await context.Events.FirstAsync(e => e.Title == "Business Networking Dinner");

                    var eventTags = new List<EventTag>
                    {
                        new EventTag { EventId = techConference.Id, TagId = tags.First(t => t.Name == "Tech").Id },
                        new EventTag { EventId = techConference.Id, TagId = tags.First(t => t.Name == "Business").Id },
                        new EventTag { EventId = jsWorkshop.Id, TagId = tags.First(t => t.Name == "Tech").Id },
                        new EventTag { EventId = jsWorkshop.Id, TagId = tags.First(t => t.Name == "Education").Id },
                        new EventTag { EventId = musicFestival.Id, TagId = tags.First(t => t.Name == "Music").Id },
                        new EventTag { EventId = musicFestival.Id, TagId = tags.First(t => t.Name == "Entertainment").Id },
                        new EventTag { EventId = artExhibition.Id, TagId = tags.First(t => t.Name == "Art").Id },
                        new EventTag { EventId = artExhibition.Id, TagId = tags.First(t => t.Name == "Entertainment").Id },
                        new EventTag { EventId = networkingDinner.Id, TagId = tags.First(t => t.Name == "Business").Id }
                    };

                    await context.EventTags.AddRangeAsync(eventTags);
                    await context.SaveChangesAsync();
                }

                logger?.LogInformation("Database seeding completed successfully");
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "An error occurred while seeding the database");
                throw; // Rethrow to make sure the error is caught by the caller
            }
        }
    }
}