private Text blueScore;
private Text orangeScore;
private Text timerText;
private Text statusText;

private float matchTime;

void Start()
{
    CreateScoreboard();
}

void Update()
{
    if (gameManager == null) return;

    blueScore.text = gameManager.teamOneScore.ToString();
    orangeScore.text = gameManager.teamTwoScore.ToString();

    if (gameManager.matchActive)
    {
        matchTime += Time.deltaTime;

        int minutes = Mathf.FloorToInt(matchTime / 60);
        int seconds = Mathf.FloorToInt(matchTime % 60);

        timerText.text =
            minutes.ToString("00") + ":" +
            seconds.ToString("00");

        statusText.text = "MATCH LIVE";
    }
    else
    {
        statusText.text = "WAITING FOR MATCH";
    }
}

void CreateScoreboard()
{
    GameObject canvasObject = new GameObject("Court Scoreboard");

    Canvas canvas = canvasObject.AddComponent<Canvas>();
    canvas.renderMode = RenderMode.WorldSpace;

    canvasObject.AddComponent<CanvasScaler>();

    RectTransform canvasRect =
        canvas.GetComponent<RectTransform>();

    canvasRect.sizeDelta = new Vector2(800, 400);
    canvasRect.localScale = Vector3.one * 0.005f;

    CreateText(canvas.transform, "COURT LEGENDS",
        new Vector2(0, 145), 45, Color.white);

    blueScore = CreateText(canvas.transform, "0",
        new Vector2(-220, 35), 100, Color.cyan);

    orangeScore = CreateText(canvas.transform, "0",
        new Vector2(220, 35), 100, new Color(1f, 0.45f, 0f));

    timerText = CreateText(canvas.transform, "00:00",
        new Vector2(0, -75), 50, Color.white);

    statusText = CreateText(canvas.transform, "WAITING FOR MATCH",
        new Vector2(0, -145), 25, Color.white);
}

Text CreateText(Transform parent, string value,
    Vector2 position, int size, Color color)
{
    GameObject obj = new GameObject(value);

    obj.transform.SetParent(parent, false);

    RectTransform rect = obj.AddComponent<RectTransform>();

    rect.sizeDelta = new Vector2(500, 100);
    rect.anchoredPosition = position;

    Text text = obj.AddComponent<Text>();

    text.text = value;
    text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
    text.fontSize = size;
    text.color = color;
    text.alignment = TextAnchor.MiddleCenter;

    return text;
}
