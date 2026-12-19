# Permanent deployment — MonsterASP.NET (free)

This guide publishes ShoppingEra to a permanent free subdomain such as:

```
https://your-name.runasp.net
```

The free plan offers the domains `runasp.net` and `tryasp.net`.

The free plan includes:

- 1 website and a free subdomain
- 5 GB website storage
- 256 MB RAM
- .NET 10 support
- No credit card required
- EU datacenter

The site stays online while the account is active. You do not need to keep your
computer switched on.

## What is already prepared

The publish package is ready:

```
C:\Users\Administrator\ShoppingEra\ShoppingEra-publish.zip
```

It contains the published application, including `web.config`, static assets and
all DLLs. The app stores its SQLite database and Data Protection keys in the
`private` folder next to `wwwroot`, so logins survive application restarts.

## Step 1 — Create the free account

1. Open: https://www.monsterasp.net/#signup-form
2. Enter your email address.
3. Check your inbox for the activation code and complete registration.
4. Sign in to the control panel: https://admin.monsterasp.net

## Step 2 — Create the website

1. In the control panel, choose **Websites** → **Create website**.
2. Select the **Free** plan.
3. In **Website address**, type only the name part, for example:
   - `shoppingera-yourname`
   - `yourname-shop`
4. In the free-domain dropdown, choose **`runasp.net`** or **`tryasp.net`**.
   The name needs at least 3 characters and may contain only letters `a-z`,
   numbers `0-9` and dashes.
5. Choose the **EU** datacenter (free plan).
6. Create the website and wait until it is provisioned.

Your URL will be one of:

```
https://<your-name>.runasp.net
https://<your-name>.tryasp.net
```

## Step 3 — Select .NET 10

1. Open your website in the control panel.
2. Go to **Scripting**.
3. In the **ASP.NET Core** card, select **.NET 10** (or the latest .NET version).
4. Set the hosting model to **InProcess**.
5. Save.

## Step 4 — Upload the ZIP

1. In the control panel, open **Files** for your website.
2. Click **Upload file** and upload:
   ```
   C:\Users\Administrator\ShoppingEra\ShoppingEra-publish.zip
   ```
3. Wait for the upload to finish.
4. Click **Unzip** on the uploaded ZIP.
5. Select `/wwwroot` as the target folder.
6. Tick:
   - **Overwrite existing files in the target**
   - **Restart application pool before extracting**
7. Click **Unzip** and wait for the job to complete.

After extraction, `/wwwroot` must contain `ShoppingEra.Web.dll` and `web.config`
directly — not inside another folder.

## Step 5 — Open the site

Open:

```
https://<your-name>.runasp.net
```

(or `https://<your-name>.tryasp.net`, depending on the free domain you chose)

Login with the demo account:

```
Email:    demo@shoppingera.com
Password: Demo@123
```

## If you see HTTP 500

1. In the control panel, open **Logs** / **Application logs**.
2. Check that .NET 10 is selected under **Scripting**.
3. Check that `web.config` is directly inside `/wwwroot`.
4. Check that the `private` folder exists next to `/wwwroot`.
5. If the database cannot be created, create a `private` folder manually and
   restart the application pool.

## Alternative — FTP upload

If you prefer FTP:

1. Control panel → your website → **Deploy** → **FTP/SFTP**.
2. Copy the host, username and password.
3. Upload the **contents of** `C:\Users\Administrator\ShoppingEra\publish`
   into `/wwwroot` (do not upload the `publish` folder itself).
4. Restart the application pool from the control panel.

## Updating the site later

After changing the code:

```powershell
cd C:\Users\Administrator\ShoppingEra
dotnet publish src\ShoppingEra.Web -c Release -o publish
Compress-Archive -Path publish\* -DestinationPath ShoppingEra-publish.zip -Force
```

Then upload and unzip the new ZIP again, with both overwrite/restart options ticked.
The database in `/private` is not touched by deployments.
