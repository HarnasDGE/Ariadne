# Ariadne - Setup Instructions

## Wymagania systemowe
- Windows 10/11 (64-bit)
- .NET 8.0 SDK
- Visual Studio 2022 lub Visual Studio Code

## Instalacja środowiska

### 1. Zainstaluj .NET 8.0 SDK
Pobierz i zainstaluj z: https://dotnet.microsoft.com/download/dotnet/8.0

### 2. Klonuj lub pobierz projekt
```bash
git clone <repository-url>
cd ariadne
```

### 3. Przywróć pakiety NuGet
```bash
dotnet restore
```

### 4. Uruchom aplikację

#### Opcja A: Visual Studio
1. Otwórz `Ariadne.sln` w Visual Studio
2. Ustaw `Ariadne.Core` jako startup project
3. Naciśnij F5 lub kliknij "Start"

#### Opcja B: Linia komend
```bash
cd src/Ariadne.Core
dotnet run
```

#### Opcja C: Visual Studio Code
1. Otwórz folder główny w VS Code
2. Zainstaluj rozszerzenie "C# Dev Kit"
3. Otwórz Terminal i uruchom: `dotnet run --project src/Ariadne.Core`

## Co powinno się stać po uruchomieniu:

1. **Okno główne aplikacji** - pojawi się minimalistyczny interfejs z przyciskami Start/Stop Recording
2. **Ikona w system tray** - szara ikona "Ariadne - Meeting Transcription" w prawym dolnym rogu
3. **Utworzenie folderów** - automatyczne stworzenie folderów:
   - `%USERPROFILE%/Documents/Ariadne/Transcriptions`
   - `%USERPROFILE%/Documents/Ariadne/Summaries`
4. **Plik ustawień** - utworzony w `%APPDATA%/Ariadne/settings.json`

## Testowanie funkcjonalności:

1. **Kliknij "Start Recording"** - ikona w tray zmieni kolor na zielony + powiadomienie
2. **Kliknij "Stop Recording"** - ikona wróci do szarej + powiadomienie
3. **Minimalizacja do tray** - zamknięcie okna ukryje aplikację do tray
4. **Menu kontekstowe tray** - PPM na ikonie pokaże opcje: Open, Settings, Exit
5. **Quick Actions** - przyciski do otwierania folderów transkrypcji/podsumowań

## Aktualna funkcjonalność (v0.1):
✅ Podstawowy interfejs WPF z nowoczesnym designem  
✅ System tray z kolorową ikoną (szary/zielony)  
✅ MVVM pattern z dependency injection  
✅ Zarządzanie ustawieniami (persistent w JSON)  
✅ Tworzenie folderów wyjściowych  
✅ Symulacja nagrywania (bez rzeczywistego audio capture)  

## Następne kroki rozwoju:
🔄 Audio capture z NAudio/WASAPI  
🔄 Integracja OpenAI Whisper  
🔄 Speaker diarization  
🔄 Chrome extension dla Google Meet  
🔄 AI summarization  
🔄 Okno ustawień  

## Rozwiązywanie problemów:

### Aplikacja się nie uruchamia
- Sprawdź czy masz zainstalowany .NET 8.0 SDK
- Uruchom `dotnet --version` w terminalu
- Sprawdź czy wszystkie pakiety NuGet zostały pobrane: `dotnet restore`

### Błędy kompilacji
- Sprawdź czy projekt jest skonfigurowany dla Windows (`net8.0-windows`)
- Upewnij się, że UseWPF jest włączone w .csproj

### Brak ikony w system tray
- Aplikacja wymaga Windows 10/11
- Sprawdź czy System.Windows.Forms jest poprawnie zainstalowane