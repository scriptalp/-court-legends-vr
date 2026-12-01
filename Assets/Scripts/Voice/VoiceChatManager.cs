[Range(0f, 1f)]
public float microphoneVolume = 1f;

[Header("Proximity Settings")]
public float voiceDistance = 15f;

public void EnableVoiceChat(bool enabled)
{
    voiceChatEnabled = enabled;

    Debug.Log("Voice Chat: " +
        (enabled ? "Enabled" : "Disabled"));
}

public void SetPushToTalk(bool enabled)
{
    pushToTalk = enabled;
}

public void SetMicrophoneVolume(float volume)
{
    microphoneVolume = Mathf.Clamp01(volume);
}

public bool CanHearPlayer(
    Vector3 listenerPosition,
    Vector3 speakerPosition)
{
    if (!voiceChatEnabled)
        return false;

    return Vector3.Distance(
        listenerPosition,
        speakerPosition) <= voiceDistance;
}
