using UnityEngine;

public class PlatformAnimationMover : MonoBehaviour
{
    public Animator anim;
    private bool OnPlatform = false;          // Параметр для отслеживания текущего состояния
    private bool MoveOnce = false;            // Параметр для предотвращения повторных движений

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player")) // Проверяем столкновение с игроком
        {
            bool alreadyMoved = anim.GetBool("MoveOnce"); // Получаем текущее состояние анимации

            if (!alreadyMoved) // Если платформа ещё не была перемещена
            {
                // Присваиваем игрока как дочерний элемент платформы
                Transform playerTransform = col.transform;
                playerTransform.parent = this.transform;
                
                // Включаем перемещение платформы
                anim.SetBool("OnPlatform", true);
                anim.SetBool("MoveOnce", true);

                // Освобождаем игрока из-под родительского контроля после завершения операции
                playerTransform.parent = null;
            }
        }
    }
}
