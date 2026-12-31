var List = function () {

    //查询分页列表
    var getList = function (pageIndex) {
      
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
      
       
        var keyword = $.trim($("#keyword").val());
        var mobile = keyword;
        var postData = {
            mallID: $("#mallID").val(),
            parkID: $("#parkID").val(),
            mobile: mobile,
            dataType: $("#dataType").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: ($("#pageSize_wrap").val() || 20)//App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/XHJBlankRecordView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // $('#divList').html(res);
                    // 渲染页面
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: res.d,
                    })

                    // 初始化分页组件
                    // $("#pager").mcPager({
                    //     pageIndex: mockData.pageIndex,
                    //     pageSize: mockData.pageSize,
                    //     totalPageCount: mockData.totalCount,
                    //     className: "pagination",
                    //     ajaxProviderFormat: "Edit.getParkBonusRulesList({0})"
                    // });
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn('', '', '1');
            },
            error: function (res) {
            }
        });
    }
    //注册事件
    var handleForm = function () {

        $("#btnSearch").click(function () {
            getList();
        });
    }

    var setModal = function (id) {
        if (confirm("确认要删除该条数据，将无法恢复？")) {
            var rqData = {
                mallID: $("#mallID").val(),
                dataType: $("#dataType").val(),
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DelteXHJBlankRecord"),
                success: function (res) {
                    if (res.success) {
                        getList();
                    } else {
                        String.format(App.showTips('失败:{0}'), res.err);
                    }
                },
                error: function (res) {
                    App.showTips('失败，请重试!');
                }
            });
        }
    }

    return {
        //main function to initiate the module
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        setModal: setModal
    };
}();