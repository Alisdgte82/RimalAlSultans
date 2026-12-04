# Module Dependency Map

## التبعيات المباشرة المسموحة

| المصدر | الاعتماد المسموح به |
|---|---|
| Player | Core Contracts، Resource interface، Account repository |
| Resource | Core Contracts، IResourceAlgorithm، IResourceRepository |
| Building | Core Contracts، Resource module interface، Content registry |
| Army | Core Contracts، Combat interface، Resource interface |
| Alliance | Core Contracts، Player interface، Chat interface |
| Chat | Core Contracts، Player identity، Event bus |
| World | Core Contracts، Map data، World repository |
| Battle | Server authority، Army interface، Combat algorithm |
| Store | Product registry، Ledger، Purchase provider |

## التبعيات الممنوعة

- لا يستدعي Building EF DbContext مباشرة.
- لا يستدعي Army نظام Store مباشرة.
- لا يستدعي Client الخوارزمية الحساسة ويستخدم نتيجتها كحقيقة نهائية.
- لا يعتمد محتوى جديد على أسماء عربية أو أسماء واجهة كمفاتيح.

## دورة التسجيل

```mermaid
flowchart TD
    C[Content Registry] --> V[Schema Validator]
    V -->|نجح| L[Data Loader]
    V -->|فشل| X[Content Validation Report]
    L --> Cache[Versioned Cache]
    Cache --> M[Module Factories]
    M --> R[Runtime Components]
```

أي مكون جديد يجب أن يسجل عقده ونسخته وتعريفاته دون تعديل مدير المكونات المركزي.
