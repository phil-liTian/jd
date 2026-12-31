var Edit = function () {

    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }
    //0-9自然数
    var PositiveZ = function (value) {
        var reg = /^[0-9]\d*$/;
        return !reg.test(value);
    }

    //判断输入数据是否正常
    var formTips = function () {
        debugger;
        var start = $("#txtStartNotifyHour").val();
        var end = $("#txtEndNotifyHour").val();
        if (start.length == 4)
            start = "0" + start;
        if (end.length == 4)
            end = "0" + end;
        if(start>=end)
        {
            $("#divMsg").html("通知时间段开始必须小于结束");
            $("#btnSave").attr("disabled", false);
            $("#divTipsForm").modal('show');
            return false;
        }
        if ($("#txtNotifyInterval").val().replace(/\s/g, "") == "")
        {
            $("#divMsg").html("通知频率不能为空！");
            $("#btnSave").attr("disabled", false);
            $("#divTipsForm").modal('show');
            return false;
        }
        if ($("#txt_TotalCount").val().replace(/\s/g, "") == "") {
            $("#divMsg").html("通知次数不能为空！");
            $("#btnSave").attr("disabled", false);
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

    //提交
    var btnSubmit = function () {
        var form = $('#formInfo');
        if (form.validate().form()) {
            var formJson = form.serializeObject();
            $("#btnSave").attr("disabled", true);
            if (formJson.MallIDList == null || formJson.MallIDList == "")
            {
                $("#divMsg").html("请选择需要管理的商场！");
                $("#btnSave").attr("disabled", false);
                $("#divTipsForm").modal('show');
                return;
            }else if(formJson.NotifyEvents==null || formJson.NotifyEvents=="")
            {
                $("#divMsg").html("请选择事件通知！");
                $("#btnSave").attr("disabled", false);
                $("#divTipsForm").modal('show');
                return;
            }
            else {
                if (formTips()) {
                    if(formJson.MallIDList.constructor != Array)
                        formJson.MallIDList = formJson.MallIDList.split(',');
                    formJson.NotifyEvents = formJson.NotifyEvents.split(',');
                    var pageContent = $('.portlet-body');
                    App.blockUI(pageContent, false);
                    var postData = {
                        postData:JSON.stringify(formJson),
                        formNotifyHour: $("#txtStartNotifyHour").val() + "-" + $("#txtEndNotifyHour").val(),
                        formNotifyInterval: $("#txtNotifyInterval").val() + $("#selNotifyInterval").val(),
                        formTotalCount: $("#txt_TotalCount").val()
                    }
                    $.ajax({
                        type: "POST",
                        data: postData,
                        url: "/Contact/PostEdit",
                        success: function (res) {
                            if (res != null && res != "") {
                                if (res.success == false) {
                                    alert(res.err);
                                    $("#btnSave").attr("disabled", false);
                                    App.unblockUI(pageContent);
                                } else {
                                    $("#divMsg").html("保存成功！");
                                    $("#btnSave").attr("disabled", false);
                                    $("#divTipsForm").modal('show');
                                    App.unblockUI(pageContent);
                                    window.location.href = '/Contact/List';
                                }
                            } else {
                            }
                        },
                        error: function (res) {
                        }
                    });
                }
            }
        }
    }
    //返回
    var goBack = function () {
        window.location.href = '/Contact/List';
    }

    //首次加载
    var handForm = function () {
        //保存
        $("#btnSave").click(function () {
            btnSubmit();
        });
        //返回
        $("#btnBack").click(function () {
            goBack();
        });
        //时间格式选择器
        $('.timepicker-24').timepicker({
            autoclose: true,
            minuteStep: 1,
            showSeconds: false,
            showMeridian: false,
            defaultTime: false
        });

        //必填项
        var form = $('#formInfo');
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                MallIDList: {
                    required: true
                },
                NotifyEvents: {
                    required: true
                },
                Phone: {
                    required: true,
                    minlength: 11,
                    maxlength: 11,
                    mobile: true
                },
                NickName: {
                    required: true
                },
                NotifyInterval: {
                    required: true
                },
                TotalCount: {
                    required: true
                },
                Email: {
                    email: true
                }
            },

            messages: {
                MallIDList: {
                    required: "请选择需要管理的商场"
                },
                NotifyEvents: {
                    required: "请选择通知事件"
                },
                Phone: {
                    required: "请填写手机号码",
                    minlength: "手机号长度不得小于11位",
                    maxlength: "手机号长度不得大于11位",
                    mobile: "请填写正确的手机号码"
                },
                NickName: {
                    required: "请填写昵称"
                },
                NotifyInterval: {
                    required: "请填写通知频率"
                },
                TotalCount: {
                    required: "请填写通知次数"
                },
                Email: {
                    email: "请填写正确的邮箱格式",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-9'));
            },

            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },

            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        //手机号规则
        $.validator.addMethod('mobile', function (value, element) {
            var length = value.length;
            return this.optional(element) || (length == 11 && /(^1[34568][0-9]{9}$)/.test(value));
        }, '请输入格式正确的手机号码');

        //查询商场
        if ($("#mallIDList1")[0] != null) {
            $("#mallIDList1").select2({
                placeholder: "请输入商场名称",
                multiple: true,
                minimumInputLength: 1,
                ajax: {
                    type: "POST",
                    url: "/Service/GetMallList",
                    dataType: 'json',
                    data: function (term, page) {
                        return {
                            name: term, // search term
                            limit: 10,
                            city: $('#city').val() ? $('#city').val().join() : ""
                        };
                    },
                    results: function (data, page) { // parse the results into the format expected by Select2.
                        // since we are using custom formatting functions we do not need to alter remote JSON data
                        return {
                            results: data.malls
                        };
                    }
                },
                initSelection: function (element, callback) {
                    var data = [];
                    var vals = element.val().split(",");
                    var texts = $('#mallName').val().split(",");

                    if (vals != null) {
                        $.each(vals, function (i, v) {
                            data.push({ ID: v, FullName: texts[i] });
                        });
                    }

                    callback(data);
                },
                id: function (obj) {
                    return obj.ID;
                },
                formatResult: function (mall) {
                    //var folder = "mc";
                    var markup = "<table class='movie-result'><tr>";

                    if (mall.Logo !== "" && mall.Logo !== null && mall.Logo !== undefined) {
                        if (mall.Logo.substr(0, 2) == "mc") {
                            //markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                            markup += "<td valign='top'><img src='//i1.mallcoo.cn/mc/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                        } else {
                           // markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                            markup += "<td valign='top'><img src='//i1.mallcoo.cn/sp_mall/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                        }
                    } else {
                        markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                    }

                    markup += "<td valign='top'><h5 style='margin-left:5px;'>" + mall.FullName + "</h5>";
                    markup += "</td></tr></table>"
                    return markup;
                }, // omitted for brevity, see the source of this page
                formatSelection: function (mall) {
                    return mall.FullName;
                }, // omitted for brevity, see the source of this page
                dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
                escapeMarkup: function (m) {
                    return m;
                } // we do not want to escape markup since we are displaying html in results
            });
        }
    }


    return {
        init: function () {
            handForm();
            window.PositiveInteger = PositiveInteger;
            window.PositiveZ = PositiveZ;
        }
    }
}();