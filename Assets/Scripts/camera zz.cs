using UnityEngine;

public class followingcamera : MonoBehaviour
{
    public Transform cha;
    void Start()
    {

    }


    void LateUpdate()
    {
       transform. position = new Vector3(cha.position.x,cha.position.y,-10);
        transform.rotation = Quaternion.Euler(0, 0, cha.eulerAngles.z);


    }
   
}
