using System;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class BlockController : MonoBehaviour
{
    public Vector3 rotationPoint; // The point around which the block will rotate
    private float previousTime; // The time of the last movement
    public float fallTime = 0.8f; // The time interval for the block to fall down by 1 unit
    public static int height = 20; // The height of the game area
    public static int width = 10; // The width of the game area
    public static Transform[,] grid = new Transform[width, height]; // The grid to keep track of the blocks in the game area
    public int score = 0; // The player's score

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        BlockControll(); // Call the BlockControll method to handle the block movement and rotation
    }

    void BlockControll()
    {
        // Press Left and Right keys to move the blocks
        if (Input.GetKeyDown(KeyCode.LeftArrow)) // When press left arrow key, move the block to left
        {
            transform.position += new Vector3(-1, 0, 0);
            if (!ValidMove()) // If the block is out of bounds, move it back to the original position
            {
                transform.position += new Vector3(1, 0, 0);
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow)) // When press right arrow key, move the block to right
        {
            transform.position += new Vector3(1, 0, 0);
            if (!ValidMove()) // If the block is out of bounds, move it back to the original position
            {
                transform.position += new Vector3(-1, 0, 0);
            }
        }

        // Press Q and E Keys to rotate the blocks
        if (Input.GetKeyDown(KeyCode.Q)) // When press Q key, rotate the block 90 drgees clockwise around the rotation point
        {
            transform.RotateAround(transform.TransformPoint(rotationPoint), new Vector3(0, 0, 1), 90);
            if (!ValidMove()) // If the block is out of bounds, rotate it back to the original position
            {
                transform.RotateAround(transform.TransformPoint(rotationPoint), new Vector3(0, 0, 1), -90);
            }
        }
        else if (Input.GetKeyDown(KeyCode.E)) // When press E key, rotate the block 90 drgees counterclockwise around the rotation point
        {
            transform.RotateAround(transform.TransformPoint(rotationPoint), new Vector3(0, 0, 1), -90);
            if (!ValidMove()) // If the block is out of bounds, rotate it back to the original position
            {
                transform.RotateAround(transform.TransformPoint(rotationPoint), new Vector3(0, 0, 1), 90);
            }
        }

        // Press Down and Space keys to move down or drop the blocks
        if (Time.time - previousTime > (Input.GetKey(KeyCode.DownArrow) ? fallTime / 10 : fallTime))
        {
            transform.position += new Vector3(0, -1, 0);
            if (!ValidMove()) // If the block is out of bounds, move it back to the original position and disable the script
            {
                transform.position += new Vector3(0, 1, 0);// Move the block back to the last valid position
                AddToGrid(); // Add the block to the grid when it is fixed in place
                CheckForLines(); // Check if there are any complete lines in the grid and delete them

                enabled = false; // Disable the script to stop the block from moving
                FindAnyObjectByType<BlockSpawner>().SpawnBlocks(); // Spawn a new block when the current block is fixed in place
            }

            previousTime = Time.time; // Update the time of the last movement
        }
        else if (Input.GetKeyDown(KeyCode.Space)) // When press space key, drop the block to the bottom of the game area
        {
            while (ValidMove())
            {
                transform.position += new Vector3(0, -1, 0);
            }
            transform.position += new Vector3(0, 1, 0); // Move the block back to the last valid position
            AddToGrid(); // Add the block to the grid when it is fixed in place
            CheckForLines(); // Check if there are any complete lines in the grid and delete them

            enabled = false; // Disable the script to stop the block from moving
            FindAnyObjectByType<BlockSpawner>().SpawnBlocks();
        }

        if (Input.GetKeyDown(KeyCode.Escape)) // When press escape key, quit the game
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // If the game is running in the Unity Editor, stop playing
#else
            Application.Quit();
#endif
        }

        if (Input.GetKeyDown(KeyCode.R)) // When press R key, restart the game by reloading the current scene
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }

    void CheckForLines()
    {
        for (int i = height - 1; i >= 0; i--)
        {
            if (HasLine(i)) // If there is a complete line at row i, delete the line and move all the lines above it down by 1 unit
            {
                score += 100; // Increase the score by 100 points for each complete line
                DeleteLine(i);
                MoveDownLines(i);
            }
        }
    }

    bool HasLine(int i)
    {
        for (int j = 0; j < width; j++)
        {
            if (grid[j, i] == null) // If there is an empty space in the line, return false
            {
                return false;
            }
        }
        return true; // If there is no empty space in the line, return true
    }

    void DeleteLine(int i)
    {
        for (int j = 0; j < width; j++)
        {
            Destroy(grid[j, i].gameObject); // Destroy the block at row i and column j
            grid[j, i] = null; // Set the grid position to null after destroying the block
        }
    }

    void MoveDownLines(int i)
    {
        for (int k = i; k < height; k++)
        {
            for (int j = 0; j < width; j++)
            {
                if (grid[j, k] != null) // If there is a block at row k and column j, move it down by 1 unit and update the grid position
                {
                    grid[j, k - 1] = grid[j, k]; // Move the block down in the grid
                    grid[j, k] = null; // Set the current grid position to null after moving the block
                    grid[j, k - 1].position += new Vector3(0, -1, 0); // Move the block down in the game area
                }
            }
        }
    }

    void AddToGrid()
    {
        foreach(Transform child in transform)
        {
            int x = Mathf.RoundToInt(child.position.x);
            int y = Mathf.RoundToInt(child.position.y);
            grid[x, y] = child; // Add the block to the grid at the corresponding position
        }
    }

    public bool ValidMove()
    {
        foreach(Transform child in transform)
        {
            int x = Mathf.RoundToInt(child.position.x);
            int y = Mathf.RoundToInt(child.position.y);
            if(x < 0 || x >= width || y < 0 || y >= height) // Check if the block is out of bounds
            {
                return false;
            }

            if(grid[x, y] != null) // Check if the block is colliding with another block in the grid
            {
                return false;
            }
        }
        return true;
    }
} 