---

🌐  [English](../README.md) | Español

---

<img width="630" height="738" alt="Captura de pantalla_20261201_175051" src="https://github.com/user-attachments/assets/dcf7d566-321e-429f-bfa3-91dcaf2e9297" />

---

# iSCSI‑Util

[![Release](https://img.shields.io/github/v/release/mijocecr/iscsi-util?label=release)](https://github.com/mijocecr/iscsi-util/releases/latest)
[![AUR](https://img.shields.io/aur/version/iscsi-util-bin?label=AUR)](https://aur.archlinux.org/packages/iscsi-util-bin)
[![CI](https://github.com/mijocecr/iscsi-util/actions/workflows/ci.yml/badge.svg)](https://github.com/mijocecr/iscsi-util/actions/workflows/ci.yml)
[![License](https://img.shields.io/github/license/mijocecr/iscsi-util)](../LICENSE)

ISCSI -> (Internet Small Computer System Interface)

iSCSI‑Util es una aplicación gráfica diseñada para simplificar la gestión de
conexiones iSCSI en sistemas Linux. Ofrece una interfaz clara y accesible para
descubrir objetivos de almacenamiento, establecer sesiones, configurar la
autenticación y revisar la actividad del sistema, sin necesidad de interactuar
directamente con herramientas de línea de comandos.

El objetivo del proyecto es ofrecer una utilidad fiable y fácil de usar que ayude
a administradores y usuarios avanzados a trabajar con iSCSI de forma más
intuitiva y organizada.

---

## Manuales

- [User manual (English, PDF)](../docs/ISCSI-Util-Manual-EN.pdf)
- [Manual de uso (Español, PDF)](../docs/ISCSI-Util-Manual.pdf)

---

## Propósito

iSCSI‑Util nació para cubrir una necesidad habitual: gestionar objetivos y
sesiones iSCSI de forma sencilla y visualmente estructurada. Aunque las
herramientas iSCSI subyacentes son potentes, pueden resultar difíciles de usar
con eficiencia en el día a día. Esta aplicación presenta esas capacidades a
través de una interfaz moderna centrada en la claridad, la seguridad y la
facilidad de uso.

---

## Funcionalidades principales

- **Descubrimiento de objetivos**  
  Detecta objetivos iSCSI disponibles en un servidor remoto mediante un flujo guiado.

- **Gestión de sesiones**  
  Conecta y desconecta objetivos con información de estado clara y pasos de
  confirmación.

- **Soporte multi-LUN**  
  Los objetivos que exponen varias unidades lógicas se muestran como un objetivo
  con LUNs hijos independientes, cada uno con su dispositivo, sistema de
  archivos, punto de montaje y tamaño.

- **Acciones por LUN**  
  Selecciona un LUN concreto en el panel de objetivos y conéctalo, móntalo,
  inicialízalo o activa el arranque automático sin afectar a los demás.

- **Reescaneo de LUNs en caliente**  
  Detecta LUNs recién expuestos o cambios de capacidad sin reiniciar la sesión
  iSCSI ni desmontar volúmenes. Los sistemas de archivos ext2/3/4, XFS y Btrfs
  montados se amplían en línea cuando crece el dispositivo subyacente.

- **Persistencia segura de arranque**  
  Genera entradas de fstab y systemd con `_netdev`, `nofail` y
  `x-systemd.requires=iscsid.service` para que un arranque sin almacenamiento en
  red no bloquee el sistema.

- **Configuración de autenticación**  
  Configura credenciales CHAP y Mutual CHAP por objetivo, con un panel de
  resumen específico para revisar todas las configuraciones guardadas.

- **Información del sistema y registros**  
  Consulta entradas de log y del servicio para facilitar el diagnóstico y la
  supervisión.

- **Inicialización de discos**  
  Prepara discos iSCSI recién conectados mediante un proceso controlado y
  claramente documentado.

- **Configuración persistente**  
  Guarda los ajustes por objetivo en un formato JSON estructurado para que la
  aplicación recuerde y reutilice las configuraciones.

- **Interfaz moderna multiplataforma**  
  Construida con Avalonia, ofrece una experiencia coherente en entornos Linux.

---

## Instalación

Los paquetes precompilados y los archivos de release están disponibles en la
página de GitHub del proyecto:

**https://github.com/mijocecr/iscsi-util/releases**

Descarga la última versión, extrae el contenido y ejecuta la aplicación
directamente.

iSCSI‑Util está disponible en el Arch User Repository.

Instalar con yay:

```bash
yay -S iscsi-util-bin
```

Instalar con paru:

```bash
paru -S iscsi-util-bin
```

Clonado manual de AUR:

```bash
git clone https://aur.archlinux.org/iscsi-util-bin.git
cd iscsi-util-bin
makepkg -si
```

---

## Ejecutar iSCSI‑Util

### Desde el código fuente:

```bash
git clone https://github.com/mijocecr/iscsi-util.git
cd iscsi-util
dotnet run
```

---

## Requisitos

Para funcionar correctamente, iSCSI‑Util necesita:

- Un sistema Linux con `open-iscsi` instalado  
- `systemd` para gestionar el servicio iSCSI  
- Privilegios administrativos para ciertas operaciones (como conectar objetivos
  o inicializar discos)

---

## Resumen de uso

iSCSI‑Util se organiza en varias secciones, cada una centrada en un aspecto
concreto de la gestión iSCSI:

- **Status** — Revisa información del sistema, estado del servicio iSCSI y
  salud general.
- **Targets** — Descubre y revisa los objetivos iSCSI disponibles.
- **Sessions** — Supervisa las conexiones activas y su estado.
- **Configuration** — Gestiona la autenticación y las opciones avanzadas.
- **Logs** — Inspecciona los mensajes relevantes del sistema.

Cada sección está diseñada para guiar al usuario en los pasos necesarios con
etiquetas claras, diseños estructurados y mensajes informativos.

---

## Registro de cambios

Consulta [CHANGELOG.md](../CHANGELOG.md) para ver los cambios de cada versión.

---

## Contribuir

Se agradecen contribuciones, sugerencias e informes de incidencias. Usa el
rastreador de incidencias de GitHub o envía un pull request para participar en
el desarrollo del proyecto.

---

## Licencia

iSCSI‑Util se distribuye bajo la **Licencia MIT**, que permite el uso,
modificación y distribución libres.

---

Estado del proyecto
---

iSCSI‑Util es estable, seguro y adecuado para uso en producción en servidores
domésticos, homelabs y entornos de pequeñas oficinas. Se centra en la fiabilidad
y no modifica ningún ajuste iSCSI fuera de las acciones explícitas del usuario.

---

<img width="1376" height="768" alt="image" src="https://github.com/user-attachments/assets/f28ea584-7eff-4bfe-a962-ee7d6ed9e68f" />

---

Vídeo en YouTube
---
**https://youtu.be/y89rcjFPikw**
