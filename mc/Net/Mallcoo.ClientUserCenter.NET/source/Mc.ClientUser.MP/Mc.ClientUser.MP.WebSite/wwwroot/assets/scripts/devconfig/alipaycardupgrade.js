var UpgradeList = function () {
    var search = function (pageIndex) {
        $.ajax({
            type: "POST",
            url: "/DevConfig/AliPayCardUpgradeListView",
            data: {
                keyword: $("#txtKeyword").val(),
                statuses: ($("#ddlStatus").val() || []).join(","),
                start: $("#txtStart").val(),
                end: $("#txtEnd").val(),
                pageIndex: pageIndex || 1
            },
            success: function (html) {
                $("#list").html(html);
            }
        });
    };

    var panels = ["overview", "failed", "details", "logs", "changes", "templates", "auth"];
    var pageSize = 10;
    var pages = { failed: 1, details: 1, logs: 1, changes: 1, templates: 1 };
    var loaded = {};
    var requests = {};
    var sequences = {};
    var activePanel = "overview";
    var detailQuery = { userId: "", status: "", rollbackStatus: "" };
    var templateVersion = "";
    var endpoints = {
        failed: "/DevConfig/FailedDetailListView",
        details: "/DevConfig/UpgradeDetailListView",
        logs: "/DevConfig/UpgradeLogListView",
        changes: "/DevConfig/ConfigChangeLogListView",
        templates: "/DevConfig/AliPayCardTemplateListView",
        auth: "/DevConfig/AliPayAppAuthListView"
    };
    var lists = { failed: "failedList", details: "detailList", logs: "logList", changes: "changeList", templates: "templateList", auth: "authList" };
    var detailTaskId, detailMallId;
    var saveLocation = function () {
        var url = new URL(window.location.href);
        url.searchParams.set("tab", activePanel);
        if (detailQuery.userId) url.searchParams.set("userId", detailQuery.userId);
        else url.searchParams.delete("userId");
        if (detailQuery.status) url.searchParams.set("detailStatus", detailQuery.status);
        else url.searchParams.delete("detailStatus");
        if (detailQuery.rollbackStatus) url.searchParams.set("rollbackStatus", detailQuery.rollbackStatus);
        else url.searchParams.delete("rollbackStatus");
        if (templateVersion) url.searchParams.set("templateVersion", templateVersion);
        else url.searchParams.delete("templateVersion");
        window.history.replaceState(window.history.state, "", url.pathname + url.search + url.hash);
    };

    var loadPanel = function (kind, page) {
        var nextPage = Math.max(1, page);
        var sequence = sequences[kind] = (sequences[kind] || 0) + 1;
        if (requests[kind]) requests[kind].abort();
        var data = kind !== "changes" ? { taskId: detailTaskId, pageIndex: nextPage }
            : { mallId: detailMallId, pageIndex: nextPage };
        if (kind === "auth") {
            data = { taskId: detailTaskId };
            $("#authList").empty();
        }
        if (kind === "details") {
            data.userId = detailQuery.userId;
            data.status = detailQuery.status;
            data.rollbackStatus = detailQuery.rollbackStatus;
        }
        if (kind === "templates") data.version = templateVersion;
        $("#" + kind).attr("aria-busy", "true");
        $("#" + kind + "Error").attr("hidden", "hidden");
        $("#" + kind + "Previous, #" + kind + "Next").prop("disabled", true);
        $("#" + kind + "Count").text("正在加载…");
        var fail = function (message) {
            loaded[kind] = false;
            $("#" + kind + "Error").text(message).removeAttr("hidden");
            $("#" + kind + "Count").text("");
            $("#" + kind + "Previous").prop("disabled", pages[kind] === 1);
            $("#" + kind + "Next").prop("disabled", true);
        };
        requests[kind] = $.ajax({
            type: "POST",
            url: endpoints[kind],
            data: data,
            success: function (html, status, xhr) {
                if (sequence !== sequences[kind]) return;
                if (typeof html !== "string") {
                    fail((html && (html.err || html.msg)) || "加载失败，请重新选择标签重试。");
                    return;
                }
                if (kind === "auth") {
                    loaded[kind] = true;
                    $("#authList").html(html);
                    $("#authCount").text("已获取 OP 授权信息，可点击刷新更新。");
                    return;
                }
                var documentCount = parseInt(xhr.getResponseHeader("X-Page-Document-Count"), 10);
                var hasNext = xhr.getResponseHeader("X-Page-Has-Next");
                if (nextPage > 1 && documentCount === 0) {
                    loadPanel(kind, nextPage - 1);
                    return;
                }
                pages[kind] = nextPage;
                loaded[kind] = true;
                $("#" + lists[kind]).html(html);
                $("#" + kind + "Page").text(nextPage);
                $("#" + kind + "Previous").prop("disabled", nextPage === 1);
                $("#" + kind + "Next").prop("disabled", hasNext === "true" ? false
                    : hasNext === "false" ? true : isNaN(documentCount) || documentCount < pageSize);
                var unit = kind === "changes" ? " 次配置变更" : " 条";
                $("#" + kind + "Count").text(isNaN(documentCount) ? "" : "本页 " + documentCount + unit + " · 每页 " + pageSize + (kind === "changes" ? " 次" : " 条"));
            },
            error: function (xhr, status) {
                if (sequence !== sequences[kind] || status === "abort") return;
                fail(xhr.status === 400 ? (kind === "auth" ? "任务参数不正确，请返回升级列表。"
                    : kind === "templates" ? "请选择有效的模板版本和页码。" : "请输入有效的用户 ID 和处理状态。")
                    : xhr.status === 404 ? "任务不存在，请返回升级列表。" : "加载失败，请重新选择标签重试。");
            },
            complete: function () {
                if (sequence === sequences[kind]) {
                    requests[kind] = null;
                    $("#" + kind).attr("aria-busy", "false");
                }
            }
        });
    };

    var selectPanel = function (kind) {
        activePanel = panels.indexOf(kind) >= 0 ? kind : "overview";
        $(".devcfg-tab").removeClass("is-on").attr("aria-selected", "false").attr("tabindex", "-1");
        $("#tab-" + activePanel).addClass("is-on").attr("aria-selected", "true").attr("tabindex", "0");
        $(".devcfg-panel").attr("hidden", "hidden");
        $("#" + activePanel).removeAttr("hidden");
        if (activePanel === "failed") $("#btnRetry").removeAttr("hidden");
        else $("#btnRetry").attr("hidden", "hidden");
        saveLocation();
        if (activePanel !== "overview" && !loaded[activePanel] && !requests[activePanel]) loadPanel(activePanel, pages[activePanel]);
    };

    var searchDetails = function () {
        detailQuery = { userId: $.trim($("#txtDetailUserId").val()), status: $("#ddlDetailStatus").val() || "",
            rollbackStatus: $("#ddlRollbackStatus").val() || "" };
        pages.details = 1;
        $("#detailsPage").text(1);
        saveLocation();
        $("#detailList").empty();
        loadPanel("details", 1);
    };

    var searchTemplates = function () {
        templateVersion = $("#ddlTemplateVersion").val() || "";
        pages.templates = 1;
        $("#templatesPage").text(1);
        saveLocation();
        $("#templateList").empty();
        loadPanel("templates", 1);
    };

    var modalRequest;
    var modalSequence = 0;
    var showDetail = function (detailId) {
        var sequence = ++modalSequence;
        if (modalRequest) modalRequest.abort();
        $("#upgradeDetailBody").text("正在加载明细…").attr("aria-busy", "true");
        $("#upgradeDetailModal").modal("show");
        modalRequest = $.ajax({
            type: "POST",
            url: "/DevConfig/UpgradeDetailView",
            data: { taskId: detailTaskId, detailId: detailId },
            success: function (html) {
                if (sequence !== modalSequence) return;
                if (typeof html === "string") $("#upgradeDetailBody").html(html);
                else $("#upgradeDetailBody").text((html && (html.err || html.msg)) || "明细加载失败，请关闭后重试。");
            },
            error: function (xhr, status) {
                if (sequence !== modalSequence || status === "abort") return;
                $("#upgradeDetailBody").text(xhr.status === 404 ? "本任务中没有这条明细。" : "明细加载失败，请关闭后重试。");
            },
            complete: function () {
                if (sequence === modalSequence) {
                    modalRequest = null;
                    $("#upgradeDetailBody").attr("aria-busy", "false");
                }
            }
        });
    };

    var post = function (url, data, completed) {
        $.ajax({
            type: "POST",
            url: url,
            data: data,
            success: function (res) {
                if (res && res.success) {
                    if (res.results) {
                        var text = res.results.map(function (x) {
                            return x.mallID + " " + (x.success ? "成功" : x.message);
                        }).join("\n");
                        alert(text || "完成");
                    }
                    if (completed) completed(res); else search(1);
                } else {
                    alert((res && (res.err || res.e)) || "失败");
                }
            },
            error: function () { alert("操作请求失败，请稍后重试。"); }
        });
    };

    var refreshAfterControl = function () {
        if (detailTaskId) window.location.reload();
        else search(1);
    };

    var skipDetailId;
    var skipContextRequest;
    var skipSequence = 0;
    var skipReady = false;
    var skipSubmitting = false;
    var skipError = function (message) {
        $("#manualSkipError").text(message).removeAttr("hidden");
    };
    var openManualSkip = function (detailId) {
        if (skipSubmitting) return;
        var sequence = ++skipSequence;
        if (skipContextRequest) skipContextRequest.abort();
        skipDetailId = detailId;
        skipReady = false;
        $("#manualSkipReason").val("").prop("disabled", false);
        $("#manualSkipForm").attr("aria-busy", "false");
        $("#manualSkipError").text("").attr("hidden", "hidden");
        $("#btnManualSkipConfirm").prop("disabled", true);
        $("#manualSkipDetailBody").text("正在加载明细…").attr("aria-busy", "true");
        $("#manualSkipModal").modal("show");
        skipContextRequest = $.ajax({
            type: "POST",
            url: "/DevConfig/UpgradeDetailView",
            data: { taskId: detailTaskId, detailId: detailId },
            success: function (html) {
                if (sequence !== skipSequence) return;
                if (typeof html !== "string") {
                    $("#manualSkipDetailBody").text("明细加载失败。");
                    skipError((html && (html.err || html.msg)) || "请关闭后重新打开明细重试。");
                    return;
                }
                $("#manualSkipDetailBody").html(html);
                skipReady = true;
                $("#btnManualSkipConfirm").prop("disabled", false);
            },
            error: function (xhr, status) {
                if (sequence !== skipSequence || status === "abort") return;
                $("#manualSkipDetailBody").text(xhr.status === 404 ? "本任务中没有这条明细。" : "明细加载失败。");
                skipError("请关闭后重新打开明细重试。");
            },
            complete: function () {
                if (sequence === skipSequence) {
                    skipContextRequest = null;
                    $("#manualSkipDetailBody").attr("aria-busy", "false");
                }
            }
        });
    };
    var refreshAfterManualSkip = function (message) {
        var taskId = detailTaskId;
        $("#manualSkipResult").text(message);
        loadPanel("failed", pages.failed);
        if (loaded.details || requests.details) loadPanel("details", pages.details);
        if (loaded.logs || requests.logs) loadPanel("logs", pages.logs);
        $.ajax({
            type: "GET",
            url: "/DevConfig/AliPayCardUpgradeDetail",
            data: { taskId: taskId },
            success: function (html) {
                if (taskId !== detailTaskId) return;
                var page = $("<div>").html(html);
                var head = page.find(".devcfg-head");
                var summary = page.find("#overviewSummary");
                if (!head.length || !summary.length) {
                    $("#manualSkipResult").text(message + " 概览刷新失败，请刷新页面查看。");
                    return;
                }
                $(".devcfg-head").replaceWith(head);
                $("#overviewSummary").html(summary.html());
                $("#manualSkipResult").text(message);
            },
            error: function () {
                if (taskId === detailTaskId) $("#manualSkipResult").text(message + " 概览刷新失败，请刷新页面查看。");
            }
        });
    };
    var submitManualSkip = function (event) {
        event.preventDefault();
        if (skipSubmitting || !skipReady || !skipDetailId) return;
        var reason = $.trim($("#manualSkipReason").val());
        if (!reason || reason.length > 500) {
            skipError("跳过原因去除首尾空白后须为1至500字符。");
            $("#manualSkipReason").focus();
            return;
        }
        var token = $("#manualSkipForm").find('input[name="__RequestVerificationToken"]').val();
        if (!token) {
            skipError("页面验证已失效，请刷新页面后重试。");
            return;
        }
        skipSubmitting = true;
        var taskId = detailTaskId;
        var sequence = skipSequence;
        $("#manualSkipError").text("").attr("hidden", "hidden");
        $("#btnManualSkipConfirm").prop("disabled", true);
        $("#manualSkipReason").prop("disabled", true);
        $("#manualSkipForm").attr("aria-busy", "true");
        $.ajax({
            type: "POST",
            url: "/DevConfig/SkipFailedDetail",
            data: { taskId: taskId, detailId: skipDetailId, reason: reason, __RequestVerificationToken: token },
            success: function (res) {
                if (sequence !== skipSequence || taskId !== detailTaskId) return;
                if (res && res.success) {
                    skipReady = false;
                    skipSubmitting = false;
                    $("#manualSkipModal").modal("hide");
                    refreshAfterManualSkip(res.msg || "已人工跳过，统计和升级日志等待周期归集；失败或暂停任务需手动恢复。");
                } else {
                    skipError((res && (res.err || res.msg)) || "操作失败，请稍后重试。");
                }
            },
            error: function (xhr) {
                if (sequence !== skipSequence || taskId !== detailTaskId) return;
                var res = xhr.responseJSON;
                skipError((res && (res.err || res.msg)) || (xhr.status === 400
                    ? "页面验证已失效，请刷新页面后重试。" : "操作请求失败，请稍后重试。"));
            },
            complete: function () {
                if (sequence !== skipSequence) return;
                skipSubmitting = false;
                $("#btnManualSkipConfirm").prop("disabled", !skipReady);
                $("#manualSkipReason").prop("disabled", false);
                $("#manualSkipForm").attr("aria-busy", "false");
            }
        });
    };

    return {
        init: function () {
            $("#ddlStatus").select2({ placeholder: "全部状态", allowClear: true, width: "100%" });
            $("#btnSearch").click(function () { search(1); });
            $("#btnAdd").click(function () { $("#addModal").modal("show"); });
            $("#btnAddDo").click(function () {
                post("/DevConfig/AddMalls", { mallIds: $("#txtMallIds").val() });
                $("#addModal").modal("hide");
            });
            search(1);
        },
        check: function (taskId) { post("/DevConfig/CheckConfig", { taskId: taskId }); },
        start: function (taskId) { post("/DevConfig/Start", { taskId: taskId }); },
        pause: function (taskId) { post("/DevConfig/Pause", { taskId: taskId }); },
        readd: function (taskId) { post("/DevConfig/Readd", { taskId: taskId }, refreshAfterControl); },
        rollback: function (taskId, status) {
            var message = status === 40 ? "确认重试回滚配置同步？" : status === 41 ? "确认重试本轮回滚？" : "确认回滚本轮升级？";
            message += "保留现有卡号，按会员当前等级退回3.0模板。原升级统计和明细保留，回滚完成前不能恢复原升级或重新添加。";
            if (confirm(message)) post("/DevConfig/Rollback", { taskId: taskId }, refreshAfterControl);
        },
        cancel: function (taskId, retryCancel) {
            var message = retryCancel ? "确认重试取消本轮升级？" : "确认取消本轮升级？";
            message += "已更新的会员卡保留当前模板；需要退回3.0时，请使用回滚操作。";
            if (confirm(message)) {
                post("/DevConfig/Cancel", { taskId: taskId });
            }
        },
        loadDetail: function (taskId, mallId) {
            ++skipSequence;
            if (skipContextRequest) skipContextRequest.abort();
            skipContextRequest = null;
            skipReady = false;
            skipSubmitting = false;
            skipDetailId = null;
            $("#manualSkipReason").prop("disabled", false);
            $("#manualSkipForm").attr("aria-busy", "false");
            panels.forEach(function (kind) {
                sequences[kind] = (sequences[kind] || 0) + 1;
                if (requests[kind]) requests[kind].abort();
                requests[kind] = null;
                loaded[kind] = false;
                pages[kind] = 1;
            });
            detailTaskId = taskId;
            detailMallId = mallId;
            pageSize = parseInt($(".devcfg").attr("data-page-size"), 10) || 10;
            var url = new URL(window.location.href);
            $("#txtDetailUserId").val(url.searchParams.get("userId") || "");
            var status = url.searchParams.get("detailStatus") || "";
            if (["pending", "processing", "success", "failed", "skipped"].indexOf(status) < 0) status = "";
            $("#ddlDetailStatus").val(status);
            var rollbackStatus = url.searchParams.get("rollbackStatus") || "";
            if (["none", "pending", "success", "skipped", "failed"].indexOf(rollbackStatus) < 0) rollbackStatus = "";
            $("#ddlRollbackStatus").val(rollbackStatus);
            detailQuery = { userId: $.trim($("#txtDetailUserId").val()), status: $("#ddlDetailStatus").val() || "",
                rollbackStatus: $("#ddlRollbackStatus").val() || "" };
            templateVersion = url.searchParams.get("templateVersion") || "";
            if (["30", "31", "other"].indexOf(templateVersion) < 0) templateVersion = "";
            $("#ddlTemplateVersion").val(templateVersion);
            $(".devcfg-tab").off(".upgrade").on("click.upgrade", function () {
                selectPanel($(this).attr("data-panel"));
            }).on("keydown.upgrade", function (event) {
                var index = panels.indexOf($(this).attr("data-panel"));
                if (event.which === 37) index = (index + panels.length - 1) % panels.length;
                else if (event.which === 39) index = (index + 1) % panels.length;
                else if (event.which === 36) index = 0;
                else if (event.which === 35) index = panels.length - 1;
                else return;
                event.preventDefault();
                selectPanel(panels[index]);
                $("#tab-" + panels[index]).focus();
            });
            $("#detailSearch").off(".upgrade").on("submit.upgrade", function (event) {
                event.preventDefault();
                searchDetails();
            });
            $("#btnDetailReset").off(".upgrade").on("click.upgrade", function () {
                $("#txtDetailUserId, #ddlDetailStatus, #ddlRollbackStatus").val("");
                searchDetails();
            });
            $("#ddlTemplateVersion").off(".upgrade").on("change.upgrade", searchTemplates);
            $("#templateSearch").off(".upgrade").on("submit.upgrade", function (event) {
                event.preventDefault();
                searchTemplates();
            });
            $("#btnAuthRefresh").off(".upgrade").on("click.upgrade", function () {
                loadPanel("auth", 1);
            });
            $(".devcfg-panel").off("click.upgrade").on("click.upgrade", "[data-detail-id]", function () {
                showDetail($(this).attr("data-detail-id"));
            });
            $("#failed").off("click.manualSkip").on("click.manualSkip", "[data-skip-detail-id]", function (event) {
                event.preventDefault();
                openManualSkip($(this).attr("data-skip-detail-id"));
            });
            $("#manualSkipForm").off("submit.manualSkip").on("submit.manualSkip", submitManualSkip);
            $("#manualSkipModal").off(".manualSkip").on("hide.bs.modal.manualSkip", function (event) {
                if (skipSubmitting) event.preventDefault();
            }).on("hidden.bs.modal.manualSkip", function () {
                ++skipSequence;
                if (skipContextRequest) skipContextRequest.abort();
                skipContextRequest = null;
                skipReady = false;
                skipDetailId = null;
            });
            $("#btnRetry").off(".upgrade").on("click.upgrade", function () { UpgradeList.retry(detailTaskId); });
            $("#upgradeDetailModal").off("hidden.bs.modal.upgrade").on("hidden.bs.modal.upgrade", function () {
                ++modalSequence;
                if (modalRequest) modalRequest.abort();
                modalRequest = null;
            });
            selectPanel(url.searchParams.get("tab"));
        },
        failedPage: function (offset) { loadPanel("failed", pages.failed + offset); },
        detailPage: function (offset) { loadPanel("details", pages.details + offset); },
        logPage: function (offset) { loadPanel("logs", pages.logs + offset); },
        changePage: function (offset) { loadPanel("changes", pages.changes + offset); },
        templatePage: function (offset) { loadPanel("templates", pages.templates + offset); },
        retry: function (taskId) {
            var ids = [];
            $("#failed .fail-detail:checked").each(function () { ids.push($(this).val()); });
            post("/DevConfig/RetryFailed", { taskId: taskId, detailIds: ids.join(",") }, function () {
                loadPanel("failed", pages.failed);
                if (loaded.logs || requests.logs) loadPanel("logs", pages.logs);
                if (loaded.details || requests.details) loadPanel("details", pages.details);
                $.get("/DevConfig/AliPayCardUpgradeDetail", { taskId: taskId }, function (html) {
                    var page = $("<div>").html(html);
                    $(".devcfg-head").replaceWith(page.find(".devcfg-head"));
                    $("#overviewSummary").html(page.find("#overviewSummary").html());
                    $("#retryResult").text(page.find(".devcfg-pill").text() === "已暂停"
                        ? "已提交重推；任务仍暂停，需手动恢复。" : "已提交重推，等待周期任务归集统计回执。");
                });
            });
        }
    };
}();
