using UnityEngine;

public class appleScript : Items
{
    public override void Update()
    {
        if (InteractInput.WasPressedThisFrame() && TouchingPlayer)
        {
            MR.material = interacted;
            Debug.Log("Appl GREEN");
            Destroy(gameObject);
            Debug.Log("Appl GET");
        }
    }
}
