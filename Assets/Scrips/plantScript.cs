using UnityEngine;

public class Plants : pyramidScheme
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void WalkThrough()
    {
        
    }

    //tutorial used: SunnyValleyStudio - Adding 2D Sprites to 3D
    private void LateUpdate()
    {
        //get cam pos
        Vector3 cameraPosition = cam.transform.position;
        //rotate on y axis
        cameraPosition.y = transform.position.y;
        //sprite faces camera
        transform.LookAt(cameraPosition);
        //rotate 180
        transform.Rotate(0f, 180f, 0f);
    }
}
