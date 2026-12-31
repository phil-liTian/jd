#!/usr/bin/env node
// 在 midendpub.mallcoo.cn 上把 source customer 的应用克隆到 target customer
// 用法:
//   node clone.js [--source 37] [--target 57] [--remark "..."] [--codes "a,b,c"] [--keep-id] [--target-tab ID]
//
// 不传 --codes 时,自动 diff 出 source 有 target 没有的 projectCode 全量
// 默认 source=37 target=57 remark="自动化脚本创建，跟demo保持一致"
// 默认清零 id 与审计字段(让后端新建),--keep-id 可保留原 id
//
// 前置:CDP proxy 已启动(node web-access/scripts/check-deps.mjs)

import { parseArgs } from 'node:util';

const PROXY = 'http://localhost:3456';

const { values: args } = parseArgs({
  options: {
    source:      { type: 'string', default: '37' },
    target:      { type: 'string', default: '57' },
    remark:      { type: 'string', default: '自动化脚本创建，跟demo保持一致' },
    codes:       { type: 'string' },
    'keep-id':   { type: 'boolean', default: false },
    'target-tab':{ type: 'string' },
  },
  strict: false,
});

async function ensureTab() {
  if (args['target-tab']) return args['target-tab'];
  const targets = await fetch(`${PROXY}/targets`).then(r => r.json());
  const found = (targets || []).find(t => t.url && t.url.includes('midendpub.mallcoo.cn'));
  if (found) return found.targetId;
  const r = await fetch(`${PROXY}/new`, {
    method: 'POST',
    body: 'https://midendpub.mallcoo.cn/a/app',
  }).then(r => r.json());
  if (!r.targetId) throw new Error(`Failed to open tab: ${JSON.stringify(r)}`);
  return r.targetId;
}

async function evalJS(tabId, code) {
  const r = await fetch(`${PROXY}/eval?target=${tabId}`, {
    method: 'POST',
    body: code,
  });
  const j = await r.json();
  if (j.error) throw new Error(`eval error: ${j.error}`);
  return j.value;
}

async function apiGet(tabId, path) {
  const code = `(async () => {
    try {
      const r = await fetch(${JSON.stringify(path)}, {
        headers: { Midend: 'false', 'X-Requested-With': 'XMLHttpRequest', Accept: 'application/json, text/plain, */*' }
      });
      const text = await r.text();
      let json; try { json = JSON.parse(text); } catch(e) { json = { _raw: text }; }
      return { status: r.status, json };
    } catch(e) { return { status: 0, json: { _err: String(e) } }; }
  })()`;
  return await evalJS(tabId, code);
}

async function apiPost(tabId, path, payload) {
  const bodyStr = JSON.stringify(payload);
  const code = `(async () => {
    try {
      const r = await fetch(${JSON.stringify(path)}, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Midend: 'false',
          'X-Requested-With': 'XMLHttpRequest',
          Accept: 'application/json, text/plain, */*',
        },
        body: ${JSON.stringify(bodyStr)}
      });
      const text = await r.text();
      let json; try { json = JSON.parse(text); } catch(e) { json = { _raw: text }; }
      return { status: r.status, json };
    } catch(e) { return { status: 0, json: { _err: String(e) } }; }
  })()`;
  return await evalJS(tabId, code);
}

async function fetchProjectList(tabId, customerId) {
  const path = `/api/app?isDel=false&pageIndex=1&pageSize=1000&customerId=${customerId}&vsVersion=Vue&keyword=.a.mp`;
  const r = await apiGet(tabId, path);
  const data = r.json?.d?.data;
  if (!Array.isArray(data)) throw new Error(`list fetch failed: ${JSON.stringify(r.json).slice(0, 300)}`);
  return data;
}

async function diffCodes(tabId, source, target) {
  const [srcList, tgtList] = await Promise.all([
    fetchProjectList(tabId, source),
    fetchProjectList(tabId, target),
  ]);
  const tgtSet = new Set(tgtList.map(x => x.projectCode));
  return srcList.filter(x => !tgtSet.has(x.projectCode)).map(x => x.projectCode);
}

async function findId(tabId, customerId, projectCode) {
  const path = `/api/app?isDel=false&pageIndex=1&pageSize=10&customerId=${customerId}&keyword=${encodeURIComponent(projectCode)}`;
  const r = await apiGet(tabId, path);
  const list = r.json?.d?.data || [];
  const exact = list.find(x => x.projectCode === projectCode);
  return exact?.id ?? null;
}

async function findAppConfigs(tabId, customerId, projectCode) {
  // 一个 projectCode 可能对应多个配置文件(.env.production / .env.test 等),全量拉回
  const path = `/api/appconfig?isDel=false&pageIndex=1&pageSize=50&customerId=${customerId}&keyword=${encodeURIComponent(projectCode)}`;
  const r = await apiGet(tabId, path);
  const list = r.json?.d?.data;
  if (!Array.isArray(list)) return [];
  return list.filter(x => x.projectName === projectCode);
}

async function fetchAppConfigDetail(tabId, id) {
  const r = await apiGet(tabId, `/api/appconfig/${id}?isRes=false`);
  if (!r.json?.d) throw new Error(`appconfig detail fetch failed: ${JSON.stringify(r.json).slice(0, 300)}`);
  return r.json.d;
}

function transformAppConfigPayload(p, target, newProjectId) {
  const next = JSON.parse(JSON.stringify(p));
  next.customerId = Number(target);
  next.projectId = Number(newProjectId);
  // 清主键和操作人,让后端新建
  // createTime/updateTime 保留原样——后端校验非空字符串
  next.id = 0;
  next.creatorID = 0;
  next.updatorID = 0;
  next.isDel = false;
  next.status = 1;
  return next;
}

function transformPayload(p, target, remark, keepId) {
  const next = JSON.parse(JSON.stringify(p));
  next.customerId = Number(target);
  next.remark = remark;
  if (!keepId) {
    // 清主键和操作人,让后端新建记录并自分配新 id/审计字段
    // createTime/updateTime 保留原样——后端校验非空字符串,清空会被 400 拒绝
    next.id = 0;
    next.creatorID = 0;
    next.creator = '';
    next.updatorID = 0;
    next.updator = '';
    next.status = 1;
    next.isDel = false;
  }
  return next;
}

function isSavedOk(saveR) {
  if (saveR.status >= 400) return false;
  const j = saveR.json;
  if (!j) return false;
  if (j.code !== undefined && j.code !== 200 && j.code !== 0 && j.success === false) return false;
  if (j.success === false) return false;
  return true;
}

function extractNewId(saveR) {
  const j = saveR.json;
  return j?.d?.id ?? j?.data?.id ?? j?.id ?? j?.d?.data?.id ?? null;
}

async function main() {
  const source = args.source;
  const target = args.target;
  const remark = args.remark;
  const keepId = args['keep-id'];

  const tabId = await ensureTab();
  process.stderr.write(`[info] CDP tab: ${tabId}\n`);

  let codes = args.codes
    ? args.codes.split(',').map(s => s.trim()).filter(Boolean)
    : await diffCodes(tabId, source, target);

  if (!codes.length) {
    console.log(`# 克隆报告 ${source} → ${target}\n\n无缺失项目,target 已包含 source 全部应用,无需克隆。\n`);
    return;
  }

  process.stderr.write(`[info] Cloning ${codes.length} projects\n`);

  const results = [];
  for (const code of codes) {
    const row = { projectCode: code, sourceId: null, newId: null, configCount: 0, newConfigIds: [], status: '', error: '' };
    try {
      const id = await findId(tabId, source, code);
      if (!id) throw new Error(`projectCode not found in source customer ${source}`);
      row.sourceId = id;

      const detailR = await apiGet(tabId, `/api/app/${id}?isRes=false`);
      if (!detailR.json?.d) throw new Error(`detail fetch failed: ${JSON.stringify(detailR.json).slice(0, 300)}`);
      const payload = transformPayload(detailR.json.d, target, remark, keepId);

      const saveR = await apiPost(tabId, '/api/app', payload);
      if (!isSavedOk(saveR)) throw new Error(`app save failed: HTTP ${saveR.status} ${JSON.stringify(saveR.json).slice(0, 300)}`);
      const newId = extractNewId(saveR);
      if (!newId) throw new Error(`app save ok but no new id in response: ${JSON.stringify(saveR.json).slice(0, 300)}`);
      row.newId = newId;

      // Step 3:同步 appconfig(每个 projectCode 可能有多条配置文件)
      const srcConfigs = await findAppConfigs(tabId, source, code);
      row.configCount = srcConfigs.length;
      for (const c of srcConfigs) {
        const cfgDetail = await fetchAppConfigDetail(tabId, c.id);
        const cfgPayload = transformAppConfigPayload(cfgDetail, target, newId);
        const cfgSaveR = await apiPost(tabId, '/api/appconfig', cfgPayload);
        if (isSavedOk(cfgSaveR)) {
          const newCfgId = extractNewId(cfgSaveR);
          if (newCfgId) row.newConfigIds.push(newCfgId);
        } else {
          throw new Error(`appconfig save failed for ${c.fileName}: HTTP ${cfgSaveR.status} ${JSON.stringify(cfgSaveR.json).slice(0, 300)}`);
        }
        await new Promise(r => setTimeout(r, 300));
      }

      row.status = 'ok';
    } catch (e) {
      row.status = 'error';
      row.error = String(e.message || e).slice(0, 300);
    }
    results.push(row);
    process.stderr.write(`  ${code}: ${row.status} (app ${row.sourceId}→${row.newId}, configs ${row.configCount}→[${row.newConfigIds.join(',')}])${row.error ? ' — ' + row.error.slice(0, 120) : ''}\n`);
    await new Promise(r => setTimeout(r, 500));
  }

  const ok = results.filter(r => r.status === 'ok').length;
  const fail = results.length - ok;
  console.log(`# 克隆报告 ${source} → ${target}\n`);
  console.log(`成功 ${ok} / 失败 ${fail} / 共 ${results.length}\n`);
  console.log('| projectCode | source app id | 新 app id | config 数 | 新 config ids | 状态 | 错误 |');
  console.log('|-------------|---------------|-----------|-----------|---------------|------|------|');
  for (const r of results) {
    const err = (r.error || '').replace(/\|/g, '\\|').replace(/\n/g, ' ');
    const cfgIds = r.newConfigIds.length ? r.newConfigIds.join(',') : '-';
    console.log(`| \`${r.projectCode}\` | ${r.sourceId ?? '-'} | ${r.newId ?? '-'} | ${r.configCount} | ${cfgIds} | ${r.status} | ${err} |`);
  }
}

main().catch(e => {
  console.error('Fatal:', e);
  process.exit(1);
});
