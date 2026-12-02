using System;

public class Heap<T> where T : IHeapItem<T>
{
	T[] items;
	int currentItemCount;

	public Heap(int maxHeapSize)
	{
		items = new T[maxHeapSize]; // sets the size of the heap to the maximum size
	}

	// adds an item to the heap
	public void Add(T item)
	{
		item.HeapIndex = currentItemCount; // sets the heap index to the bottom
		items[currentItemCount] = item; // adds item to the bottom of the array
		SortUp(item); // sorts the item up in the heap
		currentItemCount++; // adds 1 to current item count
	}

	// removes the first item from the heap
	public T RemoveFirst()
	{
		T firstItem = items[0];
		currentItemCount--;
		items[0] = items[currentItemCount]; // moves the last item in the array to the top
		items[0].HeapIndex = 0;
		SortDown(items[0]); // sorts the new item at the top down to the correct position
		return firstItem;
	}

	// checks if the heap contains the specified item
	public bool Contains(T item)
	{
		if (item.HeapIndex < currentItemCount)
		{
			return Equals(items[item.HeapIndex], item);
		}
		else
		{
			return false;
		}
	}

	// returns the current item count
	public int Count
	{
		get
		{
			return currentItemCount;
		}
	}

	// sorts an item up
	public void UpdateItem(T item)
	{
		SortUp(item);
	}

	// sort down implementation, for when an item is higher than it should be
	private void SortDown(T item)
	{
		while (true)
		{
			int leftChildIndex = item.HeapIndex * 2 + 1; // gets the left child index using n*2 + 1
			int rightChildIndex = item.HeapIndex * 2 + 2; // gets the right child index using n*2 + 2
			int swapIndex = 0;

			if (leftChildIndex < currentItemCount) // if the left child index is less than the current item count (it exists)
			{
				swapIndex = leftChildIndex; // holds the left child index for comparison
				if (rightChildIndex < currentItemCount) // if the right child index ALSO exists
				{
					if (items[leftChildIndex].CompareTo(items[rightChildIndex]) < 0) // compares left and right child to find which one is correct to swap with
					{
						swapIndex = rightChildIndex; // if the right child is correct, change the held index to the right child index
					}
				}

				if (item.CompareTo(items[swapIndex]) < 0) // compare the original item to the child that was chosen to swap with
				{
					Swap(item, items[swapIndex]); // swap them
				}
				else
				{
					// if the item is in the right spot
					return;
				}
			}
			else
			{
				// if the item does not have children
				return;
			}
		}
	}

	// sort up implementation, for when an item is newly added or updated
	private void SortUp(T item)
	{
		int parentIndex = (item.HeapIndex - 1) / 2; // gets the parent index using (n-1)/2
		while (true)
		{
			T parentItem = items[parentIndex];
			if (item.CompareTo(parentItem) > 0) // compares the item to its parent and if swapping is appropriate, swap
			{
				Swap(item, parentItem);
			}
			else
			{
				// no swapping is needed, break
				break;
			}
			parentIndex = (item.HeapIndex - 1) / 2; // update the parent index
		}
	}

	public void Clear()
	{
		currentItemCount = 0;
	}

	// swap 2 items in the heap
	private void Swap(T itemA, T itemB)
	{
		items[itemA.HeapIndex] = itemB;
		items[itemB.HeapIndex] = itemA;
		int itemAIndex = itemA.HeapIndex;
		itemA.HeapIndex = itemB.HeapIndex;
		itemB.HeapIndex = itemAIndex;
	}
}

public interface IHeapItem<T> : IComparable<T>
{
	int HeapIndex
	{
		get;
		set;
	}
}