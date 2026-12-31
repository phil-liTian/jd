var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData ="&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/McReceiptPersonnelListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if(res.success) {
                    const { ReceiptPersonnelList, TotalCount, rVMallGroupingList } = res.Data
                    var container = document.getElementById('list');
                    var template = document.getElementById('listview-template').innerHTML;
                    if(ReceiptPersonnelList?.length) {
                        ReceiptPersonnelList.forEach(item => {
                            item.groupStr = item.MallGroupingList?.map(group => {
                                if(rVMallGroupingList?.length) {
                                let i = rVMallGroupingList.find(f => f.ID == group)
                                if(i) return i.GroupName
                                }
                                return ''
                            }).join(',')
                        })
                    }
                    var data = {
                        list: ReceiptPersonnelList
                    };
                    container.innerHTML = nunjucks.renderString(template, data);
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: 20,
                        totalPageCount: TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
                }
                
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //修改上线状态
    var showChangeEnable = function (id,type) {
        $("#selReceiptPersonnelID").val(id);
        $("#isEnable").val(type);
        if (type == 0) {
            $("#isEnableTips").text("禁用");
        } else {
            $("#isEnableTips").text("启用");
        }
        
        $("#divIsEnable").modal("show");
    }

    var changeEnable = function () {
        var rqData = "id=" + $("#selReceiptPersonnelID").val();
        rqData += "&type=" + $("#isEnable").val();
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/UpdateReceiptPersonnelIsEnable",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "修改状态成功！" : res.Message);
                    if (res.success) {
                        searchData();
                    }
                }
            },
            error: function (res) {
                App.showTips("修改状态失败，请重试!");
            }
        });
    }

    var handleForm = function () {

        $('#btnSearch').click(function () {
            searchData();
        });

        $("#btnConfirm").click(function () {
            changeEnable();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.showChangeEnable = showChangeEnable;
        }
    };
}();