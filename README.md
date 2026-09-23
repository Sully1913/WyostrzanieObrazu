# Image Sharpening Performance Analyzer

## Project Scope
A desktop application built to benchmark and analyze the execution performance of image convolution algorithms. The system directly compares a high-level language implementation against a manually optimized low-level hardware instruction set.

## Core Capabilities
* **Algorithm Execution:** Applies convolution matrices for image edge sharpening.
* **Performance Benchmarking:** Real-time execution timer comparing high-level vs low-level processing speeds.
* **Memory Management Analysis:** Demonstrates the efficiency of direct memory access and pixel manipulation at the processor register level.
* **Visual Verification:** Side-by-side comparison of original and processed images to ensure algorithmic accuracy.

## Architecture Overview
* **UI & High-Level Logic:** C# (.NET) manages the application state, file I/O operations, and user interface.
* **Low-Level Computation Engine:** A dynamically linked library (DLL) written in x86 Assembly handles the computationally heavy pixel matrix calculations.

## Technology Stack
* **Low-Level:** x86 Assembly (ASM)
* **High-Level:** C# (.NET)
* **Environment:** Visual Studio

## Screenshots
![Application interface]<img width="1280" height="720" alt="Slide7" src="https://github.com/user-attachments/assets/70971bbc-e2bd-4fde-8a7b-898e9fddcecd" />
