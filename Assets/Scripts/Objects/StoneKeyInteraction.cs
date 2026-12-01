using UnityEngine;

public class StoneKeyInteraction : MonoBehaviour
{
    private Grid grid;

    private void Awake()
    {
        grid = FindAnyObjectByType<Grid>();
    }

    public void UpdateKeyVisibility()
    {
        if (grid == null)
            return;

        KeyItem[] keys = FindObjectsByType<KeyItem>(
            FindObjectsSortMode.None
        );

        foreach (KeyItem key in keys)
        {
            Vector3Int keyCell =
                grid.WorldToCell(key.transform.position);

            bool covered = false;

            StoneKeyInteraction[] stones =
                FindObjectsByType<StoneKeyInteraction>(
                    FindObjectsSortMode.None
                );

            foreach (StoneKeyInteraction stone in stones)
            {
                Vector3Int stoneCell =
                    grid.WorldToCell(stone.transform.position);

                if (stoneCell == keyCell)
                {
                    covered = true;
                    break;
                }
            }

            key.SetHidden(covered);
        }
    }
}

