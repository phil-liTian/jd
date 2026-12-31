;

//添加小程序授权页面
var addWxConfig = function () {
    window.open("/JdMiniAppConfig/Add", "_self");
};

//获取页面数据
var _getListData = function (pageIndex, successCallback) {
    var postData = {
        PageIndex: pageIndex,
        MallID: $("#txt_mallId").val(),
    };

    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/JdMiniAppConfigApi/GetJdMiniAppConfigList",
        success: function (res) {
            App.unblockUI(pageContent);
            //var strHtml = doT.template($("#wxMiniConfigTemplate").html())(res.d);;
            //$('#divList').html(strHtml);
            $("#pager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.totalCount,
                ajaxProviderFormat: "List.getListData({0})"
            });
            List.pageData = res.d;
            if (List.pageData && List.pageData.length > 0) {
                var strHtml = doT.template($("#wxMiniConfigTemplate").html())(List.pageData);
                $('#divList').html(strHtml);
            } else {
                $('#divList').html('<tr><td style="text-align: center" colspan="9">暂无数据</td></tr>');
            }
         /*   bindAppSecretCheck();*/
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};

var bindAppSecretCheck = function () {
    if (List.pageData && List.pageData.length>0) {
        for (var i = 0; i < List.pageData.length; i++) {
            getCheckAppSecret(List.pageData[i].ID, List.pageData[i].AppID, List.pageData[i].AppSecrect);
        }
    } else {
        $('#divList').html('<tr><td style="text-align: center" colspan="9">暂无数据</td></tr>');
    }
}

var getCheckAppSecret = function (id, appId, appSecrect) {
    var postData = {
        AppId: appId,
        AppSecrect: appSecrect
    };
    $.ajax({
        type: "POST",
        data: postData,
        async :true,
        url: "/api/JdMiniAppConfigApi/GetAppSecrectIsValidate",
        success: function (res) {
            setAppSecrectIsValidate(id, res.d);
            var strHtml = doT.template($("#wxMiniConfigTemplate").html())(List.pageData);
            $('#divList').html(strHtml);
        },
        error: function (res) {
           
        }
    });
}

var setAppSecrectIsValidate = function (id, isValidate) {
    var dataList = List.pageData.filter(item => item.ID == id);
    if (dataList && dataList.length > 0) {
        dataList[0].AppScrectIsValidate = isValidate;
    };
};

var removeItem = function (configId) {
    if (!confirm("确定要删除吗?")) {
        return false;
    }

    var postData = {
        ID: configId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/JdMiniAppConfigApi/DeleteWxMiniConfig",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            App.showTips("删除成功", 1000, function () {
                location.reload();
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};



var getLiteAppMalls = function () {
    $.ajax({
        type: "POST",
        url: "/api/WxMiniAppApi/GetMallList",
        success: function (res) {
            console.log(res);
            var strHtml = doT.template($("#MallsTemplate").html())(res.d);
            strHtml = '<option value="0">全部</option>' + strHtml;
            $('#txt_mallId').html(strHtml);
        },
        error: function (res) {
        }
    });
}



var initEvent = function () {
    //点击查询
    $("#btnSearch").click(function () {
        _getListData(1);
    });

    //获取商场下拉框
    getLiteAppMalls();
}

var updateIsCanGetToken = function (id) {
    if (!confirm("确定要修改吗？")) {
        return false;
    }
    var postData = {
        Id: id,
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/JdMiniAppConfigApi/UpdateIsCanGetToken",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("修改成功", 1000, function () {
                    _getListData(1);
                });
            }
            else {
                App.showTips(res.e);
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

var List = {
    data: {},
    pageData :[],
    //初始化页面数据
    init: function () {
        this._initEvent();
        this.getListData(1);
        initEvent();
    },
    _initEvent: function () {
        //新增按钮事件
        $("#btnAdd").click(addWxConfig);
    },

    getListData: function (pageIndex) {
        _getListData(pageIndex);
    },

    remove: function (configId) {
        removeItem(configId);
    },

    updateIsCanGetToken: updateIsCanGetToken
};