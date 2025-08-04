using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Player : MonoBehaviour
{
    public bool open =false;
    public AudioClip fly;
    public AudioClip peng;
    public AudioClip tip;
    private SpriteRenderer sr;
    public Sprite[] sprites;
    private int SpriteIndex;
    public Vector3 direction;
    public float gravity = -9.8f;
    public float strength = 5f;
    public AudioSource audioSource;
    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

    }
    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), .15f, .15f);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (open == true)
            {
                audioSource.clip = fly;
                audioSource.Play();
            }
            direction = Vector3.up * strength;
        }
        direction.y += gravity * Time.deltaTime;
        transform.position += direction * Time.deltaTime;
    }
    void AnimateSprite()
    {
        SpriteIndex++;
        if (SpriteIndex >= sprites.Length)
        {
            SpriteIndex = 0;
        }
        sr.sprite = sprites[SpriteIndex];
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Obstacle")
        {
            audioSource.clip = peng;
            audioSource.Play();
            GameManager.instance.GameOver();
           
        }
        if (collision.tag == "Score")
        {
            audioSource.clip = tip;
            audioSource.Play();
            GameManager.instance.AddScore();
        }
        if (collision.tag == "score")
        {
            GameManager.instance.Showm();
        }
    }
}
