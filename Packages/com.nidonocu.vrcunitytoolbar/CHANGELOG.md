# Change Log

### 3.3.0 (Beta)
* Checked compatibility with Unity 6 and VRChat SDK 3.11.0-beta.2
* Fixed issue when performing Unity version upgrade
* Adjusted toolbar button visual style for better appearance on Unity 6
* Removed Mochie shader automatic updater and replaced with information screen

### 3.2.0
* Adds the ability to delete specific child AnimationClips that are part of an Animation Controller asset.
* Adds support for generating and storing AnimationClips in an Animation Controller Asset that are part of Sub-State-Machines.

### 3.1.4
* Fixes issue when installing the Mochie shader for the first time via the toolbar and it's not
 already in the project.

### 3.1.3
* Fixes issue with non-standard version numbers causing error when running Mochie update check.
* Adds prompt and automatic functionality to delete Mochie shader folder before beginning installation in accordance
  with the shader developer's installation guidance.

### 3.1.2
* Fixes issue with Mochie version background checker running every time code is recompiled or in play mode

### 3.1.1
* Fixes issue preventing avatar builds

### 3.1.0
* Added a new feature to help quick install automatically the Mochie Shader pack as that package
  does not use the VCC or a manifest file. Tool can now alert of package updates and fetch the
  new version automatically when needed. Auto-updates can be disabled in the project options.

### 3.0.0
* Fixed icon setting when rendering toolbar buttons (hopefully)
* Upgraded project to Unity 2022.3.22f1
* Marked as compatible with VRChat SDK ^3.8.2 and Package Resolver ^0.1.29
* Added new menu under Tools > Nidonocu with bulk functions for:
    * Changing fonts on multiple text and TMP components
    * Updating a property on all materials that use a given shader
    * Creating materials from a set of texture files
    * Creating AnimationClips that are child assets of their Animation Controller
* Added Quick Installer functions for the HierarchyIcons package and Mochie shaders

### 2.2.1
* Marked as compatible with VRChat SDK ^3.4.0

### 2.2.0
* Removed build check for VRChat SDK 3.3.0

### 2.1.0
* Confirmed compatible with VRChat SDK 3.2.0
* Fixed changing of anchored transform values when smart duplicating Unity UI objects

### 2.0.1
* Fixes a bug when compiling projects

### 2.0.0
* Added support for switching to the Gesture Manager object in avatar projects
* Back and Forward selection stacks are now preserved between rebuilds and sessions
* Settings are now stored per-project rather than shared between all Unity projects
* Added Smart Duplication feature for duplicating objects with better automatic numbering and formatting
* Added settings panel to the Project settings window
* Updated Package for new VCC Community Repos

### 1.1.3
* Marked Manifest as supporting all 3.1.* versions

### 1.1.2
* Fixed not working in VRC World projects

### 1.1.0
* Added Backward and Forward Selection navigation buttons

### 1.0.2
* Fixes issue when publishing avatars

### 1.0.1
* Disabled CCK code as does not work while part of a package.

### 1.0.0

* Initial Release - Focus Scene View and Auto-Select Avatar