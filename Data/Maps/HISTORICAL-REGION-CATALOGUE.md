# Historical Region Catalogue — M1 Director Workstream

**Catalogue version:** 0.1.0  
**Scenario date:** 1 January 1800  
**Status:** researched first tranche / candidate framework only  
**Scope of this edition:** Central Europe, Habsburg and Prussian lands, Batavian Republic, Italy, eastern Adriatic/Ionian theatres, Metropolitan France, annexed Belgian departments, the left-bank Rhineland, Spain and Portugal  
**Structured data:** [historical-region-catalogue.json](historical-region-catalogue.json)

## 1. Purpose and status

This is the Game Director's first six researched regional tranches for the 1800 campaign. It contains **153 candidate region concepts**. It is not yet a production geometry layer and it does not assign final faction ownership.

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


## 11. Italy and the eastern Adriatic: 1799–1800 is a moving map

The second tranche adds 22 candidate concepts for the Italian peninsula and selected islands/eastern Adriatic territories. The most useful finding is that the campaign start falls between successive occupations and restorations, so the political scenario must use exact date-valid control records rather than a static map of the 1797 republics or the later Napoleonic Kingdom of Italy.

### Northern Italy

- **Lombardy:** the Cisalpine Republic collapsed in spring 1799. The regional institutional profile for Pavia records Austrian rule from May 1799 until 31 May 1800, covering the former Austrian Lombardy and the former Venetian territories of Bergamo, Brescia and Crema, Mantua and Valtellina. This is a particularly useful date-valid administrative source for 1 January 1800. [Lombardia Beni Culturali — Provincial administration 1799–1800](https://www.lombardiabeniculturali.it/docs/istituzioni/Pavia-s.pdf)
- **Ligurian Republic:** the Italian State Archives record its existence from 1797 to 1805. Its interruption by Austrian occupation came in June 1800; therefore it still existed on 1 January 1800. [SIAS — Governo della Repubblica democratica ligure](https://sias-archivi.cultura.gov.it/cgi-bin/pagina.pl?Chiave=72508&TipoPag=prodente)
- **Piedmont:** a contemporary printed record of the December 1798 convention describes French occupation of Turin and the Savoyard monarch's departure for Sardinia. Keep mainland French military occupation distinct from the House of Savoy's continued dynastic position on the island; the legal sovereignty/annexation timeline requires further archival confirmation. [European Magazine, 1799](https://archive.org/details/europeanmagazine35lond)
- **Venetian mainland:** Article VI of Campo Formio transferred Venice, Istria, Dalmatia and specified other Venetian possessions to Austria, while other former Venetian territories beyond the treaty boundary were assigned to the Cisalpine Republic. Do not treat all former Venetian land as a single Austrian block. [Treaty of Campo Formio, Article VI](https://documentsdedroitinternational.fr/ressources/TdP/1797-10-17-TraitedeCampo-Formio.pdf)

### Central Italy

- **Tuscany:** Ferdinand III left in 1799; an interim government for him persisted through 15 October 1800. The Kingdom of Etruria belongs to the later 1801 settlement and must not be used for the start date. [ICAR / Italian State Archives historical guide](https://icar.cultura.gov.it/fileadmin/risorse/allegati/Notizie_e_guida_di_Firenze_e_de_contorni_.pdf)
- **Lucca:** the State Archives of Lucca date the Austrian regency to 18 July 1799–8 July 1800. On 1 January 1800 the older republican institutions had been restored under the regency; this is not yet the 1802 second democratic Republic of Lucca. [SIAS — Archivio di Stato di Lucca](https://sias-archivi.cultura.gov.it/cgi-bin/pagina.pl?Chiave=61&RicProgetto=as-lucca&RicSez=contesti&RicTipoScheda=cps&RicVM=indice&TipoPag=contesto)
- **Papal territories:** the Roman Republic and occupation by French, Austrian and Neapolitan forces created a difficult transition after 1796–1799. The Papal States' broad former territory should be split into strategic regions (Romagna/Legations, Marche, Umbria, Rome/Lazio), but controller and de jure authority on 1 January 1800 require a more exact dated record. [European Journal of International Law — Papal States](https://academic.oup.com/ejil/article/26/4/927/2599610)
- **Naples:** the Parthenopean Republic declared in January 1799 fell in June, followed by the Bourbon Restoration. The 1800 start-date mainland map should not retain the 1799 republican government. [John A. Davis, Oxford Academic — 1799: The Rise and Fall of the Republic](https://academic.oup.com/book/27274/chapter-abstract/196900416)

### Islands and maritime positions

- **Malta:** French troops still held the fortified island in January 1800. Maltese insurgents and a British/Portuguese naval blockade contested the garrison; Gozo surrendered in October 1798 and the French capitulation on Malta came only in September 1800. Treat the theatre as French garrison + local insurgency/blockade, not as British sovereignty on the start date. [Fondation Napoléon — The Taking and the Siege of Malta](https://www.napoleon.org/en/history-of-the-two-empires/articles/the-taking-and-the-siege-of-malta/)
- **Ionian Islands:** the Septinsular Republic (1800–1807) was semi-independent, under Ottoman sovereignty and direct Russian political/military protection. Do not treat it as a simple French-held residue of Campo Formio. [Konstantina Zanou, Oxford Scholarship Online — The Russian Adriatic](https://academic.oup.com/book/7720/chapter-abstract/152814690)
- **Montenegro:** the prince-bishop institution under the Petrović-Njegoš dynasty exercised substantial de facto internal self-rule, while its legal/external relationship with Ottoman power remained complex. Model local authority and external claims separately. [Religions / MDPI — Self-Ruled and Self-Consecrated Ecclesiastic Schism](https://www.mdpi.com/2313-5778/4/2/52)
- **Ragusa:** retain Dubrovnik as a separate port/fortress candidate; the exact degree of Ottoman suzerainty, tribute and legal neutrality at the chosen date remains an explicit research blocker.

### Regional scale

The 1798–1799 Cambridge Modern History Atlas map shows the peninsula as a patchwork of kingdoms, duchies, republics, islands and occupied areas. Use it as an orientation layer, not a substitute for dated political records. [Italy during the War with Naples, 1798–1799](https://etc.usf.edu/maps/pages/7500/7506/7506.htm) · [J. M. Roberts, *Italy, 1793–1830*](https://www.cambridge.org/core/books/abs/new-cambridge-modern-history/italy-17931830/1949A81711B7BFE893E8E8D11E1E4CEA)

These 22 concepts are draft identities only. None assigns final ownership. In particular, Lucca, Tuscany, Malta, Lombardy and the Ligurian Republic must carry explicit valid-from/valid-to control records if they are represented politically in the campaign.


## 12. France, the annexed Low Countries and the left-bank Rhineland

The third tranche adds metropolitan French strategic groupings, the nine French departments in the annexed Belgian/was-Liège territories, and the four left-bank Rhineland departments.

### The French Republic in 1800

A date-specific map of France's 1800 departmental organisation and prefectures is available and should be the geometry orientation layer for the French heartland. The proposed regions in the catalogue are strategic game groupings of these departments, not a return to the old pre-1789 provincial jurisdictions. Paris/Île-de-France, the northern frontier, Normandy, Brittany, the Loire/western interior, Alsace-Lorraine, Burgundy/Franche-Comté, Rhône/Alpine approaches, Provence, Languedoc, Aquitaine/Gascony and the Pyrenean frontier form a first campaign-scale structure. The detailed department grouping still needs map review and balance testing. [France in 1800 — departmental map](https://www.economics.utoronto.ca/munro5/FrenchMaps.pdf) · [Service historique de la Défense — 1800 administrative map catalogue](https://www.servicehistorique.sga.defense.gouv.fr/sites/default/files/2019-10/1%20-%20Cartes%20g%C3%A9n%C3%A9rales.pdf)

### The nine French departments in the annexed Low Countries

The Austrian Netherlands and the territories of Liège were annexed to France in 1795 and divided into nine departments. These were not the same as the later Belgian provinces. Their historic source lands were mixed: the Department of Jemappes, for example, combined Hainaut, Tournai and interwoven former Liège lands; Dyle covered southern Brabant; Deux-Nèthes included northern Brabant and Mechelen; the two Flanders departments divided the County of Flanders; Meuse-Inférieure and Ourthe combined parts of Limburg/Liège; Forêts included the Duchy of Luxembourg and adjoining Liège territories; Sambre-et-Meuse was a composite of Namur, Liège, Brabant and Luxembourg areas. [Henri Pirenne, *Histoire de Belgique*, description of the nine departments](https://fr.wikisource.org/wiki/Histoire_de_Belgique/Tome_6/Livre_1/Chapitre_3/2) · [Académie royale de Belgique — annexation and nine departments](https://www.academiebelgium.be/wp-content/uploads/2019/03/Belgique.pdf)

The nine departments are therefore suitable as date-specific geographic building blocks, but the eventual campaign may group them into fewer strategic regions. The structured catalogue retains all nine candidates so that Brussels, Antwerp, Ghent, Bruges, Mons, Maastricht, Liège, Namur and Luxembourg remain strategically legible. Luxembourg was annexed in 1795 as the Département des Forêts; the present Grand Duchy is not identical to the whole department. [Government of Luxembourg — 400 years of foreign sovereigns](https://luxembourg.public.lu/en/society-and-culture/history/400-ans-occupation.html)

### The left-bank Rhineland: occupied and administered, but not yet formally annexed

This is a critical legal distinction for the campaign date. Revolutionary French armies occupied the left bank after 1792. French-style administration and four departments were introduced in 1798: Roer (Aachen), Sarre (Trier), Rhin-et-Moselle (Koblenz) and Mont-Tonnerre (Mainz). However, scholarly histories distinguish this occupation/administration from the formal de jure annexation that followed the Treaty of Lunéville in 1801. Thus on 1 January 1800 the catalogue uses **French occupation and administration** as the status note, not a claim that the international legal annexation had already occurred. [Michael Rowe, Cambridge — France, Prussia, or Germany?](https://www.cambridge.org/core/journals/central-european-history/article/abs/france-prussia-or-germany-the-napoleonic-wars-and-shifting-allegiances-in-the-rhineland/DCD13BD5495A83AE9AF7A8ABD77CD65F) · [LVR — Annexion des linken Rheinufers](https://rheinische-geschichte.lvr.de/Epochen-und-Themen/Epochen/1794-bis-1815---aufbruch-in-die-moderne.--die-%22franzosenzeit%22/DE-2086/lido/57ab23d29508f8.06009224) · [Hudemann-Simon, Persée](https://www.persee.fr/doc/hes_0752-5702_1996_num_15_4_1889)

This is why the four Rhine departments are separate candidate regions and are not simply added to metropolitan France's legal sovereignty without an explicit valid-date control record.


## 13. Iberia: late-eighteenth-century provinces, not the 1833 map

The fourth tranche adds 25 candidate concepts for Spain, Portugal, their Atlantic/Balearic island theatres and Gibraltar.

### Spain

The correct baseline is the late-eighteenth-century provincial/intendancy structure. Research describes 29 traditional provinces or intendancies, with separate treatment for the Basque provinces and Navarre under their fueros; La Mancha was added as an intendancy in 1749, and Asturias retained a distinct identity. Maritime provincial reforms began around 1799, so the exact 1 January 1800 administrative position needs checking. The modern 1833 provincial boundaries must not be retrojected. [Journal of Maps — 18th-century Spanish provinces](https://www.tandfonline.com/doi/full/10.1080/19475683.2026.2617189) · [Instituto Geográfico Nacional — Bourbon territorial organisation](https://www.ign.es/web/resources/docs/IGNCnig/ANE/Capitulos/06_Historicaloverview_2024.pdf)

A contemporary 1790 map of Spain and Portugal shows principal political divisions, cities, roads, relief, coastlines and islands. It is an excellent orientation layer for game-geography concepts, but the maps and boundary records should be digitised separately rather than assumed to be the modern autonomous communities. [William Faden, *A new map of the kingdoms of Spain and Portugal*, 1790](https://www.davidrumsey.com/luna/servlet/detail/RUMSEY~8~1~346003~90113493)

The current candidate framework distinguishes Galicia, Asturias/Cantabrian coast, Basque provinces, Navarre, Old Castile/León, New Castile/Madrid, Aragon, Catalonia, Valencia, Murcia, western/eastern Andalusia, Extremadura, La Mancha, Balearics and Canary Islands. These are game-geography groupings, not a claim that each was a sovereign polity.

### Portugal

Portugal's historic six broad provinces/comarcas are supported by contemporary printed maps from 1762–1763: Entre Douro e Minho, Trás-os-Montes, Beira, Estremadura, Alentejo and the Kingdom of Algarve. The boundaries changed over time and the units were not all equivalent to later administrative provinces; treat them as a near-date geographic reference. [Biblioteca Digital Luso-Brasileira — *Mappas das provincias de Portugal*](https://bdlb.bn.gov.br/acervo/handle/20.500.12156.3/7148) · [Portuguese Army Geographic Information Centre — regional mapping history](https://www.igeoe.pt/downloads/Mapas_das_Regioes_Portugal_t.pdf)

The catalogue retains the six historic groupings and separately identifies the Azores and Madeira as Atlantic island theatres. A later administrative division should not be substituted for these historic region concepts.

### Olivenza and Gibraltar: date-sensitive frontier nodes

- **Olivenza:** it remained Portuguese on 1 January 1800. Spain conquered it in May 1801 during the War of the Oranges and formalised the transfer in the Treaty of Badajoz on 6 June 1801. Do not start the 1800 scenario with Olivenza under Spain. [Diputación de Badajoz — Olivenza history](https://www.dip-badajoz.es/municipios/municipio_dinamico/historia/index_historia.php?archivo=0.html&codigo=108&correo=olivenza) · [Finisterra / SciELO — Olivenza and the 1801 Treaty](https://scielo.pt/scielo.php?pid=S0430-50272022000200007&script=sci_arttext)
- **Gibraltar:** Article X of the Treaty of Utrecht (1713) ceded the city, castle, port, defences and fortresses to the British Crown. Represent it as a British-held fortress/port node, not a large ordinary province. The extent of the ceded territory and the neighbouring isthmus should not be conflated. [UK Parliament — Gibraltar historical summary](https://publications.parliament.uk/pa/cm199899/cmselect/cmfaff/366/36604.htm)

All 25 Iberian entries remain candidate identities. The current political ownership table is not modified here; the Spanish Bourbon monarchy, Portuguese Crown, British Gibraltar and local institutions must be encoded in a separate, date-valid authority/controller layer with supporting citations.


## 14. Scandinavia and the Baltic: composite crowns and former Swedish provinces

The fifth tranche adds 15 candidate identities covering Denmark and Norway, the Swedish realm, its eastern lands, Swedish Pomerania, and the Russian Baltic provinces.

### Denmark-Norway and the northern dependencies

The Danish monarchy was a composite state, not a single homogeneous Danish province. Norway remained a separate kingdom under the Danish Crown and retained separate laws and institutions; Iceland and the Faroe Islands belonged to the wider North Atlantic realm and should be represented as separate maritime regions. [Aarhus University — Denmark, Norway, Iceland and the Faroe Islands](https://cas.au.dk/en/danish-history/modules/module-4-reformation-and-power-state-1523-1660/translate-to-english-1-fra-middelalder-over-reformation-til-tidlig-moderne-tid)

Schleswig and Holstein must be distinguished. Both were under the Danish Crown by the late eighteenth century, but Holstein remained a fief of the Holy Roman Empire until 1806, while Schleswig retained a different Danish-fief status. The existing HRE Holstein candidate should therefore be kept separate from the new Schleswig region and both must carry Danish dynastic control metadata in the later political-control layer. [Library of Congress — Schleswig-Holstein, early history](https://tile.loc.gov/storage-services/service/gdc/gdclccn/a2/20/00/89/4/a22000894/a22000894.pdf)

### Sweden and the eastern lands

In 1800, Finland was not an independent state and was not the Russian Grand Duchy of Finland. It formed the eastern part of the Swedish realm, with no autonomous popular representation and broadly the same administrative system as other Swedish possessions. The post-1809 border and later Russian Grand Duchy organisation must not be used for the start date. [U.S. Department of State — Finland under Swedish rule](https://history.state.gov/historicaldocuments/frus1919Parisv07/d28) · [Sveriges Riksbank — Swedish territory](https://www.riksbank.se/globalassets/media/forskning/monetar-statistik/volym2/chapter5_-volume2_140613.pdf)

Swedish Pomerania was a distinct Swedish possession on the southern Baltic and within the Holy Roman Empire. It included the mainland strip and Rügen; Wismar belonged to the Swedish possessions only until 1803. It should not be absorbed into Prussian Pomerania. [Magnus Ressel — Swedish Pomeranian Shipping in the Revolutionary Age](https://sjohistoriskasamfundet.se/wp-content/uploads/2017/08/fn68-lag.pdf)

### Russian Baltic provinces

- **Estonia and Livonia:** ceded by Sweden to Russia in the Treaty of Nystad in 1721. Their imperial provincial boundaries and estate privileges do not correspond exactly to the modern states of Estonia and Latvia.
- **Courland and Semigallia:** a former vassal duchy of the Polish-Lithuanian Commonwealth; entered the Russian Empire in 1795 after the duke's abdication and the submission of its estates.
- **Riga and Reval:** port/fortress nodes with strategic importance on the Gulf of Riga and Gulf of Finland.

The catalogue deliberately keeps these three territories separate and leaves their final polygon boundaries unassigned until the 1721/1795 source lines can be georeferenced. [Historical note on Courland, Livonia and Estonia](https://latvians.com/en/CFBH/CourLivEsth/cle-100-section5.ssi)

These are draft region concepts only. No political ownership or control has been copied into the 1800 scenario from the modern country codes.


## 15. North Africa and Egypt: regencies, dynasties and occupation

The sixth tranche adds 13 candidate identities for Morocco, the Regency of Algiers, Tunis, Tripolitania/Cyrenaica/Fezzan and the Egyptian theatre.

### Morocco

Morocco should be represented as a separate Alaouite sultanate under Mawlay Sulayman, who reigned from 1792 to 1822. It was not an Ottoman regency, and Ottoman suzerainty should not be extended across the Maghreb as a uniform political layer. [Mawlay Sulayman — biographical historical reference](https://www.islam.museum/en/person/moulay-slimane/)

### Regency of Algiers

The Regency of Algiers was nominally Ottoman, but effective Porte influence over its domestic government had waned. The Dey directly administered Dar al-Sultan around Algiers and appointed beys over three provincial beyliks:

- **Constantine** in the east.
- **Titteri** in the central inland area, with Médéa as its centre.
- **Oran** in the west; Oran returned to Ottoman-Algerian control in 1791 after the Spanish evacuation.

This distinction is important for the game: the Dey's direct territory and the three beyliks should not be treated as one uniform administrative province. Algiers, Constantine and Oran are major fortress/city nodes. [Library of Congress — Algeria: A Country Study](https://www.loc.gov/resource/gdcmassbookdig.algeriacountryst00metz_0/?sp=64) · [Cambridge — History of Algeria, 1516–1830](https://www.cambridge.org/core/books/history-of-algeria/ecologies-societies-cultures-and-the-state-15161830/6C59DEAD9F70913EC060EDD1465FA6A5)

### Regency of Tunis

The Tunisian eyalet was governed by the Husaynid Bey Hammuda Pasha (1777–1814). Its local dynasty and military-administrative system had substantial authority, but the connection to the Ottoman Porte remained politically significant. Avoid both extremes: it was neither an ordinary centrally administered Ottoman province nor a fully detached modern nation-state. [Asma Moalla — *The Regency of Tunis and the Ottoman Porte, 1777–1814*](https://www.routledge.com/The-Regency-of-Tunis-and-the-Ottoman-Porte-1777-1814-Army-and-Government-of-a-North-African-Eyalet-at-the-End-of-the-Eighteenth-Century/Moalla/p/book/9780415589413)

### Tripolitania, Cyrenaica and Fezzan

The Karamanli dynasty had ruled Tripoli since 1711 and built a semi-independent pashalik across Tripolitania and Cyrenaica. The Ottoman Porte retained nominal authority and recognised the Karamanlis as pashas, while the dynasty exercised substantial local autonomy. Fezzan's relationship to the Karamanli state was more contested and locally mediated; it should not automatically be assigned the same direct control as Tripoli and Benghazi. [Congressional Research Service — Libya's Pre-Qadhafi History](https://www.everycrsreport.com/files/20060613_RL33142_19a3d0dde5b0a703231ac2baab00cced8cdcc546.pdf) · [International legal status of the Ottoman Regencies](https://icj-web.leman.un-icc.cloud/sites/default/files/case-related/83/6691.pdf)

### Egypt: Ottoman authority, Mamluk power and French occupation

Egypt was nominally an Ottoman province, but Mamluk beys exercised powerful local authority before the French expedition. France invaded in 1798 and maintained military occupation from 1798 to 1801. On 1 January 1800, the map therefore needs at least three separate concepts:

1. Ottoman de jure claims / provincial framework.
2. French de facto military occupation over the occupied campaign theatre.
3. Continuing Mamluk social, military and local power, which did not disappear simply because French troops controlled major cities.

The proposed strategic regions are Lower Egypt/Nile Delta, Cairo/central Nile as a major city-logistics node, Upper Egypt/Said, and Alexandria as a Mediterranean port/fortress node. The exact local controller and occupation record must be date-valid and should not be inferred from modern Egyptian administrative boundaries. [Darrell Dykstra — *The French Occupation of Egypt, 1798–1801*](https://www.cambridge.org/core/books/abs/cambridge-history-of-egypt/french-occupation-of-egypt-17981801/EC35DFFD4C524E25F58937DDAA3E6FEA) · [Bibliothèque nationale de France — The Egyptian Campaign](https://heritage.bnf.fr/bibliothequesorient/en/egyptian-campaign) · [Alain Silvera — Egypt and the French Revolution, 1798–1801](https://www.persee.fr/doc/outre_0300-9513_1982_num_69_257_2389)

All 13 North African/Egyptian entries remain candidate identities. None has a final political owner assigned in this catalogue; the eventual 1800 scenario must store Ottoman claims, local dynastic authority and French occupation in separate date-valid fields.
