# LivingLab – Tittskåp i AR

Mall för workshopen där du bygger ett eget **tittskåp** (diorama) i Unity och tittar på det i AR på en Android-telefon.
Mallen fungerar likadant på **Windows** och **Mac**.

---

## 1. Innan workshopen (gör detta hemma – det tar tid)

1. Installera **[Unity Hub](https://unity.com/download)** och logga in med ett (gratis) Unity-konto.
2. Installera Unity-versionen **6000.3.8f1** via Unity Hub → *Installs* → *Install Editor* → *Archive* (eller länken [unity.com/releases/editor/archive](https://unity.com/releases/editor/archive)).
   - Kryssa i modulen **Android Build Support** (med *OpenJDK* och *Android SDK & NDK Tools*).
   - **Mac:** välj versionen för **Apple silicon** om din Mac har en M1/M2/M3/M4-processor (Apple-menyn → *Om den här datorn*). Äldre Macar med Intel-processor tar *Intel*-versionen.
3. Har du en Android-telefon? Kolla att den finns i [listan över ARCore-telefoner](https://developers.google.com/ar/devices) och slå på **Utvecklaralternativ → USB-felsökning**.
   - **Windows:** vissa telefoner (t.ex. Samsung) kan behöva tillverkarens USB-drivrutin för att datorn ska hitta dem.
   - **Mac:** inga drivrutiner behövs.

## 2. Ladda ner projektet

**Enklast:** klicka på den gröna knappen **Code → Download ZIP** här ovanför.

1. Packa upp ZIP-filen.
   - **Windows:** högerklicka → *Extrahera alla*. Öppna **inte** projektet direkt inifrån ZIP-filen.
   - **Mac:** dubbelklicka på ZIP-filen (Safari packar ofta upp den automatiskt i *Hämtade filer*).
2. Lägg mappen på en **kort sökväg utan å, ä, ö eller mellanslag**:
   - **Windows:** t.ex. `C:\Unity\Tittskap` (inte i din OneDrive-mapp)
   - **Mac:** t.ex. `Unity/Tittskap` i din hemmapp (inte på skrivbordet eller i iCloud Drive)
3. Unity Hub → *Projects* → **Add → Add project from disk** → välj mappen (den som innehåller `Assets`).
4. Öppna projektet. Första gången tar det några minuter medan Unity importerar allt.
5. Unity frågar **"Byt till Android?"** → klicka **Byt nu**. Det tar också några minuter.
   (Klickade du *Inte nu*? Använd senare menyn **BTH → Byt plattform till Android** när du vill.)

> Kan du Git? Då går det lika bra med `git clone <adressen till det här repot>`.

## 3. Bygg ditt tittskåp

1. Öppna scenen **`Assets/Diorama/DioramaTemplate.unity`**.
2. I *Hierarchy* finns två delar:
   - **Diorama** – här bygger du. Lägg dina modeller under **Diorama → Environment** och dina ljus under **Diorama → Lights**.
   - **AR-system** – sköter AR-kameran och placeringen. **Rör inte detta.**
3. Kartongen (**CardboardBox**) visar hur stort tittskåpet är. Modellen är nedskalad, så bygg i samma skala som kuberna som redan ligger där.
4. **Ljus:** använd prefab-ljusen i `Assets/Diorama/Prefabs/Lights` (*DioramaPointlight* och *DioramaSpotlight*). Ändra färg, styrka, räckvidd och effekt (blinka, pulsera, fladdra) i komponenten **Diorama Light** – inte i Light-komponenten.

## 4. Testa i AR på telefonen

1. Koppla in telefonen med USB och **tillåt USB-felsökning** på telefonen.
2. **File → Build Profiles** → kontrollera att **Android** är aktiv (annars: **BTH → Byt plattform till Android**).
3. Välj din telefon under *Run Device* och klicka **Build And Run**.
4. Rikta kameran mot en plan yta som en vägg ellet ett bord, vänta tills pilen syns, och tryck på skärmen för att placera tittskåpet.

## 5. Lämna in

1. Spara scenen.
2. Menyn **BTH → Parent and export as package**.
3. Skriv din BTH-akronym och klicka **Export package**.
4. Välj var filen ska sparas. Du får en `.unitypackage`-fil (t.ex. `abcd12_dioramatemplate_20261124T1400.unitypackage`) – det är den du lämnar in.

---

## Vanliga problem

| Problem | Lösning |
|---|---|
| Unity frågar om *Safe Mode* när projektet öppnas | Du har troligen fel Unity-version. Använd **6000.3.8f1**. |
| Konstiga fel om sökvägar eller filer som saknas | Flytta projektet till en kort sökväg utan å/ä/ö/mellanslag och packa upp ZIP-filen först. |
| Rutan *"Android Build Support saknas"* | Stäng Unity, Unity Hub → *Installs* → ⚙ vid 6000.3.8f1 → *Add modules* → kryssa i *Android Build Support*. |
| Telefonen syns inte under *Run Device* | Kontrollera USB-felsökning, byt kabel (vissa kablar kan bara ladda) och godkänn datorn på telefonen. På Windows: installera tillverkarens USB-drivrutin. |
| **Mac:** projektet är väldigt långsamt eller filer saknas | Flytta projektet ut från iCloud Drive / Skrivbordet till en vanlig mapp i hemmappen. |
