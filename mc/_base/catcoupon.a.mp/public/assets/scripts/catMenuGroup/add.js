;
//初始化页面事件
var initEvent = function () {
    //提交
    $("#btnSubmitExp").click(function () {

        if (!$("#groupName").val()) {
            alert("必须输入分组名称");
            return false;
        }

        if (!$("#weight").val()) {
            alert("必须输入权重");
            return false;
        }
      
        var postData = {
            ID: $("#hidID").val(),
            GroupName: $("#groupName").val(),
            Weight: $("#weight").val()
        };

        var pageContent = $('#configtable');
        var url = "/api/catcoupon/CatMenuGroup/AddMenuGroup";
        if ($("#hidID").val()) {
            url = "/api/catcoupon/CatMenuGroup/UpdateMenuGroup";
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType : "application/json; charset=UTF-8",
            url: url,
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        location.href = Menu.sitePath + "/CatMenuGroup/List.html";
                    });
                  
                } else {
                    alert("保存失败");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    });
}

//获取小程序的信息
var getMenu = function (menuGroupId, callback) {
    var postData = {
        id: menuGroupId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/catcoupon/CatMenuGroup/GetMenuGroup",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (!res.success) {
                App.showTips("加载数据失败，请稍后再试！");
                return false;
            }
            //填充页面的基本数据
            return callback(res.data);
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

var initAddEvent = function (menuGroupId) {
    //填充数据
    getMenu(menuGroupId, function (menuGroup) {
        if (!menuGroup) {
            return false;
        }
        $("#groupName").val(menuGroup.GroupName);
        $("#weight").val(menuGroup.Weight);
       
    
    });
}

var Add = {
    menuGroupId: 0,
    //初始化页面
    init: function (menuGroupId) {
        this.menuGroupId = menuGroupId;
        if (menuGroupId > 0) {
            $("#hidID").val(menuGroupId);
            initAddEvent(menuGroupId);
        }
        initEvent();
    }
};