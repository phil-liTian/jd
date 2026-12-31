var List = function () {

    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($("#Mobile").val()));
        rqData += "&expTimeStart=" + $("#ExpTimeStart").val();
        rqData += "&expTimeEnd=" + $("#ExpTimeEnd").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Message/SMSVCodeListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#list").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        return false;
    }

    //Excel导出
    var listExport = function () {
        var params = "?mallId=" + $('#MallID').val() + "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim())) + "&expTimeStart=" + $("#ExpTimeStart").val() + "&expTimeEnd=" + $("#ExpTimeEnd").val();
        window.open("/Message/ExportSMSVodeByCondition" + params);
    }

    //小眼睛查看单条验证码：整条内容替换为明文
    var handleViewVCode = function () {
        $(document).on('click', '.js-view-vcode', function () {
            var $btn = $(this);
            var $text = $btn.siblings('.js-vcode-text');
            if ($btn.data('revealed')) {
                return false;
            }
            $.ajax({
                type: "POST",
                data: "id=" + $btn.data('id') + "&mallID=" + $btn.data('mallid'),
                url: "/Message/GetSMSVCodeDetail?groupID=" + App.getQueryStringByName('groupID'),
                success: function (res) {
                    if (res != null && res.success == true) {
                        $text.text(res.data.Content);
                        $btn.data('revealed', true);
                        $btn.find('i').attr('class', 'icon-eye-close');
                    } else {
                        $('#modal_tip_body').html(res && res.msg ? res.msg : '查询失败，请重试!');
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                        }, 2000);
                    }
                },
                error: function () {
                    $('#modal_tip_body').html('查询失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
            return false;
        });
    }

    var handleEdit = function () {
        $(".form_datetime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            minuteStep: 1,
            language: 'cn',
        });

    }

    $('#btnExport').click(function () {
        listExport();
    });

    $('#btnSearch').click(function () {
        searchData();
    });

    return {
        //main function to initiate the module
        init: function () {
            handleEdit();
            handleViewVCode();
            window.searchData = searchData;
            searchData();
        }
    };

}();
