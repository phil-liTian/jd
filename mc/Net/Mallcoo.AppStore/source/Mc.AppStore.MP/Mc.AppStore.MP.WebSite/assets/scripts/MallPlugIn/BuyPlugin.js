var Buy = function () {
    var buyStartTime = new Date().dateFormatter(new Date(), 100),
        buyEndTime = new Date().dateFormatter(new Date().dateAdd('y', 1), 100);
    var basicInfo = function () {
        $('#ServiceCycle').daterangepicker({
            "showDropdowns":true,
            "autoApply": true,
            //"dateLimit": {
            //    "year": 1
            //},
            "locale": {
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
            "startDate": new Date(),
            "endDate": new Date().dateAdd('y', 1)
        }, function (start, end, label) {
            buyStartTime =  start.format('YYYY-MM-DD')
            buyEndTime = end.format('YYYY-MM-DD');
        });
    }


    var loadPlugin = function () {
        //if ($("#MallID").val() == "")
        //{
        //    $("#PID").attr("disabled", true);
        //    return;
        //}
        //else
        //{
        //    $("#PID").removeAttr("disabled");
        //}
        $.ajax({
            url: "/MallPlugIn/LoadPlugIn",
            type: "POST",
            data: { },
            success: function (res) {
                if (res.c > 0)
                {
                    var options = "";
                    res.d.forEach(function (item, index) {
                        options += "<option data-free='" + item.FreeDays + "' value='" + item.ID + "'>" + item.Name + "</option>";
                    });
                    $("#PID").find("option").remove();
                    $("#PID").html(options);
                    $("#PID").select2({});
                    //IsFree();
                }
            },
            error: function () {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //var IsFree = function () {
    //    var selectedOpt = $("#PID option:selected");
    //    if ($(selectedOpt).data("free")>0)
    //    {
    //        $("input[type = 'radio'][name = 'IsFree']").closest(".row").show();
    //    }
    //    else
    //    {
    //        $("input[type = 'radio'][name = 'IsFree']").closest(".row").hide();
    //    }
    //}

    var IsSys = function (type) {
        if (type == 1) {
            $("#Cycle").hide();
            $("#Free").hide();
        } else if (type == 2) {
            $("#Cycle").show();
            $("#Free").show();
        }
    }

    var Add = function () {
        if (!$("#PID").val() || !$("#MallID").val())
        {
            App.showTips("未选择商场或者应用!");
            return;
        }
        var serviceCycleText = $("input[name='IsSys']:checked").val() =="false" ? "服务周期" + buyStartTime + "至" + buyEndTime :"";

        var pageContent = $("#buyForm");
        var msg = "确定为商场“" + $("#MallID option:selected").text() + "”添加应用" + $("#PID option:selected").text() + "”"+serviceCycleText+"?";
        if (confirm(msg)) {
            var data = $("#buyForm").serializeObject();

            App.blockUI(pageContent, false);
            // 时间获取
            data.StartTime = buyStartTime,
            data.EndTime = buyEndTime,
            data.IsReNew = false;

            $.ajax({
                url: "/MallPlugIn/AddMallPlugIn",
                type: "POST",
                data: { model: data, mallIDList: $("#MallID").val(), pIDList: $("#PID").val() },
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips(res.message, 1500, function () {
                            setTimeout(function () { window.location.href = "/MallPlugIn/MallPlugInList"; }, 500);
                        });
                    }
                    else {
                        alert(res.message);
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }


    return {
        init: function () {
            basicInfo();
            //loadPlugin();
            $("#MallID #PID").select2();
        },
        Add: Add,
        //IsFree: IsFree,
        IsSys: IsSys
    }
}();