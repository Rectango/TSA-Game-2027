
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleGame2D : MonoBehaviour
{
    [Header("Level")]
    public string[] level =
    {
        "#########",
        "#.......#",
        "#..B....#",
        "#..#....#",
        "#.P.B.G.#",
        "#.......#",
        "#########"
    };

    [Header("Settings")]
    public float moveSpeed = 12f;
    public float tileSize = 1f;

    [Header("Colors")]
    public Color floorColor = new Color(.2f, .23f, .28f);
    public Color wallColor = new Color(.08f, .1f, .15f);
    public Color playerColor = Color.cyan;
    public Color boxColor = new Color(1f, .55f, .2f);
    public Color goalColor = Color.green;

    Vector2Int player;

    HashSet<Vector2Int> walls = new HashSet<Vector2Int>();
    HashSet<Vector2Int> boxes = new HashSet<Vector2Int>();
    HashSet<Vector2Int> goals = new HashSet<Vector2Int>();

    Dictionary<Vector2Int, GameObject> boxObjects =
        new Dictionary<Vector2Int, GameObject>();

    GameObject playerObject;

    Stack<GameState> history = new Stack<GameState>();

    bool moving;
    bool won;

    Sprite squareSprite;

    class GameState
    {
        public Vector2Int player;
        public HashSet<Vector2Int> boxes;

        public GameState(Vector2Int p, HashSet<Vector2Int> b)
        {
            player = p;
            boxes = new HashSet<Vector2Int>(b);
        }
    }

    void Start()
    {
        CreateSquareSprite();
        BuildLevel();
    }

    void Update()
    {
        if (moving || won) return;

        Vector2Int direction = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow))
            direction = Vector2Int.up;

        else if (Input.GetKeyDown(KeyCode.S) ||
                 Input.GetKeyDown(KeyCode.DownArrow))
            direction = Vector2Int.down;

        else if (Input.GetKeyDown(KeyCode.A) ||
                 Input.GetKeyDown(KeyCode.LeftArrow))
            direction = Vector2Int.left;

        else if (Input.GetKeyDown(KeyCode.D) ||
                 Input.GetKeyDown(KeyCode.RightArrow))
            direction = Vector2Int.right;

        if (direction != Vector2Int.zero)
            Move(direction);

        if (Input.GetKeyDown(KeyCode.Z))
            Undo();

        if (Input.GetKeyDown(KeyCode.R))
            Restart();
    }

    // CREATE SPRITE
    void CreateSquareSprite()
    {
        Texture2D texture = new Texture2D(32, 32);

        Color[] pixels = new Color[32 * 32];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.white;

        texture.SetPixels(pixels);
        texture.Apply();

        squareSprite = Sprite.Create(
            texture,
            new Rect(0, 0, 32, 32),
            new Vector2(.5f, .5f),
            32
        );
    }

    // BUILD LEVEL
    void BuildLevel()
    {
        walls.Clear();
        boxes.Clear();
        goals.Clear();
        boxObjects.Clear();
        history.Clear();

        foreach (Transform child in transform)
            Destroy(child.gameObject);

        playerObject = null;

        for (int y = 0; y < level.Length; y++)
        {
            for (int x = 0; x < level[y].Length; x++)
            {
                Vector2Int pos = new Vector2Int(x, -y);

                char tile = level[y][x];

                CreateSprite("Floor", pos, floorColor, 0);

                if (tile == '#')
                {
                    walls.Add(pos);
                    CreateSprite("Wall", pos, wallColor, 1);
                }

                if (tile == 'G' || tile == '*' || tile == '+')
                {
                    goals.Add(pos);
                    CreateSprite("Goal", pos, goalColor, 1);
                }

                if (tile == 'P' || tile == '+')
                    player = pos;

                if (tile == 'B' || tile == '*')
                {
                    boxes.Add(pos);
                    CreateBox(pos);
                }
            }
        }

        playerObject = CreateSprite(
            "Player", player, playerColor, 3
        );

        // CAMERA FIX
        Camera cam = Camera.main;

        if (cam == null)
            cam = FindObjectOfType<Camera>();

        if (cam != null)
        {
            cam.orthographic = true;

            cam.transform.position = new Vector3(
                (level[0].Length - 1) / 2f,
                -(level.Length - 1) / 2f,
                -10f
            );

            cam.transform.rotation = Quaternion.identity;

            cam.orthographicSize =
                Mathf.Max(level.Length, level[0].Length) * 0.65f;

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor =
                new Color(0.08f, 0.09f, 0.13f);
        }

        won = false;
    }

    // CREATE GAME OBJECT
    GameObject CreateSprite(
        string name,
        Vector2Int pos,
        Color color,
        int order)
    {
        GameObject obj = new GameObject(name);

        obj.transform.SetParent(transform);

        obj.transform.position = new Vector3(
            pos.x * tileSize,
            pos.y * tileSize,
            0
        );

        obj.transform.localScale =
            Vector3.one * tileSize * 0.9f;

        SpriteRenderer sr =
            obj.AddComponent<SpriteRenderer>();

        sr.sprite = squareSprite;
        sr.color = color;
        sr.sortingOrder = order;

        return obj;
    }

    // CREATE BOX
    void CreateBox(Vector2Int pos)
    {
        boxObjects[pos] = CreateSprite(
            "Box", pos, boxColor, 2
        );
    }

    // MOVEMENT
    void Move(Vector2Int dir)
    {
        Vector2Int target = player + dir;

        if (walls.Contains(target))
            return;

        Vector2Int boxTarget = target + dir;

        if (boxes.Contains(target))
        {
            if (walls.Contains(boxTarget) ||
                boxes.Contains(boxTarget))
                return;
        }

        history.Push(new GameState(player, boxes));

        if (boxes.Contains(target))
        {
            GameObject box = boxObjects[target];

            boxes.Remove(target);
            boxes.Add(boxTarget);

            boxObjects.Remove(target);
            boxObjects[boxTarget] = box;
        }

        player = target;

        StartCoroutine(Animate());
    }

    // ANIMATION
    IEnumerator Animate()
    {
        moving = true;

        while (Vector3.Distance(
            playerObject.transform.position,
            new Vector3(
                player.x * tileSize,
                player.y * tileSize,
                0
            )) > 0.01f)
        {
            Vector3 playerTarget = new Vector3(
                player.x * tileSize,
                player.y * tileSize,
                0
            );

            playerObject.transform.position =
                Vector3.MoveTowards(
                    playerObject.transform.position,
                    playerTarget,
                    moveSpeed * Time.deltaTime
                );

            foreach (var entry in boxObjects)
            {
                Vector3 target = new Vector3(
                    entry.Key.x * tileSize,
                    entry.Key.y * tileSize,
                    0
                );

                entry.Value.transform.position =
                    Vector3.MoveTowards(
                        entry.Value.transform.position,
                        target,
                        moveSpeed * Time.deltaTime
                    );
            }

            yield return null;
        }

        playerObject.transform.position = new Vector3(
            player.x * tileSize,
            player.y * tileSize,
            0
        );

        foreach (var entry in boxObjects)
        {
            entry.Value.transform.position = new Vector3(
                entry.Key.x * tileSize,
                entry.Key.y * tileSize,
                0
            );
        }

        moving = false;

        CheckWin();
    }

    // UNDO
    void Undo()
    {
        if (history.Count == 0 || moving)
            return;

        GameState state = history.Pop();

        player = state.player;
        boxes = new HashSet<Vector2Int>(state.boxes);

        foreach (var box in boxObjects.Values)
            Destroy(box);

        boxObjects.Clear();

        foreach (Vector2Int pos in boxes)
            CreateBox(pos);

        playerObject.transform.position = new Vector3(
            player.x * tileSize,
            player.y * tileSize,
            0
        );

        won = false;
    }

    // RESTART
    void Restart()
    {
        if (!moving)
            BuildLevel();
    }

    // WIN CHECK
    void CheckWin()
    {
        foreach (Vector2Int goal in goals)
        {
            if (!boxes.Contains(goal))
                return;
        }

        won = true;

        Debug.Log("LEVEL COMPLETE!");
    }
}
