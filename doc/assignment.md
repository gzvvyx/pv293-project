# Oficiální zadání

E-shop umožňuje zákazníkům nakupovat a stahovat digitální licence na software, hry a další digitální produkty. Vydavatelům poskytuje integrace od jejich řešení. Zároveň umožňuje generování licenčeních klíčů. Uživatelé vidí své nakoupené kliče a mají možnost prodloužení licence v systému.

## Požadavky

Vaším úkolem je vytvořit kostru aplikace na základě dříve vypracovaného Event Storming diagramu. Hlavním cílem je demonstrovat schopnost oddělit logiku do jasně definovaných celků a obhájit zvolená technologická řešení.

### 🏗️ Architektonické požadavky
- Každý Bounded Context musí být striktně izolován. Vyhněte se přímým závislostem mezi nimi, preferujte loose coupling.
- Můžete zvolit modulární monolit nebo mikroservisy. Konkrétní vnitřní architektura (např. Vertical Slices, Clean,...) je na vás.

> Každé klíčové rozhodnutí (výběr architektury, patternů, databází) musí být v dokumentaci odůvodněno (doporučujeme formát [ADR](https://docs.aws.amazon.com/prescriptive-guidance/latest/architectural-decision-records/adr-process.html) – Architecture Decision Records).

### ✅ Must-have
- **Event Storming diagram:** Finální verze (včetně případných úprav z průběhu práce).
- **Popis architektury:** Dokumentace zvoleného přístupu a zdůvodnění, proč je pro daný problém vhodný.
- **Dokumentace rozhodnutí:** Záznam klíčových architektonických voleb.
- **Implementační kostra:** Každý člen týmu musí kompletně naimplementovat alespoň kostru jednoho Bounded Contextu (minimální rozsah je 5 command/event handlerů na 1 BC)
- **Deployment:** Příprava pro nasazení (např. Kubernetes manifesty, Composefile...).
- **README:** Stručný a funkční návod, jak projekt spustit.

> ⚠️  Každý tým odevzdává repozitář (nebo repozitáře) na fakultním GitLabu. Alespoň 24h před obhajobou dejte do repa přístup **všem** vyučujícím (alespoň reporter).

### 🌟 Nice-to-have

Chcete-li si pojistit vysoké hodnocení můžete doplnit:
- **UI:** Jednoduché uživatelské rozhraní pro interakci.
- **Testy:** Základní pokrytí klíčové logiky testy.
- **Škálování:** Odhad nákladů a plán infrastruktury pro různé zátěže (1k, 100k, 10M aktivních uživatelů měsíčně).
- **Monitoring:** Metriky, logy, tracing pro snažší identifikace problémů v distribuovaném systému.
