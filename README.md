# Special thanks

Special thanks to our team members:

- Jiecheng
- Zilin
- Ruhan
- Xian
- Yiteng

# Hotel Nightmare

A Unity horror game developed as a CSCI356 group project.

**[Play in your browser](https://zetzilin.com/hotel-nightmare/)**

## About the game

Explore a hotel, collect shards and avoid the enemies. The game includes a main
menu, first-person controls, a minimap, sprint and stealth abilities.

## Open the project

1. Install **Unity 6000.3.13f1** through Unity Hub.
2. Clone this repository and add its root folder in Unity Hub.
3. Open the project and allow Unity to import assets and restore packages.
4. Open `Assets/Scenes/MainMenu.unity` and press Play.

## Build

Open **File > Build Profiles**. Keep these scenes enabled in this order:

1. `Assets/Scenes/MainMenu.unity`
2. `Assets/Scenes/GameScene.unity`

For a Windows build, select Windows. For a browser build, install Web Build Support,
select Web, and switch platform. The deployed Web build uses disabled compression
and Data Caching. Web quality is configured in **Project Settings > Quality**;
lighting and performance can differ between desktop and browser builds.

Build into a separate output directory outside `Assets`. The generated Web build
contains `index.html`, `Build/` and `TemplateData/`; host them together through an
HTTP(S) server rather than opening `index.html` directly from disk.

## Repository structure

- `Assets/`: scenes, scripts, models, audio and other game assets.
- `Packages/`: Unity package dependencies.
- `ProjectSettings/`: shared Unity project settings.

Unity-generated caches, local editor settings and compiled builds are excluded.
Unity recreates its Library folder when you open the project.

## Assets and permissions

This group project includes third-party assets and Unity packages. Their original
licenses and attribution requirements continue to apply. Free-to-download assets
are not automatically licensed for unrestricted reuse. No blanket open-source
license is granted over all code and assets in this repository.
