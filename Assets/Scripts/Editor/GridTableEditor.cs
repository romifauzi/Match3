using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Romi.Match3System
{
    [CustomEditor(typeof(GridTable))]
    public class GridTableEditor : Editor
    {
        GridTable source;
        int buttonSize = 40;
        Color original;

        SerializedProperty s_tiles;

        private void OnEnable()
        {
            original = GUI.color;
            source = (GridTable)target;
            s_tiles = serializedObject.FindProperty("tiles");
        }

        public override void OnInspectorGUI()
        {
            DrawMenu();

            source.width = EditorGUILayout.IntSlider("Width:", source.width, 3, 15);
            source.height = EditorGUILayout.IntSlider("Height:", source.height, 3, 15);

            if (GUILayout.Button("Apply Size!"))
            {
                source.grids = new GridCol[source.width];

                for (int i = 0; i < source.grids.Length; i++)
                {
                    source.grids[i] = new GridCol();
                    source.grids[i].gridRow = new Grid[source.height];

                    for (int j = 0; j < source.grids[i].gridRow.Length; j++)
                    {
                        source.grids[i].gridRow[j] = new Grid()
                        {
                            gridPos = new Vector2(i, j)
                        };
                    }
                }
            }

            DrawGrids();

            EditorUtility.SetDirty(target);
        }

        void DrawMenu()
        {
            GUILayout.BeginVertical("Box");
            for (int i = 0; i < source.tiles.Count; i++)
            {
                GUILayout.BeginVertical();
                GUILayout.BeginHorizontal("box");
                source.tiles[i].tile = (Sprite)EditorGUILayout.ObjectField(source.tiles[i].tile, typeof(Sprite), false);
                source.tiles[i].targetCount = EditorGUILayout.IntField("Goal:", source.tiles[i].targetCount);

                if (GUILayout.Button("X"))
                {
                    source.tiles.RemoveAt(i);
                }
                GUILayout.EndHorizontal();

                if (source.tiles[i].tile != null)
                {
                    var preview = AssetPreview.GetAssetPreview(source.tiles[i].tile);
                    GUILayout.Label(preview, GUILayout.Width(40), GUILayout.Height(40));
                }

                GUILayout.EndVertical();
            }
            if (GUILayout.Button("Add Tile"))
            {
                source.tiles.Add(new TileCountGoal());
            }
            GUILayout.EndVertical();

            for (int i = 0; i < source.predefineGrid.Count; i++)
            {
                GUILayout.BeginVertical("Box");
                GUI.color = source.predefineGridColor[i];

                Grid grid = source.predefineGrid[i];

                grid.type = (GridType)EditorGUILayout.EnumPopup("Grid Type:", grid.type);
                grid.gridSprite = (Sprite)EditorGUILayout.ObjectField("Gird Sprite:", grid.gridSprite, typeof(Sprite), false);

                GUILayout.BeginHorizontal("box");
                if (GUILayout.Button("Select Grid"))
                {
                    for (int j = 0; j < source.predefineGridColor.Count; j++)
                    {
                        source.predefineGridColor[j] = original;
                    }

                    source.predefineGridColor[i] = Color.green;
                    source.selectedGrid = grid;
                }

                if (GUILayout.Button("Remove Grid Def."))
                {
                    source.predefineGrid.RemoveAt(i);
                    source.predefineGridColor.RemoveAt(i);
                }
                GUILayout.EndHorizontal();

                GUILayout.EndVertical();
            }

            GUI.color = original;

            if (GUILayout.Button("Add Grid Definition"))
            {
                source.predefineGrid.Add(new Grid());
                source.predefineGridColor.Add(original);
            }
        }

        void DrawGrids()
        {
            if (source.grids == null)
                return;

            GUILayout.BeginHorizontal("box", GUILayout.MaxWidth(buttonSize * source.grids.Length));

            if (GUILayout.Button("Fill Grid", GUILayout.Width(100), GUILayout.Height(30)))
            {
                for (int i = 0; i < source.grids.Length; i++)
                {
                    for (int j = 0; j < source.grids[i].gridRow.Length; j++)
                    {
                        source.grids[i].gridRow[j] = source.selectedGrid;
                    }
                }
            }

            for (int i = 0; i < source.grids.Length; i++)
            {
                GUILayout.BeginVertical();

                for (int j = source.grids[i].gridRow.Length - 1; j >= 0; j--)
                {
                    DrawButton(ref source.grids[i].gridRow[j]);
                }

                GUILayout.EndVertical();
            }

            GUILayout.EndHorizontal();
        }

        void DrawButton(ref Grid thisGrid)
        {
            bool button;

            if (thisGrid.gridSprite)
                button = GUILayout.Button(AssetPreview.GetAssetPreview(thisGrid.gridSprite), GUILayout.Width(buttonSize), GUILayout.Height(buttonSize));
            else
                button = GUILayout.Button("V", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize));

            if (button)
            {
                thisGrid = source.selectedGrid;
            }
        }
    }
}
