[Header("Settings")]
public bool useLeftWrist = true;
public KeyCode testKey = KeyCode.M;

private bool isOpen;

void Start()
{
    if (menuPanel != null)
        menuPanel.SetActive(false);
}

void Update()
{
    if (Input.GetKeyDown(testKey))
        ToggleMenu();
}

public void ToggleMenu()
{
    isOpen = !isOpen;

    if (menuPanel != null)
        menuPanel.SetActive(isOpen);
}

public void CloseMenu()
{
    isOpen = false;

    if (menuPanel != null)
        menuPanel.SetActive(false);
}

public void OpenMenu()
{
    isOpen = true;

    if (menuPanel != null)
        menuPanel.SetActive(true);
}
