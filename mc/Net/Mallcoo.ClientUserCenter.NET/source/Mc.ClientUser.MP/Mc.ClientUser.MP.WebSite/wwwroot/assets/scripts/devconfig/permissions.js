var DevConfigPermissions = function () {
    var initialized = false;
    var listRequest, historyRequest;
    var listSequence = 0, historySequence = 0;
    var pageIndex = 1, requestedPage = 1, hasNextPage = false, listLoading = false;
    var filters = { keyword: "", enabled: "" };
    var editing = null, confirming = null, historyAccount = null;
    var saving = false;

    var showError = function (id, message) {
        $("#" + id).text(message).removeAttr("hidden");
    };

    var errorMessage = function (xhr, fallback) {
        if (xhr && xhr.responseJSON && typeof xhr.responseJSON.msg === "string" && xhr.responseJSON.msg) {
            return xhr.responseJSON.msg;
        }
        if (xhr && xhr.status === 409) return "授权已被其他管理员修改，请刷新列表后重试。";
        if (xhr && (xhr.status === 401 || xhr.status === 403)) return "登录已失效或没有管理权限，请重新登录后刷新页面。";
        if (xhr && xhr.status === 400) return "请求未通过验证，请刷新页面后重试。";
        if (xhr && xhr.status === 404) return "账号授权不存在，请刷新列表。";
        return fallback;
    };

    var responseMessage = function (response, fallback) {
        return response && typeof response.msg === "string" && response.msg ? response.msg : fallback;
    };

    var token = function () {
        return $("#permissionToken input[name='__RequestVerificationToken']").val() || "";
    };

    var withToken = function (data) {
        data.__RequestVerificationToken = token();
        return data;
    };

    var setPager = function () {
        $("#permissionPrevious").prop("disabled", listLoading || pageIndex <= 1);
        $("#permissionNext").prop("disabled", listLoading || !hasNextPage);
    };

    var lockList = function () {
        $("#permissionAdd").prop("disabled", saving);
        $("#permissionList button").prop("disabled", saving);
        setPager();
    };

    var renderPartial = function (id, html, errorId, fallback) {
        if (typeof html !== "string" || !/^\s*</.test(html)) {
            var response = html;
            if (typeof html === "string") {
                try { response = JSON.parse(html); } catch (error) { response = null; }
            }
            showError(errorId, responseMessage(response, fallback));
            return false;
        }
        $("#" + id).html(html);
        return true;
    };

    var loadList = function (nextPage) {
        requestedPage = Math.max(1, parseInt(nextPage, 10) || 1);
        var sequence = ++listSequence;
        if (listRequest) listRequest.abort();
        listLoading = true;
        hasNextPage = false;
        $("#permissionList").empty().attr("aria-busy", "true");
        $("#permissionListError, #permissionListRetry").attr("hidden", "hidden");
        $("#permissionListLoading").removeAttr("hidden");
        $("#permissionCount").text("正在加载授权账号…");
        setPager();
        var fail = function (message) {
            showError("permissionListError", message);
            $("#permissionListRetry").removeAttr("hidden");
            $("#permissionCount").text("列表未加载 · 每页 20 条");
        };
        listRequest = $.ajax({
            type: "POST",
            url: "/DevConfigPermission/ListView",
            data: withToken({ keyword: filters.keyword, enabled: filters.enabled, pageIndex: requestedPage }),
            success: function (html) {
                if (sequence !== listSequence) return;
                if (!renderPartial("permissionList", html, "permissionListError", "授权列表加载失败，请重试。")) {
                    fail($("#permissionListError").text());
                    return;
                }
                var metadata = $("#permissionPageData");
                pageIndex = Math.max(1, parseInt(metadata.attr("data-page-index"), 10) || requestedPage);
                hasNextPage = metadata.attr("data-has-next-page") === "true";
                var count = parseInt(metadata.attr("data-count"), 10);
                if (count === 0 && pageIndex > 1) {
                    loadList(pageIndex - 1);
                    return;
                }
                $("#permissionPage").text(pageIndex);
                $("#permissionCount").text((isNaN(count) ? "" : "本页 " + count + " 条 · ") + "每页 20 条");
                lockList();
            },
            error: function (xhr, status) {
                if (sequence !== listSequence || status === "abort") return;
                fail(errorMessage(xhr, "授权列表加载失败，请重试。"));
            },
            complete: function () {
                if (sequence !== listSequence) return;
                listRequest = null;
                listLoading = false;
                $("#permissionList").attr("aria-busy", "false");
                $("#permissionListLoading").attr("hidden", "hidden");
                setPager();
            }
        });
    };

    var searchData = function (nextPage) {
        filters = { keyword: $.trim($("#permissionKeyword").val()), enabled: $("#permissionStatus").val() || "" };
        loadList(nextPage || 1);
    };

    var readAccount = function (button) {
        var row = $(button).closest("[data-user-id]");
        return {
            userId: row.attr("data-user-id"), revision: row.attr("data-revision"),
            account: row.attr("data-account") || "", tools: row.attr("data-tools") || "",
            enabled: row.attr("data-enabled") === "true"
        };
    };

    var updateChecks = function () {
        if ($.uniform && $.uniform.update) $.uniform.update("#permissionEditor input");
    };

    var statusConfirmation = function () {
        var enabled = $("#permissionEnabled").prop("checked");
        $("#permissionStateConfirmed").prop("checked", false);
        if (editing && enabled !== editing.enabled) {
            $("#permissionStateConfirmation").removeAttr("hidden");
            $("#permissionStateConfirmationText").text(enabled
                ? "确认启用此账号，恢复其所选工具的使用权限。"
                : "确认停用此账号，从下次请求起停止其全部研发工具权限。");
        } else {
            $("#permissionStateConfirmation").attr("hidden", "hidden");
        }
        updateChecks();
    };

    var openEditor = function (account) {
        if (saving) return;
        editing = account || null;
        $("#permissionEditorError").attr("hidden", "hidden").text("");
        $("#permissionEditorTitle").text(editing ? "修改工具权限" : "添加已有账号");
        $("#permissionSave").text(editing ? "保存权限" : "添加授权");
        $("#permissionAccount").val(editing ? editing.account : "").prop("readOnly", !!editing);
        $("#permissionAccountHelp").text(editing ? "账号不能修改。此处只调整研发工具权限。" : "输入已有 MP 登录账号。添加后授权默认启用。");
        $("#permissionEditor [name=\"tools\"]").each(function () {
            $(this).prop("checked", !!editing && ("," + editing.tools + ",").indexOf("," + $(this).val() + ",") >= 0);
        });
        $("#permissionEnabled").prop("checked", editing ? editing.enabled : true);
        if (editing) $("#permissionEnabledField").removeAttr("hidden");
        else $("#permissionEnabledField").attr("hidden", "hidden");
        statusConfirmation();
        $("#permissionEditor").modal("show");
    };

    var selectedTools = function () {
        var tools = [];
        $("#permissionEditor [name=\"tools\"]:checked").each(function () { tools.push($(this).val()); });
        return tools.join(",");
    };

    var mutate = function (action, data, modalId, errorId, buttonId, successText) {
        if (saving) return;
        if (!token()) {
            showError(errorId, "页面验证已失效，请刷新页面后重试。");
            return;
        }
        var label = $("#" + buttonId).text();
        saving = true;
        $("#" + errorId).attr("hidden", "hidden");
        $("#" + modalId).attr("aria-busy", "true");
        $("#" + modalId + " :input").prop("disabled", true);
        $("#" + buttonId).text("正在保存…");
        lockList();
        var succeeded = false, message = successText;
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/DevConfigPermission/" + action,
            data: withToken(data),
            success: function (response) {
                if (response && response.success === true) {
                    succeeded = true;
                    message = responseMessage(response, successText);
                } else {
                    showError(errorId, responseMessage(response, "保存失败，请重试。"));
                }
            },
            error: function (xhr) { showError(errorId, errorMessage(xhr, "保存失败，请重试。")); },
            complete: function () {
                saving = false;
                $("#" + modalId).attr("aria-busy", "false");
                $("#" + modalId + " :input").prop("disabled", false);
                $("#" + buttonId).text(label);
                lockList();
                if (succeeded) {
                    $("#" + modalId).modal("hide");
                    if (typeof App !== "undefined" && App.showTips) App.showTips(message);
                    loadList(action === "Add" ? 1 : pageIndex);
                }
            }
        });
    };

    var saveEditor = function () {
        if (saving) return;
        var account = $.trim($("#permissionAccount").val());
        var tools = selectedTools();
        if (!account) {
            showError("permissionEditorError", "请输入已有 MP 账号。");
            $("#permissionAccount").focus();
            return;
        }
        if (!tools) {
            showError("permissionEditorError", "请至少选择一个研发工具。");
            $("#permissionToolUpgrade").focus();
            return;
        }
        var enabled = $("#permissionEnabled").prop("checked");
        if (editing && enabled !== editing.enabled && !$("#permissionStateConfirmed").prop("checked")) {
            showError("permissionEditorError", "请确认启停状态的变更后保存。");
            $("#permissionStateConfirmed").focus();
            return;
        }
        var data = editing ? { userId: editing.userId, revision: editing.revision, tools: tools, enabled: enabled }
            : { account: account, tools: tools };
        mutate(editing ? "Update" : "Add", data, "permissionEditor", "permissionEditorError", "permissionSave",
            editing ? "权限已保存" : "授权已添加");
    };

    var openConfirmation = function (account) {
        if (saving) return;
        confirming = account;
        $("#permissionConfirmError").attr("hidden", "hidden").text("");
        $("#permissionConfirmTitle, #permissionConfirmSave").text(account.enabled ? "停用授权" : "启用授权");
        $("#permissionConfirmAccount").text(account.account);
        $("#permissionConfirmText").text(account.enabled
            ? "停用后，此账号从下次请求起无法使用任何研发工具。已分配工具保留，可随时重新启用。"
            : "启用后，此账号恢复已分配研发工具的使用权限。");
        $("#permissionConfirm").modal("show");
    };

    var loadHistory = function () {
        if (!historyAccount) return;
        var sequence = ++historySequence;
        if (historyRequest) historyRequest.abort();
        $("#permissionHistoryList").empty().attr("aria-busy", "true");
        $("#permissionHistoryError, #permissionHistoryRetry").attr("hidden", "hidden");
        $("#permissionHistoryLoading").removeAttr("hidden");
        historyRequest = $.ajax({
            type: "POST",
            url: "/DevConfigPermission/HistoryView",
            data: withToken({ userId: historyAccount.userId }),
            success: function (html) {
                if (sequence !== historySequence) return;
                if (!renderPartial("permissionHistoryList", html, "permissionHistoryError", "授权记录加载失败，请重试。")) {
                    $("#permissionHistoryRetry").removeAttr("hidden");
                }
            },
            error: function (xhr, status) {
                if (sequence !== historySequence || status === "abort") return;
                showError("permissionHistoryError", errorMessage(xhr, "授权记录加载失败，请重试。"));
                $("#permissionHistoryRetry").removeAttr("hidden");
            },
            complete: function () {
                if (sequence !== historySequence) return;
                historyRequest = null;
                $("#permissionHistoryList").attr("aria-busy", "false");
                $("#permissionHistoryLoading").attr("hidden", "hidden");
            }
        });
    };

    var handleForm = function () {
        $("#permissionSearch").on("submit.devconfigPermissions", function (event) { event.preventDefault(); searchData(1); });
        $("#permissionStatus").on("change.devconfigPermissions", function () { searchData(1); });
        $("#permissionListRetry").on("click.devconfigPermissions", function () { loadList(requestedPage); });
        $("#permissionPrevious").on("click.devconfigPermissions", function () { if (!listLoading && pageIndex > 1) loadList(pageIndex - 1); });
        $("#permissionNext").on("click.devconfigPermissions", function () { if (!listLoading && hasNextPage) loadList(pageIndex + 1); });
        $("#permissionAdd").on("click.devconfigPermissions", function () { openEditor(null); });
        $("#permissionList").on("click.devconfigPermissions", "[data-permission-action]", function () {
            if (saving || listLoading) return;
            var account = readAccount(this);
            var action = $(this).attr("data-permission-action");
            if (action === "edit") openEditor(account);
            else if (action === "toggle") openConfirmation(account);
            else if (action === "history") {
                historyAccount = account;
                $("#permissionHistoryAccount").text(account.account);
                $("#permissionHistory").modal("show");
                loadHistory();
            }
        });
        $("#permissionEditorForm").on("submit.devconfigPermissions", function (event) { event.preventDefault(); saveEditor(); });
        $("#permissionEnabled").on("change.devconfigPermissions", statusConfirmation);
        $("#permissionEditor").on("shown.bs.modal.devconfigPermissions", function () { $(editing ? "#permissionToolUpgrade" : "#permissionAccount").focus(); });
        $("#permissionEditor, #permissionConfirm").on("hide.bs.modal.devconfigPermissions", function (event) { if (saving) event.preventDefault(); });
        $("#permissionEditor").on("hidden.bs.modal.devconfigPermissions", function () { editing = null; $("#permissionAdd").focus(); });
        $("#permissionConfirm").on("shown.bs.modal.devconfigPermissions", function () { $("#permissionConfirmCancel").focus(); });
        $("#permissionConfirm").on("hidden.bs.modal.devconfigPermissions", function () { confirming = null; });
        $("#permissionConfirmSave").on("click.devconfigPermissions", function () {
            if (!confirming || saving) return;
            mutate("Update", { userId: confirming.userId, revision: confirming.revision, tools: confirming.tools, enabled: !confirming.enabled },
                "permissionConfirm", "permissionConfirmError", "permissionConfirmSave", confirming.enabled ? "授权已停用" : "授权已启用");
        });
        $("#permissionHistoryRetry").on("click.devconfigPermissions", loadHistory);
        $("#permissionHistory").on("hidden.bs.modal.devconfigPermissions", function () {
            ++historySequence;
            if (historyRequest) historyRequest.abort();
            historyRequest = null;
            historyAccount = null;
            $("#permissionHistoryList").empty().attr("aria-busy", "false");
            $("#permissionHistoryLoading").attr("hidden", "hidden");
        });
    };

    return {
        init: function () {
            if (initialized) return;
            initialized = true;
            handleForm();
            window.searchData = searchData;
            searchData(1);
        },
        searchData: searchData
    };
}();
