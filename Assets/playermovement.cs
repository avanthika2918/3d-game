using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
	public float forwardSpeed = 6f;
	public float sideSpeed = 6f;

	public int score = 0; // score counter

	void Update()
	{
		// Move forward automatically
		transform.position += Vector3.forward * forwardSpeed * Time.deltaTime;

		// Move left
		if (Keyboard.current.leftArrowKey.isPressed)
		{
			transform.position += Vector3.left * sideSpeed * Time.deltaTime;
		}

		// Move right
		if (Keyboard.current.rightArrowKey.isPressed)
		{
			transform.position += Vector3.right * sideSpeed * Time.deltaTime;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Coins"))
		{
			score++;
			Debug.Log("Score: " + score);
			Destroy(other.gameObject);
		}

		if (other.CompareTag("Finish"))
		{
			Debug.Log("GAME OVER!");
			Time.timeScale = 0f; // Stops the game
		}
	}
}
