' One-click launcher for ShoppingEra.
' Starts the website in the background (no console window) and opens it in the browser.
Set sh = CreateObject("WScript.Shell")
sh.Run "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File ""C:\Users\Administrator\ShoppingEra\scripts\start-app.ps1""", 0, False
