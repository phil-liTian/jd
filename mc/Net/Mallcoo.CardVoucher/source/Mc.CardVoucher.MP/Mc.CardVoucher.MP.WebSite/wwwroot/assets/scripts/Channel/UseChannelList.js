
var UC = function () {
    //页数
    var PageIndex = 1;
    //数量
    var PageSize = 10;

    //查找列表
    var getList = function (pageIndex) {

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {};
        postData.mallId = Tools.GetParam("mallid");
        postData.pic = {};
        postData.pic.Name = $("#txt_Name").val();//券类型

        postData.pageIndex = pageIndex;
        postData.pageSize = PageSize;

        $.ajax({
            type: "Post",
            data: postData,
            url: "/Channel/UseChannelListView",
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
    };
}();