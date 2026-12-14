# Clipboard Append

[English](../README.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · **Español**

Copia la primera selección, añade otras desde distintas ventanas y pégalas todas de una vez. En macOS funciona como **extensión de Raycast**. En Windows es una **aplicación independiente en el área de notificación**.

## Ejemplos de uso

- **Une texto de distintos documentos o ventanas.** Copia `ABC-` de un PDF, añade `123` de un correo y pega `ABC-123` en un buscador o formulario.
- **Reúne citas para un mensaje o una incidencia.** Copia un fragmento de un documento y añade una referencia de una pestaña del navegador. La unión no añade espacios ni saltos de línea. Si necesitas puntuación entre los fragmentos, inclúyela en la selección.
- **Reúne adjuntos de varias carpetas.** Copia un PDF de Descargas, añade una captura de otra ventana y pega ambos archivos en la carpeta del informe.
- **Prepara material para una entrega.** Copia planos de una carpeta de proyecto, añade una carpeta de referencias de otra ubicación y pega todo en la carpeta de entrega.

## Cómo usarlo

| Acción | macOS | Windows |
| --- | --- | --- |
| Copiar el primer elemento de un grupo nuevo | `⌘C` | `Ctrl+C` |
| Añadir la selección actual | `⌥⌘C` (atajo sugerido) | `Ctrl+Alt+C` |
| Pegar el grupo | `⌘V` | `Ctrl+V` |

1. **Texto.** Copia el primer fragmento, selecciona el siguiente en otro documento o ventana y pulsa el atajo para añadirlo. Repite el proceso y pega el resultado donde lo necesites.
2. **Archivos.** Copia el primer grupo de archivos o carpetas en Finder o en el Explorador de archivos. Selecciona el siguiente grupo en la misma ventana o en otra y añádelo. Abre la carpeta de destino y pega una sola vez.

El texto se pega sin formato. Se eliminan los espacios y saltos de línea en la unión, y se conserva el espacio en blanco dentro de cada fragmento. Cada ruta de origen aparece una sola vez en el grupo de archivos. Agrupa el texto y los archivos por separado. Una copia normal inicia un grupo nuevo.

## Instalación y compilación

### macOS

Necesitas Raycast, Node.js 22.14 o posterior, npm y Xcode Command Line Tools o Xcode. Clona el repositorio y ejecuta desde su raíz:

```sh
npm ci
npm run dev
```

En la configuración de Raycast, abre **Clipboard Append** y asigna `⌥⌘C` a **Append Selection to Clipboard** con **Add Hotkey**. Si macOS solicita permiso para que Raycast lea la selección, sigue las indicaciones del sistema. Comprueba la compilación con `npm run typecheck` y `npm run build`.

### Windows

Descarga el ZIP x64 para procesadores Intel o AMD, o el ZIP ARM64 para Windows en Arm, desde [GitHub Releases](https://github.com/NICKLNGN/clipboard-append/releases). Extrae el contenido, consulta la licencia del entorno de ejecución y abre el EXE. Usa el icono del área de notificación para salir. Los ejecutables actuales no están firmados. Se han comprobado la compilación y la lógica de unión. Aún queda por probar en un escritorio Windows el flujo completo desde el atajo hasta el pegado.

Para compilar desde el código fuente, usa el SDK de .NET 10:

```sh
dotnet publish windows/ClipboardAppend.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none
```

Usa `win-arm64` para ARM64. La versión de Windows obtiene la selección mediante el atajo estándar `Ctrl+C`. Windows puede bloquear esa acción en aplicaciones ejecutadas como administrador.

## Contacto

Para consultas sobre el proyecto o propuestas de colaboración, escribe a [hzl0068@outlook.com](mailto:hzl0068@outlook.com). Para informar de un error o sugerir una función, [abre una incidencia en GitHub](https://github.com/NICKLNGN/clipboard-append/issues/new).

## Licencia

Clipboard Append se distribuye con la [licencia MIT](../LICENSE). Las versiones autónomas de Windows incluyen [licencias y avisos independientes para .NET](../windows/licenses/README.md).
