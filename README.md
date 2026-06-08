# Domowy Budżet

Aplikacja webowa do zarządzania domowym budżetem napisana w .NET 10 (Blazor Web App, Interactive Server) z MudBlazor, Entity Framework Core i PostgreSQL. Całość uruchamiana w Dockerze.

## Funkcje

- Rejestracja i logowanie (e-mail + hasło, wielu użytkowników, dane rozdzielone per konto)
- Wydatki i przychody w dowolnych kategoriach (każdy użytkownik ma własne kategorie)
- Pulpit z bilansem miesiąca i wykresem kołowym udziału kategorii
- Lista transakcji z filtrami (miesiąc, typ) oraz dodawaniem / edycją / usuwaniem
- Transakcje cykliczne (codziennie / co tydzień / co miesiąc) generowane automatycznie w tle
- Miesięczne podsumowania z wykresem trendu przychodów i wydatków
- Jasny / ciemny motyw

## Stos technologiczny

| Warstwa      | Technologia                                  |
|--------------|----------------------------------------------|
| Frontend/UI  | Blazor Web App (Interactive Server), MudBlazor 9 |
| Backend      | ASP.NET Core 10                              |
| Autoryzacja  | ASP.NET Core Identity (cookie)              |
| ORM          | Entity Framework Core 10 + Npgsql           |
| Baza danych  | PostgreSQL 17                               |
| Konteneryzacja | Docker + docker compose                   |

## Szybki start (Docker)

Wymagany jest tylko Docker Desktop (z Docker Compose).

```bash
# 1. (opcjonalnie) skopiuj plik z domyślnymi danymi do bazy
cp .env.example .env

# 2. zbuduj i uruchom
docker compose up --build
```

Aplikacja będzie dostępna pod adresem: http://localhost:8080

Baza danych PostgreSQL działa w osobnym kontenerze, a jej dane są trzymane w wolumenie `db-data` (przeżywają restart kontenerów). Schemat bazy tworzy się automatycznie przy pierwszym starcie aplikacji.

### Pierwsze kroki w aplikacji

1. Wejdź na http://localhost:8080 — zostaniesz przekierowany na ekran logowania.
2. Kliknij **Zarejestruj się** i utwórz konto (hasło min. 6 znaków).
3. Po rejestracji dostajesz zestaw domyślnych kategorii — możesz je edytować w zakładce **Kategorie**.
4. Dodawaj transakcje w zakładce **Transakcje**, definiuj płatności stałe w **Cykliczne** i śledź wyniki na **Pulpicie** oraz w **Podsumowaniach**.

## Konfiguracja

Zmienne środowiskowe (np. w pliku `.env`):

| Zmienna             | Domyślnie    | Opis                        |
|---------------------|--------------|-----------------------------|
| `POSTGRES_DB`       | `homebudget` | nazwa bazy danych           |
| `POSTGRES_USER`     | `postgres`   | użytkownik bazy             |
| `POSTGRES_PASSWORD` | `postgres`   | hasło do bazy               |

Łańcuch połączenia aplikacji ustawiany jest automatycznie w `docker-compose.yml`
(`ConnectionStrings__DefaultConnection`). Przy uruchomieniu lokalnym (bez Dockera)
używana jest wartość z `appsettings.json`.

## Uruchomienie lokalne (bez Dockera)

Wymaga .NET 10 SDK oraz działającego PostgreSQL na `localhost:5432`.

```bash
cd src/HomeBudget
dotnet run
```

## Struktura projektu

```
HomeBudget/
├─ docker-compose.yml         # PostgreSQL + aplikacja
├─ Dockerfile                 # build i obraz aplikacji
└─ src/HomeBudget/
   ├─ Program.cs              # konfiguracja DI, auth, EF, MudBlazor
   ├─ Data/                   # model danych + DbContext + dane domyślne
   ├─ Services/               # logika podsumowań + worker transakcji cyklicznych
   └─ Components/
      ├─ Account/             # logowanie / rejestracja / wylogowanie
      ├─ Layout/              # layout MudBlazor + menu
      └─ Pages/               # Pulpit, Transakcje, Kategorie, Cykliczne, Podsumowania
```
