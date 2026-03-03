using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	public Transform player;
	public float smoothSpeed = 5f;
	public Vector3 offset;

	void Start()
	{
		offset = transform.position - player.position;
	}

	void LateUpdate()
	{
		transform.position = player.position + offset;
		//Vector3 targetPosition = player.position + offset;
		//transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
	}
}
