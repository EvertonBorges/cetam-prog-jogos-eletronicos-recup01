using UnityEngine;
using TMPro;
public class ControladorJogador : MonoBehaviour
{

    public Animator animator;
    public Rigidbody2D rb;
    public LayerMask layerChao;
    public AudioSource audioSource;
    public float speed;
    public float jumpForce;
    public TextMeshProUGUI textoContadorMacas; 
    public AudioClip somColetaMaca;
    private int quantidadeMacas = 0;
    private SpriteRenderer spriteRenderer;
    private bool noChao = false;

  void Start()
{
    spriteRenderer = GetComponent<SpriteRenderer>();
}
    private void Update()
    {
        var horizontal = Input.GetAxis("Horizontal");
        var velocity = rb.linearVelocity;
        velocity.x = horizontal * speed;
        if (horizontal > 0f)
{
    spriteRenderer.flipX = false; // Se ele estiver indo para a direita, vira o sprite
}
else if (horizontal < 0f)
{
    spriteRenderer.flipX = true; // Se ele estiver indo para la esquerda, volta ao normal
}
        animator.SetFloat("yVelocidade", velocity.y);
        animator.SetBool("Correndo", horizontal != 0f);

        noChao = Physics2D.Raycast(transform.position, Vector2.down, 1.2f, layerChao);
        Debug.DrawLine(transform.position, transform.position + new Vector3(0, -1.2f, 0), Color.red, 5f);
        animator.SetBool("NoChao", noChao);
        
        rb.linearVelocity = velocity;

        if (noChao && Input.GetButtonDown("Jump"))
        {
            velocity.y = 0f;
            rb.linearVelocity = velocity;
            rb.AddForce(Vector2.up * jumpForce);
            animator.SetTrigger("Pular");
            audioSource.Play();
  }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Maca"))
        {
            quantidadeMacas++;

            if (textoContadorMacas != null)
            {
                textoContadorMacas.text = quantidadeMacas.ToString();
            }

            if (somColetaMaca != null && audioSource != null)
            {
                audioSource.PlayOneShot(somColetaMaca);
            }

            Destroy(collision.gameObject);
        }
    }
}