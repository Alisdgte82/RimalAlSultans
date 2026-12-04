# Battle Preparation and Resolution

## Phase 1: Preparation

Battle Preparation ينفذ:

- ملكية وإمكانات الجيش.
- صلاحية الأبطال.
- التشكيلة والأعداد.
- دفاعات الهدف وشروط الهجوم.
- snapshot من الوحدات والأبطال والأبحاث والمباني.
- Battle seed وalgorithm version.

## Phase 2: Committed Attack

الخادم يحجز أو ينشئ معاملة الهجوم ويصدر معرف ثابت `battleId`. لا تستخدم التغييرات اللاحقة في تشكيل المستخدم لتغيير النتيجة المعتمدة؛ يجب إنشاء snapshot أو رفض الهجوم.

## Phase 3: Resolution

Battle Engine يقبل مدخلات قابلة للتسلسل فقط ويعيد:

- النتيجة.
- خسائر الطرفين.
- الغنائم والخبرة.
- مراحل المعركة.
- seed والـalgorithm version.
- تفاصيل مصادر الخصائص.

## المرحلة 4: Resource/report apply

معالجة الغنائم، خصم/إضافة الموارد، حفظ تقرير وoutbox events تتم في transaction واحدة أو عبر saga معرف بمراحل قابلة للاستئناف.

## معادلات القتال

لا تعتمد أي معادلة نهائية قبل مراجعة وثائق تصميم الأرقام. المعاملات تأتي من content registry بإصدارات. المهارات والتأثيرات تخضع للـStat Engine.

## إعادة الاختبار

إعطاء نفس snapshot وseed وalgorithm version يجب أن ينتج نفس result hash عند تنفيذ deterministic engine.
