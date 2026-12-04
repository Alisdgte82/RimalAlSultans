# Background Jobs and Recovery

## نموذج المهمة

كل مهمة تحفظ:

- jobId
- jobType
- aggregateId
- scheduledForUtc
- lastStartedAtUtc
- attempts
- status
- payloadVersion
- idempotencyKey
- leaseOwner
- leaseUntilUtc
- resultKey

## المهام الأساسية

- اكتمال البناء.
- اكتمال التدريب والأبحاث.
- إنتاج الموارد.
- انتهاء تأثيرات مؤقتة.
- افتتاح وإغلاق الفعاليات.
- إعادة مهام يومية وأسبوعية.
- توزيع مكافآت مؤجلة.

## التعافي

عند تعطل الخادم، المهمة ذات Lease منتهية تعاد صياغتها ولا يُنفذ المحتوى مرتين. العمليات الحساسة تستخدم operationId أو ledger unique key، ويجب أن تكون الإنتاجية قابلة لإعادة التشغيل.

## انقطاع الاتصال

العميل يحفظ نية الطلب بمفتاح operationId، ويحاول query النتيجة عند إعادة الاتصال. الخادم يرجع حالة واحدة أو النتيجة النهائية. لا يسمح بإعادة خصم أو مكافأة جديدة.

## استعادة المعاملات

- commit/rollback للـdatabase.
- outbox للـevents.
- jobs قابلة للإعادة.
- recovery reconciliation مقارنة snapshots والـledger عند startup.
