using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    [SerializeField] private int _damage = 20;
    [SerializeField] private float _attackSpeed = 0.3f;
    [SerializeField] private Camera _camera;
    [SerializeField] private float _maxDistance = 100f;
    [SerializeField] private LayerMask _hitMask;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        Transform view = _camera.transform;
        Ray ray = new Ray(view.position, view.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _hitMask))
        {
            return;
        }
        if (hit.collider.TryGetComponent(out Health health))
        {
            health.TakeDamage(_damage);
        }

    }
}