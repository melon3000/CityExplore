# CityExplorer – Nutikas Tallinna Giid

.NET MAUI õppeprojekt Tallinna vaatamisväärsuste avastamiseks.

## Mis on sees

- MVVM arhitektuur ja OOP mudelid.
- `TabbedPage` kolme vahekaardiga: Avasta, Minu lemmikud, Seaded.
- `CarouselView` + `IndicatorView` vaatamisväärsuste sirvimiseks.
- Emoji kategooriamenüü: 🏰 🌳 🍽️ 🎨 🌊.
- `CollectionView` lemmikute kuvamiseks ja kustutamiseks.
- SQLite lokaalne andmebaas `sqlite-net-pcl` abil.
- `.resx` lokaliseerimine: eesti, inglise, vene.
- Keele valik salvestatakse `Preferences` abil.

## Käivitamine

1. Ava projekt Visual Studios.
2. Tee `Restore NuGet Packages`.
3. Vali Windows Machine või Android Emulator.
4. Käivita projekt.

Kui Windows küsib Developer Mode kohta, siis lülita Windows Settings → For developers → Developer Mode sisse või kasuta Android emulaatorit.

## NuGet paketid

Projekt kasutab:

```bash
dotnet add package sqlite-net-pcl --version 1.9.172
dotnet add package SQLitePCLRaw.bundle_green --version 2.1.11
```

## Kontroll

- Avasta vahekaardil vali kategooria ja karussell muutub.
- Puuduta kaarti: avaneb infoaken ja saab lisada lemmikutesse.
- Sama kohta teist korda lisades kuvatakse teade, duplikaati ei teki.
- Lemmikute vahekaardil kuvatakse SQLite'ist loetud kohad.
- Kustutamise nupp eemaldab kirje andmebaasist.
- Seadetes vali Eesti / English / Русский ja tekstid muutuvad kohe.
