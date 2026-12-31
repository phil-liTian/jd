var AwardRecord = function () {

    var pageContent = $('#divList');
    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "AwardRecord.getList",
            mallId: $("#MallID").val(),
            StartTime: $("#StartTime").val(),
            EndTime: $("#EndTime").val(),
            sid: $("#SID").val(),
            nickName: $("#NickName").val(),
            mobile: $("#Mobile").val(),
            cardNo: $("#CardNo").val(),
            wid: $("#WenJuanID").val(),
        };
        if (postData.StartTime != "" && postData.EndTime != "") {
            if(postData.StartTime>postData.EndTime)
            {
                App.unblockUI(pageContent);
                App.showTips('结束日期不能小于开始日期');
                return;
            }
        }
         

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/survey/award/ListView",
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
    };

    $('#NickName,#Mobile,#CardNo').keypress(function (e) {
        if (e.which == 13) {
            getList();
        }
    });

    $(".date-reset").click(function () {
        setTimeout(function () {
            $(".datepicker-dropdown").css("display", "none");
        }, 1);
        $(this).parent().parent().find("input").val("");
    });

    $("#btnSearch,#closeRefreshBtn").click(function () {
        getList();
    });

    var Export = function () {

        var rqData = "mallId=" + $("#MallID").val();
        rqData += "&StartTime=" + $("#StartTime").val();
        rqData += "&EndTime=" + $("#EndTime").val();
        rqData += "&sid=" + $("#SID").val();
        rqData += "&nickName=" + $("#NickName").val();
        rqData += "&mobile=" + $("#Mobile").val();
        rqData += "&cardNo=" + $("#CardNo").val();
        rqData += "&wid=" + $("#WenJuanID").val();
        rqData += "$s=&" + Math.random();

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/survey/award/Export?" + rqData,
            timeout: 2000,
            success: function (res) {
                if (res.success) {
                    window.location.href = res.url;
                }
                else {
                    alert(res.mess);
                }
             
                App.unblockUI(pageContent);
                //$("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                //if (status == 'timeout') {//超时,status还有success,error等值的情况
                //    App.unblockUI(pageContent);
                //    $("#divMsg").html("请等待一段时间后去下载中心下载");
                //    $("#divTipsForm").modal('show');
                //}
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }


    var showRecordLog = function (id) {
        $.ajax({
            type: "POST",
            data: { rid: id },
            url: "/survey/award/logview",
            success: function (res) {
                if (res != null && res != "") {
                    $("#RecordLog").html(res);
                    $('#divRecordLog').modal('show');
                }
            },
            error: function (res) {
            }
        });
    }

    var ReSend = function (id,type) {
        App.blockUI($("#divRecordLog"), false);
        $.ajax({
            type: "POST",
            data: { rid: id, type: type },
            url: "/survey/award/resend",
            success: function (res) {
                if(res.m==0)
                {
                    App.showTips(res.msg);
                }
                else {
                    App.showTips("重发成功!");
                }
                $('#divRecordLog').modal('hide');
                App.unblockUI($("#divRecordLog"));
                getList();
            },
            error: function (res) {
                App.unblockUI($("#divRecordLog"));
            }
        });
    }

    return {
        init: function () {
            getList();
            $(".form_datetime").datepicker({
                autoclose: true,
                format: 'yyyy-mm-dd',
                pickerPosition: 'bottom-left',
                language: 'cn'
            });

            $("#exportexcel").click(function () {
                Export();
            })


        },
        getList: getList,
        showRecordLog: showRecordLog,
        ReSend: ReSend
    }
}();
