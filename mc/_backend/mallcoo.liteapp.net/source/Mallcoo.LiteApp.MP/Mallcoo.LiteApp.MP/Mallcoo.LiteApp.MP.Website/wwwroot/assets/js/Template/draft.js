;

//查询
var getDraftList = function (pageIndex) {
    var postData = { PageIndex: pageIndex };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/GetDraftList",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);

            var arrayLength = res.d.length;
            var data = res.d.slice((pageIndex - 1) * 10, pageIndex * 10);
            var strHtml = doT.template($("#draftTemplate").html())(data);;
            $('#divDraftList').html(strHtml);
            $("#draftpager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: arrayLength,
                ajaxProviderFormat: "List.getDraftList({0})"
            });
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}


var AddOpTemplate = function (draftId) {
    if (!confirm("确定要将草稿选为小程序代码模版吗?")) {
        return false;
    }

    var postData = {
        DraftId: draftId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/TemplateApi/AddDraftToTemplate",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                App.showTips("添加成功", 1000, function () {
                    location.reload();
                });
            }
            else {
                App.showTips(res.e, 1000);
            }        
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};




var List = {
    data: {},
    //初始化页面数据
    init: function () {
        this.getDraftList(1);
    },
    getDraftList: function (pageIndex) {
        getDraftList(pageIndex);
    },
    AddOpTemplate: function (draftId) {
        AddOpTemplate(draftId);
    }

};