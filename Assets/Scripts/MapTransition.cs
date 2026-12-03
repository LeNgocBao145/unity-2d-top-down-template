using Unity.Cinemachine;
using UnityEngine;

public class MapTransition : MonoBehaviour
{
    [SerializeField] PolygonCollider2D mapBoundary;
    CinemachineConfiner2D confiner;
    [SerializeField] Direction direction;
    [SerializeField] float addPos = 3f;
    
    enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    private void Awake()
    {
        confiner = FindAnyObjectByType<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            confiner.BoundingShape2D = mapBoundary;
            UpdatePlayerPosition(collision.gameObject);
            MapController_Manual.Instance.HighLightArea(mapBoundary.name);
            MapController_Dynamic.Instance.UpdateCurrentArea(mapBoundary.name);
        }
    }

    public void UpdatePlayerPosition(GameObject player)
    {
        Vector3 pos = player.transform.position;
        switch (direction)
        {
            case Direction.Up:
                // Update player position up
                pos.y += addPos;
                break;
            case Direction.Down:
                // Update player position down
                pos.y -= addPos;
                break;
            case Direction.Left:
                // Update player position left
                pos.x -= addPos;
                break;
            case Direction.Right:
                // Update player position right
                pos.x += addPos;
                break;
        }
        player.transform.position = pos;
    }
}
