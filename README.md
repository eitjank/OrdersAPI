# 📝 Projekto aprašymas

Šis projektas yra **maža užsakymų valdymo API**, skirta tvarkyti produktus ir užsakymus.  
- Leidžia kurti, peržiūrėti ir trinti produktus  
- Leidžia kurti ir peržiūrėti užsakymus su automatiškai apskaičiuota bendra suma  
- Patikrina duomenų validumą ir neegzistuojančius produktus  
- Užtikrina aiškią architektūrą ir lengvą testavimą  

# 📌 Projekto struktūros paaiškinimas

Ši API yra padalinta į kelis aiškius sluoksnius, kad kodas būtų tvarkingas, testuojamas ir lengvai plečiamas.

# 📂 Controllers

- Atsakingi už HTTP užklausų priėmimą
- Atlieka įeinančių duomenų validavimą
- Neturi verslo logikos
- Kviečia tik Services sluoksnio metodus

# ⚙️ Services

- Čia gyvena pagrindinė verslo logika:
  - kainos skaičiavimas
  - produktų tikrinimas
  - trūkstamų produktų identifikavimas
- Services sluoksnis bendrauja su duomenų baze per `AppDbContext`
- Paslaugos nenaudoja HTTP — jos grynos ir lengvai testuojamos

# 📦 DTOs

- Naudojami tam, kad controlleriai nepriimtų tiesioginių EF Core modelių
- Leidžia tiksliai kontroliuoti:
  - kokie duomenys gali būti paduodami
  - kokia validacija turi galioti
- Apsaugo nuo netinkamų ar pavojingų request’ų

# 🗄️ Data (`AppDbContext`)

- Aprašyti visi EF Core duomenų modeliai
- Naudojamas `OwnsMany` ryšys tarp `Order → OrderItems`
- Užtikrina tvarkingą ir aiškią modelio struktūrą

# 🧪 Tests

- Projektas turi unit testus tiek controlleriams, tiek services sluoksniui
- Testai tikrina:
  - total price skaičiavimą
  - įvesties validaciją
  - produktų egzistavimo tikrinimą
  - CRUD veikimą
- Testai garantuoja, kad logika išlieka stabili plečiant projektą

# 🛡️ Klaidų valdymas

- Klaidos tvarkomos keliais lygiais:

## 1️⃣ ModelState validacija

- DTO atributai: `[Required]`, `[Range]`
- Netinkami request’ai → `400 BadRequest`


## 2️⃣ Verslo logikos validacija (Services)

- Patikrinami trūkstami produktai
- Grąžinama aiški klaida su informacija apie trūkstamus produktus
```json
{
  "error": "One or more productIds do not exist.",
  "missing": [5, 6]
}
```
## 3️⃣ 404 NotFound

- Grąžinama, kai:
  - produktas nerastas
  - užsakymas nerastas

## 4️⃣ Aiškus JSON formatas

- Visos klaidos pateikiamos aiškia JSON struktūra, kurią lengvai apdoroja frontend


# 🚀 Galimi sistemos plėtimo būdai

## 1. Autentifikacija ir vartotojai

- Registracija / login
- JWT tokenai
- Užsakymų priskyrimas vartotojams

## 2. Nuolaidų sistema

- Procentinės nuolaidos
- Kuponų kodai
- Sezoninės kainos
- Nuolaidos visam užsakymui arba konkrečioms prekėms

## 3. Užsakymų statusai

- Pending
- Paid
- Shipped
- Cancelled

- Logika būtų implementuota `OrderService`

## 4. Produktų kategorijos ir inventorius

- Likučio tikrinimas prieš kuriant užsakymą
- Produktų kategorijos (pvz., „Elektronika“, „Maistas“)
- Kainų istorija

## 5. Pagalbiniai endpoint’ai

- Paieška
- Filtravimas
- Rikiavimas
- Pagination

## 6. Perėjimas į tikrą DB

- Dabar naudojama `InMemoryDatabase`
- Galima migruoti į:
  - SQL Server
  - PostgreSQL
  - MySQL
- Su EF Core migracijomis ir realiu duomenų saugojimu
