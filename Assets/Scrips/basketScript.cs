using Unity.Cinemachine;
using UnityEngine;

public class basketScript : Items
{
    public bool canPickUp = false;
    public bool basketUp = false;
    // Update is called once per frame
    public override void Update()
    {
        if (InteractInput.WasPressedThisFrame() && TouchingPlayer)
        {
            MR.material = interacted;
            Debug.Log("Baskt GREEN");
            canPickUp = true;
            Debug.Log("PICK ME UP");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        HitThing(other);
    }

    public override void HitThing (Collider other)
    {
        base.HitThing(other);
        if (canPickUp == true && InteractInput.WasPressedThisFrame())
        {
            if (RB != null)
            {
                RB.linearVelocity = Vector3.zero;
                RB.isKinematic = true;

                transform.parent = other.transform;
                transform.localPosition = new Vector3(0, 1, 0);
            }
            basketUp = true;
        }
    }

}
