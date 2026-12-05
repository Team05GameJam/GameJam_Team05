using UnityEngine;

public class PedestalDirection : MonoBehaviour
{

    public enum pDirection
    {
        Down, Up, Left, Right
    }

    [SerializeField] private pDirection direction = pDirection.Down;


    [SerializeField] private Sprite downSprite;
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;

    private SpriteRenderer sp;

    private void Awake()
    {
        ApplyDirection();
    }

    private void OnValidate()
    {
        ApplyDirection();
    }

    public void SetDirection(pDirection newDirection)
    {
        direction = newDirection;
        ApplyDirection();
    }


    private void ApplyDirection()
    {
        if (sp == null)
        {
            sp = GetComponent<SpriteRenderer>();
        }

        Sprite targetSprite = direction switch
        {
            pDirection.Down => downSprite,
            pDirection.Up => upSprite,
            pDirection.Left => leftSprite,
            pDirection.Right => rightSprite,
            _ => downSprite
        };

        if (targetSprite != null)
        {
            sp.sprite = targetSprite;
        }


    }


}
