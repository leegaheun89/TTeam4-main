using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public GameObject Bullet;
    public Transform FirePos;
    public Transform centerEyeAnchor;
    private AudioSource audioSource;
    public OVRCameraRig cameraRig;

    // Start is called before the first frame update

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            Instantiate(Bullet, FirePos.transform.position, cameraRig.centerEyeAnchor.transform.rotation);
        }
        if (Input.GetMouseButtonDown(0))
        {
            audioSource.Play();
            Instantiate(Bullet, FirePos.transform.position, FirePos.transform.rotation);
            // AudioSource 컴포넌트가 있다면, 활성/비활성 상태를 토글

        };
    }
}
