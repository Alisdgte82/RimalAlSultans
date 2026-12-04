# Server Authority

## قاعدة الثقة

الخادم يملك الأرصدة والنتائج والحالة الحساسة النهائية. العميل يرسل نية أو طلباً، ولا يرسل حالة نهائية مزعومة.

## ملكية البيانات

| النظام | مالك البيانات | المراجع للحقيقة |
|---|---|---|
| Player | Identity service | PostgreSQL |
| Resources | Resource Economy | PostgreSQL transactions + ledger |
| Hero | Hero service | PostgreSQL snapshots + definitions registry |
| Battle | Battle engine | immutable battle snapshot + report |
| Events | Event management | PostgreSQL + content registry |
| Buildings | Building service | PostgreSQL queue + definitions |
| Army | Army service | PostgreSQL + training queue |
| Store | Purchase service | Payment/provider ledger + server catalog |

## مسؤوليات العميل

- عرض حالة مؤكدة من الخادم.
- جمع النوايا والمدخلات.
- توقعات بصرية مؤقتة يمكن إلغاؤها.
- التحقق المحلي للواجهة فقط، لا للثقة.
- إعادة إرسال طلب مدعوم بمعرف idempotency عند الانقطاع.

## مسؤوليات الخادم

- التحقق من الهوية والصلاحية والإصدار.
- استخدام الوقت الخادمي وعدم قبول وقت العميل النهائي.
- تنفيذ القيود والمعاملات.
- حفظ Ledger وAudit.
- إعادة حالة نهائية واحدة للعميل.

## منع التكرار

كل أمر حسّاس يحمل `operationId`. الخادم يبحث عنه قبل التنفيذ ويرجع النتيجة الأصلية للنفسية، وينشئ سجلاً جديداً عند operationId فريد فقط.
