var List = function () {
    let delId = 0;
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "&begin1=" + $('#begin1').val().trim();
        rqData += "&begin2=" + $('#begin2').val();
        rqData += "&end1=" + $('#end1').val();
        rqData += "&end2=" + $('#end2').val();
        rqData += "&title=" + $('#name').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/SYGJ/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var handleForm = function () {

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });
        $('#btnSearch').click(function () {
            searchData();
        });
        $("#btnConfirm").click(function () {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            let rqData = {
                id: delId
            }
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/JMJT/delete",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        delId = 0;
                        App.showTips('删除成功！',1500, function () {
                            if (res.success) {
                                searchData();
                            }
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        });
    }

    var Delete = function (id) {
        delId = id

        $("#divConfirm").modal('show');
    }

    var CopyUrl = function (then) {
        $(then).children("span").addClass("hide")
        $(then).children("input").attr("type", "text");
        $(then).children("input")[0].select();
        document.execCommand("Copy");
    }

    var reduction = function (then) {
        var _this = $(then).parent("a")
        _this.children("input").attr("type", "hidden");
        _this.children("span").removeClass("hide");

    }

    var DownLoadQR = function (ActivityId) {
        var world = prompt("请输入要生成的二维码数","");
        let num = parseInt(world) 
        if (num == undefined || isNaN(num)) {
            //alert("您的输入:" + world + "不是一个有效的数值");
            return
        }
        if (num <= 0) {
            alert("请输入一个的正整数");
            return
        }
        let mallid = $("#MallID").val();
        window.open(`/SYGJ/ExportZip?mallID=${mallid}&ActivityId=${ActivityId}&QrNum=${num}`,"_blank")
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        },
        Delete: Delete,
        CopyUrl: CopyUrl,
        reduction: reduction,
        DownLoadQR: DownLoadQR
    };
}();