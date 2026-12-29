# Brake Line

![Brake Line](Screenshots/0-cover.png)

**[Jouer dans le navigateur / Play in your browser (itch.io)](https://mrczor.itch.io/brake-line)**

| | |
|---|---|
| ![Menu](Screenshots/1-menu.jpg) | ![Freinage / Braking](Screenshots/2-brake.jpg) |

[Français](#français) | [English](#english)

## Français

Un jeu d'arcade 3D réalisé avec Unity et C#. La voiture avance toute seule et vous n'avez qu'une seule commande : le frein. Laissez passer le trafic aux carrefours et allez le plus loin possible.

### Comment jouer

Maintenez la souris ou le doigt n'importe où sur l'écran pour freiner, relâchez pour accélérer.

- Freiner fait monter le score plus lentement : rouler vite rapporte plus.
- Frôler une voiture donne un bonus **CLOSE!**, multiplié jusqu'à x5 si vous enchaînez.
- Aux passages à niveau, la cloche et les feux rouges annoncent un train.

### Côté technique

- **Trafic visé** : certaines voitures sont calculées pour arriver exactement sur vous si vous ne changez pas de vitesse.
- **Difficulté progressive** : le trafic devient plus dense et plus rapide pendant 90 secondes.
- **Cycle jour/nuit** lié au score : jour, coucher de soleil, nuit, puis aube.
- **Train et passage à niveau** construits par le code, avec un horaire calculé d'après la vitesse du joueur.

### Ouvrir le projet

1. Clonez le dépôt :
   ```
   git clone https://github.com/Mrczor/brake-line.git
   ```
2. Dans Unity Hub, cliquez sur **Add** et sélectionnez le dossier.
3. Ouvrez-le avec Unity **6000.7.1f1**. Le premier lancement peut prendre du temps.
4. Ouvrez `Assets/Scenes/SampleScene.unity` et appuyez sur **Play**.

### Modèles et polices

Les modèles 3D des véhicules viennent de Sketchfab, sous licence [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), et ont été modifiés (logos et intérieur retirés, pièces fusionnées, nouvelles peintures) :

- [BMW M4 G82](https://sketchfab.com/3d-models/bmw-m4-g82-5a9007d569a846548dbf352877550c4e), par rosemarinch
- [Generic passenger car pack](https://sketchfab.com/3d-models/generic-passenger-car-pack-20f9af9b8a404d5cb022ac6fe87f21f5), par comrade1280
- [Generic civil service vehicles pack](https://sketchfab.com/3d-models/generic-civil-service-vehicles-pack-8ff2a13f30914932a70c7950cfa58465), par comrade1280

La police est [Inter](https://github.com/rsms/inter) (SIL Open Font License 1.1).

---

## English

A 3D arcade game made with Unity and C#. The car drives by itself and you have a single control: the brake. Let the traffic pass at the crossroads and go as far as you can.

### How to play

Hold the mouse button or your finger anywhere on the screen to brake, release to speed up.

- Braking makes the score grow more slowly: driving fast pays more.
- Barely missing a car gives a **CLOSE!** bonus, multiplied up to x5 if you chain them.
- At level crossings, the bell and red lights announce a train.

### Under the hood

- **Aimed traffic**: some cars are timed to hit you exactly if you keep the same speed.
- **Rising difficulty**: traffic gets denser and faster over 90 seconds.
- **Day/night cycle** tied to the score: day, sunset, night, then dawn.
- **Train and level crossing** built from code, timed from the player's speed.

### Open the project

1. Clone the repository:
   ```
   git clone https://github.com/Mrczor/brake-line.git
   ```
2. In Unity Hub, click **Add** and select the folder.
3. Open it with Unity **6000.7.1f1**. The first launch can take a while.
4. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

### Models and fonts

The 3D vehicle models come from Sketchfab, licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), and were modified (logos and interior removed, parts merged, new paint):

- [BMW M4 G82](https://sketchfab.com/3d-models/bmw-m4-g82-5a9007d569a846548dbf352877550c4e) by rosemarinch
- [Generic passenger car pack](https://sketchfab.com/3d-models/generic-passenger-car-pack-20f9af9b8a404d5cb022ac6fe87f21f5) by comrade1280
- [Generic civil service vehicles pack](https://sketchfab.com/3d-models/generic-civil-service-vehicles-pack-8ff2a13f30914932a70c7950cfa58465) by comrade1280

The font is [Inter](https://github.com/rsms/inter) (SIL Open Font License 1.1).
