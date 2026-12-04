# Architecture Design

## الهدف

تصميم قابل للتوسع لفصل العميل والخادم والمحتوى وقواعد العمل والبنية التحتية.

## حدود النظام

- **Core**: عقود مشتركة، نتائج العمليات، أخطاء موحدة، معرفات ثابتة.
- **Modules**: وحدات وظائف مثل اللاعبين والموارد والجيوش والتحالفات.
- **Algorithms**: خوارزميات حسابية نقية بلا EF أو Unity أو HTTP.
- **Data**: مخطط بيانات ومخزن تعريفات JSON أو أخرى مع تحقق مخطط.
- **Configuration**: إعدادات تشغيل وإصدارات قواعد وإعدادات بيئة.
- **Interfaces**: واجهات الخدمات والمستودعات ومنتجي الأحداث.
- **Infrastructure**: PostgreSQL وRedis والاتصال والمهام الخلفية.
- **Network**: REST وWebSocket وترجمات رسائل API.
- **Database**: EF migrations وقيود وفهارس.
- **Tests**: وحدة وتكامل وملفات ومقارنة.
- **Tools**: تحقق البيانات، توليد التقارير، نقل المحتوى.

## قواعد الاعتماد

- لا يعتمد Core على Unity أو ASP.NET أو قاعدة بيانات.
- تعتمد Modules على Core وInterfaces فقط.
- تعتمد Algorithms على Core ولا تعتمد على تخزين أو عرض.
- تعتمد Infrastructure على Interfaces ولا تستدعي Modules مباشرة.
- تعتمد Network على DTO وModule contracts، ولا تحتوي قاعدة عمل حساسة.
- يعتمد Unity Client على Network/contracts والأصول، ولا يعرف تفاصيل PostgreSQL.

## تدفق طلب موحد

```mermaid
flowchart LR
    C[Unity Client] --> N[Network Adapter]
    N --> M[Application Module]
    M --> B[Business Rules]
    B --> A[Algorithm Interface]
    M --> R[Repository Interface]
    R --> I[Infrastructure Repository]
    I --> D[(PostgreSQL)]
    M --> E[Event Bus]
    E --> H[Delayed / Audit / Cache Handlers]
```

## حدود الثقة

كل نتيجة مالية أو عسكرية أو ربحية يُحسبها الخادم. لا تعتبر بيانات العميل حاسماً للأرصدة أو المعارك.
