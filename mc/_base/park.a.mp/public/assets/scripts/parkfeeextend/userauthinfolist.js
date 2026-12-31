var List = function () {

    //查询分页列表
    var getList = function (pageIndex) {
      
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
      
        var mobile = "";
        var uid = "";
        var keyword = $.trim($("#keyword").val());
        if (keyword != "") {
            if ($(':radio[name="keyType"]:checked').val() == "0") {
                mobile = keyword;
            } else {
                uid = keyword;
            }
        }
        var postData = {
            mallID: $("#mallID").val(),
            uid: uid,//$("#uid").val(),
            //CardNo: $.trim($("#cardNo").val()),
            mobile: mobile,//$.trim($("#mobile").val()),
            orderRecords: $("#orderRecords").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: ($("#pageSize_wrap").val() || 20)//App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/UserAuthInfoListView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.e == 'success') {
                    // $('#divList').html(res);
                    var mockData = {
                        userAuthInfoList: res.d.UserAuthInfoList,
                        dic: res.d.Dic,
                        userModelDic: res.d.UserModelDic,
                        totalCount: res.d.TotalCount,
                    }

                    // 渲染页面
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'UserAuthInfoListTemplate',
                        data: mockData,
                    });  
                    
                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: App.pageSize,
                        totalPageCount: mockData.totalCount,
                        className: "pagination",
                        ajaxProviderFormat: "List.getList({0})"
                    });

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
    //获取选中的优惠权益
    var getBoxCheck = function (id) {
        var $inputs = $(".checkbox-list .checkbox-inline input");
        var textValue = "";
        $inputs.each(function (index, item) {
            var $this = $(this);
            if ($this.prop("checked")) {
                textValue += $this.val() + (",");
            }
        });
        $('#' + id).val((textValue == "") ? "" : textValue.substring(0, textValue.length - 1));
    }

    //订单导出
    var orderExport = function () {

        var mobile = "";
        var uid = "";
        var keyword = $.trim($("#keyword").val());
        if (keyword != "") {
            if ($(':radio[name="keyType"]:checked').val() == "0") {
                mobile = keyword;
            } else {
                uid = keyword;
            }
        }

        var rqData = "mallID=" + $("#mallID").val();
        rqData += "&uid=" + uid;
        rqData += "&mobile=" + mobile;
        rqData += "&orderRecords=" + $("#orderRecords").val();
        var pageIndex = $("#pageIndexExport").val();
        var pageSize = $("#pageSizeExport").val();
        rqData += "&pageIndex=" + (pageIndex == null ? 1 : pageIndex);
        rqData += "&pageSize=" + (pageSize == null ? 500 : pageSize);
        location.href = mpGlobalUtils.createPageRoutePath("/ParkFeeExtend/UserAuthInfoOrderExport?" + rqData);
    }

    return {
        //main function to initiate the module
        init: function () {
            handleForm();
            getList();
        },
        getBoxCheck: getBoxCheck,
        getList: getList,
        orderExport: orderExport,
    };
}();