using UnityEngine;

public class ExampleScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("This should be present in all branches.");
        Debug.Log("This should be exclusively present in branch 'test1'");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
