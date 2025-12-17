# 🚀 הוראות הפעלה מהירות - ADB Connect Manager

## צעד 1: בניית הפרויקט

### אופציה א': Visual Studio
1. פתח את `ADBConnect.csproj` ב-Visual Studio 2022
2. לחץ על `Build` → `Build Solution` (או F6)
3. הפרויקט ייבנה בתיקייה `bin/Debug/net6.0-windows/`

### אופציה ב': שורת פקודה
```bash
cd C:\Dev\ADBConnect
dotnet restore
dotnet build
```

## צעד 2: הורדת קבצי ADB

קבצי ADB **חובה** לפעולת התוכנה!

### הורדה:
1. גש ל: https://developer.android.com/studio/releases/platform-tools
2. הורד "SDK Platform-Tools for Windows" (ZIP)
3. חלץ את הקובץ
4. העתק 3 קבצים מתיקיית `platform-tools`:
   - `adb.exe`
   - `AdbWinApi.dll`
   - `AdbWinUsbApi.dll`

### העתקה:
הדבק את הקבצים ב:
```
C:\Dev\ADBConnect\Assets\adb\
```

## צעד 3: הכנת מכשיר אנדרואיד

### 3.1 הפעלת Developer Mode:
1. הגדרות → אודות הטלפון
2. לחץ 7 פעמים על "מספר גרסה"
3. הודעה תופיע: "You are now a developer!"

### 3.2 הפעלת USB Debugging:
1. הגדרות → אפשרויות מפתח (Developer Options)
2. הפעל "USB Debugging"
3. (אופציונלי) הפעל "Wireless debugging" או "ADB over network"

### 3.3 חיבור ראשוני דרך USB (חד-פעמי):
```bash
# חבר את המכשיר ב-USB
adb devices
# אשר במכשיר את ההודעה "Allow USB debugging?"

# הפעל ADB over Network על פורט 5555
adb tcpip 5555

# עכשיו אפשר לנתק את USB
```

### 3.4 מצא את כתובת ה-IP של המכשיר:
- **אופציה 1:** הגדרות → WiFi → לחץ על הרשת המחוברת → רשום את ה-IP
- **אופציה 2:** הרץ בטרמינל: `adb shell ip addr show wlan0`

## צעד 4: הרצת התוכנה

### מ-Visual Studio:
לחץ על `Start` (F5) או `Start Without Debugging` (Ctrl+F5)

### משורת פקודה:
```bash
cd bin/Debug/net6.0-windows
ADBConnect.exe
```

## צעד 5: חיבור למכשיר

1. **הזן את כתובת ה-IP** של המכשיר (לדוגמה: `192.168.1.100`)
2. **לחץ "התחבר"**
3. אם זו הפעם הראשונה, **אשר במכשיר** את ההודעה
4. המתן שהחיבור יושלם

✅ **הצלחה!** עכשיו תראה:
- מידע על המכשיר (דגם, אנדרואיד, סוללה, אחסון)
- רשימת אפליקציות מותקנות
- כפתורים להתקנה והסרה

## 🎯 שימוש מהיר

### התקנת APK:
1. לחץ "התקן APK"
2. בחר קובץ APK
3. המתן להתקנה

### הסרת אפליקציות:
1. סמן אפליקציות (checkbox)
2. לחץ "הסר נבחרים"
3. אשר

### חיפוש:
הקלד בשדה החיפוש למעלה - הרשימה תסתנן אוטומטית

## ⚠️ פתרון בעיות נפוצות

### "ADB לא נמצא"
→ העתק קבצי ADB לתיקייה `Assets/adb/` (ראה צעד 2)

### "לא מצליח להתחבר"
→ וודא ש:
  - המחשב והמכשיר באותה רשת WiFi
  - USB Debugging מופעל
  - ה-IP נכון
  - ביצעת חיבור ראשוני דרך USB

### "Device unauthorized"
→ אשר את ההודעה במכשיר האנדרואיד

### Firewall חוסם
→ אפשר חריג ל-`ADBConnect.exe` ו-`adb.exe` ב-Windows Firewall

## 📚 מסמכים נוספים

- **README.md** - תיעוד מלא
- **Assets/adb/README.txt** - הנחיות הורדת ADB

---

**מוכן לעבודה! 🎉**

