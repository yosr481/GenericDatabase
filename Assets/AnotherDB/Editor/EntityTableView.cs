using UnityEngine;
using UnityEditor;
using System.Reflection;
using System.Linq;
using UnityEditor.IMGUI.Controls;

public class EntityTableView : MultiColumnHeader
{
	// Private field to hold the columns of the table view
	private MultiColumnHeaderState.Column[] columns;

	// Constructor to initialize the columns of the table view
	public EntityTableView(MultiColumnHeaderState state) : base(state)
	{
		// Get the properties of the IEntity interface
		var properties = typeof(IEntity).GetProperties();

		// Create a column for each property
		columns = new MultiColumnHeaderState.Column[properties.Length];
		for (int i = 0; i < properties.Length; i++)
		{
			var property = properties[i];
			columns[i] = new MultiColumnHeaderState.Column
			{
				// Set the column's header text to the property's name
				headerContent = new GUIContent(property.Name),

				// Set the column's width to the default width
				width = columns[i].width
			};
		}
	}

	// Override the GetColumns method to return the columns of the table view
	public MultiColumnHeaderState.Column[] GetColumns()
	{
		return columns;
	}

	// Method to draw the rows of the table view
	public void Draw(Rect rect, IEntity entity)
	{
		// Get the properties of the IEntity interface
		var properties = typeof(IEntity).GetProperties();

		// Calculate the bounds of each cell in the row
		var cellBounds = new Rect[properties.Length];
		for (int i = 0; i < properties.Length; i++)
		{
			cellBounds[i] = new Rect(rect.x + (i * rect.width / properties.Length), rect.y, rect.width / properties.Length, rect.height);
		}

		// Draw the values of the entity's properties in the cells
		for(int i = 0; i < properties.Length; i++)
		{
			var property = properties[i];
			GUI.Label(cellBounds[i], property.GetValue(entity, null).ToString());
		}
	}
}