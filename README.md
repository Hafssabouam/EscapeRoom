# Escape Room médiévale (Projet 1)

Unity 6 (6000.6.9f1), URP. Scène : MedievalRoom.

## Commandes
| Touche | Action |
|---|---|
| Souris | Regarder |
| Déplacement (touches du contrôleur FPS) | Marcher |
| E | Interagir (à moins de 2,5 m) |
| Échap | Fermer le livre, le poème ou le digicode |
| R | Recommencer (écran de victoire) |
| F1 / F2 | Test à 30 / 144 images par seconde |

## Comment jouer
1. Écouter l'introduction.
2. Ouvrir le livre et retrouver le mot.
3. Choisir la bonne bougie.
4. Lire le poème du livre tombé.
5. Choisir les symboles dans le bon ordre.
6. Prendre la petite clé (SmallKey).
7. Ouvrir l'armoire cachée dans la bibliothèque et lire la note.
8. Entrer le code au coffre (digicode).
9. Prendre la clé de sortie (ExitKey).
10. Ouvrir la porte et sortir.

## Solutions (pour le correcteur)
Mot : CANDLE. Symboles : Book, Candle, Hourglass, Key. Code : 7314.

## Scripts principaux
- Interactor + IInteractable : un seul script joueur pour tous les objets.
- Door : armoire et porte de sortie (enum Locked, Closed, Opening, Open).
- Inventory (Dictionary, événement ItemAdded) + InventoryHUD.
- CodeLock (C# simple) + Keypad + KeypadButton.
- GameTimer, GameOverManager, ExitZone, VictoryScreen.

## Bogues connus et limites
- Certains scripts ont plusieurs rôles (GameAudio gère aussi le blocage pendant l'introduction).
- Une partie des scripts communique par appels directs ou drapeaux statiques (GameProgress) au lieu d'événements.
- Seule la logique du code (CodeLock) est séparée dans une classe C# simple.
- La vérification des champs vides de l'Inspector ne couvre pas tous les scripts.
- (Ajouter ici les problèmes trouvés pendant les tests.)

## Points de test (à remplir après essai)
| Point | Résultat | Remarque |
|---|---|---|
| Message seulement à moins de 2,5 m, disparaît si on détourne le regard | à tester | |
| Porte verrouillée sans sa clé ; la petite clé n'ouvre pas la sortie | à tester | |
| Appuyer plusieurs fois sur E ne casse pas l'animation | à tester | |
| Mauvais code : remise à zéro ; bon code une seule fois | à tester | |
| Victoire une seule fois, minuteur arrêté | à tester | |
| Porte en 1 s à 30 et 144 images par seconde (F1 / F2) | à tester | |
| Champ vide dans l'Inspector : la Console nomme l'objet et le champ | à tester | |
| Après R : pas de doublon, inventaire vide | à tester | |
