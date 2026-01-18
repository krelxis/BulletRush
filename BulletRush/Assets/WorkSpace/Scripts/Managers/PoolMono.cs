using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PoolMono<T> where T : MonoBehaviour
{
    public T Prefab { get; }
    public bool AutoExpand { get; set; }
    public Transform Container { get; }

    private List<T> _pool = new List<T>();

    public PoolMono(T prefab, int count, Transform container)
    {
        this.Prefab = prefab;
        this.Container = container;
        this.CreatePool(count, container);
    }

    private void CreatePool(int count, Transform container)
    {
        for (int i = 0; i < count; i++)
            this.CreateObject();
    }

    private T CreateObject(bool isActiveByDefault = false, Transform container = null)
    {
        var createdObject = Object.Instantiate(this.Prefab, container);
        createdObject.gameObject.SetActive(isActiveByDefault);
        this._pool.Add(createdObject);

        return createdObject;
    }

    public bool HasFreeElement(out T element)
    {
        foreach (var mono in _pool)
        {
            if (mono.gameObject.activeInHierarchy == false)
            {
                element = mono;
                mono.gameObject.SetActive(true);
                return true;
            }
        }

        element = null;
        return false;
    }

    public T GetFreeElement()
    {
        if (this.HasFreeElement(out var element) == true)
            return element;

        if (this.AutoExpand)
            return this.CreateObject(true);

        throw new System.Exception("There is no free elements");
    }
}
