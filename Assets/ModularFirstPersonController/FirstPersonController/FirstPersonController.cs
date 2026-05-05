using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float sensibilidadRaton = 2f;
    public float fuerzaSalto = 5f;

    [Header("Componentes")]
    public Transform camara;
    public Rigidbody rb;

    private float rotacionX = 0f;
    private bool estaEnSuelo;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
        if (camara == null)
            camara = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Movimiento del ratón (mirar)
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadRaton;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadRaton;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -90f, 90f);

        camara.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // Salto
        if (Input.GetButtonDown("Jump") && estaEnSuelo)
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            estaEnSuelo = false;
        }
    }

    void FixedUpdate()
    {
        // Movimiento WASD
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 direccion = transform.right * x + transform.forward * z;
        Vector3 movimiento = direccion.normalized * velocidad;
        Vector3 velocidadActual = rb.linearVelocity;
        rb.linearVelocity = new Vector3(movimiento.x, velocidadActual.y, movimiento.z);
    }

    void OnCollisionStay(Collision collision)
    {
        // Considera que está en el suelo si colisiona con algo bajo sus pies
        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f)
            {
                estaEnSuelo = true;
                break;
            }
        }
    }
}
