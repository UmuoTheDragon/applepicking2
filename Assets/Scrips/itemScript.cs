using UnityEngine;
using UnityEngine.InputSystem;

public class Items : pyramidScheme
{
    protected InputAction InteractInput;

    public Material waiting;
    public Material nearby;
    public Material interacted;
    public bool TouchingPlayer = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InteractInput = InputSystem.actions.FindAction("Interact");
        MR.material = waiting;
    }

    //if player presses e, be green
    public virtual void Update()
    {
        if (InteractInput.WasPressedThisFrame() && TouchingPlayer)
        {
            MR.material = interacted;
            Debug.Log("BE GREEN");
        }
    }

    //if player nearby, be blue (apple base)
    protected void OnTriggerEnter(Collider other)
    {
        kajabunnyScript Player = other.GetComponent<kajabunnyScript>();
        if (Player != null)
        {
            MR.material = nearby;
            TouchingPlayer = true;
        }
        HitThing(other);
    }

    //if player exits hitbox, be grey
    protected void OnTriggerExit(Collider other)
    {
        MR.material = waiting;
        TouchingPlayer = false;
    }

    //if player nearby, be blue (basket trying)
    public virtual void HitThing(Collider other)
    {
        kajabunnyScript Player = other.GetComponent<kajabunnyScript>();
        if (Player != null)
        {
            MR.material = nearby;
            TouchingPlayer = true;
        }
    }
}
