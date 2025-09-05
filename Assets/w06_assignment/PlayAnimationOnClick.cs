using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayAnimationOnClick : MonoBehaviour
{
    public Animator animator; // 유니티 에디터에서 애니메이터 컴포넌트를 연결할 변수
    public string animationTrigger = "PlayAnimation"; // 애니메이션 트리거 이름

    private void Update()
    {
        // 마우스 왼쪽 버튼이 클릭되었을 때
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // Ray가 어떤 물체와 충돌하면
            if (Physics.Raycast(ray, out hit))
            {
                // 충돌한 물체가 이 스크립트를 가진 게임 오브젝트인 경우
                if (hit.collider.gameObject == gameObject)
                {
                    // 애니메이션을 시작합니다.
                    animator.SetTrigger(animationTrigger);
                }
            }
        }
    }
}