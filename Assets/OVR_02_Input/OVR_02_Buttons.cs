using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class OVR_02_Buttons : MonoBehaviour
{
    // https://developer.oculus.com/documentation/unity/unity-ovrinput/
    // https://developer.oculus.com/documentation/unity/unity-tutorial-basic-controller-input/

    public TMP_Text Text;

    void Update()
    {
        // 버튼
        if (OVRInput.Get(OVRInput.Button.One))
        {
            Text.text = "Button.One";
        }
        if (OVRInput.Get(OVRInput.Button.Two))
        {
            Text.text = "Button.Two";
        }

        // 트리거
        if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger))     // 오른쪽 검지
        {
            Text.text = "RIndexTrigger";
        }
        if (OVRInput.Get(OVRInput.RawButton.RHandTrigger))     // 오른쪽 손 (중지)
        {
            Text.text = "RHandTrigger";
        }

        // 썸스틱 (엄지 조이스틱)
        if (OVRInput.Get(OVRInput.RawButton.RThumbstick))
        {
            Text.text = "RThumbstick";
        }
        if (OVRInput.Get(OVRInput.RawButton.RThumbstickLeft))
        {
            Text.text = "RThumbstickLeft";
        }
        if (OVRInput.Get(OVRInput.RawButton.RThumbstickRight))
        {
            Text.text = "RThumbstickRight";
        }
        if (OVRInput.Get(OVRInput.RawButton.RThumbstickUp))
        {
            Text.text = "RThumbstickUp";
        }
        if (OVRInput.Get(OVRInput.RawButton.RThumbstickDown))
        {
            Text.text = "RThumbstickDown";
        }
    }
}
