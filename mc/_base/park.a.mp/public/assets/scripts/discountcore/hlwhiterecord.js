var List = function () {
    var folder = "mc";
    var isSave = true;

    var dateTime = function () {
        $('#TimeRange').daterangepicker({
            //"autoUpdateInput": false,
            "startDate": moment(),
            "endDate": moment(),
            "opens": 'left',
            "ranges": {
                '今日': [moment().startOf('day'), moment()],
                '昨日': [moment().subtract('days', 1).startOf('day'), moment().subtract('days', 1).endOf('day')],
                '最近7日': [moment().subtract('days', 6), moment()],
                '最近30日': [moment().subtract('days', 29), moment()]
            },
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '清空',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
        }, function (start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        });
        $('#TimeRange').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeRange').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }

    //查询分页列表
    var getList = function (pageIndex) {
      
        var pageContent = $('#divList');
      
        var plateNo = $.trim($("#plateNo").val());
        var mobile = $.trim($("#mobile").val());
        var startTime = null;
        var endTime = null;
        if ($("#TimeRange").val().split('~').length > 1) {
            startTime = $("#TimeRange").val().split('~')[0];
            endTime = $("#TimeRange").val().split('~')[1];
        }
        // 判断
        if (validateParameters(startTime, endTime, $("#plateNo").val(), $("#mobile").val(), $("#IsDel").val())) {
            alert("手机号、车牌号、状态与时间必须选填一个");
            return;
        }
        App.blockUI(pageContent, false);
        var postData = {
            mallID: $("#mallID_Select").val(),
            moblie: mobile,
            plateNo: plateNo,
            startTime: startTime,
            endTime: endTime,
            IsDel: $.trim($("#IsDel").val()),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: ($("#pageSize_wrap").val() || 20)//App.PageSize
        };
        
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/HLWhiteRecordView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn('', '', '1');
            },
            error: function (res) {
                console.log(res)
            }
        });
    }

    function validateParameters(getStartTime, getEndTime, plateNo, mobile, uid) {
        // 判断两个时间是否都为空（null 或 undefined）
        const isTimeEmpty = getStartTime == null && getEndTime == null;
       
        if (isTimeEmpty) {
            // 检查 plateNo 是否有效（非 null/undefined/空串/纯空白）
            const isPlateNoValid = typeof plateNo === 'string' && plateNo.trim() !== '';
            const isMobileValid = typeof mobile === 'string' && mobile.trim() !== '';
            // 检查 uid 是否有效（假设有效 uid 为非 0 的数字，根据业务调整）
            const isUidValid = uid != 0;
            console.log(isPlateNoValid, isMobileValid, isUidValid)
            // 若两者都无效，返回 false
            return !(isPlateNoValid || isMobileValid) || (!isPlateNoValid && !isMobileValid && isUidValid);
        }
        else {
            return false;
        }

        // 其他情况返回 true
        return true;
    }

    //注册事件
    var handleForm = function () {

        $("#btnSearch").click(function () {
            getList();
        });

        $("#btn_delate").click(function () {
            $("#plateNo_Blank").val("");
            $('#divError').hide();
            $('#blankModel').modal('hide');
        });

        $("#btn_submit").click(function () {
            var mobile = $("#mobile_Blank").val();
            if (mobile == "") {
                App.showTips("请输入手机号！", 3000);
                return false;
            }

            var plateNo = $("#plateNo_Blank").val();
            if (plateNo == "") {
                App.showTips("请输入车牌号！", 3000);
                return false;
            }

            addBlankPlateNo(mobile, plateNo);

            //$('#blankModel').modal('hide');
        });

        $("#btnSubmit").click(function () {
            if (isSave) {
                if ($("#file_excel").data("uploadifive").queue.count === 0)
                    return App.showTips("请选择文件"),
                        !1;
                $("#btnSubmit").removeClass("btn-primary").addClass("btn-lg").addClass("active").html("加载中...");
                $("#divError").hide();
                $("#divError span").eq(1).html("");
                isSave = false;
                $('#file_excel').data('uploadifive').settings.formData = {
                    "MallID": $("#mallID").val(),
                    "ParkID": $("#parkID").val(),
                    "dataType": 2
                }; //动态更改formData的值
                console.log("动态更改formData的值")
                console.log($('#file_excel').data('uploadifive').settings.formData)
                $("#file_excel").uploadifive("upload")
            } else {
                return App.showTips("请选择文件!")
            }
            return !0
        })
    }

    var addBlankPlateNo = function (mobile, plateNo) {
      
        var mobile = $.trim(mobile);
        var plateNo = $.trim(plateNo);

        var formData = {
            MallID: $("#mallID").val(),
            ParkID: $("#parkID").val(),
            Mobile: mobile,
            PlateNo: plateNo
        };
        var postData = { formData: JSON.stringify(formData) };
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/HLWhiteRecordSave"),
            success: function (res) {
                if (res.success) {
                    App.showTips("添加成功！", 3000);
                    getList();
                } else {
                    App.showTips("添加失败，请稍后重试！", 3000);
                }
            },
            error: function (res) {
            }
        });
    }

    var setModal = function (id, PlateNo, mobile) {
        if (confirm("确认要删除手机号【" + mobile + "】,车牌号【" + PlateNo + "】该条数据？")) {
            var rqData = {
                mallID: $("#mallID").val(),
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DelteHLWhiteRecord"),
                success: function (res) {
                    if (res.success) {
                        getList();
                    } else {
                        App.showTips('失败:' + res.err);
                    }
                },
                error: function (res) {
                    App.showTips('失败，请重试!');
                }
            });
        }
    }

    var openOperate = function () {
        $("#plateNo_Blank").val("");
        $('#blankModel').modal();
    }

    return {
        //main function to initiate the module
        init: function () {
            dateTime();
            handleForm();
            getList();
            window.openOperate = openOperate;
            window.setModal = setModal;
        },
        getList: getList
    };
}();