
var CMMessageList = function () {
    var pageContent = $('#divList');
    var form = $('#formCustomer');
    //删除
    var delTodo = function (id) {
        if (confirm("删除后将不能恢复,确删除该通知？")) {
            updateStatus(id);
        }
    }

    //执行删除操作
    var updateStatus = function (id) {
        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/CM/Customer/UpdateStatus",
            success: function (res) {
                if (res == true) {
                    App.showTips("删除成功");
                    searchData();
                }
                else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });
    }

    var findChangeRecord = function (id) {
        var Data = {
            mallID: Tools.GetParam("mallID"),
            id: id,
        };
        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetChangeRecordList",
            success: function (res) {
                if (res.Code == 1) {
                    var html = "";
                    for (var item of res.result) { 
                        html += "<tr><td>" + ConvertDate(item.CreateTime) + "</td><td>" + (item.ManagerIDBefore != null ? item.ManagerIDBefore : '') + "</td><td>" + (item.ManagerIDAfter != null ? item.ManagerIDAfter : '') + "</td><td>" + item.Creator + "</td><td>" + (item.Remark != null ? item.Remark:'')+"</td></tr>"
                    };
                    $('#tr').html(html)

                } 

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

        $('#divChangeRecord').modal('show');
    }

    //新增
    var addCMCustomer = function () {
        clear();
        $('#divShowCustomer').modal('show');
    }
    var editCMCustomer = function (elem) {
        clear();
        $("#UserMobile").attr("readonly", "readonly"); 
        editTr = $(elem).parents("tr");
        var Customer = {
            ID: $(editTr).find('span[data-name="ID"]').text(),
            UserID: $(editTr).find('span[data-name="UserID"]').text(),
            UserMobile: $(editTr).find('span[data-name="UserMobile"]').text(),
            UserRealName: $(editTr).find('span[data-name="UserRealName"]').text(),
            MallCardNo: $(editTr).find('span[data-name="MallCardNo"]').text(),
            ManagerID: $(editTr).find('span[data-name="ManagerID"]').text(),
        };
        $("#ID").val(Customer.ID);
        $("#UserID").val(Customer.UserID);
        $("#UserMobile").val(Customer.UserMobile);
        $("#UserRealName").val(Customer.UserRealName);
        $("#MallCardNo").val(Customer.MallCardNo);
        $("#ManagerID").val(Customer.ManagerID);

        $('#divShowCustomer').modal('show');
    }
    //清空弹窗值
    var clear = function () {
        $("#ID").val("");
        $("#UserID").val("");
        $("#UserMobile").val("");
        $("#UserRealName").val("");
        $("#MallCardNo").val("");
        $("#ManagerID").val("");
    }

    //查询用户信息
    var getUser = function () {

        //手机号为空时不查询
        if ($("#UserMobile").val() == "") {
            return;
        }
        var Data = {
            mallID: Tools.GetParam("mallID"),
            mobile: $("#UserMobile").val(),
        };
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/Customer/getUser",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    $("#UserRealName").val(res.result.Data.UserName);
                    $("#MallCardNo").val(res.result.Data.CardNo);
                    $("#UserID").val(res.result.Data.UID);

                } else {
                    $("#UserRealName").val("");
                    $("#MallCardNo").val(""); 
                    $("#UserID").val(""); 
                    App.showTips(res.Message);
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
        return false;
    }


    var searchData = function (pageIndex) {

        var postData = {
            mallID: Tools.GetParam("mallID"),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            ManagerID: $("#CmsUserID").val(),
            Mobile: $("#Mobile").val(),
            UserID: $("#UserID_s").val(),
            MallCardNo: $("#MallCardNo_s").val(),
            StartTime: $("#StartTime").val(),
            EndTime: $("#EndTime").val(),
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/CM/Message/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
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
        return year + "-" + add0(month) + "-" + add0(day) + add0(h) + ":" + add0(m) + ":" +add0(s);
    }
    function add0(m) { return m < 10 ? '0' + m : m }

    var init = function () {
        $('#demo3').daterangepicker({
            "autoApply": true,
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
            // "startDate": "2017-02-01",
            //"endDate": "2017-02-20"
        }, function (start, end, label) {
            $("#StartTime").val(start.format('YYYY-MM-DD'));
            $("#EndTime").val(end.format('YYYY-MM-DD'));

        });

        $('#demo3').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#demo3').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        $('#btnSearch').click(function () {
            searchData();
        });
    }

    //新增、编辑
    var btnSave = function () {
        if (!$("#UserMobile").val() && $("#UserMobile").val() == "") {
            App.showTips("请输入手机号");
            return;
        }
        //if (!$("#UserRealName").val() && $("#UserRealName").val() == "") {
        //    App.showTips("请获取用户姓名");
        //    return;
        //}
        //if (!$("#MallCardNo").val() && $("#MallCardNo").val() == "") {
        //    App.showTips("请获取用户会员卡号");
        //    return;
        //}

        var data = form.serializeObject();
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        var postData = {
            postData: JSON.stringify(data) ,
            mallID: Tools.GetParam("mallID")
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/CM/Customer/CMManagerSave",
            success: function (res) {
                $('#divShowCustomer').modal('hide');
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('保存成功');
                    searchData();
                } else {
                    App.showTips(res.message);
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }



    return {
        init: function () {
            init();
            searchData();//加载List
            window.searchData = searchData;
            window.addCMCustomer = addCMCustomer;
            window.editCMCustomer = editCMCustomer;
            window.findChangeRecord = findChangeRecord
            window.getUser = getUser;
            window.btnSave = btnSave;

        }
    };
}();