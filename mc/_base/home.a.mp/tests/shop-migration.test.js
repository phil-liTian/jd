/* Run with node tests/shop-migration.test.js. No database or browser required. */
const assert = require("assert");
const fs = require("fs");
const vm = require("vm");
const source = fs.readFileSync(require("path").join(__dirname, "../src/views/mall/shopMigrate.vue"), "utf8");
const script = source.match(/<script>([\s\S]*?)<\/script>/)[1]
  .replace(/import[\s\S]*?from "@\/api\/shop";/, "")
  .replace("export default", "module.exports =");
const ok = data => ({ d: { bizCode: 1, data } });
function harness(api = {}) {
  const stored = [];
  const context = { module: { exports: {} }, ...api, setTimeout: () => 1, clearTimeout: () => {},
    sessionStorage: { setItem: (k, v) => stored.push(v), getItem: () => null } };
  vm.runInNewContext(script, context);
  const component = context.module.exports;
  const page = { ...component.data(), $set: (obj, key, value) => { obj[key] = value; }, $message: { error() {}, warning() {} }, $confirm: async () => {} };
  Object.entries(component.methods).forEach(([k, fn]) => { page[k] = fn.bind(page); });
  Object.entries(component.computed).forEach(([k, fn]) => Object.defineProperty(page, k, { get: () => fn.call(page) }));
  return { page, stored };
}
async function run() {
  {
    const { page } = harness({ previewMigration: async () => ok({ rows: [{ shopId: "1", error: null }, { shopId: "2", error: "父级冲突" }], groups: [{ shopIds: ["1"] }] }) });
    page.uri = "secret"; page.selected = [{ id: "1" }, { id: "2" }]; page.sourceMallIds = ["10764", "13087"]; page.targetMallId = "20"; page.sourceTemplates = { "10764": "10764", "13087": "13087" };
    await page.preview(); assert.strictEqual(page.validCount, 1); assert.strictEqual(page.groups.length, 1);
    assert.strictEqual(page.confirmed.uri, undefined);
    assert.strictEqual(page.groups[0].confirmed, false); assert.strictEqual(page.confirmedCount, 0);
    page.clearSelection(); assert.strictEqual(page.groups.length, 0); assert.strictEqual(page.confirmed, null);
  }
  {
    const { page } = harness({ previewMigration: async () => ok({ rows: [{ shopId: "1", error: null, mixedCategoryNames: true }], groups: [{ shopIds: ["1"], mixedCategoryNames: true }] }) });
    page.uri = "secret"; page.selected = [{ id: "1" }]; page.sourceMallIds = ["10764"]; page.targetMallId = "20"; page.sourceTemplates = { "10764": "10764" };
    await page.preview();
    assert.strictEqual(page.groups[0].mixedCategoryNames, true);
    assert.strictEqual(page.previewRows[0].mixedCategoryNames, true);
    assert.ok(source.includes("名称缺失/混杂→其它"));
  }
  {
    let starts = [];
    const { page } = harness({ getMigrationTask: async ({ taskId }) => ok({ taskId, taskStatus: 1 }),
      startMigrationTask: async ({ taskId }) => { starts.push(taskId); return ok({}); } });
    page.tasks = [{ taskId: "1" }, { taskId: "2" }]; page.autoRun = true; page.uri = "secret";
    await page.refreshTasks(); assert.deepStrictEqual(starts, ["1"]); assert.strictEqual(page.tasks[0].started, true);
  }
  {
    let starts = 0;
    const { page } = harness({ getMigrationTask: async ({ taskId }) => ok({ taskId, taskStatus: 7 }),
      startMigrationTask: async () => { starts++; return ok({}); } });
    page.tasks = [{ taskId: "1", started: true }]; page.autoRun = true;
    await page.refreshTasks(); assert.strictEqual(page.autoRun, false); assert.strictEqual(starts, 0);
    page.uri = "secret"; await page.resume(); assert.strictEqual(starts, 1);
  }
  {
    const { page, stored } = harness(); page.uri = "password-must-not-be-saved";
    page.tasks = [{ taskId: "55", label: "迁移", config: { uri: page.uri } }]; page.saveTasks();
    assert.ok(!stored[0].includes("password")); assert.ok(stored[0].includes("55"));
  }
  {
    let count = 0;
    const { page } = harness({ createMigrationTask: async () => { if (++count === 2) throw new Error("interrupted"); return ok({ taskId: "99", taskStatus: 1 }); },
      getMigrationTask: async ({ taskId }) => ok({ taskId, taskStatus: 1 }) });
    page.confirmed = { sourceMallId: "10", targetMallId: "20" };
    page.groups = [{ shopIds: ["1"], ruleKey: "120:183", sourceMallId: "10764", sourceMallName: "上海新天地", confirmed: true }, { shopIds: ["2"], ruleKey: "140:241", sourceMallId: "10764", sourceMallName: "上海新天地", confirmed: true }]; page.previewRows = [{}, {}];
    await page.execute(); assert.strictEqual(page.tasks.length, 1); assert.strictEqual(page.tasks[0].taskId, "99");
    assert.strictEqual(page.autoRun, false); assert.strictEqual(page.creating, false);
  }
  {
    const submitted = [];
    const { page } = harness({ createMigrationTask: async request => { submitted.push(request); return ok({ taskId: "77", taskStatus: 1 }); },
      getMigrationTask: async ({ taskId }) => ok({ taskId, taskStatus: 4 }) });
    page.confirmed = { sourceMallId: "10", targetMallId: "20" };
    page.groups = [{ ruleKey: "120:183", sourceMallId: "10764", sourceMallName: "上海新天地", shopIds: ["1", "2"], confirmed: false },
      { ruleKey: "140:243", sourceMallId: "10764", sourceMallName: "上海新天地", shopIds: ["3"], confirmed: false }];
    await page.execute(); assert.strictEqual(submitted.length, 0);
    page.groups[0].confirmed = true;
    assert.strictEqual(page.confirmedCount, 2);
    await page.execute(); assert.strictEqual(submitted.length, 1);
    assert.strictEqual(submitted[0].confirmedRuleKey, "120:183");
    assert.deepStrictEqual(submitted[0].shopIds, ["1", "2"]);
  }
  {
    const submitted = [];
    const { page } = harness({ createMigrationTask: async request => { submitted.push(request); return ok({ taskId: String(submitted.length), taskStatus: 1 }); },
      getMigrationTask: async ({ taskId }) => ok({ taskId, taskStatus: 4 }) });
    page.confirmed = { sourceMallIds: ["10764", "13087"], targetMallId: "99999" };
    page.groups = [
      { ruleKey: "120:0", groupKey: "10764:120:0", sourceMallId: "10764", sourceMallName: "上海新天地", shopIds: ["1"], confirmed: true },
      { ruleKey: "120:0", groupKey: "13087:120:0", sourceMallId: "13087", sourceMallName: "东台里新天地", shopIds: ["2"], confirmed: true }
    ];
    await page.execute(); assert.strictEqual(submitted.length, 2);
    assert.deepStrictEqual(submitted.map(r => r.sourceMallId), ["10764", "13087"]);
    assert.ok(submitted.every(r => r.targetMallId === "99999" && r.sourceMallIds === undefined));
    assert.strictEqual(submitted[0].confirmedRuleKey, submitted[1].confirmedRuleKey);
    assert.ok(submitted[0].shopIds.includes("1") && !submitted[0].shopIds.includes("2"));
  }
  {
    const { page } = harness();
    page.malls = [{ id: "10764", status: 1, migrationSource: true }, { id: "13087", status: 1, migrationSource: true }, { id: "99999", status: 1 }];
    page.sourceMallIds = ["10764", "13087"];
    assert.strictEqual(page.sourceMalls.length, 3);
    assert.deepStrictEqual(Array.from(page.targetMalls, m => m.id), ["99999"]);
    page.sourceMallIds = []; page.groups = [{ confirmed: true }]; page.selected = [{ id: "1" }];
    page.sourceChanged(); assert.strictEqual(page.groups.length, 0); assert.strictEqual(page.selected.length, 0);
  }
  {
    let sent;
    const { page } = harness({ previewMigration: async request => { sent = request; return ok({ rows: [], groups: [] }); } });
    page.malls = [{ id: "13833", migrationSource: false }];
    assert.strictEqual(page.sourceMalls.length, 1);
    page.sourceMallIds = ["13833"]; page.selected = [{ id: "22" }]; page.targetMallId = "2";
    await page.preview(); assert.strictEqual(sent, undefined);
    page.sourceTemplates = { "13833": "-1" };
    await page.preview(); assert.strictEqual(sent.sourceTemplates["13833"], "-1");
    assert.strictEqual(sent.sourceMallIds[0], "13833");
  }
  {
    const calls = [];
    const rowsForPage = page => Array.from({ length: page === 3 ? 1 : 100 }, (_, index) => ({ id: String((page - 1) * 100 + index + 1) }));
    const { page } = harness({ migrationShops: async request => {
      calls.push(request);
      return ok({ data: rowsForPage(request.pageIndex), totalCount: 201 });
    } });
    page.sourceMallIds = ["13833"]; page.targetMallId = "2";
    await page.selectAllShops();
    assert.strictEqual(calls.length, 3);
    assert.deepStrictEqual(calls.map(request => request.pageSize), [100, 100, 100]);
    assert.strictEqual(page.selected.length, 201);
    assert.strictEqual(page.total, 201);
    assert.strictEqual(page.shops.length, 20);
    page.toggleShop({ id: "2" }, false);
    assert.strictEqual(page.selected.length, 200);
    page.shops = [{ id: "1" }, { id: "2" }];
    page.selectPage();
    assert.strictEqual(page.selected.some(row => row.id === "2"), true);
    page.selectPage();
    assert.strictEqual(page.selected.some(row => row.id === "1"), false);
    assert.strictEqual(page.selected.some(row => row.id === "2"), false);
    page.clearSelection();
    assert.strictEqual(page.selected.length, 0);
  }
  console.log("PASS: preview invalidation, sequential start, failed-task recovery, credential exclusion, partial task creation, explicit per-rule confirmation, separate source task submission, source selection invalidation");
}
run().catch(error => { console.error(error); process.exitCode = 1; });
