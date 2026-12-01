using UnityEngine;

public class GymBuilder : MonoBehaviour { [Header("Court Settings")] public float courtLength = 28f; public float courtWidth = 15f;

[Header("Colors")]
public Color floorColor = new Color(0.55f, 0.30f, 0.12f);
public Color wallColor = new Color(0.08f, 0.09f, 0.12f);

void Start()
{
    BuildFloor();
    BuildWalls();
    BuildLighting();
    BuildHoop(new Vector3(0, 0, 12));
    BuildHoop(new Vector3(0, 0, -12));
}

void BuildFloor()
{
    GameObject floor = GameObject.CreatePrimitive(
        PrimitiveType.Cube);

    floor.name = "Basketball Court";
    floor.transform.position = new Vector3(0, -0.15f, 0);
    floor.transform.localScale =
        new Vector3(courtWidth, 0.3f, courtLength);

    SetColor(floor, floorColor);
}

void BuildWalls()
{
    CreateWall(new Vector3(0, 5, 14),
        new Vector3(30, 10, 0.5f));

    CreateWall(new Vector3(0, 5, -14),
        new Vector3(30, 10, 0.5f));

    CreateWall(new Vector3(15, 5, 0),
        new Vector3(0.5f, 10, 28));

    CreateWall(new Vector3(-15, 5, 0),
        new Vector3(0.5f, 10, 28));
}

void CreateWall(Vector3 position, Vector3 scale)
{
    GameObject wall = GameObject.CreatePrimitive(
        PrimitiveType.Cube);

    wall.transform.position = position;
    wall.transform.localScale = scale;

    SetColor(wall, wallColor);
}

void BuildLighting()
{
    GameObject lightObject = new GameObject("Gym Lighting");

    Light light = lightObject.AddComponent<Light>();
    light.type = LightType.Directional;
    light.intensity = 1.1f;
    light.color = new Color(0.8f, 0.9f, 1f);

    lightObject.transform.rotation =
        Quaternion.Euler(50, -30, 0);
}

void BuildHoop(Vector3 position)
{
    GameObject pole = GameObject.CreatePrimitive(
        PrimitiveType.Cylinder);

    pole.name = "Hoop Pole";
    pole.transform.position =
        position + new Vector3(0, 1.5f, 0);

    pole.transform.localScale =
        new Vector3(0.15f, 1.5f, 0.15f);

    GameObject backboard = GameObject.CreatePrimitive(
        PrimitiveType.Cube);

    backboard.name = "Backboard";
    backboard.transform.position =
        position + new Vector3(0, 3.2f, 0);

    backboard.transform.localScale =
        new Vector3(1.8f, 1.1f, 0.12f);

    GameObject rim = GameObject.CreatePrimitive(
        PrimitiveType.Cylinder);

    rim.name = "Basketball Rim";
    rim.transform.position =
        position + new Vector3(0, 2.65f, -0.8f);

    rim.transform.localScale =
        new Vector3(0.23f, 0.035f, 0.23f);
}

void SetColor(GameObject obj, Color color)
{
    Renderer renderer = obj.GetComponent<Renderer>();

    if (renderer == null) return;

    Material material = new Material(
        Shader.Find("Universal Render Pipeline/Lit"));

    material.color = color;
    renderer.material = material;
}


}
