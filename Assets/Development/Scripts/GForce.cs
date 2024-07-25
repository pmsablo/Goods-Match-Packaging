using UnityEngine;

public class Gforce : MonoBehaviour {

    float radius;
    Rigidbody rg,rb;
	
	
    void Start()
    {


        rg = GetComponent<Rigidbody> ();
        radius = rg.mass*6 / 10;
		
		

    }

    void FixedUpdate()
    {
		
        Collider[] Planets = Physics.OverlapSphere(transform.position, radius);

        foreach(Collider hit in Planets)
        {
            if (hit.gameObject != this.gameObject) {				
                Vector3 distanceV = this.transform.position - hit.gameObject.transform.position;
                float distance = distanceV.magnitude;
                rb = hit.gameObject.GetComponent<Rigidbody> ();
                Vector3 forcee = (rg.mass + rb.mass / Mathf.Pow (distance, 2)) * distanceV.normalized;
                rb.AddForce (forcee);
            }

        }
    }

}