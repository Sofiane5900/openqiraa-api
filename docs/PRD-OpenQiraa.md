# PRD — Lecteur fuṣḥā (nom de travail : Qira'a)

30 déc. 2026 · @Sufyan — v2 (alignée sur le code existant, SQL Server, Auth0, pas d'Azure)

## 1. Vision

**Qira'a est un lecteur gratuit, en français, pour apprendre l'arabe fuṣḥā en lisant de vrais livres libres.** Chaque mot est marqué selon ton niveau, tout ce que tu marques alimente ta banque de mots, et tes flashcards sont créées à partir des phrases que tu as lues.

**Objectifs**

| Objectif | Indicateur | Cible V1 |
| --- | --- | --- |
| Le produit sert vraiment à son créateur | Jours d'utilisation par semaine | 5 jours sur 7 pendant 3 mois |
| On lit de vrais textes | Passages lus par utilisateur et par semaine | 10 et plus |
| Le vocabulaire grandit | Mots passés au statut « connu » par mois | 150 et plus |
| Le projet démontre un niveau entreprise | Pipeline de tests vert à chaque commit, couverture du Domain et de l'Application, logs structurés | Couverture 80 % et plus, 3 niveaux de tests (unitaires, intégration), logs exploitables |

Le produit a deux finalités assumées : un outil utile pour apprendre l'arabe, et un projet de référence en .NET et en architecture logicielle propre.

La V1 tourne la boucle complète : **lire → marquer → réviser → voir sa progression**, avec l'import des livres par l'administrateur (moi).

## 2. Problème et utilisateurs

Les outils existants obligent à jongler entre plusieurs apps, et aucun n'est pensé pour un francophone qui apprend la fuṣḥā.

| Outil | Ce qui manque |
| --- | --- |
| Anki | Les mots sont révisés hors contexte ; on ne les recroise pas assez dans des textes |
| LingQ | Il faut trouver et importer ses textes soi-même ; payant ; rien de spécifique à l'arabe (racines, voyelles courtes) |
| Vocabulle | Centré sur le vocabulaire d'un cursus ; pas de lecture libre de livres |

**Personas**

| Persona | Profil | Besoin principal |
| --- | --- | --- |
| L'étudiant autonome (persona principal) | Francophone, A1 à B1, étudie seul ou en cours du soir | Lire des textes à son niveau et retenir le vocabulaire sans jongler entre trois apps |
| L'apprenant d'héritage | Comprend un dialecte, ne lit pas la fuṣḥā | Passer à la lecture de l'arabe standard |
| L'administrateur de contenu | Moi | Importer des livres libres, vérifier l'analyse des mots, publier les passages |

## 3. Périmètre

**Dans la V1**

- Comptes utilisateurs gérés par Auth0 (inscription, connexion, réinitialisation).
- Bibliothèque de livres libres, découpés en passages (les « histoires »).
- Import de livres par l'administrateur, avec analyse automatique des mots.
- Lecteur avec marquage des mots en pointillés selon leur statut.
- Dictionnaire arabe-français intégré au lecteur.
- Banque de mots personnelle.
- Flashcards créées depuis la banque, avec révision espacée.
- Tableau de bord de progression (dont la courbe des mots connus par jour).
- Suppression du compte et des données personnelles.

**Hors V1**

- Journal personnel.
- Import de textes par les utilisateurs (PDF, pages web).
- Audio et synthèse vocale.
- Application mobile native (le site sera responsive).
- Fonctions sociales, classements, partage.
- Toute IA générative.

## 4. Exigences fonctionnelles — lecture

Priorités : **M** = indispensable en V1, **S** = souhaitable en V1.

### E1 — Authentification et compte (déléguée à Auth0)

| ID | User story | Critères d'acceptation | Prio |
| --- | --- | --- | --- |
| AUTH-1 | En tant que visiteur, je crée un compte et me connecte | Inscription et connexion via Auth0 (e-mail / mot de passe, vérification d'e-mail par Auth0) ; l'API valide les jetons JWT : émetteur, audience, expiration, signature | M |
| AUTH-2 | En tant qu'utilisateur, je reste connecté entre deux visites | Session et renouvellement du jeton gérés côté Auth0 / frontend ; l'API reste sans état | M |
| AUTH-3 | En tant qu'utilisateur, je supprime mon compte et toutes mes données | Suppression définitive de la banque de mots, des flashcards et des statistiques sous 30 jours ; confirmation demandée ; le compte Auth0 est supprimé séparément | M |
| AUTH-4 | En tant qu'administrateur, j'accède aux fonctions d'administration | Permission `write:definitions` (claim `permissions`) exigée par la policy `CanWriteDefinitions` ; les routes protégées renvoient 403 aux autres | M |
| AUTH-5 | En tant qu'utilisateur, je réinitialise mon mot de passe oublié | Géré par Auth0 (courriel de réinitialisation) | M |
| AUTH-6 | En tant que propriétaire, je protège les endpoints | Protection anti-force brute côté Auth0 ; limitation de débit sur les endpoints sensibles de l'API | S |

### E2 — Bibliothèque

| ID | User story | Critères d'acceptation | Prio |
| --- | --- | --- | --- |
| LIB-1 | En tant qu'utilisateur, je parcours les livres disponibles | Liste avec titre, auteur, niveau estimé, nombre de passages, couverture | M |
| LIB-2 | En tant qu'utilisateur, je vois quelle part d'un livre je comprends déjà | Pourcentage de mots connus affiché sur chaque livre et chaque passage, calculé sur les lemmes | M |
| LIB-3 | En tant qu'utilisateur, je filtre par niveau et par catégorie | Filtres combinables ; tri par « le plus adapté à mon niveau » | S |
| LIB-4 | En tant qu'utilisateur, je reprends ma lecture là où je l'avais laissée | Dernier passage lu mémorisé par livre ; bouton « Continuer » | M |
| LIB-5 | En tant qu'utilisateur, je vois la source et la licence de chaque livre | Auteur, éditeur d'origine, licence et lien affichés sur la fiche du livre | M |

### E3 — Import de livres (administration)

| ID | User story | Critères d'acceptation | Prio |
| --- | --- | --- | --- |
| IMP-1 | En tant qu'admin, j'importe un livre au format texte ou EPUB | Fichier stocké ; livre créé au statut « En analyse » ; la page d'import répond en moins de 2 s | M |
| IMP-2 | En tant qu'admin, le livre est découpé et analysé en arrière-plan | Découpage en chapitres puis en passages de 150 à 400 mots ; chaque mot reçoit lemme, racine, catégorie et vocalisation ; traitement en arrière-plan, sans bloquer l'application | M |
| IMP-3 | En tant qu'admin, je suis l'avancement et les erreurs de l'analyse | Statuts En analyse, Prêt à relire, Publié, Échec ; message d'erreur lisible ; relance possible | M |
| IMP-4 | En tant qu'admin, je corrige l'analyse d'un mot avant publication | Modifier le lemme, la racine ou la vocalisation d'une occurrence ; option « appliquer à toutes les occurrences » | S |
| IMP-5 | En tant qu'admin, je renseigne la licence avant de publier | Publication impossible sans licence ni source | M |
| IMP-6 | En tant qu'admin, j'importe un PDF | Hors V1 : l'extraction du texte arabe depuis un PDF est peu fiable (ordre des lettres, ligatures) | — |

### E4 — Lecteur

| ID | User story | Critères d'acceptation | Prio |
| --- | --- | --- | --- |
| READ-1 | En tant qu'utilisateur, je lis un passage en arabe, de droite à gauche | Police arabe lisible, taille réglable, interligne confortable | M |
| READ-2 | En tant qu'utilisateur, je vois chaque mot marqué selon son statut | Statuts du domaine déjà en place : Nouveau, En cours 1 à 4, Connu, Ignoré. Nouveau : pointillés bleus ; En cours : pointillés jaunes de plus en plus pâles ; Connu et Ignoré : sans marque | M |
| READ-3 | En tant qu'utilisateur, je touche ou survole un mot pour voir sa fiche | Traduction, racine, lemme, catégorie grammaticale ; affichage en moins de 200 ms | M |
| READ-4 | En tant qu'utilisateur, je change le statut d'un mot depuis sa fiche | Boutons Nouveau, 1, 2, 3, 4, Connu, Ignorer ; raccourcis clavier 1 à 4, K et X ; le statut s'applique au lemme, donc à toutes ses formes dans tous les livres | M |
| READ-5 | En tant qu'utilisateur, je choisis l'affichage des voyelles courtes | Trois modes : partout, seulement sur les mots non connus, jamais | M |
| READ-6 | En tant qu'utilisateur, je marque toute la page comme lue | Bouton « Page terminée » : les mots restants en Nouveau passent en Connu (option désactivable) ; statistiques mises à jour | S |
| READ-7 | En tant qu'utilisateur, j'affiche la traduction d'une phrase | Traduction de phrase seulement si elle existe dans le livre source ; sinon le bouton n'apparaît pas | S |

## 5. Exigences fonctionnelles — vocabulaire et progression

### E5 — Banque de mots

| ID | User story | Critères d'acceptation | Prio |
| --- | --- | --- | --- |
| BANK-1 | En tant qu'utilisateur, chaque mot dont je change le statut entre dans ma banque | Une entrée par lemme et par utilisateur ; date d'ajout, statut, nombre de rencontres | M |
| BANK-2 | En tant qu'utilisateur, je consulte et filtre ma banque | Filtres par statut, par racine, par date ; recherche en arabe (avec ou sans voyelles) et en français | M |
| BANK-3 | En tant qu'utilisateur, je vois ma banque regroupée par racines | Vue « Racines » : chaque racine avec ses mots connus et en cours | S |
| BANK-4 | En tant qu'utilisateur, je vois dans quelles phrases j'ai rencontré un mot | Fiche du mot : les 5 dernières phrases rencontrées, avec lien vers le passage | M |
| BANK-5 | En tant qu'utilisateur, le compteur de rencontres augmente quand je lis | Chaque passage terminé incrémente le compteur des lemmes qu'il contient, une fois par passage | M |
| BANK-6 | En tant qu'utilisateur, j'exporte ma banque | Export CSV compatible Anki | S |

### E6 — Dictionnaire

| ID | User story | Critères d'acceptation | Prio |
| --- | --- | --- | --- |
| DICT-1 | En tant qu'utilisateur, j'obtiens la traduction française d'un lemme | Dictionnaire arabe-français sous licence libre, chargé en base ; plusieurs sens possibles, le plus fréquent en premier | M |
| DICT-2 | En tant qu'utilisateur, je cherche un mot dans le dictionnaire hors lecture | Recherche par forme arabe, par racine ou par mot français | S |
| DICT-3 | En tant qu'utilisateur, j'ajoute ma propre traduction à un mot | Traduction personnelle prioritaire sur celle du dictionnaire, visible seulement par moi | M |

### E7 — Flashcards

| ID | User story | Critères d'acceptation | Prio |
| --- | --- | --- | --- |
| CARD-1 | En tant qu'utilisateur, une flashcard est créée quand un mot passe en « En cours » | Carte créée automatiquement (option désactivable) ; recto : le mot dans la phrase où je l'ai rencontré, le mot surligné ; verso : traduction, racine, lemme | M |
| CARD-2 | En tant qu'utilisateur, je révise les cartes du jour | File du jour ; 4 réponses (À revoir, Difficile, Bien, Facile) ; prochaine date calculée par un algorithme de répétition espacée | M |
| CARD-3 | En tant qu'utilisateur, le statut du mot suit mes révisions | Plusieurs « Bien » ou « Facile » d'affilée font monter le statut ; un « À revoir » le fait redescendre ; règle paramétrable | M |
| CARD-4 | En tant qu'utilisateur, la phrase de la carte change d'une révision à l'autre | Si le mot a été rencontré dans plusieurs phrases, la carte en tire une différente à chaque fois | S |
| CARD-5 | En tant qu'utilisateur, je crée une carte à la main | Depuis la fiche d'un mot ou depuis la banque | S |

### E8 — Tableau de bord

| ID | User story | Critères d'acceptation | Prio |
| --- | --- | --- | --- |
| DASH-1 | En tant qu'utilisateur, je vois mes chiffres clés | Mots connus, mots en cours, cartes à réviser aujourd'hui, passages lus cette semaine | M |
| DASH-2 | En tant qu'utilisateur, je vois l'évolution de mon vocabulaire | Courbe du nombre de mots connus par jour sur 30, 90 et 365 jours ; données fournies par les instantanés quotidiens (`DailyVocabularyProgress`, job déjà commencé) | M |
| DASH-3 | En tant qu'utilisateur, je vois ma régularité | Calendrier des jours de lecture et de révision ; pas de pénalité en cas de jour manqué | S |
| DASH-4 | En tant qu'utilisateur, on me suggère le prochain passage à lire | Le passage où je connais entre 90 et 98 % des mots et qui contient le plus de mes mots en cours | M |
| DASH-5 | En tant qu'utilisateur, je vois mes mots connus par catégorie | Répartition verbes, noms, adjectifs, particules (d'après la catégorie du lemme) ; nombre de racines couvertes ; clic sur une catégorie → la liste filtrée dans la banque | M |
| DASH-6 | En tant qu'utilisateur, je vois une projection de mon niveau | À mon rythme des 30 derniers jours, date estimée pour atteindre chaque palier de vocabulaire ; paliers indicatifs, paramétrables | S |

## 6. Exigences non fonctionnelles

| Domaine | Exigence | Comment on la vérifie |
| --- | --- | --- |
| Performance | Ouverture d'un passage en moins de 1 s ; fiche d'un mot en moins de 200 ms ; changement de statut en moins de 300 ms | Tests de charge, mesures |
| Fiabilité de l'import | Un traitement répété ne crée pas de doublon (idempotent) ; 3 tentatives, puis l'import est mis de côté avec son erreur | Tests d'intégration sur l'import |
| Sécurité | Validation des JWT Auth0 (émetteur, audience, expiration) ; HTTPS partout ; secrets hors du code (user-secrets en dev, variables d'environnement) ; analyse des dépendances (Dependabot) | Revue de configuration, tests d'autorisation |
| Isolation des données | Un utilisateur ne voit jamais la banque d'un autre | Tests d'autorisation automatisés sur chaque endpoint |
| RGPD | Données minimales (e-mail côté Auth0, banque de mots, statistiques) ; export et suppression du compte | Fonctions d'export et de suppression testées |
| Arabe et RTL | Affichage droite-gauche correct, y compris dans les interfaces mixtes français-arabe ; recherche insensible aux voyelles courtes, à la hamza et aux variantes d'alif (normalisation) | Tests unitaires sur la normalisation ; revue visuelle |
| Accessibilité | Navigation au clavier dans le lecteur ; contrastes suffisants pour les pointillés ; taille du texte réglable | Audit automatisé et revue manuelle |
| Observabilité | Logs structurés (Serilog, en place) : une ligne par requête, une ligne par action métier, erreurs avec contexte | Relecture des logs |
| Qualité du code | Couverture de 80 % et plus sur Domain et Application ; commits conventionnels ; branches protégées | Pipeline CI, couverture |

## 7. Contraintes techniques

**Imposé** (en place dans le code)

- API en ASP.NET Core, architecture en couches : `OpenQiraa.Domain`, `OpenQiraa.Application`, `OpenQiraa.Infrastructure`, `OpenQiraa.Api`.
- Base de données : **SQL Server** (EF Core, conteneur Docker en développement).
- Authentification déléguée à **Auth0** : l'API valide les JWT ; l'autorisation fine par policies (claim `permissions`).
- Conteneurs Docker (`docker-compose` pour l'environnement local : API + SQL Server).
- Tests sur trois niveaux : unitaires (Shouldly, Moq), intégration API (Testcontainers SQL Server + `WebApplicationFactory`).

**À décider au fil du projet** (chacun avec une note de décision, ADR)

- L'hébergement de production (conteneurs Docker ; pas d'Azure — hébergeur à choisir, ou local).
- Le stack du frontend et du lecteur RTL.
- Le composant d'analyse linguistique des mots arabes (lemme, racine, voyelles).
- Le dictionnaire arabe-français sous licence libre.
- L'algorithme de répétition espacée.
- Un pipeline CI (GitHub Actions) si l'on veut le « pipeline vert » de l'objectif qualité.

## 8. Jalons

Chaque jalon se termine par une démo utilisable en local (`docker-compose up`). Chaque story est livrée avec ses tests, en tranches verticales.

Dans chaque jalon, les tranches sont numérotées dans l'ordre des dépendances : **la prochaine chose à faire est toujours la première tranche non terminée.** Une tranche terminée est marquée ✅.

1. **J0 — Squelette marchant** ✅ *(terminé en déc. 2026)*
    - La tranche verticale Lemma de bout en bout : domaine riche et testé, `GET /api/lemmas/{id}`, `PUT /definition` (policy admin), `PUT /status`, SQL Server dans Docker, Serilog, gestion globale des exceptions, 125 tests.
    - Optionnel : health check, pipeline CI.
2. **J1 — Bibliothèque** ✅ : un livre ajouté à la main, LIB-1, LIB-5.
    - ✅ 1. Entités `Book`, `Publisher`, `BookLevel` + migration ; `GET /api/books` avec filtre de niveau (LIB-1).
    - 2. ✅ `GET /api/books/{id}` : la fiche du livre — publisher, licence, auteur d'origine (LIB-5). Pattern identique à `GetLemmaDetails`.
    - 3. ✅ `POST /api/books` sous la policy admin : l'ajout manuel d'un livre.
    - Terminé quand : tu parcours la bibliothèque et tu ouvres la fiche d'un livre, avec un vrai livre dedans.
3. **J2 — Lecteur et banque de mots** : corpus pré-analysé, READ-1 à 4, BANK-1, 2, DICT-1, 3, LIB-2, LIB-4. Le frontend démarre ici (connexion Auth0 incluse).
    - ✅ Déjà en place : le changement de statut d'un mot par lemme (`PUT /lemmas/{id}/status` = READ-4) et la banque qui se remplit à chaque marquage (`UserLemma` = BANK-1).
    - 1. Le modèle du corpus : entité `Passage` (un livre → des passages ordonnés) et la façon de rattacher les mots d'un passage aux lemmes. Le socle de tout le jalon, et la plus grosse décision de modélisation du projet.
    - 2. Lire un passage : `GET /api/books/{id}/passages/{n}` — le texte et le statut de chaque mot pour l'utilisateur (READ-1, READ-2).
    - 3. Le dictionnaire ar-fr : source sous licence libre, chargement, traduction d'un lemme (DICT-1). La fiche du mot en dépend (READ-3).
    - 4. La banque filtrable : liste des mots de l'utilisateur, filtres par statut et par racine (BANK-2). Peut avancer en parallèle de la tranche 3.
    - 5. Les traductions personnelles, prioritaires sur le dictionnaire (DICT-3).
    - 6. Le pourcentage de compréhension d'un livre et d'un passage (LIB-2), puis le filtre par catégorie (LIB-3).
    - 7. Reprendre sa lecture : dernier passage lu mémorisé par livre, bouton « Continuer » (LIB-4).
    - 8. Le frontend démarre : lecteur RTL avec les mots en pointillés, fiche du mot au clic, changement de statut, connexion Auth0 (READ-1 à 4 visibles).
    - Terminé quand : tu lis un passage, tu vois la traduction d'un mot et ta banque se remplit.
4. **J3 — Import automatique** : IMP-1 à 3 et 5.
    - Terminé quand : 5 livres importés et publiés sans toucher à la base à la main.
5. **J4 — Révisions** : CARD-1 à 3, BANK-4, 5, READ-5.
    - Terminé quand : tu révises chaque jour avec des cartes issues de tes lectures.
6. **J5 — Tableau de bord et finitions** : DASH-1, 2, 4, 5, AUTH-3 (avant d'ouvrir à d'autres utilisateurs). L'instantané quotidien des mots connus (`DailyVocabularyProgress` + son job) est déjà commencé.
    - Terminé quand : la V1 est utilisable au quotidien.
7. **Après la V1** : les stories « S », puis le journal, l'audio et l'import par les utilisateurs.

**Fenêtre de mars 2027** : J1 et J2 sont visés avant le démarrage du poste en mars 2027. J3 à J5 se poursuivent ensuite ; c'est un choix de périmètre assumé, pas un échec.

## 9. Risques et questions ouvertes

**Risques**

| Risque | Impact | Parade |
| --- | --- | --- |
| Erreurs de l'analyse automatique des mots (lemme, racine, voyelles) | Mots mal regroupés, mauvaise traduction | Écran de relecture admin (IMP-4) ; garder la forme d'origine à côté de l'analyse |
| Peu de textes libres de niveau intermédiaire | Trou entre contes pour enfants et classiques difficiles | Commencer par StoryWeaver et Hindawi ; écrire ou faire écrire des textes intermédiaires sous licence libre |
| Licences mal vérifiées | Retrait de contenu, problème juridique | Champ licence obligatoire (IMP-5) ; liste des livres validée avant publication |
| Analyse linguistique dépendante d'un composant externe | Import bloqué ou analyse de mauvaise qualité | Corpus pré-analysé pour les premiers jalons ; intégration ensuite, derrière une interface remplaçable |
| Dépendance à Auth0 (service externe) | Si Auth0 change de tarif ou de conditions, la connexion est impactée | JWT standards, l'API ne stocke aucun secret d'authentification ; migration vers une auth maison possible sans toucher au domaine |
| Complexité trop grande pour un projet solo | Projet abandonné avant la V1 | Jalons courts, chacun démontrable en local ; pas de découpage au-delà de l'architecture en couches |

**Questions ouvertes**

- Où héberger la V1 (hébergeur conteneurisé, machine perso, ou local seulement) ?
- Quel stack pour le frontend et le lecteur RTL ?
- Quelle taille de passage donne la meilleure expérience de lecture ? À tester entre 150 et 400 mots.
- Quelles éditions numériques des textes religieux reprendre, et sous quelles conditions ?
- Quels paliers de vocabulaire par niveau pour la projection (DASH-6) ?

## 10. État de la mise en œuvre (déc. 2026)

Snapshot pour situer le PRD par rapport au code — à mettre à jour à chaque jalon.

**En place**

- Architecture en couches `Domain` / `Application` / `Infrastructure` / `Api`.
- Domaine : `Root`, `Lemma`, `Word`, `UserLemma`, `LemmaStatus` (Nouveau, En cours 1-4, Connu, Ignoré), `ArabicAlphabet` (validation des lettres et harakats), `DailyVocabularyProgress`.
- Endpoints : `GET /api/lemmas/{id}`, `PUT /api/lemmas/{id}/definition` (204/404/400, policy `CanWriteDefinitions`), `PUT /api/lemmas/{id}/status` (204/404/400, lié à l'utilisateur courant).
- Auth0 : validation JWT, `ICurrentUser`, policy `write:definitions`.
- Serilog (logs structurés + une ligne par requête), gestionnaire global d'exceptions (DomainException → 400).
- Job en cours : instantanés quotidiens des mots connus par utilisateur (`BackgroundService`, `TimeProvider` injectable).
- Tests : 109 unitaires Domain (Shouldly), 1 unitaire Application (Moq), 10 intégration API (Testcontainers SQL Server).

**Pas encore commencé**

- Entités `Book` / `Passage` et tout le contenu (J1).
- Dictionnaire, flashcards, tableau de bord (endpoints + UI).
- Le frontend en entier.
- L'import de livres.
