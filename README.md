# ADB Connect Manager 🔌

<div align="center">

![Windows](https://img.shields.io/badge/Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Android](https://img.shields.io/badge/Android-3DDC84?style=for-the-badge&logo=android&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-green?style=for-the-badge)

**תוכנת Windows מקצועית לניהול מכשירי אנדרואיד אלחוטית דרך ADB**

[תכונות](#-תכונות-עיקריות) • [התקנה](#-התקנה) • [שימוש](#-שימוש) • [טכנולוגיות](#-טכנולוגיות)

</div>

---

## 📖 תיאור

**ADB Connect Manager** היא תוכנה Stand-Alone לניהול מכשירי אנדרואיד באופן אלחוטי באמצעות Android Debug Bridge (ADB). התוכנה מאפשרת התקנה והסרה של אפליקציות, צפייה במידע על המכשיר, וניהול מכשירים מרובים - הכל דרך ממשק משתמש פשוט ואינטואיטיבי.

### 🎯 למה להשתמש ב-ADB Connect Manager?

- ✅ **ללא כבלים** - חיבור אלחוטי מלא דרך WiFi
- ✅ **ממשק פשוט** - ללא צורך בשורת פקודה
- ✅ **התקנה מהירה** - תמיכה בהתקנה מרובה של APK
- ✅ **הסרה קלה** - בחירה מרובה והסרה בקליק אחד
- ✅ **מידע מפורט** - סטטוס מכשיר, סוללה, אחסון ועוד
- ✅ **זכירת מכשירים** - שמירת IP של מכשירים אחרונים

---

## ✨ תכונות עיקריות

### 📱 ניהול חיבורים
- **חיבור אלחוטי** למכשירי אנדרואיד דרך WiFi
- **שמירת פרופילי חיבור** - זכירה אוטומטית של 10 כתובות IP אחרונות
- **תמיכה במכשירים מרובים** - בחירת מכשיר ספציפי מרשימה
- **סטטוס חיבור בזמן אמת** - אינדיקטור חזותי למצב החיבור

### 📦 ניהול אפליקציות
- **רשימת אפליקציות מפורטת** - שם, חבילה, גרסה, גודל
- **התקנת APK** - יחידה או מרובה
- **הסרה מרובה** - בחירת מספר אפליקציות והסרה בבת אחת
- **חיפוש וסינון** - מציאת אפליקציות בקלות
- **הצגת/הסתרת אפליקציות מערכת**

### 📊 מידע על המכשיר
- דגם ויצרן
- גרסת אנדרואיד ורמת API
- מצב סוללה וטעינה
- אחסון פנוי/תפוס
- זיכרון RAM

### 🎨 ממשק משתמש
- עיצוב נקי ופשוט
- תמיכה מלאה בעברית (RTL)
- הודעות הצלחה/שגיאה ברורות
- Progress bar למשימות ארוכות

---

## 🚀 התקנה

### דרישות מערכת

- **מערכת הפעלה:** Windows 10/11
- **.NET Runtime:** .NET 8.0 ([הורד כאן](https://dotnet.microsoft.com/download/dotnet/8.0))
- **מכשיר אנדרואיד** עם USB Debugging מופעל

### שלב 1: שכפול הפרויקט

```bash
git clone https://github.com/mentesh/adbconnect.git
cd adbconnect
```

### שלב 2: הורדת קבצי ADB

התוכנה זקוקה לקבצי Android Debug Bridge:

1. **הורד:** [SDK Platform-Tools for Windows](https://developer.android.com/studio/releases/platform-tools)
2. **חלץ** את הקובץ ZIP
3. **העתק** את 3 הקבצים הבאים:
   - `adb.exe`
   - `AdbWinApi.dll`
   - `AdbWinUsbApi.dll`
4. **הדבק** אותם ב: `ADBConnect/Assets/adb/`

### שלב 3: בניית הפרויקט

#### Visual Studio:
```bash
# פתח את ADBConnect.sln
# לחץ F5 או Ctrl+F5
```

#### שורת פקודה:
```bash
dotnet restore
dotnet build --configuration Release
dotnet run
```

הקובץ ההפעלה יהיה ב: `bin/Release/net8.0-windows/ADBConnect.exe`

---

## 📱 הכנת מכשיר אנדרואיד

### הפעלת Developer Mode

1. **הגדרות** → **אודות הטלפון**
2. לחץ **7 פעמים** על **"מספר גרסה"**
3. תראה הודעה: *"You are now a developer!"*

### הפעלת USB Debugging

1. **הגדרות** → **אפשרויות מפתח** (Developer Options)
2. הפעל **"USB Debugging"**

### חיבור ראשוני (חד-פעמי)

חבר את המכשיר ב-USB למחשב:

```bash
# בדוק שהמכשיר מחובר
adb devices

# אשר במכשיר את ההודעה "Allow USB debugging?"

# הפעל ADB over Network על פורט 5555
adb tcpip 5555

# עכשיו אפשר לנתק את ה-USB
```

### מציאת כתובת IP

**הגדרות** → **WiFi** → לחץ על הרשת המחוברת → רשום את ה-**IP Address**

---

## 💻 שימוש

### התחברות למכשיר

1. **הפעל** את `ADBConnect.exe`
2. **הזן** את כתובת ה-IP של המכשיר (לדוגמה: `192.168.1.100`)
3. **לחץ** "התחבר"
4. המתן להצגת רשימת האפליקציות

### התקנת אפליקציה

**התקנה יחידה:**
1. לחץ **"התקן APK"**
2. בחר קובץ APK
3. המתן להתקנה

**התקנה מרובה:**
1. לחץ **"התקן מרובה"**
2. בחר מספר קבצי APK (Ctrl + Click)
3. התוכנה תתקין בזה אחר זה

### הסרת אפליקציות

1. **סמן** אפליקציות (Checkbox)
2. לחץ **"הסר נבחרים"**
3. אשר את הפעולה

### חיפוש

הקלד בשדה החיפוש - הרשימה תסתנן בזמן אמת לפי שם או חבילה.

---

## 🏗️ מבנה הפרויקט

```
ADBConnect/
├── Models/              # מודלי נתונים
│   ├── AndroidApp.cs
│   ├── DeviceInfo.cs
│   ├── ConnectionProfile.cs
│   └── AppSettings.cs
│
├── ViewModels/          # לוגיקת UI (MVVM)
│   ├── BaseViewModel.cs
│   └── MainViewModel.cs
│
├── Views/               # ממשק משתמש (XAML)
│   └── MainWindow.xaml
│
├── Services/            # שירותי ליבה
│   ├── ADBService.cs           # תקשורת עם ADB
│   ├── ConfigService.cs        # שמירת הגדרות
│   ├── LogService.cs           # ניהול לוגים
│   └── NotificationService.cs  # הודעות למשתמש
│
├── Helpers/             # פונקציות עזר
│   ├── RelayCommand.cs
│   ├── DialogHelper.cs
│   └── ValidationHelper.cs
│
├── Converters/          # ממירי XAML
│
└── Assets/              # משאבים
    └── adb/            # קבצי ADB (לא כלולים ב-Git)
```

---

## 🔧 טכנולוגיות

- **Framework:** .NET 8.0
- **UI Platform:** WPF (Windows Presentation Foundation)
- **UI Framework:** Material Design In XAML
- **Architecture:** MVVM (Model-View-ViewModel)
- **Serialization:** Newtonsoft.Json
- **Android Communication:** Android Debug Bridge (ADB)

---

## 🐛 פתרון בעיות

### "ADB לא נמצא"
**פתרון:** העתק קבצי ADB לתיקייה `Assets/adb/` (ראה [שלב 2](#שלב-2-הורדת-קבצי-adb))

### "לא מצליח להתחבר"
**בדוק:**
- המחשב והמכשיר באותה רשת WiFi
- USB Debugging מופעל במכשיר
- כתובת ה-IP נכונה
- ביצעת חיבור ראשוני דרך USB

### "Device unauthorized"
**פתרון:** אשר את ההודעה במכשיר האנדרואיד (סמן "תמיד")

### "more than one device/emulator"
**פתרון:** יש מספר מכשירים מחוברים. נתק מכשירים מיותרים:
```bash
adb devices                    # רשימת מכשירים
adb disconnect <device_name>  # ניתוק מכשיר
```

### Firewall חוסם
**פתרון:** אפשר חריג ל-`ADBConnect.exe` ו-`adb.exe` ב-Windows Firewall

---

## 📝 לוגים

לוגים נשמרים אוטומטית ב:
```
Logs/ADBConnect_YYYY-MM-DD.log
```

הלוג כולל:
- כל הפעולות שבוצעו
- שגיאות והתראות  
- פקודות ADB שהורצו
- זמנים וסטטוס

---

## 🔮 תכונות עתידיות

- [ ] Dark/Light Theme Switcher
- [ ] חלון Settings מלא
- [ ] מנהל קבצים (File Manager)
- [ ] צילומי מסך (Screenshot)
- [ ] Logcat Viewer
- [ ] גיבוי ושחזור אפליקציות
- [ ] Analytics Dashboard
- [ ] Scripting support

---

## 🤝 תרומה

תרומות מתקבלות בברכה! אם ברצונך לתרום:

1. Fork את הפרויקט
2. צור branch לתכונה שלך (`git checkout -b feature/AmazingFeature`)
3. Commit את השינויים (`git commit -m 'Add some AmazingFeature'`)
4. Push ל-branch (`git push origin feature/AmazingFeature`)
5. פתח Pull Request

---

## 📄 רישיון

פרויקט זה מופץ תחת רישיון MIT. ראה קובץ `LICENSE` לפרטים נוספים.

---

## 👨‍💻 יוצר

**Mentech**
- GitHub: [@mentesh](https://github.com/mentesh)
- Repository: [adbconnect](https://github.com/mentesh/adbconnect)

---

## 🙏 תודות

- [Material Design In XAML](http://materialdesigninxaml.net/) - UI Framework
- [Android Debug Bridge](https://developer.android.com/studio/command-line/adb) - תקשורת עם Android

---

<div align="center">

**נוצר עם ❤️ בישראל**

**ADB Connect Manager** - ניהול מכשירי אנדרואיד בקלות ובמקצועיות!

[⬆ חזרה למעלה](#adb-connect-manager-)

</div>
