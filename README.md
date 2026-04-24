# My 3d catalog project #

<img src="https://lh3.googleusercontent.com/pw/AP1GczP3c9UDg3quHlECyFiz5L53aIW_-L-aCcsCZhdAaZHhtpVTvB-O4_OuQ-nRWCEshP1E3cha10bvgv8fp_7TmV-9GGXeT9Hs0pdK0xg4xd90UT2qgY1LensJk0qWurBKPBMl83b-0Vx0cIk5x8AEi03x=w795-h381-s-no-gm?authuser=0" width="500" title="Menu">

### Описание: ###
    Обозриватель 3D моделей с интерфейсом на WPF и ядром на Python

### Технологии: ###
+ C# (.NET 8/WPF) — интерфейс и управление процессами.
+ Python (FastAPI, Trimesh) — обработка 3D данных.
+ Communication: REST API.

### Архитектура: ###
scanner.exe на python являеться в программе сервером который делает все основные вычесление: обход катологов, выдача масива найденных файлов, рендер превью. 3d_catalog.exe на C# запускает сервер и к нему обращаться для получения данных для визуалицзации.


### Как запустить: ###

 1. Установите pyinstaller
``` bash
pip install pyinstaller
```
2. Скомпелируйте файл scanner.py командой
``` bash 
pyinstaller --onefile --noconsole scanner.py
```
3. Соберите C# интерфейс с помощью Visual Studio