using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] GameObject owner;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _minHealth = 0;
    private int _health;
    private void Awake()
    {
        _health = _maxHealth;
    }
    public void TakeDamage(int _damage)
    {
        int _afterHealth = _health - _damage;
        _health = Mathf.Max(_minHealth, _afterHealth);
        Debug.Log("Урон нанесён" + _health);
        if (_health == 0)
        {
            Destroy(owner);
        }
    }
}
