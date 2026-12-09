using UnityEngine;

public class pyramidScheme : MonoBehaviour
{

    //scripts
    public static pyramidScheme Me;
    //public stagnantScript Stagnants;
    //public plantScript Plants;
    ///public grassScript Grass;
    ///public bushScript Bush;
    ///public treeScript Tree;
    //public itemScript Items;
    public appleScript Apples;
    public basketScript Basket;
    ///public flashlightScript Flashlight;
    //public moveableScript Moveables;
    public kajabunnyScript Player;
    public scornScript Enemy;
    public float AppleTimer = 10;


    public Camera cam;
    public Rigidbody RB;
    public Transform TR;
    public SpriteRenderer SR;
    public MeshRenderer MR;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        //spawn apples
        AppleTimer -= Time.deltaTime;
        if (AppleTimer <= 0)
        {
            AppleTimer = 5;
            Instantiate(Apples, new Vector3(Random.Range(-10f, 10f), Random.Range(5f, 10f)), Quaternion.identity);
        }
    }

    
}
