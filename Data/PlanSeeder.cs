using System.Data;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RouteGym.Models;

namespace RouteGym.Data;

public static class PlanSeeder
{
    public static async Task SeedAsync(IServiceProvider services, string contentRoot)
    {
        await using var file = File.OpenRead(Path.Combine(contentRoot, "Data", "plans.json"));
        var seedPlans = await JsonSerializer.DeserializeAsync<List<Plan>>(file)
            ?? throw new InvalidDataException("Data/plans.json must contain a list of plans.");

        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<GymDbContext>();
        await context.Database.EnsureCreatedAsync();
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var existingPlans = await context.Plans.ToListAsync();

        foreach (var seedPlan in seedPlans)
        {
            if (existingPlans.Any(plan => SameName(plan.Name, seedPlan.Name)))
                continue;

            var legacyName = seedPlan.Name switch
            {
                "Basic Plan" => "Basic",
                "Premium Plan" => "Premium",
                "Annual Plan" => "Annual",
                _ => null
            };
            var legacyPlan = legacyName is null
                ? null
                : existingPlans.SingleOrDefault(plan => SameName(plan.Name, legacyName));

            if (legacyPlan is null)
            {
                context.Plans.Add(seedPlan);
                continue;
            }

            legacyPlan.Name = seedPlan.Name;
            legacyPlan.Description = seedPlan.Description;
            legacyPlan.DurationDays = seedPlan.DurationDays;
            legacyPlan.Price = seedPlan.Price;
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static bool SameName(string first, string second) =>
        string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
}
