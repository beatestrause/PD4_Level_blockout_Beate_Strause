using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using StarterAssets;

public class WaterDeath : MonoBehaviour
{
    [Header("Sinking Settings")]
    public float sinkSpeed = 1.5f;
    public float sinkTime = 2f;

    private bool playerSinking = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !playerSinking)
        {
            Debug.Log("Player entered water!");

            StartCoroutine(SinkPlayer(other));
        }
    }

    IEnumerator SinkPlayer(Collider player)
    {
        playerSinking = true;

        // Find character components
        CharacterController controller =
            player.GetComponent<CharacterController>();

        ThirdPersonController movement =
            player.GetComponent<ThirdPersonController>();

        // Stop character movement first
        if (movement != null)
        {
            movement.enabled = false;
        }

        // Disable CharacterController
        if (controller != null)
        {
            controller.enabled = false;
        }

        Debug.Log("Player is sinking!");

        // Sink the player
        float timer = 0f;

        while (timer < sinkTime)
        {
            player.transform.position +=
                Vector3.down * sinkSpeed * Time.deltaTime;

            timer += Time.deltaTime;

            yield return null;
        }

        Debug.Log("Restarting level!");

        // Restart current scene
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}