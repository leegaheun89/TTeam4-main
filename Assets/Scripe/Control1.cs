using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class OculusPlayerController : MonoBehaviour
{
    public float moveSpeed = 3f; // 이동 속도
    public float jumpForce = 5f; // 점프 힘
    private bool isGrounded;

    private CharacterController characterController;
    private Vector2 inputAxis;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Oculus Touch 컨트롤러의 좌측 스틱 입력을 감지
        inputAxis = new Vector2(Input.GetAxis("OculusLeftThumbstickX"), Input.GetAxis("OculusLeftThumbstickY"));

        // 점프 감지
        if (Input.GetButtonDown("OculusJump") && isGrounded)
        {
            Jump();
        }

        // 이동 및 회전
        Move();
    }

    void Move()
    {
        // Oculus Touch 컨트롤러의 입력을 기반으로 이동 방향 계산
        Vector3 moveDirection = new Vector3(inputAxis.x, 0f, inputAxis.y);
        moveDirection = transform.TransformDirection(moveDirection);
        moveDirection *= moveSpeed;

        // 중력 적용
        moveDirection.y += Physics.gravity.y * Time.deltaTime;

        // CharacterController를 사용하여 이동
        characterController.Move(moveDirection * Time.deltaTime);
    }

    void Jump()
    {
        // 점프 힘을 적용
        Vector3 jumpDirection = Vector3.up * jumpForce;
        characterController.Move(jumpDirection * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // 지면에 닿았는지 여부를 감지
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        // 지면에서 벗어났는지 여부를 감지
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}