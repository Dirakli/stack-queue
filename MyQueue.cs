class MyQueue
{
    private object[] data = new object[30];
    private int length = 0;

    public void Enqueue(object value)
    {
        data[length] = value;
        length++;
    }

    public object Dequeue()
    {
        if (length == 0)
            throw new InvalidOperationException("Queue is empty");

        object firstElement = data[0];

        for (int i = 1; i < length; i++)
        {
            data[i - 1] = data[i];
        }

        length--;
        return firstElement;
    }

    public object Peek()
    {
        if (length == 0)
            throw new InvalidOperationException("Queue is empty");

        return data[0];
    }

    public int Count
    {
        get { return length; }
    }
}