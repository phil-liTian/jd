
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
                url: "/CardVoucher/PutInChannelDisable",
                success: function (res) {
                    App.showTips(res.Code==1 ? "禁用成功！" : res.Message);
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
                url: "/CardVoucher/PutInChannelDisable",
                success: function (res) {
                    App.showTips(res.Code==1 ? "启用成功！" :res.Message);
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
        postData.mallId = Tools.GetParam("mallid");
        postData.pic = {};
        postData.pic.ChannelNo = $("#txt_ChannelNo").val().trim();
        postData.pic.Name = $("#txt_Name").val();//券类型
        postData.pic.State = $("#ddl_State").val();//领取

        postData.pageIndex = pageIndex;
        postData.pageSize = PageSize;

        $.ajax({
            type: "Post",
            data: postData,
            url: "/CardVoucher/PutInChannelListView",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#list").html(res);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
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