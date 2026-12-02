using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _lifetime = 0.85f;

    private void Update()
    {
        _lifetime -= Time.deltaTime;

        if (_lifetime <= 0)
        {
            Destroy(gameObject);
        }
    }
}