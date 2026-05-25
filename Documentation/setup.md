Voici le guide complet de setup, étape par étape, pour avoir une infrastructure pro prête à coder.

# 🛠 Guide complet — Setup infrastructure Abyssal Cycle

> Temps total estimé : **4-6 heures** (à étaler sur 1-2 jours)
> Système : macOS (tu es sur Darwin)

---

## ⚠️ Avertissement important — macOS

Subnautica modding est **majoritairement Windows-first**. Tu peux modder sur Mac mais avec des compromis :

- **Subnautica tourne sur macOS** via la version Steam Mac.
- **BepInEx supporte macOS** (Tobey's Pack inclut macOS).
- **Unity Editor tourne sur macOS** sans souci.
- **Blender tourne sur macOS** sans souci.
- ⚠️ **dnSpy ne tourne PAS sur macOS** (Windows only). Alternative : **ILSpy** (ou **dotPeek** via Wine).
- ⚠️ **AssetStudio** (Windows only) → Alternative : **AssetRipper** (cross-platform).

**Recommandation forte** : si tu as un PC Windows accessible, utilise-le pour le modding. Sinon, ce guide adapte tout pour macOS.

---

## 📦 PARTIE 1 — Comptes et installations préliminaires

### 1.1 — Créer les comptes nécessaires

- [ ] **Compte Nexus Mods** (gratuit) — https://www.nexusmods.com/
  - Sert à : télécharger les mods de base, publier ton mod à terme
- [ ] **Compte GitHub** (gratuit) — https://github.com/
  - Sert à : versioning du code, partage, portfolio
- [ ] **Compte Discord** + rejoindre serveur "Subnautica Modding"
  - Indispensable pour avoir de l'aide rapide

### 1.2 — Installer Steam et Subnautica

- [ ] **Steam** — https://store.steampowered.com/about/
- [ ] **Subnautica** acheté et installé via Steam
  - Note l'emplacement d'installation. Sur Mac, par défaut :
    `~/Library/Application Support/Steam/steamapps/common/Subnautica/`

### 1.3 — Faire une copie de sauvegarde de Subnautica

**CRITIQUE** : avant de modder, dupliquer le dossier du jeu.

```bash
cp -R ~/Library/Application\ Support/Steam/steamapps/common/Subnautica \
      ~/Library/Application\ Support/Steam/steamapps/common/Subnautica_VANILLA
```

→ Ça te permet de revenir à un état propre si tu casses tout.

---

## 🧰 PARTIE 2 — Installer les outils de développement

### 2.1 — .NET SDK (indispensable)

Subnautica utilise **.NET Framework 4.7.2**. Pour Mac, installe le **.NET SDK** récent qui supporte les builds .NET Framework via Mono.

- [ ] Télécharger : https://dotnet.microsoft.com/download
- [ ] Installer la version **.NET 8 SDK** (ou plus récente)
- [ ] Vérifier en terminal :
```bash
dotnet --version
```

### 2.2 — Mono (pour builds .NET Framework sur Mac)

- [ ] Installer via Homebrew :
```bash
brew install --cask mono-mdk
```

Si Homebrew pas installé :
```bash
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
```

### 2.3 — IDE pour C#

Choisis **un** des deux :

#### Option A — JetBrains Rider (recommandé, payant mais gratuit pour usage perso jusqu'à un certain seuil)
- [ ] Télécharger : https://www.jetbrains.com/rider/
- [ ] **Avantages** : excellent support C#, debug intégré, refactoring puissant
- [ ] **Inconvénient** : payant après période d'essai (compte étudiant = gratuit)

#### Option B — Visual Studio Code + extensions C# (gratuit)
- [ ] Télécharger : https://code.visualstudio.com/
- [ ] Installer les extensions :
  - **C# Dev Kit** (Microsoft)
  - **C#** (Microsoft)
  - **NuGet Gallery**
  - **GitLens**
- [ ] **Avantages** : gratuit, léger
- [ ] **Inconvénient** : moins puissant pour gros projets C#

**Mon conseil** : commence avec VSCode, passe à Rider si tu sens des limitations.

### 2.4 — Git

- [ ] Vérifier installation (déjà présent sur Mac normalement) :
```bash
git --version
```
- [ ] Sinon installer : `brew install git`
- [ ] Configurer :
```bash
git config --global user.name "Ton Nom"
git config --global user.email "ton@email.com"
```

### 2.5 — Unity Hub + Unity 2019.4.36f1

**CRITIQUE** : il faut **exactement** la version Unity utilisée par Subnautica pour les AssetBundles.

- [ ] Télécharger Unity Hub : https://unity.com/download
- [ ] Dans Unity Hub → onglet "Installs" → "Install Editor" → "Archive"
- [ ] Lien direct vers anciennes versions : https://unity.com/releases/editor/archive
- [ ] Installer **Unity 2019.4.36f1** (Long Term Support)
- [ ] Modules à ajouter pendant l'install : aucun obligatoire, mais inclure "Documentation"

### 2.6 — Blender

- [ ] Télécharger : https://www.blender.org/download/
- [ ] Version recommandée : **Blender 4.0+**
- [ ] Au premier lancement, configurer :
  - Préférences → Add-ons → Activer "Import-Export: FBX format" (normalement déjà activé)

### 2.7 — Outils de reverse engineering (macOS-compatible)

- [ ] **ILSpy** (lecture de code décompilé) — alternative à dnSpy
  - Télécharger : https://github.com/icsharpcode/ILSpy/releases
  - Version Avalonia (cross-platform) ou ILSpyCmd
- [ ] **AssetRipper** (extraction assets Unity) — alternative à AssetStudio
  - Télécharger : https://github.com/AssetRipper/AssetRipper/releases
  - Choisir la version macOS

### 2.8 — Rodin AI (génération 3D)

- [ ] Créer un compte sur la plateforme Rodin
- [ ] Vérifier les crédits / quota gratuit
- [ ] Tester avec un prompt simple pour valider le compte

---

## 🎮 PARTIE 3 — Installer les composants modding Subnautica

### 3.1 — BepInEx (Tobey's Pack)

C'est le **mod loader** principal.

- [ ] Aller sur : https://www.nexusmods.com/subnautica/mods/1108
- [ ] Télécharger "Tobey's BepInEx Pack for Subnautica"
- [ ] Lire la doc d'install **attentivement** (spécifique macOS)
- [ ] Extraire dans le dossier Subnautica (PAS dans le vanilla, dans la copie de travail)
- [ ] Lancer Subnautica une fois → vérifier qu'il se lance normalement → vérifier que le dossier `BepInEx/` contient des logs dans `BepInEx/LogOutput.log`

### 3.2 — Nautilus

C'est l'**API de modding** principale.

- [ ] Page : https://www.nexusmods.com/subnautica/mods/1262
- [ ] Télécharger la dernière version
- [ ] Extraire le contenu dans `Subnautica/BepInEx/plugins/Nautilus/`
- [ ] Relancer Subnautica → vérifier les logs `LogOutput.log` → tu dois voir "Nautilus loaded"

### 3.3 — ECC Library 2.0

Pour la création de créatures custom.

- [ ] Page : https://www.nexusmods.com/subnautica/mods/1457
- [ ] Télécharger version "BepInEx - Nautilus"
- [ ] Extraire dans `Subnautica/BepInEx/plugins/ECCLibrary/`
- [ ] Relancer Subnautica → vérifier les logs

### 3.4 — UnityExplorer (debug runtime)

Indispensable pour inspecter le jeu en live.

- [ ] Page : https://www.nexusmods.com/subnautica/mods/521 (ou via GitHub)
- [ ] Version "BepInEx 5 IL2CPP" ou "Mono" selon Subnautica (Mono pour Subnautica 1)
- [ ] Extraire dans `Subnautica/BepInEx/plugins/UnityExplorer/`
- [ ] En jeu : touche `F7` ouvre l'inspecteur

---

## 📁 PARTIE 4 — Organisation des répertoires

### 4.1 — Arborescence de travail recommandée

Crée cette structure sur ton Mac :

```
~/Documents/AbyssalCycle/
├── 00_Documentation/
│   ├── AbyssalCycle_Roadmap.md           ← (déjà créé)
│   ├── DesignDoc.md                       ← design narratif/PDA
│   ├── ChangeLog.md                       ← versions du mod
│   └── Notes/                             ← tes notes perso
│
├── 01_Research/
│   ├── Subnautica_Decompiled/             ← code source extrait via ILSpy
│   ├── References/                        ← screenshots, refs visuelles
│   └── ModExamples/                       ← code d'autres mods inspirants
│
├── 02_Assets_Source/
│   ├── Rodin_Outputs/                     ← .obj/.glb bruts de Rodin
│   ├── Blender_Files/                     ← .blend en cours d'édition
│   │   ├── CarrionEel.blend
│   │   ├── Ossivore.blend
│   │   └── Sablefin.blend
│   ├── Textures/                          ← .png, .tga sources
│   └── Sounds/                            ← .wav, .ogg sources
│
├── 03_Unity_Project/                       ← projet Unity 2019.4.36f1
│   └── (généré par Unity Hub)
│
├── 04_Mod_Source/                          ← LE code C# du mod (repo Git)
│   ├── AbyssalCycle.sln
│   ├── AbyssalCycle/
│   │   ├── AbyssalCycle.csproj
│   │   ├── Plugin.cs                      ← entry point BepInEx
│   │   ├── Creatures/
│   │   │   ├── CarrionEel/
│   │   │   ├── Ossivore/
│   │   │   └── Sablefin/
│   │   ├── Corpses/
│   │   │   ├── CorpseManager.cs
│   │   │   ├── CorpsePool.cs
│   │   │   └── DecayStates/
│   │   ├── Spawning/
│   │   ├── PDA/
│   │   │   ├── PDAEntries.cs
│   │   │   └── Logs/
│   │   ├── Audio/
│   │   └── Utils/
│   ├── AssetBundles/                      ← bundles compilés
│   ├── .gitignore
│   ├── README.md
│   └── LICENSE
│
├── 05_Build_Output/                        ← .dll compilés prêts à installer
│
├── 06_Game_Working_Copy/                   ← LIEN symbolique vers Subnautica modé
│
└── 07_Backups/                             ← snapshots manuels critiques
```

### 4.2 — Commandes pour créer la structure

Copie-colle dans Terminal :

```bash
cd ~/Documents
mkdir -p AbyssalCycle/{00_Documentation/Notes,01_Research/{Subnautica_Decompiled,References,ModExamples},02_Assets_Source/{Rodin_Outputs,Blender_Files,Textures,Sounds},03_Unity_Project,04_Mod_Source,05_Build_Output,07_Backups}
```

- [ ] Déplacer ton `AbyssalCycle_Roadmap.md` actuel :
```bash
mv ~/Documents/Tools/AbyssalCycle_Roadmap.md ~/Documents/AbyssalCycle/00_Documentation/
```

### 4.3 — Lien symbolique vers le jeu

Pour accéder rapidement au dossier Subnautica modé depuis ton projet :

```bash
ln -s ~/Library/Application\ Support/Steam/steamapps/common/Subnautica \
      ~/Documents/AbyssalCycle/06_Game_Working_Copy
```

---

## 🔧 PARTIE 5 — Setup du projet C# (le mod)

### 5.1 — Créer le projet

Dans Terminal :

```bash
cd ~/Documents/AbyssalCycle/04_Mod_Source
dotnet new classlib -n AbyssalCycle -f netstandard2.0
cd AbyssalCycle
```

### 5.2 — Configurer `AbyssalCycle.csproj`

Édite le fichier `AbyssalCycle.csproj` pour qu'il ressemble à :

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net472</TargetFramework>
    <AssemblyName>AbyssalCycle</AssemblyName>
    <RootNamespace>AbyssalCycle</RootNamespace>
    <LangVersion>latest</LangVersion>
    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>
  </PropertyGroup>

  <ItemGroup>
    <Reference Include="Assembly-CSharp">
      <HintPath>../../06_Game_Working_Copy/Subnautica.app/Contents/Resources/Data/Managed/Assembly-CSharp.dll</HintPath>
      <Private>False</Private>
    </Reference>
    <Reference Include="Assembly-CSharp-firstpass">
      <HintPath>../../06_Game_Working_Copy/Subnautica.app/Contents/Resources/Data/Managed/Assembly-CSharp-firstpass.dll</HintPath>
      <Private>False</Private>
    </Reference>
    <Reference Include="UnityEngine">
      <HintPath>../../06_Game_Working_Copy/Subnautica.app/Contents/Resources/Data/Managed/UnityEngine.dll</HintPath>
      <Private>False</Private>
    </Reference>
    <Reference Include="UnityEngine.CoreModule">
      <HintPath>../../06_Game_Working_Copy/Subnautica.app/Contents/Resources/Data/Managed/UnityEngine.CoreModule.dll</HintPath>
      <Private>False</Private>
    </Reference>
    <Reference Include="BepInEx">
      <HintPath>../../06_Game_Working_Copy/BepInEx/core/BepInEx.dll</HintPath>
      <Private>False</Private>
    </Reference>
    <Reference Include="0Harmony">
      <HintPath>../../06_Game_Working_Copy/BepInEx/core/0Harmony.dll</HintPath>
      <Private>False</Private>
    </Reference>
    <Reference Include="Nautilus">
      <HintPath>../../06_Game_Working_Copy/BepInEx/plugins/Nautilus/Nautilus.dll</HintPath>
      <Private>False</Private>
    </Reference>
  </ItemGroup>

  <!-- Copie automatique du DLL après build -->
  <Target Name="CopyToGame" AfterTargets="Build">
    <Copy SourceFiles="$(TargetPath)"
          DestinationFolder="../../06_Game_Working_Copy/BepInEx/plugins/AbyssalCycle/" />
  </Target>
</Project>
```

**Vérifier** : les chemins HintPath correspondent à ton install Subnautica. Sur Mac, le chemin contient `.app/Contents/Resources/Data/Managed/`. Ajuste si différent.

### 5.3 — Créer le `Plugin.cs` (entry point)

Crée le fichier `04_Mod_Source/AbyssalCycle/Plugin.cs` :

```csharp
using BepInEx;
using HarmonyLib;

namespace AbyssalCycle
{
    [BepInPlugin(MyGuid, PluginName, VersionString)]
    [BepInDependency("com.snmodding.nautilus")]
    public class Plugin : BaseUnityPlugin
    {
        private const string MyGuid = "com.yourname.abyssalcycle";
        private const string PluginName = "Abyssal Cycle";
        private const string VersionString = "0.1.0";

        private static readonly Harmony Harmony = new Harmony(MyGuid);

        private void Awake()
        {
            Logger.LogInfo($"{PluginName} v{VersionString} loading...");

            // Patches Harmony automatiques
            Harmony.PatchAll();

            Logger.LogInfo($"{PluginName} loaded successfully.");
        }
    }
}
```

### 5.4 — Premier build de test

Dans Terminal :

```bash
cd ~/Documents/AbyssalCycle/04_Mod_Source/AbyssalCycle
dotnet build
```

Si tout va bien :
- Le `.dll` est généré dans `bin/Debug/`
- Il est copié automatiquement dans `06_Game_Working_Copy/BepInEx/plugins/AbyssalCycle/`

Lance Subnautica → vérifie le log `BepInEx/LogOutput.log` → tu dois voir "Abyssal Cycle v0.1.0 loading..."

🎉 **Tu as ton premier mod fonctionnel.**

---

## 🔄 PARTIE 6 — Setup Git

### 6.1 — Initialiser le repo

```bash
cd ~/Documents/AbyssalCycle/04_Mod_Source
git init
```

### 6.2 — Créer `.gitignore`

Crée `04_Mod_Source/.gitignore` :

```
# Build
bin/
obj/
*.user
*.suo

# IDE
.vs/
.vscode/
.idea/
*.swp

# OS
.DS_Store
Thumbs.db

# Logs
*.log

# Secrets
*.secret
.env

# Large binaries (à versionner via Git LFS si besoin)
*.unitypackage
*.assetbundle
```

### 6.3 — Créer `README.md` minimal

```markdown
# Abyssal Cycle

A lore-friendly ecological expansion for Subnautica.

Adds dynamic creature corpses, scavengers, and off-screen predation events
to enhance the underwater ecosystem.

## Status
🚧 Early development

## Installation
*(coming soon)*

## Credits
- Built with [Nautilus](https://github.com/SubnauticaModding/Nautilus)
- 3D assets generated with Rodin AI
```

### 6.4 — Premier commit

```bash
git add .
git commit -m "Initial project setup"
```

### 6.5 — Connecter à GitHub

- [ ] Sur GitHub, créer un repo **privé** (le passer en public quand prêt) nommé `AbyssalCycle`
- [ ] Suivre les instructions GitHub pour push :

```bash
git remote add origin git@github.com:tonusername/AbyssalCycle.git
git branch -M main
git push -u origin main
```

---

## 🎨 PARTIE 7 — Setup projet Unity (pour AssetBundles)

### 7.1 — Créer le projet

- [ ] Ouvrir Unity Hub
- [ ] "New Project" → 3D template → version **2019.4.36f1**
- [ ] Nom : `AbyssalCycle_Assets`
- [ ] Emplacement : `~/Documents/AbyssalCycle/03_Unity_Project/`

### 7.2 — Importer Nautilus AssetBundle Template

- [ ] Récupérer le template officiel : https://github.com/SubnauticaModding/SubnauticaUnityProjectTemplate
- [ ] Suivre les instructions du repo pour installer dans ton projet Unity

### 7.3 — Configurer le build d'AssetBundles

Crée un dossier `Assets/Editor/` dans Unity et un script `BuildAssetBundles.cs` :

```csharp
using UnityEditor;
using UnityEngine;
using System.IO;

public class BuildAssetBundles
{
    [MenuItem("AbyssalCycle/Build AssetBundles")]
    static void BuildAllBundles()
    {
        string outputPath = "../04_Mod_Source/AbyssalCycle/AssetBundles";
        if (!Directory.Exists(outputPath))
            Directory.CreateDirectory(outputPath);

        BuildPipeline.BuildAssetBundles(
            outputPath,
            BuildAssetBundleOptions.None,
            BuildTarget.StandaloneOSX
        );

        Debug.Log("AssetBundles built to: " + outputPath);
    }
}
```

→ Te donne un menu `AbyssalCycle > Build AssetBundles` dans Unity.

---

## 🧪 PARTIE 8 — Workflow de développement quotidien

Voici ta routine type, à partir de maintenant :

### Session de code (1-3h)

1. Ouvrir VSCode/Rider sur `04_Mod_Source/`
2. Coder
3. `dotnet build` (le .dll est copié auto dans le jeu)
4. Lancer Subnautica
5. Tester en jeu, observer logs
6. Itérer

### Session de modeling (1-3h)

1. Générer mesh via Rodin → save dans `02_Assets_Source/Rodin_Outputs/`
2. Ouvrir Blender, importer le mesh
3. Cleanup, rig, weight paint
4. Export FBX dans le projet Unity `03_Unity_Project/Assets/Models/`
5. Dans Unity : configurer l'AssetBundle name de l'asset
6. Menu AbyssalCycle > Build AssetBundles
7. Lancer Subnautica, valider in-game

### Fin de session

1. `git status` → vérifier ce qui a changé
2. `git add .`
3. `git commit -m "Description courte"`
4. `git push` (1×/jour minimum)

### Une fois par semaine

1. Faire un **snapshot** dans `07_Backups/` (zip de tout le projet)
2. Update du fichier `00_Documentation/ChangeLog.md`
3. Update du tableau de bord de la roadmap

---

## ✅ Checklist finale de validation du setup

Tu peux passer à la Phase 0 d'apprentissage quand **toutes** ces cases sont cochées :

- [ ] Subnautica vanilla en backup
- [ ] Subnautica + BepInEx + Nautilus + ECC Library installé, jeu se lance, logs visibles
- [ ] UnityExplorer fonctionne (F7 en jeu ouvre l'inspecteur)
- [ ] .NET SDK + Mono installés, `dotnet --version` répond
- [ ] IDE C# choisi et fonctionnel
- [ ] Unity 2019.4.36f1 installé et lance un projet vide
- [ ] Blender installé et lance
- [ ] ILSpy + AssetRipper téléchargés
- [ ] Compte Rodin créé et un test généré
- [ ] Arborescence `~/Documents/AbyssalCycle/` créée
- [ ] Projet C# `AbyssalCycle.csproj` build sans erreur
- [ ] Premier mod "Abyssal Cycle v0.1.0 loading..." visible dans les logs Subnautica
- [ ] Repo Git initialisé + premier commit + push GitHub
- [ ] Projet Unity créé et template Subnautica installé
- [ ] Build AssetBundles fonctionne (test avec un cube vide)
- [ ] Discord Subnautica Modding rejoint

---

## 🆘 Si tu bloques quelque part

**Ordre recommandé pour chercher de l'aide** :

1. **Logs BepInEx** (`BepInEx/LogOutput.log`) — 80% des problèmes y sont
2. **README du mod concerné** (Tobey, Nautilus, ECC)
3. **Discord Subnautica Modding** — canal #help
4. **GitHub Issues du mod concerné**
5. **Reddit r/SubnauticaModding** (moins actif mais existe)
6. **Reviens me poser la question** avec :
   - Ce que tu essaies de faire
   - Ce que tu as essayé
   - Le message d'erreur exact ou comportement observé

---

## 🎯 Recommandation finale

**Ne fais pas tout d'un coup.** Étale ce setup sur 2-3 sessions :

| Session | Durée | Contenu |
|---|---|---|
| 1 | 2h | Parties 1, 2, 3 (comptes, outils, mods de base) |
| 2 | 2h | Parties 4, 5, 6 (arborescence, projet C#, Git) |
| 3 | 1-2h | Partie 7 (Unity), validation finale |

Entre chaque session, **prends le temps de tester** que tout fonctionne. Un setup propre fait gagner des semaines plus tard.

Bonne installation. Reviens me dire quand le "Abyssal Cycle v0.1.0 loading..." apparaît dans tes logs — c'est le vrai moment où le projet commence. 🚀