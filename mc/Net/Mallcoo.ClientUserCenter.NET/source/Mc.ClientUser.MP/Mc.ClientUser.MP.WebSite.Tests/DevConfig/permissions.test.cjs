const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const { test } = require('node:test');

const website = path.join(__dirname, '../../Mc.ClientUser.MP.WebSite');
const scriptPath = path.join(website, 'wwwroot/assets/scripts/devconfig/permissions.js');
const source = fs.existsSync(scriptPath) ? fs.readFileSync(scriptPath, 'utf8') : '';

function page() {
    const elements = new Map();
    const requests = [];
    const tips = [];
    const get = id => {
        if (!elements.has(id)) elements.set(id, {
            id, attrs: {}, props: {}, events: [], value: '', text: '', html: '', classes: new Set()
        });
        return elements.get(id);
    };
    get('permissionToken').value = 'anti-forgery-token';
    get('permissionToolUpgrade').value = 'AliPayCardUpgrade';
    get('permissionPageData').attrs = { 'data-page-index': '1', 'data-has-next-page': 'false', 'data-count': '1' };
    const select = selector => {
        if (Array.isArray(selector)) return selector;
        if (typeof selector === 'object') return selector ? [selector] : [];
        return selector.split(',').flatMap(part => {
            part = part.trim();
            if (part === "#permissionToken input[name='__RequestVerificationToken']") return [get('permissionToken')];
            if (part === '#permissionEditor [name="tools"]' || part === '#permissionEditor [name="tools"]:checked') {
                const tool = get('permissionToolUpgrade');
                return part.endsWith(':checked') && !tool.props.checked ? [] : [tool];
            }
            if (part === '#permissionEditor :input') return ['permissionAccount', 'permissionToolUpgrade',
                'permissionEnabled', 'permissionStateConfirmed', 'permissionSave', 'permissionEditorCancel',
                'permissionEditorClose'].map(get);
            if (part === '#permissionConfirm :input') return ['permissionConfirmSave',
                'permissionConfirmCancel', 'permissionConfirmClose'].map(get);
            if (part === '#permissionList button') return ['rowEdit', 'rowToggle', 'rowHistory',
                'permissionPrevious', 'permissionNext'].map(get);
            if (part.startsWith('#')) return [get(part.slice(1))];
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
            prop(name, value) {
                if (value === undefined) return items[0]?.props[name];
                items.forEach(e => e.props[name] = value); return this;
            },
            val(value) { if (value === undefined) return items[0]?.value; items.forEach(e => e.value = value); return this; },
            text(value) { if (value === undefined) return items[0]?.text; items.forEach(e => e.text = String(value)); return this; },
            html(value) { if (value === undefined) return items[0]?.html; items.forEach(e => e.html = value); return this; },
            empty() { return this.html(''); },
            addClass(name) { items.forEach(e => e.classes.add(name)); return this; },
            removeClass(name) { items.forEach(e => e.classes.delete(name)); return this; },
            on(name, selectorOrFn, fn) {
                items.forEach(e => e.events.push({ name, selector: fn ? selectorOrFn : null, handler: fn || selectorOrFn }));
                return this;
            },
            off(namespace) {
                items.forEach(e => e.events = namespace ? e.events.filter(event => !event.name.includes(namespace)) : []);
                return this;
            },
            closest() { return $(items[0]?.row || []); },
            find(selector) { return $(selector); },
            focus() { items.forEach(e => e.focused = true); return this; },
            modal(action) { items.forEach(e => e.modal = action); return this; }
        };
        items.forEach((item, i) => collection[i] = item);
        return collection;
    }
    $.trim = value => String(value || '').trim();
    $.ajax = options => {
        const request = { ...options, abort() { this.aborted = true; } };
        requests.push(request); return request;
    };
    const window = {};
    const context = vm.createContext({ $, window, App: { showTips(message) { tips.push(message); } } });
    vm.runInContext(source, context);
    assert.ok(context.DevConfigPermissions, 'DevConfigPermissions must implement the permission workflow');
    const fire = (id, event, target, extra = {}) => {
        let prevented = false;
        const e = { preventDefault() { prevented = true; }, ...extra };
        get(id).events.filter(binding => binding.name === event || binding.name.startsWith(event + '.'))
            .forEach(binding => {
                if (!binding.selector || target?.selector === binding.selector) binding.handler.call(target || get(id), e);
            });
        return prevented;
    };
    const row = (overrides = {}) => ({ attrs: {
        'data-user-id': '9007199254740993', 'data-revision': '9223372036854775806',
        'data-account': '<img src=x onerror=alert(1)>', 'data-tools': 'AliPayCardUpgrade',
        'data-enabled': 'true', ...overrides
    } });
    const clickRow = (action, accountRow = row()) => {
        if (get('permissionList').attrs['aria-busy'] === 'true') {
            complete(requests.filter(request => request.url === '/DevConfigPermission/ListView').at(-1));
        }
        const target = { selector: '[data-permission-action]', attrs: { 'data-permission-action': action }, row: accountRow };
        fire('permissionList', 'click', target);
        return accountRow;
    };
    const complete = (request, response = '<table>server partial</table>', metadata = {}) => {
        Object.assign(get('permissionPageData').attrs, metadata);
        request.success(response, 'success', { getResponseHeader() { return 'text/html'; } });
        request.complete?.();
    };
    const fail = (request, status = 500, message) => {
        request.error({ status, responseJSON: message ? { success: false, msg: message } : undefined }, 'error');
        request.complete?.();
    };
    context.DevConfigPermissions.init();
    return { module: context.DevConfigPermissions, window, get, requests, tips, fire, row, clickRow, complete, fail };
}

test('list searches use POST, token, text filters and page one', () => {
    const p = page();
    assert.equal(p.requests[0].url, '/DevConfigPermission/ListView');
    assert.equal(p.requests[0].type, 'POST');
    assert.equal(p.requests[0].data.__RequestVerificationToken, 'anti-forgery-token');
    p.get('permissionKeyword').value = '  engineer  ';
    p.get('permissionStatus').value = 'false';
    p.fire('permissionSearch', 'submit');
    assert.equal(p.requests[1].data.keyword, 'engineer');
    assert.equal(p.requests[1].data.enabled, 'false');
    assert.equal(p.requests[1].data.pageIndex, 1);
    assert.equal(p.requests[0].aborted, true);
});

test('paging preserves applied filters and uses HasNextPage rather than a 20-row heuristic', () => {
    const p = page();
    p.get('permissionKeyword').value = 'alice';
    p.get('permissionStatus').value = 'true';
    p.fire('permissionSearch', 'submit');
    p.complete(p.requests[1], '<table>20 rows</table>', { 'data-count': '20', 'data-has-next-page': 'false' });
    assert.equal(p.get('permissionNext').props.disabled, true);
    assert.match(p.get('permissionCount').text, /每页 20/);
    p.complete(p.requests[1], '<table>20 rows</table>', { 'data-has-next-page': 'true' });
    p.get('permissionKeyword').value = 'unapplied';
    p.fire('permissionNext', 'click');
    assert.equal(p.requests[2].data.pageIndex, 2);
    assert.equal(p.requests[2].data.keyword, 'alice');
    assert.equal(p.requests[2].data.enabled, 'true');
    p.complete(p.requests[2], '<table>page two</table>', { 'data-page-index': '2', 'data-count': '3', 'data-has-next-page': 'false' });
    assert.equal(p.get('permissionPrevious').props.disabled, false);
    p.fire('permissionPrevious', 'click');
    assert.equal(p.requests[3].data.pageIndex, 1);
});

test('obsolete list success, error and completion cannot replace or unlock the current search', () => {
    const p = page();
    const old = p.requests[0];
    p.fire('permissionSearch', 'submit');
    old.success('<table>old</table>');
    old.error({ status: 500 }, 'error');
    old.complete();
    assert.equal(p.get('permissionList').html, '');
    assert.equal(p.get('permissionList').attrs['aria-busy'], 'true');
    assert.equal(p.get('permissionListError').attrs.hidden, 'hidden');
    p.complete(p.requests[1]);
    assert.equal(p.get('permissionList').html, '<table>server partial</table>');
    assert.equal(p.get('permissionList').attrs['aria-busy'], 'false');
});

test('list errors expose a retry and never insert JSON error data as HTML', () => {
    const p = page();
    p.complete(p.requests[0], { success: false, msg: '<script>denied</script>' });
    assert.equal(p.get('permissionList').html, '');
    assert.equal(p.get('permissionListError').text, '<script>denied</script>');
    assert.equal(p.get('permissionListError').html, '');
    p.fire('permissionListRetry', 'click');
    p.fail(p.requests[1], 403);
    assert.match(p.get('permissionListError').text, /权限/);
    assert.equal(p.get('permissionListLoading').attrs.hidden, 'hidden');
});

test('adding validates an existing account and a nonempty tool selection before requesting', () => {
    const p = page();
    p.fire('permissionAdd', 'click');
    assert.equal(p.get('permissionEditor').modal, 'show');
    p.fire('permissionEditorForm', 'submit');
    assert.equal(p.requests.length, 1);
    assert.match(p.get('permissionEditorError').text, /账号/);
    p.get('permissionAccount').value = 'alice';
    p.get('permissionToolUpgrade').props.checked = false;
    p.fire('permissionEditorForm', 'submit');
    assert.equal(p.requests.length, 1);
    assert.match(p.get('permissionEditorError').text, /工具/);
});

test('adding sends account and tools CSV with a token and rejects duplicate submissions', () => {
    const p = page();
    p.fire('permissionAdd', 'click');
    p.get('permissionAccount').value = '  alice  ';
    p.get('permissionToolUpgrade').props.checked = true;
    p.fire('permissionEditorForm', 'submit');
    const request = p.requests[1];
    assert.equal(request.url, '/DevConfigPermission/Add');
    assert.equal(request.type, 'POST');
    assert.equal(request.data.account, 'alice');
    assert.equal(request.data.tools, 'AliPayCardUpgrade');
    assert.equal(request.data.__RequestVerificationToken, 'anti-forgery-token');
    assert.equal('enabled' in request.data, false);
    assert.equal(p.get('permissionSave').props.disabled, true);
    assert.match(p.get('permissionSave').text, /保存/);
    p.fire('permissionEditorForm', 'submit');
    assert.equal(p.requests.length, 2);
    assert.equal(p.fire('permissionEditor', 'hide.bs.modal'), true);
    p.complete(request, { success: true, msg: '授权已添加' });
    assert.equal(p.get('permissionEditor').modal, 'hide');
    assert.equal(p.requests[2].url, '/DevConfigPermission/ListView');
    assert.equal(p.tips.at(-1), '授权已添加');
    assert.equal(p.get('permissionSave').props.disabled, false);
});

test('business and network save errors preserve edits, unlock the form and render messages as text', () => {
    const p = page();
    p.fire('permissionAdd', 'click');
    p.get('permissionAccount').value = 'alice';
    p.get('permissionToolUpgrade').props.checked = true;
    p.fire('permissionEditorForm', 'submit');
    p.complete(p.requests[1], { success: false, msg: '<img src=x>账号不存在' });
    assert.equal(p.get('permissionEditorError').text, '<img src=x>账号不存在');
    assert.equal(p.get('permissionEditorError').html, '');
    assert.equal(p.get('permissionAccount').value, 'alice');
    assert.equal(p.get('permissionEditor').modal, 'show');
    assert.equal(p.get('permissionSave').props.disabled, false);
    p.fire('permissionEditorForm', 'submit');
    p.fail(p.requests[2], 500);
    assert.match(p.get('permissionEditorError').text, /失败/);
    assert.equal(p.get('permissionSave').props.disabled, false);
});

test('editing reads raw attributes, keeps identifiers as strings and never inserts account HTML', () => {
    const p = page();
    p.clickRow('edit');
    assert.equal(p.get('permissionAccount').props.readOnly, true);
    assert.equal(p.get('permissionAccount').value, '<img src=x onerror=alert(1)>');
    assert.equal(p.get('permissionToolUpgrade').props.checked, true);
    assert.equal(p.get('permissionEnabled').props.checked, true);
    p.fire('permissionEditorForm', 'submit');
    const request = p.requests[1];
    assert.equal(request.url, '/DevConfigPermission/Update');
    assert.equal(request.data.userId, '9007199254740993');
    assert.equal(request.data.revision, '9223372036854775806');
    assert.equal(request.data.tools, 'AliPayCardUpgrade');
    assert.equal(request.data.enabled, true);
    assert.equal('account' in request.data, false);
    p.fail(request, 409, '授权已被修改，请刷新后重试');
    assert.match(p.get('permissionEditorError').text, /刷新/);
    assert.equal(p.requests.length, 2);
});

test('an enabled change in the editor requires an explicit confirmation', () => {
    const p = page();
    p.clickRow('edit');
    p.get('permissionEnabled').props.checked = false;
    p.fire('permissionEnabled', 'change');
    assert.equal(p.get('permissionStateConfirmation').attrs.hidden, undefined);
    assert.match(p.get('permissionStateConfirmationText').text, /停用/);
    p.fire('permissionEditorForm', 'submit');
    assert.equal(p.requests.length, 1);
    p.get('permissionStateConfirmed').props.checked = true;
    p.fire('permissionEditorForm', 'submit');
    assert.equal(p.requests[1].data.enabled, false);
});

for (const enabled of ['true', 'false']) {
    test(`${enabled === 'true' ? 'disabling' : 'enabling'} uses a Bootstrap confirmation before POST and preserves the complete tool snapshot`, () => {
        const p = page();
        p.clickRow('toggle', p.row({ 'data-enabled': enabled }));
        assert.equal(p.requests.length, 1);
        assert.equal(p.get('permissionConfirm').modal, 'show');
        assert.equal(p.get('permissionConfirmAccount').text, '<img src=x onerror=alert(1)>');
        assert.equal(p.get('permissionConfirmAccount').html, '');
        p.fire('permissionConfirmSave', 'click');
        assert.equal(p.requests[1].url, '/DevConfigPermission/Update');
        assert.equal(p.requests[1].type, 'POST');
        assert.equal(p.requests[1].data.enabled, enabled !== 'true');
        assert.equal(p.requests[1].data.tools, 'AliPayCardUpgrade');
        assert.equal(p.requests[1].data.userId, '9007199254740993');
        assert.equal(p.requests[1].data.revision, '9223372036854775806');
        assert.equal(p.requests[1].data.__RequestVerificationToken, 'anti-forgery-token');
        p.fire('permissionConfirmSave', 'click');
        assert.equal(p.requests.length, 2);
        assert.equal(p.get('permissionConfirmSave').props.disabled, true);
        assert.equal(p.fire('permissionConfirm', 'hide.bs.modal'), true);
        p.fail(p.requests[1], 409, '请刷新后重试');
        assert.equal(p.get('permissionConfirmSave').props.disabled, false);
        assert.equal(p.get('permissionConfirmError').text, '请刷新后重试');
    });
}

test('canceling a status confirmation performs no mutation', () => {
    const p = page();
    p.clickRow('toggle');
    p.fire('permissionConfirm', 'hidden.bs.modal');
    p.fire('permissionConfirmSave', 'click');
    assert.equal(p.requests.length, 1);
});

test('history POST keeps large user IDs as strings and isolates replies for different accounts', () => {
    const p = page();
    p.clickRow('history');
    const old = p.requests[1];
    assert.equal(old.url, '/DevConfigPermission/HistoryView');
    assert.equal(old.type, 'POST');
    assert.equal(old.data.userId, '9007199254740993');
    assert.equal(old.data.__RequestVerificationToken, 'anti-forgery-token');
    p.clickRow('history', p.row({ 'data-user-id': '9007199254740995', 'data-account': 'bob' }));
    old.success('<table>alice</table>');
    old.error({ status: 500 }, 'error');
    old.complete();
    assert.equal(p.get('permissionHistoryList').html, '');
    assert.equal(p.get('permissionHistoryList').attrs['aria-busy'], 'true');
    assert.equal(p.get('permissionHistoryAccount').text, 'bob');
    p.complete(p.requests[2], '<table>bob history</table>');
    assert.equal(p.get('permissionHistoryList').html, '<table>bob history</table>');
    assert.equal(p.get('permissionHistoryList').attrs['aria-busy'], 'false');
});

test('closing history invalidates late replies and retry reloads the selected account', () => {
    const p = page();
    p.clickRow('history');
    p.fail(p.requests[1], 500);
    assert.match(p.get('permissionHistoryError').text, /失败/);
    p.fire('permissionHistoryRetry', 'click');
    assert.equal(p.requests[2].data.userId, '9007199254740993');
    p.fire('permissionHistory', 'hidden.bs.modal');
    p.complete(p.requests[2], '<table>late history</table>');
    assert.equal(p.requests[2].aborted, true);
    assert.equal(p.get('permissionHistoryList').html, '');
});

test('a missing token prevents writes and explains how to recover', () => {
    const p = page();
    p.get('permissionToken').value = '';
    p.fire('permissionAdd', 'click');
    p.get('permissionAccount').value = 'alice';
    p.get('permissionToolUpgrade').props.checked = true;
    p.fire('permissionEditorForm', 'submit');
    assert.equal(p.requests.length, 1);
    assert.match(p.get('permissionEditorError').text, /刷新/);
});

test('init is idempotent and exposes the repository paging callback', () => {
    const p = page();
    p.module.init();
    assert.equal(p.requests.length, 1);
    assert.equal(p.window.searchData, p.module.searchData);
    p.fire('permissionSearch', 'submit');
    assert.equal(p.requests.length, 2);
});

test('a save completion invalidates a list response that was already in flight', () => {
    const p = page();
    p.clickRow('edit');
    p.fire('permissionEditorForm', 'submit');
    const mutation = p.requests[1];
    p.fire('permissionSearch', 'submit');
    const obsoleteList = p.requests[2];
    p.complete(mutation, { success: true, msg: '权限已保存' });
    assert.equal(obsoleteList.aborted, true);
    obsoleteList.success('<table>obsolete revision</table>');
    obsoleteList.complete();
    assert.equal(p.get('permissionList').html, '');
    assert.equal(p.get('permissionList').attrs['aria-busy'], 'true');
    p.complete(p.requests[3]);
    assert.equal(p.get('permissionList').attrs['aria-busy'], 'false');
});

test('the last account disappearing from a filtered page falls back to the previous page', () => {
    const p = page();
    p.complete(p.requests[0], '<table>page one</table>', { 'data-has-next-page': 'true' });
    p.fire('permissionNext', 'click');
    p.complete(p.requests[1], '<table>empty page two</table>', {
        'data-page-index': '2', 'data-count': '0', 'data-has-next-page': 'false'
    });
    assert.equal(p.requests[2]?.data.pageIndex, 1);
    assert.equal(p.get('permissionList').attrs['aria-busy'], 'true');
    p.complete(p.requests[2], '<table>page one</table>', { 'data-page-index': '1', 'data-count': '20' });
    assert.equal(p.get('permissionPage').text, '1');
});

test('JSON strings from failed partial requests remain text', () => {
    const p = page();
    p.complete(p.requests[0], JSON.stringify({ success: false, msg: '<img src=x>权限不足' }));
    assert.equal(p.get('permissionList').html, '');
    assert.equal(p.get('permissionListError').text, '<img src=x>权限不足');
});

test('Razor views use the agreed models, encode row data and expose both history snapshots', () => {
    const readView = name => fs.readFileSync(path.join(website, `Views/DevConfigPermission/${name}.cshtml`), 'utf8');
    const main = readView('List');
    const list = readView('ListView');
    const history = readView('HistoryView');
    assert.match(main, /@model Mc\.ClientUser\.MP\.WebSite\.Models\.DevConfigPermissionListModel/);
    assert.match(list, /@model Mc\.ClientUser\.MP\.Business\.DevConfig\.DevConfigAccountPage/);
    assert.match(history, /@model Mc\.ClientUser\.Entity\.DevConfig\.DevConfigAccount/);
    assert.match(main, /@Html\.AntiForgeryToken\(\)/);
    assert.match(main, /Tools\.CreateJs/);
    assert.match(list, /data-user-id="@item\.ID\.ToString\(System\.Globalization\.CultureInfo\.InvariantCulture\)"/);
    assert.match(list, /data-revision="@item\.Revision\.ToString\(System\.Globalization\.CultureInfo\.InvariantCulture\)"/);
    assert.match(list, /data-account="@item\.Account"/);
    assert.match(list, /data-has-next-page=/);
    assert.match(list, /item\.Tools \?\? new List<string>\(\)/);
    assert.match(list, /item\.Tools\.Count == 0/);
    assert.doesNotMatch(list, /item\.Tools\.Length|Array\.Empty<string>/);
    assert.match(history, /ToolsText\(System\.Collections\.Generic\.IEnumerable<string> tools\)/);
    assert.match(history, /!tools\.Any\(\)/);
    assert.match(history, /StateText\(bool\? enabled\)/);
    assert.match(history, /<td>@change\.Action<\/td>/);
    for (const value of ['BeforeTools', 'AfterTools', 'BeforeEnabled', 'AfterEnabled', 'Action', 'Operator']) {
        assert.ok(history.includes(`change.${value}`), `history renders ${value}`);
    }
    assert.doesNotMatch(main + list + history, /Html\.Raw|onclick=/);
});
