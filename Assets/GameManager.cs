using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public QRHoleTracker qrTracker;
    public GameObject molePrefab;
    public float moleShowTime = 1.5f;
    public Text scoreText;

    private int score = 0;
    private GameObject currentMole;

    void Start()
    {
        StartCoroutine(SpawnMole());
    }

    IEnumerator SpawnMole()
    {
        while (true)
        {
            List<GameObject> holes = qrTracker.GetActiveHoles();
            if (holes.Count > 0)
            {
                int index = Random.Range(0, holes.Count);
                Transform holePos = holes[index].transform;

                if (currentMole != null)
                    Destroy(currentMole);

                currentMole = Instantiate(molePrefab, holePos.position + Vector3.up * 0.05f, holePos.rotation);
                currentMole.GetComponent<Mole>().SetGameManager(this);
            }
            yield return new WaitForSeconds(moleShowTime);
        }
    }

    public void MoleHit()
    {
        score++;
        scoreText.text = "Score: " + score;
        Destroy(currentMole);
    }
}
