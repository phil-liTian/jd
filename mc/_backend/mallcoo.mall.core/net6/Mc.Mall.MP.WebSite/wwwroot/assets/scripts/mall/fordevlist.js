var ForDevList = function () {
    var form = $('#formList');
    var formRank = $("#formRank");

    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "city=" + $("#City").val();
        rqData += "&online=" + $("#OnLine").val();
        rqData += "&status=" + $("#Status").val();
        rqData += "&malltype=" + $("#MallType").val();
        rqData += "&keywords=" + $.trim($("#keyword").val());
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Mall/ForDevListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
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

    var deleteMall = function (mid) {
        if (confirm("是否确认删除；删除后无法恢复!")) {
            var rqData = "mid=" + mid;
            $('#tr').html("")
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Mall/DeleteMall",
                success: function (res) {
                    if (res.success) {
                        searchData();
                    }
                },
                error: function (res) {
                    $("#divUpdateStatus").modal("hide");
                    App.showTips("删除失败，请重试!");
                }
            });
        }
        
    }
    //修改商场类型
    var showChangeMallType = function (mallid, mallName, mallType) {
        $("#selMallID").val(mallid);
        var changeType = "";
        var typeclass = "";
        if (mallType == 1) {
            changeType = 2;
            changeTypeName = "测试";
        }
        if (mallType == 2) {
            changeType = 1;
            changeTypeName = "正式";
        }
        $("#mallNameTip").text(mallName);
        $("#mallTypeTip").text('"' + changeTypeName + '"');
        $("#btnTypeConfirm").attr("changeType", changeType);
        $("#divUpdateMallType").modal("show");
    }

    var changeType = function (type) {
        var rqData = "mid=" + $("#selMallID").val() + "&type=" + type;
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Mall/UpdateMallType",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "修改成功！" : res.err);
                    if (res.success) {
                        searchData();
                    }
                }
            },
            error: function (res) {
                App.showTips("修改失败，请重试!");
            }
        });
    }

    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        formRank.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Rank: {
                    number: true,
                    required: true
                }
            },

            messages: {
                Rank: {
                    number: "请输入数字",
                    required: "请输入排序权重"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                searchData();
                return false;
            }
        });

        $('#btnSearch').click(function () {
            searchData();
        });
        $("#btnTypeConfirm").click(function () {
            var type = $(this).attr("changeType");
            changeType(type);
        });
  

    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.showChangeMallType = showChangeMallType;
        },
        deleteMall: deleteMall
    };

}();