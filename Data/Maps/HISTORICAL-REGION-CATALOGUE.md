# Historical Region Catalogue — M1 Director Workstream

**Catalogue version:** 0.1.0  
**Scenario date:** 1 January 1800  
**Status:** researched first tranche / candidate framework only  
**Scope of this edition:** Central Europe, Habsburg lands, Prussian partition lands and the Batavian Republic  
**Structured data:** [historical-region-catalogue.json](historical-region-catalogue.json)

## 1. Purpose and status

This is the Game Director's first researched region framework for the 1800 campaign. It contains **53 candidate region concepts**. It is not yet a production geometry layer and it does not assign final faction ownership.

It answers three questions separately:

1. **Geographic/game-region identity:** what strategic place should the player see and name?
2. **Historical territorial structure:** which historical lands, estates, crowns or administrative arrangements existed on 1 January 1800?
3. **Geometry:** which modern source polygons are merely spatial references, and where must dated historical boundaries be reconstructed?

The current Natural Earth Admin-1 layer remains a modern geometry base (2,131 polygons across 71 source-country codes). Natural Earth describes Admin-1 as over 4,500 internal administrative divisions and its 1:10m theme as beta; its default de facto boundary worldview is not a map of 1800. Use it as a traceable starting geometry only, never as proof of historic sovereignty or a historic provincial boundary. [Natural Earth Admin-1](https://www.naturalearthdata.com/downloads/10m-cultural-vectors/)

The global target of 350–600 playable regions remains provisional. Do not force this first tranche to a fixed count.

## 2. Most important design correction: labels are not owners

A broad geographic label must not automatically become one political territory.

The Holy Roman Empire still existed on 1 January 1800. It was not a nation-state with one continuous, closed external boundary; it provided a constitutional framework for a territorially fragmented Central Europe. Contemporary and scholarly accounts describe hundreds of territorial states and many Free Imperial Cities. [Deutsches Historisches Museum](https://www.dhm.de/publikation/heiliges-roemisches-reich-deutscher-nation-962-1806/) · [Fenske, *International Migration: Germany in the Eighteenth Century*](https://www.cambridge.org/core/journals/central-european-history/article/abs/international-migration-germany-in-the-eighteenth-century/5D623136C2A329946EBC9B4607F2D208)

This affects three requested Bavarian regions:

- **Altbayern:** a defensible geographic/game label for the Bavarian core, but the BKG Regierungsbezirk grouping is modern and must not be presented as a precise 1800 administrative border.
- **Franken:** the wider Franconian space in 1800 was politically fragmented. Ansbach and Bayreuth were Hohenzollern/Prussian territories; Bamberg and Würzburg were prince-bishoprics; free cities and smaller estates also existed. The whole region was not owned by Bavaria.
- **Schwaben:** the wider Swabian space was an imperial-estate patchwork, including free cities, ecclesiastical territories, Württemberg and Further Austrian lands. The modern Bavarian Regierungsbezirk Schwaben is not equivalent to the whole historic Swabian Circle.

The requested BKG subdivision can still be useful as a **modern game-geography layer**. But if it is used as the playable political map for 1800, the game must either split those broad labels into historically controlled territories or openly declare a simplified ownership abstraction. Do not silently colour all three regions as Bavaria and call it a verified 1800 political map.

## 3. Bavaria: date-specific corrections

At the start date:

- Max IV Joseph succeeded Karl Theodor in 1799. He was Elector of Bavaria on 1 January 1800. [Historisches Lexikon Bayerns — Wittelsbacher succession](https://www.historisches-lexikon-bayerns.de/Lexikon/Artikel_44648)
- Bavaria had ceded the Innviertel to Austria in 1779. Do not include it in the Bavarian region simply because it is now in Austria or because it appears in a later Bavarian map. [Historisches Lexikon Bayerns — Bayern (Raum)](https://www.historisches-lexikon-bayerns.de/Lexikon/Bayern_(Raum))
- The major secularisations and mediatizations of ecclesiastical and small secular estates happened chiefly from 1803 to 1806. Bamberg, Würzburg, Augsburg, Freising, Passau and other territories must not be shown as already absorbed into Bavaria on 1 January 1800. [Historisches Lexikon Bayerns — Mediatisierung](https://www.historisches-lexikon-bayerns.de/Lexikon/Mediatisierung)
- The familiar Bavarian Regierungsbezirk names/structure are anachronistic as 1800 administrative units: river-named circles were introduced from 1808, and the names of the present-day districts came later. [IEG Mainz — Regierungsbezirke](https://www.hgisg-ekompendium.ieg-mainz.de/Dokumentation_Datensaetze/Multimedia/Regierungsbezirke.php)

**Recommendation:** retain Altbayern, Franken and Schwaben as geographic design labels if they are important to the game's readability. Keep the legal authority/controller map separate. For a strict 1800 campaign, the Franconian and Swabian labels need internal political subdivision.

## 4. The Holy Roman Empire: use an imperial framework, not a single faction

The map should not present a unified “Germany” or treat the whole Empire as one owner's territory. The first catalogue therefore separates:
- the Empire as a meta-framework;
- larger and strategically significant territorial estates;
- regional patchworks where the exact political boundary must be reconstructed;
- a selected set of Free Imperial City fortress/urban nodes.

The candidate areas cover Brandenburg, Pomerania, Saxony, Thuringian territories, Hanover, Brunswick-Lüneburg, Mecklenburg, Holstein, Hessian territories, Württemberg, Baden, Westphalia, the Rhine corridor, Franconia and Swabia.

The region catalogue should not attempt to turn every imperial knightly estate, abbey or tiny city-state into a full-size province. But it must preserve the identity of major strategic states and cities. A selected network of city nodes (for example Frankfurt, Nuremberg, Regensburg, Augsburg, Ulm, Lübeck, Bremen and Hamburg) may be a better treatment than oversized or invisible micro-polygons. Legal status must be checked for each node at the exact start date.

## 5. Prussia and the Polish partitions

The old scenario's generic `poland` region is not suitable for a historically verified 1800 campaign.

The partitions must be differentiated:

- **1772:** Prussia gained most of Royal Prussia (but not Gdańsk and Toruń); Austria gained the south-eastern lands that became Galicia; Russia took the largest north-eastern area.
- **1793:** Prussia incorporated Gdańsk, Toruń and Greater Poland / South Prussia; Russia received major remnants of Lithuanian Belarus and western Ukraine.
- **1795:** the remaining Commonwealth was divided between the partitioning powers; independent Poland ceased to exist.

These are documented in the German History in Documents and Images historical map and explanatory note. [GHDI — The Partitions of Poland, 1772–1795](https://germanhistorydocs.org/en/the-holy-roman-empire-1648-1815/the-partitions-of-poland-1772-1795)

The catalogue consequently proposes separate geographic identities for East Prussia, West Prussia, South Prussia, New East Prussia, New Silesia, Silesia and the Habsburg Kingdom of Galicia and Lodomeria. Gdańsk and Toruń should be evaluated as city/fortress nodes because their port and Vistula-crossing value is disproportionate to land area.

Prussia itself was an aggregate of territories that were sometimes disconnected and sometimes lay outside the Holy Roman Empire. [GHDI — Growth of Brandenburg-Prussia, 1600–1795](https://germanhistorydocs.org/en/the-holy-roman-empire-1648-1815/growth-of-brandenburg-prussia-1600-1795) · [Fenske, Cambridge](https://www.cambridge.org/core/journals/central-european-history/article/abs/international-migration-germany-in-the-eighteenth-century/5D623136C2A329946EBC9B4607F2D208)

## 6. Habsburg lands: keep the composite monarchy visible

The Habsburg monarchy was not a single homogenous province. Its hereditary Austrian lands, the Bohemian Crown lands, the Hungarian Crown lands and Galicia/Bukovina had distinct legal and institutional histories.

The first candidate structure separates:
- Lower and Upper Austria;
- Styria, Carinthia, Carniola, Tyrol and Vorarlberg / Further Austrian areas;
- Bohemia, Moravia and Austrian Silesia;
- Galicia and Lodomeria, with Bukovina separately identified;
- Hungary proper, Transylvania, Croatia-Slavonia and the Military Frontier;
- Dalmatia.

Hungary in particular must not be treated as an ordinary Austrian province: its estates and constitutional status constrained central power and retained a distinctive relationship with the Habsburg ruler. [Cambridge — Reform and Resistance: Hungary and the Habsburg Monarchy, 1780–1795](https://www.cambridge.org/core/books/abs/cambridge-history-of-the-age-of-atlantic-revolutions/reform-and-resistance-hungary-and-the-habsburg-monarchy-17801795/52CF0ED3ECA6B2C68F2F209F0CD983A2) The lands of the Crown of St Stephen also included distinct regna such as Transylvania, Slavonia and Croatia. [Cambridge — The Two Faces of the Hungarian Empire](https://www.cambridge.org/core/services/aop-cambridge-core/content/view/67AA8C59782A9C44B6C3E15DACB934D4/S0067237820000545a.pdf/the-two-faces-of-the-hungarian-empire.pdf)

The 1780 Habsburg administrative map is useful as a territorial reference, but it predates the 1800 date by twenty years and still requires date-specific checks. [GHDI — Administrative Divisions of the Habsburg Empire (1780)](https://germanhistorydocs.org/en/the-holy-roman-empire-1648-1815/administrative-divisions-of-the-habsburg-empire-1780.pdf)

## 7. Batavian Republic: eight departments are a date-specific option

The Staatsregeling of 1798 declared the Batavian Republic “one and indivisible” and listed eight departments:
Eems, Oude IJssel, Rhine, Amstel, Texel, Delf, Dommel, and Schelde en Maas. It also named their administrative capitals. [Primary text, Title I Articles III–IV, DBNL](https://www.dbnl.org/tekst/_ont002ontw01_01/_ont002ontw01_01.pdf)

A historical account explains that this 1798 department division did not follow the older provincial borders and applied during the relevant constitutional period beginning in 1799. [Maarten van Boven, dissertation](https://www.bossche-encyclopedie.nl/personen/documenten/boven,%20maarten%20van%20(1944)/proefschrift.pdf)

**Recommendation:** the eight departments are a defensible first-pass Dutch game geography for 1800, but only after digitising the historic boundaries. The twelve modern Dutch provinces are not a substitute for the 1798 department borders.



### Venetian territories and the Treaty of Campo Formio (1797)

Dalmatia and the eastern Adriatic possessions were transferred to Austria by Article VI of the Treaty of Campo Formio on 17 October 1797. The treaty also transferred Venice and defined mainland Venetian territories, but not every former Venetian territory: the Cisalpine Republic received the western/southern mainland area bounded in the treaty by the Adige/Po frontier. The catalogue therefore separates Dalmatia from the Venetian mainland block and does not collapse all former Venetian possessions into a single Austrian region. The political-control scenario must still distinguish the treaty settlement from later military events and should cite Article VI directly: [Treaty of Campo Formio, 17 October 1797, Article VI](https://documentsdedroitinternational.fr/ressources/TdP/1797-10-17-TraitedeCampo-Formio.pdf).

## 8. Geometry and source policy

The JSON catalogue distinguishes:
- `geometry_reference_admin0_a3`: modern country areas to search for raw source geometry;
- `geometry_reference_source_feature_ids`: explicit Natural Earth IDs where a known parent anchor exists;
- `geometry_status`: whether geometry can be imported, needs a historic overlay, or should be a city node;
- `historical_basis`: why the region concept exists;
- `political_control_status`: intentionally unassigned here.

The Bavaria parent anchor is Natural Earth feature `deu-1591`. Its proposed BKG subdivision is still a modern game-geography operation, not a historical border reconstruction.

For every new historical polygon, record the map/source date, author/provider, licence, digitisation method, feature IDs, transformation, and a geometry-validation report. Do not merge current admin units just because their combined area is below a threshold.

## 9. Next research and production order

1. **Resolve Bavaria's geography/control model:** choose between macro labels with internal territories or a simplified three-territory abstraction. Make the abstraction visible to players if chosen.
2. **Build the HRE regional estate list:** identify strategically important secular and ecclesiastical estates and a shortlist of Free Imperial Cities. Start with Mainz, Trier, Cologne, Saxony, Hanover, Hesse-Kassel, Württemberg, Baden, the Franconian principalities and the Swabian cities.
3. **Georeference the Polish partition bands:** use the 1772/1793/1795 map and compare boundaries with the modern geometry.
4. **Build the Habsburg regional control matrix:** separate hereditary, Bohemian and Hungarian crown lands, Galicia/Bukovina, Dalmatia and the Military Frontier.
5. **Digitise the eight Batavian departments** and compare them with the current Netherlands source geometry.
6. Continue the same research method for Italy, Iberia, Scandinavia, Switzerland, North Africa and the Levant.

## 10. Decision log

- **No ownership assignments approved in this catalogue.** The 1800 political scenario remains a separate data layer.
- **No geometry merges/splits applied.** These are historical design candidates only.
- **The existing hex fixture's owner assignments for `franken`, `schwaben` and `altbayern` remain prototype simplifications, not historically verified 1800 control.**
- **No 1803–1806 mediatizations applied to the start date.**
- **The historical-region catalogue and the Kimi GIS implementation work are separate:** Kimi can use this as a future input, but must not auto-implement any candidate until its geometry and control model is approved.
