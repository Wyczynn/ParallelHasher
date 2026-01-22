$root = "TestData"

Write-Host "Creating test data in '$root'"

# Remove old folder if exists
if (Test-Path $root) {
    Write-Host "Removing old test data..."
    Remove-Item $root -Recurse -Force
}

# Create directory structure
$dirs = @(
    "$root\small",
    "$root\medium",
    "$root\large",
    "$root\mixed",
    "$root\locked"
)

foreach ($dir in $dirs) {
    New-Item -ItemType Directory -Path $dir -Force | Out-Null
}

# -------------------------
# SMALL FILES (1–5 KB)
# -------------------------
Write-Host "Creating small files..."
for ($i = 1; $i -le 1000; $i++) {
    $lines = Get-Random -Minimum 20 -Maximum 100
    $content = ""
    for ($j = 1; $j -le $lines; $j++) {
        $content += "This is small file $i, line $j`n"
    }
    Set-Content "$root\small\file_$i.txt" $content
}

# -------------------------
# MEDIUM FILES (200–500 KB)
# -------------------------
Write-Host "Creating medium files..."
for ($i = 1; $i -le 200; $i++) {
    $sizeKb = Get-Random -Minimum 500 -Maximum 1000
    $path = "$root\medium\medium_$i.bin"

    fsutil file createnew $path ($sizeKb * 1024) | Out-Null
}

# -------------------------
# LARGE FILES (50 MB, 100 MB)
# -------------------------
Write-Host "Creating large files..."
$largeSizes = @(50, 100) # MB
$index = 1

foreach ($mb in $largeSizes) {
    $path = "$root\large\large_$index.bin"
    fsutil file createnew $path ($mb * 1024 * 1024) | Out-Null
    $index++
}

# -------------------------
# MIXED FILES
# -------------------------
Write-Host "Creating mixed files..."
for ($i = 1; $i -le 10; $i++) {
    $sizeKb = Get-Random -Minimum 50 -Maximum 300
    $path = "$root\mixed\random_$i.dat"
    fsutil file createnew $path ($sizeKb * 1024) | Out-Null
}

Write-Host ""
Write-Host "✅ Test data created successfully."
Write-Host "📁 Folder: $root"
