using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public AudioSource BgmSource; // The audio source component to play the game over sound
    public GameObject GameOver;
    public GameObject[] Blockprefabs; // An array of block prefabs to spawn from

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnBlocks(); //  Call the SpawnBlocks method to spawn the first block when the game starts
    }

    public void SpawnBlocks()
    {
        // Spawn a random block from the Blockprefabs array at the position of the BlockSpawner object with no rotation
        GameObject nextBlock = Instantiate(Blockprefabs[Random.Range(0, Blockprefabs.Length)], transform.position, Quaternion.identity);
        BlockController blockScript = nextBlock.GetComponent<BlockController>();

        if (!blockScript.ValidMove())
        {
            Destroy(nextBlock);
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        if (BgmSource != null)
        {
            BgmSource.Stop(); // Play the game over sound
        }

        Time.timeScale = 0; // Stop the game by setting time scale to 0
        GameOver.SetActive(true);
    }
}
