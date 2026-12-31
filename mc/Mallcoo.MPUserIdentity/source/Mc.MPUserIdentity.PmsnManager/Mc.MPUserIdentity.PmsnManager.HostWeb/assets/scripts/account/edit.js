var Edit = function () {
    var form = $('#formInfo');

    var IdentityTypeSel = function () {
        var _type = $('#identityType').val();
        if(_type!="3")//单商家
        {
            if($("#txtMobile").val().replace(/\s/g, "")=="")
            {
                alert("请输入手机号");
                return false;
            }
            else if ($("#Email").val().replace(/\s/g, "") == "") {
                alert("请输入邮箱");
                return false;
            }
        }
        return true;
    }

    var postData = function () {
        if (IdentityTypeSel()) {
        if (form.validate().form()) {

            var shopName = [];
            if ($('#shopIDList1')[0] != null) {
                $.each($('#shopIDList1').select2('data'), function (i, v) {
                    shopName.push(v.FullName);
                });
            } else {
                $.each($('#shopIDList').find("option:selected"), function (i, v) {
                    shopName.push($(v).text());
                });
            }
            $('#shopName').val(shopName.join(','));

            var mallName = [];
            if ($('#mallIDList1')[0] != null) {
                $.each($('#mallIDList1').select2('data'), function (i, v) {
                    mallName.push(v.FullName);
                });
            } else {
                if ($('#mallIDList').find("option:selected").length == 0) {
                    $('#mallIDList option:first').attr("selected", true);
                }
                $.each($('#mallIDList').find("option:selected"), function (i, v) {
                    mallName.push($(v).text());
                });
            }
            $('#mallName').val(mallName.join(','));

            var roleName = [];
            $.each($('#roleIDList input[name="RoleIDList"]:checked'), function (i, v) {
                roleName.push($(v).attr('data-name'));
            });
            $('#roleName').val(roleName.join(','));

            var formJson = form.serializeObject();
            if (formJson.RoleIDList != null && formJson.RoleIDList != '') {
                formJson.RoleIDList = formJson.RoleIDList.split(',');
            }
            if (formJson.ShopIDList != null && formJson.ShopIDList != '') {
                formJson.ShopIDList = formJson.ShopIDList.split(',');
            }
            if (formJson.MallIDList != null && formJson.MallIDList != '') {
                formJson.MallIDList = formJson.MallIDList.split(',');
            }
            if ($("#Name").val().replace(/\s/g, "") == "")
            {
                alert("用户名不能为空！");
                return;
            }
            var regu2 = /^(?![^a-z]+$)(?![^A-Z]+$)(?!\D+$).{6,}$/;
            if ($("#password").val().length!=16 &&!regu2.test($("#password").val()))
            {
                alert("密码必须包含数字和大小写字母！");
                return;
            }
            //支付方式
            formJson.PayType = $("#PayType option:selected").val();
            formJson.Name = $("#Name").val().replace(/\s/g, "");
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
                url: "/Account/PostEdit",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        $('#modal_tip_body').html(res.success ? "保存成功！" : res.err);
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            console.log("刷新");
                            if(res.success)
                            {
                                window.location.href = '/Account/List';
                            }
                        }, 2000);
                        if (res.isDeclare == 1)
                        {
                            //$('#Name').attr("disabled", "disabled");
                        } else {
                            $('#Name').attr("disabled", "disabled");
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html('保存失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        }
        return false;
    }
    }
    //商场选择
    var selMallIDListChanged = function () {
        if ($("#isInnerUser").val() == "0")//非内部用户
        {
            var selMallIDList = $('#mallIDList1').val() == null ? $('#mallIDList').val() : $('#mallIDList1').val();
            if (selMallIDList == null) {
                $("#roleIDList").html("");
            } else {

                $("#s2id_shopIDList1 .select2-search-choice").remove();
                $("#shopIDList1").val("");

                var pageContent = $('#divroleList');
                App.blockUI(pageContent, false);

                //获取选择的商场IDList
                var rqData = {
                    selmid: selMallIDList
                }
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/Account/LoddingRole",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res != null && res != "") {
                            $("#roleIDList").html(res);
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        App.showTips('操作失败，请重试！');
                    }
                });
            }
        }
    }

    var validateInit=function(type)
    {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        console.log(type);
        if(type=="3")
        {
            form.validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-inline', // default input error message class
                focusInvalid: false, // do not focus the last invalid input
                ignore: "",
                rules: {
                    Name: {
                        required: true
                    },
                    Password: {
                        required: true,
                        minlength: 6,
                        maxlength: 16,
                        comparePassword: true
                    },
                    Password1: {
                        equalTo: "#password",
                        required: true,
                        minlength: 6,
                        maxlength: 16,
                        comparePassword: true
                    },
                    Mobile: {
                        required: true,
                        //minlength: 11,
                        //maxlength: 11,
                        //mobile: true
                    },
                    IdentityType: {
                        required: true
                    },
                    RoleIDList: {
                        required: true
                    },
                    Email: {
                        //required: true,
                        email: true
                    }
                },

                messages: {
                    Name: {
                        required: "请填写账号"
                    },
                    Password: {
                        required: "请填写新密码",
                        minlength: "密码长度不得小于6位",
                        maxlength: "密码长度不得大于16位",
                        comparePassword: "密码必须包含数字和大小写字母"
                    },
                    Password1: {
                        required: "请填写确认密码",
                        equalTo: "两次输入的新密码不同",
                        minlength: "密码长度不得小于6位",
                        maxlength: "密码长度不得大于16位",
                        comparePassword: "密码必须包含数字和大小写字母"
                    },
                    Mobile: {
                        required: "请填写手机号码",
                        //minlength: "手机号长度不得小于11位",
                        //maxlength: "手机号长度不得大于11位",
                        //mobile: "请填写正确的手机号码"
                    },
                    IdentityType: {
                        required: "请选择用户类型"
                    },
                    RoleIDList: {
                        required: "请选择功能权限"
                    },
                    Email: {
                        //required: "请填写手邮箱",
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

            //验证输入的密码规则
            jQuery.validator.addMethod("comparePassword", function (value, element) {
                //必须包含有数字和字母
                var regu2 = /^(?![^a-z]+$)(?![^A-Z]+$)(?!\D+$).{6,}$/;
                if (regu2.test(value)) {
                    return true;
                } else { return false; }
            }, "密码必须包含数字和大小写字母(字符A-Z, a-z, 0-9)");

            //手机号规则
            $.validator.addMethod('mobile', function (value, element) {
                var length = value.length;
                return this.optional(element) || (length == 11 && /(^[0-9]{11}$)/.test(value));
            }, '请输入格式正确的手机号码');
        } else {
            form.validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-inline', // default input error message class
                focusInvalid: false, // do not focus the last invalid input
                ignore: "",
                rules: {
                    Name: {
                        required: true
                    },
                    Password: {
                        required: true,
                        minlength: 6,
                        maxlength: 16,
                        comparePassword: true
                    },
                    Password1: {
                        equalTo: "#password",
                        required: true,
                        minlength: 6,
                        maxlength:16,
                        comparePassword: true
                    },
                    Mobile: {
                        required: true,
                        minlength: 11,
                        maxlength: 11,
                        mobile: true
                    },
                    IdentityType: {
                        required: true
                    },
                    RoleIDList: {
                        required: true
                    },
                    Email: {
                        required: true,
                        email: true
                    }
                },

                messages: {
                    Name: {
                        required: "请填写账号"
                    },
                    Password: {
                        required: "请填写新密码",
                        minlength: "密码长度不得小于6位",
                        maxlength: "密码长度不得大于16位",
                        comparePassword: "密码必须包含数字和大小写字母"
                    },
                    Password1: {
                        required: "请填写确认密码",
                        equalTo: "两次输入的新密码不同",
                        minlength: "密码长度不得小于6位",
                        maxlength: "密码长度不得大于16位",
                        comparePassword: "密码必须包含数字和大小写字母"
                    },
                    Mobile: {
                        required: "请填写手机号码",
                        minlength: "手机号长度不得小于11位",
                        maxlength: "手机号长度不得大于11位",
                        mobile: "请填写正确的手机号码"
                    },
                    IdentityType: {
                        required: "请选择用户类型"
                    },
                    RoleIDList: {
                        required: "请选择功能权限"
                    },
                    Email: {
                        required: "请填写手邮箱",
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

            //验证输入的密码规则
            jQuery.validator.addMethod("comparePassword", function (value, element) {
                //必须包含有数字和字母
                var regu2 = /^(?![^a-z]+$)(?![^A-Z]+$)(?!\D+$).{6,}$/;
                if (regu2.test(value)) {
                    return true;
                } else { return false; }
            }, "密码必须包含数字和字母(字符A-Z, a-z, 0-9)");

            //手机号规则
            $.validator.addMethod('mobile', function (value, element) {
                var length = value.length;
                return this.optional(element) || (length == 11 && /(^[0-9]{11}$)/.test(value));
            }, '请输入格式正确的手机号码');
        }
       

        
    }    

    var spanShow2Hide = function (type) {
        if (type == "3")
        {
            $("#spPhone").hide();
            $("#spEmail").hide();
        } else {
            $("#spPhone").show();
            $("#spEmail").show();
        }
    }

    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true
                },
                Password: {
                    required: true,
                    minlength: 6,
                    maxlength: 16,
                    comparePassword: true
                },
                Password1: {
                    equalTo: "#password",
                    required: true,
                    minlength: 6,
                    maxlength: 16,
                    comparePassword: true
                },
                Mobile: {
                    //required: true,
                    //minlength: 11,
                    //maxlength: 11,
                    mobile: true
                },
                IdentityType: {
                    required: true
                },
                RoleIDList: {
                    required: true
                },
                Email: {
                    //required: true,
                    email: true
                }
            },

            messages: {
                Name: {
                    required: "请填写账号"
                },
                Password: {
                    required: "请填写新密码",
                    minlength: "密码长度不得小于6位",
                    maxlength: "密码长度不得大于16位",
                    comparePassword: "密码必须包含数字和大小写字母"
                },
                Password1: {
                    required: "请填写确认密码",
                    equalTo: "两次输入的新密码不同",
                    minlength: "密码长度不得小于6位",
                    maxlength: "密码长度不得大于16位",
                    comparePassword: "密码必须包含数字和大小写字母"
                },
                Mobile: {
                    //required: "请填写手机号码",
                    //minlength: "手机号长度不得小于11位",
                    //maxlength: "手机号长度不得大于11位",
                    mobile: "请填写正确的手机号码"
                },
                IdentityType: {
                    required: "请选择用户类型"
                },
                RoleIDList: {
                    required: "请选择功能权限"
                },
                Email: {
                    //required: "请填写手邮箱",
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

        //验证输入的密码规则
        jQuery.validator.addMethod("comparePassword", function (value, element) {
            //必须包含有数字和字母
            var regu2 = /^(?![^a-zA-Z]+$)(?!\D+$).{6,}$/;
            if (regu2.test(value)) {
                return true;
            } else { return false; }
        }, "密码必须包含数字和字母(字符A-Z, a-z, 0-9)");

        //手机号规则
        $.validator.addMethod('mobile', function (value, element) {
            var length = value.length;
            return this.optional(element) || (length == 11 && /(^[0-9]{11}$)/.test(value));
        }, '请输入格式正确的手机号码');

        //保存卡户信息
        $('#btnSave').click(function () {
            postData();
        });

        $('#identityType').change(function () {
            //validateInit($(this).val());
            spanShow2Hide($(this).val());
            //alert($(this).val());
            switch ($(this).val()) {
                case "1":
                case "7"://供应商
                    $('#mallIDList').closest('.col-md-6').hide()
                    $('#mallIDList1').closest('.col-md-6').hide()
                    $('#shopIDList').closest('.col-md-6').hide()
                    $('#shopIDList1').closest('.col-md-6').hide()
                    if ($("#mallIDList").length > 0)
                        $("#mallIDList").rules("remove", "required");
                    if ($("#mallIDList1").length > 0)
                        $("#mallIDList1").rules("remove", "required");

                    if ($("#shopIDList").length > 0)
                        $("#shopIDList").rules("remove", "required");
                    if ($("#shopIDList1").length > 0)
                        $("#shopIDList1").rules("remove", "required");
                    break;
                case "6"://运营
                case "2"://单商场
                case "4"://集团商场
                    $('#mallIDList').closest('.col-md-6').show()
                    $('#mallIDList1').closest('.col-md-6').show()
                    $('#shopIDList').closest('.col-md-6').hide()
                    $('#shopIDList1').closest('.col-md-6').hide()
                    if ($("#mallIDList").length > 0)
                        $("#mallIDList").rules("add", { required: true, messages: { required: "请选择商场权限" } });
                    if ($("#mallIDList1").length > 0)
                        $("#mallIDList1").rules("add", { required: true, messages: { required: "请选择商场权限" } });
                    if ($("#shopIDList").length > 0)
                        $("#shopIDList").rules("remove", "required");
                    if ($("#shopIDList1").length > 0)
                        $("#shopIDList1").rules("remove", "required");
                    break;
                case "3"://单商家
                case "5"://连锁商家
                    $('#mallIDList').closest('.col-md-6').show()
                    $('#mallIDList1').closest('.col-md-6').show()
                    $('#shopIDList').closest('.col-md-6').show()
                    $('#shopIDList1').closest('.col-md-6').show()
                    if ($("#shopIDList").length > 0)
                        $("#shopIDList").rules("add", { required: true, messages: { required: "请选择店铺权限" } });
                    if ($("#shopIDList1").length > 0)
                        $("#shopIDList1").rules("add", { required: true, messages: { required: "请选择店铺权限" } });
                    if ($("#mallIDList").length > 0)
                        $("#mallIDList").rules("add", { required: true, messages: { required: "请选择商场权限" } });
                    if ($("#mallIDList1").length > 0)
                        $("#mallIDList1").rules("add", { required: true, messages: { required: "请选择商场权限" } });
                    break;
                default:
                    $('#mallIDList').closest('.col-md-6').hide()
                    $('#mallIDList1').closest('.col-md-6').hide()
                    $('#shopIDList').closest('.col-md-6').hide()
                    $('#shopIDList1').closest('.col-md-6').hide()
                    if ($("#mallIDList").length > 0)
                        $("#mallIDList").rules("add", { required: true, messages: { required: "请选择商场权限" } });
                    if ($("#mallIDList1").length > 0)
                        $("#mallIDList1").rules("add", { required: true, messages: { required: "请选择商场权限" } });
                    if ($("#shopIDList").length > 0)
                        $("#shopIDList").rules("add", { required: true, messages: { required: "请选择店铺权限" } });
                    if ($("#shopIDList1").length > 0)
                        $("#shopIDList1").rules("add", { required: true, messages: { required: "请选择店铺权限" } });
            }
        });

        $('#identityType').change();


        //ajax商场autocomplete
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
                        if (mall.Logo.substr(0,2)=="mc")
                        {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                        } else {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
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

        //ajax商家autocomplete
        if ($("#shopIDList1")[0] != null) {
            var mallID = $('#mallIDList1').val() == null ? $('#mallIDList').val() : $('#mallIDList1').val();
            //if ($('#mallIDList1').val() != '') {
            //    mallID = $('#mallIDList1').val();//$('#mallIDList option:first').val();
            //}

            $("#shopIDList1").select2({
                placeholder: "请输入商家名称",
                multiple: true,
                minimumInputLength: 1,
                ajax: {
                    type: "POST",
                    url: "/Service/GetShopList",
                    dataType: 'json',
                    data: function (term, page) {
                        return {
                            mallID: $('#mallIDList1').val() == null ? $('#mallIDList').val() : $('#mallIDList1').val(),
                            name: term, // search term
                            limit: 10,
                            city: $('#city').val() ? $('#city').val().join() : ""
                        };
                    },
                    results: function (data, page) { // parse the results into the format expected by Select2.
                        // since we are using custom formatting functions we do not need to alter remote JSON data
                        return {
                            results: data.shops
                        };
                    }
                },
                initSelection: function (element, callback) {
                    var data = [];
                    var vals = element.val().split(",");
                    var texts = $('#shopName').val().split(",");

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
                formatResult: function (shop) {
                    //var folder = "mc";
                    var markup = "<table class='movie-result'><tr>";

                    if (shop.Logo !== "" && shop.Logo !== null && shop.Logo !== undefined) {
                        if (shop.Logo.substr(0,2)=="mc"){
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
                        } else {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
                        }
                    } else {
                        markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                    }

                    markup += "<td valign='top'><h5 style='margin-left:5px;'>" + shop.FullName + "</h5>";
                    markup += "</td></tr></table>"
                    return markup;
                }, // omitted for brevity, see the source of this page
                formatSelection: function (shop) {
                    return shop.FullName;
                }, // omitted for brevity, see the source of this page
                dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
                escapeMarkup: function (m) {
                    return m;
                } // we do not want to escape markup since we are displaying html in results
            });
        };
    }

    return {
        init: function () {
            handleForm();
            window.selMallIDListChanged = selMallIDListChanged;
        }
    };
}();