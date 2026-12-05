using UnityEngine;

public class Audio : MonoBehaviour
{
    
    
        public void Volume(float value)
        {
            AudioListener.volume = value;
       }
    


    void Start()
    {
        Volume(0.5f);
    }
}
