using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleGame2D : MonoBehaviour
{
    [Header("Levels")]
    public string[][] levels =
    {
        new string[]
        {
            "#########",
            "#.......#",
            "#..B..G.#",
            "#.......#",
            "#.P.B.G.#",
            "#.......#",
            "#########"
        },

        new string[]
        {
            "#########",
            "#..G....#",
            "#..B....#",
            "#.......#",
            "#.P..B.G#",
            "#.......#",
            "#########"
        }
    };

    string[] level;

    [Header("Settings")]
    public float moveSpeed = 12f;
    public float tileSize = 1f;

    [Header("Colors")]
    public Color floorColor = new Color(.2f,.23f,.28f);
    public Color wallColor = new Color(.08f,.1f,.15f);
    public Color goalColor = Color.green;

    Vector2Int player;

    HashSet<Vector2Int> walls = new HashSet<Vector2Int>();
    HashSet<Vector2Int> boxes = new HashSet<Vector2Int>();
    HashSet<Vector2Int> goals = new HashSet<Vector2Int>();

    Dictionary<Vector2Int, GameObject> boxObjects =
        new Dictionary<Vector2Int, GameObject>();

    GameObject playerObject;

    Stack<GameState> history = new Stack<GameState>();

    Sprite squareSprite;

    bool moving;
    bool won;

    int currentLevel;

    int moves;

    float timer;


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

        currentLevel = Random.Range(0, levels.Length);

        LoadLevel();
    }


    void Update()
    {
        if (won)
            return;


        timer += Time.deltaTime;


        if (moving)
            return;


        Vector2Int dir = Vector2Int.zero;


        if (Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow))
            dir = Vector2Int.up;


        if (Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.DownArrow))
            dir = Vector2Int.down;


        if (Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.LeftArrow))
            dir = Vector2Int.left;


        if (Input.GetKeyDown(KeyCode.D) ||
            Input.GetKeyDown(KeyCode.RightArrow))
            dir = Vector2Int.right;



        if (dir != Vector2Int.zero)
            Move(dir);



        if (Input.GetKeyDown(KeyCode.Z))
            Undo();


        if (Input.GetKeyDown(KeyCode.R))
            LoadLevel();
    }



    void CreateSquareSprite()
    {
        Texture2D tex = new Texture2D(32,32);

        Color[] pixels = new Color[32*32];


        for(int i=0;i<pixels.Length;i++)
            pixels[i] = Color.white;


        tex.SetPixels(pixels);
        tex.Apply();


        squareSprite = Sprite.Create(
            tex,
            new Rect(0,0,32,32),
            new Vector2(.5f,.5f),
            32
        );
    }



    void LoadLevel()
    {
        level = levels[currentLevel];


        walls.Clear();
        boxes.Clear();
        goals.Clear();

        boxObjects.Clear();

        history.Clear();


        foreach(Transform child in transform)
            Destroy(child.gameObject);



        moves = 0;
        timer = 0;
        won = false;


        for(int y=0;y<level.Length;y++)
        {
            for(int x=0;x<level[y].Length;x++)
            {
                Vector2Int pos =
                    new Vector2Int(x,-y);


                char tile = level[y][x];


                CreateSprite(
                    "Floor",
                    pos,
                    floorColor,
                    0
                );


                if(tile == '#')
                {
                    walls.Add(pos);

                    CreateSprite(
                        "Wall",
                        pos,
                        wallColor,
                        1
                    );
                }


                if(tile == 'G')
                {
                    goals.Add(pos);

                    CreateSprite(
                        "Goal",
                        pos,
                        goalColor,
                        1
                    );
                }


                if(tile == 'P')
                    player = pos;


                if(tile == 'B')
                {
                    boxes.Add(pos);

                    CreateBox(pos);
                }
            }
        }


        playerObject = CreateSprite(
            "Player",
            player,
            Random.ColorHSV(),
            3
        );


        Camera cam = Camera.main;


        if(cam != null)
        {
            cam.orthographic = true;

            cam.transform.position =
                new Vector3(
                    level[0].Length / 2f,
                    -level.Length / 2f,
                    -10
                );


            cam.orthographicSize =
                Mathf.Max(
                    level.Length,
                    level[0].Length
                ) * .65f;


            cam.backgroundColor =
                Random.ColorHSV(
                    0,
                    1,
                    .1f,
                    .3f
                );
        }
    }

    using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleGame2D : MonoBehaviour
{
    [Header("Levels")]
    public string[][] levels =
    {
        new string[]
        {
            "#########",
            "#.......#",
            "#..B..G.#",
            "#.......#",
            "#.P.B.G.#",
            "#.......#",
            "#########"
        },

        new string[]
        {
            "#########",
            "#..G....#",
            "#..B....#",
            "#.......#",
            "#.P..B.G#",
            "#.......#",
            "#########"
        }
    };

    string[] level;

    [Header("Settings")]
    public float moveSpeed = 12f;
    public float tileSize = 1f;

    [Header("Colors")]
    public Color floorColor = new Color(.2f,.23f,.28f);
    public Color wallColor = new Color(.08f,.1f,.15f);
    public Color goalColor = Color.green;

    Vector2Int player;

    HashSet<Vector2Int> walls = new HashSet<Vector2Int>();
    HashSet<Vector2Int> boxes = new HashSet<Vector2Int>();
    HashSet<Vector2Int> goals = new HashSet<Vector2Int>();

    Dictionary<Vector2Int, GameObject> boxObjects =
        new Dictionary<Vector2Int, GameObject>();

    GameObject playerObject;

    Stack<GameState> history = new Stack<GameState>();

    Sprite squareSprite;

    bool moving;
    bool won;

    int currentLevel;

    int moves;

    float timer;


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

        currentLevel = Random.Range(0, levels.Length);

        LoadLevel();
    }


    void Update()
    {
        if (won)
            return;


        timer += Time.deltaTime;


        if (moving)
            return;


        Vector2Int dir = Vector2Int.zero;


        if (Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow))
            dir = Vector2Int.up;


        if (Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.DownArrow))
            dir = Vector2Int.down;


        if (Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.LeftArrow))
            dir = Vector2Int.left;


        if (Input.GetKeyDown(KeyCode.D) ||
            Input.GetKeyDown(KeyCode.RightArrow))
            dir = Vector2Int.right;



        if (dir != Vector2Int.zero)
            Move(dir);



        if (Input.GetKeyDown(KeyCode.Z))
            Undo();


        if (Input.GetKeyDown(KeyCode.R))
            LoadLevel();
    }



    void CreateSquareSprite()
    {
        Texture2D tex = new Texture2D(32,32);

        Color[] pixels = new Color[32*32];


        for(int i=0;i<pixels.Length;i++)
            pixels[i] = Color.white;


        tex.SetPixels(pixels);
        tex.Apply();


        squareSprite = Sprite.Create(
            tex,
            new Rect(0,0,32,32),
            new Vector2(.5f,.5f),
            32
        );
    }



    void LoadLevel()
    {
        level = levels[currentLevel];


        walls.Clear();
        boxes.Clear();
        goals.Clear();

        boxObjects.Clear();

        history.Clear();


        foreach(Transform child in transform)
            Destroy(child.gameObject);



        moves = 0;
        timer = 0;
        won = false;


        for(int y=0;y<level.Length;y++)
        {
            for(int x=0;x<level[y].Length;x++)
            {
                Vector2Int pos =
                    new Vector2Int(x,-y);


                char tile = level[y][x];


                CreateSprite(
                    "Floor",
                    pos,
                    floorColor,
                    0
                );


                if(tile == '#')
                {
                    walls.Add(pos);

                    CreateSprite(
                        "Wall",
                        pos,
                        wallColor,
                        1
                    );
                }


                if(tile == 'G')
                {
                    goals.Add(pos);

                    CreateSprite(
                        "Goal",
                        pos,
                        goalColor,
                        1
                    );
                }


                if(tile == 'P')
                    player = pos;


                if(tile == 'B')
                {
                    boxes.Add(pos);

                    CreateBox(pos);
                }
            }
        }


        playerObject = CreateSprite(
            "Player",
            player,
            Random.ColorHSV(),
            3
        );


        Camera cam = Camera.main;


        if(cam != null)
        {
            cam.orthographic = true;

            cam.transform.position =
                new Vector3(
                    level[0].Length / 2f,
                    -level.Length / 2f,
                    -10
                );


            cam.orthographicSize =
                Mathf.Max(
                    level.Length,
                    level[0].Length
                ) * .65f;


            cam.backgroundColor =
                Random.ColorHSV(
                    0,
                    1,
                    .1f,
                    .3f
                );
        }
    }

        GameObject CreateSprite(
        string name,
        Vector2Int pos,
        Color color,
        int order)
    {
        GameObject obj = new GameObject(name);

        obj.transform.SetParent(transform);

        obj.transform.position =
            new Vector3(
                pos.x * tileSize,
                pos.y * tileSize,
                0
            );


        obj.transform.localScale =
            Vector3.one * tileSize * .9f;


        SpriteRenderer sr =
            obj.AddComponent<SpriteRenderer>();

        sr.sprite = squareSprite;
        sr.color = color;
        sr.sortingOrder = order;


        return obj;
    }



    void CreateBox(Vector2Int pos)
    {
        GameObject box =
            CreateSprite(
                "Box",
                pos,
                Random.ColorHSV(
                    0,
                    1,
                    .6f,
                    1,
                    .7f,
                    1
                ),
                2
            );


        boxObjects[pos] = box;
    }




    void Move(Vector2Int dir)
    {
        Vector2Int target =
            player + dir;


        if(walls.Contains(target))
            return;



        if(boxes.Contains(target))
        {
            Vector2Int push =
                target + dir;


            if(walls.Contains(push) ||
               boxes.Contains(push))
                return;
        }



        history.Push(
            new GameState(
                player,
                boxes
            )
        );



        if(boxes.Contains(target))
        {
            GameObject box =
                boxObjects[target];


            boxes.Remove(target);

            boxes.Add(
                target + dir
            );


            boxObjects.Remove(target);


            boxObjects[target + dir] =
                box;
        }



        player = target;

        moves++;


        StartCoroutine(Animate());
    }




    IEnumerator Animate()
    {
        moving = true;


        while(Vector3.Distance(
            playerObject.transform.position,
            new Vector3(
                player.x * tileSize,
                player.y * tileSize,
                0
            )) > .01f)
        {

            Vector3 playerTarget =
                new Vector3(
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



            foreach(var box in boxObjects)
            {
                Vector3 target =
                    new Vector3(
                        box.Key.x * tileSize,
                        box.Key.y * tileSize,
                        0
                    );


                box.Value.transform.position =
                    Vector3.MoveTowards(
                        box.Value.transform.position,
                        target,
                        moveSpeed * Time.deltaTime
                    );
            }


            yield return null;
        }




        playerObject.transform.position =
            new Vector3(
                player.x * tileSize,
                player.y * tileSize,
                0
            );



        foreach(var box in boxObjects)
        {
            box.Value.transform.position =
                new Vector3(
                    box.Key.x * tileSize,
                    box.Key.y * tileSize,
                    0
                );
        }



        moving = false;


        CheckWin();
    }





    void Undo()
    {
        if(history.Count == 0)
            return;


        GameState state =
            history.Pop();



        player =
            state.player;


        boxes =
            new HashSet<Vector2Int>(
                state.boxes
            );



        foreach(GameObject box in boxObjects.Values)
            Destroy(box);



        boxObjects.Clear();



        foreach(Vector2Int pos in boxes)
            CreateBox(pos);



        playerObject.transform.position =
            new Vector3(
                player.x * tileSize,
                player.y * tileSize,
                0
            );


        won = false;
    }
            if(won)
        {
            GUI.Label(
                new Rect(
                    Screen.width / 2 - 100,
                    Screen.height / 2 - 30,
                    300,
                    60
                ),
                "LEVEL COMPLETE!",
                style
            );
        }
    }
}