using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;

    public void Pause()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0; // <--- INI KUNCI UNTUK MENGHENTIKAN WAKTU
    }
    public void Home()
    {
        // PENTING: Waktu harus dinormalkan lagi sebelum pindah ke Main Menu. 
        // Kalau tidak, Main Menu kamu (termasuk animasi atau sistem lainnya) akan ikut membeku!
        Time.timeScale = 1; 
        SceneManager.LoadScene("MainMenu"); // Pastikan huruf besar/kecilnya sesuai dengan di Build Settings
    }

    public void Resume()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1; // <--- KEMBALIKAN WAKTU MENJADI NORMAL
    }

    public void Restart()
    {
        // PENTING: Waktu harus dinormalkan lagi sebelum mengulang level.
        Time.timeScale = 1; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}