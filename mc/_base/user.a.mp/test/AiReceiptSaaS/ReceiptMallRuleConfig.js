const page = await browser.newPage();

const consoleLogs = [];
page.on('console', msg => {
  consoleLogs.push(`[${msg.type()}] ${msg.text()}`);
});
page.on('pageerror', err => {
  consoleLogs.push(`[pageerror] ${err.message}`);
});

// 抓取关键接口的完整响应体
const apiBodies = {};
const watchUrls = ['GetMallConfig', 'GetMcRVMallRuleConfig', 'GetQuickReplyList', 'GetReceiptMallRuleConfig'];
page.on('response', async res => {
  const url = res.url();
  if (watchUrls.some(k => url.includes(k))) {
    consoleLogs.push(`[response] ${res.status()} ${url}`);
    try {
      const text = await res.text();
      apiBodies[url] = text.length > 2000 ? text.slice(0, 2000) + '...(截断)' : text;
    } catch (e) {
      apiBodies[url] = '[读取失败] ' + e.message;
    }
  }
});

await page.goto("http://f.mp-midend-t.mallcoo.net:3000/a/user/AiReceiptSaaS/ReceiptMallRuleConfig?mallID=10296", {
  waitUntil: "networkidle",
  timeout: 30000
});

await page.waitForTimeout(8000);

console.log("=== 控制台日志 ===");
consoleLogs.forEach(log => console.log(log));

console.log("\n=== 关键接口响应体 ===");
Object.entries(apiBodies).forEach(([url, body]) => {
  console.log(`\n--- ${url} ---`);
  console.log(body);
});

// 全方位检查页面初始化情况
const pageState = await page.evaluate(() => {
  const get = id => document.getElementById(id);
  const txt = id => { const el = get(id); return el ? (el.innerText || el.value || '') : '__NULL__'; };
  const exists = id => !!get(id);

  // 统计页面主要表单字段
  const allInputs = document.querySelectorAll('#formConfig input, #formConfig select, #formConfig textarea');
  const inputSummary = [];
  allInputs.forEach(el => {
    inputSummary.push({
      id: el.id || '',
      name: el.name || '',
      type: el.type || el.tagName.toLowerCase(),
      value: (el.value || '').substring(0, 60),
      checked: el.type === 'checkbox' ? el.checked : undefined
    });
  });

  // 检查关键区块是否被脚本填充
  const baseQuickRows = document.querySelectorAll('#divBaseQuickReplyList table tbody tr').length;
  const quickRows = document.querySelectorAll('#divQuickReplyList table tbody tr').length;
  const shopSampleRows = document.querySelectorAll('#ShopSampleConfigTable tbody tr').length;
  const shopSampleCount = (get('ShopSampleReVerifyCount') || {}).innerText || '__NULL__';

  return {
    title: document.title,
    formExists: exists('formConfig'),
    btnSaveExists: exists('btnSave'),
    menuExists: typeof Menu !== 'undefined',
    menuMallID: typeof Menu !== 'undefined' ? Menu.mallID : '__NULL__',
    editExists: typeof Edit !== 'undefined',
    editInitCalled: typeof Edit !== 'undefined' && typeof Edit.init === 'function',
    shopSampleConfigListType: typeof shopSampleConfigList,
    shopSampleConfigListLen: typeof shopSampleConfigList !== 'undefined' && shopSampleConfigList ? shopSampleConfigList.length : '__undef__',
    selShopIDListType: typeof selShopIDList,

    // 关键回填字段
    IsMallcooOutSource: txt('IsMallcooOutSource'),
    ConsumeDay: txt('ConsumeDay'),
    IsUserInfo: txt('IsUserInfo'),
    IsManyPhoto: txt('IsManyPhoto'),
    MaxAmonut: txt('MaxAmonut'),
    AssignShopLimitAmonut: txt('AssignShopLimitAmonut'),
    ReceptionBonusLimitAmonut: txt('ReceptionBonusLimitAmonut'),
    SynthesizeConfidence: txt('SynthesizeConfidence'),
    PassSampleReVerifyProprotion: txt('PassSampleReVerifyProprotion'),
    SampleReVerifyMinAmount: txt('SampleReVerifyMinAmount'),
    ShopSampleReVerifyCount: shopSampleCount,
    SupplementVoucherGuide: txt('SupplementVoucherGuide'),

    // 关键 checkbox 状态
    IsInvoiceAutomaticPass: get('IsInvoiceAutomaticPass') ? get('IsInvoiceAutomaticPass').checked : '__NULL__',
    IsPrevSelectShop: get('IsPrevSelectShop') ? get('IsPrevSelectShop').checked : '__NULL__',
    IsSupplementVoucherPic: get('IsSupplementVoucherPic') ? get('IsSupplementVoucherPic').checked : '__NULL__',
    IsOpenSuboptimalConfidence: get('IsOpenSuboptimalConfidence') ? get('IsOpenSuboptimalConfidence').checked : '__NULL__',
    IsSkipConfirmPage: get('IsSkipConfirmPage') ? get('IsSkipConfirmPage').checked : '__NULL__',

    // 表格行数
    baseQuickRows: baseQuickRows,
    quickRows: quickRows,
    shopSampleRows: shopSampleRows,

    // 表单字段总数 + 头几个
    totalFormFields: allInputs.length,
    firstFormFields: inputSummary.slice(0, 12),

    // body 文本长度，帮助判断是否渲染了模板
    bodyTextLen: document.body ? document.body.innerText.length : 0
  };
});

console.log("\n=== 页面初始化检查 ===");
console.log(JSON.stringify(pageState, null, 2));

// 错误汇总
const errors = consoleLogs.filter(l => l.startsWith('[pageerror]') || l.startsWith('[error]'));
console.log("\n=== 控制台错误汇总 ===");
if (errors.length === 0) console.log("无控制台错误");
else errors.forEach(e => console.log(e));

// 判断哪些区块明显未初始化
console.log("\n=== 未初始化字段汇总 ===");
const uninitialized = [];
['IsMallcooOutSource','ConsumeDay','IsUserInfo','IsManyPhoto','MaxAmonut','SynthesizeConfidence','PassSampleReVerifyProprotion'].forEach(k => {
  if (pageState[k] === '' || pageState[k] === '__NULL__') uninitialized.push(k);
});
if (uninitialized.length === 0) console.log("无");
else console.log(uninitialized.join(', '));

// 截图
const buf = await page.screenshot({ fullPage: true });
const screenshotPath = await saveScreenshot(buf, "init.png");
console.log("\n截图:", screenshotPath);