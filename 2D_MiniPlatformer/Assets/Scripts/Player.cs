using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Player_AnimController Player_animController;

    [SerializeField] private GameObject GameOverPanel;
    void Update()
    {
        Player_AnimUpdate();
      
    }

    private void OnTriggerEnter2D(Collider2D collision) // 약속된 함수 이름 
    {
        //충돌한 물체의 태그가 Trap이라면
        if (collision.CompareTag("Trap"))
        {
            Debug.Log("Game Over");
            GameOver();
        }
    }


     private void GameOver()
    {
        if (GameOverPanel != null)
        {
            GameOverPanel.SetActive(true);
        }
    }






    private void Player_AnimUpdate()
    {
        Vector2 currentScale = transform.localScale;
        float absX = Mathf.Abs(currentScale.x);

        if (Input.GetKey(KeyCode.A))
        {
            transform.localScale = new Vector2(-absX, currentScale.y);
            Player_animController.SetPlayerAnimState(Player_AnimState.Walk);
            this.gameObject.transform.Translate(Vector2.left * 5 * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.localScale = new Vector2(absX, currentScale.y);
            Player_animController.SetPlayerAnimState(Player_AnimState.Walk);
            this.gameObject.transform.Translate(Vector2.right * 5 * Time.deltaTime);

        }
        else if (Input.GetKey(KeyCode.Space))
        {
            Player_animController.SetPlayerAnimState(Player_AnimState.Walk);
            this.gameObject.transform.Translate(Vector2.up * 10 * Time.deltaTime);
        }

        else
        {
            Player_animController.SetPlayerAnimState(Player_AnimState.Idle);
        }

        
    }
}
