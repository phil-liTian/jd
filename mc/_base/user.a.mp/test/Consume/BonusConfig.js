const page = await browser.getPage("main");

const consoleLogs = [];
page.on('console', msg => {
  consoleLogs.push(`[${msg.type()}] ${msg.text()}`);
});
page.on('pageerror', err => {
  consoleLogs.push(`[pageerror] ${err.message}`);
});

await page.goto("http://localhost:3001/a/user/Consume/BonusConfig?mallID=3", {
  waitUntil: "domcontentloaded",
  timeout: 15000
});

// 等待 API 数据加载和模板渲染
await page.waitForTimeout(4000);

// 截图 - 整体
const buf1 = await page.screenshot({ fullPage: false });
await saveScreenshot(buf1, "init.png");

// 检查 switch 是否初始化 - 查看 IsBonusGuideOpencard 的父元素
const switchInfo = await page.evaluate(() => {
  const el = document.getElementById('IsBonusGuideOpencard');
  if (!el) return 'IsBonusGuideOpencard not found';
  return {
    outerHTML: el.parentElement ? el.parentElement.outerHTML.substring(0, 300) : 'no parent',
    hasBootstrapSwitch: !!el.parentElement && el.parentElement.className,
  };
});
console.log('Switch info:', JSON.stringify(switchInfo));

// 检查 BonusGuide textarea
const textareaInfo = await page.evaluate(() => {
  const el = document.getElementById('BonusGuide');
  if (!el) return 'BonusGuide not found';
  const val = el.value || '';
  return {
    tagName: el.tagName,
    value: val.substring(0, 100),
    // 检查是否被 xheditor 替换
    nextSibling: el.nextSibling ? el.nextSibling.className || el.nextSibling.tagName : 'none',
    parentClass: el.parentElement ? el.parentElement.className : '',
    display: window.getComputedStyle(el).display
  };
});
console.log('Textarea info:', JSON.stringify(textareaInfo));

// 检查 xheditor 是否初始化
const xheditorInfo = await page.evaluate(() => {
  const frames = document.querySelectorAll('iframe');
  const xhFrame = Array.from(frames).find(f => f.id && f.id.includes('BonusGuide'));
  return {
    iframeCount: frames.length,
    xheditorFrame: xhFrame ? xhFrame.id : 'not found',
    hasXhEditor: typeof $.fn.xheditor !== 'undefined'
  };
});
console.log('XHEditor info:', JSON.stringify(xheditorInfo));

// 控制台错误汇总
console.log('\n=== 控制台错误汇总 ===');
const errors = consoleLogs.filter(l => l.includes('[error]') || l.includes('[pageerror]'));
if (errors.length === 0) {
  console.log('无控制台错误');
} else {
  errors.forEach(e => console.log(e));
}
console.log('\n=== 全部日志 ===');
consoleLogs.slice(0, 20).forEach(l => console.log(l));