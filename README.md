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

Pour compiler sur Windows avec les outils de Visual Studio 2022, ouvrir l'invite de commandes développeur et lancer cette commande depuis la racine du dépôt.

```powershell
msbuild distancier/distancier.sln -restore -p:Configuration=Debug
```

Lancer ensuite `distancier/distancier/bin/Debug/distancier.exe` depuis son dossier, qui contient `villes.txt`. Avec une version de Visual Studio qui prend en charge les projets .NET Framework 4.5, il est aussi possible d'ouvrir la solution et de lancer le projet avec F5.

## Mises à jour des dépendances

Dependabot vérifie chaque semaine le projet NuGet et les actions GitHub utilisées par la CI. Le seul package NuGet actuel fournit les assemblys de référence utilisés à la compilation. Chaque PR vers `main` lance une restauration NuGet et une compilation Release sous Windows.

Le projet cible .NET Framework 4.5, dont le support Microsoft a pris fin en janvier 2016. Toute migration du framework cible doit faire l'objet d'une PR dédiée avec validation de l'application sous Windows. [Cycle de vie de .NET Framework](https://learn.microsoft.com/fr-fr/lifecycle/products/microsoft-net-framework).

## Auteur

Thème et code de base : JM CARTRON (27/10/2020).
