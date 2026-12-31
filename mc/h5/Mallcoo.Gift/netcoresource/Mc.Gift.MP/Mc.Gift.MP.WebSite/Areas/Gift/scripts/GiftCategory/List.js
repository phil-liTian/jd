var GiftCategoryList = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "GiftCategoryList.getList",
            keyword: $("#Keyword").val() || "",
            mallId: $("#MallID").val(),
            status: $("#Status").val(),
            StartTime: $("#StartTime").val(),
            EndTime: $("#EndTime").val(),
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Gift/GiftCategory/ListView",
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

    var ForzenCategory = function (categoryID, status) {
        var message = status == 1 ? "确认要启用此分类吗？" : "确认要冻结此分类吗？";
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Gift/GiftCategory/ForzenCategory",
                data: { categoryId: categoryID, status: status },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips(status == 1 ? "已启用" : "已冻结");
                        getList();
                    }
                    else {
                        App.showTips('操作失败，请重试！');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var formRank = $("#formRank");
    var handleForm = function () {
        var error = $('.alert-danger', formRank);
        var success = $('.alert-success', formRank);

        formRank.validate({
            errorElement: 'span',
            erroeClass: 'help-block',
            focusInvalid: true,
            ignore: '',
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
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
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

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $("#Category").change(function () {
            getSubCategory($("#MallID").val(), $(this).val());
        });

        $("#btnPostRank").click(function () {
            var id = $("#ID").val();
            var count = $("#Sort").val();
            // 判断数值为正整数
            if (!/^-?\d+$/.test(count)) {
                App.showTips('操作失败，请输入整数');
                return false;
            }

            if (count < 0) {
                App.showTips('操作失败，权重应该大于等于0');
                return false;
            }

            var message = "确认要修改权重吗？";
            if (confirm(message)) {
                App.blockUI(pageContent, false);
                $.ajax({
                    url: "/Gift/GiftCategory/UpdateRank",
                    data: { MallID: $("#MallID").val(), id: id, sort: count },
                    type: "POST",
                    success: function (result) {
                        if (result && result.success) {
                            $('#divUpdateRank').modal('hide');
                            getList();
                        }
                        else {
                            App.showTips('操作失败，请重试！');
                        }
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('操作失败，请重试！');
                    }
                });
            }
        });

    }

    var UpdateRank = function(id,rank)
    {
        $("#ID").val(id);
        $("#Sort").val(rank);
        $('#divUpdateRank').modal('show');
    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        ForzenCategory: ForzenCategory,
        getList: getList,
        UpdateRank: UpdateRank
    };
}();