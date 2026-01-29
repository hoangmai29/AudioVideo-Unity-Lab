using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    private AudioSource moveAudio;

    void Awake()
    {
        moveAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 dir = new Vector3(h, 0, v);

        if (dir.magnitude > 0)
        {
            transform.Translate(dir.normalized * speed * Time.deltaTime);

            if (!moveAudio.isPlaying)
                moveAudio.Play();
        }
        else
        {
            if (moveAudio.isPlaying)
                moveAudio.Stop();
        }
    }
}
