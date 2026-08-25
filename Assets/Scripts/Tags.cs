using UnityEngine;

public class AddTagsScript : MonoBehaviour
{
    void Start()
    {
        // Get the GameObject this script is attached to
        GameObject myObject = gameObject;

        // Check if the GameObject already has the tags
        if (!myObject.CompareTag("trap"))
        {
            // Add the "trap" tag
            myObject.tag = "rap";
        }

        if (!myObject.CompareTag("MoveableObject"))
        {
            // Add the "movableobject" tag
            myObject.tag = "MoveableObject";
        }
    }
}
