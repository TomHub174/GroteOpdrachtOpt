using System.Collections;

namespace GroteOpdracht;

public struct Route : IEnumerable<int>
{
    public Route(params List<int> items) => _items = items;
    
    private List<int> _items;
    
    public int Count => _items.Count;
    
    public void Insert(int index, int item) => _items.Insert(index, item);
    public void Add(int item) => _items.Add(item);
    
    public int this[int index] => _items[index];
    
    public void RemoveAt(int index) => _items.RemoveAt(index);
    
    public IEnumerator<int> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

