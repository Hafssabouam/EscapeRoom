# Escape Room médiévale : La bibliothèque ancienne

Projet 1 (Escape Room) du cours Unity, ENSAM Casablanca.
Unity 6 (6000.6.9f1), URP, scène `MedievalRoom`, vue à la première personne.

## 1. Résumé du jeu
Le joueur est enfermé dans une ancienne bibliothèque. Une voix l'accueille et lui dit de trouver le livre. Il doit résoudre une chaîne d'énigmes avant la fin du chronomètre pour obtenir deux clés et sortir par la porte.

Ambiance : musique de fond continue (horloge, vent, bougies), voix du narrateur à chaque étape, lumière dorée pour guider le joueur.

## 2. Commandes
| Touche | Action |
|---|---|
| Souris | Regarder |
| Touches de déplacement du contrôleur FPS | Marcher |
| E | Interagir (à moins de 2,5 m) |
| Échap | Fermer le livre, le poème ou le digicode |
| Souris (clic) | Boutons du digicode et lettres du livre |
| R | Recommencer (écran de victoire) |
| 1 / 2 | Test : 30 / 144 images par seconde |

## 3. Déroulement normal (victoire)
1. **Introduction.** La voix parle ; le joueur est bloqué jusqu'à la fin de la phrase. Le chronomètre démarre ensuite.
2. **Le livre.** Les lettres sont mélangées ; il faut retrouver le mot **CANDLE** (boutons CHECK et RESET). Le livre se ferme tout seul et la voix annonce les trois bougies.
3. **Les bougies.** Trois bougies ; une seule est la bonne. La bonne bougie fait tomber un livre.
4. **Le poème.** Il faut lire le livre tombé (voix et halo doré). Échap ne fonctionne qu'après la fin de la voix. La pièce devient sombre et huit symboles apparaissent.
5. **Les symboles.** Choisir dans l'ordre : **Livre, Bougie, Sablier, Clé**.
6. **La petite clé (SmallKey).** Elle apparaît ; une inscription « Added to inventory » puis une icône restent sous le sablier.
7. **L'armoire secrète.** Une porte cachée dans une bibliothèque brille. La clé l'ouvre ; la note à l'intérieur affiche le code **7314** pendant 3 secondes (une seule lecture).
8. **Le coffre.** Il brille ; digicode à 10 boutons. Le bon code ouvre le coffre (son, lumière, poussière d'or).
9. **La clé de sortie (ExitKey).** La lumière de la pièce revient progressivement.
10. **La porte de sortie.** Elle s'ouvre (90° en 1 s). En avançant derrière la porte, l'**écran de victoire** affiche le temps de sortie.

## 4. Tous les cas (réussite, erreurs, défaite)
| Situation | Conséquence |
|---|---|
| Mauvais mot dans le livre | Voix moqueuse, -10 s au chronomètre, le livre reste ouvert |
| Bonne bougie | Le livre tombe |
| Mauvaise bougie (1re fois) | Voix qui rit, le jeu continue |
| Mauvaise bougie (2e fois) | **Game Over** (voix) |
| Bougies ou coffre avant leur tour | Aucune interaction, pas de message « E » |
| Mauvais symbole ou bon symbole dans le mauvais ordre (1re fois) | -10 s, voix, les symboles sont remis à zéro |
| Mauvais symbole (2e fois) | **Game Over** (voix « I won ») |
| Porte ou armoire sans la bonne clé | « Door is locked » |
| SmallKey sur la porte de sortie | Refusée : la porte demande ExitKey |
| Mauvais code au digicode | Le code devient rouge puis revient à zéro |
| Bon code | Le coffre s'ouvre ; le digicode se ferme |
| Plusieurs appuis sur E pendant l'ouverture | Aucun effet : l'animation ne se relance pas |
| **20 dernières secondes** | La salle vire au rouge, bords rouges, le chiffre clignote de plus en plus vite |
| **Temps écoulé** | Deux murs de pierre se referment sur le joueur, puis **Game Over** et voix finale |
| Game Over | Bouton Retry : la scène se recharge |
| Victoire | Temps affiché, **R** pour recommencer |

Durée par défaut du chronomètre : 120 s (champ `Total Time` de `GameTimer`, modifiable dans l'Inspector).

## 5. Architecture et fonctionnement des scripts

### 5.1 Schéma général
```
Joueur (FPSInput, MouseLook)
   |
Interactor --E--> IInteractable --> Door / KeyPickup / ChestInteraction / CodeNote / énigmes
                                      |
                                  Inventory --ItemAdded--> InventoryHUD
                                      |
GameProgress (étapes) --> GameAudio (voix) / GameTimer --> TimeDanger / WallsClosing --> GameOverManager
MemoryPuzzleManager --Solved--> SmallKeyReward ; Keypad --Solved--> ChestInteraction ; Door --Opened--> ExitZone --> VictoryScreen
```
Principe : un seul script du joueur (`Interactor`) utilise n'importe quel objet grâce à l'interface `IInteractable`. Chaque objet décide lui-même de son message (`Prompt`) et de son action (`Interact`).

### 5.2 Joueur et interaction
| Script | Rôle et fonctionnement |
|---|---|
| `FPSInput` | Déplacement du joueur (CharacterController). Désactivé pendant l'introduction, les panneaux et la fin de partie. |
| `MouseLook` | Rotation de la caméra à la souris. `SetUIOpen(true)` libère le curseur quand un panneau est ouvert. |
| `Interactor` | Chaque image, lance un rayon de 2,5 m depuis la caméra. S'il touche un `IInteractable`, affiche son `Prompt` ; sur E, appelle `Interact`. Vérifie ses champs dans `Awake` et écrit une erreur claire. |
| `IInteractable` | Interface : `string Prompt { get; }` et `void Interact(Interactor who)`. |
| `PromptStyle` | Style visuel du message (cadre doré, touche E, texte). Masque le texte brut. Caché quand un panneau est ouvert. |
| `Inventory` | `Dictionary<string,int>` des objets. `AddItem`, `HasItem`, `RemoveItem`. Événement `ItemAdded`. |
| `InventoryHUD` | Écoute `ItemAdded` et affiche une icône de clé avec son nom sous le sablier. |
| `Require` | Fonction `Field(objet, nom, script)` : si un champ de l'Inspector est vide, écrit dans la Console le nom de l'objet et du champ. |

### 5.3 Portes, clés, coffre
| Script | Rôle et fonctionnement |
|---|---|
| `Door` | Même script pour l'armoire et la porte de sortie. États : `Locked`, `Closed`, `Opening`, `Open`. Champ `requiredItem`. Verrouillée sans la clé (« Door is locked »). À l'ouverture, une coroutine tourne la porte de 90° en 1 s avec `Quaternion.Slerp` (indépendant de la cadence d'images). Appuyer plusieurs fois sur E n'a aucun effet pendant l'ouverture. Événements `Opening` et `Opened`. |
| `KeyPickup` | Clé ramassable : ajoute son `itemId` (SmallKey ou ExitKey) à l'inventaire puis se détruit. Pour ExitKey : son de verrou et retour progressif de la lumière. Zone de détection agrandie pour être facile à viser. |
| `SmallKeyReward` | Écoute l'événement `Solved` du puzzle de mémoire. Fait apparaître la petite clé (flottante, lumineuse) et allume un guide lumineux sur l'armoire. |
| `GuideLight` | Halo doré pulsé au-dessus d'un objet pour guider le joueur (armoire, puis coffre). S'éteint quand l'étape est faite. |
| `CodeNote` | Note dans l'armoire. Lisible seulement quand l'armoire est ouverte. Affiche le code 3 secondes, une seule fois, puis allume le guide du coffre. |
| `CodeLock` | Règles du digicode dans une classe C# simple (sans MonoBehaviour) : compare une `List<int>` au code. Résultats : `Incomplete`, `Wrong`, `Correct`, `AlreadySolved`. Le bon code ne fonctionne qu'une fois. |
| `Keypad` | Interface du digicode (10 boutons, affichage du code, Échap). Utilise `CodeLock`. Mauvais code : affichage rouge puis remise à zéro. Bon code : événement `Solved`. |
| `KeypadButton` | Un bouton : envoie son chiffre au `Keypad`. |
| `ChestInteraction` | Coffre : interaction seulement après le puzzle de mémoire. S'abonne à `Keypad.Solved` : ouvre le couvercle, lumière dorée, poussière d'or, son, fait monter et tourner la clé de sortie. |
| `ExitZone` | Zone (trigger) derrière la porte de sortie. Activée quand `Door.Opened` ; quand le joueur y entre, déclenche la victoire (une seule fois). Joue la voix d'adieu à `Door.Opening`. |

### 5.4 Énigmes
| Script | Rôle et fonctionnement |
|---|---|
| `GameProgress` | Classe statique : drapeaux `BookSolved` et `MemorySolved`. Remis à zéro à chaque chargement de scène. Empêche de sauter une étape. |
| `BookInteractable`, `BookPuzzleController`, `BookPuzzleUI` | Énigme du livre. Lettres mélangées, il faut former `CANDLE` (CHECK / RESET). Mauvais mot : voix et -10 s. Bon mot : le livre se ferme, `BookSolved = true`. |
| `CandlePuzzle`, `CandleInteractable` | Trois bougies, une bonne. Bloquées tant que le livre n'est pas résolu. Première erreur : voix qui rit. Deuxième : Game Over. Bonne bougie : le livre tombe. |
| `FallingBookReader` | Livre tombé : affiche le poème avec voix et halo doré. Échap fonctionne seulement à la fin de la voix. Puis `RoomDarknessManager.TurnOffRoom()`. |
| `RoomDarknessManager` | Éteint lumières et flammes, affiche les symboles ; `TurnOnRoom()` les rallume progressivement (mémorise ce qu'il a éteint). |
| `MemoryPuzzleSpawner`, `SymbolFloat` | Crée les 8 symboles en grille et les fait flotter doucement. |
| `MemorySymbol` | Un symbole : sélection par E, retour visuel, disparition une fois l'énigme résolue. |
| `MemoryPuzzleManager` | Ordre à respecter : Livre, Bougie, Sablier, Clé. Toute erreur : -10 s. Première erreur : remise à zéro ; deuxième : Game Over. Succès : événement `Solved`. |

### 5.5 Temps, fin de partie, ambiance
| Script | Rôle et fonctionnement |
|---|---|
| `GameTimer` | Chronomètre (`Total Time`, 120 s). `DeductTime(secondes)` pour les pénalités. À zéro : lance `WallsClosing`. |
| `TimeDanger` | 20 dernières secondes : lumières et ambiance virent au rouge, bords rouges, le chiffre clignote de plus en plus vite. S'arrête au Game Over. |
| `WallsClosing` | Temps écoulé : deux murs de pierre (générés par code) se referment avec tremblement et son, puis Game Over et voix finale. |
| `GameOverManager` | Affiche l'écran Game Over, bloque joueur et interactions, libère le curseur, gèle le temps. `Retry()` recharge la scène. |
| `VictoryScreen` | Écran de victoire une seule fois : image, temps de sortie (temps total moins temps restant), sablier animé, arrêt du chronomètre. R recharge la scène. |
| `GameAudio` | Créé automatiquement à chaque scène. Musique de fond en boucle (baisse pendant les voix), `PlayVoice(nom)` avec suppression du silence initial, blocage du joueur pendant l'introduction. |
| `HourglassFlip` | Le sablier de l'interface se retourne toutes les 3 secondes. |
| `FrameRateTester` | Touches 1 et 2 : 30 ou 144 images par seconde, pour tester l'indépendance de la cadence. |

### 5.6 Principes respectés
- **Un rôle par script** (avec quelques exceptions notées dans les limites).
- **Règles en C# simple** : `CodeLock`.
- **Événements** : `ItemAdded`, `Solved`, `Opening`, `Opened`.
- **Échouer bruyamment** : `Require.Field`.
- **Indépendant de la cadence** : `Time.deltaTime` et coroutines.

## 6. Points de test
| Point | Résultat | Remarque |
|---|---|---|
| Message seulement à moins de 2,5 m, disparaît si on détourne le regard | OK | |
| Porte verrouillée sans sa clé ; la petite clé n'ouvre pas la sortie | OK | |
| Appuyer plusieurs fois sur E ne casse pas l'animation | OK | Testé sur l'armoire |
| Mauvais code : remise à zéro ; bon code une seule fois | OK | |
| Victoire une seule fois, minuteur arrêté | OK | |
| Porte en 1 s à 30 et 144 images par seconde (touches 1 / 2) | OK | Même vitesse observée à l'œil |
| Champ vide dans l'Inspector : la Console nomme l'objet et le champ | OK | Testé avec CodeNote / codePanel ; tous les scripts n'ont pas cette vérification |
| Après R : pas de doublon, inventaire vide | OK | |

## 7. Vidéos de démonstration
Vidéo 1, partie complète (victoire) : (lien à ajouter)
Introduction, livre (mot CANDLE), bougies, poème, symboles, petite clé, armoire et note (code 7314), coffre, clé de sortie, porte, écran de victoire avec le temps.
https://drive.google.com/file/d/1OXffxpL8mGm9UkuJZf2opaVnHF-_5eWl/view?usp=sharing

Vidéo 2, points de test et défaite : (lien à ajouter)
Erreurs (mauvais mot, mauvais symbole, mauvais code), message à moins de 2,5 m, porte verrouillée sans clé, appuis répétés sur E, test à 30 et 144 images par seconde (touches 1 et 2), champ vide dans l'Inspector (erreur dans la Console), rechargement avec R, puis temps écoulé (rouge, murs qui se referment, Game Over)
https://drive.google.com/file/d/1z5g0N8d6PnHvAsgeN2zDcUcM-eG3UkyG/view?usp=drive_link

## 8. Bogues connus et limites
- Le code de la note ne peut être lu qu'une fois : un joueur qui l'oublie ne peut plus finir la partie.
- Certains scripts ont plusieurs rôles (par exemple `GameAudio` gère aussi le blocage pendant l'introduction).
- Une partie des scripts communique par appels directs ou par drapeaux statiques (`GameProgress`) au lieu d'événements.
- Seule la logique du code (`CodeLock`) est séparée dans une classe C# simple.
- La vérification des champs vides ne couvre pas tous les scripts.
- Les messages du jeu sont en anglais.
- Les avertissements d'ombres dans la Console (shadow atlas) sont sans conséquence.

## 9. Installation
1. Ouvrir le dossier avec Unity 6 (6000.6.9f1).
2. Ouvrir la scène `Assets/Scenes/MedievalRoom`.
3. Appuyer sur Play.
