using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using System;

namespace InterfaceTetris;

public partial class MainWindow : Window
{
    public DispatcherTimer Minuteur;

    // Question 1 : dimensions
    public const int LargeurGrille = 12;
    public const int HauteurGrille = 15;
    public const int TailleCarre = 22;
    public const int TailleCadre = 12;
    public const int HauteurBouton = 40;

    public MainWindow()
    {
        InitializeComponent();

        // Dimensions de la zone graphique
        TetrisCanvas.Width = 2 * TailleCadre + LargeurGrille * TailleCarre;
        TetrisCanvas.Height = 2 * TailleCadre + HauteurGrille * TailleCarre;

        // Boutons
        StartButton.Width = TetrisCanvas.Width;
        StartButton.Height = HauteurBouton;
        QuitButton.Width = TetrisCanvas.Width;
        QuitButton.Height = HauteurBouton;

        // Texte vide au lancement
        InfoText.Text = "";

        // Minuteur
        Minuteur = new DispatcherTimer();
        Minuteur.Interval = TimeSpan.FromMilliseconds(500);
        Minuteur.Tick += (s, e) => { BasInterface(); };

        // Boutons
        StartButton.Click += (s, e) => { DemarrerInterface(); };
        QuitButton.Click += (s, e) => { Close(); };

        // Clavier
        KeyDown += (s, e) =>
        {
            if (e.Key == Key.Left)
                GaucheInterface();
            else if (e.Key == Key.Right)
                DroiteInterface();
            else if (e.Key == Key.X)
                RotationDroiteInterface();
            else if (e.Key == Key.W)
                RotationGaucheInterface();
            else if (e.Key == Key.Down)
                TombeInterface();
        };
    }

    // Méthode fournie
    public void DessinerRectangle(int x, int y, int width, int height, IBrush couleur)
    {
        TetrisCanvas.Children.Add(new Avalonia.Controls.Shapes.Rectangle
        {
            Width = width,
            Height = height,
            Fill = couleur,
            Margin = new Thickness(x, y, 0, 0)
        });
    }

    // Question 2 : dessiner le cadre
    public void DessinerCadre()
    {
        DessinerRectangle(
            0,
            0,
            (int)TetrisCanvas.Width,
            (int)TetrisCanvas.Height,
            Brushes.Black
        );

        DessinerRectangle(
            TailleCadre,
            TailleCadre,
            LargeurGrille * TailleCarre,
            HauteurGrille * TailleCarre,
            Brushes.White
        );
    }

    // Question 3 : dessiner un carré
    public void DessinerCarre(int x, int y, IBrush couleur)
    {
        int pixelX = TailleCadre + x * TailleCarre;
        int pixelY = TailleCadre + y * TailleCarre;

        DessinerRectangle(pixelX, pixelY, TailleCarre, TailleCarre, couleur);

        int epaisseur = 2;
        DessinerRectangle(pixelX, pixelY, TailleCarre, epaisseur, Brushes.Black);
        DessinerRectangle(pixelX, pixelY + TailleCarre - epaisseur, TailleCarre, epaisseur, Brushes.Black);
        DessinerRectangle(pixelX, pixelY, epaisseur, TailleCarre, Brushes.Black);
        DessinerRectangle(pixelX + TailleCarre - epaisseur, pixelY, epaisseur, TailleCarre, Brushes.Black);
    }

    // Question 4 : bouton démarrer
    public void DemarrerInterface()
    {
        TetrisCanvas.Children.Clear();

        DessinerCadre();
        DessinerCarre(0, 0, Brushes.Red);
        DessinerCarre(1, 1, Brushes.Yellow);
        DessinerCarre(2, 2, Brushes.Blue);
    }

    public void DroiteInterface()
    {
        Console.WriteLine("Déplacement à droite à coder...");
    }

    public void GaucheInterface()
    {
        Console.WriteLine("Déplacement à gauche à coder...");
    }

    public void BasInterface()
    {
        Console.WriteLine("Déplacement en bas à coder...");
    }

    public void TombeInterface()
    {
        Console.WriteLine("Déplacement rapide en bas à coder...");
    }

    public void RotationDroiteInterface()
    {
        Console.WriteLine("Rotation à droite à coder...");
    }

    public void RotationGaucheInterface()
    {
        Console.WriteLine("Rotation à gauche à coder...");
    }
}