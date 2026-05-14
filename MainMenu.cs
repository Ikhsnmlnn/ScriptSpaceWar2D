using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Wajib tambahkan baris di bawah ini agar bisa mengontrol perpindahan Scene
using UnityEngine.SceneManagement; 

public class MainMenu : MonoBehaviour
{
    // Fungsi ini akan dipanggil saat tombol PLAY ditekan
    public void PlayGame()
    {
        // PENTING: Ganti "Level1" dengan nama Scene game utama kamu!!
        // (Perhatikan huruf besar/kecil dan spasinya harus sama persis)
        SceneManager.LoadScene("SampleScene"); 
    }

    // Fungsi untuk tombol Keluar (Opsional, kalau kamu mau bikin tombol Quit)
    public void QuitGame()
    {
        Debug.Log("Game ditutup!"); // Teks ini hanya muncul di Console Unity
        Application.Quit();         // Perintah ini akan bekerja saat game sudah di-build (jadi .exe / .apk)
    }
}