using UnityEngine;
using UnityEngine.InputSystem;
using System;

public abstract class SteeringBehaviourBase : MonoBehaviour
{
    public float weight = 1.0f; //influence for the behaviour
    public Vector3 target = Vector3.zero; //focus point

    public abstract Vector3 CalculateForce(); //determines the force to be applied for that specific agent

    [HideInInspector] public SteeringAgent steeringAgent;

    public bool useMouseInput = true;
    public bool mouseClicked = false;
    public bool checkMouseClick = true;

    protected void CheckMouseInput()
    {
        mouseClicked = false;
        if (Mouse.current.leftButton.isPressed && useMouseInput && checkMouseClick)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.value);
            RaycastHit hit;
            if(Physics.Raycast(ray, out hit, 100))
            {
                target = hit.point;
                mouseClicked = true;
            }
        }
    }






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
