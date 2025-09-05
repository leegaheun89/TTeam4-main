using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class OVR_02_Pinch : MonoBehaviour
{
    public OVRHand OVRHand_L, OVRHand_R;
    private bool isLeftIndexFingerPinching, isRightIndexFingerPinching;
    public TMP_Text Text;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (OVRHand_L.IsTracked)
        {
            isLeftIndexFingerPinching = OVRHand_L.GetFingerIsPinching(OVRHand.HandFinger.Index);
            if (isLeftIndexFingerPinching)
            {
                Text.text = "Left Finger Pinching";
            }
        }
        if (OVRHand_R.IsTracked)
        {
            isRightIndexFingerPinching = OVRHand_R.GetFingerIsPinching(OVRHand.HandFinger.Index);
            if (isRightIndexFingerPinching)
            {
                Text.text = "Right Finger Pinching";
            }
        }
    }
}
