# 🌊 Abyssal Cycle — Document de passation projet

> **Document destiné à une instance IA reprenant le projet.**
> Self-contained : tout le contexte nécessaire pour comprendre la vision, les mécaniques, l'architecture et l'état d'avancement.

**Date de création** : 2026-05-24
**Auteur du projet** : Arthur (modder solo)
**Type de projet** : Mod gameplay pour Subnautica 1
**Statut** : Phase de préparation, infrastructure en cours de setup
**Dernier pivot majeur (2026-05-25)** : abandon des 3 nouvelles créatures custom au profit d'un système Carcass Magnet sur charognards existants du jeu.

---

## 📑 Table des matières

1. [Contexte et motivation](#1-contexte-et-motivation)
2. [Vision et pilier de design](#2-vision-et-pilier-de-design)
3. [Mécaniques principales](#3-mécaniques-principales)
4. [Bestiaire détaillé](#4-bestiaire-détaillé)
5. [Système de cadavres](#5-système-de-cadavres)
6. [Narration et contenu PDA](#6-narration-et-contenu-pda)
7. [Architecture technique](#7-architecture-technique)
8. [Stack technologique](#8-stack-technologique)
9. [Pipeline de production](#9-pipeline-de-production)
10. [Roadmap par phases](#10-roadmap-par-phases)
11. [Organisation des fichiers](#11-organisation-des-fichiers)
12. [Conventions et règles](#12-conventions-et-règles)
13. [Risques et mitigations](#13-risques-et-mitigations)
14. [Positionnement qualitatif](#14-positionnement-qualitatif)
15. [État d'avancement actuel](#15-état-davancement-actuel)
16. [Décisions de design importantes](#16-décisions-de-design-importantes)
17. [Glossaire](#17-glossaire)

---

## 1. Contexte et motivation

### Qui
Arthur, modder solo, niveau débutant à intermédiaire en C# / Unity / Blender.

### Pourquoi ce projet
1. **Combler un manque écologique réel** dans Subnautica : les créatures ne meurent jamais, ne se mangent jamais entre elles. L'océan ne semble pas vivre de manière autonome.
2. **Apprentissage** : monter en compétences sur le dev gameplay, l'animation, le modding.
3. **Portfolio** : produire un livrable public démontrable pour de futures opportunités professionnelles.

### Pourquoi Subnautica 1 (et pas 2)
- Écosystème mod **mature et stable** (BepInEx, Nautilus, ECC Library tous bien documentés).
- Subnautica 2 est en Early Access : API mods mouvante, mods cassent à chaque patch.
- Plus de retours communauté et de tutoriels disponibles.

### Source des idées
- Recherche communautaire approfondie (Nolt feedback, Reddit, forums Unknown Worlds).
- Frustration commune identifiée : "les mods cassent souvent le ton du jeu officiel".
- Demandes très upvotées : "make the ocean more alive", "creatures with better AI", "ecological interactions".

---

## 2. Vision et pilier de design

### 🎯 Pilier fondamental (la règle d'or)

> **Le joueur n'est jamais l'instigateur de la mort. Il en est le témoin.**

Toute mécanique, tout contenu, toute décision doit renforcer ce principe. C'est ce qui distingue ce mod des mods qui ajoutent des armes ou des combats.

### Conséquences directes du pilier

- ❌ **Pas d'arme** ajoutée
- ❌ **Pas de système de chasse** pour le joueur
- ❌ **Pas de quête** "trouvez 5 cadavres"
- ❌ **Pas de menu/UI** dédié — tout est diégétique
- ❌ **Pas de cadavre de Leviathan** visible (trop iconique, banaliserait le jeu)
- ✅ **Toute mort vient des créatures entre elles**
- ✅ **Le joueur observe, déduit, comprend**
- ✅ **Tension par déduction** : voir un cadavre frais = comprendre qu'un prédateur est passé

### Critère ultime de qualité

> Est-ce que, 5 minutes après l'avoir installé, un joueur **oublie** que c'est un mod ?

C'est le test qui doit guider toutes les décisions. Si une feature attire l'attention sur "c'est moddé", elle est mauvaise.

### Ton à respecter

Subnautica a deux voix narratives distinctes :

1. **Alterra (PDA)** : clinique, corporate, légèrement sec/cynique. Quantifications fausses mais convaincantes. Exemples : "Assessment: Avoid.", "approximately 4 hours".
2. **Degasi (logs survivants)** : humain, fragmenté, parfois superstitieux. Inquiet, fragile, intime.

**Toute écriture dans le mod doit respecter strictement ces deux voix.** Ne jamais mélanger.

---

## 3. Mécaniques principales

Le mod ajoute **4 systèmes interconnectés** qui forment un écosystème cohérent :

### Système 1 — Cadavres dynamiques
Les créatures du jeu existant ont une chance de spawner mortes dans leur biome d'origine, avec un système de décomposition à 4 états.

### Système 2 — Carcass Magnet (charognards existants)
Système d'attraction qui modifie temporairement le comportement de créatures **déjà présentes dans le jeu** pour les faire venir consommer les cadavres. Charognards utilisés : **Cave Crawler, Bleeder, Sand Shark, Biter, Lava Lizard** (selon biome et état du cadavre). Aucune créature custom n'est ajoutée.

### Système 3 — Événements de "ghost kills"
Quand un cadavre frais spawn, il est précédé/accompagné de **signaux audio et visuels lointains** suggérant la prédation qui vient de se produire (cris, sang dispersé, trail directionnel).

### Système 4 — Loot écologique et PDA
Le joueur peut scanner les cadavres et charognards (entrées PDA enrichies), récupérer des matériaux (os, tissus) pour le craft existant, découvrir des logs narratifs disséminés.

### Interactions inter-systèmes

```
[Ghost Kill Event]
        ↓
[Fresh Corpse spawn] → [PDA scan disponible] → [Loot tissus/sang]
        ↓
[Carcass Magnet activé] → charognards existants attirés selon biome
        ↓
[État "Scavenged" après 5-20min] → [Loot différent] → autres charognards
        ↓
[État "Skeletal" après 20-60min] → [Loot os]
        ↓
[État "Vestige" après >1h] → [Despawn graduel]
```

---

## 4. Charognards utilisés

**Aucune créature custom**. Le mod réutilise des créatures existantes de Subnautica 1 en leur attribuant temporairement un comportement charognard via le système **Carcass Magnet** (voir Section 5).

### Pourquoi ce choix

- ✅ **Lore-friendly maximal** : révéler des comportements plausibles plutôt qu'ajouter des espèces
- ✅ **Pas de modeling/rigging custom** : économie de 1.5 à 2 mois
- ✅ **Pas de risque légal** ni d'extraction d'assets externes
- ✅ **Compatibilité parfaite** avec patchs Subnautica
- ✅ **Réduit le scope** sans réduire l'impact visuel (les cadavres restent la star)

### Charognards retenus (créatures SN1 existantes)

| Créature | Habitat naturel | Rôle charognard dans le mod |
|---|---|---|
| **Cave Crawler** | Floating Island, Jellyshroom Caves, grottes | Charognard de grottes et zones rocheuses, en petits groupes |
| **Bleeder** | Lost River, Lava Zones | Parasite/charognard dans biomes profonds, attaque les cadavres frais |
| **Sand Shark** | Grassy Plateaus, Sparse Reef, Dunes | Charognard opportuniste en zones sableuses |
| **Biter** | Bone Fields, Deep Grand Reef, Lost River | Charognard de meute dans abysses, agressif |
| **Lava Lizard** | Inactive/Active Lava Zone | Charognard rare des zones volcaniques |

### Faune passive autour des cadavres (effet visuel)

| Créature | Rôle | Biomes |
|---|---|---|
| **Peeper / Hoverfish (bancs)** | S'agglutinent autour des cadavres frais (Safe Shallows, Kelp Forest) | Surface |
| **Bladderfish** | Présence ambiante autour des squelettes | Surface |
| **Eyeye** | Décor vivant près des vestiges | Mid-deep |

### ⚠️ Note sur le Blighter

Le **Blighter** mentionné initialement appartient à **Subnautica: Below Zero** uniquement, pas à SN1. Remplacé par le **Biter** (équivalent SN1, comportement similaire).

### Comment chaque charognard est "détourné"

Aucune réécriture de l'AI existante. Le système Carcass Magnet :
1. Détecte les charognards compatibles dans un rayon autour du cadavre
2. Booste temporairement la priorité de leur `AttackAction` ou `FeedAction` existante vers le cadavre
3. Relâche le contrôle quand le cadavre change d'état ou despawn

Voir Section 7 (Architecture) pour le détail technique.
---

## 5. Système de cadavres

### Principe

À chaque chargement de cellule par Subnautica, un algorithme **déterministe** (seed basé sur la position de la cellule) décide si des cadavres doivent y spawner, lesquels, et dans quel état initial.

### Espèces cadavres retenues

**Surface / mid (biomes early-game)** :

| Espèce | Taille | Biomes spawn | Histoire racontée |
|---|---|---|---|
| **Peeper** | XS | Safe Shallows, Kelp Forest | Mort banale, prédation routine |
| **Hoverfish** | XS | Safe Shallows, Grassy Plateaus | Faune basse de chaîne |
| **Bladderfish** | S | Safe Shallows | Prédateur passe régulièrement |
| **Boomerang** | S | Kelp Forest, Grassy Plateaus | Prédation par Stalker/Sand Shark |
| **Sand Shark** | M | Grassy Plateaus, Sparse Reef | Tué par plus gros → Reapers à proximité |
| **Stalker** | M | Kelp Forest (rare) | Drame territorial |

**Deep / late-game (à valider en Phase 4, optionnel)** :

| Espèce | Taille | Biomes spawn | Histoire racontée |
|---|---|---|---|
| **Spinefish** | S | Lost River, Blood Kelp | Faune abyssale courante |
| **Eyeye** | XS | Grand Reef, Lost River | Présence ambiante mid-deep |
| **Magmarang** | S | Lava Zones | Cycle écologique volcanique |

**Espèces exclues volontairement** :
- ❌ Tous les Leviathans (Reaper, Ghost, Sea Dragon) : leur mort doit rester un événement narratif majeur
- ❌ Reefback adulte (idem)
- ⚠️ Reefback **juvénile** : easter egg ultra-rare (1% spawn) dans Grand Reef avec log narratif spécial

### 4 états de décomposition

| État | Durée (temps réel) | Caractéristiques visuelles | Loot | Charognards attirés |
|---|---|---|---|---|
| **Fresh** | 0-5 min | Corps intact, plaies sanglantes, sang dispersé | Tissus avancés | Charognards principaux selon biome |
| **Scavenged** | 5-20 min | Chair partiellement consommée, peau translucide, plaies vives | Tissus + bribes | Charognards + bancs passifs |
| **Skeletal** | 20-60 min | Squelette stylisé, os blancs cassés | Os | Charognards spécialisés (Cave Crawler, Biter) |
| **Vestige** | >1h | Os blanchis, semi-enterrés | Aucun | Aucun |

### Mapping charognards × biome × état

Référence centrale pour configurer le Carcass Magnet :

| Biome | Charognard principal (Fresh) | Charognard secondaire (Scavenged) | Squelettique |
|---|---|---|---|
| Safe Shallows | Bancs (Peeper, Hoverfish) | Bancs | — |
| Kelp Forest | **Stalker** (1-2 max, territorial) | Stalker + Cave Crawler (si grotte proche) | — |
| Grassy Plateaus | **Sand Shark** (1-2) | Sand Shark | — |
| Sparse Reef | **Sand Shark** | Sand Shark | — |
| Mushroom Forest | **Cave Crawler** (groupe 3-4) | Cave Crawler | — |
| Jellyshroom Caves | **Cave Crawler** | Cave Crawler | — |
| Blood Kelp | **Bleeder** (2-3) | Bleeder | — |
| Grand Reef | (faune profonde) | (faune profonde) | — |
| Bone Fields | **Biter** (meute 3-5) | Biter | Biter |
| Lost River | **Biter + Bleeder** | Biter | Biter |
| Inactive Lava Zone | **Lava Lizard** (1) | Lava Lizard | Lava Lizard |
| Active Lava Zone | **Lava Lizard** | Lava Lizard | Lava Lizard |

Au bout d'1h-2h totales, le cadavre despawn complètement.

### Système de pooling

- **Pool global** : 100 cadavres pré-instanciés au démarrage du jeu, désactivés
- Activate/deactivate selon proximité joueur (rayon 200m)
- **Despawn agressif** au-delà de 200m
- **Limite globale** : max 50 cadavres actifs simultanément
- Évite l'accumulation mémoire et les `Instantiate`/`Destroy` coûteux

### Événements ghost kills

Quand un cadavre **fresh** spawn dans la cellule chargée :

1. **T-30s** : son lointain de prédation (cri étouffé) joué dans la direction du futur cadavre
2. **T-15s** : particules de sang dispersées qui dérivent depuis la direction du "predator path"
3. **T-0** : spawn du cadavre fresh
4. **T+30s à T+3min** : si un gros prédateur (Reaper, Ghost) est nearby, il rôde autour du cadavre

### Variables contextuelles

Le PDA déduit le prédateur probable selon le biome :
- Kelp Forest → Stalker
- Grassy Plateaus → Sand Shark / Bonesharks
- Grand Reef / Blood Kelp → "unidentified large fauna" (sous-entendu Reaper/Ghost)

---

## 6. Narration et contenu PDA

### Entrées PDA — Comportement charognard des créatures existantes

Plutôt que des entrées sur de nouvelles créatures, le mod **enrichit les entrées PDA existantes** des charognards utilisés, en révélant leur comportement nécrophage. Le PDA "découvre" ce comportement après que le joueur ait observé X interactions avec des cadavres.

**Approche** : ajouter une **section supplémentaire** "4. Scavenging Behavior" aux entrées PDA existantes, sans modifier le contenu vanilla.

**Exemples de chutes (Assessment Update)** :

- **Stalker** : "Behavioral update: specimens observed feeding on conspecific remains. Cannibalistic scavenging confirmed."
- **Sand Shark** : "Behavioral update: opportunistic scavenging documented. Specimens locate carcasses through vibration sensing."
- **Cave Crawler** : "Behavioral update: pack scavenging recorded. Specimens prioritize skeletal matter over fresh tissue."
- **Bleeder** : "Behavioral update: parasitic specimens shift to detritivore feeding when host carcasses are available."
- **Biter** : "Behavioral update: previously assumed solely aggressive. Coordinated scavenging in groups of 3-5 observed."
- **Lava Lizard** : "Behavioral update: territorial scavenging confirmed. Specimens defend carcasses against conspecifics."

### Entrées PDA — États cadavres (4 modulaires)

Système de templates avec variables dynamiques :

- **Fresh Remains** : variables `{species_name}`, `{predator_inferred}`. Ton clinique, recommandation de prudence.
- **Scavenged Remains** : variables `{species_name}`, `{scavenger_present_nearby}`. Ton apaisé.
- **Skeletal Remains** : ton scientifique, justifie le loot d'os ("materials processing").
- **Bone Vestige** : ton "archéologique", indique l'ancienneté.

### Logs narratifs (5-7 disséminés)

**Log 1 — Alterra Dr. Yu** (Kelp Forest, près cadavre Stalker) :
> "Third Stalker carcass this week in sector 4-K. [...] Population's correcting itself. Or something's culling them."

**Log 2 — Degasi survivor** (Grassy Plateaus, près cadavre Sand Shark) :
> "Bart said the predators eat each other when they run out of fish. I didn't believe him until today."

**Log 3 — Alterra trophic report** :
> "The ecosystem is hungrier than it should be."

**Log 4 — Marguerit (Degasi)** (Grand Reef, près squelette) :
> "Marguerit says when something dies down here, it doesn't get buried. It gets distributed."

**Log 5 — Easter egg** (très rare, près cadavre Reefback juvénile) :
> "Something killed a juvenile Reefback. A juvenile. The bite pattern isn't in our database. We don't know what's down there yet."

### Distribution narrative par biome

| Biome | Cadavres | Logs |
|---|---|---|
| Safe Shallows | Peeper, Bladderfish | Aucun (préserve zone "safe") |
| Kelp Forest | Hoverfish, Stalker (rare) | Log 1 |
| Grassy Plateaus | Boomerang, Sand Shark | Logs 2 et 3 |
| Sparse Reef | Sand Shark | — |
| Blood Kelp | Squelettes seulement | Log 4 |
| Grand Reef | Sand Shark squelettes, Reefback juv (rare) | Log 5 (easter egg) |

### Règles d'écriture pour ajouts futurs

1. **Jamais nommer le prédateur explicitement** dans les logs Degasi (laisser deviner)
2. **Toujours quantifier** dans entrées Alterra ("4 hours", "1.2m bite radius") — précision bidon = réalisme
3. **Une chute par log** — la dernière ligne recadre ou inquiète
4. **Pas plus de 60 mots** par log court
5. **Personnages canon uniquement** (Marguerit, Bart, Paul Torgal pour Degasi)

---

## 7. Architecture technique

### Stack runtime

```
[Subnautica.exe]
       ↓
[BepInEx (Tobey's Pack)] ← mod loader
       ↓
[Plugins chargés] :
   - Nautilus (API helpers)
   - ECC Library 2.0 (creature framework)
   - AbyssalCycle.dll ← LE MOD
       ↓
[Hooks Harmony] sur méthodes Subnautica
       ↓
[Behaviors custom + AssetBundles custom]
```

### Architecture du code C#

```
AbyssalCycle/
├── Plugin.cs                          ← entry point BepInEx, init Harmony
│
├── Scavenging/                         ← système Carcass Magnet (charognards existants)
│   ├── CarcassMagnet.cs               ← MonoBehaviour attaché à chaque cadavre
│   ├── ScavengerRegistry.cs           ← config TechType → comportement par biome
│   ├── BiomeScavengerConfig.cs        ← ScriptableObject par biome
│   ├── PriorityBooster.cs             ← injection de priorité sur CreatureAction existantes
│   └── ScavengerObserver.cs           ← détecte interactions joueur → débloque PDA update
│
├── Corpses/                            ← système de cadavres
│   ├── CorpseManager.cs               ← singleton, orchestration
│   ├── CorpsePool.cs                  ← object pool
│   ├── CorpseSpawner.cs               ← spawn déterministe par cellule
│   ├── CorpseEntity.cs                ← MonoBehaviour attaché à chaque cadavre
│   ├── DecayStateController.cs        ← gère transitions entre 4 états
│   ├── DecayShader.cs                 ← contrôle paramètre shader decay
│   ├── DecayStates/
│   │   ├── IDecayState.cs             ← interface
│   │   ├── FreshState.cs
│   │   ├── ScavengedState.cs
│   │   ├── SkeletalState.cs
│   │   └── VestigeState.cs
│   └── CorpseSpecies.cs               ← config par espèce (Peeper, Stalker, etc.)
│
├── GhostKills/                         ← événements de prédation hors-écran
│   ├── GhostKillEvent.cs
│   ├── GhostKillAudio.cs
│   └── GhostKillParticles.cs
│
├── Spawning/                           ← logique de spawn
│   ├── BiomeSpawnConfig.cs            ← config data-driven par biome
│   ├── CellHasher.cs                  ← seed déterministe
│   └── SpawnDirector.cs               ← orchestrateur global
│
├── PDA/                                ← entrées PDA et logs
│   ├── PDAEntryRegistry.cs            ← registre via Nautilus
│   ├── DynamicPDAEntry.cs             ← templates avec variables
│   ├── ScavengingBehaviorPatch.cs     ← ajout section "Scavenging Behavior" aux entrées existantes
│   ├── Entries/
│   │   ├── CorpseStateEntries.cs
│   │   └── ScavengingUpdates/         ← updates pour chaque charognard
│   │       ├── StalkerScavenging.cs
│   │       ├── SandSharkScavenging.cs
│   │       ├── CaveCrawlerScavenging.cs
│   │       ├── BleederScavenging.cs
│   │       ├── BiterScavenging.cs
│   │       └── LavaLizardScavenging.cs
│   └── Logs/
│       ├── LogRegistry.cs
│       ├── AlterraStalkerLog.cs
│       ├── DegasiSandSharkLog.cs
│       ├── AlterraTrophicReport.cs
│       ├── MargueritBloodKelpLog.cs
│       └── ReefbackJuvenileLog.cs     ← easter egg
│
├── Audio/                              ← sound design
│   ├── AudioRegistry.cs
│   ├── PredationSounds.cs
│   └── ScavengerSounds.cs
│
├── Loot/                               ← items et craft
│   ├── BoneItem.cs                    ← nouveau matériau
│   ├── AdvancedTissueItem.cs
│   └── LootTables.cs                  ← qui drop quoi par état
│
└── Utils/
    ├── Logger.cs                       ← wrapper sur BepInEx Logger
    ├── AssetLoader.cs                  ← chargement AssetBundles async
    ├── PerfMonitor.cs                  ← profiling custom
    └── HarmonyPatches/                 ← patches sur méthodes Subnautica
        ├── LargeWorldStreamerPatch.cs ← hook sur load cellules
        └── PDAScannerPatch.cs         ← hook sur scan
```

### Principes d'architecture

1. **Un composant par comportement** (jamais de "MegaScript" qui fait tout)
2. **Configuration data-driven** : ScriptableObjects pour les paramètres (spawn rates, decay timings)
3. **Pooling systématique** dès qu'un objet est instancié plus de 5 fois
4. **Object lifecycle propre** : toujours `OnDisable` qui clean coroutines, events, references
5. **LateUpdate pour overrides d'animation** (sinon Animator écrase)
6. **Pas de `GameObject.Find` en runtime** (uniquement au démarrage + cache)
7. **Reflection cachée** : tous les `FieldInfo`/`MethodInfo` en static au premier appel

### Budgets de performance cibles

| Métrique | Limite |
|---|---|
| Allocations par frame | <1 KB |
| Coût CPU scripts custom | <0.5 ms / frame |
| Mémoire ajoutée totale | <200 MB |
| GameObjects custom simultanés | <200 |
| Draw calls supplémentaires | <30 |

---

## 8. Stack technologique

### Outils de développement

| Outil | Version | Usage |
|---|---|---|
| Subnautica | Steam (Mac) | Jeu cible |
| BepInEx (Tobey's Pack) | latest | Mod loader |
| Nautilus | latest | API modding |
| ECC Library 2.0 | latest | Creature framework |
| UnityExplorer | latest | Debug runtime |
| Unity Editor | **2019.4.36f1** (strict) | Build AssetBundles |
| Blender | 4.0+ | Modeling, rigging |
| Rodin AI | en ligne | Génération 3D |
| .NET SDK | 8.0+ | Build C# |
| Mono | latest | Runtime .NET Framework sur Mac |
| Visual Studio Code ou Rider | latest | IDE C# |
| Git | latest | Versioning |
| ILSpy | latest | Décompilation (alternative dnSpy sur Mac) |
| AssetRipper | latest | Extraction assets Unity (alternative AssetStudio sur Mac) |

### Frameworks et patterns

- **Harmony** pour patcher des méthodes Subnautica
- **ScriptableObjects** pour la configuration
- **Object Pool pattern** pour les cadavres et entités fréquentes
- **State Machine** pour les états de décomposition
- **Event-driven** pour les ghost kills et interactions

---

## 9. Pipeline de production

### Pipeline 3D (créatures et cadavres)

```
[Prompt Rodin AI]
       ↓
[Mesh brut .obj/.glb]
       ↓
[Import Blender]
       ↓
[Cleanup topology (decimate, retopo léger)]
       ↓
[Import squelette donor (Boneshark/Crabsnake) via AssetRipper]
       ↓
[Adaptation positions bones]
       ↓
[Ajout bones custom (jaw flaps, whiskers, mandibules)]
       ↓
[Weight painting (auto + corrections manuelles)]
       ↓
[Export FBX]
       ↓
[Import projet Unity 2019.4.36f1]
       ↓
[Configuration AssetBundle name]
       ↓
[Build AssetBundles (menu custom)]
       ↓
[Copie vers 04_Mod_Source/AbyssalCycle/AssetBundles/]
       ↓
[Chargement runtime via Nautilus + ECC Library]
```

### Pipeline états de décomposition

Pour chaque espèce de cadavre :

```
[Mesh créature vivante (extrait via AssetRipper)]
       ↓
[Prompt Rodin État 1: Fresh] → mesh état 1
       ↓
[Prompt Rodin État 2: Scavenged, input = état 1] → mesh état 2
       ↓
[Prompt Rodin État 3: Skeletal, input = état 2] → mesh état 3
       ↓
[Prompt Rodin État 4: Vestige, input = état 3] → mesh état 4
```

Cascade pour cohérence visuelle inter-états.

### Pipeline code

```
[Édition VSCode/Rider]
       ↓
[dotnet build]
       ↓
[Copie auto du .dll vers BepInEx/plugins/AbyssalCycle/] (via target MSBuild)
       ↓
[Lancement Subnautica]
       ↓
[Test in-game + UnityExplorer (F7)]
       ↓
[Lecture logs BepInEx/LogOutput.log]
       ↓
[Itération]
       ↓
[git commit + push (1× par jour minimum)]
```

---

## 10. Roadmap par phases

**Référence détaillée** : voir `AbyssalCycle_Roadmap.md` dans le même dossier.

### Synthèse

| Phase | Nom | Durée | Livrable |
|---|---|---|---|
| 0 | Apprentissage fondamentaux | 2-3 sem | Compétences C#, Unity, Blender, BepInEx |
| 1 | Setup technique | 1-2 sem | Projet C# qui build et hello world en jeu |
| 2 | Premier cadavre + Carcass Magnet (POC) | 2 sem | Cadavre Peeper Kelp Forest + Stalkers attirés |
| 3 | Système cadavres complet (4 états + shader + pooling) | 3-4 sem | Tous les états, transitions, ghost kills |
| 4 | Extension biomes + tous charognards | 2-3 sem | 6 espèces cadavres × 5 charognards × tous biomes |
| 5 | Narration & PDA (logs + Scavenging Behavior updates) | 2 sem | Tous textes intégrés |
| 6 | Polish audio & visuel | 2-3 sem | Sons, particules, shaders |
| 7 | Performance & stabilité | 1-2 sem | <5% impact FPS, stable longue durée |
| 8 | Release & post-launch | 2-4 sem + maint. | Mod publié sur Nexus |

**Total** : **3-5 mois** à 10-15h/semaine (révisé après pivot du 2026-05-25).

### Points de décision critiques

- **Fin Phase 2** : si le Carcass Magnet ne fonctionne pas après 3 semaines (Stalkers refusent d'attaquer les cadavres), pivoter vers un système de **spawn ponctuel forcé** (spawn de charognards près des cadavres au lieu d'attirer les existants).
- **Fin Phase 4** : pause obligatoire de 1 semaine avant d'attaquer la narration.

---

## 11. Organisation des fichiers

### Arborescence sur disque (macOS)

```
~/Documents/AbyssalCycle/
├── 00_Documentation/
│   ├── AbyssalCycle_Roadmap.md
│   ├── PROJECT_HANDOFF.md              ← CE FICHIER
│   ├── DesignDoc.md                    ← à créer (PDA, logs, design détaillé)
│   ├── ChangeLog.md
│   └── Notes/
│
├── 01_Research/
│   ├── Subnautica_Decompiled/          ← code source extrait via ILSpy
│   ├── References/                     ← screenshots, refs visuelles
│   └── ModExamples/                    ← code d'autres mods inspirants
│
├── 02_Assets_Source/
│   ├── Rodin_Outputs/                  ← .obj/.glb bruts Rodin
│   ├── Blender_Files/                  ← .blend
│   ├── Textures/                       ← .png, .tga
│   └── Sounds/                         ← .wav, .ogg
│
├── 03_Unity_Project/                    ← projet Unity 2019.4.36f1
│   └── AbyssalCycle_Assets/
│
├── 04_Mod_Source/                       ← LE code C# (repo Git)
│   ├── AbyssalCycle.sln
│   ├── AbyssalCycle/
│   ├── AssetBundles/                   ← bundles compilés
│   ├── .gitignore
│   ├── README.md
│   └── LICENSE
│
├── 05_Build_Output/                     ← .dll prêts
│
├── 06_Game_Working_Copy/                ← symlink → install Subnautica
│
└── 07_Backups/                          ← snapshots manuels
```

### Subnautica installation (Mac)

```
~/Library/Application Support/Steam/steamapps/common/Subnautica/
├── Subnautica.app/
│   └── Contents/Resources/Data/Managed/
│       ├── Assembly-CSharp.dll          ← code principal du jeu
│       ├── Assembly-CSharp-firstpass.dll
│       └── UnityEngine.*.dll
├── BepInEx/
│   ├── core/                            ← BepInEx core
│   ├── plugins/
│   │   ├── Nautilus/
│   │   ├── ECCLibrary/
│   │   ├── UnityExplorer/
│   │   └── AbyssalCycle/                ← LE MOD (copié par build)
│   └── LogOutput.log                    ← logs runtime
```

### Backup obligatoire

```
~/Library/Application Support/Steam/steamapps/common/Subnautica_VANILLA/
```
→ Copie intacte du jeu avant tout modding, pour pouvoir restaurer.

---

## 12. Conventions et règles

### Nommage C#

- **Classes** : `PascalCase` (`CarrionEel`, `CorpseManager`)
- **Méthodes** : `PascalCase` (`SpawnCorpse`, `UpdateDecayState`)
- **Variables locales/params** : `camelCase` (`spawnPosition`, `decayTimer`)
- **Champs privés** : `_camelCase` ou `camelCase` (cohérence à fixer)
- **Constantes** : `UPPER_SNAKE_CASE`
- **Namespaces** : `AbyssalCycle.{module}` (ex: `AbyssalCycle.Creatures.CarrionEel`)

### Conventions Git

- **Branches** :
  - `main` : versions stables uniquement
  - `dev` : développement courant
  - `feature/xxx` : nouvelles features
  - `fix/xxx` : bugfixes
- **Commits** : phrase à l'impératif, courte
  - ✅ "Add Carrion Eel base prefab"
  - ✅ "Fix decay timer not resetting on pool reuse"
  - ❌ "stuff"
- **Push** : minimum 1× par jour de travail

### Règles de code

1. **Pas de code commenté laissé en place** — soit on supprime, soit on commit avec note explicite
2. **Pas de `Debug.Log` en release** — utiliser un Logger custom avec niveau configurable
3. **Try/catch** uniquement aux frontières (chargement asset, parsing config). Pas dans la logique métier.
4. **Pas de magic numbers** — constantes nommées ou config ScriptableObject
5. **Un fichier = une classe publique principale**

### Règles de design

1. **Toute feature doit passer le test du pilier** ("Le joueur n'est jamais l'instigateur")
2. **Toute UI/marker ajouté = red flag** — diégétique par défaut
3. **Tout texte ajouté = ton Alterra ou Degasi**, jamais "voix neutre"
4. **Toute créature ajoutée = niche écologique claire** (qui mange quoi, où, quand)

---

## 13. Risques et mitigations

### Risque 1 — Abandon à mi-parcours (30% probabilité)

**Mitigation** :
- Structurer pour avoir un livrable publiable dès la fin de Phase 3
- MVP minimal = Carrion Eel + cadavres Peeper dans Kelp Forest
- Publier en "early access" même incomplet vaut mieux qu'abandonner sans rien

### Risque 2 — Performance dégradée

**Mitigation** :
- Object pooling systématique
- Tests profiler dès Phase 3
- Budgets perf stricts (voir section 7)
- LOD comportemental (désactiver scripts >50m)

### Risque 3 — Conflit avec mise à jour Subnautica

**Mitigation** :
- Préférer `[HarmonyPostfix]` à `[HarmonyPrefix]`
- Éviter de patcher méthodes "fragiles" (peu documentées)
- Maintenir un changelog de compatibilité par version

### Risque 4 — Rodin produit des meshes inutilisables

**Mitigation** :
- Garder Phase 2 avec 1 semaine de buffer
- Apprendre du modeling Blender minimal de secours
- Itérations multiples possibles sur Rodin

### Risque 5 — Burn-out

**Mitigation** :
- Pause obligatoire d'1 semaine entre Phase 4 et Phase 5
- Plafond strict : 15h/semaine
- Régularité > intensité

### Risque 6 — Limitations macOS

**Mitigation** :
- Documentation des alternatives (ILSpy, AssetRipper)
- Si possible, accès à un PC Windows pour les outils Windows-only
- Test final sur Windows (Steam) pour valider compatibilité

---

## 14. Positionnement qualitatif

### Cible

**Tier B+ confirmé**, potentiel Tier A- si exécution parfaite.

### Comparaison écosystème mod Subnautica

| Tier | Exemples | Downloads typiques |
|---|---|---|
| S — Infrastructure | Nautilus, Vehicle Framework | 500k-2M+ |
| A — Mods massifs (équipes) | Return of the Ancients, Deextinction | 100k-500k |
| **B — Mods solo aboutis et polished** ⬅️ **CIBLE** | Customized Storage, ECC creatures | **30k-150k** |
| C — Mods QoL fonctionnels bruts | la plupart Nexus | 5k-30k |
| D — Mods amateurs | beaucoup d'abandons | 500-5k |

### Espérance de popularité

| Scénario | Probabilité | Downloads à 6 mois | Downloads à 2 ans |
|---|---|---|---|
| Excellent | 15% | 50k-100k | 200k+ |
| Bon | 35% | 15k-40k | 80k-150k |
| Correct | 35% | 3k-12k | 20k-50k |
| Limité | 15% | 500-3k | 5k-15k |

**Espérance** : ~25k à 6 mois, ~80k à 2 ans, note 4.3/5.

### Leviers d'amplification

1. **Page Nexus excellente** (1 semaine d'investissement)
2. **Angle "lore-friendly" comme USP marketing**
3. **Timing de sortie** (éviter post-update Subnautica, éviter décembre)

---

## 15. État d'avancement actuel

### ✅ Fait

- [x] Recherche utilisateur (frustrations communauté Subnautica)
- [x] Définition de la vision et du pilier de design
- [x] ~~Design des 3 créatures custom~~ → **Pivot 2026-05-25** : système Carcass Magnet sur charognards existants
- [x] Sélection des charognards existants (Cave Crawler, Bleeder, Sand Shark, Biter, Lava Lizard)
- [x] Mapping biome × charognard × état de cadavre
- [x] Design du système de cadavres (4 états)
- [x] Sélection des 6 espèces cadavres (surface) + 3 deep optionnelles
- [x] Rédaction des entrées PDA (états cadavres + Scavenging Behavior updates)
- [x] Rédaction des 5 logs narratifs principaux
- [x] Définition de l'architecture technique
- [x] Choix du stack (BepInEx + Nautilus + ECC Library + Rodin)
- [x] Roadmap complète sur 9 phases
- [x] Plan de mitigation des risques
- [x] Prompts Rodin pour créatures et états cadavres (test Stalker fait)
- [x] Guide setup infrastructure (parties 1-8)

### 🚧 En cours / À faire immédiat

- [ ] Setup de l'infrastructure technique (parties 1-8 du guide setup)
- [ ] Création de l'arborescence `~/Documents/AbyssalCycle/`
- [ ] Backup de Subnautica vanilla
- [ ] Installation BepInEx + Nautilus + ECC Library
- [ ] Premier "Hello World" du mod (Plugin.cs minimal qui log au démarrage)

### ⏳ Phases futures

- Phase 0 : apprentissage fondamentaux
- Phase 1+ : développement effectif

---

## 16. Décisions de design importantes

### Décisions prises (et leur raison)

1. **Subnautica 1, pas 2** → écosystème mod plus mature, Subnautica 2 trop instable en EA
2. **Pivot 2026-05-25 : aucune créature custom** → réutilisation exclusive de charognards existants (Cave Crawler, Bleeder, Sand Shark, Biter, Lava Lizard) via système Carcass Magnet. Raison : lore-friendly maximal, scope réaliste, pas de risques techniques/légaux liés au modeling/rigging de nouvelles créatures.
3. **Réutilisation des meshes existants pour cadavres** → économie temps, cohérence visuelle parfaite
4. **Pas de Leviathans en cadavres** → préserver leur impact narratif
5. **Reefback juvénile en easter egg** → récompenser exploration sans banaliser
6. **Système modulaire PDA avec variables** → 4 textes au lieu de 24
7. **Pooling de 100 cadavres** → équilibre entre densité et perf
8. **Pas d'extraction d'assets Subnautica 2** → risques légaux (DMCA), techniques (incompatibilité Unity/URP) et éthiques. Inspiration uniquement via références publiques.
9. **Rodin AI pour 3D (cadavres uniquement)** → permet d'atteindre qualité pro sans 6 mois de Blender
10. **Pas de système de combat ajouté** → respect absolu du pilier de design
11. **Pas de fast-travel, pas de map** → respect ton Subnautica original
12. **Loot écologique léger** (os, tissus) → justification diégétique du scan, pas d'OP
13. **Enrichissement PDA des créatures existantes** (section "Scavenging Behavior") plutôt que nouvelles entrées → cohérence narrative, sentiment de "découverte" du joueur

### Décisions à prendre plus tard

- Mode multijoueur (Subnautica Nitrox) : compatibilité ? (probablement non par défaut)
- Localisation : FR/EN obligatoires, autres langues optionnelles
- Voice-over Alterra : si oui, choix entre TTS, freelance, ou enregistrement personnel
- Cycle jour/nuit : certains charognards plus actifs la nuit ? (à valider via tests)

### Décisions rejetées explicitement

- ❌ Cadavres de joueurs morts (briserait l'unicité du joueur en monde)
- ❌ Système d'élevage / domestication (off-pillier)
- ❌ Nouvelles armes ou outils offensifs (off-pillier)
- ❌ Cadavres infinis sans despawn (mémoire, perf)
- ❌ Cadavres scriptés à des positions fixes (manque organique)
- ❌ Notifications pop-up "new corpse nearby" (anti-diégétique)

---

## 17. Glossaire

### Termes techniques

- **AssetBundle** : format Unity pour packager des assets (modèles, textures, sons) chargeables runtime
- **BepInEx** : framework de mod loading pour jeux Unity
- **Behavior Tree** : structure d'IA hiérarchique (Subnautica utilise un système d'`Action` priorisées)
- **Boids** : algorithme de simulation de banc (cohésion, alignement, séparation)
- **Cloth simulation** : simulation physique de tissu (Unity Cloth component)
- **Decompile** : extraire le code source lisible à partir d'un .dll compilé
- **ECC Library** : framework Nautilus simplifiant la création de créatures custom
- **Geometry Nodes** : système procédural Blender pour générer de la géométrie
- **Harmony** : bibliothèque de patching runtime pour méthodes C#
- **IK (Inverse Kinematics)** : système d'animation où la position finale détermine les rotations intermédiaires
- **LateUpdate** : callback Unity exécuté après tous les Updates de la frame (utilisé pour override animations)
- **LOD (Level of Detail)** : version simplifiée d'un asset pour les rendus lointains
- **Mecanim** : système d'animation Unity (Animator Controller)
- **Mesh** : structure 3D (vertices, edges, faces)
- **Nautilus** : API moderne pour mods Subnautica (anciennement SMLHelper)
- **Object Pool** : pattern de réutilisation d'objets pré-instanciés
- **PBR (Physically Based Rendering)** : matériaux 3D modernes avec albédo/normal/metallic/roughness
- **Postfix / Prefix (Harmony)** : code injecté après / avant une méthode patchée
- **Rigging** : création d'un squelette d'animation sur un mesh
- **ScriptableObject** : asset Unity contenant des données configurables hors scène
- **Weight painting** : association de vertices à des bones pour la déformation animée

### Termes Subnautica/lore

- **Alterra** : corporation interstellaire propriétaire de l'Aurora (vaisseau crashé)
- **Aurora** : vaisseau-mère crashé sur 4546B, lieu de départ du joueur
- **Bart Torgal** : survivant Degasi, scientifique
- **Biome** : zone écologique du jeu (Safe Shallows, Kelp Forest, Grand Reef, etc.)
- **Boomerang** : poisson pacifique commun
- **Boneshark** : prédateur mid-game agressif
- **Crabsnake** : créature aggressive vivant dans les Jellyshroom Caves
- **Cyclops** : grand sous-marin habitable (late game)
- **Degasi** : expédition précédente crashée sur 4546B (Paul, Bart, Marguerit)
- **Ghost Leviathan** : Leviathan abyssal
- **Grassy Plateaus** : biome mid-shallow, herbes hautes
- **Hoverfish** : petit poisson pacifique
- **Kelp Forest** : biome de surface avec algues géantes, habité par Stalkers
- **Leviathan** : créature géante apex (5 espèces dans le jeu)
- **Marguerit Maida** : survivante Degasi, ex-mercenaire, badass
- **PDA** : Personal Data Assistant — interface IA du joueur, narratrice principale
- **Peeper** : petit poisson pacifique, base de la chaîne alimentaire
- **Prawn Suit** : exosquelette d'exploration profonde
- **Reaper Leviathan** : Leviathan apex emblématique du jeu
- **Reefback** : créature géante pacifique avec corail sur le dos
- **Safe Shallows** : biome de départ, peu profond, sûr
- **Sand Shark** : prédateur de la Grassy Plateaus
- **Seamoth** : petit sous-marin solo
- **Stalker** : prédateur de la Kelp Forest, joueur avec objets métalliques
- **4546B** : planète où se déroule Subnautica

### Termes du mod

- **Abyssal Cycle** : nom du mod
- **Carcass Magnet** : système qui attire/détourne le comportement des charognards existants vers les cadavres
- **Fresh / Scavenged / Skeletal / Vestige** : 4 états de décomposition
- **Ghost Kill** : événement de prédation simulée hors-écran (cri + particules + spawn cadavre)
- **Scavenging Behavior (PDA)** : section additionnelle injectée dans les entrées PDA existantes des charognards, débloquée par observation
- **Pilier de design** : règle d'or "le joueur n'est jamais l'instigateur de la mort"

### Termes charognards SN1

- **Cave Crawler** : petit charognard de grottes et zones rocheuses (Floating Island, Jellyshroom Caves)
- **Bleeder** : parasite/charognard des biomes profonds (Lost River, Lava Zones)
- **Biter** : poisson agressif de meute (Bone Fields, Deep Grand Reef, Lost River)
- **Lava Lizard** : reptile des zones volcaniques
- **Blighter** : ⚠️ créature de Subnautica: Below Zero, **PAS dans SN1** — ne pas utiliser

---

## 📞 Pour une IA reprenant ce projet

### Comment t'orienter
1. **Lire ce document en entier** avant toute action
2. Vérifier l'état réel des fichiers dans `~/Documents/AbyssalCycle/`
3. Lire le `ChangeLog.md` pour les évolutions depuis cette passation
4. Lire la roadmap `AbyssalCycle_Roadmap.md` pour les phases
5. Consulter le `DesignDoc.md` pour les textes PDA complets (si créé)

### Principes à garder absolument
- **Le pilier de design est sacré** : pilier de design = "le joueur n'est jamais l'instigateur de la mort"
- **Le ton Alterra/Degasi doit être respecté** dans toute écriture
- **L'angle "indiscernable d'officiel" est l'USP** du mod
- **Performance et stabilité** sont aussi importantes que les features
- **Solo project** : ne pas suggérer d'ajouts massifs qui exploseraient le scope

### Approche recommandée par défaut
- Demander à Arthur **dans quelle phase il est** avant de proposer du code
- Préférer des réponses **structurées avec checklist**
- Toujours **expliquer le "pourquoi"** d'une décision technique
- Tenir le scope serré : **résister à l'envie d'ajouter des features**
- Sur les questions d'apprentissage : **niveau débutant à intermédiaire**, expliquer sans être condescendant

### Style de réponse préféré par Arthur
- Structuré avec headers et tableaux
- Honnête sur les limites et risques
- Concret avec exemples / code / chiffres
- Toujours proposer 2-3 options de prochaine étape à la fin

---

**Fin du document de passation.**

Version : 1.1
Dernière mise à jour : 2026-05-25 (pivot Carcass Magnet)
