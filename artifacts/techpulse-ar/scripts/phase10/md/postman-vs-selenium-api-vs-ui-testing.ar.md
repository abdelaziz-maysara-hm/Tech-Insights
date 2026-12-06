البحث عن «Postman مقابل Selenium» شائع، لكن الأداتين لا تتنافسان أصلاً. Postman يرسل طلبات إلى واجهات API ويتحقق من الردود، وSelenium يتحكم في متصفح حقيقي كما يفعل المستخدم. السؤال المفيد ليس «أيهما أفضل؟» بل «أي طبقة من التطبيق تختبرها كل أداة، وكيف نجمعهما في خط اختبار واحد؟».

## Postman: اختبار طبقة الواجهة البرمجية

يعمل Postman على مستوى HTTP. تبني الطلب (الطريقة والرابط والترويسات والمحتوى)، ثم تكتب اختبارات بلغة JavaScript على رمز الحالة والترويسات وزمن الاستجابة ومحتوى JSON. لا يوجد متصفح، لذلك الاختبارات سريعة ومستقرة. ويمكن تشغيل المجموعات من سطر الأوامر عبر Newman أو Postman CLI لإدخالها في CI.

```javascript
pm.test("returns the created device", () => {
  pm.response.to.have.status(201);
  pm.expect(pm.response.json().name).to.eql("switch-01");
});
```

## Selenium: اختبار ما يراه المستخدم

يعمل Selenium على مستوى الواجهة. واجهة WebDriver، وهي معيار من W3C، تتحكم في Chrome وFirefox وEdge وSafari: تفتح الصفحة وتضغط وتكتب وتنتظر ظهور العناصر. تكشف مشاكل لا يراها اختبار API، مثل زر لا يعمل أو خطأ JavaScript أو نموذج لا يُرسل. ومنذ الإصدار 4.6 يقوم Selenium Manager بتنزيل برنامج تشغيل المتصفح المناسب تلقائياً، وSelenium Grid يشغّل الاختبارات بالتوازي على متصفحات وأجهزة متعددة.

```python
from selenium import webdriver
from selenium.webdriver.common.by import By

driver = webdriver.Chrome()
driver.get("https://app.example.com/login")
driver.find_element(By.ID, "username").send_keys("demo")
driver.find_element(By.CSS_SELECTOR, "button[type=submit]").click()
assert "Dashboard" in driver.title
driver.quit()
```

## الفرق في نقاط

- **الطبقة:** Postman للواجهة البرمجية، وSelenium لواجهة المتصفح.
- **السرعة:** اختبار API يستغرق أجزاء من الثانية، واختبار الواجهة ثوانٍ.
- **الاستقرار:** اختبارات الواجهة أكثر عرضة للتذبذب بسبب التوقيت والعرض ومحددات العناصر.
- **اللغة:** Postman يستخدم JavaScript، وSelenium يدعم Java وPython وC# وJavaScript وغيرها.
- **أفضل استخدام:** Postman للعقود والمصادقة وأكواد الأخطاء، وSelenium لرحلات المستخدم والتوافق بين المتصفحات.

## كيف نجمعهما؟ هرم الاختبارات

القاعدة المعروفة: اختبارات API كثيرة وسريعة في القاعدة، واختبارات واجهة قليلة في القمة.

1. اختبارات Postman تغطي حالات النجاح والخطأ لكل نقطة نهاية والمصادقة والتحقق من المدخلات. إذا كانت واجهة تسجيل الدخول ترجع خطأ 500 فلا داعي لتشغيل اختبار صفحة الدخول.
2. مجموعة صغيرة من اختبارات Selenium لرحلات المستخدم الحرجة: الدخول والبحث والدفع واستعادة كلمة المرور.
3. اختبارات API مع كل commit، واختبارات الواجهة عند الدمج أو ليلاً.

استخدم حسابات اختبار مخصصة ولا تضع الأسرار في الكود، فـ[دليل إدارة مفاتيح API](/article/api-key-management-best-practices) ينطبق على بيانات الاختبار أيضاً.

## أخطاء شائعة عند البدء

- **اختبار كل شيء من الواجهة:** مئات اختبارات Selenium تجعل خط CI بطيئاً ومتذبذباً، بينما يمكن تغطية معظم قواعد البيانات والتحقق عبر API.
- **الانتظار الثابت:** استخدام `sleep` بدلاً من الانتظار الصريح لظهور العنصر هو السبب الأول لتذبذب اختبارات الواجهة.
- **بيئة اختبار مشتركة بلا بيانات ثابتة:** جهّز بيانات الاختبار قبل كل تشغيل حتى لا تعتمد النتائج على ترتيب التنفيذ.

## أدوات أخرى في الصورة

للطبقة البرمجية يوجد Insomnia وcurl، راجع [curl وwget أم Insomnia](/article/curl-wget-vs-insomnia-api-testing). ولطبقة الواجهة يوجد Playwright وCypress كبدائل أحدث لـSelenium، وقد قارنا [Postman وCypress](/comparison/postman-vs-cypress).

## الأسئلة الشائعة

### هل يختبر Postman واجهة صفحة الويب؟

لا. يستطيع جلب HTML الصفحة لكنه لا يعرضها ولا يشغّل JavaScript ولا يضغط على شيء.

### هل يختبر Selenium واجهات API؟

ليس وحده. الفرق التي تستخدمه تستدعي الواجهات بمكتبة من نفس اللغة مثل requests في Python.

### بأيهما يبدأ المبتدئ في الاختبار؟

باختبار API عبر Postman، فهو أسرع تعلماً ويشرح كيف تتواصل التطبيقات، ثم Selenium أو Playwright.

## المراجع

- [مواصفة W3C WebDriver](https://www.w3.org/TR/webdriver2/)
- [توثيق Selenium](https://www.selenium.dev/documentation/)
- [Selenium Manager](https://www.selenium.dev/documentation/selenium_manager/)
- [مركز تعلم Postman: كتابة الاختبارات](https://learning.postman.com/docs/tests-and-scripts/write-scripts/test-scripts/)
- [Newman على GitHub](https://github.com/postmanlabs/newman)
