using UnityEngine;

public class test : MonoBehaviour
{
    public float speed = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");

        Vector3 movement = new Vector3(h, 0, 0);

        transform.position = transform.position + movement * speed * Time.deltaTime;



    }
}
