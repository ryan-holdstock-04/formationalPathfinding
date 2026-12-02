using System;
using System.Collections;
using UnityEngine;

public class AStarMovement : MonoBehaviour
{
	public Transform target;
	float speed = 10f;
	Vector3[] path;
	int targetIndex;

	public Grid grid;
	[SerializeField] private Camera cam;

	[SerializeField] private GameInput gameInput;
	[SerializeField] private LayerMask groundLayerMask;

	[SerializeField] private GameObject obstacle;
	[SerializeField] public LayerMask wallLayer;

	private void GameInput_OnRightClickAction(object sender, EventArgs e)
	{
		// casts a ray from the camera to the ground and spawns the obstacle at the position it hits
		Ray ray = cam.ScreenPointToRay(Input.mousePosition);
		//Debug.DrawRay(ray.origin, ray.direction * 10, Color.yellow, 10f);
		float rayMaxDistance = 100f;
		bool hitFloor = Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit, rayMaxDistance, groundLayerMask);
		if (hitFloor)
		{
			Instantiate(obstacle, hit.point, Quaternion.LookRotation(transform.position - hit.point));
		}
		grid.CreateGrid();

		//Debug.Log(hit.point);
	}

	private void GameInput_OnClickAction(object sender, EventArgs e)
	{
		// casts a ray from the camera to the ground and sets the target location to where it hits
		Ray ray = cam.ScreenPointToRay(Input.mousePosition);
		//Debug.DrawRay(ray.origin, ray.direction * 10, Color.yellow, 10f);
		float rayMaxDistance = 100f;
		bool hitFloor = Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit, rayMaxDistance, groundLayerMask);
		if (hitFloor) { target.position = hit.point; }
		PathRequestManager.RequestPath(transform.position, target.position, OnPathFound);
		//Debug.Log(hit.point);
	}

	private void Start()
	{
		PathRequestManager.RequestPath(transform.position, target.position, OnPathFound);
		gameInput.OnClickAction += GameInput_OnClickAction;
		gameInput.OnRightClickAction += GameInput_OnRightClickAction;
	}

	public void OnPathFound(Vector3[] newPath, bool pathSuccessful)
	{
		if (pathSuccessful)
		{
			path = newPath;
			targetIndex = 0;
			StopCoroutine("FollowPath");
			StartCoroutine("FollowPath");
		}
	}

	private IEnumerator FollowPath()
	{
		Vector3 currentWaypoint = path[0];

		while (true)
		{
			if (transform.position == currentWaypoint)
			{
				targetIndex++;
				if (targetIndex >= path.Length)
				{
					yield break;
				}
				currentWaypoint = path[targetIndex];
			}
			transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, speed * Time.deltaTime);
			transform.forward = Vector3.Lerp(transform.forward, currentWaypoint - transform.position, 5f * Time.deltaTime);
			yield return null;
		}
	}

	public void OnDrawGizmos()
	{
		if (path != null)
		{
			for (int i = targetIndex; i < path.Length; i++)
			{
				Gizmos.color = Color.black;
				Gizmos.DrawCube(path[i], Vector3.one);

				if (i == targetIndex)
				{
					Gizmos.DrawLine(transform.position, path[i]);
				}
				else
				{
					Gizmos.DrawLine(path[i - 1], path[i]);
				}
			}
		}
	}
}
