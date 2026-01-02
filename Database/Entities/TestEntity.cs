using SqliteDemo.Database.Entities.Abstract;

namespace SqliteDemo.Database.Entities;

public class TestEntity : JsonEntity<TestData>
{
    public Guid Id { get; set; } = Guid.NewGuid();


}
