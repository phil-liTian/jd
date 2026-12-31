var MemberReimplementation = function () {
    var pending = null, busy = false, page = 1, timer = null, listRequest = null, generation = 0;
    var root = function () { return $('#reimplementationPage'); };
    var mallId = function () { return $('#reimplementationMall').val(); };
    var message = function (text) { $('#reimplementationMessage').text(text || ''); };
    var post = function (action, data) {
        data = data || {};
        data.__RequestVerificationToken = $('#reimplementationToken input').val();
        return $.ajax({ type: 'POST', url: '/MemberReimplementation/' + action, data: data });
    };
    var normalizeConfirmation = function (value) {
        return String(value || '').trim()
            .replace(/\(/g, '（').replace(/\)/g, '）')
            .replace(/[ \t\r\n]/g, '');
    };
    var errorText = function (xhr, action) {
        if (xhr.status === 400) {
            return action === 'Start' || action === 'Resume' || action === 'Cancel'
                ? '页面已过期或防伪令牌失效，请刷新页面后重新预览确认。'
                : '请求参数不正确或页面已过期，请刷新页面后重试。';
        }
        if (xhr.status === 403) return '无研发工具权限或登录已失效，请刷新页面或联系配置管理员授权。';
        var response = xhr.responseJSON;
        if (response && (response.msg || response.err)) return response.msg || response.err;
        if (typeof xhr.responseText === 'string' && xhr.responseText) {
            var text = xhr.responseText.replace(/<[^>]*>/g, '').trim();
            if (text) return text.length > 200 ? text.slice(0, 200) + '…' : text;
        }
        return '请求失败，请刷新记录核对结果后重试。';
    };
    var beijingTime = function (value) {
        var date = new Date(value);
        if (isNaN(date.getTime())) return '';
        return new Date(date.getTime() + 8 * 60 * 60 * 1000).toISOString().slice(0, 16).replace('T', ' ');
    };
    var expiryText = function (data) {
        var expiresAt = data.expiresAtUtc ? new Date(data.expiresAtUtc) : new Date(Date.now() + 30 * 60 * 1000);
        return '预览有效期至 ' + beijingTime(expiresAt) + '（北京），超时或页面重新加载后请重新预览。';
    };
    var load = function (nextPage) {
        if (!mallId() || !root().length || listRequest) return;
        page = nextPage || page;
        var selected = mallId(), requestedPage = page;
        listRequest = post('ListView', { mallId: selected, pageIndex: page }).done(function (html) {
            if (selected !== mallId() || requestedPage !== page) return;
            if (typeof html !== 'string') { message(html.msg || '执行记录加载失败'); return; }
            $('#reimplementationList').html(html);
        }).fail(function (xhr) { if (xhr.statusText !== 'abort') message(errorText(xhr, 'ListView')); }).always(function () { listRequest = null; });
    };
    var confirm = function (data) {
        pending = data;
        $('#reimplementationConfirmOperation').text((data.action === 'Cancel' ? '取消剩余任务：' : '') + data.operation);
        $('#reimplementationConfirmMall').text(data.confirmation);
        $('#reimplementationCounts').text(data.counts
            ? '预计第一项清理 ' + data.counts[0] + ' 条，第二项清理 ' + data.counts[1] + ' 条；遍历全项目 ' + data.counts[2] + ' 位用户。数量会随业务变化，提交时确定本次范围。'
            : '保留已执行结果，本操作将记录操作人、时间和原因。');
        $('#reimplementationImpact').text(data.action === 'Cancel'
            ? '取消仅停止剩余任务，已经删除的数据和已经退出的登录不会恢复。'
            : '清理后，该项目全部用户将退出登录。删除的数据不能通过此工具恢复。');
        $('#reimplementationExpiry').text(data.action === 'Start' ? expiryText(data) : '');
        $('#reimplementationConfirmation, #reimplementationReason').val('');
        $('#reimplementationAcknowledged').prop('checked', false);
        $('#reimplementationConfirmError').text('');
        $('#reimplementationSubmit').text(data.action === 'Cancel' ? '确认取消剩余任务' : data.action === 'Resume' ? '确认继续执行' : '确认并开始执行')
            .prop('disabled', false);
        $('#reimplementationConfirm').modal({ backdrop: 'static', keyboard: false });
    };
    var init = function () {
        if (timer) clearInterval(timer);
        root().off('.reimplementation');
        root().on('submit.reimplementation', '#reimplementationSearch', function (event) {
            event.preventDefault();
            if (busy) return;
            var query = $.trim($('#reimplementationKeyword').val()), searchGeneration = ++generation;
            if (!query) { message('请输入项目名称或MallID'); return; }
            $('#reimplementationMall').empty().append($('<option>').val('').text('正在搜索项目'));
            post('Malls', { keyword: query }).done(function (response) {
                if (searchGeneration !== generation) return;
                var select = $('#reimplementationMall').empty().append($('<option>').val('').text('请选择项目'));
                if (!response.success) { message(response.msg); return; }
                $.each(response.data, function (_, mall) { select.append($('<option>').val(mall.id).text(mall.name + '（' + mall.id + '）')); });
                message(response.data.length ? '' : '未找到项目，请调整搜索条件。');
            }).fail(function (xhr) { message(errorText(xhr, 'Malls')); });
        });
        root().on('change.reimplementation', '#reimplementationMall', function () {
            generation++;
            if (listRequest) { listRequest.abort(); listRequest = null; }
            $('#reimplementationList').empty();
            message(''); page = 1; pending = null; load();
        });
        root().on('click.reimplementation', '.reimplementation-preview', function () {
            if (busy) return;
            if (!mallId()) { message('请先选择项目'); return; }
            busy = true;
            var selected = mallId(), version = generation;
            $('.reimplementation-preview').prop('disabled', true);
            message('正在预览，请稍候…');
            post('Preview', { mallId: selected, operation: $(this).attr('data-operation') }).done(function (response) {
                if (selected !== mallId() || version !== generation) return;
                message('');
                if (!response.success) { message(response.msg); return; }
                response.action = 'Start'; confirm(response);
            }).fail(function (xhr) { message(errorText(xhr, 'Preview')); }).always(function () {
                busy = false; $('.reimplementation-preview').prop('disabled', false);
            });
        });
        root().on('click.reimplementation', '.reimplementation-control', function () {
            if (busy) return;
            confirm({ action: $(this).attr('data-action'), taskId: $(this).attr('data-id'),
                confirmation: $(this).attr('data-confirmation'), operation: $(this).attr('data-operation') });
        });
        root().on('submit.reimplementation', '#reimplementationConfirmForm', function (event) {
            event.preventDefault();
            if (busy || !pending) return;
            var confirmation = $('#reimplementationConfirmation').val(), reason = $.trim($('#reimplementationReason').val());
            if (normalizeConfirmation(confirmation) !== normalizeConfirmation(pending.confirmation)
                || !reason || !$('#reimplementationAcknowledged').prop('checked')) {
                $('#reimplementationConfirmError').text('请完整输入项目名称及MallID，填写原因，并勾选影响确认。'); return;
            }
            busy = true;
            $('#reimplementationConfirm button').prop('disabled', true);
            post(pending.action, { token: pending.token, taskId: pending.taskId, confirmation: confirmation, reason: reason, acknowledged: true })
                .done(function (response) {
                    if (!response.success) { $('#reimplementationConfirmError').text(response.msg || response.err); return; }
                    $('#reimplementationConfirm').modal('hide'); pending = null; message(response.msg || '操作成功'); load(1);
                }).fail(function (xhr) { $('#reimplementationConfirmError').text(errorText(xhr, pending.action)); })
                .always(function () { busy = false; $('#reimplementationConfirm button').prop('disabled', false); });
        });
        root().on('click.reimplementation', '#reimplementationRefresh', function () { load(); });
        root().on('click.reimplementation', '.reimplementation-page', function () { load(parseInt($(this).attr('data-page'), 10)); });
        timer = setInterval(function () {
            if (!root().length) { clearInterval(timer); timer = null; return; }
            if (!busy && !document.hidden) load();
        }, 10000);
    };
    return { init: init };
}();
