using System.Diagnostics.Contracts;
using UnityEngine;

public class prefab : MonoBehaviour
{
    public GameObject prefabb;
    public float spawnRate =1f;
    public float minheight=-1f;

    public float maxheight = 1f;

    private void OnEnable()
    {
        InvokeRepeating(nameof(Spawn), spawnRate, spawnRate);
    }
    private void OnDisable()
    {
        CancelInvoke(nameof(Spawn));
    }
    private void Spawn()
    {
        GameObject PipesMarjan = Instantiate(prefabb, transform.position, Quaternion.identity);
        PipesMarjan.transform.position += Vector3.up * Random.Range(minheight, maxheight);
    }


}
