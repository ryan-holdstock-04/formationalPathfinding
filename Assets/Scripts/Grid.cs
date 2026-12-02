using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
	public bool displayGridGizmos;
	public LayerMask unwalkableMask;
	public Vector2 gridWorldSize; // the size of the grid, rows x columns
	public float nodeRadius; // radius of the nodes
	private Node[,] grid;

	float nodeDiameter; // diameter of the nodes
	int gridSizeX, gridSizeY; // how many nodes there are on the x and y axis

	private void Awake()
	{
		if (gridWorldSize.x % nodeRadius != 0 || gridWorldSize.y % nodeRadius != 0) { Debug.Log("Nodes will not fit perfectly into grid"); }
		nodeDiameter = nodeRadius * 2;
		gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter); // gets num of nodes of size nodeDiameter fit into the x axis of the world
		gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter); // gets num of nodes of size nodeDiameter fit into the y axis of the world
		CreateGrid();
	}

	public Node GetNodeFromWorldPoint(Vector3 worldPos)
	{
		float percentX = (worldPos.x + gridWorldSize.x / 2) / gridWorldSize.x; // gets the percentage along the x axis that the worldPos is
		float percentY = (worldPos.z + gridWorldSize.y / 2) / gridWorldSize.y; // gets the percentage along the y axis that the worldPos is

		percentX = Mathf.Clamp01(percentX);
		percentY = Mathf.Clamp01(percentY);

		int x = Mathf.RoundToInt((gridSizeX - 1) * percentX); // finds the x axis coordinate in the grid using the percentage value
		int y = Mathf.RoundToInt((gridSizeY - 1) * percentY); // finds the y axis coordinate in the grid using hte percentage value

		return grid[x, y];
	}

	public List<Node> GetNeighbours(Node node)
	{
		List<Node> neighbours = new List<Node>();
		for (int x = -1; x <= 1; x++) // goes through -1, 0, 1 in x relation to node
		{
			for (int y = -1; y <= 1; y++) // goes through -1, 0, 1 in y relation to node
			{
				// combination of 2 for loops creates a 3x3 grid cell centered around the node
				if (x == 0 && y == 0) continue; // if it IS the node, skip
				int checkX = node.gridX + x; // x coordinate
				int checkY = node.gridY + y; // y coordinate

				if ((checkX < gridSizeX && checkX >= 0) && (checkY >= 0 && checkY < gridSizeY)) // if x coord and y coord are both valid, add to list of neighbours
				{
					neighbours.Add(grid[checkX, checkY]);
				}
			}
		}
		return neighbours;
	}

	public int MaxSize
	{
		get
		{
			return gridSizeX * gridSizeY;
		}
	}

	public void CreateGrid()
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

	private void OnDrawGizmos()
	{
		Gizmos.DrawWireCube(transform.position, new Vector3(gridWorldSize.x, 1, gridWorldSize.y));

		if (grid != null && displayGridGizmos)
		{
			foreach (Node node in grid)
			{
				Gizmos.color = (node.walkable) ? Color.white : Color.red;
				Gizmos.DrawCube(node.worldPos, Vector3.one * (nodeDiameter - .1f));

			}
		}
	}

}
