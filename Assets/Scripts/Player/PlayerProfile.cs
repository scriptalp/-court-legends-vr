public int wins = 0;
public int losses = 0;
public int totalPoints = 0;

public int XPRequired()
{
    return level * 500;
}

public void AddXP(int amount)
{
    xp += amount;

    while (xp >= XPRequired())
    {
        xp -= XPRequired();
        level++;

        Debug.Log("LEVEL UP! You are now level " + level);
    }
}

public void RecordWin()
{
    wins++;
    AddXP(150);
}

public void RecordLoss()
{
    losses++;
    AddXP(50);
}

public void AddPoints(int amount)
{
    totalPoints += amount;
}

public void ChangeUsername(string newName)
{
    if (string.IsNullOrWhiteSpace(newName))
        return;

    profile.username = newName.Trim();
}

public void SaveProfile()
{
    PlayerPrefs.SetString("Username", profile.username);
    PlayerPrefs.SetInt("Level", profile.level);
    PlayerPrefs.SetInt("XP", profile.xp);
    PlayerPrefs.SetInt("Wins", profile.wins);
    PlayerPrefs.SetInt("Losses", profile.losses);
    PlayerPrefs.SetInt("Points", profile.totalPoints);

    PlayerPrefs.Save();
}

public void LoadProfile()
{
    profile.username = PlayerPrefs.GetString("Username", "Rookie");
    profile.level = PlayerPrefs.GetInt("Level", 1);
    profile.xp = PlayerPrefs.GetInt("XP", 0);
    profile.wins = PlayerPrefs.GetInt("Wins", 0);
    profile.losses = PlayerPrefs.GetInt("Losses", 0);
    profile.totalPoints = PlayerPrefs.GetInt("Points", 0);
}

void Awake()
{
    LoadProfile();
}

void OnApplicationQuit()
{
    SaveProfile();
}
