# World Game

Aplikacja edukacyjno‑rozrywkowa stworzona w technologii **C# / WPF** z pełną architekturą **MVVM** oraz integracją z lokalną bazą danych **MySQL**. Celem gry jest odgadnięcie wylosowanego państwa na podstawie zestawu wizualnych podpowiedzi dotyczących populacji, powierzchni, kontynentu, języka, ustroju, regionu oraz roku niepodległości.

Projekt został wykonany jako kompletna aplikacja desktopowa z czterema ekranami, logiką gry, systemem zapisu wyników oraz pełną dokumentacją techniczną.

---

## Funkcjonalności

- losowanie państwa z bazy danych MySQL,
- wpisywanie propozycji kraju i otrzymywanie wizualnych podpowiedzi,
- porównywanie cech państw (populacja, powierzchnia, język, kontynent itd.),
- kolorowe ikony oznaczające zgodność, częściową zgodność lub brak danych,
- licznik czasu i licznik prób,
- zapis wyniku gracza do bazy danych,
- tabela wyników z sortowaniem po czasie,
- pełna nawigacja między ekranami (Menu → Gra → Podsumowanie → Wyniki).

---

## Technologie

- **C# / .NET Framework**
- **WPF (Windows Presentation Foundation)**
- **MVVM (Model–View–ViewModel)**
- **MySQL + MySql.Data.MySqlClient**
- **XAMPP (lokalny serwer MySQL)**
- **Material Design in XAML Toolkit**
- **DispatcherTimer** (odmierzanie czasu)
- **Visual Studio**

---

## Architektura

Projekt został zbudowany zgodnie z wzorcem **MVVM**, z wyraźnym podziałem na:

- **Model** – logika gry, struktury danych, komunikacja z MySQL  
- **ViewModel** – logika widoku, komendy, powiązania danych  
- **View** – interfejs użytkownika w XAML  
- **Services** – nawigacja między ekranami  
- **Helpers** – RelayCommand, ViewModelBase  
- **Images** – ikony i zasoby graficzne  

Mechanizm **INotifyPropertyChanged** zapewnia automatyczne odświeżanie UI, a **RelayCommand** obsługuje akcje użytkownika bez kodu-behind.

---

## Widoki aplikacji

- **MenuView** – ekran startowy  
- **GameView** – główny ekran rozgrywki  
- **GameSummaryView** – podsumowanie gry i zapis wyniku  
- **UserTableView** – tabela wyników  
- **CountryGuessControl** – komponent prezentujący porównanie cech państw  

---

## Baza danych

Aplikacja korzysta z lokalnej bazy **MySQL** uruchamianej przez XAMPP.

Wykorzystywane tabele:

- `country` – dane państw (populacja, powierzchnia, kontynent, ustrój, rok)  
- `countrylanguage` – języki przypisane do państw  
- `users`, `scores` – dane graczy i ich wyników  

Komunikacja odbywa się przez klasę `SqlConnection` z zapytaniami parametryzowanymi.

---

## Uruchamianie projektu

1. Uruchom lokalny serwer MySQL (XAMPP).
2. Zaimportuj bazę danych `world.sql`.
3. Otwórz projekt w Visual Studio.
4. Upewnij się, że w pliku `SqlConnection.cs` znajdują się poprawne dane połączenia.
5. Uruchom aplikację (`F5`).

---

## Dokumentacja

Pełna dokumentacja techniczna projektu znajduje się w folderze:

`/Documentation/Dokumentacja___World_Game.pdf`

Zawiera opis architektury, implementacji, widoków, testów oraz możliwych rozszerzeń.

---

## Zrzuty ekranu

- ekran główny (menu),
- ekran gry z podpowiedziami,
- podsumowanie gry,
- tabela wyników.

---

## Autorzy

- Grzegorz Brzezina  
- Maciej Kimla  
- Szymon Mokry  

---

