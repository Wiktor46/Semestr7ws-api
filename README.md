## Pierwotna wersja zapisu konceptu ##

temat projektu: aplikacja ala przemienniki.net

wiadomo, jedno REST API.

Jakie aplikacje: backend, web, mobilka

aplikacja będąca listą przemienników krótkofalarskich. Znajdź przemiennik 2m lub 70cm w swoim regionie.
Wysweitlanie na całej mapce openstreetmap prawie 250 polskich przemiennikow. filtrowanie według:
pasma (2m,70cm), okręgu, emisji (FM, DMR, DSTAR, C4FM), stanu (aktywny, nieznany, nieaktywny),
koniecznie baza danych na osobnym pliku!

co robi mobilka: mapa. czyli wyswietlanie. po zalogowaniu się dostęp do takich funkcji, jak zgłoszenie nowego przemiennika, dodanie łączności na przemienniku.

co robi web: panel admina.

technologie: backend: c# dotnet web: vue.js + tailwind, mobile react native, expo


Backend: co musi mieć? Bazy danych:
repeaters.db   users.db

co ma baza przemienników?

znak wywowałczy + okręg wywoławczy + tryb + siec + pasmo + czestotliwosc rx + czestotliwosc tx + ctcss ( rx / tx) + moc W + status + qth + wspolrzedne + wysokosc npm (m) + wysokosc nad gruntem (m) + data wygasniecia pozwolenia


okręgi: 1-9
tryby: Fm, dmr, dstar, c4fm
siec: (puste jeśli brak), fmlink, fmpoland, echolink, sqlink, minilink
pasmo: 10,6,2,70c,23c.
ctcss: 67.0, 69.3, 71.9, 74.4, 77.0, 79.7, 82.5, 85.4, 88.5, 91.5, 94.8, 97.4, 100.0, 103.5, 107.2, 110.9, 114.8, 118.8, 123.0, 127.3, 131.8, 136.5, 141.3, 146.2, 151.4, 156.7, 159.8, 162.2, 165.5, 167.9, 171.3, 173.8, 177.3, 179.9, 183.5, 186.2, 189.9, 192.8, 196.6, 199.5, 203.5, 206.5, 210.7, 218.1, 225.7, 229.1, 233.6, 241.8, 250.3, 254.1
status: aktywny, nieaktywny, testowany
moc: 1-15W.


baza userów:

znak, imie, nazwisko, qth.

---

### Uruchomienie projektu:

1. **Backend (.NET 8 Web API):**
   ```bash
   dotnet run --project src/Semestr7ws.Api/Semestr7ws.Api.csproj
   ```
   - API i Swagger UI: `http://localhost:5011`
   - Domyślny administrator: `SP0ADMIN` / `Admin123!`
   - Testowy użytkownik: `SP5KAB` / `Krotkofalowiec123!`

2. **Panel Admina (Vue.js + Tailwind):**
   ```bash
   cd web
   npm run dev
   ```
   - Dostępny pod adresem: `http://localhost:5173`
   - Umożliwia zarządzanie przemiennikami, akceptację/odrzucanie zgłoszeń oraz moderację użytkowników.



