using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
	private PathRequestManager requestManager;

	private Grid grid;

	private Heap<Node> openSet;
	private HashSet<Node> closedSet = new HashSet<Node>();
	private Coroutine findPathRoutine;

	private void Awake()
	{
		grid = GetComponent<Grid>();
		requestManager = GetComponent<PathRequestManager>();
	}

	private void Start()
	{
		openSet = new Heap<Node>(grid.MaxSize);
	}

	public void StartFindPath(Vector3 startPos, Vector3 targetPos)
	{
		if (findPathRoutine != null)
		{
			StopCoroutine(findPathRoutine);
			findPathRoutine = null;
		}
		findPathRoutine = StartCoroutine(FindPath(startPos, targetPos));
	}

	private IEnumerator FindPath(Vector3 startPos, Vector3 targetPos)
	{
		Stopwatch sw = new Stopwatch();
		sw.Start();

		Vector3[] waypoints = new Vector3[0];
		bool pathSuccess = false;

		Node startNode = grid.GetNodeFromWorldPoint(startPos); // gets the starting node
		Node targetNode = grid.GetNodeFromWorldPoint(targetPos); // gets the target node

		if (startNode.walkable && targetNode.walkable)
		{
			openSet.Clear(); // defines the set of nodes to be evaluated
			closedSet.Clear(); // defines the set of nodes already evaluated
			openSet.Add(startNode); // sets the first node to the starting node

			while (openSet.Count > 0) // while there are nodes in the open set (nodes still need to be evaluated)
			{
				Node currentNode = openSet.RemoveFirst();

				closedSet.Add(currentNode); // add current node to the closed set

				if (currentNode == targetNode)
				{
					sw.Stop();
					print("Path found: " + sw.ElapsedMilliseconds + " ms");
					pathSuccess = true;
					break;
				}

				foreach (Node neighbour in grid.GetNeighbours(currentNode)) // for every neighbour of the current node
				{
					if (!neighbour.walkable || closedSet.Contains(neighbour)) continue; // if the neighbour isn't walkable or the closed set contains it, skip to next neighbour

					int newMovementCostToNeighbour = currentNode.gCost + GetDistance(currentNode, neighbour); // get the movement cost from the current node to the neighbor and add it to the current nodes movement cost to get the new gcost
					if (newMovementCostToNeighbour < neighbour.gCost || !openSet.Contains(neighbour))  // if the new gcost is less than the current gcost or the neighbour is not already in the open set (hasn't been scanned yet)
					{
						neighbour.gCost = newMovementCostToNeighbour; // set the gcost
						neighbour.hCost = GetDistance(neighbour, targetNode); // find he hcost
						neighbour.parent = currentNode; // set the parent
						if (!openSet.Contains(neighbour))
						{
							openSet.Add(neighbour);
						}
						else
						{
							openSet.UpdateItem(neighbour);
						}
					}
				}
			}
		}
		yield return null;
		if (pathSuccess)
		{
			waypoints = RetracePath(startNode, targetNode);
		}
		requestManager.FinishedProcessingPath(waypoints, pathSuccess);
	}

	private Vector3[] RetracePath(Node startNode, Node endNode)
	{
		List<Node> path = new List<Node>();
		Node currentNode = endNode;
		while (currentNode != startNode)
		{
			path.Add(currentNode);
			currentNode = currentNode.parent;
		}
		Vector3[] waypoints = SimplifyPath(path);
		Array.Reverse(waypoints);
		return waypoints;



	}

	private Vector3[] SimplifyPath(List<Node> path)
	{
		List<Vector3> waypoints = new List<Vector3>();
		Vector2 directionOld = Vector2.zero;

		for (int i = 1; i < path.Count; i++)
		{
			Vector2 directionNew = new Vector2(path[i - 1].gridX - path[i].gridX, path[i - 1].gridY - path[i].gridY);
			if (directionOld != directionNew)
			{
				waypoints.Add(path[i - 1].worldPos);
			}
			directionOld = directionNew;
		}
		waypoints.Add(path[path.Count - 1].worldPos);
		return waypoints.ToArray();
	}

	private int GetDistance(Node nodeA, Node nodeB)
	{
		int yDist = Mathf.Abs(nodeA.gridY - nodeB.gridY);
		int xDist = Mathf.Abs(nodeA.gridX - nodeB.gridX);

		if (yDist > xDist)
		{
			return 14 * xDist + 10 * (yDist - xDist);
		}
		return 14 * yDist + 10 * (xDist - yDist);
	}
}
