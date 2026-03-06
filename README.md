# 🚀 GitHub Portfolio API - Smart & Resilient

![.NET 8](https://img.shields.io/badge/.NET-8.0-512bd4?style=for-the-badge&logo=dotnet)
![GitHub](https://img.shields.io/badge/GitHub-API-181717?style=for-the-badge&logo=github)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

מערכת Web API מתקדמת המציגה פורטפוליו פרויקטים מ-GitHub בזמן אמת. הפרויקט שואף לביצועים מקסימליים ועמידות גבוהה בעזרת לוגיקה חכמה.

---

## 🌟 למה הפרויקט הזה מיוחד?

בניגוד למימושים סטנדרטיים, בניתי שכבת **Smart Caching** המבוססת על תבנית העיצוב **Decorator**.

### 🧠 לוגיקת זיכרון חכמה (Smart Caching)
האפליקציה לא רק "זוכרת" נתונים, היא יודעת **מתי** לרענן אותם:
* **בדיקת פעילות:** לפני שליפת נתונים "כבדה", המערכת מבצעת בדיקה מהירה של זמן הפעילות האחרון ב-GitHub.
* **חיסכון במשאבים:** אם לא בוצע שינוי ב-GitHub, המערכת מחזירה נתונים מהזיכרון (Cache) באופן מיידי.

### 🛡️ מנגנון עמידות (Failover Protection)
הקוד תוכנן לעבוד גם כשהרשת "מגמגמת":
* **חריגה ממכסה (Rate Limit):** במקרה של חריגה ממכסת הפניות ל-GitHub, המערכת תציג נתונים מהזיכרון במקום הודעת שגיאה.
* **חוסן:** טיפול בשגיאות רשת (Try-Catch) מבטיח חוויית משתמש רציפה.



---

## 🛠️ ארכיטקטורה וטכנולוגיות

| טכנולוגיה | שימוש בפרויקט |
| :--- | :--- |
| **.NET 8** | תשתית ה-API המודרנית |
| **Octokit** | תקשורת חכמה מול ה-API של GitHub |
| **IMemoryCache** | ניהול זיכרון מטמון מבוזר |
| **Decorator Pattern** | הפרדת לוגיקת ה-Cache מהלוגיקה העסקית |

---

## 🚀 איך מריצים אצלכם?

1. **הגדרות:** עדכנו את קובץ ה-`appsettings.json`:
   ```json
   "GitHub": {
     "UserName": "YourUsername",
     "Token": "Your_Personal_Access_Token"
   }
הפעלה:

Bash
dotnet run
בדיקה:
פתחו את הדפדפן בכתובת: http://localhost:5270/swagger
