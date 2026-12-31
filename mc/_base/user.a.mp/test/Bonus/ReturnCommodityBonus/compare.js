const page1 = await browser.getPage("page1");
const page2 = await browser.getPage("page2");

// 页面1: 生产环境
await page1.goto("https://user.mp-t.mallcoo.cn/Bonus/ReturnCommodityBonus?mallID=10296", {
  waitUntil: "networkidle",
  timeout: 20000
});
await page1.waitForTimeout(3000);

// 页面2: 本地开发环境
await page2.goto("http://f.mp-midend-t.mallcoo.net:3000/a/user/Bonus/ReturnCommodityBonus?mallId=10296&groupID=", {
  waitUntil: "networkidle",
  timeout: 20000
});
await page2.waitForTimeout(3000);

// 截图对比
const buf1 = await page1.screenshot({ fullPage: true });
const buf2 = await page2.screenshot({ fullPage: true });

const path1 = await saveScreenshot(buf1, "prod-page.png");
const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const path2 = await const pa�标题:", title2);

// 获取CSS加载情况
const css1 = await page1.evaluate(() => {
  retur  retur  retur  retur  uerySelectorAll('link[rel="stylesheet"]')).map(l => ({
    href: l.href,
    loaded: !!l.sheet
  }));
});
const cconst cconst cce2covaluate(() => {
  return Array.from(document.querySelectorAll('link[rel="stylesheet"]')).map(l => ({
    href: l.href,
    loaded: !!l.sheet
  }));
});

console.log("=== 生产环境 CSS ===");
console.loconsole.loconsoy(css1, null, 2));
console.log("=== 开发环境 CSS ==="console.log("=== 开发环境 CSS ==null, 2));

// 获取控制台错误
const errors1 = [];
const errors2 = [];
page1.on('console', msg => { if (msg.type() === 'page1.on('console', msg => { if (msg.type() === 'page1.on('console', msg => { if (msg.type() === 'page1.on('console', msg => { if (msg.type() === 'page1.on('console', msg => { if (msg.type() === 'page1.on('console', msg => { if (msg.type() === 'page1.on('consolensole.log(errors2.length ? errors2.join('\n') : '无')page1.on('console', msg => { if (msg.type() === 'p = await page1.evaluate(() => document.body.innerHTML.length);
const html2 = await page2.evaluate(() => document.body.innerHconst html2 = await page2.evaluate(() => document.body.innerHconst html2 = await page2.eval� body HTML 长度:", html2);

// 检查viewport meta
const viewport1 = await page1.evaluate(() => document.querySelector('meta[name="viewport"]')?.content);
const viewport2 = await page2.evaluate(() => document.querySelector('meta[name="viewport"]')?.content);
console.log("生产环境 viewport:", viewport1);
console.log("开发环境 viewport:", viewport2);
