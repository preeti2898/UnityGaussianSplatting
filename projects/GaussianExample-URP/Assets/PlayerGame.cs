using TMPro;
using UnityEngine;

public class PlayerGame : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public int totalCoins = 7;
    public float timeLeft = 60f;
    public float fallLimit = -2f;

    int collected = 0;
    bool gameOver = false;

    void Start()
    {
        UpdateText();
    }

    void Update()
    {
        if (gameOver) return;

        if (transform.position.y < fallLimit)
        {
            Lose("You fell off the floor! You lose.");
            return;
        }

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            Lose("Time's up! You lose. Coins: " + collected + "/" + totalCoins);
            return;
        }
        UpdateText();
    }

    void OnTriggerEnter(Collider other)
    {
        if (gameOver) return;

        if (other.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            collected++;

            if (collected >= totalCoins)
            {
                gameOver = true;
                scoreText.text = "You win! All " + totalCoins + " coins collected!";
            }
        }
    }

    void Lose(string message)
    {
        gameOver = true;
        scoreText.text = message;

        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }

        PlayerMove move = GetComponent<PlayerMove>();
        if (move != null) move.enabled = false;
    }

    void UpdateText()
    {
        scoreText.text = "Coins: " + collected + "/" + totalCoins + "   Time: " + Mathf.CeilToInt(timeLeft);
    }
}