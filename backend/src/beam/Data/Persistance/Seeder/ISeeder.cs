namespace Beam.Data.Persistance.Seeder;

public interface ISeeder
{
    public int ExecutionOrder { get; set; }
    Task SeedAsync();
}
