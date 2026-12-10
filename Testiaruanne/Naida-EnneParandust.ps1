param([switch]$Portable)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$temporaryCheckout = Join-Path ([IO.Path]::GetTempPath()) ('shoping67-before-' + [Guid]::NewGuid().ToString('N'))
$baseline = '63fee0b1b54d795fa9447192f7ffdcf23b054575'
$evidence = Join-Path $PSScriptRoot 'UusKaivitus'

try {
    # Katsetame vana koodi eraldi töökataloogis; praeguseid lähtefaile ei muudeta.
    git -C $repo worktree add --detach $temporaryCheckout $baseline
    if ($LASTEXITCODE -ne 0) { throw 'Ajutise töökataloogi loomine ebaõnnestus.' }

    Copy-Item (Join-Path $repo 'ToodedTestid/TestiAndmed.cs') (Join-Path $temporaryCheckout 'ToodedTestid/TestiAndmed.cs')
    Copy-Item (Join-Path $repo 'ToodedTestid/RegressiooniTests.cs') (Join-Path $temporaryCheckout 'ToodedTestid/RegressiooniTests.cs')
    $project = Join-Path $temporaryCheckout 'ToodedTestid/ToodedTestid.csproj'

    if ($Portable) {
        $runner = Join-Path $temporaryCheckout 'Tests/Shop.PortableTests'
        New-Item -ItemType Directory -Force $runner | Out-Null
        Copy-Item (Join-Path $repo 'Tests/Shop.PortableTests/Shop.PortableTests.csproj') $runner
        $project = Join-Path $runner 'Shop.PortableTests.csproj'
    }

    # Oodatud tulemus on kolm punast ja 33 rohelist juhtu.
    dotnet test $project --logger 'trx;LogFileName=before.trx' --results-directory (Join-Path $evidence 'enne')
    $beforeExit = $LASTEXITCODE
    if ($beforeExit -ne 1) { throw "Oodati testide ebaõnnestumist, kuid väljumiskood oli $beforeExit." }

    [xml]$result = Get-Content -Raw (Join-Path $evidence 'enne/before.trx')
    $counter = $result.SelectSingleNode("//*[local-name()='Counters']")
    if ($counter.total -ne '36' -or $counter.failed -ne '3' -or $counter.passed -ne '33') {
        throw 'Tulemus erineb salvestatud algseisust. Kontrolli TRX-faili.'
    }
    Write-Host 'Vana kood: 33 läbitud, 3 ebaõnnestunud. Praegused lähtefailid jäid muutmata.'
}
finally {
    if (Test-Path $temporaryCheckout) {
        # Eemaldame ainult selle skripti loodud ajutise checkouti.
        git -C $repo worktree remove --force $temporaryCheckout
    }
}

$currentProject = Join-Path $repo 'ToodedTestid/ToodedTestid.csproj'
if ($Portable) { $currentProject = Join-Path $repo 'Tests/Shop.PortableTests/Shop.PortableTests.csproj' }
dotnet test $currentProject --logger 'trx;LogFileName=after.trx' --results-directory (Join-Path $evidence 'parast')
if ($LASTEXITCODE -ne 0) { throw 'Parandatud koodi testides on vigu.' }
