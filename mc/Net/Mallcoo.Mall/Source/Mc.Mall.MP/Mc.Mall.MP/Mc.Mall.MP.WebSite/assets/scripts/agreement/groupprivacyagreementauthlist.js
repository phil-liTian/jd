var List = function () {
    var form = $('#formInfo');

    // 设置默认时间范围（最近7天）
    var setDefaultDateRange = function () {
        var endDate = new Date();
        var startDate = new Date();
        startDate.setDate(endDate.getDate() - 6); // 最近7天（包含今天）

        var formatDate = function (date) {
            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var day = String(date.getDate()).padStart(2, '0');
            return year + '-' + month + '-' + day;
        };

        $("#AuthTimeStart").val(formatDate(startDate));
        $("#AuthTimeEnd").val(formatDate(endDate));
    };

    // 验证时间范围
    var validateDateRange = function () {
        var startTime = $("#AuthTimeStart").val();
        var endTime = $("#AuthTimeEnd").val();

        // 检查必填项
        if (!startTime || startTime.trim() === "") {
            App.showTips('授权开始时间不能为空!');
            return false;
        }

        if (!endTime || endTime.trim() === "") {
            App.showTips('授权结束时间不能为空!');
            return false;
        }

        // 检查时间格式和有效性
        var startDate = new Date(startTime);
        var endDate = new Date(endTime);

        if (isNaN(startDate.getTime()) || isNaN(endDate.getTime())) {
            App.showTips('请输入有效的日期格式!');
            return false;
        }

        // 检查开始时间不能大于结束时间
        if (startDate > endDate) {
            App.showTips('开始时间不能大于结束时间!');
            return false;
        }

        // 检查时间区间不能超过7天
        var timeDiff = endDate.getTime() - startDate.getTime();
        var daysDiff = Math.ceil(timeDiff / (1000 * 3600 * 24));

        if (daysDiff > 6) { // 7天区间实际相差6天
            App.showTips('时间区间不能超过7天!');
            return false;
        }

        return true;
    };

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        // 验证时间范围
        if (!validateDateRange()) {
            return false;
        }

        var rqData = "mgroupID=" + $('#GroupID').val();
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
            url: "/GroupAgreement/GroupPrivacyAgreementAuthListView?groupID=" + App.getQueryStringByName('groupID'),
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
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        // 监听日期选择变化，实时验证
        $("#AuthTimeStart, #AuthTimeEnd").on('changeDate', function () {
            // 延迟验证，确保日期选择完成
            setTimeout(function () {
                var startTime = $("#AuthTimeStart").val();
                var endTime = $("#AuthTimeEnd").val();
                
                if (startTime && endTime) {
                    var startDate = new Date(startTime);
                    var endDate = new Date(endTime);
                    
                    if (startDate > endDate) {
                        App.showTips('开始时间不能大于结束时间!');
                        return;
                    }
                    
                    var timeDiff = endDate.getTime() - startDate.getTime();
                    var daysDiff = Math.ceil(timeDiff / (1000 * 3600 * 24));
                    
                    if (daysDiff > 6) {
                        App.showTips('时间区间不能超过7天!');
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
            setDefaultDateRange(); // 设置默认时间范围
            searchData();
            window.searchData = searchData;
        },
    };
}();