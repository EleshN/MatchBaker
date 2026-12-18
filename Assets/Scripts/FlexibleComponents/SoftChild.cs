using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Holy infant so tender and mild
/// The point of this class is to keep the transform aspects of a child without keeping them conflated as one object with their parent
/// This is because child objects share collision detection with their parents
/// So if we, for example, want the player to have an attack object that can hit enemies without registering as a hit on the player,
/// this would be useful there.
/// 
/// This also means this object can be a child in an object's prefab, since it will unparent at runtime.
/// 
/// To use this script, simply attach it to a child object and it will automatically calibrate to its parent.
/// </summary>
public class SoftChild : MonoBehaviour
{
    private Transform _parent;
    private Vector3 _initialOffset;
    private int _initialXDirection;
    private int _initialYDirection;

    // Start is called before the first frame update
    void Start()
    {
        //Save the parent so we can track its location
        _parent = transform.parent;
        transform.parent = null;
        _initialXDirection = _parent.localScale.x > 1 ? 1 : -1;
        _initialYDirection = _parent.localScale.y > 1 ? 1 : -1;
        _initialOffset = _parent.position - transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 directions = new Vector2(1, 1);
        if ((_parent.localScale.x > 0 && _initialXDirection < 0)
        || (_parent.localScale.x < 0 && _initialXDirection > 0))
        {
            directions.x = -1;
        }
        if ((_parent.localScale.y > 0 && _initialYDirection < 0)
        || (_parent.localScale.y < 0 && _initialYDirection > 0))
        {
            directions.y = -1;
        }
        transform.position = new Vector3(
            _parent.position.x + _initialOffset.x * directions.x,
            _parent.position.y + _initialOffset.y * directions.y,
            _parent.position.z + _initialOffset.z
        );
    }
}
