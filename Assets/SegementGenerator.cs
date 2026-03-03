using UnityEngine;

public class SegmentGenerator : MonoBehaviour
{
	public GameObject[] segment;
	public Transform player;   // Assign player in Inspector

	[SerializeField] int zPos = 700;
	[SerializeField] int segmentLength = 700;
	[SerializeField] int spawnTriggerDistance = 1500;

	void Update()
	{
		if (player.position.z > zPos - spawnTriggerDistance)
		{
			SpawnSegment();
		}
	}

	void SpawnSegment()
	{
		int segmentNum = Random.Range(0, segment.Length);
		Instantiate(segment[segmentNum], new Vector3(0, 0, zPos), Quaternion.identity);
		zPos += segmentLength;
	}
}