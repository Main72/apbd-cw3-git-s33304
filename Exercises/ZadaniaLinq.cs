using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    /// <summary>
    /// Zadanie:
    /// Wyszukaj wszystkich studentów mieszkających w Warsaw.
    /// Zwróć numer indeksu, pełne imię i nazwisko oraz miasto.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko, Miasto
    /// FROM Studenci
    /// WHERE Miasto = 'Warsaw';
    /// </summary>
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci.Where(i => i.Miasto == "Warsaw")
            .Select(i=>$"{i.NumerIndeksu} , {i.Imie},{i.Nazwisko} , {i.Miasto}");
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj listę adresów e-mail wszystkich studentów.
    /// Użyj projekcji, tak aby w wyniku nie zwracać całych obiektów.
    ///
    /// SQL:
    /// SELECT Email
    /// FROM Studenci;
    /// </summary>
    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci.Select(i => i.Email);
    }

    /// <summary>
    /// Zadanie:
    /// Posortuj studentów alfabetycznie po nazwisku, a następnie po imieniu.
    /// Zwróć numer indeksu i pełne imię i nazwisko.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko
    /// FROM Studenci
    /// ORDER BY Nazwisko, Imie;
    /// </summary>
    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci.OrderBy(s => s.Nazwisko).ThenBy(s => s.Imie)
            .Select(s => $"{s.NumerIndeksu}, {s.Imie}, {s.Nazwisko}");
    }

    /// <summary>
    /// Zadanie:
    /// Znajdź pierwszy przedmiot z kategorii Analytics.
    /// Jeżeli taki przedmiot nie istnieje, zwróć komunikat tekstowy.
    ///
    /// SQL:
    /// SELECT TOP 1 Nazwa, DataStartu
    /// FROM Przedmioty
    /// WHERE Kategoria = 'Analytics';
    /// </summary>
    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        return
        [
            DaneUczelni.Przedmioty.Where(k => k.Kategoria == "Analytics").Select(p => $"{p.Nazwa} , {p.DataStartu}")
                .FirstOrDefault() ?? "NO SUCH CLASS"
        ];
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy w danych istnieje przynajmniej jeden nieaktywny zapis.
    /// Zwróć jedno zdanie z odpowiedzią True/False albo Tak/Nie.
    ///
    /// SQL:
    /// SELECT CASE WHEN EXISTS (
    ///     SELECT 1
    ///     FROM Zapisy
    ///     WHERE CzyAktywny = 0
    /// ) THEN 1 ELSE 0 END;
    /// </summary>
    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        return [DaneUczelni.Zapisy.Any(zap => zap.CzyAktywny == false) ? "Tak" : "Nie"];
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy każdy prowadzący ma uzupełnioną nazwę katedry.
    /// Warto użyć metody, która weryfikuje warunek dla całej kolekcji.
    ///
    /// SQL:
    /// SELECT CASE WHEN COUNT(*) = COUNT(Katedra)
    /// THEN 1 ELSE 0 END
    /// FROM Prowadzacy;
    /// </summary>
    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        return [DaneUczelni.Prowadzacy.All(p => !string.IsNullOrEmpty(p.Katedra)) ? "tak" : "nie"];
    }

    /// <summary>
    /// Zadanie:
    /// Policz, ile aktywnych zapisów znajduje się w systemie.
    ///
    /// SQL:
    /// SELECT COUNT(*)
    /// FROM Zapisy
    /// WHERE CzyAktywny = 1;
    /// </summary>
    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        return [DaneUczelni.Zapisy.Count(z => z.CzyAktywny).ToString()];
    }

    /// <summary>
    /// Zadanie:
    /// Pobierz listę unikalnych miast studentów i posortuj ją rosnąco.
    ///
    /// SQL:
    /// SELECT DISTINCT Miasto
    /// FROM Studenci
    /// ORDER BY Miasto;
    /// </summary>
    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Miasto)
            .Distinct()
            .OrderBy(miasto => miasto);
    }

    /// <summary>
    /// Zadanie:
    /// Zwróć trzy najnowsze zapisy na przedmioty.
    /// W wyniku pokaż datę zapisu, identyfikator studenta i identyfikator przedmiotu.
    ///
    /// SQL:
    /// SELECT TOP 3 DataZapisu, StudentId, PrzedmiotId
    /// FROM Zapisy
    /// ORDER BY DataZapisu DESC;
    /// </summary>
    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(z => z.DataZapisu)
            .Take(3)
            .Select(z => $"Data: {z.DataZapisu} , Student: {z.StudentId} ,Przedmiot: {z.PrzedmiotId}");
    }

    /// <summary>
    /// Zadanie:
    /// Zaimplementuj prostą paginację dla listy przedmiotów.
    /// Załóż stronę o rozmiarze 2 i zwróć drugą stronę danych.
    ///
    /// SQL:
    /// SELECT Nazwa, Kategoria
    /// FROM Przedmioty
    /// ORDER BY Nazwa
    /// OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
    /// </summary>
    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        return DaneUczelni.Przedmioty
            .OrderBy(p => p.Nazwa)
            .Skip(2) 
            .Take(2) 
            .Select(p => $"{p.Nazwa} ({p.Kategoria})");
    }

    /// <summary>
    /// Zadanie:
    /// Połącz studentów z zapisami po StudentId.
    /// Zwróć pełne imię i nazwisko studenta oraz datę zapisu.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, z.DataZapisu
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId;
    /// </summary>
    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci.Join(
            DaneUczelni.Zapisy,          
            s => s.Id,                     
            z => z.StudentId,               
            (s, z) => $"{s.Imie} {s.Nazwisko} - {z.DataZapisu}" 
        );
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj wszystkie pary student-przedmiot na podstawie zapisów.
    /// Użyj podejścia, które pozwoli spłaszczyć dane do jednej sekwencji wyników.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, p.Nazwa
    /// FROM Zapisy z
    /// JOIN Studenci s ON s.Id = z.StudentId
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId;
    /// </summary>
    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Join(DaneUczelni.Studenci, 
                z => z.StudentId, 
                s => s.Id, 
                (z, s) => new { z.PrzedmiotId, s.Imie, s.Nazwisko }) 
            .Join(DaneUczelni.Przedmioty, 
                temp => temp.PrzedmiotId, 
                p => p.Id, 
                (temp, p) => $"{temp.Imie} {temp.Nazwisko} - {p.Nazwa}"); 
    }

    /// <summary>
    /// Zadanie:
    /// Pogrupuj zapisy według przedmiotu i zwróć nazwę przedmiotu oraz liczbę zapisów.
    ///
    /// SQL:
    /// SELECT p.Nazwa, COUNT(*)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .Join(DaneUczelni.Przedmioty,
                z => z.PrzedmiotId,
                p => p.Id,
                (z, p) => new { p.Nazwa }) 
            .GroupBy(temp => temp.Nazwa)  
            .Select(group => $"{group.Key}: {group.Count()}") 
            .OrderBy(s => s);
    }

    /// <summary>
    /// Zadanie:
    /// Oblicz średnią ocenę końcową dla każdego przedmiotu.
    /// Pomiń rekordy, w których ocena końcowa ma wartość null.
    ///
    /// SQL:
    /// SELECT p.Nazwa, AVG(z.OcenaKoncowa)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Join(DaneUczelni.Przedmioty, z => z.PrzedmiotId, p => p.Id, (z, p) => new { p.Nazwa, z.OcenaKoncowa })
            .Where(tmp => tmp.OcenaKoncowa != null).GroupBy(tmp => tmp.Nazwa)
            .Select(group => $"{group.Key}: {group.Average(x=>x.OcenaKoncowa)}");
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego prowadzącego policz liczbę przypisanych przedmiotów.
    /// W wyniku zwróć pełne imię i nazwisko oraz liczbę przedmiotów.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, COUNT(p.Id)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .LeftJoin(
                DaneUczelni.Przedmioty,
                pr => pr.Id,
                p => p.ProwadzacyId,
                (pr, p) => new { pr.Imie, pr.Nazwisko, HasSubject = p != null } 
            )
            .GroupBy(x => new { x.Imie, x.Nazwisko }) 
            .Select(group => $"{group.Key.Imie} {group.Key.Nazwisko}: {group.Count(x => x.HasSubject)}");
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego studenta znajdź jego najwyższą ocenę końcową.
    /// Pomiń studentów, którzy nie mają jeszcze żadnej oceny.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, MAX(z.OcenaKoncowa)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY s.Imie, s.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Studenci.Join(DaneUczelni.Zapisy, s => s.Id, z => z.StudentId,
                (s, z) => new { s.Id, s.Imie, s.Nazwisko, z.OcenaKoncowa })
            .Where(z => z.OcenaKoncowa != null)
            .GroupBy(z => new { z.Id,z.Imie, z.Nazwisko })
            .Select(group => $"{group.Key.Imie} {group.Key.Nazwisko}: {group.Max(x => x.OcenaKoncowa)}");
        
    }

    /// <summary>
    /// Wyzwanie:
    /// Znajdź studentów, którzy mają więcej niż jeden aktywny zapis.
    /// Zwróć pełne imię i nazwisko oraz liczbę aktywnych przedmiotów.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Imie, s.Nazwisko
    /// HAVING COUNT(*) > 1;
    /// </summary>
    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {

        return DaneUczelni.Studenci.Join(DaneUczelni.Zapisy,
                s => s.Id,
                z => z.StudentId,
                (s, z) => new { s.Id, s.Imie, s.Nazwisko, z.CzyAktywny })
            .Where(z => z.CzyAktywny == true)
            .GroupBy(z => new { z.Id, z.Imie, z.Nazwisko })
            // .Where(s => s.Count() > 1)
            // .Select(s=>$"{s.Key.Imie} {s.Key.Nazwisko} : {s.Count}");
            .Select(s => 
                new
                {
                    PelneImie = $"{s.Key.Imie} {s.Key.Nazwisko}",
                    count = s.Count()
                })
            .Where(s => s.count>1)
            .Select(s=>$"{s.PelneImie}: {s.count}");
            
    }

    /// <summary>
    /// Wyzwanie:
    /// Wypisz przedmioty startujące w kwietniu 2026, dla których żaden zapis nie ma jeszcze oceny końcowej.
    ///
    /// SQL:
    /// SELECT p.Nazwa
    /// FROM Przedmioty p
    /// JOIN Zapisy z ON p.Id = z.PrzedmiotId
    /// WHERE MONTH(p.DataStartu) = 4 AND YEAR(p.DataStartu) = 2026
    /// GROUP BY p.Nazwa
    /// HAVING SUM(CASE WHEN z.OcenaKoncowa IS NOT NULL THEN 1 ELSE 0 END) = 0;
    /// </summary>
    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty
            .Where(pr => pr.DataStartu.Month == 4 && pr.DataStartu.Year == 2026)
            .Join(DaneUczelni.Zapisy,
                pr => pr.Id,
                z => z.PrzedmiotId,
                (pr, z) => new { pr.Nazwa, z.OcenaKoncowa })
            .GroupBy(x => x.Nazwa)
            .Where(g => g.All(s => s.OcenaKoncowa == null))
            .Select(g => g.Key);
    }

    /// <summary>
    /// Wyzwanie:
    /// Oblicz średnią ocen końcowych dla każdego prowadzącego na podstawie wszystkich jego przedmiotów.
    /// Pomiń brakujące oceny, ale pozostaw samych prowadzących w wyniku.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, AVG(z.OcenaKoncowa)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// LEFT JOIN Zapisy z ON z.PrzedmiotId = p.Id
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        // return DaneUczelni.Prowadzacy.Join(DaneUczelni.Przedmioty,
        //         pr => pr.Id,
        //         p => p.ProwadzacyId,
        //         (pr, p) => new { pr.Imie, pr.Nazwisko, p.Nazwa, p.Id })
        //     .Join(DaneUczelni.Zapisy,
        //         pr => pr.Id,
        //         z => z.PrzedmiotId,
        //         (pr, z) => new { pr.Imie, pr.Nazwisko, z.OcenaKoncowa })
        //     .Where(x => x.OcenaKoncowa != null)
        //     .GroupBy(x => new { x.Imie, x.Nazwisko })
        //     .Select(x => $"{x.Key.Imie} {x.Key.Nazwisko}: {x.Average(z => z.OcenaKoncowa)}");

        return DaneUczelni.Prowadzacy
            .Select(pr => new
            {
                pr.Id,
                pr.Imie,
                pr.Nazwisko,
                Oceny = DaneUczelni.Przedmioty
                    .Where(p => p.ProwadzacyId == pr.Id)
                    .Join(DaneUczelni.Zapisy,         
                        p => p.Id, 
                        z => z.PrzedmiotId, 
                        (p, z) => z.OcenaKoncowa)
                    .Where(ocena => ocena != null)     
            })
            .Select(x =>
            {
                string wynikOceny = x.Oceny.Average()?.ToString() ?? "Brak ocen";
                return $"{x.Imie} {x.Nazwisko}: {wynikOceny}";
            });

    }

    /// <summary>
    /// Wyzwanie:
    /// Pokaż miasta studentów oraz liczbę aktywnych zapisów wykonanych przez studentów z danego miasta.
    /// Posortuj wynik malejąco po liczbie aktywnych zapisów.
    ///
    /// SQL:
    /// SELECT s.Miasto, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Miasto
    /// ORDER BY COUNT(*) DESC;
    /// </summary>
    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow(){
        
        return DaneUczelni.Studenci
            .Select(x => new
            {
                x.Miasto,
                LiczbaZapisowStudenta = DaneUczelni.Zapisy
                    .Count(z => z.StudentId == x.Id && z.CzyAktywny)
            })
            .Where(x => x.LiczbaZapisowStudenta > 0)
            .GroupBy(x=>x.Miasto)
            .Select(g => new
            {
                Miasto = g.Key,
                LacznaLiczbaZapisow = g.Sum(student => student.LiczbaZapisowStudenta) 
            })
            .OrderByDescending(x => x.LacznaLiczbaZapisow)
            .Select(x => $"{x.Miasto}: {x.LacznaLiczbaZapisow}");
        
        // return DaneUczelni.Studenci
        //     // 1. Łączymy studentów z zapisami
        //     .Join(DaneUczelni.Zapisy,
        //         s => s.Id,
        //         z => z.StudentId,
        //         (s, z) => new { s.Miasto, z.CzyAktywny })
        //     // 2. Filtrujemy tylko aktywne zapisy (WHERE)
        //     .Where(x => x.CzyAktywny)
        //     // 3. Grupujemy po mieście (GROUP BY)
        //     .GroupBy(x => x.Miasto)
        //     // 4. Sortujemy malejąco po liczbie elementów w grupie (ORDER BY COUNT(*) DESC)
        //     .OrderByDescending(g => g.Count())
        //     // 5. Formujemy ostateczny wynik (SELECT)
        //     .Select(g => $"{g.Key}: {g.Count()}");
        //
            
    }

    private static NotImplementedException Niezaimplementowano(string nazwaMetody)
    {
        return new NotImplementedException(
            $"Uzupełnij metodę {nazwaMetody} w pliku Exercises/ZadaniaLinq.cs i uruchom polecenie ponownie.");
    }
}
