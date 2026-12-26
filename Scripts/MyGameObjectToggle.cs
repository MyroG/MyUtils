using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
    [AddComponentMenu("MyUtils/Objects and Materials/MyGameObjectToggle")]
    public class MyGameObjectToggle : AMyStatefulAction
    {
        public GameObject[] GameObjects;

        protected override void Execute(bool state)
        {
            if (GameObjects == null) return;
            foreach (GameObject obj in GameObjects)
                if (Utilities.IsValid(obj)) obj.SetActive(state);
        }
    }
}
