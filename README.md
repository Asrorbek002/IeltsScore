# **IELTS Score Calculator 🎯**
![Gif](https://github.com/user-attachments/assets/35b2fbbc-84c0-4191-854b-c6cfd7ad4027)

---

---
**✨ Xususiyatlari**
---
✅ To'liq ball hisoblash - 4 ta komponent asosida

✅ Daraja aniqlash - IELTS balliga ko'ra ingliz tili darajasi

✅ Foydalanuvchi dostupi - rangli interfeys va validatsiya

✅ Kengaytirilishi mumkin - modul arxitekturasi

#🛠 Texnologiyalar
.NET 9.0 - Asosiy framework

C#  - Dasturlash tili

---

# 🎮 Foydalanish
Dasturni ishga tushirgandan so'ng, har bir bo'lim uchun ballarni kiriting:

text
=== IELTS SCORE CALCULATOR ===

* Listening score (0–9): 7.5
* Reading score (0–9): 8.0
* Writing score (0–9): 7.0
* Speaking score (0–9): 7.5


Ielst natijasi : 7.5
Daraja         : Very Good
--

# ⚙️ Ball kiritish qoidalari
Har bir bo'lim uchun 0 dan 9 gacha bo'lgan ball

O'nli kasrlar qabul qilinadi (masalan: 6.5, 7.0, 8.5)

---

# 💻 Kod namunalari
``` Asosiy model
csharp
public class IeltsResult
{
public double Listening { get; set; }
public double Reading { get; set; }
public double Writing { get; set; }
public double Speaking { get; set; }
}
Hisoblash servisi
csharp
public class IeltsCalculator
{
    public double CalculateFinalBand(IeltsResult result)
    {
        double average = (result.Listening + result.Reading + 
                         result.Writing + result.Speaking) / 4;
        return Math.Round(average * 2, MidpointRounding.AwayFromZero) / 2;
    }
    
    public string GetLevel(double bandScore) { ... }
}
```

# 👨‍💻 Muallif
- Ism: Asrorbek
- 📧 Email: asrorbekabdurashidov5@gmail.com
- 🐙 GitHub: Asrorbek002
