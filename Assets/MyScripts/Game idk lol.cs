using UnityEngine;


public class Gameidklol : MonoBehaviour
{
    public float speedanimation = 0.1f;
    private Material mat;
    private float offsetX;

    private void Awake()
    {
        mat = GetComponent<MeshRenderer>().material;
    }

    private void Update()
    {
        offsetX = (offsetX + speedanimation * Time.deltaTime) % 1f;
        mat.SetTextureOffset("_BaseMap", new Vector2(offsetX, 0));
    }
}

/*public class Gameidklol : MonoBehaviour
{
    public float speedanimation = 1f;
    private MeshRenderer mashtirenderer;

    private void Awake()
    {
        mashtirenderer = GetComponent<MeshRenderer>();
    }
    private void Update()
    {
        mashtirenderer.material.mainTextureOffset += new Vector2(speedanimation * Time.deltaTime, 0);
    }


}
*/