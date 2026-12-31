var List = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            mallID: $("#mallID").val(),
            title: $("#title").val(),
            refPageId: $('#refPage').val(),
            userGroup: $('#userGroup').val(),
            startTime: $('#startTime').val(),
            endTime: $('#endTime').val(),
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Advers/AdsFloat/AdvertisementFloatListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var handleForm = function () {
        $("#btnSearch").click(function () {
            getList();
        });

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $('#IsOpenAdsFloat').change(function () {
            IsOpenAdsFloat();
        });
    }
    //删除
    var delFloat = function (id) {
        $('#divConfirmFloat').modal('show');
        $("#btnConfirm").one("click", function () {
            $.ajax({
                type: "POST",
                data: {id:id},
                url: "/Advers/AdsFloat/Del",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            getList();
                        }
                        else {
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('状态修改失败，请重试!');
                }
            });
        });
    }


    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Advers/AdsFloat/AdvertisementFloatChangeStatus",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success) {
                        getList();
                    }
                    else {
                        App.showTips(res.err);
                    }
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        //$("#btnConfirm").unbind("click");
    }

    //加载页面位置配置数据
    var getPageLocationListData = function () {

        $.ajax({
            url: "/Advers/AdsFloat/PageLocationGetAllListData",
            type: "POST",
            data: {},
            success: function (res) {
                if (res.data != null) {
                    $.each(res.data, function (index, item) {
                        $("#refPage").append("<option value='" + item.ID + "'>" + item.PageName + "</option>");
                    });
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            }
        });

    }

    //是否开启浮动广告
    var IsOpenAdsFloat = function () {

        var rqData = {
            mallID: $("#mallID").val(),
            IsOpenAdsFloat: $("#IsOpenAdsFloat").is(':checked'),
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Advers/AdsFloat/IsOpenAdsFloat",
            success: function (res) {
            },
            error: function (res) {
            }
        });
    }

    var sortBy = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc");
            sortDirection = "asc";
        } else {
            $(elem).attr("class", "sorting_desc");
            sortDirection = "desc";
        }
        sortBy = name;

        getList();
    }

    return {
        init: function () {
            //$('.make-switch').bootstrapSwitch();
            handleForm();
            getPageLocationListData();
            getList();
        },
        //getPageLocationListData: getPageLocationListData,
        getList: getList,
        changeStatus: changeStatus,
        delFloat: delFloat,
    };
}();