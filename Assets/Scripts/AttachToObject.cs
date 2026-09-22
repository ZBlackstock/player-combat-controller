 using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttachToObject : MonoBehaviour
{
    [SerializeField] private GameObject _objectToAttachTo;
    [SerializeField] private Vector3 offset;
    [SerializeField] private string _objectName;

    void Awake()
    {    
        if (_objectToAttachTo != null)
        {
            transform.position = _objectToAttachTo.transform.position + offset;
        }
        else if (_objectName != null)
        {
            try
            {
                _objectToAttachTo = GameObject.Find(_objectName);
                transform.position = _objectToAttachTo.transform.position + offset;
            }
            catch
            {
                Debug.LogError(gameObject + ": Could not find object by name");
            }   
        }
    }


    void Update()
    {
        if (_objectToAttachTo != null)
        {
            transform.position = _objectToAttachTo.transform.position + offset;
        }
        else if (_objectName != null)
        {
            try
            {
                _objectToAttachTo = GameObject.Find(_objectName);
                transform.position = _objectToAttachTo.transform.position + offset;
            }
            catch
            {
                Debug.LogError(gameObject + ": Could not find object by name", gameObject);
            }
        }
    }
}
