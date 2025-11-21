using UnityEngine;

public class Interect : MonoBehaviour
{
    [SerializeField]
    string TagofDSTALK = "NPC";
    [SerializeField]
    float LockonDistance = 2.0f;
    [SerializeField]
    float LockonTime = 2.0f;
    float LockonCount;
    [SerializeField]
    bool CanTalk;
    GameObject LockonTarget;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        InteRect();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   public void InteRect()
    {
        Debug.Log("Trigger On");
    }
}
