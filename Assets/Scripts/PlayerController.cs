using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    Animator animator;
    float jumpForce = 680.0f;
    float walkForce = 30.0f;
    float maxWalkSpeed = 2.0f;

    void Start()
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 跳躍（只有站著的時候能跳）
        if (Input.GetKeyDown(KeyCode.Space) && this.rigid2D.linearVelocity.y == 0)
        {
            this.rigid2D.AddForce(transform.up * this.jumpForce);
        }

        // 左右移動
        int key = 0;
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;

        // 角色的速度
        float speedx = Mathf.Abs(this.rigid2D.linearVelocity.x);

        // 速度限制
        if (speedx < this.maxWalkSpeed)
        {
            this.rigid2D.AddForce(transform.right * key * this.walkForce);
        }

        // 依方向翻轉
        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }

        // 依速度調整動畫速度
        this.animator.speed = speedx / 2.0f;

        // 掉出畫面就重新開始
        if (transform.position.y < -10)
        {
            SceneManager.LoadScene("GameScene");
        }
    }

    // 碰到終點旗
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("終點");
        SceneManager.LoadScene("ClearScene");
    }
}
