using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PuzzleVault : MonoBehaviour
{
    public ColonneVault[] colonnes;
    public Text progression;
    public Text consigne;

    private int colonneActive;
    private bool erreur;

    void Start()
    {
        colonnes[0].Preparer(3);
        colonnes[1].Preparer(6);
        colonnes[2].Preparer(10);
        Afficher();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow)) {
            Deplacer(-1);
        } else if (Input.GetKeyDown(KeyCode.DownArrow)) {
            Deplacer(1);
        }

        if (Input.GetKeyDown(KeyCode.Space)) {
            Valider();
        }
    }

    public void ReglerPhoto(float position)
    {
        if (colonneActive < colonnes.Length && colonnes[colonneActive].Selectionner(position)) {
            erreur = false;
            Afficher();
        }
    }

    public void Deplacer(int direction)
    {
        if (colonneActive < colonnes.Length && colonnes[colonneActive].Deplacer(direction)) {
            erreur = false;
            Afficher();
        }
    }

    public void Valider()
    {
        if (colonneActive == colonnes.Length) {
            return;
        }

        if (colonnes[colonneActive].EstAlignee()) {
            erreur = false;
            colonneActive = colonneActive + 1;

            if (colonneActive == colonnes.Length) {
                SceneManager.LoadScene("Cadenas");
                return;
            }
        } else {
            erreur = true;
        }

        Afficher();
    }

    void Afficher()
    {
        progression.text = (colonneActive + 1) + " / " + colonnes.Length;
        consigne.text = "";
        if (erreur) {
            consigne.text = "Réessaie";
            consigne.color = Color.red;
        }

        for (int i = 0; i < colonnes.Length; i++) {
            bool active = i == colonneActive;
            colonnes[i].Afficher(active, i < colonneActive, active && erreur);
        }
    }
}
