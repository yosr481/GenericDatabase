using System;
using UnityEngine;

namespace Database
{
	public static class DBGUIStyles
	{
		public static GUIStyle Button
		{
			get
			{
				return new GUIStyle
				{
					border = new RectOffset(4, 4, 4, 4),
					padding = new RectOffset(6, 6, 2, 3),
					margin = new RectOffset(1, 1, 1, 1),

					alignment = TextAnchor.MiddleCenter,
					clipping = TextClipping.Clip,
					normal =
					{
						// background = BGBinaryResources.BGButton.Texture,
						textColor = new Color(.77f, .77f, .77f, 1)
					},
					active =
					{
						// background = BGBinaryResources.BGButtonPressed.Texture,
						textColor = new Color(.77f, .77f, .77f, 1)
					}
				};
			}
		}
		
	}
}
