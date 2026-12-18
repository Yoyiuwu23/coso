Option Explicit

Dim fso, shell, baseDir, exeRelease, exeDebug, exePath, necesitaBuild
Set fso = CreateObject("Scripting.FileSystemObject")
Set shell = CreateObject("WScript.Shell")

' Este script vive en <raiz>\ejecutables\, por eso subimos un nivel a la raíz del proyecto
baseDir = fso.GetParentFolderName(fso.GetParentFolderName(WScript.ScriptFullName))
exeRelease = baseDir & "\ejercicio-final-ventana\bin\Release\net8.0-windows\RpgVentana.exe"
exeDebug = baseDir & "\ejercicio-final-ventana\bin\Debug\net8.0-windows\RpgVentana.exe"

If fso.FileExists(exeRelease) Then
    exePath = exeRelease
    necesitaBuild = HayCodigoMasNuevo(baseDir & "\ejercicio-final", fso.GetFile(exePath).DateLastModified) _
        Or HayCodigoMasNuevo(baseDir & "\ejercicio-final-ventana", fso.GetFile(exePath).DateLastModified)
ElseIf fso.FileExists(exeDebug) Then
    exePath = exeDebug
    necesitaBuild = HayCodigoMasNuevo(baseDir & "\ejercicio-final", fso.GetFile(exePath).DateLastModified) _
        Or HayCodigoMasNuevo(baseDir & "\ejercicio-final-ventana", fso.GetFile(exePath).DateLastModified)
Else
    exePath = exeRelease
    necesitaBuild = True
End If

If necesitaBuild Then
    Dim dotnetCmd, cmdBuild, exitCode
    dotnetCmd = "dotnet"
    If fso.FileExists("C:\Program Files\dotnet\dotnet.exe") Then
        dotnetCmd = """C:\Program Files\dotnet\dotnet.exe"""
    End If

    cmdBuild = dotnetCmd & " build """ & baseDir & "\ejercicio-final-ventana\RpgVentana.csproj"" -c Release --nologo"
    exitCode = shell.Run(cmdBuild, 0, True)

    If exitCode <> 0 Or Not fso.FileExists(exeRelease) Then
        MsgBox "Error al compilar el juego. Abre una terminal y revisa con 'dotnet build'.", vbCritical, "Las Crónicas de C#"
        WScript.Quit 1
    End If
    exePath = exeRelease
End If

shell.CurrentDirectory = fso.GetParentFolderName(exePath)
shell.Run """" & exePath & """", 1, False

Function HayCodigoMasNuevo(carpeta, fechaExe)
    HayCodigoMasNuevo = False
    If Not fso.FolderExists(carpeta) Then Exit Function

    Dim folder, file, subFolder
    Set folder = fso.GetFolder(carpeta)
    For Each file In folder.Files
        If LCase(fso.GetExtensionName(file.Name)) = "cs" Then
            If file.DateLastModified > fechaExe Then
                HayCodigoMasNuevo = True
                Exit Function
            End If
        End If
    Next

    For Each subFolder In folder.SubFolders
        Dim nombre
        nombre = LCase(subFolder.Name)
        If nombre <> "bin" And nombre <> "obj" Then
            If HayCodigoMasNuevo(subFolder.Path, fechaExe) Then
                HayCodigoMasNuevo = True
                Exit Function
            End If
        End If
    Next
End Function
