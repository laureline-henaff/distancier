# distancier

Application Windows Forms (C# / .NET Framework 4.5) qui affiche le **distancier** de grandes villes françaises : un tableau à deux dimensions donnant la distance à vol d'oiseau, en kilomètres, entre chaque paire de villes.

![Capture d'écran de distancier : la grille des distances entre les 10 villes](docs/capture.png)

*Capture réalisée sous Linux avec Mono : sous Windows, la police et les dimensions de la fenêtre peuvent légèrement différer.*

## Fonctionnement

1. **Lecture des données** : au chargement du formulaire, le programme lit le fichier `villes.txt` et remplit trois tableaux : les noms des villes, leurs latitudes et leurs longitudes.
2. **Calcul des distances** : pour chaque couple de villes, la distance est calculée à partir des coordonnées GPS (formule de la distance orthodromique) et rangée dans un tableau à deux dimensions `lesDistances[ligne, colonne]`.
3. **Affichage** : la grille est construite dynamiquement avec des contrôles `Label` :
   - les noms des villes en en-tête de colonnes (`panelHaut`) et de lignes (`panelGauche`), sur fond aigue-marine ;
   - les distances arrondies au kilomètre dans `panelCentral`, sur fond cyan. La diagonale (distance d'une ville à elle-même, 0 km) est en blanc.

## Villes incluses

Bordeaux, Brest, Lille, Lyon, Marseille, Nantes, Paris, Rennes, Strasbourg, Toulouse.

## Format du fichier `villes.txt`

Trois lignes par ville : le nom, la latitude puis la longitude, en degrés décimaux avec une **virgule** comme séparateur décimal (format français) :

```
Bordeaux
44,838829
-0,580215
```

Le fichier doit se trouver dans le répertoire d'exécution, à côté de l'exécutable (`distancier/distancier/bin/Debug/`). Le nombre de villes est fixé par la constante `NBR_VILLES` (10) dans `Form1.cs`.

## Structure du dépôt

```
distancier/
├── distancier.sln             Solution Visual Studio 2013
└── distancier/
    ├── distancier.csproj      Projet C# (namespace et exécutable : distancier)
    ├── Form1.cs               Logique : lecture, calcul et affichage
    ├── Form1.designer.cs      Interface : les 3 panneaux (panelHaut, panelGauche, panelCentral)
    ├── Properties/            AssemblyInfo, ressources et paramètres du projet
    ├── Program.cs             Point d'entrée de l'application
    ├── drapeauFrance.ico      Icône de l'application
    └── bin/Debug/villes.txt   Données des villes
```

## Lancer le projet

Ouvrir `distancier/distancier.sln` dans Visual Studio, puis compiler et exécuter (F5). L'exécutable produit est `distancier.exe`.

## Auteur

Thème et code de base : JM CARTRON (27/10/2020).
