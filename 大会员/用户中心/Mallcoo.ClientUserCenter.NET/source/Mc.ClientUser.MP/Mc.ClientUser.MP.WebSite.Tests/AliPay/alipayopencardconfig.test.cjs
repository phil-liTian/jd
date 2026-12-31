const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const { test } = require('node:test');

const website = path.join(__dirname, '../../Mc.ClientUser.MP.WebSite');
const source = fs.readFileSync(path.join(website, 'wwwroot/assets/scripts/alipay/alipayopencardconfig.js'), 'utf8');
const view = fs.readFileSync(path.join(website, 'Views/AliPay/_AliPayCardTemplates.cshtml'), 'utf8');

function page({ editable = true, templateId = 'project-31', token = 'project-token', wrapper = 'formInfo',
    parameters = false, clipboard = null, copyResult = true } = {}) {
    const elements = new Map();
    const requests = [];
    const tips = [];
    const htmlWrites = [];
    const blocks = [];
    let reloads = 0;
    let serializations = 0;
    let fallbackCopies = 0;
    function add(id, parent, attrs = {}, value = '', tag = 'div') {
        const element = { id, parent: elements.get(parent), attrs: { id, ...attrs }, value, tag,
            props: {}, events: [], visible: true, text: '', classes: new Set((attrs.class || '').split(' ').filter(Boolean)) };
        elements.set(id, element);
        return element;
    }
    add('formInfo', null, {}, '', 'form');
    add('formAliPayTemplateID', null, {}, '', 'form');
    add('MallID', 'formInfo', {}, '9007199254740993', 'input');
    add('ID', 'formInfo', {}, '777', 'input');
    add('IsNewUi', 'formInfo', {}, 'true', 'input');
    add('templates', wrapper, { class: 'ali-card-templates' });
    add('aliPayProjectTemplate', 'templates', { class: 'ali-template-section' });
    add('projectToggle', 'aliPayProjectTemplate', { class: 'ali-template-toggle', 'aria-expanded': 'false' }, '', 'button');
    add('projectToggleLabel', 'projectToggle', { class: 'ali-template-toggle-label' });
    add('projectToggleIcon', 'projectToggle', { class: 'fa fa-angle-down' }, '', 'i');
    add('aliPayProjectTemplateBody', 'aliPayProjectTemplate', { class: 'ali-template-section-body' }).visible = false;
    add('aliPayProjectTemplateEditor', 'aliPayProjectTemplateBody', {
        'data-record-id': '9223372036854775806', 'data-template-id': templateId,
        'data-upgrade-task-id': '9007199254740997'
    });
    add('aliPayProjectTemplateDisplay', 'aliPayProjectTemplateEditor').text = templateId;
    add('aliPayProjectTemplateEditFeedback', 'aliPayProjectTemplateEditor').visible = false;
    if (editable) {
        add('aEditAlipayProjectTemplate', 'aliPayProjectTemplateEditor', {}, '', 'button');
        add('aSaveAlipayProjectTemplate', 'aliPayProjectTemplateEditor', {}, '', 'button').visible = false;
        const input = add('AliPayProjectTemplateID', 'aliPayProjectTemplateEditor', {}, templateId, 'input');
        input.visible = false;
        input.props.disabled = true;
        if (token !== null) add('projectToken', 'aliPayProjectTemplateEditor', { name: '__RequestVerificationToken' }, token, 'input');
    }
    add('unrelatedToken', 'formInfo', { name: '__RequestVerificationToken' }, 'wrong-token', 'input');
    add('aliPayLegacyTemplate', 'templates', { class: 'ali-template-section' });
    add('legacyToggle', 'aliPayLegacyTemplate', { class: 'ali-template-toggle', 'aria-expanded': 'true' }, '', 'button');
    add('legacyBody', 'aliPayLegacyTemplate', { class: 'ali-template-section-body' });
    add('aEditAlipayTemplate', 'formAliPayTemplateID', {}, '', 'button');
    add('aSaveAlipayTemplate', 'formAliPayTemplateID', {}, '', 'button');
    add('legacyRow', 'legacyBody', { name: 'divAlipayCardTemplateID', 'data-MemberCardConfigSNSID': '101',
        'data-MemberCardConfigID': '71', 'data-AlipayCardTemplateID': 'grade-30' });
    add('legacyInputWrapper', 'legacyRow');
    add('legacyInput', 'legacyInputWrapper', { name: 'AlipayCardTemplateID_101' }, 'grade-30-new', 'input');
    if (parameters) for (const version of [30, 31]) {
        add('parameters' + version, version === 30 ? 'legacyBody' : 'aliPayProjectTemplateBody', {
            class: 'ali-open-card-parameters', 'data-card-version': String(version)
        });
        add('parametersToggle' + version, 'parameters' + version, { class: 'ali-parameters-toggle', 'aria-expanded': 'false' }, '', 'button');
        add('parametersIcon' + version, 'parametersToggle' + version, { class: 'fa fa-caret-right' }, '', 'i');
        add('parametersBody' + version, 'parameters' + version, { class: 'ali-parameters-body' }).visible = false;
        add('parametersContent' + version, 'parametersBody' + version, { class: 'ali-parameters-content' });
        add('parametersStatus' + version, 'parametersBody' + version, { class: 'ali-parameters-status' });
        add('parametersRefresh' + version, 'parametersBody' + version, { class: 'ali-parameters-refresh' }, '', 'button');
    }

    function matches(element, selector) {
        const id = selector.match(/#([\w-]+)/);
        if (id && element.id !== id[1]) return false;
        const tag = selector.match(/^[\w-]+/);
        if (tag && element.tag !== tag[0]) return false;
        for (const match of selector.matchAll(/\.([\w-]+)/g)) if (!element.classes.has(match[1])) return false;
        for (const match of selector.matchAll(/\[([\w-]+)(?:=['"]?([^'"\]]*)['"]?)?\]/g)) {
            if (match[2] === undefined ? !(match[1] in element.attrs) : element.attrs[match[1]] !== match[2]) return false;
        }
        return true;
    }
    function descendant(element, parent) {
        for (let current = element.parent; current; current = current.parent) if (current === parent) return true;
        return false;
    }
    function select(selector, parents) {
        if (Array.isArray(selector)) return selector;
        if (typeof selector === 'object') return selector ? [selector] : [];
        return selector.split(',').flatMap(part => {
            const steps = part.trim().split(/\s+/);
            let found = [...elements.values()].filter(e => matches(e, steps[0]) && (!parents || parents.some(p => descendant(e, p))));
            for (const step of steps.slice(1)) found = [...elements.values()].filter(e => matches(e, step) && found.some(p => descendant(e, p)));
            return found;
        });
    }
    function collection(items) {
        const result = {
            length: items.length,
            each(fn) { items.forEach((e, i) => fn.call(e, i, e)); return this; },
            find(selector) { return collection(select(selector, items)); },
            closest(selector) {
                const found = [];
                for (const item of items) for (let e = item; e; e = e.parent) if (matches(e, selector)) { found.push(e); break; }
                return collection(found);
            },
            first() { return collection(items.slice(0, 1)); },
            attr(name, value) {
                if (value === undefined) return items[0]?.attrs[name];
                items.forEach(e => e.attrs[name] = String(value)); return this;
            },
            prop(name, value) {
                if (value === undefined) return items[0]?.props[name];
                items.forEach(e => e.props[name] = value); return this;
            },
            val(value) { if (value === undefined) return items[0]?.value; items.forEach(e => e.value = value); return this; },
            text(value) { if (value === undefined) return items[0]?.text; items.forEach(e => e.text = String(value)); return this; },
            html(value) { items.forEach(e => { htmlWrites.push({ id: e.id, value }); e.html = value; }); return this; },
            empty() { items.forEach(e => { e.html = ''; for (const child of [...elements.values()]) if (descendant(child, e)) elements.delete(child.id); }); return this; },
            show() { items.forEach(e => e.visible = true); return this; },
            hide() { items.forEach(e => e.visible = false); return this; },
            toggle(show) { items.forEach(e => e.visible = show); return this; },
            toggleClass(name, on) { items.forEach(e => on ? e.classes.add(name) : e.classes.delete(name)); return this; },
            addClass(name) { return this.toggleClass(name, true); },
            removeClass(name) { return this.toggleClass(name, false); },
            focus() { items.forEach(e => e.focused = true); return this; },
            on(name, selectorOrFn, fn) { items.forEach(e => e.events.push({ name, selector: fn ? selectorOrFn : null, handler: fn || selectorOrFn })); return this; },
            click(fn) { return this.on('click', fn); },
            validate() { return { form: () => true }; },
            rules() { return this; },
            serializeObject() { serializations++; return {}; },
            is(selector) { return selector === ':visible' ? !!items[0]?.visible : !!items[0]?.props[selector.slice(1)]; }
        };
        items.forEach((e, i) => result[i] = e);
        return result;
    }
    const $ = selector => collection(select(selector));
    $.trim = value => String(value || '').trim();
    $.each = (items, fn) => Array.from(items).forEach((item, i) => fn(i, item));
    $.ajax = options => { requests.push(options); return {}; };
    const window = { events: [], isSecureContext: !!clipboard, location: { reload() { reloads++; } } };
    const context = vm.createContext({ $, window, navigator: { clipboard },
        document: { execCommand(command) { assert.equal(command, 'copy'); fallbackCopies++; return copyResult; } }, console: { log() {} },
        App: { blockUI(target) { blocks.push({ action: 'block', target: target[0]?.id }); },
            unblockUI(target) { blocks.push({ action: 'unblock', target: target[0]?.id }); },
            showTips(message, duration, callback) { tips.push(message); if (callback) callback(); } } });
    vm.runInContext(source, context);
    context.Edit.init();
    const fire = id => {
        const target = elements.get(id);
        for (let element = target; element; element = element.parent) element.events
            .filter(e => (e.name === 'click' || e.name.startsWith('click.')) && (e.selector ? matches(target, e.selector) : element === target))
            .forEach(e => e.handler.call(target, { preventDefault() {} }));
    };
    const parameterRow = (version, value) => {
        add('parameterRow' + version, 'parametersContent' + version, {}, '', 'tr');
        const input = add('parameterInput' + version, 'parameterRow' + version, { class: 'ali-parameter-value' }, value, 'input');
        input.focus = () => input.focused = true;
        input.select = () => input.selected = true;
        input.setSelectionRange = (start, end) => input.selection = [start, end];
        add('parameterCopy' + version, 'parameterRow' + version, { class: 'ali-parameter-copy' }, '', 'button').props.disabled = !value;
        add('parameterNativeRefresh' + version, 'parameterRow' + version, { class: 'ali-parameters-refresh' }, '', 'button');
    };
    return { get: id => elements.get(id), fire, requests, tips, htmlWrites, blocks,
        parameterRow, fallbackCopies: () => fallbackCopies, reloads: () => reloads, serializations: () => serializations };
}

test('page initialization loads both versions while collapsed and expanding does not request again', () => {
    const p = page({ parameters: true });
    assert.equal(p.requests.length, 2);
    for (const [index, version] of [30, 31].entries()) {
        const request = p.requests[index];
        assert.equal(p.get('parametersBody' + version).visible, false);
        assert.equal(request.type, 'POST');
        assert.equal(request.url, '/AliPay/AliPayOpenCardParametersView');
        assert.equal(request.data.mallID, '9007199254740993');
        assert.equal(request.data.cardVersion, String(version));
        p.fire('parametersToggle' + version);
        assert.equal(p.requests.length, 2);
        request.success('<table class="ali-parameters-table">' + version + '</table>');
        request.complete();
        p.fire('parametersToggle' + version);
        p.fire('parametersToggle' + version);
        assert.equal(p.requests.length, 2);
    }
    assert.equal(p.serializations(), 0);
    assert.equal(p.reloads(), 0);
});

test('native refresh rereads saved configuration and blocks duplicate requests and stale copying', () => {
    const p = page({ parameters: true });
    p.fire('parametersToggle31');
    p.requests[1].success('<table class="ali-parameters-table">old</table>');
    p.requests[1].complete();
    p.parameterRow(31, 'old-native-url');
    p.fire('parameterNativeRefresh31');
    assert.equal(p.requests.length, 3);
    assert.equal(p.get('parametersContent31').html, '');
    assert.equal(p.get('parameterCopy31'), undefined);
    p.fire('parametersRefresh31');
    assert.equal(p.requests.length, 3);
    assert.equal(p.requests[2].data.cardVersion, '31');
    p.requests[2].success('<table class="ali-parameters-table">new</table>');
    p.requests[2].complete();
    assert.equal(p.get('parametersContent31').html, '<table class="ali-parameters-table">new</table>');
    assert.equal(p.get('parametersRefresh31').props.disabled, false);
});

for (const response of [null, '', '<html>login</html>', { success: false, err: '<script>no permission</script>' }]) {
    test('parameter load rejects unexpected response and allows retry: ' + JSON.stringify(response), () => {
        const p = page({ parameters: true });
        p.fire('parametersToggle30');
        p.requests[0].success(response);
        p.requests[0].complete();
        assert.equal(p.get('parametersStatus30').classes.has('is-error'), true);
        assert.equal(p.htmlWrites.length, 0);
        p.fire('parametersRefresh30');
        assert.equal(p.requests.length, 3);
    });
}

test('parameter network error permits retry by reopening without affecting the other version', () => {
    const p = page({ parameters: true });
    p.fire('parametersToggle30');
    p.requests[0].error();
    p.requests[0].complete();
    assert.equal(p.get('parametersStatus30').classes.has('is-error'), true);
    assert.equal(p.get('parametersStatus31').text, '正在获取配置参数…');
    p.fire('parametersToggle30');
    p.fire('parametersToggle30');
    assert.equal(p.requests.length, 3);
});

test('parameter copy uses the full current row value and reports clipboard success', async () => {
    const copied = [];
    const p = page({ parameters: true, clipboard: { writeText(value) { copied.push(value); return Promise.resolve(); } } });
    p.requests[1].success('<table class="ali-parameters-table"></table>');
    p.requests[1].complete();
    p.parameterRow(31, '10276$10004$支付宝会员卡$27');
    p.fire('parameterCopy31');
    await Promise.resolve();
    assert.deepEqual(copied, ['10276$10004$支付宝会员卡$27']);
    assert.equal(p.get('parametersStatus31').text, '参数已复制');
    assert.equal(p.get('parametersStatus30').text, '正在获取配置参数…');
    assert.equal(p.get('parameterCopy31').props.disabled, false);
});

for (const copyResult of [true, false]) {
    test('rejected clipboard uses selection fallback and reports its actual result: ' + copyResult, async () => {
        const p = page({ parameters: true, copyResult, clipboard: { writeText() { return Promise.reject(new Error('denied')); } } });
        p.requests[0].success('<table class="ali-parameters-table"></table>');
        p.requests[0].complete();
        p.parameterRow(30, 'full-value');
        p.fire('parameterCopy30');
        await Promise.resolve();
        assert.equal(p.fallbackCopies(), 1);
        assert.deepEqual(p.get('parameterInput30').selection, [0, 10]);
        assert.equal(p.get('parametersStatus30').classes.has('is-error'), !copyResult);
        assert.equal(p.get('parameterCopy30').props.disabled, false);
    });
}

test('empty parameters cannot be copied', () => {
    const p = page({ parameters: true });
    p.requests[0].success('<table class="ali-parameters-table"></table>');
    p.requests[0].complete();
    p.parameterRow(30, '');
    p.fire('parameterCopy30');
    assert.equal(p.fallbackCopies(), 0);
    assert.equal(p.get('parameterCopy30').props.disabled, true);
});

test('Razor exposes eligibility, safe snapshots and a token inside the project region without a nested form', () => {
    assert.match(view, /ViewBag\.CanEditProjectTemplate\s*==\s*true/);
    assert.match(view, /ViewBag\.HasProjectTemplateEditPermission\s*==\s*true/);
    assert.match(view, /showProjectTemplate\s*=.*canEditProjectTemplate/);
    assert.match(view, /data-record-id="@[^\"]+"/);
    assert.match(view, /data-template-id="@projectId"/);
    assert.match(view, /data-upgrade-task-id="@[^\"]+"/);
    const region = view.slice(view.indexOf('id="aliPayProjectTemplateEditor"'));
    assert.match(region, /@Html\.AntiForgeryToken\(\)/);
    assert.match(region, /id="AliPayProjectTemplateID"[^>]*value="@projectId"/);
    assert.doesNotMatch(region, /<form\b|Html\.Raw|name="divAlipayCardTemplateID"/);
    assert.match(region, /ViewBag\.ProjectTemplateEditError|@projectTemplateEditError/);
    assert.match(region, /集团共用卡请填写统一的 3\.1 模板 ID/);
});

test('editing the project expands only 3.1 and reuses a safely rendered input', () => {
    const p = page({ templateId: '\"><img src=x onerror=alert(1)>' });
    p.fire('aEditAlipayProjectTemplate');
    assert.equal(p.get('AliPayProjectTemplateID').visible, true);
    assert.equal(p.get('AliPayProjectTemplateID').props.disabled, false);
    assert.equal(p.get('AliPayProjectTemplateID').focused, true);
    assert.equal(p.get('aEditAlipayProjectTemplate').visible, false);
    assert.equal(p.get('aSaveAlipayProjectTemplate').visible, true);
    assert.equal(p.get('aliPayProjectTemplateBody').visible, true);
    assert.equal(p.get('projectToggle').attrs['aria-expanded'], 'true');
    assert.equal(p.get('legacyToggle').attrs['aria-expanded'], 'true');
    assert.equal(p.get('legacyInput').value, 'grade-30-new');
    assert.equal(p.htmlWrites.length, 0);
    assert.equal(p.requests.length, 0);
});

for (const wrapper of ['formInfo', 'formAliPayTemplateID']) {
    test(`project save inside ${wrapper} posts only its six fields and preserves long IDs`, () => {
        const p = page({ wrapper, templateId: '900719925474099312345' });
        p.fire('aEditAlipayProjectTemplate');
        p.get('AliPayProjectTemplateID').value = ' 922337203685477580712345 ';
        p.fire('aSaveAlipayProjectTemplate');
        assert.equal(p.requests.length, 1);
        const request = p.requests[0];
        assert.equal(request.type, 'POST');
        assert.equal(request.url, '/AliPay/DoEditAlipayProjectTemplateID');
        assert.deepEqual(JSON.parse(JSON.stringify(request.data)), {
            MallID: '9007199254740993', MemberCardConfigSNSID: '9223372036854775806',
            ExpectedTemplateID: '900719925474099312345', TemplateID: '922337203685477580712345',
            UpgradeTaskID: '9007199254740997', __RequestVerificationToken: 'project-token'
        });
        assert.equal(p.serializations(), 0);
        assert.equal(p.get('legacyInput').value, 'grade-30-new');
    });
}

test('an empty mapping sends record zero and the empty expected ID', () => {
    const p = page({ templateId: '' });
    p.get('aliPayProjectTemplateEditor').attrs['data-record-id'] = '0';
    p.get('aliPayProjectTemplateEditor').attrs['data-upgrade-task-id'] = '0';
    p.fire('aEditAlipayProjectTemplate');
    p.get('AliPayProjectTemplateID').value = 'Group-Template_31';
    p.fire('aSaveAlipayProjectTemplate');
    assert.equal(p.requests.length, 1);
    assert.equal(p.requests[0].data.MemberCardConfigSNSID, '0');
    assert.equal(p.requests[0].data.UpgradeTaskID, '0');
    assert.equal(p.requests[0].data.ExpectedTemplateID, '');
    assert.equal(p.requests[0].data.TemplateID, 'Group-Template_31');
});

test('read-only regions have no project action and leave grade saving available', () => {
    const p = page({ editable: false });
    p.fire('aEditAlipayProjectTemplate');
    p.fire('aSaveAlipayProjectTemplate');
    assert.equal(p.requests.length, 0);
    p.fire('aSaveAlipayTemplate');
    assert.equal(p.requests.length, 1);
    assert.equal(p.requests[0].url, '/AliPay/DoEditAlipayTemplateID');
    const params = new URLSearchParams(p.requests[0].data);
    assert.equal(params.get('mallID'), '9007199254740993');
    assert.deepEqual(JSON.parse(params.get('mccSnsDataList')), [{ ID: '101', MemberCardConfigID: '71', RefID: 'grade-30-new' }]);
});

for (const value of ['', '  ', 'group template', 'group\ntemplate', 'group\u0001template', 'group\u0085template', 'x'.repeat(257)]) {
    test(`invalid project ID ${JSON.stringify(value.slice(0, 30))} is rejected before POST`, () => {
        const p = page();
        p.fire('aEditAlipayProjectTemplate');
        p.get('AliPayProjectTemplateID').value = value;
        p.fire('aSaveAlipayProjectTemplate');
        assert.equal(p.requests.length, 0);
        assert.equal(p.blocks.length, 0);
        assert.equal(p.get('AliPayProjectTemplateID').value, value);
        assert.equal(p.get('aliPayProjectTemplateEditFeedback').visible, true);
        assert.notEqual(p.get('aliPayProjectTemplateEditFeedback').text, '');
    });
}

for (const token of [null, '']) {
    test(`missing project token (${token}) prevents POST even when another form has a token`, () => {
        const p = page({ token });
        p.fire('aEditAlipayProjectTemplate');
        p.get('AliPayProjectTemplateID').value = 'new-31';
        p.fire('aSaveAlipayProjectTemplate');
        assert.equal(p.requests.length, 0);
        assert.match(p.get('aliPayProjectTemplateEditFeedback').text, /刷新/);
    });
}

test('successful project save reloads and repeated clicks cannot duplicate the request', () => {
    const p = page();
    p.fire('aEditAlipayProjectTemplate');
    p.get('AliPayProjectTemplateID').value = 'new-31';
    p.fire('aSaveAlipayProjectTemplate');
    p.fire('aSaveAlipayProjectTemplate');
    assert.equal(p.requests.length, 1);
    assert.equal(p.get('aSaveAlipayProjectTemplate').props.disabled, true);
    assert.equal(p.blocks[0].action, 'block');
    assert.equal(p.reloads(), 0);
    p.requests[0].success({ success: true });
    p.requests[0].complete();
    assert.equal(p.reloads(), 1);
    assert.equal(p.blocks.at(-1).action, 'unblock');
});

for (const result of [{ success: false, err: '<script>配置已变化</script>' }, { success: false, msg: '无编辑权限' }, null, '']) {
    test(`project save refusal ${JSON.stringify(result)} keeps input and permits retry`, () => {
        const p = page();
        p.fire('aEditAlipayProjectTemplate');
        p.get('AliPayProjectTemplateID').value = 'new-31';
        p.fire('aSaveAlipayProjectTemplate');
        assert.equal(p.requests.length, 1);
        p.requests[0].success(result);
        p.requests[0].complete();
        assert.equal(p.reloads(), 0);
        assert.equal(p.get('AliPayProjectTemplateID').value, 'new-31');
        assert.equal(p.get('AliPayProjectTemplateID').props.disabled, false);
        assert.equal(p.get('aSaveAlipayProjectTemplate').props.disabled, false);
        assert.equal(p.get('aliPayProjectTemplateEditFeedback').visible, true);
        assert.equal(p.get('aliPayProjectTemplateEditFeedback').text,
            result && (result.err || result.msg) || '保存失败，请刷新核对配置后重试。');
        assert.equal(p.htmlWrites.length, 0);
        assert.equal(p.tips.length, 0);
        assert.equal(p.blocks.at(-1).action, 'unblock');
        p.fire('aSaveAlipayProjectTemplate');
        assert.equal(p.requests.length, 2);
        assert.equal(p.requests[1].data.ExpectedTemplateID, 'project-31');
    });
}

test('network failure unblocks the project region and preserves the pending ID', () => {
    const p = page();
    p.fire('aEditAlipayProjectTemplate');
    p.get('AliPayProjectTemplateID').value = 'new-31';
    p.fire('aSaveAlipayProjectTemplate');
    assert.equal(p.requests.length, 1);
    p.requests[0].error({ status: 500 });
    p.requests[0].complete();
    assert.equal(p.get('AliPayProjectTemplateID').value, 'new-31');
    assert.equal(p.get('aSaveAlipayProjectTemplate').props.disabled, false);
    assert.equal(p.blocks.at(-1).action, 'unblock');
    assert.equal(p.reloads(), 0);
    assert.match(p.get('aliPayProjectTemplateEditFeedback').text, /重试/);
});
