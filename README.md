# MixPlay — פרויקט לדוגמה לכיתה י

אתר שירים שעומד בכל הדרישות של מסמך הדרישות של כיתה י: פרויקט Blazor אחד, MySQL, מחלקות עם Get ו-Set, ובלי lambda ובלי אופרטור טרנרי. כל הקוד מגיע מהשלבים של חלק א, וכל קובץ מתועד בהערות.

## איך מריצים
1. ב-MySQL Workbench: File ← Open SQL Script ← `mixplay_setup.sql` ← להריץ. הסקריפט יוצר את המסד `mixplay` עם נתוני דוגמה.
2. פותחים את `MixPlay.slnx` ב-Visual Studio 2026 (‎.NET 10).
3. אם הסיסמה של root אצלכם אינה 1234, משנים אותה במחרוזת החיבור בשלושת השירותים: `Models/UserService.cs`, `SongService.cs` ו-`CommentService.cs`.
4. מריצים (F5).

| משתמש | סיסמה | תפקיד |
|---|---|---|
| admin | admin123 | מנהל |
| noa | noa2026 | משתמש רגיל |
| dana | dana99 | משתמש רגיל |

## איזה קובץ שייך לאיזה שלב
| קבצים | שלב בחלק א |
|---|---|
| `Models/Song.cs`, `User.cs`: מחלקות עם Get ו-Set | 08 |
| `mixplay_setup.sql`: טבלאות, מפתחות זרים ו-UNIQUE | 03–04, 09 |
| `Models/*Service.cs`: כל ה-SQL, עם פרמטרים; `Program.cs`: AddScoped | 10 |
| `UserValidator`, `UserSession`, `Register`, `Login`, `Members`, ו-Hello/Logout ב-`MainLayout` | 11 |
| `AdminUsers`, `UserRow`, ו-ON DELETE CASCADE | 12 |
| `Home`, `Catalog`, `SongDetails`, `NavMenu`, `wwwroot/images` | 13 |
| `Comment`, `CommentService`, `CommentValidator`, והתגובות ב-`SongDetails` | הרחבה מהמסמך: מערכת תגובות. גם הדוגמה לשתי טבלאות מקושרות ול-JOIN |

## מה מעבר
- **F5 מנתק את המשתמש**, כמו בשלב 11. ההעשרה שפותרת את זה (ProtectedSessionStorage) נמצאת בקוד המאומת: `_כלים\מדריכי פרויקט\קוד מאומת\כיתה י\* - העשרה F5.*`, ובמצגת "11ב".
- **הסיסמאות נשמרות כמו שהן.** גיבוב סיסמאות נלמד בכיתה יב.
- **בכיתה יא** אותו פרויקט עובר לארבע שכבות. ראו את "מפת השדרוג" בחלק ב, שלב 01.

## מה נבדק (1.12.2026)
- `dotnet build`: 0 אזהרות, 0 שגיאות (net10, MySql.Data 26.10.0).
- הרצה מול MySQL 8.4 במסד בדיקה שנוצר מ-`mixplay_setup.sql`. בדפדפן נבדקו:
  - התפריט, ושכל התמונות נטענות.
  - חיפוש: cold מחזיר את Fix You ואת Yellow.
  - בדף שיר, משתמש לא מחובר לא יכול להגיב.
  - תגובה ריקה, ותגובה ארוכה מ-200 תווים, נחסמות עם הודעה. תגובה תקינה מופיעה ראשונה עם שם הכותב.
  - לייק עובד.
  - בהרשמה, אימייל לא תקין נחסם, והרשמה תקינה מכניסה את המשתמש.
  - מנהל רואה את Manage users. אחרי מחיקת dana נמחקו גם התגובות שלה (CASCADE), בלי קריסה.
  - אין שגיאות JavaScript, ואין חריגות בלוג של השרת.
