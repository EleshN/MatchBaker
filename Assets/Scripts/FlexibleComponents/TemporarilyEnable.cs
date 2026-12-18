using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemporarilyEnable : MonoBehaviour
{
    [SerializeField] List<Component> toEnable;
    [SerializeField] float defaultEnableTime;
    private float _currentCooldown;

    void Update()
    {
        if (_currentCooldown >= 0)
        {
            _currentCooldown -= Time.deltaTime;
            if (_currentCooldown <= 0)
            {
                Deactivate();
            }
        }
    }
    public void Activate()
    {
        Activate(defaultEnableTime);
    }

    public void Activate(float enableTime)
    {
        foreach (Component c in toEnable)
        {
            SetComponentEnabled(c, true);
        }
        _currentCooldown = enableTime;
    }

    private void Deactivate()
    {
        foreach (Component c in toEnable)
        {
            SetComponentEnabled(c, false);
        }
    }

    // Enable or disable a component if it has an "enabled" property
    public static void SetComponentEnabled(Component comp, bool enabled)
    {
        if (comp is Behaviour behaviour)
        {
            behaviour.enabled = enabled;
        }
        else if (comp is Renderer renderer)
        {
            renderer.enabled = enabled;
        }
        else if (comp is Collider collider)
        {
            collider.enabled = enabled;
        }
        else
        {
            Debug.LogWarning($"{comp.GetType().Name} does not have an enabled property to toggle.");
        }
    }
}
