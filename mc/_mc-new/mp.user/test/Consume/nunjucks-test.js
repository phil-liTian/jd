const page = await browser.getPage("main");

// 访问页面
await page.goto("http://f.mp-midend-t.mallcoo.net:3000/Consume/BonusConfig?mallID=10296", {
  waitUntil: "domcontentloaded",
  timeout: 30000
});

await page.waitForTimeout(3000);

// 测试 Nunjucks 渲染
const testResult = await page.evaluate(() => {
  // 测试数据
  const testData = {
    Model: {
      IsScanBonus: true,
      IsPhotoBonus: false,
      name: "测试"
    }
  };
  
  // 测试简单的条件判断
  const template1 = '{% if Model.IsScanBonus %}CHECKED{% else %}NOT_CHECKED{% endif %}';
  const result1 = nunjucks.renderString(template1, testData);
  
  // 测试完整的 checkbox 模板
  const template2 = '<input type="checkbox" {% if Model.IsScanBonus %}checked="checked"{% endif %} />';
  const result2 = nunjucks.renderString(template2, testData);
  
  // 测试 false 的情况
  const template3 = '<input type="checkbox" {% if Model.IsPhotoBonus %}checked="checked"{% endif %} />';
  const result3 = nunjucks.renderString(template3, testData);
  
  return {
    test1: result1,
    test2: result2,
    test3: result3,
    nunjucksExists: typeof nunjucks !== 'undefined',
    renderStringExists: typeof nunjucks?.renderString === 'function'
  };
});

console.log("=== Nunjucks 测试结果 ===");
console.log("nunjucks 存在:", testResult.nunjucksExists);
console.log("renderString 存在:", testResult.renderStringExists);
console.log("测试1 (true 条件):", testResult.test1);
console.log("测试2 (true checkbox):", testResult.test2);
console.log("测试3 (false checkbox):", testResult.test3);