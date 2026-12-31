var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var params = {
            nickName: $('#formInfo #NickName').val(),
            mobile: $('#Mobile').val().trim(),
            cardno: $('#CardNo').val(),
            checkintimestart: $('#CheckinTimeStart').val(),
            checkintimeend: $('#CheckinTimeEnd').val(),
            mallid: $('#MallID').val(),
            getStatus: $('#GetStatus').val(),
            giveStatus: $('#GiveStatus').val(),
            pageindex: pageIndex,
            pagesize: 20
        };

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        MpService.Checkin.getRecordListView(params).then(function (res) {
            App.unblockUI(pageContent);

            if (res.Code === 1 && res.Data) {
                // 渲染列表数据
                renderList(res.Data);
                initOperate();
            } else {
                App.showTips(res.Message || '查询失败');
            }
        }).catch(function (error) {
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', error)
            App.unblockUI(pageContent);
            App.showTips('操作失败，请重试!');
        });

        return false;
    }

    //导出
    var showExport = function () {
        var rqData = "nickName=" + $('#formInfo #NickName').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&cardno=" + $('#CardNo').val();
        rqData += "&checkInTime=" + $('#CheckInTime').val();
        rqData += "&giveStatus=" + $('#GiveStatus').val();
        rqData += "&checkintimestart=" + $('#CheckinTimeStart').val();
        rqData += "&checkintimeend=" + $('#CheckinTimeEnd').val();
        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&getStatus=" + $('#GetStatus').val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/api/user/checkin/exportCheckInRecordByCondition?" + rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) {
                if (status == 'timeout') {
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
            }
        });
    }


    //处理表单
    var handleForm = function () {



        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: false,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });

        $('#exportexcel').click(function () {
            showExport();
        });
    }

    var initOperate = function () {
        $("a[name='Resend']").click(function () {
            if (confirm("确认要重发该记录的奖励吗？")) {
                var checkInId = $(this).attr("data-ID");
                var mallId = $(this).attr("data-MallID");

                var params = {
                    mallId: mallId,
                    checkInId: checkInId
                };

                var pageContent = $('#list').closest('.portlet');
                App.blockUI(pageContent, false);

                MpService.Checkin.reward(params).then(function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code === 1) {
                        App.showTips("奖励重发成功！", 1500, function () {
                            searchData();
                        });
                    } else {
                        App.showTips(res.Message || '奖励重发失败', 5000);
                    }
                }).catch(function (error) {
                    App.unblockUI(pageContent);
                    App.showTips('奖励重发失败，请重试', 5000);
                });
            }
        });

        $("a[name='LockOverErrMessage']").click(function () {
            var message = $(this).attr("data-Message");

            $("#divErrMsg").html("发放失败原因：" + message);
            $("#showMsg").modal('show');
        });

        $("a[name='OppUserBonusAdd']").click(function () {
            var rqData = "mallID=" + $("#MallID").val();
            rqData += "&groupID=5";//+ App.getQueryStringByName('groupID');
            window.open("/Bonus/UserBonusAdd?" + rqData);
        });
    };

    //渲染列表数据（使用 Nunjucks 模板）
    var renderList = function (data) {
        if (!data || !data.Data || data.Data.length === 0) {
            var noDataHtml = '<div class="tableinner fixed_table"><table class="table table-striped table-bordered table-hover"><tbody><tr><td style="text-align: center" colspan="9">暂无数据....</td></tr></tbody></table></div>';
            $('#list').html(noDataHtml);
            return;
        }

        // 获取 Nunjucks 模板
        var template = document.getElementById('checkin-record-list-template');
        if (!template) {
            console.error('未找到签到记录列表模板: checkin-record-list-template');
            return;
        }

        var templateHtml = template.innerHTML;

        // 处理列表数据，准备渲染上下文
        var list = data.Data.map(function (item) {
            return {
                ID: item.ID || item.Id || '',
                MallID: item.MallID || item.MallId || '',
                CheckinTime: formatDateTime(item.CheckinTime),
                CardNo: item.CardNo || '-',
                NickName: maskNickName(item.NickName, data.IsSNickName),
                Mobile: maskMobile(item.Mobile, data.IsSMobile),
                ContinuousDayCount: item.ContinuousDays || item.ContinuousDayCount || 0,
                RewardType: item.RewardType || 0,
                RewardName: item.RewardName || '-',
                RewardValue: item.RewardValue || '-',
                GetStatus: item.GetStatus || 0,
                GiveStatus: item.GiveStatus || 0,
                GiveFailMsg: item.GiveFailMsg || ''
            };
        });

        // 使用 Nunjucks 渲染模板
        var html = nunjucks.renderString(templateHtml, {
            list: list
        });

        // 分页控件
        if (data.TotalCount > data.PageSize) {
            html += '<div class="paging_bootstrap">';
            html += '<div id="pager" class="pager"></div>';
            html += '</div>';
        }

        $('#list').html(html);

        // 渲染分页组件
        if (data.TotalCount > data.PageSize) {
            $('#pager').mcPager({
                pageIndex: data.PageIndex || 1,
                pageSize: data.PageSize,
                total: data.TotalCount,
                className: "pagination",
                ajaxProviderFormat: "List.searchData({0})"
            });
        }
    };

    //获取领取状态文本
    var getStatusText = function (status) {
        if (status === 1) return '已领取';
        if (status === 2) return '未领取';
        return '';
    };

    //获取发放状态文本
    var getGiveStatusText = function (status) {
        if (status === 1) return '发放成功';
        if (status === 2) return '发放失败';
        return '';
    };

    //获取奖励类型文本
    var getRewardText = function (item) {
        if (!item.RewardType) return '';
        if (item.RewardType === 1) return '积分（' + (item.Points || 0) + '）';
        if (item.RewardType === 2) return (item.CouponRewardTitle || '') + '（' + (item.CouponCount || 0) + '张）';
        if (item.RewardType === 3) return (item.LotteryName || '') + '（' + (item.LotteryCount || 0) + '次）';
        return '';
    };

    //时间格式化
    var formatDateTime = function (dateTimeStr) {
        if (!dateTimeStr) return '-';
        try {
            var date = new Date(dateTimeStr);
            var y = date.getFullYear();
            var m = ('0' + (date.getMonth() + 1)).slice(-2);
            var d = ('0' + date.getDate()).slice(-2);
            var h = ('0' + date.getHours()).slice(-2);
            var min = ('0' + date.getMinutes()).slice(-2);
            var s = ('0' + date.getSeconds()).slice(-2);
            return y + '-' + m + '-' + d + ' ' + h + ':' + min + ':' + s;
        } catch (e) {
            return dateTimeStr;
        }
    };

    //昵称脱敏
    var maskNickName = function (nickName, isSensitive) {
        if (!nickName) return '-';
        if (!isSensitive) return nickName;
        if (nickName.length <= 1) return nickName;
        return nickName.charAt(0) + nickName.slice(1).replace(/./g, '*');
    };

    //手机号脱敏
    var maskMobile = function (mobile, isSensitive) {
        if (!mobile) return '-';
        if (!isSensitive) return mobile;
        if (mobile.length < 7) return mobile;
        return mobile.substring(0, 3) + '****' + mobile.substring(mobile.length - 4);
    };

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            //window.showExport = showExport;
        },
        searchData: searchData
    };
}();