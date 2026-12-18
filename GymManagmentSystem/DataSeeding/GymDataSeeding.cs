using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagmentSystem.DataSeeding
{
    public static class GymDataSeeding
    {

        public static async Task SeedAsync(GymDbContext dbContext , string seedFilesPath , ILogger logger , CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plains.AnyAsync(ct))
                {
                    var plans = LoadDataFromJso<Plain>("plans.json", seedFilesPath);
                    if(plans.Count > 0)
                    {
                        dbContext.Plains.AddRange(plans);
                        logger.LogInformation("Seedes {count} Plans :", plans.Count); 
                    }
                }

                if (dbContext.ChangeTracker.HasChanges())
                {
                    await dbContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym Date Seeding Faild");
                throw;
            }
        }
        private static List<T> LoadDataFromJso<T>(string fileName , string FolderName)
        {
            var  filePath = Path.Combine(FolderName , fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Data seeding not Found {filePath}"); 
            var data  = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            }; 
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
