var List = function () {
    var form = $('#formInfo');

    // 格式化日期时间
    var formatDateTime = function(dateStr) {
        if (!dateStr) return '-';
        var d = new Date(dateStr);
        var year = d.getFullYear();
        var month = ('0' + (d.getMonth() + 1)).slice(-2);
        var day = ('0' + d.getDate()).slice(-2);
        var hour = ('0' + d.getHours()).slice(-2);
        var minute = ('0' + d.getMinutes()).slice(-2);
        var second = ('0' + d.getSeconds()).slice(-2);
        return year + '-' + month + '-' + day + ' ' + hour + ':' + minute + ':' + second;
    };

    // 渲染列表（使用模板）
    var renderList = function(data) {
        if (!data || !data.Items || data.Items.length === 0) {
            return NoDataTemplate.div();
        }

        // 处理数据，添加序号和格式化时间
        var dataList = [];
        for (var i = 0; i < data.Items.length; i++) {
            var item = data.Items[i];
            dataList.push({
                ID: item.ID,
                RowNum: (data.PageIndex - 1) * data.PageSize + i + 1,
                CardNo: item.CardNo || '-',
                Mobile: item.Mobile || '-',
                Amount: item.Amount || 0,
                AuditAmount: item.AuditAmount || '-',
                TradeTime: formatDateTime(item.TradeTime),
                AuditStatus: item.AuditStatus,
                Auditor: item.Auditor || '-',
                AuditTime: formatDateTime(item.AuditTime),
                PhotoUrl: (item.PhotoList && item.PhotoList.length > 0) ? item.PhotoList[0] : ''
            });
        }

        // 获取模板并渲染
        var template = document.getElementById('b-template');
        if (!template) {
            console.error('Template not found: b-template');
            return '<div class="tableinner fixed_table"><table class="table table-striped table-bordered table-hover"><tbody><tr><td colspan="10" style="text-align: center">模板加载失败</td></tr></tbody></table></div>';
        }
        
        var templateStr = template.innerHTML;
        var html = nunjucks.renderString(templateStr, {
            dataList: dataList,
            mallID: $('#MallID').val()
        });
        
        return html;
    };

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var params = {
            taskID: $('#TaskID').val().trim(),
            mallID: $('#MallID').val(),
            pageIndex: pageIndex,
            pageSize: 20,
            groupID: App.getQueryStringByName('groupID')
        };

        console.log('[消费积分审计记录] 搜索参数:', params);
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        MpService.ConsumeAudit.getRecordListView(params).then(function(res) {
            App.unblockUI(pageContent);
            console.log('[消费积分审计记录] 搜索结果:', res);
            if (res.Code === 1 && res.Data) {
                var listHtml = renderList(res.Data);
                $('#list').html(listHtml);
                
                // 初始化分页
                $('#list').append('<div id="pager"></div>');
                $('#pager').mcPager({
                    pageIndex: res.Data.PageIndex,
                    pageSize: res.Data.PageSize,
                    total: res.Data.Total,
                    onPageChange: function(pageIndex) {
                        searchData(pageIndex);
                    }
                });
            } else {
                console.warn('[消费积分审计记录] 搜索返回数据为空或失败:', res);
                $('#list').html(renderList(null));
            }
            fixedTableColumn();
        }).catch(function(err) {
            App.unblockUI(pageContent);
            console.error('[消费积分审计记录] 搜索请求异常:', err);
            App.showTips('操作失败，请重试!');
        });

        return false;
    };

    //查看消费图片
    var showConsPhoto = function (src) {
        $("#divConsPhoto").modal('show');
        $("#consPhotoImg").attr("src", src);
    };

    //查看消费积分详情
    // MpService 中缺少此接口（GetConsBonusHistoryByID），暂时保留 $.ajax 调用
    var conBonusDetail = function (id) {
        var data = {
            id: id,
            mallID:$("#MallID").val()
        };

        console.log('[消费积分审计记录] 查看详情参数:', data);
        $("#lbCardNo").text("");
        $("#lbMobile").text("");
        $("#lbDeviceID").text("");
        $("#lbPayType").text("");
        $("#lbOrderTotalAmount").text("");
        $("#lbPromotionTotalAmount").text("");
        $("#lbDesc").text("");
        $("#lbAuditor").text("");
        $("#divConsumePayDetail table tbody tr").remove();
        $("#divConsumePromotionDetail table tbody tr").remove();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: data,
            url: "/ConsumeAudit/GetConsBonusHistoryByID",
            success: function (res) {
                App.unblockUI(pageContent);
                console.log('[消费积分审计记录] 详情返回结果:', res);
                if (res.data != null && res.data != "") {
                    if (!isNullOrEmpty(res.data.CardNo)) {
                        $("#lbCardNo").text(res.data.CardNo);
                    }
                    if (!isNullOrEmpty(res.data.Mobile)) {
                        $("#lbMobile").text(res.data.Mobile);
                    }
                    if (!isNullOrEmpty(res.data.DeviceID)) {
                        $("#lbDeviceID").text(res.data.DeviceID);
                    }
                    if (!isNullOrEmpty(res.data.PayType) && res.data.PayType != 0) {
                        var payTypeObj = consumePayList.find(t => t.Key == res.data.PayType);
                        if (payTypeObj != null && payTypeObj != undefined) {
                            $("#lbPayType").text(payTypeObj.Value);
                        }
                    }
                    if (!isNullOrEmpty(res.data.OrderTotalAmount)) {
                        $("#lbOrderTotalAmount").text(res.data.OrderTotalAmount);
                    }
                    if (!isNullOrEmpty(res.data.PromotionTotalAmount)) {
                        $("#lbPromotionTotalAmount").text(res.data.PromotionTotalAmount);
                    }
                    if (!isNullOrEmpty(res.data.Desc)) {
                        $("#lbDesc").text(res.data.Desc);
                    }
                    if (!isNullOrEmpty(res.data.Auditor)) {
                        $("#lbAuditor").text(res.data.Auditor);
                    }
                    if (res.data.ConsumePayList != null && res.data.ConsumePayList.length > 0) {
                        var payTr = "";
                        for (var i = 0; i < res.data.ConsumePayList.length; i++) {
                            var consPay = res.data.ConsumePayList[i];
                            var payTypeObj = consumePayList.find(t => t.Key == consPay.PayType);
                            var payTypeName = "";
                            if (payTypeObj != null && payTypeObj != undefined) {
                                payTypeName = payTypeObj.Value;
                            }
                            payTr += "<tr><td>" + payTypeName + "</td><td>" + consPay.Amount + "</td><td>" + consPay.PayNo +"</td></tr>";
                        }
                        $("#divConsumePayDetail table tbody").append(payTr);
                    }
                    if (res.data.ConsumePromotionList != null && res.data.ConsumePromotionList.length > 0) {
                        var promotionTr = "";
                        for (var i = 0; i < res.data.ConsumePromotionList.length; i++) {
                            var consPromotion = res.data.ConsumePromotionList[i];
                            var proTypeObj = consumePromotionTypeList.find(t => t.Key == consPromotion.PayType);
                            var proTypeName = "";
                            if (proTypeObj != null && proTypeObj != undefined) {
                                proTypeName = proTypeObj.Value;
                            }
                            promotionTr += "<tr><td>" + proTypeName + "</td><td>" + consPromotion.Desc + "</td><td>" + consPromotion.Amount + "</td></tr>";
                        }
                        $("#divConsumePromotionDetail table tbody").append(promotionTr);
                    }
                    $("#divConsBonusHistoryInfo").modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                console.error('[消费积分审计记录] 详情请求异常:', res);
                App.showTips('操作失败，请重试!');
            }
        });
    };

    //处理表单
    var handleForm = function () {
        //查询
        $('#btnSearch').click(function () {
            searchData();
        });

        //返回任务列表
        $('#btnBackToList').click(function () {
            var url = Menu.siteUrl + 'ConsumeAudit/ConsumeBonusAuditTaskList?mallID=' + $('#MallID').val();
            window.location.href = url;
        });

        //展开消费积分审计商户信息
        $('#btnShowShopInfo').click(function () {
            $("#divAuditShopInfo").modal('show');
        });

        //导出数据
        $('#exporExcel').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
    }
    var ExporExcel = {
        init: function () {
            $('#btnExportOK').click(function () {
                ExporExcel.Expor();
            });
        },
        Expor: function () {
            var params = {
                taskID: $('#TaskID').val().trim(),
                mallID: $('#MallID').val(),
                exportCount: $(":radio[name='exportCount']:checked").val()
            };

            console.log('[消费积分审计记录] 导出参数:', params);
            MpService.ConsumeAudit.exportRecords(params).then(function(res) {
                console.log('[消费积分审计记录] 导出结果:', res);
            }).catch(function(err) {
                console.error('[消费积分审计记录] 导出异常:', err);
                App.showTips('导出失败，请重试！');
            });
            $("#divExportTipsForm").modal("hide");
            $("#divExporExcelMsg").html("导出任务已提交，请等待下载");
            $("#divExporExcel").modal('show');
        }
    }

    // 加载任务详情
    var loadTaskDetail = function() {
        var params = {
            taskID: $('#TaskID').val(),
            mallID: $('#MallID').val()
        };

        console.log('[消费积分审计记录] 加载任务详情参数:', params);

        MpService.ConsumeAudit.getAuditPage(params).then(function(res) {
            console.log('[消费积分审计记录] 任务详情返回:', res);
            if (res.isSuccess && res.AuditTask) {
                // 填充任务详情到页面（字段首字母大写）
                var data = res.AuditTask;
                $('#spTaskName').text(data.TaskName || '-');
                
                // 任务状态：0-待开始，1-进行中，2-已完成，3-已终止
                var statusText = '-';
                if (data.TaskStatus === 0) statusText = '待开始';
                else if (data.TaskStatus === 1) statusText = '进行中';
                else if (data.TaskStatus === 2) statusText = '已完成';
                else if (data.TaskStatus === 3) statusText = '已终止';
                $('#spTaskStatus').text(statusText);
                
                // 显示审计目标百分比
                if (data.AuditTargetPercentage) {
                    $('#spTaskStatus').append(' (审计目标: ' + data.AuditTargetPercentage + '%)');
                }
                
                // 其他字段需要从其他接口或页面获取
                $('#spBonusTime').text('-');
                $('#spConsumeTime').text('-');
                $('#spAmount').text('-');
                $('#spBonus').text('-');
                $('#spOrigin').text('-');
                $('#spShop').text('-');
                
                // 保存错误类型列表供后续使用
                if (res.ErrorTypeList) {
                    window.errorTypeList = res.ErrorTypeList;
                }
            }
        }).catch(function(err) {
            console.error('[消费积分审计记录] 加载任务详情失败:', err);
        });
    };

    return {
        init: function () {
            handleForm();
            loadTaskDetail();
            searchData();
            ExporExcel.init();
            window.searchData = searchData;
            window.conBonusDetail = conBonusDetail;
            window.showConsPhoto = showConsPhoto;
        }
    };
}();