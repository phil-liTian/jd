var List = function () {
    // 渲染统计视图（使用 Nunjucks 模板：ReceiptDosageStatisticListView.njk）
    var renderStatisticView = function (data) {
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', data)
        if (!data) {
            return '<div class="row"><div class="col-md-12"><p style="text-align:center;">' + NoDataTemplate.div() + '</p></div></div>';
        }

        var formatStat = function (val) {
            if (val && val > 0) return val;
            return '暂无';
        };
        var formatRatio = function (val) {
            if (val && val > 0) return val + '%';
            return '暂无';
        };

        var template = document.getElementById('dosage-statistic-list-template');
        if (!template) {
            console.error('[AiReceiptSaaS] 找不到模板 #dosage-statistic-list-template');
            return '';
        }
        var templateHtml = template.innerHTML;

        return nunjucks.renderString(templateHtml, {
            aiDiscernCountText: formatStat(data.AiDiscernCount),
            posTicketBonusSumCountText: formatStat(data.PosTicketBonusSumCount),
            submitRatioText: formatRatio(data.SubmitRatio),
            posTicketBonusApprovedCountText: formatStat(data.PosTicketBonusApprovedCount),
            approvedRatioText: formatRatio(data.ApprovedRatio),
            passCountText: formatStat(data.PassCount),
            passRatioText: formatRatio(data.PassRatio)
        });
    };

    //搜索
    var searchData = function () {
        
        if (isNullOrEmpty($("#StartTime").val()) || isNullOrEmpty($("#EndTime").val())) {
            App.showTips("请选择时间范围");
            return false;
        }
        
        var startTime = moment($("#StartTime").val());
        var endTime = moment($("#EndTime").val());
        if (endTime.diff(startTime, 'day') > 400) {
            App.showTips("时间最大跨度不能超过400天！");
            return false;
        }

        var params = {
            mallID: $("#MallID").val(),
            startTime: $("#StartTime").val(),
            endTime: $("#EndTime").val()
        };

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        MpService.AiReceiptSaaS.getDosageStatisticList(params).then(function (res) {
            App.unblockUI(pageContent);
            if (res && res.Data) {
                $('#list').html(renderStatisticView(res.Data));
            } else {
                $('#list').html(renderStatisticView(null));
            }
        }).catch(function (err) {
            App.unblockUI(pageContent);
            App.showTips('操作失败，请重试!');
        });

        return false;
    };

    var handleForm = function () {
        // 时间默认值：若未填充则初始化为 [一个月前, 今天]
        if (!$('#StartTime').val()) {
            $('#StartTime').val(moment().subtract(1, 'months').format('YYYY-MM-DD'));
        }
        if (!$('#EndTime').val()) {
            $('#EndTime').val(moment().format('YYYY-MM-DD'));
        }

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });
    };

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        }
    };
}();