/* Run with node tests/data-maintenance.test.js. No database or browser required. */
const assert = require("assert");
const fs = require("fs");
const vm = require("vm");
const source = fs.readFileSync(require("path").join(__dirname, "../src/views/dataMaintenance/index.vue"), "utf8");
const script = source.match(/<script>([\s\S]*?)<\/script>/)[1]
  .replace('import * as api from "@/api/dataMaintenance";', "")
  .replace("export default", "module.exports =");

function harness() {
  const requests = [];
  const context = { module: { exports: {} }, api: { createTask: async request => {
    requests.push(request);
    return { m: 1, d: { bizCode: 1, data: { taskId: "7", config: request.config } } };
  } } };
  vm.runInNewContext(script, context);
  const component = context.module.exports;
  const page = { ...component.data(), $message: { warning() {} } };
  Object.entries(component.methods).forEach(([key, method]) => { page[key] = method.bind(page); });
  Object.entries(component.computed).forEach(([key, computed]) => {
    Object.defineProperty(page, key, { get: () => computed.call(page) });
  });
  page.connected = true;
  page.uri = "mongodb://localhost/Test";
  const realToConfig = page.toConfig;
  const realValidateConfig = page.validateConfig;
  page.toConfig = () => ({ collection: "Orders", batchSize: 1000 });
  page.validateConfig = () => true;
  page.hydrateConfig = () => {};
  page.setTaskUrl = () => {};
  page.submitStart = async () => { page.started = true; };
  return { page, requests, realToConfig, realValidateConfig };
}

async function run() {
  {
    const { page, realToConfig, realValidateConfig } = harness();
    const lower = { field: "CreateTime", operator: "GT", value: { kind: "NUMBER", text: "1" }, date: "", inText: "" };
    page.onOperatorChange(lower);
    assert.strictEqual(lower.value.kind, "DATE"); assert.strictEqual(lower.value.text, "");
    lower.date = "2026-10-01 00:00:00"; page.onDateChange(lower);
    const upper = { field: "CreateTime", operator: "LT", value: { kind: "DATE", text: "" }, date: "2026-10-20 00:00:00", inText: "" };
    page.onDateChange(upper);
    assert.strictEqual(page.toCondition(lower).operator, "GT");
    assert.strictEqual(page.toCondition(upper).operator, "LT");
    assert.strictEqual(page.toCondition(lower).value.text, "2026-10-01T00:00:00+08:00");
    page.config.collection = "Orders"; page.config.conditions = [lower, upper]; page.toConfig = realToConfig;
    Object.assign(page.config.updates[0], { field: "mallid", backupEnabled: false, value: { kind: "NUMBER", text: "2" } });
    assert.strictEqual(realValidateConfig(), true);
    assert.strictEqual(page.toConfig().conditions[1].field, "CreateTime");
    lower.value.kind = "NUMBER";
    assert.strictEqual(realValidateConfig(), false);
  }
  for (const previewResult of [null, { previewToken: "old-preview" }]) {
    const { page, requests } = harness();
    page.previewResult = previewResult;
    await page.createAndStart();
    assert.strictEqual(requests.length, 1);
    assert.strictEqual(requests[0].previewToken, undefined);
    assert.strictEqual(requests[0].config.collection, "Orders");
    assert.strictEqual(page.task.taskId, "7");
    assert.strictEqual(page.started, true);
    assert.strictEqual(page.busy.execute, false);
  }
  for (const block of [page => { page.connected = false; },
    page => { page.validateConfig = () => false; },
    page => { page.busy.preview = true; },
    page => { page.busy.execute = true; }]) {
    const { page, requests } = harness();
    block(page);
    await page.createAndStart();
    assert.strictEqual(requests.length, 0);
  }
}
run().catch(error => { console.error(error); process.exitCode = 1; });
