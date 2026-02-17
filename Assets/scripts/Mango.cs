using UnityEngine;

public class Mango : MonoBehaviour
{
    // This function runs automatically when something touches the Mango
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Check if the object touching the mango is tagged "Player"
        if (other.CompareTag("Player"))
        {
            // 2. Look for the "Countdown" script in your scene
            Countdown timer = Object.FindAnyObjectByType<Countdown>();

            // 3. If we found the timer, add 10 seconds
            if (timer != null)
            {
                timer.AddExtraTime(10f);
            }

            // 4. Remove the mango from the game world
            Destroy(gameObject);
        }
    }
}


