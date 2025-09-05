using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class door : MonoBehaviour
{
    public Animation animationComponent; // 유니티 에디터에서 애니메이션 컴포넌트를 연결할 변수

    private void Start()
    {
        if (animationComponent != null)
        {
            // 애니메이션을 시작 시에 비활성화합니다.
            animationComponent.Stop();
            animationComponent.gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (animationComponent != null && !animationComponent.isPlaying)
        {
            // 충돌 시 애니메이션을 활성화하고 재생합니다.
            animationComponent.gameObject.SetActive(true);
            animationComponent.Play();
        }
    }
}