using UnityEngine;

public class Mole : MonoBehaviour
{
    private GameManager gameManager;

    public void SetGameManager(GameManager gm)
    {
        gameManager = gm;
    }

    void OnMouseDown()
    {
        gameManager.MoleHit();
    }
}
