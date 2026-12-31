// 测试商户导入模板.zip 下载是否正常
const page = await browser.newPage();

const consoleLogs = [];
page.on('console', msg => {
  consoleLogs.push(`[${msg.type()}] ${msg.text()}`);
});
page.on('pageerror', err => {
  consoleLogs.push(`[pageerror] ${err.message}`);
});

// 监听所有 Templet 相关请求/响应
const downloadResponses = [];
page.on('response', async res => {
  const url = res.url();
  if (url.includes('Templet') || url.includes('.zip')) {
    const headers = res.headers();
    downloadResponses.push({
      url: url,
      status: res.status(),
      contentType: headers['content-type'] || 'N/A',
      contentLength: headers['content-length'] || 'N/A',
      contentDisposition: headers['content-disposition'] || 'N/A',
    });
  }
});

// 1. 先访问页面
console.log("=== 步骤 1: 访问页面 ===");
await page.goto("http://f.mp-midend-t.mallcoo.net:3000/a/user/AiReceiptSaaS/ReceiptShopRuleConfigList?mallID=10296", {
  waitUntil: "networkidle",
  timeout: 30000
});
await page.waitForTimeout(3000);

// 2. 检查模板下载链接的 href 是否被正确设置
console.log("\n=== 步骤 2: 检查模板链接 href ===");
const linkInfo = await page.evaluate(() => {
  const link1 = document.getElementById('a_mb_Upload');
  const link2 = document.getElementById('a_download_template');
  return {
    a_mb_Upload_href: link1 ? link1.href : 'NOT FOUND',
    a_download_template_href: link2 ? link2.href : 'NOT FOUND',
  };
});
console.log(JSON.stringify(linkInfo, null, 2));

// 3. 直接 fetch 模板地址，检查响应
console.log("\n=== 步骤 3: fetch 测试下载地址 ===");
const fetchResult = await page.evaluate(async () => {
  try {
    const url = '/a/user/Templet/商户导入模板.zip';
    const res = await fetch(url, {
      method: 'GET',
      credentials: 'include',
      cache: 'no-store',
    });
    const blob = await res.blob();
    return {
      ok: res.ok,
      status: res.status,
      url: res.url,
      contentType: res.headers.get('content-type'),
      contentLength: res.headers.get('content-length'),
      contentDisposition: res.headers.get('content-disposition'),
      blobSize: blob.size,
      blobType: blob.type,
    };
  } catch (e) {
    return { error: e.message };
  }
});
console.log(JSON.stringify(fetchResult, null, 2));

// 4. 尝试模拟点击下载链接（通过创建 <a download> 触发）
console.log("\n=== 步骤 4: 模拟下载行为 ===");

// 设置浏览器下载行为：监听 download 事件
const downloadPromise = page.waitForEvent('download', { timeout: 10000 }).catch(e => null);

await page.evaluate(() => {
  const link = document.getElementById('a_download_template');
  if (link) {
    // 添加 download 属性强制触发下载
    link.setAttribute('download', '');
    link.click();
  }
});

const download = await downloadPromise;
if (download) {
  const suggestedFilename = download.suggestedFilename();
  const downloadUrl = download.url();
  console.log("下载触发:");
  console.log("  suggestedFilename:", suggestedFilename);
  console.log("  url:", downloadUrl);

  // 保存到临时位置查看大小
  const savePath = `/Users/liuyong84/Desktop/NET/mp.user/test/AiReceiptSaaS/ReceiptShopRuleConfigList/downloaded.zip`;
  await download.saveAs(savePath);
  console.log("  已保存至:", savePath);
} else {
  console.log("未捕获到 download 事件（可能浏览器直接打开了文件而非下载）");
}

// 5. 输出网络监听结果
console.log("\n=== 步骤 5: 网络响应记录 ===");
downloadResponses.forEach((r, i) => {
  console.log(`\n--- Response ${i + 1} ---`);
  console.log(JSON.stringify(r, null, 2));
});

console.log("\n=== 控制台日志 ===");
consoleLogs.forEach(log => console.log(log));