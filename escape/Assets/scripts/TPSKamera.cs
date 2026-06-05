using UnityEngine;

public class TPSKamera : MonoBehaviour
{
    public Transform hedef; // Karakterin
    public float takipHizi = 10f; 
    public float bakisYuksekligi = 1.5f;

    private Vector3 mesafe; // Artık bunu biz yazmıyoruz, kod hesaplayacak

    void Start()
    {
        if (hedef != null)
        {
            // OYUN BAŞLADIĞI ANDA: 
            // Kameranın Scene ekranındaki mevcut konumunun karaktere olan uzaklığını hesapla.
            // InverseTransformPoint, kameranın o anki yerini karakterin yerel koordinatına çevirir.
            mesafe = hedef.InverseTransformPoint(transform.position);
        }
    }

    void LateUpdate()
    {
        if (hedef == null) return;

        // Karakter döndükçe veya hareket ettikçe, Start'ta kaydedilen o "özel" açıyı koru.
        Vector3 idealPozisyon = hedef.TransformPoint(mesafe);

        transform.position = Vector3.Lerp(transform.position, idealPozisyon, takipHizi * Time.deltaTime);

        // Karakterin gövdesine bak
        transform.LookAt(hedef.position + Vector3.up * bakisYuksekligi);
    }
}