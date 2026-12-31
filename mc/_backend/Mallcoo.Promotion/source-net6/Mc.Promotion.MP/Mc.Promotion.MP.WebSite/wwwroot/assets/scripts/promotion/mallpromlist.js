var List = function () {
    var formRank = $("#formRank");
    var formBonusScaler = $("#formBonusScaler");


    //获取分页列表
    var getPromotionList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            usedForType: $("#usedForType").val(),
            MallId: $("#MallID").val(),
            Status: $("#Status").val(),

            StartTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[0] + " 00:00:00",      //($("#StartTime").val() == "" ? "" : ($("#StartTime").val() + " 00:00:00")),
            EndTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[1] + " 23:59:59",   //($("#EndTime").val() == "" ? "" : ($("#EndTime").val() + " 23:59:59")),
            Name: $("#Name").val(),
            ID: $("#ID").val(),
            CategoryID: $("#CategoryID").val(),
            SubCategoryID: $("#SubCategoryID").val(),
            NotShowInList: $("#NotShowInList").val(),
            Plane: $("#Plane").val(),
            SessionType: parseInt($("#sessionType").val()),
            sf: sortField,
            sd: sortDirection,
            jsFunc: "List.getPromotionList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 10
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: Menu.$Domain_Port_Url+"/Promotion/MallPromListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                    fixedTableColumn('', '', 2);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    var updateStatus = function (t, id, status,name) {
        //var name = $(t).parent().parent().find("td").eq(1).text();
        if (status == 1) {
            changeDisabledStatus(name, id)
        }
        if (status == 0) {
            changeEnabledStatus(name, id);
        }

    }
    var ActiveCopy = function (id)
    {
        alert(id);

    }


    //执行启用操作
    var changeEnabledStatus = function (name, id) {
        name = decodeURIComponent(name);
        $('#divEnabled').modal('show');
        $('#enabletip').html(name);
        $("#btnEnabled").one("click",function () {
            var rqData = {
                id: id,
                mallID: Tools.GetParam("mallid")
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: Menu.$Domain_Port_Url+"/Promotion/ChangeEnabledStatus",
                success: function (res) {
                    App.showTips(res.success ? "启用成功！" : res.err);
                    getPromotionList();
                },
                error: function (res) {
                    App.showTips('启用失败，请重试!');
                }
            });
        });
    }

    //执行禁用操作
    var changeDisabledStatus = function (name, id) {
        name = decodeURIComponent(name);
        $('#divDisabled').modal('show');
        $('#disabletip').html(name);
        $("#btnDisabled").one("click",function () {
            var rqData = {
                id: id,
                mallID: Tools.GetParam("mallid")
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: Menu.$Domain_Port_Url+"/Promotion/ChangeDisabledStatus",
                success: function (res) {
                    App.showTips(res.success ? "禁用成功！" : res.err);
                    getPromotionList();
                },
                error: function (res) {
                    App.showTips('禁用失败，请重试!');
                }
            });
        });
    }

    //删除
    var deletePromotion = function (name,id) {
        $('#divConfirm').modal('show');
        $('#deletetip').html(name);
        $("#btnConfirm").click(function () {
            doDeletePromotion(id);
        });
    }

    //执行删除操作
    var doDeletePromotion = function (id) {

        var rqData = {
            id: id,
            mallID: Tools.GetParam("mallid")
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: Menu.$Domain_Port_Url+"/Promotion/DeletePromotion",
            success: function (res) {
                App.showTips(res.success ? "删除成功！" : res.err);
                getPromotionList();
            },
            error: function (res) {
                App.showTips('删除失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    /*排序相关*/
    var sortField = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        //根据当前操作以及排序方式来判断本次排序方式
        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc sorting_disabled");
            sortDirection = "asc";

        } else {
            $(elem).attr("class", "sorting_desc sorting_disabled");
            sortDirection = "desc";
        }
        sortField = name;

        getPromotionList();
    }

    var handlePromotion = function () {

        $('#demo3').daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
            "startDate": new Date(),
            "endDate": new Date(),
        }
        //, function(start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        //}
        );

        $('#demo3').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#demo3').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getPromotionList();
            }
        });

        $("#btnSearch").click(function () {
            getPromotionList();
        });

        $("#CategoryID").change(function () {
            if ($("#CategoryID").val() != "") {
                $("#SubCategoryID").html("");
                var optionStr = "<option value=''>请选择</option>";
                var rqData = {
                    mallid:$("#MallID").val(),
                    categoryID: $("#CategoryID").val(),
                    usedForType: $("#usedForType").val(),
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: Menu.$Domain_Port_Url+"/Promotion/GetPromotionCategoryBySubID",
                    success: function (res) {
                        if (res != null && res != "") {
                            $.each(res.list, function (i, item) {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            });
                            $("#SubCategoryID").html(optionStr);
                        }
                    },
                    error: function (res) {

                    }
                });
            } else {
                $("#SubCategoryID").html("");
            }
        });
    }

    //修改排序权重
    var showChangeRank = function (promotionid, rank) {
        $("#Rank").val(rank);

        $("#divShowRank").modal("show");

        $("#btnPostRank").unbind("click").bind("click", function () {
            doChangeRank(promotionid);
        });
    }

    //编辑排序权重
    var doChangeRank = function (promotionid) {

        if (formRank.validate().form()) {

            var postData = {
                id: promotionid,
                rank: $("#Rank").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: Menu.$Domain_Port_Url+"/Promotion/ChangeRank",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "排序权重修改成功！" : res.err);
                            //
                            getPromotionList();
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



    //配置积分换算
    var showBonusScaler = function (promotionid, rank) {

        $("#divShowBonusScaler").modal("show");

        $("#btnPostBonusScaler").unbind("click").bind("click", function () {
            doBonusScaler();
        });
    }

    //配置积分换算
    var doBonusScaler = function () {

        if (formBonusScaler.validate().form()) {

            var postData = {
                mallId: $("#MallID").val(),
                scaler: $("#BonusScaler").val(),
                amount: parseInt(Number($("#AmountScaler").val())* 100)
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: Menu.$Domain_Port_Url+"/Activity/BonusScalerEdit",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "操作成功！" : res.err);
                            $("#divShowBonusScaler").modal("hide");
                        }
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }

    // 点击编辑老的活动时提示
    var showOldActivityTips = function (id) {
        $("#hidOldActivityID").val(id);
        $("#divShowOldActivityTips").modal('show');
    }

    //处理表单
    var handleForm = function () {

        var error = $('.alert-danger', formRank);
        var success = $('.alert-success', formRank);

        formRank.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Rank: {
                    digits: true,
                    required: true,
                }
            },

            messages: {
                Rank: {
                    digits: "请输入不小于0的整数",
                    required: "请输入排序权重",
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


        var error = $('.alert-danger', formBonusScaler);
        var success = $('.alert-success', formBonusScaler);

        formBonusScaler.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                BonusScaler: {
                    digits: true,
                    required: true,
                    min: 1,
                },
                AmountScaler: {
                    offsetAmount: true,
                    required: true,
                    min: 0.01,
                }
            },

            messages: {
                BonusScaler: {
                    digits: "积分必须为正整数",
                    required: "积分必须为正整数",
                    min: "积分必须为正整数"
                },
                AmountScaler: {
                    offsetAmount: "抵现金额为大于0且最多两位小数",
                    required: "请输金额值",
                    min: "请输入不小于0.01的两位小数"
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
        jQuery.validator.addMethod("offsetAmount", function (value, element) {
            var myReg = /^(?=.*[1-9])\d{0,5}(?:\.\d{1,2})?$/;
            return myReg.test(value);
        }, "抵现金额为大于0且最多两位小数");
    };

    var activityListExport = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            usedForType: $("#usedForType").val(),
            MallId: $("#MallID").val(),
            Status: $("#Status").val(),
            StartTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[0] + " 00:00:00",      //($("#StartTime").val() == "" ? "" : ($("#StartTime").val() + " 00:00:00")),
            EndTime: $("#demo3").val() == "" ? "" : $("#demo3").val().split('~')[1] + " 23:59:59",   //($("#EndTime").val() == "" ? "" : ($("#EndTime").val() + " 23:59:59")),
            Name: $("#Name").val(),
            ID: $("#ID").val(),
            CategoryID: $("#CategoryID").val(),
            SubCategoryID: $("#SubCategoryID").val(),
            NotShowInList: $("#NotShowInList").val(),
            Plane: $("#Plane").val(),
            SessionType: parseInt($("#sessionType").val()),
            sf: sortField,
            sd: sortDirection,
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: Menu.$Domain_Port_Url+"/Activity/ExportActivityList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    showTipsMess(res.mess);
                } else {
                    $("#downLoadUrlDiv").hide();
                    $("#divMPMsg").html(res.mess);
                    $('#divMpConfirm').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("导出异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }
    //显示提示信息
    var showTipsMess = function (mess) {
        $("#downLoadUrlDiv").show();
        $("#divMPMsg").html(mess);
        $("#divMpConfirm").modal('show');
    };
    return {
        //main function to initiate the module
        init: function () {
            handleForm();
            $("#btnContinueEdit").click(function () {
                window.open("/Promotion/ActivityEdit/" + $("#hidOldActivityID").val() +"?mallID=" + $("#MallID").val() + "&groupID=1");
            });
            getPromotionList();
            handlePromotion();

            $("#btnExport").click(function () {
                activityListExport();
            });

            window.showChangeRank = showChangeRank;
            window.getPromotionList = getPromotionList;
            window.showBonusScaler = showBonusScaler;
        },
        getPromotionList: getPromotionList,
        deletePromotion: deletePromotion,
        toggleSort: toggleSort,
        changeDisabledStatus: changeDisabledStatus,
        changeEnabledStatus: changeEnabledStatus,
        updateStatus: updateStatus,
        ActiveCopy: ActiveCopy,
        showOldActivityTips: showOldActivityTips
    };

}();