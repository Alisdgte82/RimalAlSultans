# تقصي تقني: انتقام السلاطين / Clash of Kings

حالة البحث: غير مكتمل تقنياً بسبب عدم توفر APK أو ملفات اللعبة الأصلية في مساحة العمل.

## التصنيف

- مثبت من مصدر مفحص فعلياً: ما يظهر في كود مستودع LLBC أو واجهة onemtBackgroundUI أو metadata GitHub.
- مرتبط احتمالياً: الإعلان عن ONEMT في صفحة LLBC أو وجود واجهة ONEMT UI.
- غير مثبت: أن تكون LLBC أو onemtBackgroundUI ضمن خادم أو عميل أي إصدار فعلي من اللعبة.

## LLBC

الرابط: https://github.com/lailongwei/llbc

ترخيص: MIT في LICENSE وmetadata المستودع.

الارتباط: صفحة README تسمي ONEMT ضمن قوائم الشركات والحالات التجارية وتذكر game titles منها ONEMT؛ لا يوجد دليل داخل المستودع يربط فرعاً عاماً أو فئة معينة بإصدار انتقام السلاطين أو بالحزمة.

الملفات المفحوصة:

- README.md
- LICENSE
- llbc/include/llbc/core/timer/Timer.h
- llbc/include/llbc/core/timer/TimerScheduler.h
- llbc/include/llbc/core/thread/Task.h
- llbc/include/llbc/comm/Service.h
- llbc/include/llbc/comm/Component.h
- llbc/include/llbc/comm/Packet.h
- llbc/include/llbc/comm/Session.h
- llbc/include/llbc/core/event/EventMgr.h

الفئات والدوال المثبتة:

- LLBC_Timer وLLBC_TimerScheduler وSchedule وUpdate وCancelAll وOnTimeout وOnCancel.
- LLBC_Task وActivate وSvc وCleanup وPush وTimedPop.
- LLBC_Service وCreate وStart وStop وPush وSend وGetComponent وAddComponent حسب رؤوس الخدمة.
- LLBC_Component وLLBC_ComponentMethods وComponent events.
- LLBC_Packet وLLBC_Session لإطار الحزم والجلسات.
- LLBC_EventMgr وLLBC_EventFirer لأحداث داخل العملية أو الإطار.

ما يفعله فعلياً:

- يوفر networking C++ متعدد المنصات، خدمات ومكونات، حزم وجلسات، مؤقتات thread-safe تقريباً حسب التنفيذ، thread/task queues وأحداث داخل الإطار.

ما لا يفعله:

- لا يقدم اقتصاد لعبة أو نظام فعالية أو سلة مكافآت أو حساب معركة أو قاعدة بيانات لاعب أو heroes أو admin panel.
- لا يقدم قواعد لمنع تكرار المكافآت أو server-authority أو battle replay.
- لا يقدم مكونات مصادق عليها لPostgreSQL أو Redis كجزء أساسى؛ الارتباط يجب أن يجرى ضمن الكود التطبيقي.

الحكم:

- الارتباط بـONEMT: احتمال تجاري ظاهر في README، وليس دليل تنفيذ للعبة.
- الارتباط بانتهاك انتقام السلاطين: غير مثبت.
- الاستفادة لرمـال السلاطين: يمكن اعتماد مفاهيم service/component فقط عند اختيار خادم C++؛ لا نوصي بإضافته كشرط لوجوده في المنتج الحالي.

## onemtBackgroundUI

الرابط: https://github.com/nocoolyoyo/onemtBackgroundUI

الوصف المثبت: package.json وREADME يقولان إن المستودع UI framework للموظفين الخلفيين، وليس backend.

الملفات المفحوصة:

- package.json
- README.md
- src/WebRoot/WEB-INF/jsp/CM/circleActivityEdit.jsp
- src/WebRoot/static/page/CM/circleActivityEdit.js

الحقول والدوال المثبتة:

- page.CONST.GET_DETAIL = admin/activity/find_activity_detail.shtml.
- page.CONST.INSERT_ARTICLE = activity/insert_activity.shtml.
- startTime وendTime في JSP وJS.
- moment(...).format('YYYY-MM-DD HH:mm:ss') وX أو Unix timestamp.
- POST يرسل title وcircle_ids وstart_time وend_time وplace وcontent وguest وsummary وrelated.

الحكم:

- المستودع يثبت واجهة تحرير أنشطة في نظام محتوى إداري؛ لا يثبت أنها واجهة فعالية داخل اللعبة.
- لا توجد في المستودع قاعدة بيانات أو خادم تنفيذ أو محرك فعالية أو عقد API خادم حقيقي مفتوح المصدر.
- لا نثبت أن كلاسي الإدارة تم استخدامهما في إصدار اللعب الحالي.

## المستودعات الإضافية

لا توجد في البيئة ملفات APK أو حزم تطبيق أو مستودع ONEMT رسمي معروف من GitHub الموثق يمكن الربط به باللعبة الحالية.

البحث العام أعاد مستودع onemtBackgroundUI فقط للكلمة onemtBackgroundUI وأظهر zero نتيجة لكلمات Clash of Kings وONEMT. لذلك لا يوجد مصدر إضافي مثبت هنا لمستودعات مرتبطة فعلياً باللعبة.

لم يتم إدخال BlastScale أو GeekServer أو أي مستودع آخر غير مثبت.

## الأنظمة التي لا يُمكن إثباتها الآن

- محرك الفعاليات الفعلي.
- جدولة أعمال الخادم.
- قاعدة بيانات اللاعبين.
- idempotency ومكافآت المعارك.
- battle engine والحماية من التلاعب.
- heroes وتماثيل خصائصهم.
- ranking ومكافآت التصنيف.
- محتوى إعدادات خادم اللعبة.

لا يثبت وجود أي من هذه الأنظمة واجهة onemtBackgroundUI أو LLBC.

## الاستفادة العملية في رمال السلاطين

هذا القسم لا يفترض أن النسخة الأصلية استخدمت المصدر؛ بل يصف قيمته كمصدر مفهوم وتقني مفيد فقط.

1. اعتماد نمط Services/Components من LLBC كفكرة تنظيمية، مع تنفيذها في ASP.NET وبشكل native للخادم بدل دمج مكتبة C++ غير متوافقة مع البناء الحالي.
2. اعتماد نمط Timer/Task وTimedPop كمرجع لتصميم مهام خلفية قابلة لإعادة التشغيل، وليست كترخيص لاستخدام LLBC مباشرة.
3. اعتماد فصل واجهة النشاط الإدارية عن محرك الفعاليات؛ تنفذ الإدارية في React أو Blazor مستقبلاً، وليس باستهلاك واجهة JSP أو نسخ الشفرة.
4. اعتماد حقول إدارة البداية والنهاية والمراحل كمفاهيم محتوى فقط، مع قواعد خادم موحدة وtimestamps ذات zone-aware، وليس نسخ حقول أو API من النموذج الإداري.
5. اختبار أي مكتبة مستوردة Unit/Integration/License; لا تقبل مكتبة لمجرد تشابه اسمها الوظيفي.

## قرار الاستعمال الحالي

- LLBC: مرجع معماري فقط؛ لا dependency مباشرة في ASP.NET حاليًا.
- onemtBackgroundUI: مرجع مفاهيمي لواجهة الإدارة؛ لا ننسخ واجهة أو شيفرة، ونبني واجهة أصلية منفصلة في المستقبل.
- لا يدخل BlastScale أو GeekServer أو مشاريع غير مثبتة في قرار الاستخدام.
