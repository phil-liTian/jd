var List = function () {
    var temporaryCardno = 0;
    var form = $('#formRank');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNo").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
        }

        var params = {
            cardNo: $('#CardNo').val().trim(),
            mobile: $('#Mobile').val().trim(),
            tradeStartTime: $('#TradeStartTime').val(),
            tradeEndTime: $('#TradeEndTime').val(),
            returnBonusStartTime: $('#ReturnBonusStartTime').val(),
            returnBonusEndTime: $('#ReturnBonusEndTime').val(),
            tradeSerialNo: $('#TradeSerialNo').val().trim(),
            shopName: $('#ShopName').val().trim(),
            mallid: $('#MallID').val(),
            bonusNeedDifference: $('#IsBonusNeedDifference').val(),
            bonusSyncState: $('#BonusSyncState').val(),
            status: $('#Status').val(),
            pageIndex: pageIndex,
            pageSize: 20
        };

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        MpService.Bonus.getReturnBonusHistoryList(params)
            .then(function (res) {
                App.unblockUI(pageContent);

                if (res.Code === 1 && res.Data) {
                    // 前端渲染列表（需要实现 renderList 函数）
                    if (res.Data.Items && res.Data.Items.length > 0) {
                        renderList(res.Data);
                    } else {
                        $('#list').html(NoDataTemplate.div());
                    }
                } else {
                    $('#list').html(NoDataTemplate.div());
                    App.showTips(res.Message || '查询失败');
                }
                fixedTableColumn();
            })
            .catch(function (error) {
                App.unblockUI(pageContent);
                $('#list').html(NoDataTemplate.div());
                App.showTips('操作失败，请重试!');
            });

        return false;
    }

    // 渲染列表
    function renderList(data) {
        if (!data || !data.Items || data.Items.length === 0) {
            $('#list').html(NoDataTemplate.div());
            return;
        }

        // 处理数据
        var dataList = [];
        for (var i = 0; i < data.Items.length; i++) {
            var item = data.Items[i];
            var consumeAmount = item.ConsumeAmount != null ? Number(item.ConsumeAmount).toFixed(2) : '0.00';
            var returnAmount = item.ReturnAmount != null ? Number(item.ReturnAmount).toFixed(2) : '0.00';

            dataList.push({
                ID: item.ID || '-',
                CardNo: item.CardNo || '-',
                Mobile: item.Mobile || '-',
                TradeTime: formatDateTime(item.TradeTime),
                TradeSerialNo: item.TradeSerialNo || '-',
                ConsumeAmount: consumeAmount,
                CommercialTypeName: item.CommercialTypeName || '-',
                ShopName: item.ShopName || '-',
                CreateTime: formatDateTime(item.CreateTime),
                ReturnAmount: returnAmount,
                ComsumeBonus: item.ComsumeBonus || '-',
                RealBonus: item.RealBonus || '-',
                BonusAmountDifference: item.BonusAmountDifference || '-',
                Remarks: item.Remarks || '-',
                Updator: item.Updator || '-',
                ChannelDesc: item.ChannelDesc || '-',
                IsBonusNeedDifference: item.IsBonusNeedDifference,
                BonusSyncStateDesc: item.BonusSyncStateDesc || '-',
                BonusSyncState: item.BonusSyncState,
                BonusErrMsg: item.BonusErrMsg || '-',
                StatusCss: item.StatusCss || '',
                StatusDesc: item.StatusDesc || '-',
                UID: item.UID,
                BonusDifference: item.BonusDifference,
                MallID: item.MallID || $('#MallID').val()
            });
        }

        // 获取模板并渲染
        var template = document.getElementById('b-template');
        if (!template) {
            console.error('Template not found: b-template');
            $('#list').html('<div style="text-align: center;padding-top:5px;">模板加载失败</div>');
            return;
        }

        var templateStr = template.innerHTML;
        var html = nunjucks.renderString(templateStr, {
            dataList: dataList,
            mallID: $('#MallID').val()
        });

        // 分页
        if (data.Total > data.PageSize) {
            html += '<div class="row"><div class="col-md-12"><div class="dataTables_paginate paging_bootstrap">';
            html += '<div id="pager" class="pager"></div>';
            html += '</div></div></div>';
        }

        $('#list').html(html);

        // 渲染分页组件
        if (data.Total > data.PageSize) {
            $('#pager').mcPager({
                pageIndex: data.PageIndex,
                pageSize: data.PageSize,
                total: data.Total,
                onPageChange: function(pageIndex) {
                    searchData(pageIndex);
                }
            });
        }
    }

    // 跳转到查看详情页面
    function goToDetail(recordID, mallID) {
        var groupID = window.groupID || '';
        var url = Menu.siteUrl + 'Bonus/ReturnBonusHistoryDetail?rid=' + recordID + '&mallID=' + mallID + '&groupID=' + groupID;
        window.open(url, '_blank');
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
        return year + '-' + month + '-' + day + ' ' + hours + ':' + minutes;
    }

    //导出
    var showExport = function () {
        var params = {
            cardNo: $('#CardNo').val(),
            mobile: $('#Mobile').val().trim(),
            tradeStartTime: $('#TradeStartTime').val(),
            tradeEndTime: $('#TradeEndTime').val(),
            returnBonusStartTime: $('#ReturnBonusStartTime').val(),
            returnBonusEndTime: $('#ReturnBonusEndTime').val(),
            tradeSerialNo: $('#TradeSerialNo').val(),
            shopName: $('#ShopName').val(),
            mallid: $('#MallID').val(),
            bonusNeedDifference: $('#IsBonusNeedDifference').val(),
            bonusSyncState: $('#BonusSyncState').val(),
            status: $('#Status').val(),
            exportCount: $(":radio[name='exportCount']:checked").val()
        };

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        MpService.Bonus.exportReturnBonusHistory(params)
            .then(function() {
                App.unblockUI(pageContent);
                $("#divMsg").html("导出成功，请查看下载文件");
                $("#divTipsForm").modal('show');
            })
            .catch(function(error) {
                App.unblockUI(pageContent);
                $("#divMsg").html("导出失败，请稍后去下载中心查看");
                $("#divTipsForm").modal('show');
            });
    }

    var differenceSave = function (CID,UserID,ReturnAmount, ComsumeBonus, RealBonus, BonusDifference) {
        $("#ReturnAmount").text(ReturnAmount+" 元");
        $("#ComsumeBonus").text(ComsumeBonus + " 积分");
        $("#RealBonus").text(RealBonus + " 积分");
        $("#BonusDifference").text(BonusDifference + " 积分");

        $("#divShowRank").modal('show');

        $("#btnPostRank").unbind().bind("click", function () {
            //var returnAmount = $("#ReturnAmount").val() == undefined || $("#ReturnAmount").val() == "" ? 0 : $("#ReturnAmount").val();
            var returnAmountDifference = $("#ReturnAmountDifference").val() == undefined || $("#ReturnAmountDifference").val() == "" ? 0 : $("#ReturnAmountDifference").val();
            if (form.validate().form()) {
                var pageContent = $('#form');
                App.blockUI(pageContent, false);

                var params = {
                    mallID: $("#MallID").val(),
                    cid: CID,
                    returnAmountDifference: returnAmountDifference
                };

                MpService.Bonus.saveReturnBonusDifference(params)
                    .then(function (res) {
                        App.unblockUI(pageContent);

                        if (res.Code === 1) {
                            $('#modal_tip_body').html('处理成功！');
                            $('#modal_tip').modal('show');
                            setTimeout(function () {
                                $('#modal_tip').modal('hide');
                                window.location.reload();
                            }, 2000);
                        } else {
                            $('#modal_tip_body').html(res.Message || '处理失败');
                            $('#modal_tip').modal('show');
                        }
                    })
                    .catch(function (error) {
                        App.unblockUI(pageContent);

                        $('#modal_tip_body').html('操作失败，请重试!');
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            window.location.reload();
                        }, 3000);
                    });
            }
        });
    }

    jQuery.validator.addMethod("IsIntGtZero", function (value, element) {
        value = parseFloat(value);
        return this.optional(element) || value > 0;
    }, "请输入合法数字");

    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {

            },

            messages: {

            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });

        $('#exportexcel').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportOK').click(function () {
            showExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
        $("#ReturnAmountDifference").rules("add", { required: true, IsIntGtZero: true, messages: { required: "请输入金额", IsIntGtZero: "金额必须大于0" } });
    }

    return {
        init: function () {
            // 从 URL 获取 groupID
            window.groupID = App.getQueryStringByName('groupID') || '';
            
            handleForm();
            searchData();
            window.searchData = searchData;
            window.showExport = showExport;
            window.differenceSave = differenceSave;
            window.goToDetail = goToDetail;
        }
    };
}();