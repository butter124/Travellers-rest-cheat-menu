#!/bin/bash


msbuild.exe /p:Configuration=Release /t:Build
mv  "/mnt/d/Projects/c#/Travellers Rest Cheat Menu/Travellers Rest Cheat Menu/bin/Release/Travellers Rest Cheat Menu.dll" "/mnt/d/SteamLibrary/steamapps/common/Travellers Rest/Windows/BepInEx/plugins/"
echo "Moved dll to plugins folder"
