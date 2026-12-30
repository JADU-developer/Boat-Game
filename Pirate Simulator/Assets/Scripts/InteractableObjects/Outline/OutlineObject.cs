using System.Collections.Generic;
using UnityEngine;

public class OutlineObject : MonoBehaviour
{
    [SerializeField] private Material OutlineMaterial;
    private List<MeshRenderer> _renderer = new();


    private void GetMeshRenderers()
    {
        if (transform.TryGetComponent(out MeshRenderer re))
        {
            _renderer.Add(re);
        }
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).TryGetComponent(out MeshRenderer r))
            {
                _renderer.Add(r);
            }
        }
    }

    private void AddOutlineMaterial()
    {
        foreach (MeshRenderer item in _renderer)
        {
            List<Material> newMaterial = new(item.materials);
            newMaterial.Add(OutlineMaterial);

            item.materials = newMaterial.ToArray();
        }
    }
    private void RemoveOutlineMaterial()
    {
        foreach (MeshRenderer item in _renderer)
        {
            List<Material> newMaterial = new(item.materials);
            newMaterial.RemoveAt(newMaterial.Count - 1);

            item.materials = newMaterial.ToArray();
        }
    }

    public void Outline()
    {
        if (_renderer.Count <= 0)
        {
            GetMeshRenderers();
            AddOutlineMaterial();
        }
        else
        {
            AddOutlineMaterial();
        }
    }

    public void UnOutline()
    {
        if (_renderer.Count <= 0) return;

        RemoveOutlineMaterial();
    }

}
