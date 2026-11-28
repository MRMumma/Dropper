using UnityEngine;

public class BallDestroy : MonoBehaviour
{
    //creates variable that can be chenged in Unity
    public float ballDestructionTime = 0.5f;

    void Start()
    {
        //destroys ball game object after ballDestructionTime number of seconds
        Destroy(gameObject, ballDestructionTime);
    }
}
