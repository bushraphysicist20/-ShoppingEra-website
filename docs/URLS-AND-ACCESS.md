# ShoppingEra — Access URLs

## 1. Local URL (this computer only)

```
http://localhost:5080
```

Login page:

```
http://localhost:5080/Account/Login
```

Demo account:

```
Email:    demo@shoppingera.com
Password: Demo@123
```

## 2. Same Wi-Fi URL (phone / another laptop on the same network)

```
http://192.168.0.103:5080
```

This works only when:

- The computer is on the same Wi-Fi/LAN.
- The ShoppingEra app is running.
- Windows Firewall allows TCP port 5080 (a rule named `ShoppingEra 5080` was created).

## 3. Public live URL (share with anyone)

```
https://coordination-seasons-counting-woods.trycloudflare.com
```

This is a temporary Cloudflare quick tunnel. It works while:

- The ShoppingEra app is running.
- The `cloudflared` tunnel is running.
- The computer is awake and connected to the internet.

If the computer restarts, the tunnel stops and a new public URL is generated.

## How to start everything again

Open PowerShell in `C:\Users\Administrator\ShoppingEra`:

```powershell
# Start the website (listens on all network interfaces)
$env:ASPNETCORE_ENVIRONMENT='Development'
dotnet run --project src\ShoppingEra.Web --no-launch-profile --urls http://0.0.0.0:5080
```

In a second PowerShell window, start the public tunnel:

```powershell
.\tools\cloudflared.exe tunnel --url http://localhost:5080 --no-autoupdate
```

Copy the new `https://....trycloudflare.com` URL from the tunnel output.

## Permanent hosting

The public tunnel URL is for demos and submissions where the computer stays on.
For a permanent URL that works even when this computer is off, deploy the app to a
hosting provider.

The recommended option is **MonsterASP.NET free plan**:

- Permanent free subdomain: `https://<your-name>.runasp.net` or `https://<your-name>.tryasp.net`
- No credit card required
- .NET 10 support
- 5 GB persistent storage
- 256 MB RAM

The app is already prepared for this host:

- SQLite database and login keys are stored in the `private` folder next to
  `wwwroot`, so logins survive restarts.
- A production publish package is ready at:
  ```
  C:\Users\Administrator\ShoppingEra\ShoppingEra-publish.zip
  ```
- Step-by-step instructions:
  ```
  C:\Users\Administrator\ShoppingEra\docs\DEPLOY-MONSTERASP.md
  ```

The project is a standard ASP.NET Core app targeting `net10.0`, so it can be published with:

```powershell
dotnet publish src\ShoppingEra.Web -c Release -o publish
```

For other hosts (Azure App Service, Render, Railway, VPS), keep the SQLite database
on a persistent disk or replace it with a managed database, because some free
hosting file systems are ephemeral.
