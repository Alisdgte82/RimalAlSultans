# Heroes and Stat Calculation

## ملكية البطل

Hero Service يملك ربط اللاعب والبطل والمستوى والخبرة والنجوم والمعدات والمهارات والتغييرات الدائمة المؤقتة.

## ترقية البطل

```mermaid
sequenceDiagram
    participant C as Client
    participant H as Hero Service
    participant R as Resource Service
    participant S as Stat Engine
    participant DB as PostgreSQL
    participant E as Event Bus

    C->>H: Upgrade intent + operationId
    H->>R: Validate and lock cost
    R->>DB: Atomic resource deduction
    H->>S: Calculate new stat snapshot
    S-->>H: Final stats + sources
    H->>DB: Commit hero level + audit
    DB-->>E: HeroUpgraded
    E-->>C: Updated hero snapshot
```

إذا فشلت خطوة ترقية بعد خصم، تستخدم transaction واحدة بين cost وhero أو compensation معرف موثقاً. لا يسمح بإطلاق نافذة خصم منفصلة.

## نموذج الخصائص

مفتاح stat مثل `attack`, `defense`, `health` يتبع content registry. لا يعتمد الاسم العربي كمفتاح.

## ترتيب التأثيرات

1. Base.
2. Permanent character/level gains.
3. Skills by priority.
4. Equipment.
5. Research.
6. Temporary buffs/debuffs.
7. Min/max clamp.

كل مكون تأثير يحمل:

- مصدره.
- نوعه ثابت/نسبة/صيغة.
- قيمته.
- الأولوية.
- stacking policy.
- بدء وانتهاء.
- رابط المعادلته وإصدارها.

## التوافق المستقبلي

تُحفظ snapshots من الخصائص والـalgorithm version مع البطل. تغيير معادلة جديدة لا يعيد تعريف الخصائص القديمة إلا عند migration/export معلن. لا تحذف بيانات تأثير قديمة.
