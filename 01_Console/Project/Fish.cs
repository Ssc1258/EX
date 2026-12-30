
namespace Project;

class Fish
{
    public string Name { get; set; }
    public int Size { get; set; }
    public int Price { get; set; }

    public Fish(string name, int size, int price)
    {
        Name = name;
        Size = size;
        Price = price;
    }
}