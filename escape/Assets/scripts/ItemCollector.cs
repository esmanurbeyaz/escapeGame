using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Sample;
using UnityEngine.SceneManagement;

public class ItemCollector : MonoBehaviour
{
    public int canSayisi = 3;
    public int coinSayisi = 0;
    public int starSayisi = 0;
    public int elmasSayisi = 0;

    public TextMeshProUGUI canText;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI starText;
    public TextMeshProUGUI elmasText;

    public GameObject gameOverPanel;
    public GameObject winPanel;

    public Image damageFlashImage;
    public float flashAlpha = 0.5f;
    public float flashDuration = 0.15f;

    public float elmasHizArtisi = 0.2f;

    private KidsScript kidsScript;
    private Animator animator;

    private int toplamItem;
    private int toplananItem;
    private bool oyunBitti = false;

    void Start()
    {
        Time.timeScale = 1f;

        kidsScript = GetComponent<KidsScript>();
        animator = GetComponent<Animator>();

        toplamItem =
            GameObject.FindGameObjectsWithTag("coin").Length +
            GameObject.FindGameObjectsWithTag("star").Length +
            GameObject.FindGameObjectsWithTag("elmas").Length;

        TextleriGuncelle();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);

        if (damageFlashImage != null)
        {
            Color color = damageFlashImage.color;
            color.a = 0f;
            damageFlashImage.color = color;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (oyunBitti) return;

        if (other.CompareTag("can"))
        {
            canSayisi++;
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("coin"))
        {
            coinSayisi++;
            toplananItem++;
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("star"))
        {
            starSayisi++;
            toplananItem++;
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("elmas"))
        {
            elmasSayisi++;
            toplananItem++;

            if (kidsScript != null)
                kidsScript.ElmasHizArttir(elmasHizArtisi);

            Destroy(other.gameObject);
        }

        TextleriGuncelle();
        KazanmaKontrol();
    }

    void TextleriGuncelle()
    {
        canText.text = canSayisi.ToString();
        coinText.text = coinSayisi.ToString();
        starText.text = starSayisi.ToString();
        elmasText.text = elmasSayisi.ToString();
    }

    void KazanmaKontrol()
    {
        if (toplamItem > 0 && toplananItem >= toplamItem)
        {
            oyunBitti = true;

            Debug.Log("Kazandınız!");

            if (winPanel != null)
                winPanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    public void CanAzalt(int miktar)
    {
        if (oyunBitti) return;

        canSayisi -= miktar;

        if (canSayisi < 0)
            canSayisi = 0;

        TextleriGuncelle();

        StartCoroutine(DamageFlash());

        if (animator != null && canSayisi > 0)
        {
            animator.CrossFade("Base Layer.damage", 0.1f);
        }

        if (canSayisi <= 0)
        {
            GameOver();
        }
    }

    IEnumerator DamageFlash()
    {
        if (damageFlashImage == null)
            yield break;

        Color color = damageFlashImage.color;

        color.a = flashAlpha;
        damageFlashImage.color = color;

        yield return new WaitForSeconds(flashDuration);

        color.a = 0f;
        damageFlashImage.color = color;
    }

    void GameOver()
    {
        if (oyunBitti) return;

        oyunBitti = true;
        Debug.Log("Oyun bitti!");

        StartCoroutine(GameOverAnimasyonu());
    }

    IEnumerator GameOverAnimasyonu()
    {
        if (animator != null)
            animator.CrossFade("Base Layer.down", 0.1f);

        yield return new WaitForSeconds(2f);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}