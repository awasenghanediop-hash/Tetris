

using System.Security.Cryptography.X509Certificates;

namespace NoyauTetris;


public class JeuTetris
{
    int largeur=12;//colonnes de 0 à 11 
    int HAUTEUR=15;//lignes de 0 à 15
   public NouveauTetrino tetrinoCourant;// avec cette methode qui cree un tetris
   public JeuTetris(NouveauTetrino tetris)//le contructeur
    {
        this.tetrinoCourant=tetris;
    }
    class Position//la position d'une tetris
    {
        public int X ;
        public int Y ;
        public Position(int x,int y)
        {
            this.X=x;
            this.Y=y;
        }
    }
    //Iitialise le jeu avec un nouvau tetrino
   public void Demarrer()

    {
        tetrinoCourant.NouveauTetrino();//pour demarrer on a besoin d'un nouveau tetris
     }
      // Vérifie si le tetrino peut être déplacé de (dx, dy)
    public bool PeutDeplacer(int dx, int dy)//la posibilite du deplacement i.e si ça ne depasse pas le rectangle de jeu
    {
        for (int i=0;i<tetrinoCourant.TetrinosTab.Count;i++)
        {
            position p=tetrinoCourant.TetrinosTab[i];// avec tetrisnostab qui est une liste qui est dans NouveauTetrino
            int nouveauX = p.X + dx;
            // les dx et les dy sont les valeurs a deplacer 
            int nouveauY = p.Y + dy;

            if (nouveauX < 0 || nouveauX >= JeuTetris.largeur || nouveauY < 0 || nouveauY >= JeuTetris.hauteur)
            {
                return false;//dit false si on est plus dans le rectangle
            }
        }

        return true; // true si ony est
    }

    // Déplace réellement le tetrino
    public void Deplacer(int dx, int dy)
    {
        for (int i = 0; i < tetrinoCourant.TetrinosTab.Length; i++)
        {
            Position p = tetrinoCourant.TetrinosTab[i];
            tetrinoCourant.TetrinosTab[i] = new Position(p.X + dx, p.Y + dy);
        }
    }
      
    // Déplace d'une case vers la droite
    public void Droite()
    {
        if (PeutDeplacer(1, 0))//le +1 dans les X permet de ce deplacer vers la droite
        {
            Deplacer(1, 0);
        }
    }

    // Déplace d'une case vers la gauche
    public void Gauche()
    {
        if (PeutDeplacer(-1, 0))// les -1 et le Zero sont les dx et dy pour voir c'est posible et le -1 permet de partir a gauche
        {
            Deplacer(-1, 0);
        }
    }

   
    // Déplace d'une case vers le bas
    // Si le tetrino arrive en bas, il disparaît et un nouveau apparaît
    public void Bas()
    {
        if (PeutDeplacer(0, 1))//le dy 1 permet de ce deplacer vers le bas 
        {
            Deplacer(0, 1);
        }
        else
        {
            Demarrer();// si non on demmarer un autre tetris
        }
    }
        // Fait tomber le tetrino jusqu'en bas, puis en crée un nouveau
    public void Tombe()
    {
        while (PeutDeplacer(0, 1))//le teris tombe  tant que PeutDeplacer c'est vrais
        {
            Deplacer(0, 1);//et apres le tetris se deplace se deplace
        }

        Demarrer();
    }
}
