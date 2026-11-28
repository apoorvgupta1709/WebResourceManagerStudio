# WebResource Manager Studio for XrmToolBox

[![XrmToolBox Plugin](https://img.shields.io/badge/XrmToolBox-Plugin-blue.svg)](https://www.xrmtoolbox.com)
[![NuGet](https://img.shields.io/nuget/v/WebResourceManagerStudio.svg)](https://www.nuget.org/packages/WebResourceManagerStudio)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![GitHub Sponsors](https://img.shields.io/badge/Sponsor-%E2%9D%A4-pink.svg)](https://github.com/sponsors/apoorvgupta1709)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Connect-0A66C2.svg)](https://www.linkedin.com/in/apoorv-gupta-298825185/)

**WebResource Manager Studio** is a modern, high-performance XrmToolBox plugin crafted for Microsoft Dataverse and Dynamics 365 developers, solution architects, and customizers. It re-imagines client-side asset management with solution-centric filtering, multi-tab code editing, live split-screen preview, automated Dynamics 365 code quality/deprecation linter, and bidirectional local folder disk sync.

---

## 🌟 The Problem Statement

Managing Dynamics 365 web resources via native Power Apps maker portals or legacy tools presents significant challenges:
- **Environment Clutter**: Legacy tools load thousands of internal, Microsoft-managed, and portal web resources into a sluggish tree without clean solution filtering.
- **Outdated Code Editors**: Developers are often forced to edit in unassisted text boxes without formatting, beautification, or compression.
- **Silent Deprecations**: JavaScript code frequently retains deprecated `Xrm.Page` references and synchronous XMLHttpRequests without any automated warnings.
- **Zero Live Preview**: Inspecting HTML dialogs or SVG/PNG icon assets requires repeated publishing and manual browser refreshes.
- **Disconnected Local Development**: Writing code in VS Code requires manual copy-pasting or complex build scripts to update Dataverse.

---

## 🚀 Key Features

### 1. Solution-Centric Explorer & Hierarchical Virtual Tree
- **Solution Filter**: Select any Dataverse solution (e.g., your active unmanaged solution) to isolate and load *only* its web resources in seconds.
- **Type Filter**: Filter by JavaScript (`.js`), HTML (`.html`), CSS (`.css`), SVG (`.svg`), Images (`.png`, `.jpg`), XML/JSON, or RESX.
- **Custom Only Toggle**: Instantly hide out-of-the-box system components.
- **Virtual Folder Tree**: Automatically parses web resource names with slashes (e.g. `cr951_/scripts/forms/account.js`) into clean directory folders.

### 2. Multi-Tab Code & Asset Studio
- **Code Editor**: Clean monospace editor with line numbers, synchronized scrolling, and dirty-state tracking.
- **Beautify & Minify**: 1-Click code beautification for JavaScript, HTML, CSS, and JSON, or whitespace minification.
- **Live Split-Screen Preview**:
  - Live HTML rendering in real-time.
  - SVG and PNG/JPG image rendering with dimensions and scaling.

### 3. Dynamics 365 Client API Code Quality Linter
- **Automated AST & Pattern Scanner**: Scans JavaScript web resources for:
  - Deprecated `Xrm.Page.*` usage (with 1-click refactoring to `formContext`).
  - Deprecated `Xrm.Page.context` (recommends `Xrm.Utility.getGlobalContext()`).
  - Dangerous synchronous `XMLHttpRequest` calls that freeze the browser UI.
  - Unsupported direct DOM manipulations (`document.getElementById`).
  - Production `debugger;` breakpoints and `eval()` execution hazards.
- **Audit All Resources**: Scan every JavaScript and HTML web resource across the solution in a single click.

### 4. Intelligent D365 Coding Assist & Web API Generator
- **Production Code Snippets Library**: 20+ best-practice templates covering:
  - Form Lifecycle: `OnLoad`, `OnChange` with dirty checking, `OnSave` with `preventDefault()`, Command Bar & Ribbon rules.
  - Dataverse Web API: `retrieveRecord`, `retrieveMultipleRecords`, `createRecord` (with `@odata.bind`), `updateRecord`, `deleteRecord`, and `execute` Custom Actions.
  - Control & UI Manipulation: Notifications (`setFormNotification`, `setNotification`), Field Visibility, Requirement level, Lock/Unlock, dynamic lookup filtering (`addCustomFilter`, `addPreSearch`).
  - Dialogs & Navigation: `Xrm.Navigation.openAlertDialog`, `openConfirmDialog`, `openForm`, `navigateTo` side pane.
  - Context & Security: User Security Role evaluation, Org settings, and safe parent `Xrm` bridge for HTML Web Resources.
- **Interactive Web API Generator**: Select target table, operation, columns, and filter presets to instantly generate production-ready async/await JavaScript code.
- **1-Click Smart Refactoring**:
  - `⚡ Modernize Xrm.Page to formContext`: Automatically scans and converts legacy `Xrm.Page` calls to modern `formContext` standards.
  - `🛡 Error Boundary Wrapper`: Wraps code or selection in robust `try-catch` with `Xrm.Navigation.openAlertDialog` error reporting.
  - `⚡ Quick Snippets Dropdown`: Insert snippets into your active code directly from the editor toolbar without switching tabs.

### 5. Side-by-Side Version Diff Comparator
- Compare your active editor working draft against the currently published Dataverse copy.
- Visual side-by-side display highlighting discrepancies.
- **1-Click Revert**: Revert unsaved or broken drafts back to the published Dataverse state.

### 6. Bidirectional Local Folder Disk Sync
- Select your local project directory (e.g. your local Git repository).
- Scans and maps local files against Dataverse web resources by relative path or filename.
- **1-Click Upload & Publish**: Automatically batches and publishes locally modified files to Dataverse.
- **1-Click Download**: Back up and download Dataverse web resources to disk with directory structure preserved.

### 7. Create & Delete Lifecycle Management
- **Create Dialog**: Auto-fills customization prefix from active solution publisher, provides templates for JS, HTML, CSS, and SVG, and links to target solution via `AddSolutionComponentRequest`.
- **Batch Publish**: Save and publish individual resources or execute transactional `PublishXml` across all modified resources.

---

## 📦 Installation

### Option 1: Via XrmToolBox Tool Library (Recommended)
1. Launch **XrmToolBox**.
2. Open **Configuration** ➔ **Tool Library**.
3. Search for **WebResource Manager Studio**.
4. Click **Install**.

### Option 2: Via NuGet Package
```bash
Install-Package WebResourceManagerStudio
```

### Option 3: Manual Installation
1. Download `WebResourceManagerStudio.dll` and `WebResourceManagerStudio.pdb` from the [Releases](https://github.com/apoorvgupta1709/WebResourceManagerStudio/releases) page.
2. Copy files to:
   - `%APPDATA%\MscrmTools\XrmToolBox\Plugins\`
   - or `<XrmToolBox_Directory>\Plugins\`
3. Restart XrmToolBox.

---

## 🤝 Contributing & Community

- **Sponsor & Pro Development**: Support maintenance on [GitHub Sponsors](https://github.com/sponsors/apoorvgupta1709).
- **LinkedIn**: Connect with [Apoorv Gupta on LinkedIn](https://www.linkedin.com/in/apoorv-gupta-298825185/).
- **Issues & Suggestions**: Submit bug reports and feature requests on [GitHub Issues](https://github.com/apoorvgupta1709/WebResourceManagerStudio/issues).

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

Developed with ❤️ by **Apoorv Gupta**.
