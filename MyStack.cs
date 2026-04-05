class MyStack
{
    private object[] data = new object[30];
    private int size = 0;

    public void Push(object value)
    {
        data[size] = value;
        size++;
    }

    public object Pop()
    {
        if (size == 0)
            throw new InvalidOperationException("There is no item in Stack");

        size--;
        return data[size];
    }

    public object Peek()
    {
        if (size == 0)
            throw new InvalidOperationException("There is no item in Stack");

        return data[size - 1];
    }

    public int Count
    {
        get { return size; }
    }
}