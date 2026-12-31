var TempSet = function () {

    //选择纸张
    var paperSel=function(id)
    {
        if ($("#hidPaperTID").val() != id) {
            $("#temp_div").html("");
            $("#hidPaperTID").val(id);
            //模版数据变更
            getTickTemp(id);
        }
    }

    //模版选择
    var tickTempSel = function (id,key) {
        if ($("#hidticketTempID").val() != id) {
            $("#div_SetContent").html("");
            $("#hidTempKey").val(key);
            $("#hidticketTempID").val(id);
            //需要填写的模版内容
            getTempContent(key);
        }
    }

    //纸张下一步
    var btnPaperClick = function () {
        if ($("#hidPaperTID").val() == "" || $("#hidPaperTID").val() == "0") {
            alert("请选择纸张");
        } else {
            $("#div_SelPaper").hide();
            $("#div_SelTemplate").show();
        }
    }

    //模版选择下一步
    var btnTempNextClick = function () {
        if ($("#hidticketTempID").val() == "" || $("#hidticketTempID").val() == "0" || $("#hidTempKey").val() =="") {
            alert("请选择模版");
        } else {
            //获取模版内容
            $("#div_SelTemplate").hide();
            $("#div_SetTemplateContent").show();
        }
    }

    //设置模版上一步
    var btnTempbackClick=function()
    {
        $("#div_SelPaper").show();
        $("#div_SelTemplate").hide();
    }

    //设置模版内容上一步
    var btnContentBackClick = function () {
        $("#div_SelTemplate").show();
        $("#div_SetTemplateContent").hide();
    }

    //获取模版
    var getTickTemp = function (id) {
        var pageContent = $('#div_SelPaper');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#hidmallID").val(),
            paperid: id            
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/TicketQrCode/GetListByPaperID",
            success: function (res) {
                App.unblockUI(pageContent);                
                var template = $("#ticketTemp").html();
                var html = new EJS({ text: template }).render({ tempList: res.d });
                $("#temp_div").html(html);
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    //获取模版需要输入的内容
    var getTempContent=function(key)
    {
        var pageContent = $('#div_SelTemplate');
        App.blockUI(pageContent, false);
        var postData = {
            key: key
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/TicketQrCode/GetTempContent",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#div_SetContent").html(res);
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }
    
    //完成提交
    var SetContentComplete=function()
    {
        var key = $("#hidTempKey").val();

        switch (key)
        {
            case "50X70-1":
                console.log("50X70-1");
                break;
            case "50X90-1":
                console.log("50X90-1");
                break;
            case "50X90-2":
                console.log("50X90-2");
                break;
            case "68X140-1":
                console.log("68X140-1");
                break;
        }

    }

    //初始加载
    var handleForm = function () {
        //纸张页面下一步
        $("#btnpaperNext").click(function () {
            btnPaperClick();
        });

        //设置模板上一步
        $("#btnTempBack").click(function () {
            btnTempbackClick();
        });

        //模版页面下一步
        $("#btnTempNext").click(function () {
            btnTempNextClick();
        });

        //设置模版内容上一步
        $("#btnContentBack").click(function () {
            btnContentBackClick();
        });

        //设置内容完成
        $("#btnContentComplete").click(function () {
            SetContentComplete();
        });
    }

    return {
        init: function () {
            handleForm();
        },
        paperSel: paperSel,
        tickTempSel: tickTempSel
    }
}();