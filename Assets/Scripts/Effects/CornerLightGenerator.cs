
using UnityEngine;
using UnityEngine.Tilemaps;

public class CornerLightGenerator : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject cornerLightPrefab;
    [SerializeField] private Tilemap floorTilemap;

    [Header("Configuración")]
    [SerializeField] private float inset = 0.12f;

    [ContextMenu("Generar luces")]
    public void GenerateLights()
    {
        if (cornerLightPrefab == null || floorTilemap == null)
        {
            Debug.LogError("Asigna el prefab y el Tilemap_Floor.");
            return;
        }

        ClearLights();

        BoundsInt bounds = floorTilemap.cellBounds;

        for (int x = bounds.xMin; x <= bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y <= bounds.yMax; y++)
            {
                Vector3 worldPosition = floorTilemap.CellToWorld(
                    new Vector3Int(x, y, 0)
                );

                worldPosition += new Vector3(inset, inset, 0f);

                Instantiate(
                    cornerLightPrefab,
                    worldPosition,
                    Quaternion.identity,
                    transform
                );
            }
        }
    }

    [ContextMenu("Eliminar luces generadas")]
    public void ClearLights()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }
}


