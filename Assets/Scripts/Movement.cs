using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed;

    public Animator animator;

    //get input from player
    //apply movement to sprite
    
    private void Update() //sürekli yenilenicek
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontal, vertical); //yönleri bir vektörde saklamamız gerekiyor (x,y)

        AnimateMovement(direction);

        //transform.position ile mevuct konuma erişebiliriz
        //Time.deltaTime ile son güncelleme çağrısından bu yana geçen süreye ulaşabiliriz.
        transform.position += direction * speed * Time.deltaTime; //mevcut konuma yön eklemek ve hızımız ve zamanla çarpmak
    }

    void AnimateMovement(Vector3 direction)
    {
        if (animator != null)
        {
            if (direction.magnitude > 0) //hareket ediyor muyuz?
            {
                animator.SetBool("isMoving", true);
                animator.SetFloat("horizontal", direction.x); //tree'ye hangi yönde gittiğimizi söylüyoruz.
                animator.SetFloat("vertical", direction.y);
            }
            else
            {
                animator.SetBool("isMoving", false);
            }

        }
    }

}
