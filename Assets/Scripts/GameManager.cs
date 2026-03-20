using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int gemsCollected = 0;
    public int totalGems = 5;
    public GameObject portal;

    void Awake()
    {
        instance = this;
    }

    public void CollectGem()
    {
        gemsCollected++;
        Debug.Log("Gemas recogidas: " + gemsCollected);

        if (gemsCollected >= totalGems)
        {
            portal.SetActive(true);
        }
    }
}
