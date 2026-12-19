# GodOS

Prosty system operacyjny z konsolą tekstową, napisany w C# na [Cosmos Gen3](https://cosmosos.github.io).
Potrafi zamontować dysk z systemem plików FAT32 i obsługuje podstawowe operacje na plikach.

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

## Spis treści

- [Wymagania](#wymagania)
- [Struktura projektu](#struktura-projektu)
- [Uruchamianie w QEMU](#uruchamianie-w-qemu)
- [Uruchamianie w VMware](#uruchamianie-w-vmware)
- [Pierwsze uruchomienie i formatowanie dysku](#pierwsze-uruchomienie-i-formatowanie-dysku)
- [Komendy](#komendy)
- [Ścieżki i system plików](#ścieżki-i-system-plików)
- [Uruchamianie na prawdziwym komputerze](#uruchamianie-na-prawdziwym-komputerze)
- [Rozwiązywanie problemów](#rozwiązywanie-problemów)

## Wymagania

- Zainstalowany **Cosmos Gen3** wraz z narzędziem `cosmos` w wierszu poleceń (instrukcja instalacji w [oficjalnej dokumentacji](https://cosmosos.github.io)).
- **.NET SDK** w wersji wymaganej przez Cosmos Gen3.
- **QEMU** (uruchamiane przez `cosmos run`) lub **VMware Workstation / Player** do testowania w maszynie wirtualnej.
- Włączona obsługa dysków w pliku `.csproj` (domyślnie jest włączona):

```xml
<PropertyGroup>
  <CosmosEnableStorage>true</CosmosEnableStorage>
</PropertyGroup>
```

## Struktura projektu

| Plik                  | Opis                                                                   |
| --------------------- | ---------------------------------------------------------------------- |
| `Kernel.cs`           | Punkt startowy systemu: logo, wersja, montowanie dysku, pętla komend. |
| `ConsoleCommands.cs`  | Wszystkie komendy konsoli (`help`, `dir`, `diskformat`, ...).          |
| `WriteMessage.cs`     | Kolorowe komunikaty (`[Error]`, `[Warning]`, `[Info]`, `[Ok]`) i animacja startowa. |

## Uruchamianie w QEMU

Wszystkie polecenia wpisuj w terminalu (np. PowerShell) w **katalogu projektu**, czyli tam, gdzie leży plik `.csproj`.

### 1. Utwórz pusty obraz dysku (tylko raz)

Obraz dysku ma 128 MB i jest pustym plikiem. Jeśli masz `qemu-img`:

```console
qemu-img create disk.img 128M
```

Bez `qemu-img` (PowerShell):

```powershell
$f = [System.IO.File]::Create((Join-Path $PWD "disk.img")); $f.SetLength(128MB); $f.Close()
```

### 2. Uruchom system z dyskiem

```console
cosmos run --disk disk.img
```

Zawsze dodawaj `--disk disk.img`. Bez tego argumentu kernel startuje bez dysku i widzi tylko płytę, z której bootuje.
Przycisk **Run** w Visual Studio nie dodaje tego argumentu, więc do testów z dyskiem uruchamiaj kernel z terminala.

Plik `disk.img` zachowuje dane między uruchomieniami. Aby zacząć od zera, usuń go i utwórz ponownie.

## Uruchamianie w VMware

1. Zbuduj obraz ISO poleceniem `cosmos build` i użyj go jako napędu CD w nowej maszynie wirtualnej.
2. Dodaj do maszyny wirtualny dysk typu **SATA** albo **NVMe**:
   - wyłącz maszynę wirtualną (pełne wyłączenie, nie suspend),
   - *Edit virtual machine settings*, a potem *Add → Hard Disk*,
   - jako typ dysku wybierz **SATA** albo **NVMe**.
3. Uruchom maszynę.

Cosmos Gen3 widzi tylko dyski SATA (AHCI), NVMe, virtio-blk i USB. Domyślny dysk IDE albo SCSI z VMware nie będzie wykryty i `diskformat` zgłosi błąd `No writable disk found!`. Typu kontrolera istniejącego dysku nie da się zmienić, więc usuń stary dysk i dodaj nowy.

## Pierwsze uruchomienie i formatowanie dysku

Nowy, pusty dysk nie ma tablicy partycji ani systemu plików. Przy pierwszym starcie zobaczysz:

```
[Warning] No partitions found. Type 'diskformat' to prepare the disk.
```

Wpisz wtedy:

```
diskformat
```

Komenda:

1. wypisze, który dysk i jakiego rozmiaru zostanie skasowany, i poprosi o wpisanie jego nazwy (np. `sata0`) jako potwierdzenie,
2. utworzy tablicę partycji GPT i jedną partycję na cały dysk,
3. sformatuje partycję do **FAT32** z etykietą `GODOS`,
4. zrestartuje system po 5 sekundach.

Po restarcie dysk zamontuje się sam w `/mnt` (`[Ok] Disk mounted at /mnt`).

> **Uwaga:** `diskformat` kasuje wszystkie dane na wybranym dysku bez możliwości cofnięcia. Używaj go tylko w maszynie wirtualnej albo na dysku, na którym nic Ci nie zależy.

## Komendy

| Komenda      | Opis                                                          | Przykład                |
| ------------ | ------------------------------------------------------------- | ----------------------- |
| `help`       | wyświetla listę komend                                        | `help`                  |
| `info`       | wyświetla informacje o systemie                               | `info`                  |
| `version`    | wyświetla wersję GodOS                                        | `version`               |
| `clear`      | czyści ekran                                                  | `clear`                 |
| `disks`      | wypisuje wykryte dyski (nazwa i rozmiar)                      | `disks`                 |
| `diskspace`  | wyświetla wolne miejsce na zamontowanym dysku                 | `diskspace`             |
| `diskformat` | formatuje dysk do FAT32 (po potwierdzeniu) i restartuje system | `diskformat`            |
| `echo`       | zapisuje tekst do pliku: `echo {tekst}>{plik}`                | `echo hello>a.txt`      |
| `openfile`   | wyświetla zawartość pliku                                     | `openfile a.txt`        |
| `dir`        | wypisuje katalogi i pliki w bieżącym katalogu                 | `dir`                   |
| `exit`       | wyłącza system (po potwierdzeniu `y`)                         | `exit`                  |

Komendy plikowe (`echo`, `openfile`, `dir`, `diskspace`) działają tylko wtedy, gdy dysk jest zamontowany. W przeciwnym razie zobaczysz `Disk is not mounted! Use 'diskformat' first.`

## Ścieżki i system plików

Cosmos Gen3 używa ścieżek w stylu Unix, a nie liter dysków:

- dysk jest zamontowany w katalogu `/mnt`,
- prompt pokazuje bieżący katalog, np. `/mnt/>`,
- nazwa pliku bez `/` jest liczona od `/mnt/` (`a.txt` oznacza `/mnt/a.txt`),
- pełna ścieżka zaczyna się od `/` (np. `/mnt/dane/a.txt`).

Konsola działa w trybie 80x25 znaków.

## Uruchamianie na prawdziwym komputerze

Rozważ to dopiero po dokładnym przetestowaniu w maszynie wirtualnej.

- Używaj **zapasowego komputera**, a ISO zapisz na pendrive'ie, który możesz nadpisać (`cosmos build` tworzy obraz ISO).
- **Nie wpisuj `diskformat`**, jeśli w komputerze jest dysk z danymi. Komenda wybiera pierwszy dysk, który nie jest napędem CD, i może to być Twój prawdziwy dysk. Najbezpieczniej odłącz dyski z danymi przed testem.
- Komendy plikowe (`echo` i inne) zapisują na zamontowanej partycji FAT, jeśli GodOS taką znajdzie.
- Wyłącz **Secure Boot** w BIOS/UEFI, bo niepodpisany kernel się nie uruchomi.
- Gen3 ma sterowniki tylko dla wybranych kontrolerów (SATA/AHCI, NVMe, virtio-blk, USB), więc na części komputerów dysk albo klawiatura mogą nie działać.

## Rozwiązywanie problemów

| Objaw                                                     | Przyczyna i rozwiązanie                                                                                      |
| --------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------ |
| `Disk image not found: 'disk.img'`                        | Plik nie istnieje albo jesteś w złym katalogu. Utwórz go (patrz wyżej) w katalogu projektu.                  |
| `No writable disk found!`                                 | Kernel nie widzi dysku. W QEMU dodaj `--disk disk.img`, w VMware użyj dysku SATA lub NVMe.                   |
| `No partitions found` / `No FAT volume found`             | Dysk jest pusty. Wpisz `diskformat`.                                                                         |
| `cdrom0 is read-only`                                     | Do formatowania wybrany został napęd CD. Uruchom z dyskiem (`--disk disk.img`).                              |
| Czarny ekran po komunikacie `KernelConsole initialized`  | Sprawdź, czy kernel nie wywołuje `Console.SetWindowSize`, które nie działa w Gen3.                           |
| `qemu-img` nie jest rozpoznawane                          | Plik `disk.img` możesz utworzyć w PowerShellu (patrz wyżej), `qemu-img` nie jest potrzebny.                  |
| `Get-Item : Cannot find path ... disk.img`                | Użyj `Join-Path $PWD "disk.img"` przy tworzeniu pliku, żeby powstał w bieżącym katalogu.                     |
