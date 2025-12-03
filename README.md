# Mathematics Are Important

Ce projet est une collection de démonstrations techniques et visuelles explorant des concepts mathématiques couramment utilisés dans le développement de jeux vidéo avec Unity. Il couvre la trigonométrie, l'interpolation linéaire et la génération procédurale par le bruit.

## Contenu du Projet

Le projet est structuré autour de trois thématiques principales :

### 1. Trigonométrie (Cos & Sin)
Visualisation des fonctions sinus et cosinus pour créer des mouvements oscillatoires.

*   **Scènes :** `Assets/CosAndSin/CosAndSin.unity`, `Assets/CosAndSin/InfiniteCosAndSinScroll.unity`
*   **Scripts :**
    *   `CosAndSin.cs` : Fait osciller un objet sur les axes X et Y en utilisant `Mathf.Cos` et `Mathf.Sin`. Permet d'activer/désactiver chaque axe et de régler la vitesse via l'inspecteur. Affiche les valeurs en temps réel via l'interface GUI.
    *   `InfiniteCosAndSinScroll.cs` : Simule un défilement infini où une caméra et un objet se déplacent vers la droite. La position verticale de l'objet suit une courbe sinusoïdale ou cosinusoïdale.

### 2. Interpolation (Lerp)
Démonstration de l'interpolation linéaire entre deux points avec contrôle par courbe d'animation.

*   **Scène :** `Assets/Lerp/LerpWithCursor.unity`
*   **Script :** `LerpWithCursor.cs`
    *   Fonctionne en mode édition (`[ExecuteInEditMode]`).
    *   Interpole la position d'une cible (`_target`) entre deux transformées (`_posA` et `_posB`).
    *   Utilise une `AnimationCurve` pour contrôler la progression de l'interpolation.
    *   Propose une option pour utiliser `LerpUnclamped` (permettant de dépasser les bornes A et B).

### 3. Bruit Procédural (Noise)
Génération d'un terrain simple basé sur des algorithmes de bruit.

*   **Scène :** `Assets/Noise/Noise.unity`
*   **Script :** `NoiseMapGenerator.cs`
    *   Génère une grille de tuiles au démarrage.
    *   La hauteur de chaque tuile est déterminée par une fonction de bruit (Perlin, Perlin Variant ou Simplex) issue de la librairie `Unity.Mathematics`.
    *   Paramètres configurables : taille de la grille, facteur d'échelle (fréquence) et hauteur maximale.

## Configuration Requise

*   **Version Unity :** 6000.2.7f1 (ou compatible)
*   **(optionnel) Rider:** 2025.3

## Utilisation

1.  Ouvrez le projet dans Unity.
2.  Naviguez dans le dossier `Assets` et ouvrez l'une des scènes mentionnées ci-dessus.
3.  Lancez le mode **Play** pour voir les visualisations animées (Cos/Sin, Noise).
4.  Pour la scène **Lerp**, vous pouvez manipuler le slider `_percent` directement dans l'inspecteur sans lancer le jeu, grâce au mode `ExecuteInEditMode`.