using UnityEngine;

public class Coisa : MonoBehaviour
{
    public float forcaSalto = 6f;
    public float forcaChuto = 12f;

    private Rigidbody rb;
    private bool saltou = false;
    private bool levouChuto = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("A Sphere não tem Rigidbody!");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (rb == null)
            return;

        // Só reage ao objeto identificado como Chao
        if (!collision.gameObject.CompareTag("Chao"))
            return;

        if (!saltou)
        {
            saltou = true;

            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                0f,
                rb.linearVelocity.z
            );

            rb.AddForce(
                Vector3.up * forcaSalto,
                ForceMode.Impulse
            );

            Debug.Log("A bola saltou!");
        }
    }

    void FixedUpdate()
    {
        if (rb == null || !saltou || levouChuto)
            return;

        // Aplica o chuto quando a bola começa a subir
        if (rb.linearVelocity.y > 0.1f)
        {
            Vector3 direcao = new Vector3(0.5f, 0.8f, 1f).normalized;

            rb.AddForce(
                direcao * forcaChuto,
                ForceMode.Impulse
            );

            levouChuto = true;

            Debug.Log("A bola levou um chuto invisível!");
        }
    }
}