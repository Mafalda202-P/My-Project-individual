using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class andar : MonoBehaviour
{
    public Rigidbody coiso;
    public TMP_Text vida;
    public TMP_Text pontinhos;
    public AudioSource som;
    public AudioClip sombom;
    public AudioClip sommau;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        coiso.AddForce(0,0,4);
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            coiso.AddForce(-4, 0, 0);
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            coiso.AddForce(4, 0, 0);
        }
        // Verificar se o jogador caiu
        if (transform.position.y < -10)
        {
            FindAnyObjectByType<Controlador>().Reiniciar();
        }
    }
    private void OnCollisionEnter(Collision quem)
    {
        if (quem.gameObject.tag == "Mau")
        {
            vida.text = (int.Parse(vida.text) -1).ToString();
            som.PlayOneShot(sommau);
        }
    }

    private void OnTriggerEnter(Collider quem)
    {
        if (quem.gameObject.tag == "Bom")
        {
            pontinhos.text = (int.Parse(pontinhos.text) +10).ToString();
            som.PlayOneShot(sombom);
        }
    }
}
