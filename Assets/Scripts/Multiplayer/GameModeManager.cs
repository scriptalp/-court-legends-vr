[Header("Match Settings")]
public GameMode currentMode = GameMode.None;

public int teamOneScore;
public int teamTwoScore;

public int targetScore = 11;

public UnityEvent onMatchStarted;
public UnityEvent onMatchEnded;

public bool matchActive;

public void StartOneVOne()
{
    StartGame(GameMode.OneVOne, 11);
}

public void StartTwoVTwo()
{
    StartGame(GameMode.TwoVTwo, 15);
}

public void StartShootaround()
{
    StartGame(GameMode.Shootaround, 0);
}

void StartGame(GameMode mode, int score)
{
    currentMode = mode;
    targetScore = score;

    teamOneScore = 0;
    teamTwoScore = 0;

    matchActive = true;

    Debug.Log("COURT LEGENDS: Started " + mode);

    onMatchStarted?.Invoke();
}

public void AddPoints(int team, int points)
{
    if (!matchActive || currentMode == GameMode.Shootaround)
        return;

    if (team == 1)
        teamOneScore += points;
    else if (team == 2)
        teamTwoScore += points;

    CheckWinner();
}

void CheckWinner()
{
    if (teamOneScore >= targetScore ||
        teamTwoScore >= targetScore)
    {
        EndMatch();
    }
}

public void EndMatch()
{
    if (!matchActive) return;

    matchActive = false;

    Debug.Log("COURT LEGENDS: MATCH FINISHED!");

    onMatchEnded?.Invoke();
}

public void ReturnToLobby()
{
    matchActive = false;
    currentMode = GameMode.None;

    teamOneScore = 0;
    teamTwoScore = 0;

    Debug.Log("Returned to COURT LEGENDS lobby.");
}

