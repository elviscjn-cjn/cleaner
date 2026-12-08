<p align="center">
  <a href="../README.md">简体中文</a> ·
  <a href="README.en.md">English</a> ·
  <a href="README.zh-TW.md">繁體中文</a> ·
  <a href="README.ja.md">日本語</a> ·
  <a href="README.ko.md">한국어</a> ·
  <strong>Español</strong> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.pt.md">Português</a> ·
  <a href="README.it.md">Italiano</a> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.hi.md">हिन्दी</a> ·
  <a href="README.id.md">Bahasa Indonesia</a> ·
  <a href="README.vi.md">Tiếng Việt</a> ·
  <a href="README.th.md">ไทย</a> ·
  <a href="README.tr.md">Türkçe</a> ·
  <a href="README.pl.md">Polski</a> ·
  <a href="README.nl.md">Nederlands</a> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**Un administrador de tareas para Windows que limpia tus aplicaciones abiertas y vuelve a lanzar tus herramientas residentes con un clic.**

cleaner es un administrador de tareas ligero para Windows escrito en C# y WPF. Además de ver y finalizar procesos, permite cerrar en un clic todas las aplicaciones no deseadas según una lista blanca, despejar el sistema a fondo antes de apagar el equipo y volver a iniciar con un solo clic tus utilidades habituales de la bandeja del sistema (IME, capturas de pantalla, traductores, control de volumen, etc.), ahorrándote abrirlas una por una.

## Capturas de pantalla

| Ventana principal (Oscuro) | Ventana principal (Claro) |
| :---: | :---: |
| ![Ventana principal oscuro](images/main-dark.png) | ![Ventana principal claro](images/main-light.png) |

| Interfaz en inglés | Diálogo de energía y limpieza | Menú de la bandeja |
| :---: | :---: | :---: |
| ![Interfaz en inglés](images/main-en.png) | ![Diálogo de energía](images/power-dialog.png) | ![Menú de la bandeja](images/tray-menu.png) |

## Características

- **Monitor de procesos**: Muestra los procesos en ejecución de la sesión actual agrupados por aplicación (desplegables a voluntad), con título de ventana, PID, uso de CPU, uso de memoria física y estado de protección; al hacer clic en los encabezados de columna se puede ordenar por memoria, CPU, PID o estado. Admite búsqueda en tiempo real (`Ctrl+F`), filtrado por estado, selección múltiple arrastrando con el botón izquierdo, doble clic para añadir o quitar rápidamente de la lista blanca, menú contextual (finalizar, añadir/quitar de lista blanca, retención profunda o protección del sistema, copiar información del proceso, abrir ubicación del archivo), `Delete` para finalizar la selección (con barra de aviso posterior para relanzar y deshacer rápidamente) y `F5` para actualizar.
- **Limpieza en un clic**: Cierra de una vez todas las aplicaciones que no figuren en la lista blanca ni en la lista de protección del sistema. Permite alternar entre «Cierre ordenado primero → terminación forzada al agotar el tiempo» (espera configurable de 500–4000 ms) y «Terminación forzada inmediata», además de cerrar opcionalmente todas las ventanas de carpetas del Explorador de archivos (sin reiniciar la barra de tareas), mostrar una vista previa de confirmación antes de limpiar y mostrar la memoria total liberada al finalizar.
- **Limpieza profunda**: Conserva únicamente la «Lista de retención profunda» y los procesos esenciales protegidos del sistema (con opción de usar en su lugar la lista blanca normal), ideal para liberar memoria o despejar el equipo antes de apagarlo.
- **Restaurar aplicaciones residentes**: Inicia en segundo plano y en orden las aplicaciones residentes habilitadas en la «Lista de restauración residente» que no estén en ejecución; permite subir o bajar elementos para ajustar el orden de restauración, configurar un retardo escalonado de inicio (0 / 300 / 800 / 1500 ms) y muestra un aviso claro con la aplicación y el motivo si alguna falla al iniciarse. Es compatible tanto con ejecutables `.exe` normales (con argumentos de inicio) como con aplicaciones UWP (`shell:AppsFolder\...`).
- **Diálogo de limpieza y energía**: Permite apagar o reiniciar tras ejecutar la limpieza según la política elegida, así como apagar o reiniciar directamente sin limpiar. Personaliza el modo de limpieza previo al apagado (Limpieza profunda / Limpieza en un clic / Solo cerrar carpetas / Sin limpieza), el margen de cuenta regresiva (0 / 3 / 5 / 10 segundos, con opción de cancelar o ejecutar de inmediato en cualquier momento), el tiempo de espera tras la limpieza para el volcado a disco (0 / 450 / 1000 / 2000 ms) y si se incluye el parámetro de cierre forzado `/f`.
- **Listas blancas y protección contra cierres accidentales**:
  - La lista blanca, la lista de retención profunda y la lista de protección del sistema admiten comodines `*` y `?`, activación/desactivación individual, importación examinando archivos `.exe`, edición con doble clic, eliminación por lotes y restablecimiento a valores predeterminados. Los cambios se sincronizan en tiempo real con los archivos `.txt` del mismo directorio.
  - 11 procesos críticos para evitar pantallas azules (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm` y el propio `cleaner`) están bloqueados permanentemente a nivel de núcleo y nunca se finalizarán en ningún modo.
- **Bandeja del sistema, atajos globales y menú del escritorio**: Admite minimizar a la bandeja al cerrar, inicio automático silencioso en la bandeja al arrancar Windows, 5 atajos globales opcionales para la limpieza en un clic y la incorporación de un acceso directo de «Limpieza profunda» al menú contextual de las zonas vacías del escritorio de Windows.
- **Ligereza y animaciones**: Al minimizar la ventana u ocultarla en la bandeja del sistema, pausa automáticamente las actualizaciones y animaciones y libera la memoria inactiva; incluye temas Oscuro y Claro (cambio fluido con `Ctrl+T`, sigue el tema del sistema por defecto) e interfaz bilingüe en chino simplificado e inglés (sigue el idioma del sistema por defecto, con cambio en la configuración guardado en `cleaner.ini`).

### Argumentos de línea de comandos

| Argumento | Función |
| --- | --- |
| `--clean` / `-s` | Ejecuta la limpieza en un clic sin interfaz y muestra una notificación en la bandeja al terminar |
| `--deepclean` / `--deep` | Ejecuta la limpieza profunda sin interfaz |
| `--autostart` / `--tray` | Se inicia en silencio y permanece directamente en la bandeja del sistema |
| `--theme Light\|Dark` | Especifica temporalmente el tema claro u oscuro |
| `--lang zh\|en` | Especifica temporalmente la interfaz en chino o inglés |

## Compilación

Entorno de ejecución y compilación: Windows 10 / 11; solo requiere .NET Framework 4.x integrado en el sistema, sin necesidad de instalar Visual Studio.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

El script invoca `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` y genera `cleaner.exe` en la raíz del repositorio. Si falta el archivo de icono `src\app.ico`, ejecuta automáticamente `src\generate_logo.ps1` primero para generarlo.

## Archivos de datos

cleaner lee y escribe los siguientes archivos de configuración personal en el mismo directorio que el ejecutable (incluidos en `.gitignore`, no se suben al repositorio):

| Archivo | Uso |
| --- | --- |
| `cleaner.ini` | Configuración de la aplicación (tema, idioma, atajos, políticas de limpieza y apagado, etc.) |
| `白名单.txt` | Reglas de aplicaciones que se conservan durante la limpieza en un clic |
| `深度保留名单.txt` | Reglas de aplicaciones que se conservan durante la limpieza profunda |
| `系统保护名单.txt` | Reglas personalizables de protección del sistema |
| `常驻恢复清单.txt` | Lista de aplicaciones residentes a restaurar; consulta el formato de ejemplo en [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | Registro de errores guardado cuando falla el inicio |

En la primera ejecución, los archivos de listas se generan automáticamente a partir de las plantillas predeterminadas integradas.

> Actualización desde la versión anterior («进程与软件清理管家»): en el primer inicio se copia automáticamente el antiguo `清理管家配置.ini` a `cleaner.ini` (conservando el archivo original) y los archivos de listas mantienen sus nombres originales sin requerir migración; al activar o desactivar «Inicio automático» o «Menú contextual del escritorio» en la nueva versión también se limpian las entradas del Registro dejadas por la versión anterior.

## Licencia

Copyright (C) 2026 Elvis

Este proyecto es software libre bajo la licencia [GNU General Public License v3.0 (GPL-3.0)](../LICENSE): puedes usarlo, modificarlo y redistribuirlo libremente, pero al publicar versiones modificadas debes liberar igualmente todo el código fuente bajo GPL-3.0.
