var List = function () {

    var PageSelect = function () {
        getOrderList(1);
    }

    //查询支付记录分页列表
    var getOrderList = function (pageIndex) {
       
        $('#btnSearch').attr("disabled", "disabled");
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            BusiType: $("#BusiType").val(),
            SceneType: $("#SceneType").val(),
            jsFunc: "List.getOrderList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: ($("#pageSize_wrap").val() || 20)//App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/SceneRecordRegistryList" ),
            success: function (res) {
                $('#btnSearch').removeAttr("disabled");
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    var mockData = {
                        List: res.d,
                        busiTypeMap: window.busiTypeMap,
                        sceneTypeMap: window.sceneTypeMap,
                    }
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: mockData,
                    });

                    $("tbody tr").click(function () {
                        $("tbody tr").removeClass("tr-hover");
                        $(this).addClass("tr-hover");
                    });

                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn('', '', '1');
            },
            error: function (res) {
                $('#btnSearch').removeAttr("disabled");
            }
        });
    }

    var handleOrder = function () {

        $("#btnSearch").click(function () {
            getOrderList();
        });
    }

    var DelOne = function (id) {
        if (confirm("你确认要删除吗？")) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                Id: id
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DeleteSceneRecordRegistry"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    getOrderList(1);
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                }
            });
        }
        
    }

    return {
        //main function to initiate the module
        init: function () {
            handleOrder();
            getOrderList();
        },
        getOrderList: getOrderList,
        DelOne: DelOne
    };
}();