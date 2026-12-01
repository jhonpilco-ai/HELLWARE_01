using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GridObject : MonoBehaviour
{
    public enum ObjectType
    {
        Stone,
        Enemy
    }

    [Header("Object Settings")]
    [SerializeField] private ObjectType objectType;

    [Header("Grid Settings")]
    [SerializeField] private Grid grid;

    private Rigidbody2D rb;

    public ObjectType Type => objectType;
    public bool IsStone => objectType == ObjectType.Stone;
    public bool IsEnemy => objectType == ObjectType.Enemy;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (grid == null)
        {
            grid = FindAnyObjectByType<Grid>();
        }

        if (grid == null)
        {
            Debug.LogError("No se encontró el Grid para alinear el objeto.");
            return;
        }

        Vector3Int cell = grid.WorldToCell(rb.position);
        Vector3 center = grid.GetCellCenterWorld(cell);

        rb.position = new Vector2(center.x, center.y);
    }
}
