const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const source = fs.readFileSync(path.join(__dirname, '../../Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/memberreimplementation/list.js'), 'utf8');

function page() {
    const elements = new Map(), handlers = new Map(), requests = [];
    const get = id => {
        if (!elements.has(id)) elements.set(id, { id, value: '', text: '', html: '', attrs: {}, props: {} });
        return elements.get(id);
    };
    function $(selector) {
        const items = typeof selector === 'object' ? [selector] : selector.split(',').map(s => get(s.trim()));
        return {
            length: items.length,
            val(v) { if (v === undefined) return items[0].value; items.forEach(e => e.value = v); return this; },
            text(v) { if (v === undefined) return items[0].text; items.forEach(e => e.text = v); return this; },
            html(v) { if (v === undefined) return items[0].html; items.forEach(e => e.html = v); return this; },
            prop(k, v) { if (v === undefined) return items[0].props[k]; items.forEach(e => e.props[k] = v); return this; },
            attr(k, v) { if (v === undefined) return items[0].attrs[k]; items.forEach(e => e.attrs[k] = v); return this; },
            empty() { items.forEach(e => { e.html = ''; e.value = ''; }); return this; },
            append() { return this; },
            on(event, target, fn) { handlers.set(event.split('.')[0] + ':' + target, fn); return this; },
            off() { return this; },
            modal(action) { items.forEach(e => e.modal = action); return this; }
        };
    }
    $.trim = v => String(v || '').trim();
    $.each = (items, fn) => items.forEach((item, index) => fn(index, item));
    $.ajax = options => {
        const done = [], fail = [], always = [];
        const request = {
            ...options,
            done(fn) { done.push(fn); return this; }, fail(fn) { fail.push(fn); return this; }, always(fn) { always.push(fn); return this; },
            resolve(value) { done.forEach(fn => fn(value)); always.forEach(fn => fn()); },
            reject(value = {}) { fail.forEach(fn => fn(value)); always.forEach(fn => fn()); },
            abort() { this.aborted = true; this.reject({ statusText: 'abort' }); }
        };
        requests.push(request); return request;
    };
    const context = vm.createContext({ $, document: {}, setInterval() { return 1; }, clearInterval() {} });
    vm.runInContext(source, context);
    context.MemberReimplementation.init();
    get('#reimplementationMall').value = '10435';
    get('#reimplementationToken input').value = 'csrf';
    const fire = (event, selector, attrs = {}) => handlers.get(event + ':' + selector).call({ attrs }, { preventDefault() {} });
    const preview = (operation = '2') => {
        fire('click', '.reimplementation-preview', { 'data-operation': operation });
        requests.at(-1).resolve({ success: true, token: 'signed-preview', confirmation: '测试项目（10435）', operation: '微信步骤2', counts: [3, 4, 5], expiresAtUtc: '2026-11-09T13:30:00Z' });
    };
    const fill = () => {
        get('#reimplementationConfirmation').value = '测试项目（10435）';
        get('#reimplementationReason').value = '重新实施';
        get('#reimplementationAcknowledged').props.checked = true;
    };
    return { get, fire, requests, preview, fill };
}

test('requires explicit project selection before preview', () => {
    const p = page(); p.get('#reimplementationMall').value = '';
    p.fire('click', '.reimplementation-preview', { 'data-operation': '1' });
    assert.equal(p.requests.length, 0);
    assert.match(p.get('#reimplementationMessage').text, /选择项目/);
});

test('all three actions carry their independent operation and chosen MallID', () => {
    for (const operation of ['1', '2', '3']) {
        const p = page(); p.preview(operation);
        assert.equal(p.requests[0].data.mallId, '10435');
        assert.equal(p.requests[0].data.operation, operation);
        assert.equal(p.requests.length, 1);
    }
});

test('confirmation gates writes and successful submit carries signed preview and antiforgery token', () => {
    const p = page(); p.preview();
    p.fire('submit', '#reimplementationConfirmForm');
    assert.equal(p.requests.length, 1);
    p.fill(); p.get('#reimplementationConfirmation').value = '10435';
    p.fire('submit', '#reimplementationConfirmForm'); assert.equal(p.requests.length, 1);
    p.fill(); p.fire('submit', '#reimplementationConfirmForm');
    const request = p.requests.at(-1);
    assert.equal(request.url, '/MemberReimplementation/Start');
    assert.equal(request.data.token, 'signed-preview');
    assert.equal(request.data.__RequestVerificationToken, 'csrf');
    assert.equal(request.data.confirmation, '测试项目（10435）');
    assert.equal(request.data.acknowledged, true);
    p.fire('submit', '#reimplementationConfirmForm'); assert.equal(p.requests.length, 2);
});

test('uncertain submit failure preserves preview ID for idempotent retry', () => {
    const p = page(); p.preview(); p.fill(); p.fire('submit', '#reimplementationConfirmForm');
    p.requests.at(-1).reject();
    p.fire('submit', '#reimplementationConfirmForm');
    assert.equal(p.requests.at(-1).data.token, 'signed-preview');
    assert.equal(p.requests.length, 3);
});

test('preview opens confirmation and shows the Beijing expiry time', () => {
    const p = page(); p.fire('click', '.reimplementation-preview', { 'data-operation': '3' });
    p.requests.at(-1).resolve({ success: true, confirmation: '测试项目（10435）', counts: [1, 2, 3], expiresAtUtc: '2026-11-09T13:30:00Z' });
    assert.equal(p.get('#reimplementationSubmit').props.disabled, false);
    assert.equal(p.get('#reimplementationConfirmError').text, '');
    assert.match(p.get('#reimplementationExpiry').text, /2026-11-09 21:30/);
    assert.match(p.get('#reimplementationExpiry').text, /北京/);
});

test('late preview cannot confirm a newly selected project', () => {
    const p = page(); p.fire('click', '.reimplementation-preview', { 'data-operation': '3' });
    const request = p.requests.at(-1);
    p.get('#reimplementationMall').value = '10436'; p.fire('change', '#reimplementationMall');
    request.resolve({ success: true, token: 'old', confirmation: '旧项目（10435）', counts: [1, 2, 3] });
    assert.equal(p.get('#reimplementationConfirm').modal, undefined);
});

test('resume and cancel use task IDs and require a fresh project confirmation', () => {
    for (const action of ['Resume', 'Cancel']) {
        const p = page();
        p.fire('click', '.reimplementation-control', { 'data-action': action, 'data-id': 'task-id', 'data-confirmation': '测试项目（10435）', 'data-operation': '微信步骤1' });
        p.fire('submit', '#reimplementationConfirmForm'); assert.equal(p.requests.length, 0);
        p.fill(); p.fire('submit', '#reimplementationConfirmForm');
        assert.equal(p.requests[0].url, '/MemberReimplementation/' + action);
        assert.equal(p.requests[0].data.taskId, 'task-id');
        assert.equal(p.requests[0].data.__RequestVerificationToken, 'csrf');
    }
});

test('half-width parentheses and surrounding spaces satisfy project confirmation', () => {
    const p = page(); p.preview();
    p.fill(); p.get('#reimplementationConfirmation').value = ' 测试项目 ( 10435 ) ';
    p.fire('submit', '#reimplementationConfirmForm');
    assert.equal(p.requests.at(-1).url, '/MemberReimplementation/Start');
});

test('antiforgery rejection asks the operator to refresh and preview again', () => {
    const p = page(); p.preview(); p.fill(); p.fire('submit', '#reimplementationConfirmForm');
    p.requests.at(-1).reject({ status: 400 });
    assert.match(p.get('#reimplementationConfirmError').text, /刷新页面后重新预览/);
});

test('authorization rejection explains the missing tool permission', () => {
    const p = page(); p.preview(); p.fill(); p.fire('submit', '#reimplementationConfirmForm');
    p.requests.at(-1).reject({ status: 403 });
    assert.match(p.get('#reimplementationConfirmError').text, /研发工具权限/);
});

test('plain text list errors are shown instead of a generic failure', () => {
    const p = page();
    p.fire('change', '#reimplementationMall');
    p.requests.at(-1).reject({ status: 500, responseText: '执行记录加载失败，请稍后重试' });
    assert.equal(p.get('#reimplementationMessage').text, '执行记录加载失败，请稍后重试');
});
