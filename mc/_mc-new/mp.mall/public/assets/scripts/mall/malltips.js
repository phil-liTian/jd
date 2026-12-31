var MallTips = function () {

    //延期48小时
    var applyDelay = function () {
        $("#div_DelayTips").modal('show');        
    };

    //确定延期
    var startDelay = function () {
        var pageContent = $('#btnUrgent');
        App.blockUI(pageContent, false);
        //调用申请续保
        var postData = {
            mid: Tools.GetParam("mallID")
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/mp/MainTenance/ApplyUrgentForDelay",
            success: function (res) {
                App.unblockUI(pageContent);
                // 兼容JSON格式返回
                if (typeof res === 'object' && res.m !== undefined) {
                    if (res.m === 1) {
                        //申请成功
                        window.location.href = "/a/mp/Mall/Index?mallID=" + Tools.GetParam("mallID") + "&groupID=0";
                    } else {
                        $('#modal_tip_body').html("申请紧急延期失败，" + (res.e || res.err || ""));
                        $('#modal_tip').modal('show');
                    }
                } else {
                    //申请成功（兼容旧格式）
                    window.location.href = "/a/mp/Mall/Index?mallID=" + Tools.GetParam("mallID") + "&groupID=0";
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("申请紧急延期异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };

    //倒计时
    var countDown = function () {
        //得到时间
        var startTime = $("#hidStartTime").val();
        if(startTime!=undefined && startTime!="")
        {
            window.setInterval(showTips, 1000);            
        }
    };

    var showTips = function () {
        var startTime = $("#hidStartTime").val();
        var timeStr = getDateT(startTime);
        if (timeStr != "0") {
            $("#spCountDown").html(timeStr);
        } else {
            window.clearInterval(showTips)
        }
    };

    var getDateT = function (completeTime) {
        var stime = new Date();
        var etime =new Date(completeTime);
        var usedTime = etime - stime;  //两个时间戳相差的毫秒数
        var days = Math.floor(usedTime / (24 * 3600 * 1000));
        //计算出小时数
        var leave1 = usedTime % (24 * 3600 * 1000);    //计算天数后剩余的毫秒数
        var hours = Math.floor(leave1 / (3600 * 1000));
        //计算相差分钟数
        var leave2 = leave1 % (3600 * 1000);        //计算小时数后剩余的毫秒数
        var minutes = Math.floor(leave2 / (60 * 1000));
        //计算相差秒数
        var leave3 = leave2 % (60 * 1000);
        var seconds = Math.floor(leave3 / (1000));

        var time ="离维保开始还剩:"+ days + "天" + hours + "时" + minutes + "分" + seconds + "秒";
        if (days == 0 && hours == 0 && minutes == 0) {
            return "0"
        }
        return time;
    };

    return {
        init: function () {
            $("#btnUrgent").click(function () {
                applyDelay();
            });
            //确定延期
            $("#btnDelaySure").click(function () {
                startDelay();
            });
            countDown();
        }
    }
}();