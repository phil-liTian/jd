
var PIC = function () {
    //页数
    var PageIndex = 1;
    //数量
    var PageSize = 10;

     //执行禁用操作
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").one("click",function () {
            var rqData = {
                  picid: id,
                  state:"Freezed"
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/coupon/CardVoucher/PutInChannelDisable",
                success: function (res) {
                    App.showTips(res.code==1 ? "禁用成功！" : res.message);
                    getList();
                },
                error: function (res) {
                    App.showTips('禁用失败，请重试!');
                }
            });
        });
    }

      //执行启用操作
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").one("click",function () {
            var rqData = {
                picid: id,
                state:"Normal"
            };
           
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/coupon/CardVoucher/PutInChannelDisable",
                success: function (res) {
                    App.showTips(res.code==1 ? "启用成功！" :res.message);
                    getList();
                },
                error: function (res) {
                    App.showTips('启用失败，请重试!');
                }
            });
        });
    }

    //查找列表
    var getList = function (pageIndex) {

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {};
        postData.mallId = Tools.GetParam("mallid") || Tools.GetParam("mallID") || Tools.GetParam("mallId") || "";
        postData.pic = {};
        postData.pic.ChannelNo = $("#txt_ChannelNo").val().trim();
        postData.pic.Name = $("#txt_Name").val();//券类型
        postData.pic.State = $("#ddl_State").val();//领取

        postData.pageIndex = pageIndex || 1;
        postData.pageSize = PageSize;
        postData.responseType = "json";

        $.ajax({
            type: "Get",
            data: postData,
            url: "/api/coupon/CardVoucher/PutInChannelListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.code == 1 && res.data) {
                    var html = PICListView.getListView(res.data, res.config || {});
                    $("#list").html(html);
                } else if (typeof res === "string") {
                    $("#list").html(res);
                } else {
                    $("#list").html("暂无数据");
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                $("#list").html("加载失败，请重试");
            }
        });
    }

 

    var handleForm = function () {       

        $("#btnSearch").click(function () {
            getList(PageIndex);
        });

        
    }

    //初始化    
    return {
        init: function () {
            handleForm();
            getList(PageIndex);
            windows.getList = getList;
        },
        getList: getList,
        changeDisabledStatus: changeDisabledStatus,
        changeEnabledStatus: changeEnabledStatus
    };
}();