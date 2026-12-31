var List = function () {
    var form = $('#formInfo');

    // 设置默认时间（最近7天）
    var setDefaultDates = function () {
        var today = new Date();
        var sevenDaysAgo = new Date();
        sevenDaysAgo.setDate(today.getDate() - 6); // 包含今天，所以是减6天
        
        var formatDate = function (date) {
            var year = date.getFullYear();
            var month = ('0' + (date.getMonth() + 1)).slice(-2);
            var day = ('0' + date.getDate()).slice(-2);
            return year + '-' + month + '-' + day;
        };
        
        $('#AuthTimeStart').val(formatDate(sevenDaysAgo));
        $('#AuthTimeEnd').val(formatDate(today));
    };

    // 验证时间范围
    var validateDateRange = function () {
        var startDate = $('#AuthTimeStart').val();
        var endDate = $('#AuthTimeEnd').val();
        
        if (!startDate || !endDate) {
            App.showTips('授权开始时间和结束时间为必填项！');
            return false;
        }
        
        var start = new Date(startDate);
        var end = new Date(endDate);
        
        if (start > end) {
            App.showTips('开始时间不能大于结束时间！');
            return false;
        }
        
        // 计算时间差（毫秒）
        var timeDiff = end.getTime() - start.getTime();
        // 转换为天数
        var daysDiff = Math.ceil(timeDiff / (1000 * 3600 * 24));
        
        if (daysDiff > 7) {
            App.showTips('查询时间范围不能超过7天！');
            return false;
        }
        
        return true;
    };

    //搜索
    var searchData = function (pageIndex) {
        // 验证时间范围
        if (!validateDateRange()) {
            return false;
        }
        
        pageIndex = pageIndex || 1;

        var rqData = "mallId=" + $('#MallID').val();
        rqData += "&userID=" + $("#UserID").val();
        rqData += "&userAgreementID=" + $("#UserAgreementID").val();
        rqData += "&lightUserID=" + $("#LightUserID").val();
        rqData += "&authTimeStart=" + $("#AuthTimeStart").val();
        rqData += "&authTimeEnd=" + $("#AuthTimeEnd").val();
        rqData += "&authDataSource=" + $("#DataSource").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Agreement/PrivacyAgreementAuthListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //处理表单
    var handleForm = function () {
        // 设置默认时间
        setDefaultDates();
        
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        // 绑定时间选择器的change事件，实时验证
        $('#AuthTimeStart, #AuthTimeEnd').on('changeDate', function () {
            // 延迟验证，确保两个时间都已更新
            setTimeout(function () {
                var startDate = $('#AuthTimeStart').val();
                var endDate = $('#AuthTimeEnd').val();
                
                if (startDate && endDate) {
                    var start = new Date(startDate);
                    var end = new Date(endDate);
                    
                    if (start > end) {
                        App.showTips('开始时间不能大于结束时间！');
                        return;
                    }
                    
                    var timeDiff = end.getTime() - start.getTime();
                    var daysDiff = Math.ceil(timeDiff / (1000 * 3600 * 24));
                    
                    if (daysDiff > 7) {
                        App.showTips('查询时间范围不能超过7天！');
                    }
                }
            }, 100);
        });

        $('#btnSearch').click(function () {
            searchData();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        },
    };
}();