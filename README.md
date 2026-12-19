# GodOS

A simple operating system with a text console, written in C# on [Cosmos Gen3](https://cosmosos.github.io).
It can mount a disk with a FAT32 file system and supports basic file operations.

Polish version: [READMEPL.pl.md](READMEPL.pl.md)

```
  /$$$$$$                  /$$  /$$$$$$   /$$$$$$
 /$$__  $$                | $$ /$$__  $$ /$$__  $$
| $$  \__/  /$$$$$$   /$$$$$$$| $$  \ $$| $$  \__/
| $$ /$$$$ /$$__  $$ /$$__  $$| $$  | $$|  $$$$$$
| $$|_  $$| $$  \ $$| $$  | $$| $$  | $$ \____  $$
| $$  \ $$| $$  | $$| $$  | $$| $$  | $$ /$$  \ $$
|  $$$$$$/|  $$$$$$/|  $$$$$$$|  $$$$$$/|  $$$$$$/
 \______/  \______/  \_______/ \______/  \______/
```

## Table of contents

- [Requirements](#requirements)
- [Project structure](#project-structure)
- [Running in QEMU](#running-in-qemu)
- [Running in VMware](#running-in-vmware)
- [First run and formatting the disk](#first-run-and-formatting-the-disk)
- [Commands](#commands)
- [Paths and file system](#paths-and-file-system)
- [Running on a real computer](#running-on-a-real-computer)
- [Troubleshooting](#troubleshooting)

## Requirements

- **Cosmos Gen3** installed, with the `cosmos` command-line tool available (installation instructions are in the [official documentation](https://cosmosos.github.io)).
- The **.NET SDK** version required by Cosmos Gen3.
- **QEMU** (launched by `cosmos run`) or **VMware Workstation / Player** for testing in a virtual machine.
- Disk support enabled in the `.csproj` file (it is on by default):

```xml
<PropertyGroup>
  <CosmosEnableStorage>true</CosmosEnableStorage>
</PropertyGroup>
```

## Project structure

| File                  | Description                                                                  |
| --------------------- | ---------------------------------------------------------------------------- |
| `Kernel.cs`           | System entry point: logo, version, disk mounting, command loop.              |
| `ConsoleCommands.cs`  | All console commands (`help`, `dir`, `diskformat`, ...).                     |
| `WriteMessage.cs`     | Colored messages (`[Error]`, `[Warning]`, `[Info]`, `[Ok]`) and boot animation. |

## Running in QEMU

Run all commands in a terminal (e.g. PowerShell) in the **project directory**, the one that contains the `.csproj` file.

### 1. Create an empty disk image (once)

The disk image is an empty 128 MB file. If you have `qemu-img`:

```console
qemu-img create disk.img 128M
```

Without `qemu-img` (PowerShell):

```powershell
$f = [System.IO.File]::Create((Join-Path $PWD "disk.img")); $f.SetLength(128MB); $f.Close()
```

### 2. Run the system with the disk

```console
cosmos run --disk disk.img
```

Always add `--disk disk.img`. Without this argument the kernel starts without a disk and only sees the CD it boots from.
The **Run** button in Visual Studio does not add this argument, so for tests with a disk start the kernel from the terminal.

`disk.img` keeps your data between runs. To start from scratch, delete it and create it again.

## Running in VMware

1. Build an ISO image with `cosmos build` and use it as the CD drive of a new virtual machine.
2. Add a virtual disk of type **SATA** or **NVMe** to the machine:
   - shut the virtual machine down completely (not suspend),
   - *Edit virtual machine settings*, then *Add → Hard Disk*,
   - choose **SATA** or **NVMe** as the disk type.
3. Start the machine.

Cosmos Gen3 only sees SATA (AHCI), NVMe, virtio-blk and USB disks. The default IDE or SCSI disk in VMware will not be detected, and `diskformat` will report `No writable disk found!`. The controller type of an existing disk cannot be changed, so remove the old disk and add a new one.

## First run and formatting the disk

A new, empty disk has no partition table and no file system. On the first start you will see:

```
[Warning] No partitions found. Type 'diskformat' to prepare the disk.
```

Then type:

```
diskformat
```

The command:

1. prints which disk, and of what size, is about to be erased, and asks you to type its name (e.g. `sata0`) as confirmation,
2. creates a GPT partition table and one partition covering the whole disk,
3. formats the partition as **FAT32** with the label `GODOS`,
4. restarts the system after 5 seconds.

After the restart the disk mounts automatically at `/mnt` (`[Ok] Disk mounted at /mnt`).

> **Warning:** `diskformat` erases all data on the selected disk and cannot be undone. Use it only in a virtual machine or on a disk you do not care about.

## Commands

| Command      | Description                                                      | Example                 |
| ------------ | ---------------------------------------------------------------- | ----------------------- |
| `help`       | lists available commands                                         | `help`                  |
| `info`       | shows information about the system                               | `info`                  |
| `version`    | shows the GodOS version                                          | `version`               |
| `clear`      | clears the screen                                                | `clear`                 |
| `disks`      | lists detected disks (name and size)                             | `disks`                 |
| `diskspace`  | shows free space on the mounted disk                             | `diskspace`             |
| `diskformat` | formats the disk as FAT32 (after confirmation) and restarts      | `diskformat`            |
| `echo`       | writes text to a file: `echo {text}>{file}`                      | `echo hello>a.txt`      |
| `openfile`   | displays the contents of a file                                  | `openfile a.txt`        |
| `dir`        | lists directories and files in the current directory             | `dir`                   |
| `exit`       | shuts the system down (after confirming with `y`)                | `exit`                  |

File commands (`echo`, `openfile`, `dir`, `diskspace`) only work when a disk is mounted. Otherwise you will see `Disk is not mounted! Use 'diskformat' first.`

## Paths and file system

Cosmos Gen3 uses Unix-style paths instead of drive letters:

- the disk is mounted at `/mnt`,
- the prompt shows the current directory, e.g. `/mnt/>`,
- a file name without `/` is resolved from `/mnt/` (`a.txt` means `/mnt/a.txt`),
- a full path starts with `/` (e.g. `/mnt/data/a.txt`).

The console runs in 80x25 character mode.

## Running on a real computer

Consider this only after thorough testing in a virtual machine.

- Use a **spare computer**, and write the ISO to a USB stick you can afford to overwrite (`cosmos build` produces an ISO image).
- **Do not run `diskformat`** if the computer has a disk with your data. The command picks the first disk that is not a CD drive, and that may be your real disk. The safest option is to disconnect data disks before testing.
- File commands (`echo` and others) write to the mounted FAT partition if GodOS finds one.
- Turn off **Secure Boot** in BIOS/UEFI, because an unsigned kernel will not start.
- Gen3 only has drivers for selected controllers (SATA/AHCI, NVMe, virtio-blk, USB), so on some computers the disk or the keyboard may not work.

## Troubleshooting

| Symptom                                                   | Cause and fix                                                                                              |
| --------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------- |
| `Disk image not found: 'disk.img'`                        | The file does not exist or you are in the wrong directory. Create it (see above) in the project directory. |
| `No writable disk found!`                                 | The kernel cannot see a disk. In QEMU add `--disk disk.img`, in VMware use a SATA or NVMe disk.            |
| `No partitions found` / `No FAT volume found`             | The disk is empty. Type `diskformat`.                                                                      |
| `cdrom0 is read-only`                                     | The CD drive was picked for formatting. Run with a disk (`--disk disk.img`).                               |
| Black screen after `KernelConsole initialized`            | Check that the kernel does not call `Console.SetWindowSize`, which does not work in Gen3.                  |
| `qemu-img` is not recognized                              | You can create `disk.img` in PowerShell (see above), `qemu-img` is not required.                           |
| `Get-Item : Cannot find path ... disk.img`                | Use `Join-Path $PWD "disk.img"` when creating the file so it is created in the current directory.          |
