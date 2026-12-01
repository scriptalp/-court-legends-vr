private Font menuFont;

void Start()
{
    menuFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

    if (menuCanvas == null)
        CreateCanvas();

    CreateMenu();
}

void CreateCanvas()
{
    GameObject canvasObject = new GameObject("Court Legends Menu");

    menuCanvas = canvasObject.AddComponent<Canvas>();
    menuCanvas.renderMode = RenderMode.WorldSpace;

    canvasObject.AddComponent<CanvasScaler>();
    canvasObject.AddComponent<GraphicRaycaster>();

    RectTransform rect = menuCanvas.GetComponent<RectTransform>();
    rect.sizeDelta = new Vector2(800, 650);
    rect.localScale = Vector3.one * 0.0015f;
}

void CreateMenu()
{
    GameObject background = CreatePanel(
        "Menu Background",
        menuCanvas.transform,
        new Vector2(800, 650),
        new Vector2(0, 0),
        new Color(0.035f, 0.045f, 0.075f, 0.97f)
    );

    CreateText(
        "COURT LEGENDS",
        background.transform,
        new Vector2(0, 245),
        new Vector2(650, 90),
        48,
        new Color(0.1f, 0.65f, 1f)
    );

    CreateText(
        "YOUR COURT. YOUR GAME.",
        background.transform,
        new Vector2(0, 195),
        new Vector2(650, 45),
        22,
        Color.white
    );

    string[] buttons =
    {
        "PLAY",
        "SHOOTAROUND",
        "COURTS",
        "AVATAR",
        "SHOP",
        "STATS",
        "SETTINGS"
    };

    for (int i = 0; i < buttons.Length; i++)
    {
        int y = 115 - (i * 75);

        CreateButton(
            buttons[i],
            background.transform,
            new Vector2(0, y),
            new Vector2(500, 60)
        );
    }
}

GameObject CreatePanel(
    string name,
    Transform parent,
    Vector2 size,
    Vector2 position,
    Color color)
{
    GameObject obj = new GameObject(name);

    obj.transform.SetParent(parent, false);

    RectTransform rect = obj.AddComponent<RectTransform>();
    rect.sizeDelta = size;
    rect.anchoredPosition = position;

    Image image = obj.AddComponent<Image>();
    image.color = color;

    return obj;
}

void CreateButton(
    string label,
    Transform parent,
    Vector2 position,
    Vector2 size)
{
    GameObject buttonObject = CreatePanel(
        label + " Button",
        parent,
        size,
        position,
        new Color(0.08f, 0.15f, 0.25f, 1f)
    );

    Button button = buttonObject.AddComponent<Button>();

    Text text = CreateText(
        label,
        buttonObject.transform,
        Vector2.zero,
        size,
        26,
        Color.white
    );

    text.alignment = TextAnchor.MiddleCenter;

    button.onClick.AddListener(() => OnMenuButton(label));
}

Text CreateText(
    string content,
    Transform parent,
    Vector2 position,
    Vector2 size,
    int fontSize,
    Color color)
{
    GameObject obj = new GameObject(content);

    obj.transform.SetParent(parent, false);

    RectTransform rect = obj.AddComponent<RectTransform>();
    rect.sizeDelta = size;
    rect.anchoredPosition = position;

    Text text = obj.AddComponent<Text>();
    text.text = content;
    text.font = menuFont;
    text.fontSize = fontSize;
    text.color = color;
    text.alignment = TextAnchor.MiddleCenter;

    return text;
}

void OnMenuButton(string button)
{
    Debug.Log("COURT LEGENDS: " + button + " selected!");
}
