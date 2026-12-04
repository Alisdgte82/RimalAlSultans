# Resource Economy Flow

## عقد العملية

كل تغيير مورد يحتوي:

- `operationId`
- `playerId`
- `resourceId`
- `beforeBalance`
- `delta`
- `afterBalance`
- `reasonCode`
- `sourceEntityId`
- `correlationId`
- `occurredAtUtc`

## تدفق المعاملة

```mermaid
sequenceDiagram
    participant C as Client
    participant API as API/Idempotency
    participant R as Resource Service
    participant DB as PostgreSQL
    participant E as Event Bus

    C->>API: Mutation intent + operationId
    API->>DB: Begin transaction / find operationId
    API->>R: Validate server-side rules
    R->>DB: Lock balance / apply delta / append ledger
    DB-->>R: Commit result
    R-->>E: ResourcesChanged event
    R-->>C: Confirmed balance
```

## إنتاج الوقت الحقيقي

لا ينمو الرصيد فقط عند فتح التطبيق. خدمة الإنتاج تحسب الفاصل منذ آخر application of production، وتطبق حد السعة والتعديلات المؤثرة على الخادم عند طلب الفعل أو تشغيل مهمة مجدولة.

## الذرية

- خصم تكلفة البطل أو البناء في المعاملة نفسها.
- استخدام row locks أو optimistic concurrency عند حاجة السلسلة.
- لا تنشر الأحداث قبل commit ناجح؛ يلزم outbox أو مكافئ موثوق.
- فشل أي شرط يعيد المعاملة دون تعديل أرصدة أو إنشاء ledger جزئي.

## الحدود

السعة والقيمة الدنيا القصوى والروابط بالوحدات المعرفة في content registry. لا توضع أرقام حساسة عشوائية داخل interfaces أو واجهات.
