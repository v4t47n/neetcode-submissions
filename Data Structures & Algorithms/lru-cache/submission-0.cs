public class LRUCache { 
    private Dictionary <int,LinkedListNode <(int key,int value)>> lruCache;
    private LinkedList <(int key, int value)> orderedList;
    private int capacity;
    
    public LRUCache(int capacity) {
        this.capacity = capacity;
        this.lruCache = new Dictionary<int, LinkedListNode<(int key, int value)>>(capacity);
        this.orderedList = new LinkedList<(int key, int value)>();
    }
    
    public int Get(int key) {
        if(lruCache.TryGetValue(key, out var node)) 
        {
            orderedList.Remove(node);
            orderedList.AddFirst(node);
            return node.Value.value;
        }
        return -1;
    }
    
    public void Put(int key, int value) {
        //if the key already exists
        if(lruCache.TryGetValue(key, out var existingValue))
        {
            existingValue.Value = (key, value);
            orderedList.Remove(existingValue);
            orderedList.AddFirst(existingValue);
            return;
        }

        //if the key does not exists
        var node = orderedList.AddFirst((key, value));
        lruCache[key] = node;
        //if count exceeds capacity evict the lru keyvalue = last node
        if(lruCache.Count>capacity)
        {
            var lru = orderedList.Last; 
            orderedList.RemoveLast();
            lruCache.Remove(lru.Value.key);
        }
        
    }
}
