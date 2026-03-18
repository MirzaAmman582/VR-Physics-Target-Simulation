# VR Physics-Based Target Simulation
![VR Simulation Preview](simulation_preview.png)

## 📌 Project Overview
An immersive Virtual Reality (VR) archery simulation developed using **Unity 6** and the **XR Interaction Toolkit**. The project focuses on high-fidelity physics interactions, spatial awareness, and dynamic difficulty scaling within a virtual environment.

### 🤖 Robotics & Simulation Relevance
While developed as a VR application, the core engineering principles are directly transferable to **Robot Simulation and Digital Twins**:
* **Physics-Based Interaction:** Implementing realistic trajectory calculations and collision detection for projectiles.
* **State Management:** A dynamic difficulty system that toggles target behaviour via script-based state changes.
* **Spatial Navigation:** Implementation of teleportation anchors and XR locomotion systems.
* **System Debugging:** Resolved complex `NullReferenceExceptions` related to object initialisation and serialisation in 3D space.

## 🛠 Tech Stack
* **Hardware:** Meta Quest 2
* **Engine:** Unity 6
* **Interaction:** XR Interaction Toolkit, OpenXR
* **Language:** C#
* **Assets:** Custom physics scripts for bow tension and projectile "explosion" effects.

## 📁 Repository Structure
* `/Assets`: Core C# logic including `DifficultyManager.cs` and `ScoreManager.cs`.
* `/Docs`: Technical report detailing the development and debugging process.
* `README.md`: Project overview and technical highlights.

---
*Note: This project was completed as part of postgraduate technical studies.*
