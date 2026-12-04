# Event Lifecycle

## تعريف الحدث

كل فعالية لها:

- معرف ثابت.
- schema/content version.
- نطاق زمني وخادم وzone.
- eligibility rules.
- participation rules.
- stages/goals.
- scoring rules.
- reward rules.
- claim limits.
- reset policy.
- archive policy.

## دورة الحياة

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> Scheduled
    Scheduled --> Open
    Open --> Settling
    Settling --> Closed
    Closed --> Archived
    Closed --> [*]
    Archived --> [*]
```

## تنفيذ الفعالية

الخادم يستخدم وقت الخادم فقط لفتح وإغلاق الفعاليات. المشاركة والتحقق والنتائج والمكافآت تمر عبر خدمات منفصلة. لا يستطيع العميل تغيير نقاطه أو أن يطالب بمكافأة منتهية الصلاحية.

## منع التكرار

`(eventId, playerId, rewardRuleId, claimKey)` key فريد يمنع claim المكرر. عملية claim لها operationId، ونتيجة مضمونة للعودة عند إعادة المحاولة.

## الأرشفة

عند الإغلاق، تصبح لقطة التصنيف والنتائج غير قابلة للتعديل، وتحفظ السجلات والحسابات المرتبطة، ويُلغي قبول أفعال جديدة.
