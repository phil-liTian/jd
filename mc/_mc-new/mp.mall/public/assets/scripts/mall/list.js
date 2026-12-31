var MallList = function () {
    var form = $('#formList');
    var formRank = $("#formRank");

    ////城市
    //var initCitys = function () {

    //    var optionStr = "";
    //    var city = $("#City").val();
    //    var cityList = App.getCities();

    //    $.each(cityList, function (i, item) {
    //        if (item.txt == city) {
    //            optionStr += "<option value='" + item.txt + "' selected>" + item.txt + "</option>";
    //        }
    //        else {
    //            var val = item.txt;
    //            if (item.val == "") {
    //                val = "";
    //            }
    //            optionStr += "<option value='" + val + "'>" + item.txt + "</option>";
    //        }
    //        $("#City").html(optionStr);
    //    });
    //}

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "city=" + $("#City").val();
        rqData += "&online=" + $("#OnLine").val();
        rqData += "&status=" + $("#Status").val();
        rqData += "&malltype=" + $("#MallType").val();
        rqData += "&keywords=" + $.trim($("#keyword").val());
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/Mall/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#MallListTemplate').html();
                        var strHtml = nunjucks.renderString(template, res.d);
                        $('#divList').html(strHtml);

                        // 处理权限控制 - 控制元素显隐
                        $('#divList [data-permission-cell]').each(function() {
                            var $element = $(this);
                            var permission = $element.data('permission');
                            if (permission) {
                                checkPermission([permission], $element[0]);
                            }
                        });

                        // 处理权限控制 - 控制td的onclick绑定（有权限才绑定点击事件）
                        $('#divList [data-click-permission]').each(function() {
                            var $element = $(this);
                            var permission = $element.data('click-permission');
                            var action = $element.data('click-action');
                            if (permission && action && checkPermission([permission])) {
                                $element.attr('onclick', action);
                            }
                        });

                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "searchData({0})"
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $("#divList").html(res);
                    }
                }
                // fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        return false;
    }

    //导出
    var Export = function () {
        var tr = $("#divList").find('tbody tr');
        if (tr.length == 1 && tr.find('td').html() == "暂无数据") {
            alert("没有可以导出的数据");
            return;
        }
        //var postData = {
        //    city: $("#City").val(),
        //    status: $("#Status").val(),
        //    malltype: $("#MallType").val(),
        //    keywords: $.trim($("#keyword").val()),
        //};

        var rqData = "city=" + $("#City").val();
        rqData += "&online=" + $("#OnLine").val();
        rqData += "&status=" + $("#Status").val();
        rqData += "&malltype=" + $("#MallType").val();
        rqData += "&keywords=" + $.trim($("#keyword").val());

        //var rqData = "MallID=" + postData.MallId;
        //if (postData.StartTime != '') { rqData += "&startTime=" + postData.StartTime; }
        //if (postData.EndTime != '') { rqData += "&endTime=" + postData.EndTime; }
        //if (postData.auditStatus != '') { rqData += "&auditStatus=" + postData.auditStatus; }
        //if (postData.IsConsumed != '') { rqData += "&IsConsumed=" + postData.IsConsumed; }
        //if (postData.promotionID != '') { rqData += "&promotionID=" + postData.promotionID; }
        //if (postData.IsAudit != '') { rqData += "&IsAudit=" + postData.IsAudit; }
        //if (postData.sf != '') { rqData += "&sf=" + postData.sf; }
        //if (postData.sd != '') { rqData += "&sd=" + postData.sd; }
        location.href = "/api/mp/Mall/ExportMallListByCondition?" + rqData;
    }

    //修改状态
    var showChangeStatus = function (mallid,mallName,status) {
        $("#selMallID").val(mallid);
        $("#divUpdateStatus_remark").val("");
        if (status == "Normal") {
            $("#divUpdateStatus_operate").html("冻结");
        } else if (status == "Freezed") {
            $("#divUpdateStatus_operate").html("解冻");
        }
        
        $("#divUpdateStatus_mallInfo").html(mallName+"("+mallid+")");
        $("#divUpdateStatus").modal("show");
    }

    //修改上线状态
    var showChangeOnline = function (mallid, name) {
        $("#selMallID").val(mallid)
        $("#onlinetip").text(name);
        $("#divUpdateOnline").modal("show");
    }
    //修改项目类型
    var showChangeMallType = function (mallid,mallName, mallType) {
        $("#selMallID").val(mallid);
        var changeType = "";
        var typeclass = "";
        if (mallType == 1) {
            changeType = 2;
            changeTypeName = "测试";
        }
        if (mallType == 2) {
            changeType = 1;
            changeTypeName = "正式";
        }
        $("#mallNameTip").text(mallName);
        $("#mallTypeTip").text('"' + changeTypeName + '"');
        $("#btnTypeConfirm").attr("changeType", changeType);
        $("#divUpdateMallType").modal("show");
    }
    var changeStatus = function (status) {
        var rqData = "mid=" + $("#selMallID").val() + "&status=" + status + "&remark=" + $("#divUpdateStatus_remark").val();
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/UpdateMallStatus",
            success: function (res) {
                if (res != null && res != "") {
                    $("#divUpdateStatus").modal("hide");
                    App.showTips(res.success ? "修改状态成功！" : res.err);
                    if (res.success) {
                        searchData();
                    }
                }
            },
            error: function (res) {
                $("#divUpdateStatus").modal("hide");
                App.showTips("修改状态失败，请重试!");
            }
        });
    }

    var findStatusLog = function (mid) {
        var rqData = "mid=" + mid;
        $('#tr').html("")
        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/Mall/FindStatusLog",
            success: function (res) {
                if (res.m  === 1) {
                    var html = "";
                    for (var item of res.LogList) {
                        html += "<tr><td style='min-width:200px;text-align: center'>" + ConvertDate(item.CreateTime) + "</td><td style='min-width:200px;text-align: center'>" + ConvertStatus(item.BeforeStatus) + "</td><td style='min-width:200px;text-align: center'>" + ConvertStatus(item.AfterStatus) + "</td><td style='min-width:200px;text-align: center'>" + item.Creator + "</td><td style='word-break:break-word;white-space:pre-wrap;text-align: center'>" + (item.Remark != null ? item.Remark : '') + "</td></tr>"
                    };
                    if (html == "") {
                        html = "<tr><td colspan='5' style='text-align:center;background:#fff;border:0;padding:30px 0 10px'>暂无数据</td></tr>"
                    } 
                    $('#tr').html(html)
                    
                }
            },
            error: function (res) {
                $("#divUpdateStatus").modal("hide");
                App.showTips("查询状态日志失败，请重试!");
            }
        });
        $('#divChangeRecord').modal('show');
    }

    var deleteMall = function (mid) {
        if (confirm("是否确认删除；删除后无法恢复!")) {
            var rqData = "mid=" + mid;
            $('#tr').html("")
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/mp/Mall/DeleteMall",
                success: function (res) {
                    if (res.success) {
                        searchData();
                    }
                },
                error: function (res) {
                    $("#divUpdateStatus").modal("hide");
                    App.showTips("删除失败，请重试!");
                }
            });
        }
        
    }

    function ConvertStatus(status) {
        switch (status) {
            case 1:
                return "正常"
                break;
            case 0:
                return "冻结"
                break;
            case -1:
                return "删除"
                break;
            default:
                return ""
        } 
    }

    /* json返回时间戳转换时间类型 */
    function ConvertDate(jsondate) {
        var date = new Date(parseInt(jsondate.replace("/Date(", "").replace(")/", ""), 10));
        var year = date.getFullYear();
        var month = date.getMonth() + 1;
        var day = date.getDate();
        var h = date.getHours();
        var m = date.getMinutes();
        var s = date.getSeconds();
        return year + "-" + add0(month) + "-" + add0(day) + " " + add0(h) + ":" + add0(m) + ":" + add0(s);
    }
    function add0(m) { return m < 10 ? '0' + m : m }

    var changeOnline = function () {
        var rqData = "mid=" + $("#selMallID").val();
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/UpdateMallOnline",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "修改状态成功！" : res.err);
                    if (res.success) {
                        searchData();
                    }
                }
            },
            error: function (res) {
                App.showTips("修改状态失败，请重试!");
            }
        });
    }

    var changeType = function (type) {
        var rqData = "mid=" + $("#selMallID").val() + "&type=" + type;
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/UpdateMallType",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.m === 1 ? "修改成功！" : res.err);
                    if (res.m === 1) {
                        searchData();
                    }
                }
            },
            error: function (res) {
                App.showTips("修改失败，请重试!");
            }
        });
    }

    //修改排序权重
    var showChangeRank = function (mallId, rank) {
        $("#Rank").val(rank);

        $("#divShowRank").modal("show");

        $("#btnPostRank").unbind("click").bind("click", function () {
            doChangeRank(mallId);
        });
    }

    //编辑排序权重
    var doChangeRank = function (mallId) {

        if (formRank.validate().form()) {

            var postData = {
                id: mallId,
                rank: $("#Rank").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/api/mp/Mall/ChangeRank",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "排序权重修改成功！" : res.err);
                            //
                            searchData();
                            $("#divShowRank").modal("hide");
                        }
                    }
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }

    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        formRank.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Rank: {
                    number: true,
                    required: true
                }
            },

            messages: {
                Rank: {
                    number: "请输入数字",
                    required: "请输入排序权重"
                }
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


        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                searchData();
                return false;
            }
        });

        $('#btnSearch').click(function () {
            searchData();
        });

        $("#btnNormal").click(function () {
            changeStatus(1);
        });

        $("#btnFreezed").click(function () {
            changeStatus(0);
        });

        $("#btnDelete").click(function () {
            changeStatus(-1);
        });

        $("#btnConfirm").click(function () {
            changeOnline();
        });
        $("#btnTypeConfirm").click(function () {
            var type = $(this).attr("changeType");
            changeType(type);
        });
        $("#btnUpdateStatus").click(function () {
            if ($("#divUpdateStatus_operate").html() == "冻结") {
                changeStatus(0);
            } else if ($("#divUpdateStatus_operate").html() == "解冻") {
                changeStatus(1);
            }
            
        });

    }

    return {
        init: function () {
            handleForm();
            window.searchData = searchData;
            window.showChangeStatus = showChangeStatus;
            window.showChangeOnline = showChangeOnline;
            window.showChangeRank = showChangeRank;
            window.showChangeMallType = showChangeMallType;
            //initCitys();
            searchData();
        },
        Export: Export,
        findStatusLog: findStatusLog,
        deleteMall: deleteMall
    };

}();