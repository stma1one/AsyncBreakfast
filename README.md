# AsyncBreakfast — סדרת async/await ב-C#

פרויקט הליווי לסדרת הסרטונים "async/await ב-#C" (מיקה, רועי ונועם מכינים ארוחת בוקר).
כל ענף (branch) הוא **נקודת הפתיחה של פרק** בסדרה: הקוד שמוצג בתחילת הפרק, שממנו כותבים יחד עם הסרטון.

| ענף | פרק | מה יש בקוד |
|---|---|---|
| `main` | פרק 1 — "שבע דקות עד הצלצול" | מחלקת Breakfast הסינכרונית: ביצוע סדרתי עם Thread.Sleep |
| `episode-2` | פרק 2 — "התחלנו, אבל איפה הטוסט?" | מחלקת Kitchen הסינכרונית עם MakeNoamBreakfast, Toast ו-Coffee — לפני ההמרה ל-async/await |
| `episode-3` | פרק 3 — "Task.WhenAll ו-WhenAny" | שלוש פעולות async כמעט זהות: MakeToast, MakeMilk, MakePastry |
| `episode-4` | פרק 4 — "נועם מוותר על המאפה" (ביטול שיתופי) | הקוד כפי שהסתיים בפרק 3: מחלקת Meal, המנות, ו-NoamBreakfast עם WhenAll |

הקוד בכל ענף שוחזר מהסרטונים הסופיים של הסדרה.

**הענף הזה (episode-4):** נקודת הפתיחה של פרק 4 — הקוד בדיוק כפי שהסתיים בפרק 3: מחלקת הבסיס Meal, המנות Toast/Milk/Pastry, ו-NoamBreakfast עם WhenAll. במהלך הפרק מוסיפים CancellationTokenSource ו-CancellationToken.

## הרצה

דרוש .NET 9 SDK. מתיקיית הפרויקט:

```
dotnet run
```

זמני ההכנה בקוד מדמים דקות-סיפור בשניות (דקה = שנייה), כמו בסרטונים.
