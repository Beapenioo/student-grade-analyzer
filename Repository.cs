using System.Net.ServerSentEvents;

class Repository<T>
{
    public List<T> Item { get; private set; } = new List<T>();

    public void Add(T item)
    {

        Item.Add(item);
    }

    public List<T> GetAll()
    {

        return Item;

    }

    public void Remove(T item)
    {
        Item.Remove(item);
    }
}