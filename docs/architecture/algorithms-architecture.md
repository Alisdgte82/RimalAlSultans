# Algorithms Architecture

## واجهة موحدة

كل خوارزمية حسابية تحتاج واجهة مستقلة أو delegate موثق، مثل:

- `IResourceProductionCalculator`
- `ICombatResolver`
- `IMovementCostCalculator`
- `IBuildCostCalculator`

لا يقبل منها أن يعرف شيئاً عن ASP.NET أو Unity أو PostgreSQL.

## قالب توثيق الخوارزمية

لكل خوارزمية تسجل:

1. Purpose.
2. Inputs.
3. Outputs.
4. Constants and parameters.
5. Formula.
6. Constraints.
7. Failure states.
8. Time/space complexity.
9. Dependencies.
10. Test cases.
11. Parameter source and version.
12. Replacement strategy.

## القرارات غير المحسومة

حتى توفر تصميم اللعبة الرسمي، لا نعتمد معادلات حساسة مثل إنتاج الموارد أو قوة المعارك أو حركة الجيوش. تُوضع المعاملات مؤقتاً في قائمة قرار منفصلة ولا تعتبر معياراً نهائياً.

## قابلية الاستبدال

يحق استبدال التنفيذ بتطبيق آخر لنفس الواجهة. الاختبارات تقيس العقد والنتائج الحدية، لا تفاصيل التنفيذ الداخلي.
