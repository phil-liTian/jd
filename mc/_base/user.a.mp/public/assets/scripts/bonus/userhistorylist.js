var List = function () {

    var form = $('#formUserHistory');
    var temporaryCardno = 0;

    //积分历史列表
    var getHistoryList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNo").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
        }

        var params = {
            mallId: $("#MallID").val(),
            cardNo: $("#CardNo").val().trim(),
            mobile: $("#Mobile").val().trim(),
            bonusType: $("#BonusType").val(),
            // refID: $("#RefID").val(),
            bonusstartTime: $("#BonusStartTime").val(),
            bonusendTime: $("#BonusEndTime").val(),
            bonusVerifyStatus: $("#BonusVerifyStatus").val(),
            bonusAsyncStatus: $("#BonusAsyncStatus").val(),
            jsFunc: "List.getHistoryList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        MpService.Bonus.getUserHistoryList(params)
            .then(function (res) {
                App.unblockUI(pageContent);

                if (res.Code === 1 && res.Data) {
                    // 提取列表数据：API返回结构为 res.Data.Data[0].BonusHistoryUserList
                    var listData = res.Data.Data && res.Data.Data.length > 0 
                        ? res.Data.Data || [] 
                        : [];
                    
                    if (listData.length > 0) {
                        // 构造适配前端渲染的数据结构
                        var adaptedData = {
                            Items: listData,
                            PageIndex: res.Data.PageIndex || 1,
                            PageSize: res.Data.PageSize || App.PageSize,
                            Total: res.Data.TotalCount || listData.length
                        };
                        renderList(adaptedData);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                } else {
                    $('#divList').html("暂无数据");
                    App.showTips(res.Message || '查询失败');
                }
            })
            .catch(function (error) {
                console.log('Error fetching user history list:', error);
                App.unblockUI(pageContent);
                $('#divList').html("暂无数据");
                App.showTips('操作失败，请重试!');
            });
    }

    // 渲染列表
    function renderList(data) {
        if (!data || !data.Items || data.Items.length === 0) {
            $('#divList').html('<div style="text-align: center;padding-top:5px;">暂无数据</div>');
            return;
        }

        // 数据预处理：格式化每个列表项的显示字段
        var dataList = [];
        for (var i = 0; i < data.Items.length; i++) {
            var item = data.Items[i];
            var bonusTime = item.BonusTime && item.BonusTime !== '0001-01-01T00:00:00' ? formatDateTime(item.BonusTime) : '';
            // 兼容 BonusActionDesc 和 ActionName 字段
            var bonusAction = item.BonusAction !== 'BonusSum' ? (item.BonusActionDesc || item.ActionName || '') : '--';
            var bonus = item.Bonus != null ? Number(item.Bonus).toFixed(0) : '0';

            // 积分状态
            var auditStatus = '';
            // AuditStatus: 1=待审核, 2=已审核, 3=已作废
            if (item.AuditStatus === 3 || item.DataStatus === 'Invalid') {
                auditStatus = '已作废';
            } else if (item.AuditStatus === 2) {
                auditStatus = '已审核';
            } else if (item.AuditStatus === 1) {
                auditStatus = '待审核';
            } else {
                auditStatus = data.NormalStatusDesc || '正常';
            }

            // 异步处理状态
            var asyncStatus = item.BonusAsyncStatus ? (item.BonusAsyncStatusDesc || '') : '未设置';

            dataList.push({
                CardNo: item.CardNo || '-',
                OpenCardNo: item.OpenCardNo || '-',
                Mobile: item.Mobile || '-',
                BonusTime: bonusTime,
                BonusAction: bonusAction,
                Bonus: bonus,
                Creator: item.Creator || '-',
                CreateTime: formatDateTime(item.CreateTime),
                Desc: item.Desc || '',
                KfDesc: item.KfDesc || '',
                AuditStatus: auditStatus,
                AsyncStatus: asyncStatus
            });
        }

        // 获取模板并渲染
        var template = document.getElementById('b-template');
        if (!template) {
            console.error('Template not found: b-template');
            $('#divList').html('<div style="text-align: center;padding-top:5px;">模板加载失败</div>');
            return;
        }

        var templateStr = template.innerHTML;
        var html = nunjucks.renderString(templateStr, {
            dataList: dataList,
            mallID: $('#MallID').val()
        });

       

        $('#divList').html(html);

        // 渲染分页组件（始终显示分页器）
        if (data.Total > 0) {
            $('#pager').mcPager({
                pageIndex: data.PageIndex,
                pageSize: data.PageSize,
                total: data.Total,
                className: "pagination",
                ajaxProviderFormat: "List.getHistoryList({0})"
            });
        }
    }

    // 格式化日期时间
    function formatDateTime(dateTime) {
        if (!dateTime) return '-';
        var date = new Date(dateTime);
        var year = date.getFullYear();
        var month = ('0' + (date.getMonth() + 1)).slice(-2);
        var day = ('0' + date.getDate()).slice(-2);
        var hours = ('0' + date.getHours()).slice(-2);
        var minutes = ('0' + date.getMinutes()).slice(-2);
        var seconds = ('0' + date.getSeconds()).slice(-2);
        return year + '-' + month + '-' + day + ' ' + hours + ':' + minutes + ':' + seconds;
    }

    //Excel导出
    var listExport = function () {

        var params = {
            mallId: $('#MallID').val(),
            cardNo: $('#CardNo').val().trim(),
            mobile: $('#Mobile').val().trim(),
            bonusstartTime: $('#BonusStartTime').val(),
            bonusendTime: $("#BonusEndTime").val(),
            bonusType: $("#BonusType").val(),
            bonusVerifyStatus: $("#BonusVerifyStatus").val(),
            bonusAsyncStatus: $("#BonusAsyncStatus").val(),
            exportCount: $(":radio[name='exportCount']:checked").val()
        };

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: params,
            url: "/api/user/Bonus/UserHistoryExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res !== "") {
                    App.unblockUI(pageContent);
                    $("#divMsg2").html(res.Message);
                    $("#divexporExcel").modal('show');
                } else {
                    $('#divList').html("暂无数据");
                }
                // getting = false;
            }
        });

        // MpService.Bonus.exportUserHistory(params)
        //     .then(function() {
        //         App.unblockUI(pageContent);
        //         $("#divMsg2").html("导出成功，请查看下载文件");
        //         $("#divexporExcel").modal('show');
        //     })
        //     .catch(function(error) {
        //         App.unblockUI(pageContent);
        //         $("#divMsg2").html("导出失败，请稍后去下载中心查看");
        //         $("#divexporExcel").modal('show');
        //     });
    }

    var handleEdit = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $('#btnRefresh').click(function () {
            getHistoryList();
        });

        $('#btnExport').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportOK').click(function () {
            listExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
        
        $('#btnSearch').click(function () {
            getHistoryList();
        });
    }
    return {
        init: function () {
            handleEdit();
            getHistoryList();
        },
        getHistoryList: getHistoryList,
    };

}();