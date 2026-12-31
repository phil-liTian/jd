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
        var startTime = null;
        var endTime = null;
        if ($("#TimeRange").val().split('~').length > 1) {
            startTime = $("#TimeRange").val().split('~')[0];
            endTime = $("#TimeRange").val().split('~')[1];
        }
        // 判断
        if (validateParameters(startTime, endTime, $("#plateNo").val(), $("#IsDel").val())) {
            alert("车牌号，状态与时间必须选填一个");
            return;
        }
        App.blockUI(pageContent, false);
        var postData = {
            mallID: $("#mallID_Select").val(),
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
            url: mpGlobalUtils.createRequestPath("/DiscountCore/HLBlankRecordView"),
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
            }
        });
    }

    function validateParameters(getStartTime, getEndTime, plateNo, uid) {
        // 判断两个时间是否都为空（null 或 undefined）
        const isTimeEmpty = getStartTime == null && getEndTime == null;
        console.log(isTimeEmpty)
        if (isTimeEmpty) {
            // 检查 plateNo 是否有效（非 null/undefined/空串/纯空白）
            const isPlateNoValid = typeof plateNo === 'string' && plateNo.trim() !== '';
            // 检查 uid 是否有效（假设有效 uid 为非 0 的数字，根据业务调整）
            const isUidValid = uid != 0;
            console.log(isPlateNoValid, isUidValid)
            // 若两者都无效，返回 false
            if (isPlateNoValid || isUidValid) {
                return false;
            }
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
            var plateNo = $("#plateNo_Blank").val();
            if (plateNo == "") {
                App.showTips("请输入车牌号！", 3000);
                return false;
            }

            addBlankPlateNo(plateNo);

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

    var addBlankPlateNo = function (plateNo) {
      
        var plateNo = $.trim(plateNo);

        var formData = {
            MallID: $("#mallID").val(),
            ParkID: $("#parkID").val(),
            PlateNo: plateNo
        };
        var postData = { formData: JSON.stringify(formData) };
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/HLBlankRecordSave"),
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

    var setModal = function (id, PlateNo) {
        if (confirm("确认要删除车牌【" + PlateNo + "】该条数据？")) {
            var rqData = {
                mallID: $("#mallID").val(),
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DelteHLBlankRecord"),
                success: function (res) {
                    if (res.success) {
                        getList();
                    } else {
                        String.format(App.showTips('失败:{0}'), res.err);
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

    var InitUploadifyH5 = function () {
        $("#file_excel").uploadifive({
            'auto': false,
            'multi': false,
            'buttonText': "导入车牌号",
            'fileType': [
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "application/vnd.ms-excel"
            ], // "*.xlsx;*.xls;*.csv;",
            'width': 90,
            'height': 34,
            'queueID': "file_picture_queueID",
            'removeCompleted': true,
            'uploadScript': "/DiscountCore/UploadExcelHLBlank",
            //'uploadLimit': 1,    //上传文件数
            'queueSizeLimit': 1, //一次可以在队列中拥有的最大文件数
            'overrideEvents': ['onDialogClose', 'onError'],    //onDialogClose 取消自带的错误提示
            'onSelect': function (file) {
                $('#divError').hide();
                $("#btnSubmit").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                if ($('#file_excel').data('uploadifive').queue.errors > 0) {
                    $('#file_excel').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
                    $("#file_picture_queueID").html('');
                }

            },
            'onUpload': function (file) {

                if (file === 0) {
                    App.showTips("请选择文件！");
                    isSave = true;
                    $("#btnSubmit").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                    return false;
                }
            },
            'onProgress': function () {
                //$("#msg").show().text("文件上传中...");
                //var pageContent = $("#formInfo");
                //App.blockUI(pageContent, false);
            },
            'onError': function () {
                if (arguments[0] === "FORBIDDEN_FILE_TYPE") {
                    App.showTips("上传的文件格式有误");
                } else if (arguments[0] === "QUEUE_LIMIT_EXCEEDED") {
                    App.showTips("只能上传一个文件");
                }
            },
            'onUploadComplete': function (file, data, response) {
                if (data !== null) {
                    data = JSON.parse(data);
                    if (data.IsSuccess) {
                        $('#divError').show();
                        $("#divError span").eq(1).html("成功【" + data.err + "】");
                        getList();
                    }
                    else {
                        $('#divError').show();
                        $("#divError span").eq(1).html("失败【" + data.err + "】");
                    }
                }
                isSave = true;
                $("#btnSubmit").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
            }
        });
        var uploadstyle = " border: 1px solid #000;background: #FFF !important;color: #333 !important;border-color: #ccc !important;font-weight: normal;text-shadow: 0 0;";
        $("#uploadifive-file_excel").attr("style", $("#uploadifive-file_excel").attr("style") + uploadstyle);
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
        getList: getList,
        InitUploadifyH5: InitUploadifyH5
    };
}();