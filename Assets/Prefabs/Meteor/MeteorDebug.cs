using UnityEngine;

public class MeteorDebug : MonoBehaviour
{
    void Start()
    {
        Debug.Log("=== METEOR DEBUG BAŞLADI ===");
        Debug.Log("Meteor adı: " + gameObject.name);
        Debug.Log("Meteor tag: " + gameObject.tag);
        Debug.Log("Meteor layer: " + LayerMask.LayerToName(gameObject.layer));

        // Collider kontrolü
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            Debug.Log("Collider var: " + col.GetType().Name);
            Debug.Log("Is Trigger: " + col.isTrigger);
            Debug.Log("Collider bounds: " + col.bounds.size);
        }
        else
        {
            Debug.LogError("METEOR'DA COLLİDER YOK!");
        }

        // Rigidbody kontrolü
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            Debug.Log("Rigidbody var - Kinematic: " + rb.isKinematic);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("🔥 METEOR COLLISION: " + collision.gameObject.name + " (Tag: " + collision.gameObject.tag + ")");
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("⚡ METEOR TRIGGER: " + other.gameObject.name + " (Tag: " + other.gameObject.tag + ")");
    }

    void OnCollisionStay(Collision collision)
    {
        Debug.Log("🟡 METEOR COLLISION STAY: " + collision.gameObject.name);
    }
}