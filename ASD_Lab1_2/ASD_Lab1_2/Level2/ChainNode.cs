public class ChainNode
{
    private readonly int key;
    private readonly Parallelogram value;
    private ChainNode next;

    public int Key { get { return key; } }
    public Parallelogram Value { get { return value; } }

    public ChainNode Next
    {
        get { return next; }
        set { next = value; }
    }

    public ChainNode(int elementKey, Parallelogram elementValue)
    {
        key = elementKey;
        value = elementValue;
        next = null;
    }
}