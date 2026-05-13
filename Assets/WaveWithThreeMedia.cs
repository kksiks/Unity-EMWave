using UnityEngine;

public class WaveWithThreeMedia : MonoBehaviour
{
    [Header("Волна")]
    public float amplitude = 4f;
    public float speed = 2.5f;
    public int points = 600;
    public float width = 12f;

    [Header("Параметры сред")]
    public float lambda1 = 2.2f;
    public float lambda2 = 1.2f;
    public float attenuation = 0.1f;
    public float boundaryX = 0f;

    [Header("Жёлтая зона (стекло)")]
    public Color zoneColor = new Color(1f, 0.9f, 0f, 0.3f);
    public float zoneStart = 0f;
    public float zoneEnd = 5.5f;

    [Header("Стена (циклический нагрев: красный → жёлтый)")]
    public float wallX = 5.5f;
    public Color wallCool = Color.red;      // начальный цвет 
    public Color wallHot = Color.yellow;    // финальный цвет 
    public float heatDuration = 10f;        // время нагрева 

    [Header("Цвета волн и осей")]
    public Color eColor = Color.red;
    public Color hColor = Color.blue;
    public Color axisColor = Color.black;

    [Header("Управление камерой")]
    public float cameraMoveSpeed = 8f;
    public float mouseSensitivity = 2f;

    private LineRenderer eLine, hLine;
    private float time;
    private GameObject wallObj;
    private Renderer wallRenderer;
    private float cameraPitch = 0f;
    private float cameraYaw = 0f;
    private float wallHeatTimer = 0f;

    void Start()
    {
        Camera cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.white;
        cam.transform.position = new Vector3(-7f, 5f, -9f);
        cam.transform.rotation = Quaternion.Euler(22f, 48f, 0f);
        cameraYaw = cam.transform.eulerAngles.y;
        cameraPitch = cam.transform.eulerAngles.x;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        foreach (Transform child in transform) Destroy(child.gameObject);

        CreateAxesAndLetters();
        CreateYellowZone();
        CreateWall();

        
        Vector3 pStart = new Vector3(-5f, 4.5f, 0);
        Vector3 pEnd = new Vector3(1f, 4.5f, 0);
        DrawArrowLine(pStart, pEnd, Color.red, "PoyntingArrow");
        DrawLetterP(new Vector3(-3.5f, 4.0f, 0), 0.4f, Color.red);

        eLine = gameObject.AddComponent<LineRenderer>();
        eLine.positionCount = points;
        eLine.startWidth = 0.06f;
        eLine.endWidth = 0.06f;
        eLine.material = new Material(Shader.Find("Sprites/Default"));
        eLine.startColor = eColor;
        eLine.endColor = eColor;

        GameObject hObj = new GameObject("H_wave");
        hObj.transform.SetParent(transform);
        hLine = hObj.AddComponent<LineRenderer>();
        hLine.positionCount = points;
        hLine.startWidth = 0.06f;
        hLine.endWidth = 0.06f;
        hLine.material = new Material(Shader.Find("Sprites/Default"));
        hLine.startColor = hColor;
        hLine.endColor = hColor;
    }

    void CreateAxesAndLetters()
    {
        DrawLine(new Vector3(-6f, 0, 0), new Vector3(6f, 0, 0), axisColor, "X_axis");
        DrawArrow(new Vector3(6f, 0, 0), Vector3.right, axisColor, "X_arrow");
        DrawLine(new Vector3(-5.5f, -2.5f, 0), new Vector3(-5.5f, 3.5f, 0), axisColor, "Y_axis");
        DrawArrow(new Vector3(-5.5f, 3.5f, 0), Vector3.up, axisColor, "Y_arrow");
        DrawLine(new Vector3(-5.5f, 0, -3f), new Vector3(-5.5f, 0, 3f), axisColor, "Z_axis");
        DrawArrow(new Vector3(-5.5f, 0, 3f), Vector3.forward, axisColor, "Z_arrow");

        DrawLetterX(new Vector3(6.2f, -0.2f, 0), 0.4f);
        DrawLetterY_Fixed(new Vector3(-5.8f, 3.6f, 0), 0.4f);
        DrawLetterZ_Small(new Vector3(-5.8f, -0.2f, 3.2f), 0.3f);
        DrawLetterO(new Vector3(-5.8f, -0.2f, 0), 0.3f);
    }

    void CreateYellowZone()
    {
        float w = zoneEnd - zoneStart;
        float cx = (zoneStart + zoneEnd) / 2f;
        GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        zone.name = "GlassZone";
        zone.transform.SetParent(transform);
        zone.transform.position = new Vector3(cx, 0, 0);
        zone.transform.localScale = new Vector3(w, 4.5f, 5.5f);
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = zoneColor;
        zone.GetComponent<Renderer>().material = mat;
    }

    void CreateWall()
    {
        wallObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wallObj.name = "Wall";
        wallObj.transform.SetParent(transform);
        // Центр стены на Y=0, чтобы синусоида била в середину
        wallObj.transform.position = new Vector3(wallX, 0f, 0);
        wallObj.transform.localScale = new Vector3(0.6f, 8f, 6f);
        wallRenderer = wallObj.GetComponent<Renderer>();
        if (wallRenderer != null)
            wallRenderer.material.color = wallCool; // начинаем с красного
    }

   
    void DrawLine(Vector3 a, Vector3 b, Color c, string name)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform);
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, a);
        lr.SetPosition(1, b);
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = c;
        lr.endColor = c;
    }

    void DrawArrow(Vector3 pos, Vector3 dir, Color c, string name)
    {
        GameObject arrow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        arrow.name = name;
        arrow.transform.SetParent(transform);
        arrow.transform.position = pos;
        arrow.transform.localScale = new Vector3(0.1f, 0.25f, 0.1f);
        if (dir == Vector3.right) arrow.transform.rotation = Quaternion.Euler(0, 0, 90);
        else if (dir == Vector3.up) arrow.transform.rotation = Quaternion.Euler(0, 0, 0);
        else if (dir == Vector3.forward) arrow.transform.rotation = Quaternion.Euler(90, 0, 0);
        arrow.GetComponent<Renderer>().material.color = c;
        Destroy(arrow.GetComponent<Collider>());
    }

    void DrawArrowLine(Vector3 start, Vector3 end, Color color, string name)
    {
        DrawLine(start, end, color, name + "_line");
        Vector3 dir = (end - start).normalized;
        Vector3 perp = Vector3.Cross(dir, Vector3.forward).normalized;
        float headSize = 0.3f;
        Vector3 tip = end;
        Vector3 left = tip - dir * headSize + perp * (headSize * 0.5f);
        Vector3 right = tip - dir * headSize - perp * (headSize * 0.5f);
        DrawLine(tip, left, color, name + "_head_left");
        DrawLine(tip, right, color, name + "_head_right");
        DrawLine(left, right, color, name + "_head_base");
    }

    void DrawLetterX(Vector3 p, float s)
    {
        DrawLine(p + new Vector3(-s, -s, 0), p + new Vector3(s, s, 0), axisColor, "X1");
        DrawLine(p + new Vector3(-s, s, 0), p + new Vector3(s, -s, 0), axisColor, "X2");
    }

    void DrawLetterY_Fixed(Vector3 p, float s)
    {
        DrawLine(p, p + new Vector3(-s, s, 0), axisColor, "Y1");
        DrawLine(p, p + new Vector3(s, s, 0), axisColor, "Y2");
        DrawLine(p, p + new Vector3(0, -s - 0.3f, 0), axisColor, "Y3");
    }

    void DrawLetterZ_Small(Vector3 p, float s)
    {
        DrawLine(p + new Vector3(-s, s, 0), p + new Vector3(s, s, 0), axisColor, "Z1");
        DrawLine(p + new Vector3(s, s, 0), p + new Vector3(-s, -s, 0), axisColor, "Z2");
        DrawLine(p + new Vector3(-s, -s, 0), p + new Vector3(s, -s, 0), axisColor, "Z3");
    }

    void DrawLetterO(Vector3 p, float s)
    {
        int seg = 24;
        for (int i = 0; i < seg; i++)
        {
            float a1 = i * 360f / seg * Mathf.Deg2Rad;
            float a2 = (i + 1) * 360f / seg * Mathf.Deg2Rad;
            Vector3 p1 = p + new Vector3(Mathf.Cos(a1) * s, Mathf.Sin(a1) * s, 0);
            Vector3 p2 = p + new Vector3(Mathf.Cos(a2) * s, Mathf.Sin(a2) * s, 0);
            DrawLine(p1, p2, axisColor, "O_" + i);
        }
    }

    void DrawLetterP(Vector3 p, float s, Color c)
    {
        DrawLine(p + new Vector3(-s, s, 0), p + new Vector3(-s, -s, 0), c, "P_vert");
        DrawLine(p + new Vector3(-s, s, 0), p + new Vector3(0, s, 0), c, "P_top");
        DrawLine(p + new Vector3(0, s, 0), p + new Vector3(0, 0, 0), c, "P_mid");
        DrawLine(p + new Vector3(-s, 0, 0), p + new Vector3(0, 0, 0), c, "P_mid_hor");
    }

    void Update()
    {
        // Управление камерой
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        cameraYaw += mouseX;
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);
        Camera.main.transform.rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = Camera.main.transform.right * moveX + Camera.main.transform.forward * moveZ;
        Camera.main.transform.position += move * cameraMoveSpeed * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Escape)) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        if (Input.GetMouseButtonDown(0)) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }

        // Волна
        time += Time.deltaTime * speed;
        Vector3[] eP = new Vector3[points];
        Vector3[] hP = new Vector3[points];
        for (int i = 0; i < points; i++)
        {
            float x = (float)i / (points - 1) * width - width / 2f;
            float val = 0f;
            if (x < boundaryX)
                val = amplitude * Mathf.Cos(2 * Mathf.PI / lambda1 * x - time);
            else if (x < wallX)
            {
                float decay = Mathf.Exp(-attenuation * (x - boundaryX));
                val = amplitude * decay * Mathf.Cos(2 * Mathf.PI / lambda2 * x - time);
            }
            eP[i] = new Vector3(x, val, 0);
            hP[i] = new Vector3(x, 0, -val);
        }
        eLine.SetPositions(eP);
        hLine.SetPositions(hP);

        // Циклический нагрев: 
        if (wallRenderer != null)
        {
            wallHeatTimer += Time.deltaTime;
            float t = Mathf.Clamp01(wallHeatTimer / heatDuration);
            if (t >= 1f)
            {
                t = 0f;
                wallHeatTimer = 0f;
            }
            Color currentColor = Color.Lerp(wallCool, wallHot, t);
            wallRenderer.material.color = currentColor;
        }
    }
}