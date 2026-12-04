# تحليل مرجعي لحزمة انتقام السلاطين

هذا ملف مرجعي للإطلاع فقط، وليس أساس اعتماد أو نسخ أصول أو أكواد رمال السلاطين.

## المصدر

- مستودع المرجع: https://gitlab.com/moongames-group/rimalalsalatin.git
- Commit: 97547579b42fc400792344a4c91051c50a4ecec3
- مجلد عرض خارجي: /tmp/rimalalsalatin-reference
- الملف المرجعي: حزمه_تطبيق_اللعبه_apk_وليس_الملفات_التابعه_لها.zip
- الحجم: 33,739,483 bytes
- SHA256: 5279d7de7193fe654329ed0590ca6b82ad9465b3a94182d59913fffc5307cb2c

## ما فحصه فعلياً

- تحقق أن الملف ZIP صالح و3077 entry.
- اكتشاف AndroidManifest.xml وresources.arsc وclasses.dex 1 إلى 5.
- اكتشاف assets/bin/Data/Unity الملفات الأصلية للمحرر.
- اكتشاف build fingerprint Unity 2022.3.62f2؛ IL2CPP؛ Release.
- اكتشاف XLua، Spine، Addressables، Google Play Asset Delivery، CRIWare، ONEMT SDK، Firebase وAdjust مؤشرات نصية.
- اكتشاف مكتبات Flutter community/theme داخل الحزمة.
- اكتشاف boot config للـAndroid fullscreen وgc slice.

## مثبت تقنياً

- المحرك: Unity.
- الإصدار البادئ: 2022.3.62f2.
- Scripting backend: IL2CPP.
- Build type: Release.
- يحتوي على XLua runtime وSpine وAddressables وONEMT SDK assemblies وGoogle Play Asset Delivery وFirebase/Adjust indicators.

## غير مثبت

- لم نثبت package name النهائي من parser الحالي للـbinary manifest.
- لم نثبت بنية الخادم أو قاعدة البيانات الحقيقية.
- لم نثبت معادلات القتال أو أرقام الموارد الأصلية.
- لم نستخرج أو ننسخ Unity assets أو الصور أو الشيفرة أو العلامات التجارية.
- لم ننفذ APK أو نثبت سلوك الشبكة الحي من العبث بعد ملف Manifest.

## القرار لمشروع رمال السلاطين

نستخدم Unity كعميل Android بثقة فنية أعلى من Cocos القديم، حسب إثبات المحرك الفعلي.
لا نستخدم إصدار Unity الأصلي أو أصوله أو assemblies المحمية.
لا نعتبر ONEMT SDK أو Flutter أو الإضافات الأصلية اختياراً إلزامياً؛ نختبر البدائل وفق التراخيص والأداء.
نجعل الخادم ASP.NET مستقلًا، ونبني على Addressables وCI وAAB ولكن بأصول وتراكيب أصلية.
