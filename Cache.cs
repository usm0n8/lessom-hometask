using System;

namespace lesson_24;

public static class Cache<T>
{
    static List<T> lists = [];
    public static void Add(T Add)
    {
        lists.Add(Add);
    }

    public static void Get()
    {
        lists.ForEach(n => System.Console.WriteLine(n));
    }

    public static void Remove(T Remove)
    {
        lists.Remove(Remove);
    }
}
