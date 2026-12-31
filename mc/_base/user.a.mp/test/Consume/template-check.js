const page = await browser.getPage("main");

await page.goto(
  "http://f.mp-midend-t.mallcoo.net:3000/Consume/BonusConfig?mallID=10296",
  {
    waitUntil: "domcontentloaded",
    timeout: 30000,
  },
);

await page.waitForTimeout(5000);

// 检查模板内容
const templateCheck = await page.evaluate(() => {
  const templateEl = document.getElementById("formTemplate");
  const templateContent = templateEl?.innerHTML;

  // 检查模板中是否包含 Nunjucks 语法
  const hasIfSyntax = templateContent?.includes("{% if");
  const hasModelIsScanBonus = templateContent?.includes("Model.IsScanBonus");
  const hasCheckedAttr = templateContent?.includes('checked="checked"');

  // 提取 IsScanBonus checkbox 部分的模板
  const isScanBonusMatch = templateContent?.match(
    /<input[^>]*IsScanBonus[^>]*\/>/,
  );

  // 测试渲染
  const testData = { Model: { IsScanBonus: true, IsPhotoBonus: true } };
  const testHtml = nunjucks.renderString(templateContent, testData);

  // 检查渲染后的 HTML
  const hasCheckedInResult = testHtml?.includes('checked="checked"');

  return {
    templateExists: !!templateEl,
    templateLength: templateContent?.length,
    hasIfSyntax,
    hasModelIsScanBonus,
    hasCheckedAttr,
    isScanBonusTemplate: isScanBonusMatch?.[0],
    renderedLength: testHtml?.length,
    hasCheckedInResult,
    // 检查渲染后的 checkbox
    renderedCheckbox: testHtml?.match(/<input[^>]*IsScanBonus[^>]*\/>/)?.[0],
  };
});

console.log("=== 模板检查结果 ===");
console.log(JSON.stringify(templateCheck, null, 2));

