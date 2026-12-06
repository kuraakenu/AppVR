
using UnityEngine;
using System.Collections;
using Google.XR.Cardboard;

public class VRRecenter : MonoBehaviour
{
    IEnumerator Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        yield return new WaitForSecondsRealtime(2f);
        Api.Recenter();
#else
        yield return null;
#endif
    }
}
