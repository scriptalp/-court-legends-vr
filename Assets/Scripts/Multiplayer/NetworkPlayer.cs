[Header("VR Tracking")]
public Transform head;
public Transform leftHand;
public Transform rightHand;

[Header("Team")]
public int teamNumber = 0;

public void SetPlayerInfo(string playerName, int id, int team)
{
    username = playerName;
    playerID = id;
    teamNumber = team;
}

public void UpdatePlayerPosition(
    Vector3 headPosition,
    Quaternion headRotation,
    Vector3 leftPosition,
    Quaternion leftRotation,
    Vector3 rightPosition,
    Quaternion rightRotation)
{
    if (head != null)
    {
        head.SetPositionAndRotation(
            headPosition, headRotation);
    }

    if (leftHand != null)
    {
        leftHand.SetPositionAndRotation(
            leftPosition, leftRotation);
    }

    if (rightHand != null)
    {
        rightHand.SetPositionAndRotation(
            rightPosition, rightRotation);
    }
}
