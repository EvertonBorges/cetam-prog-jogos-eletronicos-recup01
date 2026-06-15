using UnityEngine;
using TMPro;

public class ControladorJogador : MonoBehaviour
{

    public Animator animator;
    public Rigidbody2D rb;
    public LayerMask layerChao;
    public AudioSource audioSource;
    public AudioClip somMaca;//som da maçã
    public float speed;
    public float jumpForce;
    public TextMeshProUGUI textoContador;

    private bool noChao = false;
    private int Qmaca = 0; //conta as maçãs

    private void Update()
    {
        var horizontal = Input.GetAxis("Horizontal");
        var velocity = rb.linearVelocity;
        velocity.x = horizontal * speed;
        
        animator.SetFloat("xVelocidade", velocity.x); //para alteração do sprite em
        animator.SetFloat("yVelocidade", velocity.y); //para ateração de jump para fall para idle
        animator.SetBool("Correndo", horizontal != 0f);

        noChao = Physics2D.Raycast(transform.position, Vector2.down, 1.2f, layerChao);
        Debug.DrawLine(transform.position, transform.position + new Vector3(0, -1.2f, 0), Color.red, 5f);
        animator.SetBool("NoChao", noChao);
        
        rb.linearVelocity = velocity;

        //espelhamento do sprite em X
        if (horizontal < 0f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (horizontal > 0f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }

        if (noChao && Input.GetButtonDown("Jump"))
        {
            velocity.y = 0f;
            rb.linearVelocity = velocity;
            rb.AddForce(Vector2.up * jumpForce);
            animator.SetTrigger("Pular");
            audioSource.Play();
        }
    }
    
    //colisão com maçã
     private void OnTriggerEnter2D(Collider2D collision)
        {
        if (collision.CompareTag("maca"))
        {
             Qmaca++;
             textoContador.text = Qmaca.ToString();
             audioSource.PlayOneShot(somMaca);
             Destroy(collision.gameObject);
        }
        }
}
