# Scenario notes — 1 January 1800

## Date and scope
The opening scenario is fixed at **1800-01-01**. The map covers Europe, North Africa and the Near East. The scenario is a game abstraction: it uses recognisable modern/regional territories but stores political ownership independently.

## Historical guardrails
- The Holy Roman Empire still exists on this date. There is no unified German state. Bavaria, Prussia, Saxony, Austria, Hanover and other polities must remain distinguishable.
- The Batavian Republic exists in the Low Countries; Holland must not be assigned to Great Britain.
- The former Austrian Netherlands had been annexed by revolutionary France in 1795; the Flanders region is therefore assigned to France in the simplified opening scenario.
- Norway belongs to the Denmark-Norway composite monarchy, not Sweden.
- Piedmont is under French military/political control in the opening period; the House of Savoy retains Sardinia.
- Tuscany and the Kingdom of Naples are separate Italian polities, not simply Austrian or Spanish provinces.
- The Polish lands are partition territories. The Duchy of Warsaw does not yet exist (it is created in 1807).
- Serbia is not yet a sovereign independent state on 1 January 1800. The Serbian Pashalik is represented as Ottoman territory; a later uprising / liberation event can create a Serbian state.
- Tripolitania, Tunis and Algiers are Ottoman regencies with substantial local autonomy. Egypt is nominally Ottoman but governed by powerful Mamluk households. The first prototype models these as separate playable political actors for gameplay, not as fully independent states in international law.

## Prototype faction roster
France; Great Britain; Austria; Prussia; Bavaria; Russia; Ottoman Empire; Spain; Sweden; Denmark-Norway; Portugal; Morocco; Regency of Algiers; Regency of Tunis; Egypt (Mamluk-led); Batavian Republic; Grand Duchy of Tuscany; Kingdom of Naples; Tripolitania.

The prototype currently contains only 42 hand-authored territories. This roster and its ownership assignments are a first playable approximation, not a fully researched historical GIS dataset. The exact political control of borderlands and military occupations requires a dedicated source review before a historically labelled release.

## Modern regions as the playable layer
The map uses present-day or familiar regional labels where practical:
- Bavaria is split into **Altbayern, Franken and Schwaben**.
- Other regions use recognisable names such as Normandy, Brittany, Île-de-France, Catalonia, Bohemia, Tyrol, Brandenburg, Saxony, Ukraine and Anatolia.
- These are gameplay regions. They are not claims that current administrative borders existed in 1800.

## Required source and provenance work
Natural Earth 1:10m Admin-1 is a candidate geometric reference, not a source for 1800 political ownership. The final map must:
1. retain source name, version and licence;
2. document every merge, split and hand-edited border;
3. keep geometry, modern regional identity and 1800 ownership in separate data files;
4. record a confidence note and historical source for each political assignment;
5. validate polygon geometry and symmetric adjacency.

## Open historical research
Before the production map milestone is complete, review at least:
- the 1800 boundaries and status of HRE member states;
- Austrian and Prussian Polish partition borders;
- French occupation and annexation status in the Low Countries and Piedmont;
- the status of the Batavian Republic, Helvetic Republic and Cisalpine/Ligurian republics;
- Ottoman regencies, Egypt and the Serbian Pashalik;
- the exact political status of the Papal States, Sardinia, Naples and Tuscany.
