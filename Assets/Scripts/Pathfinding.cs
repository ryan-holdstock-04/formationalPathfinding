using System.Collections.Generic;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{

	public Transform seeker, target;

	private Grid grid;

	private void Awake()
	{
		grid = GetComponent<Grid>();
	}

	private void Update()
	{
		FindPath(seeker.position, target.position);
	}

	private void FindPath(Vector3 startPos, Vector3 targetPos)
	{
		Node startNode = grid.GetNodeFromWorldPoint(startPos); // gets the starting node
		Node targetNode = grid.GetNodeFromWorldPoint(targetPos); // gets the target node

		List<Node> openSet = new List<Node>(); // defines the set of nodes to be evaluated
		HashSet<Node> closedSet = new HashSet<Node>(); // defines the set of nodes already evaluated
		openSet.Add(startNode); // sets the first node to the starting node

		while (openSet.Count > 0) // while there are nodes in the open set (nodes still need to be evaluated)
		{
			Node currentNode = openSet[0]; // sets the current node to the starting node
			for (int i = 1; i < openSet.Count; i++) // go through all nodes currently in openSet
			{
				if (openSet[i].fCost < currentNode.fCost || openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost) // if f cost is less than current node f cost (or if equal, compare h cost) -> set new current node
				{
					currentNode = openSet[i];
				}
			}

			closedSet.Add(currentNode); // add current node to the closed set
			openSet.Remove(currentNode); // remove current node from the open set
										 // would this cuase an issue since if it changed in the for loop for example, it would add and remove the new value?
			if (currentNode == targetNode)
			{
				RetracePath(startNode, targetNode);
				return;
			}

			foreach (Node neighbour in grid.GetNeighbours(currentNode)) // for every neighbour of the current node
			{
				if (!neighbour.walkable || closedSet.Contains(neighbour)) continue; // if the neighbour isn't walkable or the closed set contains it, skip to next neighbour

				int newMovementCostToNeighbour = currentNode.gCost + GetDistance(currentNode, neighbour); // get the movement cost from the current node to the neighbor and add it to the current nodes movement cost to get the new gcost
				if (newMovementCostToNeighbour < neighbour.gCost || !openSet.Contains(neighbour))  // if the new gcost is less than the current gcost or the neighbour is not already in the open set (hasn't been scanned yet)
				{
					neighbour.gCost = newMovementCostToNeighbour;
					neighbour.hCost = GetDistance(neighbour, targetNode);
					neighbour.parent = currentNode;
					if (!openSet.Contains(neighbour))
					{
						openSet.Add(neighbour);
					}
				}
			}
		}
	}

	private void RetracePath(Node startNode, Node endNode)
	{
		List<Node> path = new List<Node>();
		Node currentNode = endNode;
		while (currentNode != startNode)
		{
			path.Add(currentNode);
			currentNode = currentNode.parent;
		}
		path.Reverse();

		grid.path = path;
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
