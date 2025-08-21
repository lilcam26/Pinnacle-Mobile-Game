using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public GameObject player;
    public GameObject particles;
    private Vector3 startPos;
    private Vector3 touchPos;
    private Vector3 cloudPos;
    private Vector3 fogPos;

    void Start()
    {
        startPos = transform.position;
        fogPos = particles.transform.position;
    }

    void Update()
    {


        if (player.transform.position.y > -10)
        {
            if (player.transform.position.z - transform.position.z > 15)
            {
                particles.transform.Translate(Vector3.forward * Time.deltaTime * 5f, Space.World);
                transform.Translate(Vector3.forward * Time.deltaTime * 5f, Space.World);

            }
            else if (player.transform.position.z - transform.position.z > 10)
            {

                particles.transform.Translate(Vector3.forward * Time.deltaTime * 1.75f, Space.World);
                transform.Translate(Vector3.forward * Time.deltaTime * 1.75f, Space.World);
            }
            if (transform.position.y - player.transform.position.y < 4f)
            {
                transform.Translate(Vector3.up * Time.deltaTime, Space.World);

            }
            else if (transform.position.y - player.transform.position.y > 7f)
            {
                transform.Translate(Vector3.down * Time.deltaTime, Space.World);
            }
            if (player.transform.position.x + .5f > transform.position.x)
            {
                transform.Translate(Vector3.right * Time.deltaTime, Space.World);
            }
            if (player.transform.position.x - .5f < transform.position.x)
            {
                transform.Translate(Vector3.left * Time.deltaTime, Space.World);
            }
        }


    }

    public void Reset()
    {
        transform.position = startPos;
        particles.transform.position = fogPos;
    }

}
