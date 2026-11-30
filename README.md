# distancier

Application Windows Forms (C# / .NET Framework 4.5) qui affiche le **distancier** de grandes villes françaises : un tableau à deux dimensions donnant la distance à vol d'oiseau, en kilomètres, entre chaque paire de villes.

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

Le fichier doit se trouver dans le répertoire d'exécution, à côté de l'exécutable (`Solution9/Projet1/bin/Debug/`). Le nombre de villes est fixé par la constante `NBR_VILLES` (10) dans `Form1.cs`.

## Structure du dépôt

```
Solution9/
├── Solution9.sln              Solution Visual Studio 2013
└── Projet1/
    ├── Form1.cs               Logique : lecture, calcul et affichage
    ├── Program.cs             Point d'entrée de l'application
    ├── drapeauFrance.ico      Icône de l'application
    └── bin/Debug/villes.txt   Données des villes
```

## Lancer le projet

Ouvrir `Solution9/Solution9.sln` dans Visual Studio, puis compiler et exécuter (F5).

> **Remarque :** les fichiers `Form1.designer.cs` et `Properties/` référencés par `Projet1.csproj` ne sont pas présents dans le dépôt. Il faut les ajouter pour pouvoir compiler la solution.

## Auteur

Thème et code de base : JM CARTRON (27/10/2020).
