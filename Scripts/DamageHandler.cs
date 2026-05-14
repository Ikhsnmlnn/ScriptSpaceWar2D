using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageHandler : MonoBehaviour {

    public int health = 1;
    public float invulnPeriod = 0;
    float invulnTimer = 0;
    int correctLayer;

    // --- TAMBAHAN BARU MULAI DARI SINI ---
    [Header("Pengaturan Score")]
    public bool isEnemy = false; // Nanti centang ini di Inspector khusus untuk Prefab musuh
    public int scoreValue = 10;  // Jumlah score yang didapat saat musuh ini hancur
    // --- BATAS TAMBAHAN BARU ---

    SpriteRenderer spriteRend;

    void Start(){
        correctLayer = gameObject.layer;

        //NOTE
        spriteRend = GetComponent<SpriteRenderer>();

        if (spriteRend == null) {
            spriteRend = transform.GetComponentInChildren<SpriteRenderer>();

            if(spriteRend==null) {
                Debug.LogError("Object '"+gameObject.name+"' has no sprite renderer.");
            }
        }
    }

    void OnTriggerEnter2D() {
           health--;

           if(invulnPeriod > 0){
            invulnTimer = invulnPeriod;
            gameObject.layer = 10;
           }
    }
    
    void Update() {
        if(invulnTimer > 0){
            invulnTimer-= Time.deltaTime;

            if(invulnTimer <= 0){
                gameObject.layer = correctLayer;
                if(spriteRend != null) {
                    spriteRend.enabled = true;
                }
            }
            else {
                if(spriteRend != null) {
                    spriteRend.enabled = !spriteRend.enabled;
                }
            }
        }
        
        if(health <= 0){
            Die();
        }
    }
    
    void Die() {
        // --- TAMBAHAN BARU: Cek apakah ini musuh sebelum menambah score ---
        if (isEnemy == true && PlayerSpawner.instance != null) {
            PlayerSpawner.instance.score += scoreValue;
        }

        Destroy(gameObject);
    }
}