using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
    [AddComponentMenu("MyUtils/Objects and Materials/MyGameObjectSwitcher")]
    public class MyGameObjectSwitcher : AMyStatefulAction
    {
        [Tooltip("Active when state is off.")] public GameObject GameObject1;
        [Tooltip("Active when state is on.")] public GameObject GameObject2;

        protected override void Execute(bool state)
        {
            if (Utilities.IsValid(GameObject1)) GameObject1.SetActive(!state);
            if (Utilities.IsValid(GameObject2)) GameObject2.SetActive(state);
        }
    }
}
