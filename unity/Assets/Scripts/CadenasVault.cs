using UnityEngine;
using UnityEngine.UI;

public class CadenasVault : MonoBehaviour
{
    public Transform cadran;
    public Text codeAcces;
    public Text chiffreDuCadran;
    public Text[] casesSaisie;
    public Text etat;

    private int[] code = new int[3];
    private int[] saisie = new int[3];
    private int chiffre;
    private int rang;
    private bool erreur;
    private bool ouvert;
    private float angleCible;
    private float angleAffiche;

    void Start()
    {
        for (int i = 0; i < code.Length; i++) {
            code[i] = Random.Range(0, 10);
        }
        codeAcces.text = code[0] + "  " + code[1] + "  " + code[2];
        Afficher();
    }

    void Update()
    {
        angleAffiche = Mathf.Lerp(angleAffiche, angleCible, Time.deltaTime * 12f);
        cadran.localRotation = Quaternion.Euler(0f, 0f, angleAffiche);

        if (Input.GetKeyDown(KeyCode.Space)) {
            Valider();
        }
    }

    public void Tourner(int crans)
    {
        if (ouvert || crans == 0) {
            return;
        }

        int deplacement = crans % 10;
        int prochainChiffre = (chiffre + deplacement) % 10;
        if (prochainChiffre < 0) {
            prochainChiffre = prochainChiffre + 10;
        }

        if (prochainChiffre != chiffre) {
            angleCible = angleCible - 36f * deplacement;
            chiffre = prochainChiffre;
            erreur = false;
            Afficher();
        }
    }

    public void Valider()
    {
        if (ouvert) {
            return;
        }

        erreur = false;
        saisie[rang] = chiffre;
        rang = rang + 1;

        if (rang == code.Length) {
            if (saisie[0] == code[0] && saisie[1] == code[1] && saisie[2] == code[2]) {
                ouvert = true;
            } else {
                erreur = true;
                rang = 0;
            }
        }
        Afficher();
    }

    public bool EstOuvert()
    {
        return ouvert;
    }

    void Afficher()
    {
        chiffreDuCadran.text = chiffre.ToString();

        for (int i = 0; i < casesSaisie.Length; i++) {
            casesSaisie[i].text = "–";
            casesSaisie[i].color = Color.gray;
            if (i < rang) {
                casesSaisie[i].text = saisie[i].ToString();
                casesSaisie[i].color = Color.white;
            }
            if (ouvert) {
                casesSaisie[i].color = Color.green;
            }
        }

        etat.text = "Appuie sur le bouton";
        etat.color = Color.white;
        if (erreur) {
            etat.text = "Réessaie";
            etat.color = Color.red;
        } else if (ouvert) {
            etat.text = "Ouvert";
            etat.color = Color.green;
        }
    }
}
