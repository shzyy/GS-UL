using GameStore;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ── Algandmed ─────────────────────────────────────────────────
var store = new GameStore.GameStore("GameStore EE");

store.AddProduct(new Game("Cyberpunk 2077",   39.99m, "RPG"));
store.AddProduct(new Game("The Witcher 3",    19.99m, "RPG"));
store.AddProduct(new Game("Elden Ring",       49.99m, "Action RPG"));
store.AddProduct(new Game("Minecraft",        26.99m, "Sandbox"));
store.AddProduct(new DLC("Phantom Liberty",   29.99m, "Cyberpunk 2077"));
store.AddProduct(new DLC("Hearts of Stone",    9.99m, "The Witcher 3"));
store.AddProduct(new Subscription("GameStore Premium", 9.99m, 30));
store.AddProduct(new Demo("Cyberpunk 2077 Demo"));
store.AddProduct(new Demo("Elden Ring Demo"));
store.AddProduct(new Soundtrack("The Witcher 3 OST", 7.99m, "The Witcher 3"));
store.AddProduct(new Soundtrack("Minecraft OST",     4.99m, "Minecraft"));

var kasutajad = new List<User>();
User? praeguneKasutaja = null;

// ── Abifunktsioonid ───────────────────────────────────────────
void Pealkiri(string tekst)
{
    Console.Clear();
    Console.WriteLine(new string('═', 55));
    Console.WriteLine($"  🎮  GameStore EE  —  {tekst}");
    Console.WriteLine(new string('═', 55));
}

void Paus()
{
    Console.WriteLine("\n  Vajutage suvalist klahvi...");
    Console.ReadKey(true);
}

string Küsi(string tekst)
{
    Console.Write($"  {tekst}: ");
    return Console.ReadLine()?.Trim() ?? "";
}

// ── Sisselogimisvärav ─────────────────────────────────────────
void Sisselogimisvärav()
{
    while (praeguneKasutaja == null)
    {
        Pealkiri("Tere tulemast");
        Console.WriteLine("  Poe kasutamiseks pead olema sisse logitud.");
        Console.WriteLine(new string('─', 55));
        Console.WriteLine("  1. Logi sisse");
        Console.WriteLine("  2. Registreeri uus kasutaja");
        Console.WriteLine("  0. Välju");
        Console.Write("\n  Valik: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1": SissellogimisMenüü();  break;
            case "2": RegistreerimisMenüü(); break;
            case "0": Console.Clear(); Console.WriteLine("  Head aega! 👋"); Environment.Exit(0); break;
            default:
                Console.WriteLine("  ⚠  Vale valik.");
                Paus();
                break;
        }
    }
}

// ── Peamenüü ──────────────────────────────────────────────────
void Peamenüü()
{
    while (true)
    {
        Sisselogimisvärav();

        Pealkiri("Peamenüü");
        Console.WriteLine("  1. Logi sisse / vaheta kasutajat");
        Console.WriteLine("  2. Registreeri uus kasutaja");
        Console.WriteLine("  3. Poe kataloog");
        Console.WriteLine("  4. Osta toode");
        Console.WriteLine("  5. Laadi toode alla");
        Console.WriteLine("  6. Minu teek");
        Console.WriteLine("  7. Otsi toodet");
        Console.WriteLine("  8. Kataloogi haldus (lisa/kustuta)");
        Console.WriteLine("  0. Välju");
        Console.WriteLine($"\n  👤 Sisselogitud: {praeguneKasutaja!.Username}");
        Console.Write("\n  Valik: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1": SissellogimisMenüü();  break;
            case "2": RegistreerimisMenüü(); break;
            case "3": KatalooglMenüü();      break;
            case "4": OstmenüU();            break;
            case "5": AllalaadimismenüU();   break;
            case "6": TeekMenüü();           break;
            case "7": OtsingMenüü();         break;
            case "8": HaldusMenüü();         break;
            case "0": Console.Clear(); Console.WriteLine("  Head aega! 👋"); return;
            default:
                Console.WriteLine("  ⚠  Vale valik.");
                Paus();
                break;
        }
    }
}

// ── 1. Logi sisse ─────────────────────────────────────────────
void SissellogimisMenüü()
{
    Pealkiri("Logi sisse");
    if (kasutajad.Count == 0)
    {
        Console.WriteLine("  Registreeritud kasutajaid pole.");
        Paus(); return;
    }
    Console.WriteLine("  Kasutajate nimekiri:");
    for (int i = 0; i < kasutajad.Count; i++)
        Console.WriteLine($"    {i + 1}. {kasutajad[i].Username}");
    string sisend = Küsi("Sisesta number");
    if (int.TryParse(sisend, out int idx) && idx >= 1 && idx <= kasutajad.Count)
    {
        praeguneKasutaja = kasutajad[idx - 1];
        Console.WriteLine($"\n  ✅ Sisselogitud kasutajana {praeguneKasutaja.Username}");
    }
    else Console.WriteLine("  ❌ Vale number.");
    Paus();
}

// ── 2. Registreerimine ────────────────────────────────────────
void RegistreerimisMenüü()
{
    Pealkiri("Registreerimine");
    string nimi = Küsi("Kasutajanimi");
    if (string.IsNullOrWhiteSpace(nimi))
    {
        Console.WriteLine("  ❌ Kasutajanimi ei tohi olla tühi.");
        Paus(); return;
    }
    if (kasutajad.Exists(u => u.Username.Equals(nimi, StringComparison.OrdinalIgnoreCase)))
    {
        Console.WriteLine("  ❌ Selline kasutajanimi on juba olemas.");
        Paus(); return;
    }
    var uusKasutaja = new User(nimi);
    kasutajad.Add(uusKasutaja);
    praeguneKasutaja = uusKasutaja;
    Console.WriteLine($"\n  ✅ Kasutaja \"{nimi}\" loodud ja valitud.");
    Paus();
}

// ── Abifunktsioon: nummerdatud kataloog ───────────────────────
Product? ValiKataloogist(string pealkiriTekst)
{
    var nimekiri = store.GetCatalog();
    if (nimekiri.Count == 0)
    {
        Console.WriteLine("  Kataloog on tühi.");
        return null;
    }
    Console.WriteLine($"\n  {pealkiriTekst}:");
    Console.WriteLine("  " + new string('─', 53));
    for (int i = 0; i < nimekiri.Count; i++)
    {
        Console.Write($"  {i + 1,2}. ");
        nimekiri[i].ShowInfo();
    }
    Console.WriteLine("  " + new string('─', 53));
    string sisend = Küsi("Sisesta toote number (0 — tagasi)");
    if (sisend == "0") return null;
    if (int.TryParse(sisend, out int idx) && idx >= 1 && idx <= nimekiri.Count)
        return nimekiri[idx - 1];
    Console.WriteLine("  ❌ Vale number.");
    return null;
}

// ── Abifunktsioon: nummerdatud teek ───────────────────────────
Product? ValiTeegist(string pealkiriTekst)
{
    var teek = praeguneKasutaja!.GetLibrary();
    if (teek.Count == 0)
    {
        Console.WriteLine("  Teek on tühi.");
        return null;
    }
    Console.WriteLine($"\n  {pealkiriTekst}:");
    Console.WriteLine("  " + new string('─', 53));
    for (int i = 0; i < teek.Count; i++)
    {
        Console.Write($"  {i + 1,2}. ");
        teek[i].ShowInfo();
    }
    Console.WriteLine("  " + new string('─', 53));
    string sisend = Küsi("Sisesta toote number (0 — tagasi)");
    if (sisend == "0") return null;
    if (int.TryParse(sisend, out int idx) && idx >= 1 && idx <= teek.Count)
        return teek[idx - 1];
    Console.WriteLine("  ❌ Vale number.");
    return null;
}

// ── 3. Kataloog ───────────────────────────────────────────────
void KatalooglMenüü()
{
    Pealkiri("Kataloog");
    var nimekiri = store.GetCatalog();
    if (nimekiri.Count == 0) { Console.WriteLine("  Kataloog on tühi."); Paus(); return; }
    Console.WriteLine();
    Console.WriteLine("  " + new string('─', 53));
    for (int i = 0; i < nimekiri.Count; i++)
    {
        Console.Write($"  {i + 1,2}. ");
        nimekiri[i].ShowInfo();
    }
    Console.WriteLine("  " + new string('─', 53));
    Paus();
}

// ── 4. Osta ───────────────────────────────────────────────────
void OstmenüU()
{
    Pealkiri("Osta toode");
    var toode = ValiKataloogist("Saadaolevad tooted");
    if (toode == null) { Paus(); return; }
    praeguneKasutaja!.Purchase(toode);
    Paus();
}

// ── 5. Allalaadimine ──────────────────────────────────────────
void AllalaadimismenüU()
{
    Pealkiri("Laadi toode alla");
    var toode = ValiTeegist("Sinu teek");
    if (toode == null) { Paus(); return; }
    praeguneKasutaja!.DownloadProduct(toode);
    Paus();
}

// ── 6. Teek ───────────────────────────────────────────────────
void TeekMenüü()
{
    Pealkiri("Minu teek");
    praeguneKasutaja!.ShowLibrary();
    Paus();
}

// ── 7. Otsing ─────────────────────────────────────────────────
void OtsingMenüü()
{
    Pealkiri("Toote otsing");
    var toode = ValiKataloogist("Kõik tooted");
    if (toode == null) { Paus(); return; }
    Console.WriteLine("\n  Leitud:");
    toode.ShowInfo();
    Console.WriteLine($"  Juba ostetud: {(praeguneKasutaja!.IsOwned(toode) ? "jah ✅" : "ei")}");
    Paus();
}

// ── 8. Haldus ─────────────────────────────────────────────────
void HaldusMenüü()
{
    while (true)
    {
        Pealkiri("Kataloogi haldus");
        Console.WriteLine("  1. Lisa mäng (Game)");
        Console.WriteLine("  2. Lisa DLC");
        Console.WriteLine("  3. Lisa tellimus (Subscription)");
        Console.WriteLine("  4. Lisa demo (Demo)");
        Console.WriteLine("  5. Lisa soundtrack");
        Console.WriteLine("  6. Kustuta toode kataloogist");
        Console.WriteLine("  0. Tagasi");
        Console.Write("\n  Valik: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1": LisaMäng();      break;
            case "2": LisaDLC();       break;
            case "3": LisaTellimus();  break;
            case "4": LisaDemo();      break;
            case "5": LisaSoundtrack(); break;
            case "6": KustutaToode();  break;
            case "0": return;
            default: Console.WriteLine("  ⚠  Vale valik."); Paus(); break;
        }
    }
}

void LisaMäng()
{
    Pealkiri("Lisa mäng");
    string pealkiri = Küsi("Pealkiri");
    string žanr     = Küsi("Žanr");
    string hindStr  = Küsi("Hind (€)");
    if (!decimal.TryParse(hindStr, out decimal hind))
    { Console.WriteLine("  ❌ Vale hind."); Paus(); return; }
    try { store.AddProduct(new Game(pealkiri, hind, žanr)); Console.WriteLine("  ✅ Mäng lisatud."); }
    catch (ArgumentException ex) { Console.WriteLine($"  ❌ {ex.Message}"); }
    Paus();
}

void LisaDLC()
{
    Pealkiri("Lisa DLC");
    string pealkiri  = Küsi("DLC pealkiri");
    string põhimäng  = Küsi("Põhimäng");
    string hindStr   = Küsi("Hind (€)");
    if (!decimal.TryParse(hindStr, out decimal hind))
    { Console.WriteLine("  ❌ Vale hind."); Paus(); return; }
    try { store.AddProduct(new DLC(pealkiri, hind, põhimäng)); Console.WriteLine("  ✅ DLC lisatud."); }
    catch (ArgumentException ex) { Console.WriteLine($"  ❌ {ex.Message}"); }
    Paus();
}

void LisaTellimus()
{
    Pealkiri("Lisa tellimus");
    string pealkiri = Küsi("Pealkiri");
    string hindStr  = Küsi("Hind (€)");
    string päevStr  = Küsi("Kestus (päevades)");
    if (!decimal.TryParse(hindStr, out decimal hind) || !int.TryParse(päevStr, out int päevad))
    { Console.WriteLine("  ❌ Valed andmed."); Paus(); return; }
    try { store.AddProduct(new Subscription(pealkiri, hind, päevad)); Console.WriteLine("  ✅ Tellimus lisatud."); }
    catch (ArgumentException ex) { Console.WriteLine($"  ❌ {ex.Message}"); }
    Paus();
}

void LisaDemo()
{
    Pealkiri("Lisa demo");
    string pealkiri = Küsi("Pealkiri");
    store.AddProduct(new Demo(pealkiri));
    Console.WriteLine("  ✅ Demo lisatud (tasuta).");
    Paus();
}

void LisaSoundtrack()
{
    Pealkiri("Lisa soundtrack");
    string pealkiri = Küsi("Pealkiri");
    string mäng     = Küsi("Mäng");
    string hindStr  = Küsi("Hind (€)");
    if (!decimal.TryParse(hindStr, out decimal hind))
    { Console.WriteLine("  ❌ Vale hind."); Paus(); return; }
    try { store.AddProduct(new Soundtrack(pealkiri, hind, mäng)); Console.WriteLine("  ✅ Soundtrack lisatud."); }
    catch (ArgumentException ex) { Console.WriteLine($"  ❌ {ex.Message}"); }
    Paus();
}

void KustutaToode()
{
    Pealkiri("Kustuta toode");
    var toode = ValiKataloogist("Kataloog");
    if (toode == null) { Paus(); return; }
    bool kustutatud = store.RemoveProduct(toode.Title);
    Console.WriteLine(kustutatud ? "  ✅ Toode kustutatud." : "  ❌ Kustutamine ebaõnnestus.");
    Paus();
}

// ── Käivitus ──────────────────────────────────────────────────
Peamenüü();
