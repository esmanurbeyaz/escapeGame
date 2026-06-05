using UnityEngine;

public class RobotAnimationEvents : MonoBehaviour
{
    public AudioClip[] footstepAudioClips;
    public AudioClip landingAudioClip;
    public float volume = 0.3f;

    public void OnFootstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            if (footstepAudioClips != null && footstepAudioClips.Length > 0)
            {
                int index = Random.Range(0, footstepAudioClips.Length);
                AudioSource.PlayClipAtPoint(
                    footstepAudioClips[index],
                    transform.position,
                    volume
                );
            }
        }
    }

    public void OnLand(AnimationEvent animationEvent)
    {
        if (landingAudioClip != null)
        {
            AudioSource.PlayClipAtPoint(
                landingAudioClip,
                transform.position,
                volume
            );
        }
    }
}