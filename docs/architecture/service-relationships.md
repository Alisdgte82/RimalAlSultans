# Service Relationships

```mermaid
flowchart TD
    API[API Gateway] --> AUTH[Identity Service]
    API --> RES[Resource Economy]
    API --> HERO[Hero Service]
    API --> PREP[Battle Preparation]
    API --> EV[Event Management]
    API --> ADM[Admin Service]

    HERO --> RES
    HERO --> STAT[Stat Calculation Engine]
    HERO --> LEDGER[Ledger / DB]

    PREP --> ARM[Army Service]
    PREP --> HERO
    PREP --> DEF[Defense/Building Service]
    PREP --> RES
    PREP --> STAT

    PREP --> ENG[Battle Engine]
    ENG --> STAT
    ENG --> REP[Battle Report Service]
    ENG --> RES

    EV --> RES
    EV --> LEDGER

    ADM --> CONTENT[Content Registry]
    ADM --> AUDIT[Audit Log]

    LEDGER --> DB[(PostgreSQL)]
    RES --> LEDGER
    REP --> DB

    LEDGER --> BUS[Outbox/Event Bus]
    BUS --> NOTIFY[Notifications]
    BUS --> JOBS[Background Jobs]
    BUS --> CACHE[Redis Cache]

    JOBS --> RES
    JOBS --> EV
    JOBS --> HERO
```

## قواعد الاستدعاء

- لا تستدعي خدمة خدمة مستهلكة مباشرة دون عقد Application Interface.
- الموارد والإطارات تعتبر Application Services مع Transactions.
- Event bus للإشعارات والتفاعل والتأخير، وليس للاستبدال بالسلسلة التجارية.
- المعاملات الطويلة تستخدم outbox/saga بدلاً من dependence حلقية.

## أمثلة

### ترقية بطل

Hero → Resource → Stat Engine → Database → Outbox Event → Notification.

### هجوم

Preparation → Army/Hero/Defense/Resource snapshot → Battle Engine → Resource/Report/DB transaction → Outbox event.
