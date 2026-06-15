using UnityEngine;

public class ControladorJogador : MonoBehaviour
{
    public Animator animator;
    public Rigidbody2D rb;
    public LayerMask layerChao;
    public AudioSource audioSource;
    public float speed;
    public float jumpForce;
    
    public AudioClip somMaca; // Guarda o arquivo de audio da colisao 

    private bool noChao = false;
    
    // VARIÁVEL ADICIONADA: Guarda a referência visual do sprite
    private SpriteRenderer spriteRenderer;

    // MÉTODO ADICIONADO: Inicializa os componentes necessários
    private void Start()
    {
        // Pega automaticamente o SpriteRenderer anexado ao jogador
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        var horizontal = Input.GetAxis("Horizontal");
        var velocity = rb.linearVelocity;
        velocity.x = horizontal * speed;
        
        animator.SetFloat("yVelocidade", velocity.y);
        animator.SetBool("Correndo", horizontal != 0f);

        // LÓGICA DA QUESTÃO 6: Controla para onde o jogador está olhando
        if (horizontal > 0.01f)
        {
            spriteRenderer.flipX = false; // Olha para a direita
        }
        else if (horizontal < -0.01f)
        {
            spriteRenderer.flipX = true;  // Olha para a esquerda
        }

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
    } private void OnTriggerEnter2D(Collider2D collision)
{
    // Verifica se encostou na maçã (usando a lógica que funcionou para você)
    if (collision.gameObject.name.Contains("Ma") && collision.gameObject.name.Contains("a"))
    {
        // NOVO: Toca o som na posição da câmera principal para o jogador ouvir bem
        if (somMaca != null)
        {
            AudioSource.PlayClipAtPoint(somMaca, Camera.main.transform.position);
        }

        // Faz o contador subir
        if (GameManager.instancia != null)
        {
            GameManager.instancia.AdicionarMaca(); // Isso faz o numero subir!
        }

        // Destrói a maçã
        Destroy(collision.gameObject);
    }

    
}
}