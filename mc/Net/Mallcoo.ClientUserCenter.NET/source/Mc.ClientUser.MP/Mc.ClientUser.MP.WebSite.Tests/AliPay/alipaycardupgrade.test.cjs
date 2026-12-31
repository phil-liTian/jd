const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const { test } = require('node:test');

const source = fs.readFileSync(path.join(__dirname,
    '../../Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/devconfig/alipaycardupgrade.js'), 'utf8');

test('the initial controllable task reserves the skip modal even while a parent batch hides row actions', () => {
    const controller = fs.readFileSync(path.join(__dirname,
        '../../Mc.ClientUser.MP.WebSite/Controllers/DevConfigController.cs'), 'utf8');
    const detail = controller.slice(controller.indexOf('public async Task<IActionResult> AliPayCardUpgradeDetail('),
        controller.indexOf('public async Task<IActionResult> AddMalls('));
    const gate = detail.match(/ViewBag\.CanSkip\s*=([\s\S]*?);/)[1];
    assert.match(gate, /CanControl\(task, config\)/);
    assert.doesNotMatch(gate, /HasPendingBatch/, 'a transient batch cannot remove the initial modal and token');
    const failed = controller.slice(controller.indexOf('public async Task<IActionResult> FailedDetailListView('),
        controller.indexOf('public async Task<IActionResult> UpgradeDetailListView('));
    assert.match(failed, /ViewBag\.CanSkip\s*=[\s\S]*?!AliPayCardUpgradeManualSkipRules\.HasPendingBatch\(task\)/);
});

function page(query = '?taskId=7') {
    const elements = new Map();
    const tabs = ['overview', 'failed', 'details', 'logs', 'changes', 'templates', 'auth'].map(panel => ({
        id: `tab-${panel}`, classes: new Set(['devcfg-tab', ...(panel === 'overview' ? ['is-on'] : [])]),
        attrs: { 'data-panel': panel, 'aria-selected': String(panel === 'overview') }, events: {}
    }));
    const get = id => {
        if (!elements.has(id)) elements.set(id, { id, attrs: {}, classes: new Set(), events: {}, value: '' });
        return elements.get(id);
    };
    tabs.forEach(tab => elements.set(tab.id, tab));
    for (const name of ['overview', 'failed', 'details', 'logs', 'changes', 'templates', 'auth']) {
        get(name).classes.add('devcfg-panel');
        if (name !== 'overview') get(name).attrs.hidden = 'hidden';
    }
    const select = selector => {
        if (Array.isArray(selector)) return selector;
        if (typeof selector === 'object') return [selector];
        if (selector === '<div>') return [{ attrs: {}, classes: new Set(), events: {} }];
        return selector.split(',').flatMap(part => {
            part = part.trim();
            if (part[0] === '#') return [get(part.slice(1))];
            if (part.startsWith('.devcfg-tab')) {
                const panel = part.match(/data-panel=['"]?([^'"\]]+)/);
                return panel ? tabs.filter(t => t.attrs['data-panel'] === panel[1]) : tabs;
            }
            if (part === '.devcfg-panel') return [...elements.values()].filter(e => e.classes.has('devcfg-panel'));
            return [];
        });
    };
    function $(selector) {
        const items = select(selector);
        const collection = {
            length: items.length,
            each(fn) { items.forEach((item, i) => fn.call(item, i, item)); return this; },
            attr(name, value) {
                if (value === undefined) return items[0]?.attrs[name];
                items.forEach(e => e.attrs[name] = String(value)); return this;
            },
            removeAttr(name) { items.forEach(e => delete e.attrs[name]); return this; },
            prop(name, value) { return this.attr(name, value); },
            addClass(name) { items.forEach(e => e.classes.add(name)); return this; },
            removeClass(name) { items.forEach(e => e.classes.delete(name)); return this; },
            val(value) { if (value === undefined) return items[0]?.value; items.forEach(e => e.value = value); return this; },
            text(value) { if (value === undefined) return items[0]?.text; items.forEach(e => e.text = String(value)); return this; },
            html(value) { if (value === undefined) return items[0]?.html; items.forEach(e => e.html = value); return this; },
            data(name) { return items[0]?.attrs[`data-${name}`]; },
            on(name, selectorOrFn, fn) { items.forEach(e => e.events[name] = fn || selectorOrFn); return this; },
            off(filter) {
                items.forEach(e => {
                    for (const name of Object.keys(e.events)) {
                        if (!filter || name === filter || name.endsWith(filter)) delete e.events[name];
                    }
                });
                return this;
            },
            toggle(show) { return show ? this.removeAttr('hidden') : this.attr('hidden', 'hidden'); },
            focus() { return this; },
            modal(action) { return this.attr('modal', action); },
            empty() { return this.html(''); },
            replaceWith(value) { return this.html(value[0]?.html); },
            find(selector) {
                if (selector === 'input[name="__RequestVerificationToken"]') return $([get('manualSkipToken')]);
                const attribute = selector[0] === '#' ? `id="${selector.slice(1)}"` : `class="${selector.slice(1)}"`;
                const match = (items[0]?.html || '').match(new RegExp(`<div\\b([^>]*${attribute}[^>]*)>([\\s\\S]*?)</div>`));
                if (!match) return $([]);
                const attrs = {};
                for (const pair of match[1].matchAll(/([\w-]+)="([^"]*)"/g)) attrs[pair[1]] = pair[2];
                return $([{ attrs, html: match[2], classes: new Set(), events: {} }]);
            }
        };
        items.forEach((item, i) => collection[i] = item);
        return collection;
    }
    $.trim = value => (value || '').trim();
    const requests = [];
    $.ajax = options => { const request = { ...options, abort() {} }; requests.push(request); return request; };
    $.post = (url, data, success) => $.ajax({ url, data, success });
    $.get = (url, data, success) => $.ajax({ type: 'GET', url, data, success });
    const window = {
        location: new URL(`https://example.test/DevConfig/AliPayCardUpgradeDetail${query}`),
        history: { replaceState(state, title, url) {
            const reload = window.location.reload;
            window.location = new URL(url, window.location);
            window.location.reload = reload;
        } }
    };
    const confirmations = [];
    const alerts = [];
    let accepted = true;
    let reloads = 0;
    window.location.reload = () => reloads++;
    const context = vm.createContext({ $, window, URL, alert(message) { alerts.push(message); },
        confirm(message) { confirmations.push(message); return accepted; } });
    vm.runInContext(source, context);
    const fire = (id, event, extra = {}) => {
        const element = get(id);
        for (const [name, handler] of Object.entries(element.events)) {
            if (name.split('.')[0] === event) handler.call(element, { preventDefault() {}, ...extra });
        }
    };
    const complete = (request, count = 1, html = '<table></table>', hasNext = null) => {
        request.success(html, 'success', { getResponseHeader(name) {
            if (name === 'X-Page-Document-Count') return String(count);
            if (name === 'X-Page-Has-Next') return hasNext;
            return null;
        } });
        request.complete?.();
    };
    return { module: context.UpgradeList, window, tabs, get, requests, fire, complete, confirmations, alerts,
        accept(value) { accepted = value; }, reloads() { return reloads; } };
}

test('rollback and its retries use one POST endpoint and explain card number and current grade retention', () => {
    for (const status of [21, 22, 90, 40, 41]) {
        const p = page();
        p.module.rollback('9007199254740993', status);
        assert.match(p.confirmations[0], /保留.*卡号/);
        assert.match(p.confirmations[0], /当前等级/);
        assert.match(p.confirmations[0], /3\.0/);
        assert.equal(p.requests[0].type, 'POST');
        assert.equal(p.requests[0].url, '/DevConfig/Rollback');
        assert.equal(p.requests[0].data.taskId, '9007199254740993');
    }
});

function openManualSkip(p, detailId = '9007199254740993') {
    p.get('manualSkipToken').value = 'server-token';
    const handler = p.get('failed').events['click.manualSkip'];
    assert.equal(typeof handler, 'function', 'failed rows must bind a separate manual skip event');
    handler.call({ attrs: { 'data-skip-detail-id': detailId } }, { preventDefault() {} });
    return p.requests.at(-1);
}

function readyManualSkip(p, detailId) {
    const request = openManualSkip(p, detailId);
    p.complete(request, 1, '<section>用户 502 · card-ref · 原失败错误</section>');
}

test('manual skip loads detail context with string identifiers before enabling confirmation', () => {
    const p = page();
    p.module.loadDetail('9007199254740995', '10008');
    const request = openManualSkip(p);
    assert.equal(typeof p.get('failed').events['click.upgrade'], 'function');
    assert.equal(request.url, '/DevConfig/UpgradeDetailView');
    assert.equal(request.data.taskId, '9007199254740995');
    assert.equal(request.data.detailId, '9007199254740993');
    assert.equal(p.get('btnManualSkipConfirm').attrs.disabled, 'true');
    p.get('manualSkipReason').value = '已确认';
    p.fire('manualSkipForm', 'submit');
    assert.equal(p.requests.length, 1);
    p.complete(request, 1, '<section>原失败错误</section>');
    assert.match(p.get('manualSkipDetailBody').html, /原失败错误/);
    assert.equal(p.get('btnManualSkipConfirm').attrs.disabled, 'false');
});

test('manual skip validates the trimmed reason from one to five hundred characters', () => {
    const p = page();
    p.module.loadDetail('7', '10008');
    readyManualSkip(p);
    for (const reason of ['', '  \n\t ', 'x'.repeat(501)]) {
        p.get('manualSkipReason').value = reason;
        p.fire('manualSkipForm', 'submit');
        assert.equal(p.requests.length, 1);
        assert.match(p.get('manualSkipError').text, /1.*500/);
    }
    p.get('manualSkipReason').value = `  ${'x'.repeat(500)}  `;
    p.fire('manualSkipForm', 'submit');
    assert.equal(p.requests[1].data.reason.length, 500);
});

test('manual skip sends one authenticated POST and prevents duplicate submission', () => {
    const p = page();
    p.module.loadDetail('9007199254740995', '10008');
    readyManualSkip(p);
    p.get('manualSkipReason').value = '  人工确认  ';
    p.fire('manualSkipForm', 'submit');
    p.fire('manualSkipForm', 'submit');
    const request = p.requests[1];
    assert.equal(p.requests.length, 2);
    assert.equal(request.url, '/DevConfig/SkipFailedDetail');
    assert.equal(request.type, 'POST');
    assert.equal(request.data.taskId, '9007199254740995');
    assert.equal(request.data.detailId, '9007199254740993');
    assert.equal(request.data.reason, '人工确认');
    assert.equal(request.data.__RequestVerificationToken, 'server-token');
    assert.equal(request.data.operatorId, undefined);
    assert.equal(request.data.operatorName, undefined);
    assert.equal(p.get('btnManualSkipConfirm').attrs.disabled, 'true');
    let prevented = false;
    p.fire('manualSkipModal', 'hide', { preventDefault() { prevented = true; } });
    assert.equal(prevented, true);
});

test('manual skip cannot submit without the page antiforgery token', () => {
    const p = page();
    p.module.loadDetail('7', '10008');
    readyManualSkip(p);
    p.get('manualSkipToken').value = '';
    p.get('manualSkipReason').value = '原因';
    p.fire('manualSkipForm', 'submit');
    assert.equal(p.requests.length, 1);
    assert.match(p.get('manualSkipError').text, /刷新/);
});

test('manual skip retains the reason and displays server refusal as text for a retry', () => {
    const p = page();
    p.module.loadDetail('7', '10008');
    readyManualSkip(p);
    p.get('manualSkipReason').value = '确认原因';
    p.fire('manualSkipForm', 'submit');
    const rejected = p.requests[1];
    rejected.success({ success: false, err: '<script>租约冲突</script>' });
    rejected.complete();
    assert.equal(p.get('manualSkipError').text, '<script>租约冲突</script>');
    assert.equal(p.get('manualSkipError').html, undefined);
    assert.equal(p.get('manualSkipReason').value, '确认原因');
    assert.equal(p.get('btnManualSkipConfirm').attrs.disabled, 'false');
    p.fire('manualSkipForm', 'submit');
    assert.equal(p.requests.at(-1).url, '/DevConfig/SkipFailedDetail');
    assert.equal(p.requests.at(-1).data.reason, '确认原因');
});

test('manual skip network failure allows retry and context failure prevents submission', () => {
    const p = page();
    p.module.loadDetail('7', '10008');
    const context = openManualSkip(p);
    context.error({ status: 500 }, 'error');
    context.complete();
    p.get('manualSkipReason').value = '原因';
    p.fire('manualSkipForm', 'submit');
    assert.equal(p.requests.length, 1);
    readyManualSkip(p);
    p.get('manualSkipReason').value = '原因';
    p.fire('manualSkipForm', 'submit');
    const request = p.requests.at(-1);
    request.error({ status: 500 }, 'error');
    request.complete();
    assert.equal(p.get('btnManualSkipConfirm').attrs.disabled, 'false');
    assert.match(p.get('manualSkipError').text, /重试/);
    p.fire('manualSkipForm', 'submit');
    assert.equal(p.requests.at(-1).url, '/DevConfig/SkipFailedDetail');
});

for (const status of [20, 21, 22]) {
    test(`manual skip refreshes loaded lists and overview while preserving task status ${status}`, () => {
        const p = page('?taskId=7&tab=failed');
        p.module.loadDetail('7', '10008');
        p.complete(p.requests[0], 10);
        p.module.failedPage(1);
        p.complete(p.requests[1], 1);
        p.fire('tab-details', 'click');
        p.complete(p.requests[2], 10);
        p.module.detailPage(1);
        p.complete(p.requests[3], 2);
        p.fire('tab-logs', 'click');
        p.complete(p.requests[4], 1);
        readyManualSkip(p);
        p.get('manualSkipReason').value = '原因';
        p.fire('manualSkipForm', 'submit');
        const request = p.requests.at(-1);
        const start = p.requests.length;
        request.success({ success: true, msg: '已人工跳过，统计和升级日志等待周期归集；失败或暂停任务需手动恢复。' });
        request.complete();
        const refresh = p.requests.slice(start);
        assert.equal(p.get('manualSkipModal').attrs.modal, 'hide');
        assert.equal(refresh.length, 4);
        const failed = refresh.find(r => r.url === '/DevConfig/FailedDetailListView');
        const details = refresh.find(r => r.url === '/DevConfig/UpgradeDetailListView');
        assert.equal(failed.data.pageIndex, 2);
        assert.equal(details.data.pageIndex, 2);
        p.complete(failed, 0);
        assert.equal(p.requests.at(-1).data.pageIndex, 1);
        const overview = refresh.find(r => r.url === '/DevConfig/AliPayCardUpgradeDetail');
        assert.equal(overview.data.taskId, '7');
        overview.success(`<div class="devcfg-head" data-task-status="${status}">当前状态 ${status}</div><div id="overviewSummary">失败 0 · 跳过 1</div>`);
        assert.match(p.get('overviewSummary').html, /失败 0 · 跳过 1/);
        assert.match(p.get('manualSkipResult').text, /统计和升级日志等待周期归集/);
        if (status === 21 || status === 22) assert.match(p.get('manualSkipResult').text, /手动恢复/);
        assert.equal(p.reloads(), 0);
        assert.equal(p.requests.some(r => r.url === '/DevConfig/Start'), false);
    });
}

test('manual skip refreshes failures but keeps unseen lists lazy', () => {
    const p = page();
    p.module.loadDetail('7', '10008');
    readyManualSkip(p);
    p.get('manualSkipReason').value = '原因';
    p.fire('manualSkipForm', 'submit');
    const request = p.requests.at(-1);
    const start = p.requests.length;
    request.success({ success: true });
    request.complete();
    assert.deepEqual(p.requests.slice(start).map(r => r.url).sort(),
        ['/DevConfig/AliPayCardUpgradeDetail', '/DevConfig/FailedDetailListView']);
});

test('manual skip ignores obsolete context responses after closing or selecting another row', () => {
    const p = page();
    p.module.loadDetail('7', '10008');
    const old = openManualSkip(p, '11');
    const current = openManualSkip(p, '12');
    p.complete(current, 1, 'detail 12');
    p.complete(old, 1, 'detail 11');
    assert.equal(p.get('manualSkipDetailBody').html, 'detail 12');
    p.fire('manualSkipModal', 'hidden');
    p.complete(current, 1, 'late context');
    assert.equal(p.get('manualSkipDetailBody').html, 'detail 12');
    p.get('manualSkipReason').value = '原因';
    p.fire('manualSkipForm', 'submit');
    assert.equal(p.requests.length, 2);
});

test('manual skip success stays visible when overview refresh fails and errors are displayed as text', () => {
    const p = page();
    p.module.loadDetail('7', '10008');
    readyManualSkip(p);
    p.get('manualSkipReason').value = '原因';
    p.fire('manualSkipForm', 'submit');
    p.requests.at(-1).success({ success: true, msg: '<script>已人工跳过</script>' });
    const overview = p.requests.at(-1);
    overview.error({ status: 500 }, 'error');
    assert.match(p.get('manualSkipResult').text, /已人工跳过.*概览刷新失败/);
    assert.equal(p.get('manualSkipResult').html, undefined);
});

test('an obsolete manual skip response cannot refresh or change a newly opened task', () => {
    const p = page();
    p.module.loadDetail('7', '10008');
    readyManualSkip(p);
    p.get('manualSkipReason').value = '原因';
    p.fire('manualSkipForm', 'submit');
    const pending = p.requests.at(-1);
    p.module.loadDetail('8', '10009');
    const count = p.requests.length;
    pending.success({ success: true });
    pending.complete();
    assert.equal(p.requests.length, count);
    assert.equal(p.get('manualSkipResult').text, undefined);
});

test('a lost manual skip POST completion never overwrites a newly opened confirmation', () => {
    const p = page();
    p.module.loadDetail('7', '10008');
    readyManualSkip(p, '11');
    p.get('manualSkipReason').value = '原因';
    p.fire('manualSkipForm', 'submit');
    const pending = p.requests.at(-1);
    pending.success({ success: true });
    p.fire('manualSkipModal', 'hidden');
    const next = openManualSkip(p, '12');
    pending.complete();
    assert.equal(p.get('btnManualSkipConfirm').attrs.disabled, 'true');
    assert.equal(p.get('manualSkipReason').attrs.disabled, 'false');
    p.complete(next, 1, 'detail 12');
    assert.equal(p.get('btnManualSkipConfirm').attrs.disabled, 'false');
});

test('declining rollback confirmation leaves the task untouched', () => {
    const p = page();
    p.accept(false);
    p.module.rollback('81', 21);
    assert.equal(p.requests.length, 0);
});

test('rollback reloads a detail page after success and shows the server error on refusal', () => {
    const p = page();
    p.module.loadDetail('81', '10008');
    p.module.rollback('81', 41);
    p.requests[0].success({ success: false, err: '商场已是3.1版本' });
    assert.equal(p.reloads(), 0);
    assert.match(p.alerts[0], /3\.1/);
    p.module.rollback('81', 41);
    p.requests[1].success({ success: true });
    assert.equal(p.reloads(), 1);
});

test('cancel confirmation preserves applied cards and never asks to clean their template', () => {
    const p = page();
    p.module.cancel('81', false);
    assert.doesNotMatch(p.confirmations[0], /人工清理|删除.*模板/);
    assert.match(p.confirmations[0], /已更新.*卡.*保留/);
    assert.match(p.confirmations[0], /回滚/);
});

test('rollback filter survives refresh and paging alongside the original upgrade filter', () => {
    const p = page('?taskId=81&tab=details&userId=9007199254740993&detailStatus=success&rollbackStatus=failed');
    p.module.loadDetail('81', '10008');
    assert.equal(p.get('ddlRollbackStatus').value, 'failed');
    assert.equal(p.requests[0].data.status, 'success');
    assert.equal(p.requests[0].data.rollbackStatus, 'failed');
    p.complete(p.requests[0], 10);
    p.module.detailPage(1);
    assert.equal(p.requests[1].data.pageIndex, 2);
    assert.equal(p.requests[1].data.rollbackStatus, 'failed');
    assert.equal(p.window.location.searchParams.get('rollbackStatus'), 'failed');
    p.fire('btnDetailReset', 'click');
    assert.equal(p.requests[2].data.rollbackStatus, '');
    assert.equal(p.window.location.searchParams.get('rollbackStatus'), null);
});

test('invalid rollback filter is cleared instead of silently selecting another outcome', () => {
    const p = page('?taskId=81&tab=details&rollbackStatus=processing');
    p.module.loadDetail('81', '10008');
    assert.equal(p.requests[0].data.rollbackStatus, '');
    assert.equal(p.window.location.searchParams.get('rollbackStatus'), null);
});

for (const [panel, action] of [['failed', 'failedPage'], ['details', 'detailPage'], ['logs', 'logPage'],
    ['changes', 'changePage'], ['templates', 'templatePage']]) {
    test(`${panel} enables the next page for ten records and retains its page when switching tabs`, () => {
        const p = page(`?taskId=7&tab=${panel}`);
        p.module.loadDetail('7', '10008');
        p.complete(p.requests[0], 10);
        assert.equal(p.get(`${panel}Next`).attrs.disabled, 'false');
        assert.match(p.get(`${panel}Count`).text, /每页 10/);
        p.module[action](1);
        assert.equal(p.requests[1].data.pageIndex, 2);
        p.complete(p.requests[1], 3);
        assert.equal(p.get(`${panel}Previous`).attrs.disabled, 'false');
        assert.equal(p.get(`${panel}Next`).attrs.disabled, 'true');
        p.fire(`tab-${panel === 'logs' ? 'details' : 'logs'}`, 'click');
        p.complete(p.requests[2]);
        p.fire(`tab-${panel}`, 'click');
        assert.equal(p.get(`${panel}Page`).text, '2');
        assert.equal(p.requests.length, 3);
    });

    test(`${panel} disables the next page when exactly ten records are the last page`, () => {
        const p = page(`?taskId=7&tab=${panel}`);
        p.module.loadDetail('7', '10008');
        p.complete(p.requests[0], 10, '<table></table>', 'false');
        assert.equal(p.get(`${panel}Next`).attrs.disabled, 'true');
        p.complete(p.requests[0], 10, '<table></table>', 'true');
        assert.equal(p.get(`${panel}Next`).attrs.disabled, 'false');
    });
}

test('a failed detail search retries from page one with its new filters', () => {
    const p = page('?taskId=7&tab=details');
    p.module.loadDetail('7', '10008');
    p.complete(p.requests[0], 10);
    p.module.detailPage(1);
    p.complete(p.requests[1], 10);
    p.get('txtDetailUserId').value = '502';
    p.fire('detailSearch', 'submit');
    p.requests[2].error({ status: 500 }, 'error');
    p.requests[2].complete();
    p.fire('tab-details', 'click');
    assert.equal(p.requests[3].data.pageIndex, 1);
    assert.equal(p.requests[3].data.userId, '502');
    assert.equal(p.get('detailsPrevious').attrs.disabled, 'true');
});

test('refresh restores the selected log tab from the URL', () => {
    const p = page('?taskId=7&tab=logs');
    p.module.loadDetail('7', '10008');
    assert.equal(p.get('tab-logs').attrs['aria-selected'], 'true');
    assert.equal(p.get('logs').attrs.hidden, undefined);
    assert.equal(p.get('failed').attrs.hidden, 'hidden');
});

test('switching tabs preserves task and unrelated URL parameters', () => {
    const p = page('?taskId=7&other=kept');
    p.module.loadDetail('7', '10008');
    p.fire('tab-changes', 'click');
    assert.equal(p.window.location.searchParams.get('tab'), 'changes');
    assert.equal(p.window.location.searchParams.get('taskId'), '7');
    assert.equal(p.window.location.searchParams.get('other'), 'kept');
});

test('missing and unrecognized tabs open the overview without fetching a list', () => {
    for (const query of ['?taskId=7', '?taskId=7&tab=unknown', '?taskId=7&tab=overview']) {
        const p = page(query);
        p.module.loadDetail('7', '10008');
        assert.equal(p.get('tab-overview').attrs['aria-selected'], 'true');
        assert.equal(p.get('overview').attrs.hidden, undefined);
        assert.equal(p.get('failed').attrs.hidden, 'hidden');
        assert.equal(p.get('btnRetry').attrs.hidden, 'hidden');
        assert.equal(p.requests.length, 0);
        assert.equal(p.window.location.searchParams.get('tab'), 'overview');
    }
});

test('only the active tab is fetched and repeat visits reuse its contents', () => {
    const p = page('?taskId=7&tab=logs');
    p.module.loadDetail('7', '10008');
    assert.equal(p.requests.length, 1);
    assert.equal(p.requests[0].url, '/DevConfig/UpgradeLogListView');
    p.complete(p.requests[0]);
    p.fire('tab-changes', 'click');
    p.complete(p.requests[1]);
    p.fire('tab-logs', 'click');
    assert.equal(p.requests.length, 2);
});

test('user ID and status survive refresh and are kept when paging', () => {
    const p = page('?taskId=7&tab=details&userId=9007199254740993&detailStatus=failed');
    p.module.loadDetail('7', '10008');
    assert.equal(p.get('txtDetailUserId').value, '9007199254740993');
    assert.equal(p.requests[0].data.userId, '9007199254740993');
    assert.equal(p.requests[0].data.status, 'failed');
    p.complete(p.requests[0], 10);
    p.module.detailPage(1);
    assert.equal(p.requests[1].data.userId, '9007199254740993');
    assert.equal(p.requests[1].data.status, 'failed');
    assert.equal(p.requests[1].data.pageIndex, 2);
});

test('search starts at page one and reset clears both filters', () => {
    const p = page('?taskId=7&tab=details');
    p.module.loadDetail('7', '10008');
    p.complete(p.requests[0], 10);
    p.module.detailPage(1);
    p.complete(p.requests[1], 10);
    p.get('txtDetailUserId').value = '502';
    p.get('ddlDetailStatus').value = 'success';
    p.fire('detailSearch', 'submit');
    assert.equal(p.requests[2].data.pageIndex, 1);
    assert.equal(p.requests[2].data.userId, '502');
    assert.equal(p.window.location.searchParams.get('userId'), '502');
    p.fire('btnDetailReset', 'click');
    assert.equal(p.requests[3].data.userId, '');
    assert.equal(p.requests[3].data.status, '');
    assert.equal(p.window.location.searchParams.get('userId'), null);
});

test('a slower old search response cannot overwrite the current results', () => {
    const p = page('?taskId=7&tab=details');
    p.module.loadDetail('7', '10008');
    p.get('txtDetailUserId').value = '502';
    p.fire('detailSearch', 'submit');
    p.complete(p.requests[1], 1, 'current');
    p.complete(p.requests[0], 10, 'stale');
    assert.equal(p.get('detailList').html, 'current');
});

test('empty next page returns to the last nonempty page with the same filters', () => {
    const p = page('?taskId=7&tab=details&userId=502');
    p.module.loadDetail('7', '10008');
    p.complete(p.requests[0], 10);
    p.module.detailPage(1);
    p.complete(p.requests[1], 0);
    assert.equal(p.requests[2].data.pageIndex, 1);
    assert.equal(p.requests[2].data.userId, '502');
});

test('opening a different task clears the old cache and ignores its in-flight response', () => {
    const p = page('?taskId=7&tab=details');
    p.module.loadDetail('7', '10008');
    p.module.loadDetail('8', '10009');
    assert.equal(p.requests[1].data.taskId, '8');
    p.complete(p.requests[1], 1, 'new task');
    p.complete(p.requests[0], 10, 'old task');
    assert.equal(p.get('detailList').html, 'new task');
});

test('keyboard navigation selects adjacent tabs and updates the saved tab', () => {
    const p = page('?taskId=7&tab=details');
    p.module.loadDetail('7', '10008');
    p.fire('tab-details', 'keydown', { which: 39 });
    assert.equal(p.get('tab-logs').attrs['aria-selected'], 'true');
    assert.equal(p.get('tab-logs').attrs.tabindex, '0');
    assert.equal(p.window.location.searchParams.get('tab'), 'logs');
});

test('validation failures show an error and allow retrying the active tab', () => {
    const p = page('?taskId=7&tab=details&userId=bad');
    p.module.loadDetail('7', '10008');
    p.requests[0].error({ status: 400 }, 'error');
    p.requests[0].complete();
    assert.match(p.get('detailsError').text, /有效的用户 ID/);
    assert.equal(p.get('detailsError').attrs.hidden, undefined);
    p.fire('tab-details', 'click');
    assert.equal(p.requests.length, 2);
});

test('each detail request includes its task and preserves large detail IDs', () => {
    const p = page('?taskId=7&tab=details');
    p.module.loadDetail('7', '10008');
    const button = { attrs: { 'data-detail-id': '9007199254740993' } };
    p.get('details').events['click.upgrade'].call(button);
    assert.equal(p.requests[1].url, '/DevConfig/UpgradeDetailView');
    assert.equal(p.requests[1].data.taskId, '7');
    assert.equal(p.requests[1].data.detailId, '9007199254740993');
});

test('a previous detail response cannot overwrite the newly selected record', () => {
    const p = page('?taskId=7&tab=details');
    p.module.loadDetail('7', '10008');
    const open = id => p.get('details').events['click.upgrade'].call({ attrs: { 'data-detail-id': id } });
    open('11');
    open('12');
    p.complete(p.requests[2], 1, 'detail 12');
    p.complete(p.requests[1], 1, 'detail 11');
    assert.equal(p.get('upgradeDetailBody').html, 'detail 12');
});

test('the template tab and version filter survive refresh and load only this task', () => {
    const p = page('?taskId=7&tab=templates&templateVersion=31');
    p.module.loadDetail('7', '10008');
    assert.equal(p.get('tab-templates').attrs['aria-selected'], 'true');
    assert.equal(p.get('templates').attrs.hidden, undefined);
    assert.equal(p.get('ddlTemplateVersion').value, '31');
    assert.equal(p.requests.length, 1);
    assert.equal(p.requests[0].url, '/DevConfig/AliPayCardTemplateListView');
    assert.equal(p.requests[0].data.taskId, '7');
    assert.equal(p.requests[0].data.version, '31');
});

test('changing template versions resets paging and preserves the filter on later pages', () => {
    const p = page('?taskId=7&tab=templates&other=kept');
    p.module.loadDetail('7', '10008');
    p.complete(p.requests[0], 10);
    p.module.templatePage(1);
    p.complete(p.requests[1], 10);
    p.get('ddlTemplateVersion').value = '30';
    p.fire('ddlTemplateVersion', 'change');
    assert.equal(p.requests[2].data.pageIndex, 1);
    assert.equal(p.requests[2].data.version, '30');
    assert.equal(p.window.location.searchParams.get('templateVersion'), '30');
    assert.equal(p.window.location.searchParams.get('other'), 'kept');
    p.complete(p.requests[2], 10);
    p.module.templatePage(1);
    assert.equal(p.requests[3].data.pageIndex, 2);
    assert.equal(p.requests[3].data.version, '30');
});

test('a slower previous template response cannot overwrite the selected version', () => {
    const p = page('?taskId=7&tab=templates');
    p.module.loadDetail('7', '10008');
    p.get('ddlTemplateVersion').value = '31';
    p.fire('ddlTemplateVersion', 'change');
    p.complete(p.requests[1], 1, '3.1 templates');
    p.complete(p.requests[0], 10, 'all templates');
    assert.equal(p.get('templateList').html, '3.1 templates');
});

test('clearing or invalidating the template version returns to all saved versions', () => {
    const p = page('?taskId=7&tab=templates&templateVersion=invalid');
    p.module.loadDetail('7', '10008');
    assert.equal(p.requests[0].data.version, '');
    assert.equal(p.window.location.searchParams.get('templateVersion'), null);
    p.complete(p.requests[0]);
    p.get('ddlTemplateVersion').value = 'other';
    p.fire('ddlTemplateVersion', 'change');
    assert.equal(p.requests[1].data.version, 'other');
    p.complete(p.requests[1]);
    p.get('ddlTemplateVersion').value = '';
    p.fire('templateSearch', 'submit');
    assert.equal(p.requests[2].data.version, '');
    assert.equal(p.window.location.searchParams.get('templateVersion'), null);
});

test('a failed version change retries from page one instead of reusing the old page', () => {
    const p = page('?taskId=7&tab=templates');
    p.module.loadDetail('7', '10008');
    p.complete(p.requests[0], 10);
    p.module.templatePage(1);
    p.complete(p.requests[1], 10);
    p.module.templatePage(1);
    p.complete(p.requests[2], 10);
    p.get('ddlTemplateVersion').value = '31';
    p.fire('ddlTemplateVersion', 'change');
    p.requests[3].error({ status: 500 }, 'error');
    p.requests[3].complete();
    assert.equal(p.get('templatesPage').text, '1');
    assert.equal(p.get('templatesPrevious').attrs.disabled, 'true');
    p.fire('tab-templates', 'click');
    assert.equal(p.requests[4].data.pageIndex, 1);
    assert.equal(p.requests[4].data.version, '31');
});

test('authorization is loaded on demand for the current task and restored from the URL', () => {
    const p = page('?taskId=7&tab=auth');
    p.module.loadDetail('7', '10008');
    assert.equal(p.get('tab-auth').attrs['aria-selected'], 'true');
    assert.equal(p.get('auth').attrs.hidden, undefined);
    assert.equal(p.requests.length, 1);
    assert.equal(p.requests[0].url, '/DevConfig/AliPayAppAuthListView');
    assert.equal(p.requests[0].data.taskId, '7');
    assert.equal(p.requests[0].data.mallId, undefined);
    assert.equal(p.requests[0].data.pageIndex, undefined);
    p.complete(p.requests[0], 1, 'authorization');
    assert.equal(p.get('authList').html, 'authorization');
    assert.match(p.get('authCount').text, /已获取/);
    p.fire('tab-templates', 'click');
    p.complete(p.requests[1]);
    p.fire('tab-auth', 'click');
    assert.equal(p.requests.length, 2);
});

test('authorization refresh clears stale data and ignores the previous request', () => {
    const p = page('?taskId=7&tab=auth');
    p.module.loadDetail('7', '10008');
    p.complete(p.requests[0], 1, 'old authorization');
    p.fire('btnAuthRefresh', 'click');
    assert.equal(p.get('authList').html, '');
    p.fire('btnAuthRefresh', 'click');
    p.complete(p.requests[2], 1, 'current authorization');
    p.complete(p.requests[1], 1, 'stale authorization');
    assert.equal(p.get('authList').html, 'current authorization');
    assert.equal(p.get('auth').attrs['aria-busy'], 'false');
});

test('an OP authorization failure is displayed and can be retried', () => {
    const p = page('?taskId=7&tab=auth');
    p.module.loadDetail('7', '10008');
    p.complete(p.requests[0], 0, { success: false, err: 'OP 授权信息查询失败，请刷新重试。' });
    assert.match(p.get('authError').text, /OP 授权信息查询失败/);
    assert.equal(p.get('authError').attrs.hidden, undefined);
    p.fire('tab-auth', 'click');
    assert.equal(p.requests[1].url, '/DevConfig/AliPayAppAuthListView');
    p.complete(p.requests[1], 1, 'authorization');
    assert.equal(p.get('authError').attrs.hidden, 'hidden');
});

test('opening another task clears authorization from the previous mall even when OP fails', () => {
    const p = page('?taskId=7&tab=auth');
    p.module.loadDetail('7', '10008');
    p.complete(p.requests[0], 1, 'mall 10008 authorization');
    p.module.loadDetail('8', '10009');
    p.complete(p.requests[1], 0, { success: false, err: 'OP 查询失败' });
    assert.equal(p.get('authList').html, '');
    assert.equal(p.requests[1].data.taskId, '8');
});
