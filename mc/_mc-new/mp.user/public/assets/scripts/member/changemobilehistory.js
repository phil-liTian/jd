var List = function () {
    var form = $('#formEdit');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "userid=" + $('#UserID').val();
        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&layout=" + $('#Layout').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/ChangeMobileHistoryListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // $('#list').html(res);
                    const { Data, PageIndex, PageSize, TotalCount } = res.Data
                    const mockData = {
                        changemobilehistorylist: Data,
                        pageIndex: PageIndex,
                        pageSize: PageSize,
                        totalCount: TotalCount,
                    }

                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: mockData
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex || mockData.pageIndex,
                        pageSize: mockData.pageSize || 20,
                        totalPageCount:mockData.totalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });

                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('加载失败，请重试!');
            }
        });

        return false;

    }

    var postSendCode = function () {
        $('#VCode').rules("remove");
        $('#VCode').closest('.form-group ').removeClass("has-error");

        var mobileCode = $("#MobileCode").val();
        var mobileValue = $("#NewMobile").val().trim();
        if (mobileCode != undefined && mobileCode != "86") {
            mobileValue = mobileCode + "-" + $("#NewMobile").val().trim();
        }

        if (form.validate().form()) {
            $("#btnCode").attr("disabled", true);
            var data = {
                MallID: $("#MallID").val(),
                UserID: $("#formEdit #UserID").val(),
                NewMobile: mobileValue
            }
            $.ajax({
                type: "POST",
                data: data,
                url: mpGlobalUtils.createRequestPath("/Member/PostSendCode"),
                success: function (res) {
                    if (res != null && res != "" && res.success == true) {
                        App.showTips("验证码发送成功！");
                        var n = 60;
                        var t = setInterval(function () {
                            if (n == 0) {
                                clearInterval(t);
                                $("#btnCode").html("获取验证码");
                                $("#btnCode").attr("disabled", false);
                                n = 60;
                                return false;
                            }
                            $("#btnCode").html(" " + n-- + " 秒后重试");
                        }, 1000);
                    }
                    else {
                        App.showTips(res.Message);
                        $("#btnCode").html("获取验证码");
                        $("#btnCode").attr("disabled", false);
                    }
                },
                error: function (res) {
                    App.showTips("操作失败，请重试！");
                }
            });
        }
    }

    var postChangeMobile = function () {
        $('#VCode').rules("add", { required: true, messages: { required: "请输入验证码" } });
        if (form.validate().form()) {
            var mobileCode = $("#MobileCode").val();
            var mobileValue = $("#NewMobile").val().trim();
            if (mobileCode != undefined && mobileCode != "86") {
                mobileValue = mobileCode + "-" + $("#NewMobile").val().trim();
            }

            var data = {
                MallID: $("#MallID").val(),
                UserID: $("#formEdit #UserID").val(),
                NewMobile: mobileValue,
                VCode: $("#VCode").val()
            }
            $.ajax({
                type: "POST",
                data: data,
                url: mpGlobalUtils.createRequestPath("/Member/PostChangeMobile"),
                success: function (res) {
                    App.showTips(res.success ? "保存成功！" : res.Message, 1500, function () {
                        if (res.success) {
                            window.location.reload();
                        }
                    });
                },
                error: function (res) {
                    App.showTips("操作失败，请重试！");
                }
            });
        }
    }

    //处理表单
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                NewMobile: {
                    required: true,
                    mymobile: true
                },
                MobileCode: {
                    mymobile: true
                },
                VCode: {
                    required: true,
                }
            },
            messages: {
                NewMobile: {
                    required: "请输入新手机号",
                    mymobile: "请输入格式正确的手机号码",
                },
                VCode: {
                    required: "请输入验证码",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        $.validator.addMethod('mymobile', function (value, element) {
            //先移除掉上一次的提示
            $(element).closest(".has-error").find(".help-block").remove();

            value = $("#NewMobile").val();
            var length = value.trim().length;
            var mobileCode = $("#MobileCode").val();
            var isInternationalMobileNumber = $("#IsInternationalMobileNumber").val();
            if (isInternationalMobileNumber == 1 && mobileCode == undefined) {
                return false;
            }
            if (isInternationalMobileNumber == 1 && mobileCode == "86") {
                var reg = /^(((13[0-9]{1})|(14[0-9]{1})|(15[0-9]{1})|(16[0-9]{1})|(18[0-9]{1})|(17[0-9]{1})|(19[0-9]{1}))+\d{8})$/;
                return this.optional(element) || (length == 11 && reg.test(value.trim()));
            }
            return this.optional(element) || length > 3;
           
        }, '请输入格式正确的手机号码');

        $('#btnCode').click(function () {
            postSendCode();
        });

        $('#btnSave').click(function () {
            postChangeMobile();
        });
    }


    return {
        init: function () {
            handleForm();
            searchData();
        },
        searchData: searchData
    };
}();