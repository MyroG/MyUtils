namespace myro.utils
{
    public enum EEventType
    {
        None = 0,
        Start = 1,
        TriggerEnterExit = 2,
        TriggerEnter = 3,
        TriggerExit = 4,
        Interact = 5,
        PlayerJoined = 6,
        AvatarChanged = 7,
        OnEnable = 8,
        OnDisable = 9,
        OnEnableDisable = 10,
        PlayerRespawn = 11,
        OnBecameVisible = 12,
        OnBecameInvisible = 13,
        OnBecameVisibleInvisible = 14,
		OnStationEntered = 15,
		OnStationExited = 16,
		OnStationEnteredExited = 17,
    }

    public enum ESyncMode
    {
        Local = 0,
        InstanceWide = 1,
        PlayerPersistence = 2
    }

    public enum EStateOperation
    {
		Toggle = 0,
		SetOn = 1,
		SetOff = 2,
		FollowEvent = 3,
		FollowEventInverted = 4
	}
}
