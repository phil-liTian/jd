var IcsList = function () {
    var form = $('#formList');
    var formRank = $("#formRank");

    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "status=" + $("#Status").val();
        rqData += "&mallId=" + $("#MallID").val();
        rqData += "&robotType=" + $.trim($("#RobotType").val());
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Ics/AccountListView",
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

    //删除记录
    var showDivConfirm = function (id, status) {
        $("#selID").val(id);
        $("#divConfirm").modal("show");
    }


    //修改状态
    var showChangeStatus = function (id,  status) {
        $("#selID").val(id);
        if (status == "Normal") {
            $("#divUpdateStatus_operate").html("禁用");
        } else if (status == "Freezed") {
            $("#divUpdateStatus_operate").html("启用");
        }

        $("#divUpdateStatus_mallInfo").html(id);
        $("#divUpdateStatus").modal("show");
    }

    var changeStatus = function (status) {
        var rqData = "id=" + $("#selID").val() + "&status=" + status ;
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Ics/UpdateAccountStatus",
            success: function (res) {
                if (res != null && res != "") {
                    $("#divUpdateStatus").modal("hide");
                    App.showTips(res.success ? "修改状态成功！" : res.err);
                    if (res.success) {
                        searchData();
                    }
                }
            },
            error: function (res) {
                $("#divUpdateStatus").modal("hide");
                App.showTips("修改状态失败，请重试!");
            }
        });
    }

    var deleteIcsAccount = function (id) {
        if (confirm("是否确认删除；删除后无法恢复!")) {
            var rqData = "id=" + id;
            $('#tr').html("")
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Ics/DeleteIcsAccount",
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

    function ConvertStatus(status) {
        switch (status) {
            case 1:
                return "正常"
                break;
            case 0:
                return "冻结"
                break;
            case -1:
                return "删除"
                break;
            default:
                return ""
        } 
    }

    /* json返回时间戳转换时间类型 */
    function ConvertDate(jsondate) {
        var date = new Date(parseInt(jsondate.replace("/Date(", "").replace(")/", ""), 10));
        var year = date.getFullYear();
        var month = date.getMonth() + 1;
        var day = date.getDate();
        var h = date.getHours();
        var m = date.getMinutes();
        var s = date.getSeconds();
        return year + "-" + add0(month) + "-" + add0(day) + " " + add0(h) + ":" + add0(m) + ":" + add0(s);
    }
    function add0(m) { return m < 10 ? '0' + m : m }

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

        $("#btnUpdateStatus").click(function () {
            if ($("#divUpdateStatus_operate").html() == "禁用") {
                changeStatus(0);
            } else if ($("#divUpdateStatus_operate").html() == "启用") {
                changeStatus(1);
            }
            
        });

        $("#btnConfirm").click(function () {
            if ($("#divUpdateStatus_operate").html() == "冻结") {
                changeStatus(0);
            } else if ($("#divUpdateStatus_operate").html() == "解冻") {
                changeStatus(1);
            }

        });

    }

    return {
        init: function () {
            handleForm();
            window.searchData = searchData;
            window.showDivConfirm = showDivConfirm;
            window.showChangeStatus = showChangeStatus;
            //initCitys();
            searchData();
        },
        deleteIcsAccount: deleteIcsAccount
    };

}();