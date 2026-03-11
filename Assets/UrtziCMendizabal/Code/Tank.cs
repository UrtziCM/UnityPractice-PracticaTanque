using System.Collections;
using UnityEngine;

public class Tank : MonoBehaviour
{
    [SerializeField]
    float moveSpeed;
    [SerializeField]
    GameObject oruga;
    [SerializeField]
    GameObject cannon;
    [SerializeField]
    float shootForce;

    Rigidbody rb;
    Vector3 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        direction = (Vector3.forward * Input.GetAxis("Vertical")).normalized;
        if (Input.GetKey(KeyCode.E))
        {
            cannon.transform.Rotate(transform.up, 25 * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.Q))
        {
            cannon.transform.Rotate(transform.up, -25 * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(transform.up, -25 * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(transform.up, 25 * Time.deltaTime);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }


    }

    private void Shoot()
    {
        GameObject bullet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bullet.transform.position = cannon.transform.position;
        bullet.tag = "Bullet";
        bullet.transform.localScale = Vector3.one * .25f;
        Rigidbody rbBullet = bullet.AddComponent<Rigidbody>();
        rbBullet.AddForce(cannon.transform.forward * shootForce, ForceMode.Acceleration);
        StartCoroutine(Destroyer(bullet));
    }

    private IEnumerator Destroyer(GameObject toBeDestroyed)
    {
        yield return new WaitForSeconds(3);
        Destroy(toBeDestroyed);
    }

    private void FixedUpdate()
    {
        if (direction == Vector3.zero)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }
        rb.AddForce(Quaternion.LookRotation(cannon.transform.forward,cannon.transform.up) * direction * moveSpeed * Time.deltaTime);
    }
}
