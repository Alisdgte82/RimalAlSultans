# Administration and Audit

## خدمات الإدارة المستقبلة

- المحتوى والموارد والتسعير.
- الأبطال والمهارات والمعدات.
- المباني والوحدات والأبحاث.
- الفعاليات والمكافآت.
- مراقبة Worlds وServers.
- مراجعة المعارك والمراجعات والحسابات.
- إدارة الإصدارات والإعدادات.

## صلاحيات الإدارة

لا يعتمد التعديل على tenant أو role من العميل. الخادم يستخدم RBAC ومميزات منفصلة، ويطبق least privilege.

## تدقيق التغييرات

كل إجراء إداري سجل:

- admin identity.
- role.
- action.
- before snapshot.
- after snapshot.
- timestamp.
- reason.
- approvalId عند الحاجة.
- operationId.

## النشر الحساس

قيمة حساسة تتطلب:

- draft.
- validation.
- review.
- approval.
- staged publish.
- rollback.
- audit record.

لا تقبل الواجهة قيمة غير مصرح بها حتى لو أرسلت مباشرة عبر API.
