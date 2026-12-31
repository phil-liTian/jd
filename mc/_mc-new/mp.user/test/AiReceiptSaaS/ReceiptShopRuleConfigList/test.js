const page = await browser.newPage();

const consoleLogs = [];
page.on('console', msg => {
  consoleLogs.push(`[${msg.type()}] ${msg.text()}`);
});
page.on('pageerror', err => {
  consoleLogs.push(`[pageerror] ${err.message}`);
});

// 监听网络请求
page.on('response', res => {
  if (res.url().includes('getShopRuleList') || res.url().includes('ShopRule')) {
    consoleLogs.push(`[response] ${res.status()} ${res.url()}`);
  }
});

await page.goto("http://f.mp-midend-t.mallcoo.net:3000/a/user/AiReceiptSaaS/ReceiptShopRuleConfigList?mallID=10296", {
  waitUntil: "networkidle",
  timeout: 30000
});

await page.waitForTimeout(8000);

console.log("=== 控制台日志 ===");
consoleLogs.forEach(log => console.log(log));

// 检查列表状态和更多信息
const pageState = await page.evaluate(() => {
  const list = document.getElementById('list');
  const portlet = document.querySelector('.portlet');
  const mallIDInput = document.getElementById('MallID');
  return {
    listExists: !!list,
    listChildCount: list ? list.children.length : 0,
    listInnerHTML: list ? list.innerHTML.substring(0, 1500) : '',
    portletExists: !!portlet,
    // 检查脚本是否加载
    listScriptExists: typeof List !== 'undefined',
    mpServiceExists: typeof MpService !== 'undefined',
    nunjucksExists: typeof nunjucks !== 'undefined',
    // 检查模板是否存在
    templateExists: !!document.getElementById('b-template'),
    // 检查 MallID 输入框
    mallIDInputExists: !!mallIDInput,
    mallIDValue: mallIDInput ? mallIDInput.value : 'N/A',
    // 检查 Menu 对象
    menuExists: typeof Menu !== 'undefined',
    menuMallID: typeof Menu !== 'undefined' ? Menu.mallID : 'N/A',
    // 检查 appInit 是否被调用
    appInitCalled: typeof window.__appInitCalled !== 'undefined'
  };
});
console.log("\n=== 页面状态 ===");
console.log(JSON.stringify(pageState, null, 2));

// 获取页面快照
try {
  const snapshot = await page.snapshotForAI({ timeout: 5000 });
  console.log("\n=== 页面快照 ===");
  console.log(snapshot.full);
} catch (e) {
  console.log("快照获取失败:", e.message);
}

// 获取页面内的 console 日志
const pageConsoleLogs = await page.evaluate(() => {
  // 尝试获取全局的日志记录（如果存在）
  return window.__debugLogs || [];
});
console.log("\n=== 页面内日志 ===");
console.log(JSON.stringify(pageConsoleLogs, null, 2));

// 截图
const buf = await page.screenshot({ fullPage: true });
const path = await saveScreenshot(buf, "page.png");
console.log("截图:", path);