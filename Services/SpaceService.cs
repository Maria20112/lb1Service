using lb1.Models;

namespace lb1.Services;

public static class SpaceService
{
    static List<Space> Spaces { get; }
    static int nextId = 3;
    static SpaceService()
    {
        Spaces = new List<Space>
        {
            new Space { Id = 1, Address = "Кирова, 56", Size = 120, Price = 50000 },
            new Space { Id = 2, Address = "Мира, 49", Size = 50, Price =  20000}
        };
    }

    public static List<Space> GetAll() => Spaces;

    public static Space? Get(int id) => Spaces.FirstOrDefault(p => p.Id == id);

    public static void Add(Space space)
    {
        space.Id = nextId++;
        Spaces.Add(space);
    }

    public static void Delete(int id)
    {
        var space = Get(id);
        if(space is null)
            return;

        Spaces.Remove(space);
    }

    public static void Update(Space space)
    {
        var index = Spaces.FindIndex(p => p.Id == space.Id);
        if(index == -1)
            return;

        Spaces[index] = space;
    }
}