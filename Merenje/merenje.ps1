# Salje popis na API na jedan od dva nacina i meri ukupno vreme sa strane klijenta.
#   put   - jedan PUT /api/artikli/{sifra}/stanje po artiklu (N HTTP zahteva)
#   batch - jedan POST /api/artikli/popis sa svim stavkama (1 HTTP zahtev)
#
# Primer:  .\merenje.ps1 -Varijanta put -Broj 100
# API mora biti pokrenut (profil http, port 5030), a baza resetovana na seed.
# Skripta se prvo prijavi (POST /api/auth/login) i token salje u svakom zahtevu,
# jer su endpointi zakljucani sa [Authorize].

param(
    [ValidateSet("put", "batch")]
    [string]$Varijanta = "batch",
    [int]$Broj = 10,
    [string]$Adresa = "http://localhost:5030",
    [string]$Korisnik = "marko",
    [string]$Lozinka = "marko123",
    [switch]$Zagrevanje
)

$ProgressPreference = 'SilentlyContinue'

# Prijava: token se dobija jednom i ne ulazi u merenje
$token = Invoke-RestMethod -Method Post -Uri "$Adresa/api/auth/login" -ContentType 'application/json' `
    -Body (@{ username = $Korisnik; password = $Lozinka } | ConvertTo-Json)
$zaglavlje = @{ Authorization = "Bearer $token" }

# Zagrevanje: prvi zahtev posle pokretanja je uvek spor (EF pravi model, JIT...),
# pa po jednom pozovemo oba endpointa da to ne bi uslo u merenje.
if ($Zagrevanje) {
    $p = Invoke-RestMethod -Method Post -Uri "$Adresa/api/popisi" -Headers $zaglavlje
    Invoke-RestMethod -Method Put -Uri "$Adresa/api/artikli/8600000000500/stanje" -Headers $zaglavlje -ContentType 'application/json' `
        -Body (@{ popisId = $p.id; kolicina = 100 } | ConvertTo-Json) | Out-Null
    Invoke-RestMethod -Method Post -Uri "$Adresa/api/artikli/popis" -Headers $zaglavlje -ContentType 'application/json' `
        -Body (@{ popisId = $p.id; stavke = @(@{ sifra = "8600000000500"; kolicina = 100 }) } | ConvertTo-Json -Depth 3) | Out-Null
    Write-Host "Zagrevanje zavrseno"
    return
}

# 1. Novi popis za ovo merenje
$popis = Invoke-RestMethod -Method Post -Uri "$Adresa/api/popisi" -Headers $zaglavlje

# 2. Stavke: prvih N artikala iz seed-a (sifre 8600000000001, 8600000000002, ...)
$stavke = 1..$Broj | ForEach-Object { @{ sifra = "86000000{0:D5}" -f $_; kolicina = $_ % 50 } }

# 3. Slanje i merenje
$brojZahteva = 0
$sat = [System.Diagnostics.Stopwatch]::StartNew()

if ($Varijanta -eq "put") {
    foreach ($s in $stavke) {
        $telo = @{ popisId = $popis.id; kolicina = $s.kolicina } | ConvertTo-Json
        Invoke-RestMethod -Method Put -Uri "$Adresa/api/artikli/$($s.sifra)/stanje" -Headers $zaglavlje -ContentType 'application/json' -Body $telo | Out-Null
        $brojZahteva++
    }
}
else {
    $telo = @{ popisId = $popis.id; stavke = $stavke } | ConvertTo-Json -Depth 3
    Invoke-RestMethod -Method Post -Uri "$Adresa/api/artikli/popis" -Headers $zaglavlje -ContentType 'application/json' -Body $telo | Out-Null
    $brojZahteva++
}

$sat.Stop()

[pscustomobject]@{
    Varijanta   = $Varijanta
    Broj        = $Broj
    PopisId     = $popis.id
    HttpZahteva = $brojZahteva
    VremeMs     = $sat.ElapsedMilliseconds
}
