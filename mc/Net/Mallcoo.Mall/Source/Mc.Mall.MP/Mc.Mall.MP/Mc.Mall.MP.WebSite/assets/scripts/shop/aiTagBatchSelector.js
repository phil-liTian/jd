// AI 标签批量生成、批量更新共用商户选择器。
var AiTagBatchSelector = (function () {
    var shops = [];
    var selected = {};
    var loading = false;
    var submitting = false;
    var request = null;
    var mallID = 0;
    var mode = "generate";
    var loadSequence = 0;
    var updateQuotaReason = "更新次数查询中";
    var quotaSequence = 0;
    var quotaRefreshTimer = null;
    var statusNames = ["无标签", "生成中", "生成失败", "未更新", "更新中", "更新失败", "已完成"];

    function ids() {
        return Object.keys(selected).filter(function (id) { return selected[id]; });
    }

    function visibleShops() {
        var name = $.trim($("#aiTagBatchName").val()).toLowerCase();
        var statuses = $("#aiTagBatchFilterMenu input:checked").map(function () { return this.value; }).get();
        return $.grep(shops, function (shop) {
            return (!name || (shop.name || "").toLowerCase().indexOf(name) !== -1) &&
                (!statuses.length || $.inArray(String(shop.aiTagStatus), statuses) !== -1);
        });
    }

    function updateSummary(visible) {
        $("#aiTagBatchCount").text(ids().length);
        $("#aiTagBatchConfirm").prop("disabled", loading || submitting || !ids().length);
        var chosen = 0;
        $.each(visible, function (_, shop) { if (selected[shop.id]) chosen++; });
        $("#aiTagBatchAll").prop("checked", visible.length > 0 && chosen === visible.length)
            .prop("indeterminate", chosen > 0 && chosen < visible.length)
            .prop("disabled", loading || visible.length === 0);
    }

    function render() {
        var $list = $("#aiTagBatchList").empty();
        var visible = visibleShops();
        if (!visible.length) {
            $list.text(shops.length ? "暂无符合条件的商户" : "暂无商户");
            updateSummary(visible);
            return;
        }
        var groups = {};
        var order = [];
        $.each(visible, function (_, shop) {
            var type = String(shop.commercialTypeID || 0);
            if (!groups[type]) {
                groups[type] = [];
                order.push(type);
            }
            groups[type].push(shop);
        });
        $.each(order, function (_, type) {
            var group = groups[type];
            var $section = $('<section class="ai-tag-batch-group"></section>');
            var $heading = $('<label class="ai-tag-batch-heading"></label>');
            var $check = $('<input type="checkbox" class="ai-tag-batch-group-check" />').attr("data-type", type);
            var count = $.grep(group, function (shop) { return !!selected[shop.id]; }).length;
            $check.prop("checked", count === group.length).prop("indeterminate", count > 0 && count < group.length);
            $heading.append($check).append(document.createTextNode(" " + (group[0].commercialTypeName || "其他业态")));
            $section.append($heading);
            var $grid = $('<div class="ai-tag-batch-grid"></div>');
            $.each(group, function (_, shop) {
                var $tile = $('<label class="ai-tag-batch-tile"></label>');
                var $input = $('<input type="checkbox" class="ai-tag-batch-shop-check" />')
                    .val(shop.id).prop("checked", !!selected[shop.id]);
                $tile.toggleClass("selected", !!selected[shop.id]);
                $tile.attr("title", (shop.name || "未命名商户") + "（" + (statusNames[shop.aiTagStatus] || "无标签") + "）");
                $tile.append($input).append($('<span></span>').text(shop.name || "未命名商户"));
                $grid.append($tile);
            });
            $list.append($section.append($grid));
        });
        updateSummary(visible);
    }

    function reset() {
        shops = [];
        selected = {};
        $("#aiTagBatchName").val("");
        $("#aiTagBatchFilterMenu input").prop("checked", false);
        $("#aiTagBatchFilterButton").contents().first()[0].nodeValue = "请选择AI标签状态 ";
        closeFilter();
        $("#aiTagBatchMall, #aiTagBatchMallName").text("加载中...");
        $("#aiTagBatchList").text("正在加载商户...");
        $("#aiTagBatchExpand").text("收起").attr("aria-expanded", "true");
        $("#aiTagBatchSummaryLine").show();
    }

    function open(nextMode) {
        if (nextMode === "update" && updateQuotaReason) {
            App.showTips(updateQuotaReason);
            return;
        }
        mode = nextMode;
        var sequence = ++loadSequence;
        $("#aiTagBatchTitle").text(mode === "update" ? "选择商户 - 批量更新AI标签" : "选择商户 - 批量生成AI标签");
        mallID = parseInt($("#mallID").val(), 10);
        if (!mallID || mallID < 1) {
            App.showTips("请先选择商场");
            return;
        }
        reset();
        loading = true;
        updateSummary([]);
        $("#aiTagBatchModal").modal("show");
        request = $.ajax({
            type: "POST",
            url: "/Shop/GetAiTagBatchCandidates",
            data: { mallID: mallID },
            success: function (res) {
                if (sequence !== loadSequence) return;
                if (res && res.success && $.isArray(res.shops)) {
                    shops = res.shops;
                    $("#aiTagBatchMall, #aiTagBatchMallName").text(res.mallName || "当前商场");
                    render();
                } else {
                    $("#aiTagBatchList").text(res && res.err ? res.err : "加载商户失败");
                }
            },
            error: function (_, status) {
                if (sequence !== loadSequence) return;
                if (status !== "abort") $("#aiTagBatchList").text("加载商户失败，请关闭后重试");
            },
            complete: function () {
                if (sequence !== loadSequence) return;
                request = null;
                loading = false;
                updateSummary(visibleShops());
            }
        });
    }

    function closeFilter() {
        $("#aiTagBatchFilterMenu").hide();
        $("#aiTagBatchFilterButton").attr("aria-expanded", "false");
    }

    function setUpdateQuotaReason(reason) {
        updateQuotaReason = reason;
        $("#btnBatchUpdateAiTag").prop("disabled", !!reason).parent().attr("title", reason);
    }

    function refreshUpdateQuota() {
        var sequence = ++quotaSequence;
        var currentMallID = parseInt($("#mallID").val(), 10);
        if (!(currentMallID > 0)) {
            setUpdateQuotaReason("请先选择商场");
            return;
        }
        $.post("/Shop/GetAiTagUpdateQuota", { mallID: currentMallID }, function (res) {
            // 以最近一次查询为准，避免旧请求覆盖生成完成或切换商场后的按钮状态。
            if (sequence !== quotaSequence || currentMallID !== parseInt($("#mallID").val(), 10)) return;
            setUpdateQuotaReason(res && res.success && res.canUpdate ? "" : (res && res.err ? res.err : "项目更新次数查询失败"));
        }).fail(function () {
            if (sequence !== quotaSequence || currentMallID !== parseInt($("#mallID").val(), 10)) return;
            setUpdateQuotaReason("项目更新次数查询失败");
        });
    }

    function init() {
        if (!$("#aiTagBatchModal").length) return;
        $("#btnBatchGenerateAiTag").prop("disabled", false).removeAttr("title").on("click", function () { open("generate"); });
        $("#btnBatchUpdateAiTag").wrap('<span class="ai-tag-update-wrap"></span>')
            .prop("disabled", true).on("click", function () { open("update"); })
            .parent().attr("title", updateQuotaReason);
        refreshUpdateQuota();
        $(window).off("focus.aiTagBatchQuota").on("focus.aiTagBatchQuota", refreshUpdateQuota);
        $(document).off("visibilitychange.aiTagBatchQuota").on("visibilitychange.aiTagBatchQuota", function () {
            if (!document.hidden) refreshUpdateQuota();
        });
        $("#mallID").off("change.aiTagBatchQuota").on("change.aiTagBatchQuota", function () {
            setUpdateQuotaReason("更新次数查询中");
            refreshUpdateQuota();
        });
        // 页面停留期间每分钟向后台核对一次，跨时段后恢复按钮；隐藏页面暂停查询。
        // 可用性始终由后台决定，此处不计算或占用更新次数。
        clearInterval(quotaRefreshTimer);
        quotaRefreshTimer = setInterval(function () {
            if (!document.hidden) refreshUpdateQuota();
        }, 60000);
        $("#aiTagBatchName").on("input", render);
        $("#aiTagBatchFilterButton").on("click", function () {
            var $menu = $("#aiTagBatchFilterMenu");
            $menu.toggle();
            $(this).attr("aria-expanded", $menu.is(":visible") ? "true" : "false");
        });
        $("#aiTagBatchFilterMenu").on("change", "input", function () {
            var count = $("#aiTagBatchFilterMenu input:checked").length;
            $("#aiTagBatchFilterButton").contents().first()[0].nodeValue = count ? "已选 " + count + " 个状态 " : "请选择AI标签状态 ";
            render();
        });
        $(document).on("click.aiTagBatchSelector", function (e) {
            if (!$(e.target).closest("#aiTagBatchModal .ai-tag-batch-filter").length) closeFilter();
        });
        $("#aiTagBatchExpand").on("click", function () {
            var shown = $("#aiTagBatchSummaryLine").toggle().is(":visible");
            $(this).text(shown ? "收起" : "展开").attr("aria-expanded", shown ? "true" : "false");
        });
        $("#aiTagBatchList").on("change", ".ai-tag-batch-shop-check", function () {
            if (this.checked) selected[this.value] = true;
            else delete selected[this.value];
            render();
        }).on("change", ".ai-tag-batch-group-check", function () {
            var checked = this.checked;
            $(this).closest(".ai-tag-batch-group").find(".ai-tag-batch-shop-check").each(function () {
                if (checked) selected[this.value] = true;
                else delete selected[this.value];
            });
            render();
        });
        $("#aiTagBatchAll").on("change", function () {
            var checked = this.checked;
            $.each(visibleShops(), function (_, shop) {
                if (checked) selected[shop.id] = true;
                else delete selected[shop.id];
            });
            render();
        });
        $("#aiTagBatchModal").on("hidden.bs.modal", function () {
            loadSequence++;
            if (request) request.abort();
            request = null;
            closeFilter();
        });
        // 取消更新确认后保留商户选择弹窗的滚动锁。
        $("#aiTagUpdateConfirmModal").on("hidden.bs.modal", function () {
            if ($("#aiTagBatchModal").hasClass("in")) $("body").addClass("modal-open");
        });
        $("#aiTagBatchConfirm").on("click", function () {
            var shopIDs = ids();
            if (loading || submitting || !shopIDs.length) return;
            var update = mode === "update";
            var submitSequence = loadSequence;
            var submit = function () {
                if (loading || submitting || submitSequence !== loadSequence) return;
                submitting = true;
                updateSummary(visibleShops());
                $.ajax({
                    type: "POST",
                    url: update ? "/Shop/BatchUpdateAiTag" : "/Shop/BatchGenerateAiTag",
                    traditional: true,
                    data: { mallID: mallID, shopIDs: shopIDs },
                    success: function (res) {
                        if (res && (res.success || (!update && res.processed)) && submitSequence === loadSequence) {
                            $("#aiTagBatchModal").modal("hide");
                            if (typeof window.searchData === "function") window.searchData();
                        }
                        if (update && (!res || !res.success) && typeof window.searchData === "function") window.searchData();
                        App.showTips(res && (res.err || res.msg) ? (res.err || res.msg) : (update ? "批量更新请求失败" : "批量生成请求失败"));
                    },
                    error: function () { App.showTips(update ? "批量更新请求失败，请重试" : "批量生成请求失败，请重试"); },
                    complete: function () {
                        submitting = false;
                        if (submitSequence === loadSequence) updateSummary(visibleShops());
                        // 生成可能新增待更新数据，部分成功或失败后也重新核对可用性。
                        refreshUpdateQuota();
                    }
                });
            };
            if (update) {
                $("#aiTagUpdateSaveNotice").hide();
                $("#aiTagUpdateConfirmButton").off("click.aiTagUpdate").on("click.aiTagUpdate", function () {
                    $("#aiTagUpdateConfirmModal").modal("hide");
                    submit();
                });
                $("#aiTagUpdateConfirmModal").modal("show");
            } else {
                submit();
            }
        });
    }

    return { init: init };
})();
