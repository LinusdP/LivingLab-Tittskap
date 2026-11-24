# LivingLab – Tittskåp i AR

Mall för workshopen där du bygger ett eget **tittskåp** (diorama) i Unity och tittar på det i AR på en Android-telefon.

---

## 1. Innan workshopen (gör detta hemma – det tar tid)

1. Installera **[Unity Hub](https://unity.com/download)** och logga in med ett (gratis) Unity-konto.
2. Installera Unity-versionen **6000.3.8f1** via Unity Hub → *Installs* → *Install Editor* → *Archive* (eller länken [unity.com/releases/editor/archive](https://unity.com/releases/editor/archive)).
   Kryssa i modulen **Android Build Support** (med *OpenJDK* och *Android SDK & NDK Tools*).
3. Har du en Android-telefon? Kolla att den finns i [listan över ARCore-telefoner](https://developers.google.com/ar/devices) och slå på **Utvecklaralternativ → USB-felsökning**.

## 2. Ladda ner projektet

**Enklast:** klicka på den gröna knappen **Code → Download ZIP** här ovanför.

1. Packa upp ZIP-filen (högerklicka → *Extrahera alla*). Öppna **inte** projektet direkt inifrån ZIP-filen.
2. Lägg mappen på en **kort sökväg utan å, ä, ö eller mellanslag**, t.ex. `C:\Unity\Tittskap`.
3. Unity Hub → *Projects* → **Add → Add project from disk** → välj mappen (den som innehåller `Assets`).
4. Öppna projektet. Första gången tar det några minuter medan Unity importerar allt.

> Kan du Git? Då går det lika bra med `git clone <adressen till det här repot>`.

## 3. Bygg ditt tittskåp

1. Öppna scenen **`Assets/Diorama/DioramaTemplate.unity`**.
2. I *Hierarchy* finns två delar:
   - **Diorama** – här bygger du. Lägg dina modeller under **Diorama → Environment** och dina ljus under **Diorama → Lights**.
   - **AR-system** – sköter AR-kameran och placeringen. **Rör inte detta.**
3. Kartongen (**CardboardBox**) visar hur stort tittskåpet är. Modellerna är skalade till `0.1`, så bygg i samma skala som kuberna som redan ligger där.
4. **Ljus:** använd prefab-ljusen i `Assets/Diorama/Prefabs/Lights` (*DioramaPointlight* och *DioramaSpotlight*). Ändra färg, styrka, räckvidd och effekt (blinka, pulsera, fladdra) i komponenten **Diorama Light** – inte i Light-komponenten.

## 4. Testa i AR på telefonen

1. **File → Build Profiles → Android → Switch Platform** (bara första gången).
2. Koppla in telefonen med USB och tillåt USB-felsökning på telefonen.
3. **Build And Run**.
4. Rikta kameran mot ett bord eller golv, vänta tills pilen syns, och tryck för att placera tittskåpet.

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
| *Android* syns inte under Build Profiles | Lägg till modulen *Android Build Support* via Unity Hub → Installs → ⚙ → *Add modules*. |
| Telefonen syns inte vid Build And Run | Kontrollera USB-felsökning, byt kabel, och godkänn datorn på telefonen. |
