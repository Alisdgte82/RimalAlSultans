# Event Architecture

## نموذج الحدث

كل حدث يحتوي على:

- `eventId`: معرف UUID فريد.
- `eventType`: معرف ثابت.
- `aggregateId`: كيان المصدر.
- `occurredAtUtc`.
- `schemaVersion`.
- `causationId` اختياري.
- `correlationId` اختياري.
- `payload` محدود ويعتمد على مخطط محدد.

## حالات الإصدارات

- `PlayerCreated`.
- `ResourcesChanged`.
- `BuildingStarted`.
- `BuildingCompleted`.
- `UnitTrained`.
- `BattleResolved`.
- `AllianceJoined`.

الأنظمة التي تصدر وتستقبل فعلياً تُقرر عند تنفيذ كل وحدة. القائمة ليست تنفيذاً ولا تتطلب تحقيقها فوراً.

## قواعد معالجة الأحداث

- لا يستدعي المستقبل نظام المصدر مباشرة.
- تُعالج بالترتيب فقط عند ضرورة تجارية موثقة.
- يُمنع تكرار الحدث بنفس `eventId`.
- failures تسجل وتحول إلى retry queue بعرض خلفي.
- الأحداث المؤجلة محفوظة ولها وقت صلاحية.
- لا يستخدم payload بيانات عميل غير موثوقة لنتيجة حساسة.
