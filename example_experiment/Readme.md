# Unity VR Experiment Template

This repository provides a scalable template for creating VR experiments in Unity, designed for the Sensorimotor Control and Learning group.  
It includes a complete experiment structure, logging system, and an example scene.
---

## Features

- Automatic experiment structure generation from CSV files using `ExperimentBuilder`  
- Support for multiple blocks and trials, including practice and test trials  
- Easy-to-extend logging system for VR devices.
- Example scene demonstrating VR headset and controller tracking  

---

## Instalation guide Unity

### 1. Download and Install Unity Hub

1. Go to the official Unity Hub download page:  
   [https://unity.com/download](https://unity.com/download)
2. Click **Download for Windows** or **Download for macOS**, depending on your operating system.
3. Run the downloaded installer and follow the installation instructions.

### 2. Create a Unity ID (Free Account)

1. Visit the Unity ID sign-up page:  
   [https://id.unity.com/](https://id.unity.com/)
2. Click **Create a Unity ID** and follow the instructions.

### 3. Install Unity Editor Version 2022.3.62f1

1. Open **Unity Hub**.
2. Navigate to the **Installs** tab on the left.
3. Click **Install Editor** .
6. Click on the **2022.3.62f1** version to install.
7. Select the necessary build support modules:
   - **Windows Build Support (IL2CPP)**
8. Click **Install** and wait for the installation to complete.

---

## Instalation guide Meta Quest Link

This section explains how to set up your Meta Quest 2 headset with the Link connection, create a Meta account, and configure OpenXR support.

### 1. Download and Install Meta Quest Link (Oculus PC App)

1. Go to the official Meta Quest Link software page:  
   [https://www.meta.com/quest/setup/](https://www.meta.com/quest/setup/)
2. Click **Download software** under **Meta Quest Link (Oculus PC App)**.
3. Run the downloaded installer and follow the on-screen instructions.

### 2. Create a Meta Account

1. Visit the Meta account sign-up page:  
   [https://auth.meta.com/](https://auth.meta.com/)
2. Click **Create new account** and follow the instructions.
5. Log in to the **Meta Quest Link** application using your new Meta account.

### 3. Configure Meta Settings to Use OpenXR

1. Open the **Meta Quest Link** app on your PC.
2. Click on **Settings** (gear icon in the left menu).
3. Navigate to the **General** tab.
4. Enable the option:  
   **"Set Meta Quest Link as the active OpenXR runtime"**  
   This ensures that Unity uses Meta’s OpenXR runtime by default when running VR applications.

### 4. Connect the Meta Quest 2 via Link Cable

1. Power on your Meta Quest 2 headset.
2. Use a compatible **USB-C Link Cable** to connect the headset to your PC.
3. Put on the headset and, when prompted, **enable Link mode** (this may appear as “Enable Oculus Link”).

   > **Note:** If you do not receive a pop-up to enable Link, open the headset **Settings** (bottom right of the menu), navigate to **Link**, and manually click **Enable Link**.

4. After enabling Link mode, the Meta Quest Link interface will launch inside the headset.
5. Confirm that your PC is recognized as connected in the Meta Quest Link desktop app.
6. Set and confirm your boundary as **Stationary** (or Roomscale if needed).

Once connected and OpenXR is set as the default runtime, your Unity VR applications can run on the Meta Quest 2 via Link.

---

### Clone the Git Repository

Follow these steps to download the Unity VR Experiment Template project to your computer using Git:

#### 1. Choose or Create a Folder for Your Project

1. Open **File Explorer** and go to a location where you want to store the project (e.g., `C:\UnityProjects`).
2. If needed, create a new folder (e.g., `UnityProjects`) and open it.

#### 2. Open Command Prompt in the Folder

1. Click on the **address bar** at the top of File Explorer (where the folder path is displayed).
2. Type `cmd` and press **Enter**. This will open the Command Prompt in the current directory.

#### 3. Clone the Repository

In the Command Prompt, enter the following commands:

```bash
git clone https://git.rwth-aachen.de/SCL/utils/unity_vr_experiment_template.git
cd unity_vr_experiment_template
git checkout Karina-template-scene
```

Now navigate inside your project folder by using: 

```bash
cd path\to\your\UnityProjects\unity_vr_experiment_template
```

#### 4. Common Git Commands

Once you're inside the project folder, here are some useful Git commands for version control:

| Command                       | Description                                         |
|------------------------------|-----------------------------------------------------|
| `git pull`                   | Get the latest changes from the remote repository  |
| `git fetch`                  | Check for updates without merging them             |
| `git add .`                  | Stage all modified and new files for commit        |
| `git commit -m "Your message"` | Commit the staged changes with a message         |
| `git push`                   | Push your commits to the remote repository         |
| `git status`                 | Show which files have been changed and staged      |
| `git log`                    | View the commit history                            |
| `git help`                   | Show general Git help                              |
| `git help <command>`         | Show help for a specific command (e.g., `git help commit`) |

> **Note:** To use these Git commands, you must have [Git](https://git-scm.com/downloads) installed on your system.


#### 5. Open the Project in Unity

- Launch Unity Hub → **Add project from disk** → select cloned folder  
- Open with Unity Editor **2022.3.62f1** 

--- 
## Creating an Experiment Structure

### Experiment Conditions

To define the temporal structure of your experiment, you need to create a CSV file similar to the one located at `Assets/Scripts/1.ConditionsFile`.

This CSV file contains the configuration and details for each trial in your experiment, including parameters such as trial number, block type, condition settings, and more.

### ExperimentBuilder

The `ExperimentBuilder` script reads this CSV file at runtime and automatically generates the trial sequence and block structure based on its contents.

**Creating an ExperimentBuilder Asset:**

1. In Unity, go to **Assets → Create → Experiment → Config**  
2. Save the new asset in `Assets\Scripts\2.ExperimentConfiguration`  
3. Assign your CSV file in the `csvFile` field  
4. Set `numberOfTestBlocks`, `trialDuration`, and `trialMultiplier`  

**Key Fields:**

- `csvFile` – CSV file defining trial parameters  
- `numberOfTestBlocks` – number of test blocks (practice block is included automatically)  
- `trialDuration` – trial length in seconds  
- `trialMultiplier` – how many times each trial is repeated in a block  
- `structure` – list of generated `BlockConfig` objects  

**Workflow:**

1. Reads the CSV file and creates practice + test blocks  
2. Populates blocks with `TrialConfig` objects  
3. Applies trial repetition (`trialMultiplier`) and randomizes trial order  
4. Assigns trial numbers and syncs inspector-visible parameters

---

## Experiment Structure

### BlockConfig

- Represents a single block of trials  
- Contains `blockNumber` and a list of `TrialConfig`  

### TrialConfig

- Represents a single trial  
- Stores:
  - `trialID` – from CSV  
  - `trialType` – `"train"` or `"test"`  
  - `trialNumber` – order within the block  
  - `parameters` – dictionary of CSV fields  
- `SyncInspectorParams()` updates inspector-visible values  

---

## Logging System

### LogManager

- Coordinates multiple logger classes (VR, eye tracker, or external devices)  
- Writes data to `.csv` files in `/data/` (ignored in `.gitignore`)  
- Each log entry includes:
  - Participant ID 
  - Block ID
  - Trial ID 
  - Trial Number  

**API Methods:**

- `StartLogging()` – start logging in fixed update cycle  
- `StopLogging()` – stop logging  
- `SetParticipantID()` – sets participant ID and creates folder  
- `SetBlockID()` – sets block ID  
- `SetTrialID()` – sets trial ID and updates file  
- `SetTrialNumber()` – sets trial order within block  
- `SetDataFile()` – updates filename  

### Example Logger Classes
- `LogManager` – logs participant, block and trial information as well as trial conditions
- `LogVRComponents` – logs headset and controller positions  
- Extend `LogInterface` to add custom logging 

---

## Example Scene

- Located at `Assets/Scenes/TemplateScene.unity`  
- Includes:
  - Moving cube (demo object)  
  - XRRig with two controllers  
  - `ExperimentManager` GameObject containing:
    - `ExperimentManager` script  
  - `Logger` GameObject containing:
    - `LogManager`  
    - `LogVRComponents`  scripts
  - - `UI` GameObject containing:
    - `Panel` and `TextHolder`, as well as a `UIController` script

---

## Assigning Script References

### ExperimentManager

- `Participant ID` → fill a number for your participant ID  
- `Cube` → drag Cube object 
- `UI` → drag `UI` GameObject  
- `ExperimentConfig` → drag newly generated Experiment Config file from `Assets/Scripts/2.ExperimentConfiguration` 
- `Logger` → drag Logger object form the scene

### Logger
- using Add Component add`LogVRComponents`, `LogManager`
- Add other loggers as needed and set them active by ticking on the isMeasured flag

### LogManager
- `DataDir` → write `/data/` as your data saving repository

### LogVRComponents
- `Lab` → drag Lab object 
- `Cube` → drag Cube object 
- `XRRig` → drag VR Camera (XR Rig)  
- `Controllers` → drag left and right controllers  
- `Tracked Objects` → additional GameObjects  

### TrialConfig

- `Condition Source` → reference `ConditionsFile`  

---

## Workflow Diagram

```text
CSV File (trial definitions)
          │
          ▼
  ExperimentBuilder (ScriptableObject)
          │ GenerateExperimentStructure()
          ▼
    ┌─────────────┐
    │ Blocks      │
    │ (BlockConfig)│
    └─────────────┘
          │ Contains multiple
          ▼
    ┌─────────────┐
    │ Trials      │
    │ (TrialConfig)│
    └─────────────┘
          │ Each trial
          ▼
    Logging via LogManager
          │
          ▼
  CSV files in /data/ folder
```

This diagram shows how trial definitions from a CSV are converted into blocks and trials, then logged in real time.

---

## Known Issues

**SerialPort Not Found**

- **Error:** "The type or namespace 'SerialPort' could not be found"  
- **Cause:** `System.IO.Ports` library not referenced by default  
- **Fix:**
  1. Edit → Project Settings  
  2. Player → Other Settings  
  3. API Compatibility Level → select `.NET Framework`


**VR HMD Appears Weird or Not Working Properly**

If the VR HMD visuals look incorrect or interactions seem broken:

1. **Search** for **"XR Interaction Setup"** in the Project search bar.
2. **Drag** the **XR Interaction Setup** prefab into the **Scene Hierarchy** and delete the previous one.
3. Reassign the following components:
   - **Logger**:
     - Assign the `Main Camera`, `Left Controller` and `Right Controller` from the XR Origin -> CameraOffset.
   - **UI**:
     - Under **Canvas**, set the **EventCamera** to the `Main Camera` from the XR Origin -> CameraOffset.
   - **UI Controller**:
     - Under the **UI Controller**:
       - For **Continue Action Trigger** → set to **XRI RightHand Interaction → UI Press**
       - For **Continue Action Grip** → set to **XRI RightHand Locomotion → GrabMove**

