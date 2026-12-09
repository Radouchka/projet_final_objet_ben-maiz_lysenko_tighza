using UnityEngine;
using UnityEngine.UI;

public class ColonneVault : MonoBehaviour
{
    public Text cible;
    public Text[] lignes;
    public Image repere;

    private int[] chiffres = new int[10];
    private int nombreDeChiffres;
    private int chiffreCible;
    private int selection;

    public void Preparer(int nombre)
    {
        nombreDeChiffres = nombre;
        selection = 0;

        for (int i = 0; i < chiffres.Length; i++) {
            chiffres[i] = i;
        }

        for (int i = 0; i < nombreDeChiffres; i++) {
            int indexTire = Random.Range(i, chiffres.Length);
            int chiffreTire = chiffres[indexTire];
            chiffres[indexTire] = chiffres[i];
            chiffres[i] = chiffreTire;
        }

        chiffreCible = chiffres[Random.Range(1, nombreDeChiffres)];
        cible.text = chiffreCible.ToString();
    }

    public bool Selectionner(float position)
    {
        float ligne = position * nombreDeChiffres;
        int index = (int)ligne;
        if (index == nombreDeChiffres) {
            index = nombreDeChiffres - 1;
        }
        if (index == selection) {
            return false;
        }
        if (index > selection && ligne < selection + 1 + 0.15f) {
            return false;
        }
        if (index < selection && ligne > selection - 0.15f) {
            return false;
        }
        return Deplacer(index - selection);
    }

    public bool Deplacer(int direction)
    {
        int prochaineSelection = selection + direction;
        if (prochaineSelection < 0 || prochaineSelection >= nombreDeChiffres) {
            return false;
        }

        selection = prochaineSelection;
        return true;
    }

    public bool EstAlignee()
    {
        return chiffres[selection] == chiffreCible;
    }

    public void Afficher(bool active, bool validee, bool erreur)
    {
        Color couleur = Color.gray;
        if (validee) {
            couleur = Color.green;
        } else if (active) {
            couleur = Color.white;
        }
        cible.color = couleur;

        for (int i = 0; i < lignes.Length; i++) {
            int index = selection + i - 2;
            lignes[i].text = "";
            if (index >= 0 && index < nombreDeChiffres) {
                lignes[i].text = chiffres[index].ToString();
            }
            lignes[i].color = Color.gray;
        }

        if (active && erreur) {
            couleur = Color.red;
        } else if (active && EstAlignee()) {
            couleur = Color.green;
        }
        lignes[2].color = couleur;
        repere.color = couleur;
    }
}
