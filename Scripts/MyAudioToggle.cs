using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace myro.utils
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class MyAudioToggle : AMyStatefulAction
    {
        [Tooltip("Unmute when on, mute when off. Playback position is preserved.")]
        public AudioSource[] AudioSources;

        protected override void Execute(bool state)
        {
            if (AudioSources == null) return;
            foreach (AudioSource source in AudioSources)
                if (Utilities.IsValid(source)) source.mute = !state;
        }
    }
}
