using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
	public LayerMask unwalkableMask;
	public Vector2 gridWorldSize; // the size of the grid, rows x columns
	public float nodeRadius; // radius of the nodes
	private Node[,] grid;

	float nodeDiameter; // diameter of the nodes
	int gridSizeX, gridSizeY; // how many nodes there are on the x and y axis

	private void Start()
	{
		if (gridWorldSize.x % nodeRadius != 0 || gridWorldSize.y % nodeRadius != 0) { Debug.Log("Nodes will not fit perfectly into grid"); }
		nodeDiameter = nodeRadius * 2;
		gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter); // gets num of nodes of size nodeDiameter fit into the x axis of the world
		gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter); // gets num of nodes of size nodeDiameter fit into the y axis of the world
		CreateGrid();
	}

	public Node GetNodeFromWorldPoint(Vector3 worldPos)
	{
		float percentX = (worldPos.x + gridWorldSize.x / 2) / gridWorldSize.x;
		float percentY = (worldPos.z + gridWorldSize.y / 2) / gridWorldSize.y;

		percentX = Mathf.Clamp01(percentX);
		percentY = Mathf.Clamp01(percentY);

		int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
		int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);

		return grid[x, y];
	}

	public List<Node> GetNeighbours(Node node)
	{
		List<Node> neighbours = new List<Node>();
		for (int x = -1; x <= 1; x++)
		{
			for (int y = -1; y <= 1; y++)
			{
				if (x == 0 && y == 0) continue;
				int checkX = node.gridX + x;
				int checkY = node.gridY + y;

				if ((checkX < gridSizeX && checkX >= 0) && (checkY >= 0 && checkY < gridSizeY))
				{
					neighbours.Add(grid[checkX, checkY]);
				}
			}
		}
		return neighbours;
	}

	private void CreateGrid()
	{
		grid = new Node[gridSizeX, gridSizeY]; // sets the size of the grid
		Vector3 bottomLeft = transform.position - Vector3.right * gridWorldSize.x / 2 - Vector3.forward * gridWorldSize.y / 2; // gets the bottom left of the grid as a starting point

		// runs through each node in the grid
		for (int x = 0; x < gridSizeX; x++)
		{
			for (int y = 0; y < gridSizeY; y++)
			{
				Vector3 worldPos = bottomLeft + Vector3.right * (x * nodeDiameter + nodeRadius) + Vector3.forward * (y * nodeDiameter + nodeRadius); // gets the center point of each node
				bool walkable = !Physics.CheckSphere(worldPos, nodeRadius, unwalkableMask);
				grid[x, y] = new Node(walkable, worldPos, x, y);
			}
		}
	}

	public List<Node> path;
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireCube(transform.position, new Vector3(gridWorldSize.x, 1, gridWorldSize.y));

		if (grid != null)
		{
			foreach (Node node in grid)
			{
				Gizmos.color = (node.walkable) ? Color.white : Color.red;
				if (path != null)
				{
					if (path.Contains(node))
					{
						Gizmos.color = Color.chartreuse;
					}
				}
				Gizmos.DrawCube(node.worldPos, Vector3.one * (nodeDiameter - .1f));
			}
		}
	}

}
