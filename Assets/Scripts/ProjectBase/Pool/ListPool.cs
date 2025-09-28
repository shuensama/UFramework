using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ListPool<T>
{
    // ±‹√‚∑÷≈‰∂‘œÛ≥ÿ
    private static readonly ObjectPool<List<T>> listPool =
        new ObjectPool<List<T>>(null, null, l => l.Clear());

    public static List<T> Get()
    {
        return listPool.Get();
    }

    public static void Release(List<T> toRelease)
    {
        listPool.Release(toRelease);
    }
}
