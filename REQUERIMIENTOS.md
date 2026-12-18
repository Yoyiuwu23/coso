# 🛠️ Hoja de Requerimientos y Configuración de Editores

Esta guía detalla **qué debes descargar e instalar** para leer el material, obtener autocompletado de C# y ejecutar la solución RPG ([GuiaPooRpg.sln](GuiaPooRpg.sln): consola, modo ventana y pruebas) en **VS Code**, **Antigravity**, **Visual Studio**, **JetBrains Rider** y otros editores.

---

## 1. Requisito Obligatorio (para TODOS los editores)

Independientemente del editor que elijas, **el editor solo sirve para escribir texto**. Quien compila y ejecuta tu código C# es el **SDK de .NET**.

> ⚠️ **Importante:** Descarga el **[.NET SDK](# "Kit completo de desarrollo: incluye compilador, CLI 'dotnet' y runtime para crear y correr proyectos")** (kit de desarrollo), **no** solo el *[Runtime](# "Solo sirve para ejecutar programas ya compilados; NO compila código nuevo")* (el Runtime únicamente ejecuta programas ya compilados).

### Instalación del .NET 8 SDK (o superior)

- **Windows (recomendado vía terminal PowerShell):**
  ```powershell
  winget install Microsoft.DotNet.SDK.8
  ```

  O descarga el instalador oficial desde: https://dotnet.microsoft.com/download/dotnet/8.0
- **macOS (Homebrew):**
  ```bash
  brew install --cask dotnet-sdk
  ```
- **Linux (Ubuntu/Debian):**
  ```bash
  sudo apt-get update && sudo apt-get install -y dotnet-sdk-8.0
  ```

### Verificar que quedó bien instalado

Cierra y vuelve a abrir tu terminal o editor después de instalar, y ejecuta:

```powershell
dotnet --version
```

Deberías ver una versión igual o superior a `8.0.xxx` (por ejemplo, `8.0.403` o `9.0.xxx`).

---

## 2. Comparativa Rápida de Editores

| Editor / IDE                           | ¿Requiere .NET 8 SDK? | Extensiones / Componentes necesarios                     | Depuración visual | Costo                     |
| :------------------------------------- | :--------------------: | :------------------------------------------------------- | :----------------: | :------------------------ |
| **Visual Studio Code**           |         ✅ Sí         | `C# Dev Kit` (o solo `C#`)                           |       ✅ Sí       | Gratis                    |
| **Antigravity IDE**              |         ✅ Sí         | Extensión de C# desde Open VSX (ej. `C#` / OmniSharp) |       ✅ Sí       | Plan gratuito y pagos     |
| **Visual Studio 2022 Community** |  Incluido en Workload  | Carga de trabajo *"Desarrollo de escritorio de .NET"*  |    ✅ Completa    | Gratis (Community)        |
| **JetBrains Rider**              |         ✅ Sí         | Ninguna (soporte C# integrado de fábrica)               |    ✅ Completa    | Gratis (uso no comercial) |
| **Cursor / Windsurf**            |         ✅ Sí         | Extensión de C# desde Open VSX                          |       ✅ Sí       | Freemium                  |
| **Zed / Neovim**                 |         ✅ Sí         | Extensión `C#` / servidor LSP (OmniSharp o Roslyn)    | Depende de config | Gratis                    |

---

## 3. Configuración Paso a Paso por Editor

### 🟦 Visual Studio Code (VS Code)

1. **Instala el .NET 8 SDK** (ver Sección 1).
2. Abre el panel de Extensiones (`Ctrl + Shift + X`) e instala:
   - **Opción recomendada (completa):** **C# Dev Kit** (`ms-dotnettools.csdevkit`). Al instalarla, añade automáticamente la extensión base **C#** (`ms-dotnettools.csharp`) y soporte de explorador de proyectos/pruebas. *(Requiere iniciar sesión con cuenta gratuita de Microsoft).*
   - **Opción ligera (sin cuenta de Microsoft):** Instala únicamente **C#** (`ms-dotnettools.csharp`) para resaltado, [IntelliSense](# "Autocompletado inteligente que sugiere métodos, propiedades y muestra errores mientras escribes") y depuración básica.
3. **Extensiones opcionales útiles para esta guía:**
   - **Error Lens** (`usernamehw.errorlens`): muestra los errores de C# en línea junto al código.
   - *(Para leer los `.md` de la guía)*: VS Code ya trae vista previa integrada con `Ctrl + Shift + V`.
4. **Cómo ejecutar el RPG:**
   - Abre la terminal integrada (`Ctrl + ñ` o ``Ctrl + ` ``) y ejecuta:
     ```powershell
     cd ejercicio-final
     dotnet run
     ```

---

### 🚀 Antigravity (IDE y App)

Antigravity ofrece dos formas principales de trabajo: **Antigravity IDE** (basado en VS Code) y **Antigravity App**, además de extensiones oficiales para otros IDEs.

1. **Instala el .NET 8 SDK** en tu sistema (ver Sección 1). Sin esto, ni tú ni el agente podrán ejecutar `dotnet run` o `dotnet build`.
2. **Extensiones dentro de Antigravity IDE (`Ctrl + Shift + X`):**
   - Antigravity IDE utiliza un registro de extensiones compatible con **[Open VSX](# "Registro abierto y gratuito de extensiones compatible con editores basados en VS Code fuera del marketplace oficial de Microsoft")**.
   - > 💡 **Nota sobre C# Dev Kit:** La extensión oficial *C# Dev Kit* de Microsoft tiene restricciones de licencia que impiden usarla fuera del VS Code oficial de Microsoft.
     >
   - **Qué instalar en su lugar:** Busca `C#` en el panel de Extensiones e instala la extensión de soporte de C# disponible en Open VSX (como **C#** / **[OmniSharp](# "Servidor de lenguaje que analiza código C# para dar autocompletado y errores en tiempo real")**, p. ej. `muhammad-sammy.csharp`) para obtener resaltado de sintaxis, autocompletado y detección de errores en tiempo real.
3. **Ventajas integradas sin descargas extra:**
   - **Antigravity Tab** (autocompletado contextual) y **Comando en línea (`Ctrl + I`)** funcionan de fábrica en archivos `.cs`.
   - Puedes pedirle al agente en el panel lateral que compile, te explique errores del compilador o revise tus soluciones de los retos `TODO`.
4. **¿Usas VS Code, Visual Studio, Rider o Zed?**
   - Puedes instalar la **extensión oficial de Antigravity** directamente dentro de tu editor habitual si prefieres mantener el tooling nativo de C# de ese IDE.

---

### 🟪 Visual Studio 2022 Community (Windows)

Es la opción "todo en uno" oficial de Microsoft si prefieres no instalar extensiones manualmente:

1. Descarga **Visual Studio 2022 Community** desde https://visualstudio.microsoft.com/.
2. En el **Visual Studio Installer**, marca la carga de trabajo (**Workload**):
   - ✅ **Desarrollo de escritorio de .NET** (*".NET desktop development"*).
     *(Esta casilla ya descarga automáticamente el SDK de .NET y el compilador de C#).*
3. Abre la solución [GuiaPooRpg.sln](GuiaPooRpg.sln) (o [ejercicio-final/RpgConsola.csproj](ejercicio-final/RpgConsola.csproj)) con Visual Studio y presiona **`F5`** (o **`Ctrl + F5`**) para jugar.

---

### 🟧 JetBrains Rider (Windows / macOS / Linux)

Excelente IDE multiplataforma especializado en .NET (gratuito para aprendizaje y proyectos no comerciales):

1. **Instala el .NET 8 SDK** (ver Sección 1).
2. Descarga **JetBrains Rider** desde https://www.jetbrains.com/rider/.
3. **No necesitas descargar ninguna extensión para C#**: el soporte, refactorización, análisis estático y depurador vienen incluidos.
4. Abre `GuiaPooRpg.sln` y pulsa **Run** (`Shift + F10`).

---

### ⚫ Otros Editores (Cursor, Windsurf, Zed, Neovim)

- **Cursor / Windsurf (basados en VS Code / Open VSX):**
  - Requieren **.NET 8 SDK**.
  - Igual que en Antigravity IDE, instala una extensión de C# compatible con Open VSX (por ejemplo, `muhammad-sammy.csharp` / OmniSharp) y compila desde la terminal integrada con `dotnet run`.
- **Zed:**
  - Requiere **.NET 8 SDK**.
  - Instala la extensión **C#** desde el menú *Extensions* de Zed (provee servidor [LSP](# "Language Server Protocol: servicio en segundo plano que da autocompletado y diagnósticos al editor") para C#).
- **Neovim:**
  - Requiere **.NET 8 SDK**.
  - Instala `omnisharp` o el servidor de lenguaje `roslyn` mediante `mason.nvim` + `nvim-lspconfig`, y parser `c_sharp` en `nvim-treesitter`.
- **Modo minimalista (cualquier editor + terminal):**
  - Puedes editar los archivos `.cs` en cualquier editor (Sublime Text, Notepad++, etc.) y compilar/ejecutar siempre desde la terminal con `dotnet build` y `dotnet run`.

---

## 4. Checklist de Verificación Antes de Empezar

Ejecuta estos pasos para comprobar que tu entorno está 100% listo:

1. `dotnet --version` muestra `8.0.x` o superior.
2. En la raíz del proyecto, el comando `dotnet build GuiaPooRpg.sln` termina con `Compilación correcta` (0 errores).
3. El comando `dotnet test GuiaPooRpg.sln --filter "Categoria!=RetoTODO"` pasa las 18 pruebas base.
4. El comando `dotnet run --project ejercicio-final` (o doble clic en `Jugar RPG.lnk` / `ejecutables/Jugar.vbs`) muestra **"LAS CRÓNICAS DE C#"** y te permite jugar.

---

## 5. Solución a Problemas Comunes

| Problema                                                                     | Causa habitual                                                       | Solución                                                                                                                                                 |
| :--------------------------------------------------------------------------- | :------------------------------------------------------------------- | :-------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `El término 'dotnet' no se reconoce...`                                   | Falta instalar el .NET SDK o el editor heredó un `PATH` antiguo.           | Instala el **.NET 8 SDK**, reinicia **por completo** tu editor, o ejecuta temporalmente `$env:Path += ";C:\Program Files\dotnet"`. |
| Error `NETSDK1045` (el SDK actual no soporta .NET 8.0)                     | Tienes instalado un SDK antiguo (ej. .NET 6 o 7).                    | Instala el **.NET 8 SDK** o cambia `<TargetFramework>net8.0</TargetFramework>` en `RpgConsola.csproj` a tu versión instalada (ej. `net7.0`). |
| No aparecen sugerencias ni subrayado de errores en C#                        | Abriste una carpeta suelta sin solución o falta la extensión de C#. | Instala la extensión de C# de tu editor y abre directamente la carpeta raíz donde está `GuiaPooRpg.sln`.                                |
| Los emojis (`⚔️`, `🧪`, `🏆`) se ven como `?` o cuadros en Windows | Consola clásica `cmd` o codificación antigua.                    | Usa **Windows Terminal** (recomendado) o ejecuta `chcp 65001` antes de `dotnet run`.                                                            |

---

⬅️ [Volver al índice](README.md) | ➡️ [Ir al Nivel 0 — Fundamentos de C#](guia/00-fundamentos-y-sintaxis-csharp.md) | 🏆 [Ir al Ejercicio Final](ejercicio-final/INSTRUCCIONES.md)
