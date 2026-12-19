# =============================================================================
# ShoppingEra â€” manual/automated smoke test
# Run the app first, then execute:
#   pwsh -File scripts/smoke-test.ps1
# Optional: -BaseUrl http://localhost:5080
# =============================================================================
param(
    [string]$BaseUrl = "http://localhost:5080"
)

$ErrorActionPreference = "Stop"
$script:Failures = 0
$session = New-Object Microsoft.PowerShell.Commands.WebRequestSession

function Write-Check {
    param([string]$Name, [bool]$Passed, [string]$Detail = "")
    if ($Passed) {
        Write-Host "PASS  $Name" -ForegroundColor Green
    } else {
        Write-Host "FAIL  $Name  $Detail" -ForegroundColor Red
        $script:Failures++
    }
}

function Get-Page {
    param([string]$Path)
    return Invoke-WebRequest -Uri "$BaseUrl$Path" -UseBasicParsing -WebSession $session -TimeoutSec 30
}

function Get-Token {
    param([string]$Html)
    $match = [regex]::Match($Html, '__RequestVerificationToken[^>]*value="([^"]+)"')
    if (-not $match.Success) { throw "Anti-forgery token not found." }
    return $match.Groups[1].Value
}

function Post-Form {
    param([string]$Path, [hashtable]$Fields, [string]$Token)
    $body = @{ __RequestVerificationToken = $Token }
    foreach ($key in $Fields.Keys) { $body[$key] = $Fields[$key] }
    return Invoke-WebRequest -Uri "$BaseUrl$Path" -Method Post -Body $body -UseBasicParsing `
        -WebSession $session -TimeoutSec 30 -MaximumRedirection 5
}

Write-Host "`n=== Public storefront ===" -ForegroundColor Cyan
$homePage = Get-Page "/"
Write-Check "Home page returns 200" ($homePage.StatusCode -eq 200)
Write-Check "Hero headline present" ($homePage.Content -match "Shop\s*<span[^>]*>Beyond</span>")
Write-Check "Featured product cards rendered" (([regex]::Matches($homePage.Content, 'class="se-product-card')).Count -ge 4)
Write-Check "Category cards rendered" (([regex]::Matches($homePage.Content, 'se-category-card')).Count -ge 6)

$search = Get-Page "/Products?q=headphones"
Write-Check "Search returns 200" ($search.StatusCode -eq 200)
Write-Check "Search finds Aurora headphones" ($search.Content -match "Aurora Wireless Headphones")
Write-Check "Search result count is 1" ($search.Content -match 'id="product-count"[\s\S]*?<strong>1</strong>')

$audio = Get-Page "/Products?category=audio"
Write-Check "Category filter returns 200" ($audio.StatusCode -eq 200)
Write-Check "Audio category shows 3 products" ($audio.Content -match 'id="product-count"[\s\S]*?<strong>3</strong>')

$noResults = Get-Page "/Products?q=zzzznotfound"
Write-Check "Search with no matches shows the empty state" ($noResults.Content -match 'id="no-products"')

$priceAsc = Get-Page "/Products?sort=price-asc"
$ascFirstCard = [regex]::Match($priceAsc.Content, 'id="product-card-(\d+)"').Groups[1].Value
Write-Check "Price ascending sort lists the cheapest product first" ($ascFirstCard -eq "12") "was $ascFirstCard"

$priceDesc = Get-Page "/Products?sort=price-desc"
$descFirstCard = [regex]::Match($priceDesc.Content, 'id="product-card-(\d+)"').Groups[1].Value
Write-Check "Price descending sort lists the most expensive product first" ($descFirstCard -eq "16") "was $descFirstCard"

$pageTwo = Get-Page "/Products?page=2"
Write-Check "Pagination page 2 loads" ($pageTwo.StatusCode -eq 200 -and $pageTwo.Content -match 'page-item active')

$missingProductStatus = 0
try {
    $missingProduct = Invoke-WebRequest -Uri "$BaseUrl/Products/Details/99999" -UseBasicParsing -TimeoutSec 30
    $missingProductStatus = $missingProduct.StatusCode
} catch {
    $missingProductStatus = [int]$_.Exception.Response.StatusCode
}
Write-Check "Unknown product returns 404" ($missingProductStatus -eq 404) "was $missingProductStatus"

$details = Get-Page "/Products/Details/1"
Write-Check "Product details returns 200" ($details.StatusCode -eq 200)
Write-Check "Product title present" ($details.Content -match 'id="product-title"')
Write-Check "Add-to-cart control present" ($details.Content -match 'id="add-to-cart-btn"')

Write-Host "`n=== Guest cart + intentional bug check ===" -ForegroundColor Cyan
$detailsToken = Get-Token $details.Content
$added = Post-Form "/Cart/Add" @{ productId = "1"; quantity = "1"; returnUrl = "/Cart" } $detailsToken
Write-Check "Add to cart redirects to cart" ($added.StatusCode -eq 200 -and $added.Content -match 'id="cart-item-\d+"')

$cart = Get-Page "/Cart"
$itemId = [regex]::Match($cart.Content, 'id="cart-item-(\d+)"').Groups[1].Value
$quantityBefore = [regex]::Match($cart.Content, 'id="quantity-' + $itemId + '"[^>]*value="([^"]+)"').Groups[1].Value
$subtotalBefore = [regex]::Match($cart.Content, 'id="cart-subtotal">\$([0-9.]+)<').Groups[1].Value
$totalBefore = [regex]::Match($cart.Content, 'id="cart-total">\$([0-9.]+)<').Groups[1].Value
$lineBefore = [regex]::Match($cart.Content, 'id="line-total-' + $itemId + '">\s*\$([0-9.]+)').Groups[1].Value

Write-Check "Cart contains the added item" (-not [string]::IsNullOrWhiteSpace($itemId))
Write-Check "Initial quantity is 1" ($quantityBefore -eq "1")
Write-Check "Initial line total is 189.00" ($lineBefore -eq "189.00")
Write-Check "Initial cart total is 189.00 (free shipping unlocked)" ($totalBefore -eq "189.00") "was $totalBefore"

$cartToken = Get-Token $cart.Content
$updated = Post-Form "/Cart/UpdateQuantity" @{ id = $itemId; quantity = "2" } $cartToken
$cartAfter = Get-Page "/Cart"
$quantityAfter = [regex]::Match($cartAfter.Content, 'id="quantity-' + $itemId + '"[^>]*value="([^"]+)"').Groups[1].Value
$subtotalAfter = [regex]::Match($cartAfter.Content, 'id="cart-subtotal">\$([0-9.]+)<').Groups[1].Value
$totalAfter = [regex]::Match($cartAfter.Content, 'id="cart-total">\$([0-9.]+)<').Groups[1].Value
$lineAfter = [regex]::Match($cartAfter.Content, 'id="line-total-' + $itemId + '">\s*\$([0-9.]+)').Groups[1].Value

Write-Check "Quantity increased to 2" ($quantityAfter -eq "2")
Write-Check "BUG REPRODUCED: line total still 189.00 after increase" ($lineAfter -eq "189.00") "was $lineAfter"
Write-Check "BUG REPRODUCED: subtotal still 189.00 after increase" ($subtotalAfter -eq "189.00") "was $subtotalAfter"
Write-Check "BUG REPRODUCED: total still 189.00 after increase" ($totalAfter -eq "189.00") "was $totalAfter"

Write-Host "`n=== Authentication ===" -ForegroundColor Cyan
$loginPage = Get-Page "/Account/Login"
Write-Check "Login page returns 200" ($loginPage.StatusCode -eq 200)
Write-Check "Demo credentials shown" ($loginPage.Content -match "demo@@shoppingera.com|demo@shoppingera.com")

# Negative login check in an isolated session.
$authProbe = New-Object Microsoft.PowerShell.Commands.WebRequestSession
$probeLogin = Invoke-WebRequest -Uri "$BaseUrl/Account/Login" -UseBasicParsing -WebSession $authProbe -TimeoutSec 30
$probeToken = Get-Token $probeLogin.Content
$badLogin = Invoke-WebRequest -Uri "$BaseUrl/Account/Login" -Method Post -UseBasicParsing -WebSession $authProbe `
    -Body @{ __RequestVerificationToken = $probeToken; Email = "demo@shoppingera.com"; Password = "WrongPass1"; RememberMe = "false" } `
    -TimeoutSec 30 -MaximumRedirection 5
Write-Check "Invalid password is rejected" ($badLogin.Content -match "Invalid email or password")

# Registration check in an isolated session with a unique email.
$regSession = New-Object Microsoft.PowerShell.Commands.WebRequestSession
$regPage = Invoke-WebRequest -Uri "$BaseUrl/Account/Register" -UseBasicParsing -WebSession $regSession -TimeoutSec 30
$regToken = Get-Token $regPage.Content
$uniqueEmail = "qa." + (Get-Date -Format "yyyyMMddHHmmss") + "@shoppingera.test"
$regResult = Invoke-WebRequest -Uri "$BaseUrl/Account/Register" -Method Post -UseBasicParsing -WebSession $regSession `
    -Body @{
        __RequestVerificationToken = $regToken
        FullName                   = "QA Tester"
        Email                      = $uniqueEmail
        Password                   = "QaTest@123"
        ConfirmPassword            = "QaTest@123"
        AcceptTerms                = "true"
    } -TimeoutSec 30 -MaximumRedirection 5
$regDashboard = Invoke-WebRequest -Uri "$BaseUrl/Dashboard" -UseBasicParsing -WebSession $regSession -TimeoutSec 30
Write-Check "New user registration succeeds" ($regResult.StatusCode -eq 200 -and $regResult.Content -match "Welcome to ShoppingEra")
Write-Check "New account can open the dashboard" ($regDashboard.Content -match "QA Tester")

# Profile update in the registered account.
$regProfile = Invoke-WebRequest -Uri "$BaseUrl/Dashboard/Profile" -UseBasicParsing -WebSession $regSession -TimeoutSec 30
$regProfileToken = Get-Token $regProfile.Content
$regProfilePost = Invoke-WebRequest -Uri "$BaseUrl/Dashboard/Profile" -Method Post -UseBasicParsing -WebSession $regSession `
    -Body @{
        __RequestVerificationToken = $regProfileToken
        FullName                   = "QA Tester Updated"
        Email                      = $uniqueEmail
        Phone                      = "+1 555 010 0000"
    } -TimeoutSec 30 -MaximumRedirection 5
Write-Check "Profile update succeeds" ($regProfilePost.Content -match "profile has been updated")
$regDashboardUpdated = Invoke-WebRequest -Uri "$BaseUrl/Dashboard" -UseBasicParsing -WebSession $regSession -TimeoutSec 30
Write-Check "Updated profile name appears in the dashboard" ($regDashboardUpdated.Content -match "QA Tester Updated")

# A signed-in user must not be able to read another user's order.
$foreignOrderStatus = 0
try {
    $foreignOrder = Invoke-WebRequest -Uri "$BaseUrl/Dashboard/Order/1" -UseBasicParsing -WebSession $regSession -TimeoutSec 30
    $foreignOrderStatus = $foreignOrder.StatusCode
} catch {
    $foreignOrderStatus = [int]$_.Exception.Response.StatusCode
}
Write-Check "User cannot view another user's order" ($foreignOrderStatus -eq 404) "was $foreignOrderStatus"

$loginToken = Get-Token $loginPage.Content
$loggedIn = Post-Form "/Account/Login" @{ Email = "demo@shoppingera.com"; Password = "Demo@123"; RememberMe = "true"; returnUrl = "/" } $loginToken
Write-Check "Demo login succeeds" ($loggedIn.StatusCode -eq 200 -and $loggedIn.Content -match "Hello|Dashboard|Alex")

$dashboard = Get-Page "/Dashboard"
Write-Check "Dashboard returns 200 when signed in" ($dashboard.StatusCode -eq 200)
Write-Check "Dashboard shows demo name" ($dashboard.Content -match "Alex Morgan")
Write-Check "Dashboard shows recent order activity" ($dashboard.Content -match "SE-")
Write-Check "Header shows a sign-out control" ($dashboard.Content -match 'id="header-logout-btn"')

$orders = Get-Page "/Dashboard/Orders"
Write-Check "Order history returns 200" ($orders.StatusCode -eq 200)
Write-Check "Seeded processing order listed" ($orders.Content -match "SE-2026-1078")

Write-Host "`n=== Checkout (totals recalculated correctly) ===" -ForegroundColor Cyan
$mergedCart = Get-Page "/Cart"
Write-Check "Guest cart merges into the account cart on login" ($mergedCart.Content -match "Aurora Wireless Headphones")

# Reset the demo account cart so the checkout assertion is deterministic.
$mergedToken = Get-Token $mergedCart.Content
Post-Form "/Cart/Clear" @{} $mergedToken | Out-Null
Write-Check "Cart can be cleared" ((Get-Page "/Cart").Content -match 'id="empty-cart"')
$freshDetails = Get-Page "/Products/Details/1"
$freshAddToken = Get-Token $freshDetails.Content
Post-Form "/Cart/Add" @{ productId = "1"; quantity = "2"; returnUrl = "/Checkout" } $freshAddToken | Out-Null

$checkout = Get-Page "/Checkout"
Write-Check "Checkout page returns 200 when signed in" ($checkout.StatusCode -eq 200)
Write-Check "Checkout is prefilled with demo email" ($checkout.Content -match 'value="demo@shoppingera.com"')
$checkoutSubtotal = [regex]::Match($checkout.Content, 'id="checkout-subtotal">\$([0-9.]+)<').Groups[1].Value
$checkoutTotal = [regex]::Match($checkout.Content, 'id="checkout-total">\$([0-9.]+)<').Groups[1].Value
Write-Check "Checkout subtotal is correct for 2 units (378.00)" ($checkoutSubtotal -eq "378.00") "was $checkoutSubtotal"
Write-Check "Checkout total is 378.00 with free shipping" ($checkoutTotal -eq "378.00") "was $checkoutTotal"

$checkoutToken = Get-Token $checkout.Content
$confirmation = Post-Form "/Checkout" @{
    FullName     = "Alex Morgan"
    Email        = "demo@shoppingera.com"
    Phone        = "+1 555 014 2200"
    AddressLine1 = "18 Maple Street"
    AddressLine2 = "Apt 4B"
    City         = "Portland"
    State        = "Oregon"
    PostalCode   = "97205"
    Country      = "United States"
    Notes        = "Smoke test order"
} $checkoutToken

Write-Check "Order placed and confirmation shown" ($confirmation.StatusCode -eq 200 -and $confirmation.Content -match 'id="order-number"')
$orderNumber = [regex]::Match($confirmation.Content, 'id="order-number">([^<]+)<').Groups[1].Value.Trim()
Write-Check "Confirmation contains an order number" ($orderNumber -match '^SE-')
$confirmationTotal = [regex]::Match($confirmation.Content, 'id="order-total">\$([0-9.]+)<').Groups[1].Value
Write-Check "Confirmed order total is 378.00 (bug not carried into order)" ($confirmationTotal -eq "378.00") "was $confirmationTotal"
Write-Check "Cart is empty after checkout" ((Get-Page "/Cart").Content -match 'id="empty-cart"')

# A POST without an anti-forgery token must be rejected.
$forgeryStatus = 0
try {
    $forgery = Invoke-WebRequest -Uri "$BaseUrl/Cart/Add" -Method Post -UseBasicParsing -WebSession $session `
        -Body @{ productId = "1"; quantity = "1" } -TimeoutSec 30
    $forgeryStatus = $forgery.StatusCode
} catch {
    $forgeryStatus = [int]$_.Exception.Response.StatusCode
}
Write-Check "POST without an anti-forgery token is rejected" ($forgeryStatus -eq 400) "was $forgeryStatus"

Write-Host "`n=== Protected routes, errors and sign-out ===" -ForegroundColor Cyan
$anonymous = New-Object Microsoft.PowerShell.Commands.WebRequestSession
$protected = Invoke-WebRequest -Uri "$BaseUrl/Dashboard" -UseBasicParsing -WebSession $anonymous -MaximumRedirection 5 -TimeoutSec 30
Write-Check "Anonymous dashboard access redirects to login" ($protected.Content -match 'id="login-form"')

$notFoundStatus = 0
$notFoundContent = ""
try {
    $notFound = Invoke-WebRequest -Uri "$BaseUrl/this-page-does-not-exist" -UseBasicParsing -TimeoutSec 30
    $notFoundStatus = $notFound.StatusCode
    $notFoundContent = $notFound.Content
} catch {
    $notFoundStatus = [int]$_.Exception.Response.StatusCode
    $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
    $notFoundContent = $reader.ReadToEnd()
}
Write-Check "Unknown URL returns 404 status" ($notFoundStatus -eq 404) "was $notFoundStatus"
Write-Check "Friendly 404 page rendered" ($notFoundContent -match "wandered off")

$dashboardToken = Get-Token (Get-Page "/Dashboard").Content
$loggedOut = Post-Form "/Account/Logout" @{} $dashboardToken
Write-Check "Sign out returns to storefront" ($loggedOut.StatusCode -eq 200 -and $loggedOut.Content -match "Shop\s*<span")
$afterLogout = Get-Page "/Dashboard"
Write-Check "Dashboard is protected after sign-out" ($afterLogout.Content -match 'id="login-form"')

Write-Host "`n=== Result ===" -ForegroundColor Cyan
if ($script:Failures -eq 0) {
    Write-Host "All smoke checks passed." -ForegroundColor Green
    exit 0
} else {
    Write-Host "$script:Failures check(s) failed." -ForegroundColor Red
    exit 1
}

