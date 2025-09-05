using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jet : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 새로운 재질 생성
        Material transparentMaterial = new Material(Shader.Find("Standard"));

        // 투명도 조절 (알파값 0.5로 설정)
        transparentMaterial.color = new Color(1f, 1f, 1f, 0.5f);

        // 오브젝트에 재질 적용
        GetComponent<Renderer>().material = transparentMaterial;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
