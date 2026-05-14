using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Baris ini akan otomatis menambahkan AudioSource ke Player di Unity!
[RequireComponent(typeof(AudioSource))]
public class PlayerShooting : MonoBehaviour {
    
    [Header("Pengaturan Peluru")]
    public Vector3 bulletOffset = new Vector3(0, 0.5f, 0);
    public GameObject bulletPrefab;
    public float fireDelay = 0.25f;
    
    [Header("Pengaturan Audio")]
    public AudioClip laserSound;        // Tempat memasukkan file suara (mp3/wav)
    
    // Variabel internal (tidak perlu muncul di Inspector)
    private AudioSource audioSource;    
    private float cooldownTimer = 0;
    private int bulletLayer;

    void Start() {
        // Menyimpan layer dari player untuk diberikan ke peluru
        bulletLayer = gameObject.layer;
        
        // Mengambil komponen AudioSource yang ada di Player
        audioSource = GetComponent<AudioSource>();
        
        // Mencegah error dan memastikan settingan AudioSource sudah benar
        if (audioSource != null) {
            audioSource.playOnAwake = false; // Memastikan suara tidak bunyi otomatis di awal
        } else {
            Debug.LogWarning("AudioSource belum ditambahkan di objek Player!");
        }
    }
    
    void Update() {
        // Mengurangi timer cooldown setiap detiknya
        cooldownTimer -= Time.deltaTime;

        // Mengecek apakah tombol tembak (Space/Klik Kiri) ditekan dan cooldown sudah beres
        if(Input.GetButton("Fire1") && cooldownTimer <= 0) {
            
            // 1. Reset timer sesuai jeda tembakan (fireDelay)
            cooldownTimer = fireDelay;

            // 2. Menghitung posisi moncong senjata
            Vector3 offset = transform.rotation * bulletOffset;

            // 3. Memunculkan (Instantiate) peluru ke dalam game
            GameObject bulletGO = (GameObject)Instantiate(bulletPrefab, transform.position + offset, transform.rotation);
            bulletGO.layer = bulletLayer;

            // 4. Memutar suara efek tembakan laser
            if (laserSound != null && audioSource != null) {
                audioSource.PlayOneShot(laserSound);
            }
        } 
    }
}