# BudgetPlanner – Persönlicher Haushalts- und Budgetmanager

![Hauptfenster](Screenshots/1.png)

## Projektübersicht
**BudgetPlanner** ist eine Desktop-Anwendung, entwickelt in **C# WPF**, die dir hilft, Einnahmen und Ausgaben einfach zu verwalten.  
Die Anwendung speichert alle Daten lokal in einer JSON-Datei (`transactions.json`), sodass keine zusätzliche Datenbank nötig ist.  

Die App ist **responsiv**, passt sich automatisch an unterschiedliche Fenstergrößen an und bietet Filterfunktionen nach **Kategorie** und **Monat**.

---

## Funktionen

- **Neue Transaktion hinzufügen**  
  - Datum, Kategorie, Betrag, Notiz und Einnahme/Ausgabe auswählen.
- **Transaktionen löschen**  
  - Einzelne Einträge über den „X“-Button entfernen.
- **Filterfunktion**  
  - Nach Kategorie und Monat filtern.
- **Monatsübersicht**  
  - Anzeige der gesamten Einnahmen und Ausgaben des gewählten Monats.
- **Lokale Datenspeicherung**  
  - Alle Daten werden in `transactions.json` gespeichert.
- **Responsive UI**  
  - Passt sich automatisch an die Fenstergröße an.

---

## Technische Details

- **Programmiersprache:** C# (.NET 6 oder höher empfohlen)  
- **Framework:** WPF  
- **Architektur:** MVVM  
- **Datenbindung:** `INotifyPropertyChanged` implementiert  
- **Commands:** Add/Delete über `RelayCommand`  
- **Filter:** Kategorie & Monat

---

## ToDo / Erweiterungen

CSV-Export der Transaktionen

Diagramme für Einnahmen/Ausgaben pro Monat

Mehrsprachigkeit (Deutsch/Englisch)

Dark Mode / Theme-Auswahl

---

## Installation & Nutzung

1. **Repository klonen:**
   ```bash
   git clone https://github.com/DEIN_USERNAME/BudgetPlanner.git

2.	Projekt öffnen:
	Öffne die .sln-Datei in Visual Studio 2022 oder höher.
	
3.	Projekt starten:
	Drücke F5 oder Start Debugging.
	
4.	JSON-Daten:						
	transactions.json wird automatisch im Projektverzeichnis erstellt.	
    Vorhandene Daten werden beim Start geladen.

