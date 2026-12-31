var EditV2 = function () {
    var form = $('#formInfo');
    var modifyPassword = true;
    var userId = $("#selUserId").val();
    if (userId > 0) {
        modifyPassword = $("#modifyPassword").is(":checked");
        $("#passwordRule").hide();
    }
    var checkPasswordKey = ["mall"];
    var successiveStr = [
        "qwe", "wer", "ert", "rty", "tyu", "yui", "uio", "iop",
        "ewq", "rew", "tre", "ytr", "uyt", "iuy", "oui", "poi",
        "asd", "sdf", "dfg", "fgh", "ghj", "hjk", "jkl",
        "dsa", "fds", "gfd", "hgf", "jhg", "kjh", "lkj",
        "zxc", "xcv", "cvb", "vbn", 'bnm',
        "cxz", "vcx", "bvc", "nbv", 'mnb',
        "qaz", "wsx", "edc", "rfv", "tgb", "yhn", "ujm",
        "zaq", "xsw", "cde", "vfr", "bgt", "nhy", "mju",
        "zse", "xdr", "cft", "vgy", "bhu", "nji", "mko",
        "esz", "rdx", "tfc", "ygv", "uhb", "ijn", "okm"
    ]
    var IdentityTypeSel = function () {
        return true;
    }
    var postData = function () {
        if (IdentityTypeSel()) {
            if (form.validate().form()) {
                var dataPermission = DataControl.dataPermission();
                if (dataPermission == false) {
                    return;
                }
                var formJson = getFormData();
                if (!formJson) {
                    return;
                }
                formJson.DataPermission = dataPermission;

                $.ajax({
                    type: "POST",
                    data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
                    url: "/Account/PostEdit",
                    success: function (res) {
                        App.unblockUI($('.portlet-body'));

                        if (res != null && res != "") {
                            if (res.Code == 320) {
                                $('#modal_tip_body').html(res.Message);
                                $('#modal_tip').modal('show');
                                setTimeout(function () {
                                    $('#modal_tip').modal('hide');
                                    console.log("刷新");
                                    location.reload();
                                }, 1000);
                                return;
                            }
                            $('#modal_tip_body').html(res.success ? "保存成功！" : res.err);
                            $('#modal_tip').modal('show');
                            setTimeout(function () {
                                $('#modal_tip').modal('hide');
                                console.log("刷新");
                                if (res.success) {
                                    window.location.href = '/Account/List';
                                }
                            }, 2000);
                            if (res.isDeclare == 1) {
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

    function getFormData() {
        var shopName = [];
        if ($('#s2id_shopIDList1').length > 0 && $('#s2id_shopIDList1')[0] != null) {
            $.each($('#shopIDList1').select2('data'), function (i, v) {
                shopName.push(v.FullName);
            });
        } else if ($("#s2id_shopIDList").length > 0 && $("#s2id_shopIDList")[0] != null) {
            $.each($('#shopIDList').find("option:selected"), function (i, v) {
                shopName.push($(v).text());
            });
        } else {
            $("input[name='ShopIDList']").val("");
            $("input[name='ShopName']").val("");
        }
        if (shopName.length > 0) {
            $('#shopName').val(shopName.join(','));
        }
        var mallName = [];
        if ($('#mallIDList1')[0] != null && $('#mallIDList1').is(":visible")) {
            $.each($('#mallIDList1').select2('data'), function (i, v) {
                mallName.push(v.FullName);
            });
            $('#mallName').val(mallName.join(','));
        } else if ($('#mallIDList').is(":visible")) {
            if ($('#mallIDList').find("option:selected").length == 0) {
                $('#mallIDList option:first').attr("selected", true);
            }
            $.each($('#mallIDList').find("option:selected"), function (i, v) {
                mallName.push($(v).text());
            });
            $('#mallName').val(mallName.join(','));
        }
        var roleselected = $('.roleBox li[class="checked"]');
        if (roleselected.length == 0) {
            alert("请选择角色！");
            return false;
        }
        var roleName = [];
        var roleID = [];
        $.each(roleselected, function (i, v) {
            roleName.push($(v).attr('data-name'));
            roleID.push($(v).attr('value'));
        });

        var formJson = form.serializeObject();
        if (formJson.RoleIDList != null && formJson.RoleIDList != '') {
            formJson.RoleIDList = formJson.RoleIDList.split(',');
        }
        else {
            formJson.RoleIDList = roleID;
        }
        if (formJson.ShopIDList != null && formJson.ShopIDList != '') {
            formJson.ShopIDList = formJson.ShopIDList.split(',');
        }
        if (formJson.MallIDList != null && formJson.MallIDList != '') {
            formJson.MallIDList = formJson.MallIDList.split(',');
        }
        if (formJson.GroupIDList != null && formJson.GroupIDList != '') {
            formJson.GroupIDList = formJson.GroupIDList.split(',');
        }
        if (formJson.SubGroupIDList != null && formJson.SubGroupIDList != '') {
            formJson.SubGroupIDList = formJson.SubGroupIDList.split(',');
        }
        if ($("#Name").val().replace(/\s/g, "") == "") {
            alert("用户名不能为空！");
            return false;
        }
        //var modifyPassword = true;
        //var userId = $("#selUserId").val();
        //if (userId > 0) {
        //    modifyPassword = $("#modifyPassword").is(":checked");
        //}
        //if (modifyPassword) {
        //    var p = $("#password").val();
        //    var p1 = $("#password1").val();
        //    if (p == null || p.length == 0) {
        //        alert("请输入密码！");
        //        return false;
        //    }
        //    if (p != p1) {
        //        alert("确认密码必须与密码相同！");
        //        return false;
        //    }
        //    if (!regexPassword(p)) {
        //        alert("密码必须是同时包含大写字母、小写字母、数字和特殊符号等四种字符的组合！");
        //        return false;
        //    }
        //    if (!successivePassword(p)) {
        //        alert("密码中不能包含12345、qwert等带有明显规律的字符串！");
        //        return false;
        //    }
        //}

        //支付方式
        formJson.PayType = $("#PayType option:selected").val();
        formJson.Name = $("#Name").val().replace(/\s/g, "");
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);
        if (formJson.Password != $("#oldPwd").val()) {
            formJson.Password1 = formJson.Password = CryptoJS.secret(formJson.Password).toString();
        }
        return formJson;
    }

    function getMallID() {
        if ($('#mallIDList').is(":visible")) {
            return $('#mallIDList').val()
        }
        if ($('#mallIDList1').is(":visible")) {
            return $('#mallIDList1').val()
        }
        if ($('#seller_DivModal').is(":visible")) {
            return $('#mallIDList2').val().split(',');
        }
        return null;
    }

    function getpasswordKeyWord() {
        $.ajax({
            type: "POST",
            url: "/Account/GetPasswordKey",
            success: function (res) {
                if (res && res.m == 1) {
                    checkPasswordKey = res.d
                }
            },
            error: function (res) {

            }
        });
    }

    //选择商场加载角色
    var selMallIDListChanged = function (clearshop) {
        if ($("#isInnerUser").val() == "0")//非内部用户
        {
            var selMallIDList = getMallID();
            if (clearshop) {
                $("#s2id_shopIDList1 .select2-search-choice").remove();
                $("#shopIDList1").val("");
            }
            var pageContent = $('#divroleList');
            App.blockUI(pageContent, false);

            //获取选择的商场IDList
            var rqData = {
                id: $("#selUserId").val(),
                copyUserID: $("#copyUserID").val(),
                selmid: selMallIDList,
                selUserType: $("#identityType").val()
            }
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Account/LoddingRole",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        $("#roleIDList").html(res);
                        $('[data-toggle="tooltip"]').tooltip();
                        $(".roleBox ul li").click(function () {
                            if ($(this).hasClass("checked")) {
                                $(this).removeClass("checked")
                            } else {
                                $(this).addClass("checked")
                            }
                        })
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    //控件选择商场
    var showMallSeller = function () {
        var selGroup = $("#groupIDList").select2("data");
        if (!selGroup) {
            alert("请先选择集团");
            return false;
        }
        var pageContent = $('#seller_DivModal');
        App.blockUI(pageContent, false);
        var groupId = selGroup.id;
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Widget/MallSelecter/",
            data: {
                groupId: groupId
            },
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(pageContent);

                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    };

    var clearSelMall = function () {
        $(".has-Business-Select-Num").html(0);
        $("#mallIDList2").val("");
        $("#mallName2").val("");
        selMallIDListChanged();
    };

    var changeIdentityType = function (identityType) {
        // mallIDList   非内部用户 + 选择的用户类型为非集团用户    加载
        // mallIDList2  非内部用户 + 选择的用户类型为集团用户     加载
        //mallIDList1   内部用户   加载
        //初始化两个商场的空间名  防止重名
        $('#mallIDList2').attr("name", "");
        $('#mallIDList').attr("name", "MallIDList");

        switch (identityType) {
            case "1":
            case "7":  //内部,供应商用户 隐藏所有选择器
                $('#mallIDList').closest('.col-md-6').hide();
                $('#mallIDList1').closest('.col-md-6').hide();
                $('#mallIDList2').closest('.col-md-6').hide()
                $('#shopIDList').closest('.col-md-6').hide();
                $('#shopIDList1').closest('.col-md-6').hide();
                if ($("#mallIDList").length > 0)
                    $("#mallIDList").rules("remove", "required");
                if ($("#mallIDList1").length > 0)
                    $("#mallIDList1").rules("remove", "required");
                if ($("#mallIDList2").length > 0) {
                    $("#mallIDList2").rules("remove", "required");
                }

                if ($("#shopIDList").length > 0)
                    $("#shopIDList").rules("remove", "required");
                if ($("#shopIDList1").length > 0)
                    $("#shopIDList1").rules("remove", "required");

                $('#groupIDList').closest('.col-md-6').hide();
                if ($("#groupIDList").length > 0)
                    $("#groupIDList").rules("remove", "required");
                break;
            case "8"://集团商场 显示集团子集团 商场2选择器 
                //选择集团用户  对两个商场控件分别重命名
                $('#mallIDList2').attr("name", "MallIDList");
                $('#mallIDList').attr("name", "");

                $('#mallIDList').closest('.col-md-6').hide();
                if ($("#mallIDList").length > 0)
                    $("#mallIDList").rules("remove", "required");
                $('#shopIDList').closest('.col-md-6').hide();
                $('#shopIDList1').closest('.col-md-6').hide();
                if ($("#shopIDList").length > 0)
                    $("#shopIDList").rules("remove", "required");
                if ($("#shopIDList1").length > 0)
                    $("#shopIDList1").rules("remove", "required");

                if ($("#mallIDList2").length > 0) {
                    $('#mallIDList2').closest('.col-md-6').show();
                    $("#mallIDList2").rules("add", { required: true, messages: { required: "请选择商场" } });
                }
                $('#groupIDList').closest('.col-md-6').show();
                if ($("#groupIDList").length > 0)
                    $("#groupIDList").rules("add", { required: true, messages: { required: "请选择集团权限" } });
                break;
            case "6"://运营
            case "2"://单商场
            case "4"://多商场   显示商场选择器
                $('#mallIDList').closest('.col-md-6').show();
                if ($("#mallIDList").length > 0)
                    $("#mallIDList").rules("add", { required: true, messages: { required: "请选择商场权限" } });
                if (identityType == "2") {
                    //单商场用户单选
                    $("#mallIDList").attr("multiple", false);
                    $("#mallIDList").select2()
                } else {
                    //多商场/运营用户多选
                    $("#mallIDList").attr("multiple", true);
                    $("#mallIDList").select2()
                }
                $('#mallIDList1').closest('.col-md-6').show();
                if ($("#mallIDList1").length > 0)
                    $("#mallIDList1").rules("add", { required: true, messages: { required: "请选择商场权限" } });

                if ($("#mallIDList2").length > 0) {
                    $('#mallIDList2').closest('.col-md-6').hide();
                    $("#mallIDList2").rules("remove", "required");
                }
                $('#shopIDList').closest('.col-md-6').hide();
                $('#shopIDList1').closest('.col-md-6').hide();
                if ($("#shopIDList").length > 0)
                    $("#shopIDList").rules("remove", "required");
                if ($("#shopIDList1").length > 0)
                    $("#shopIDList1").rules("remove", "required");

                $('#groupIDList').closest('.col-md-6').hide();
                if ($("#groupIDList").length > 0)
                    $("#groupIDList").rules("remove", "required");
                break;
            case "3"://单商家
            case "5"://连锁商家  显示商场1，店铺选择器
                $('#mallIDList').closest('.col-md-6').show();
                $('#mallIDList1').closest('.col-md-6').show();
                $('#shopIDList').closest('.col-md-6').show();
                $('#shopIDList1').closest('.col-md-6').show();
                if ($("#shopIDList").length > 0)
                    $("#shopIDList").rules("add", { required: true, messages: { required: "请选择店铺权限" } });
                if ($("#shopIDList1").length > 0)
                    $("#shopIDList1").rules("add", { required: true, messages: { required: "请选择店铺权限" } });
                if ($("#mallIDList").length > 0)
                    $("#mallIDList").rules("add", { required: true, messages: { required: "请选择商场权限" } });
                if ($("#mallIDList1").length > 0)
                    $("#mallIDList1").rules("add", { required: true, messages: { required: "请选择商场权限" } });

                if ($("#groupIDList").length > 0) {
                    $('#groupIDList').closest('.col-md-6').hide();
                    $("#groupIDList").rules("remove", "required");
                }
                if ($("#mallIDList2").length > 0) {
                    $('#mallIDList2').closest('.col-md-6').hide();
                    $("#mallIDList2").rules("remove", "required");
                }
                break;
            default: //隐藏所有，保留required属性
                $('#mallIDList').closest('.col-md-6').hide()
                $('#mallIDList1').closest('.col-md-6').hide()
                $('#mallIDList2').closest('.col-md-6').hide()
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

                $('#groupIDList').closest('.col-md-6').hide();
                if ($("#groupIDList").length > 0)
                    $("#groupIDList").rules("remove", "required");
                $('#mallIDList2').closest('.col-md-6').hide();
                if ($("#mallIDList2").length > 0) {
                    $("#mallIDList2").rules("remove", "required");
                }
        }
        //clearSelMall();
        //selMallIDListChanged();
    }

    // #region  数据权限控制
    /**
     * 隐藏显示数据内容控制组件
     * */
    var showDataControl = function () {
        var ischeck = $("#IsDataControl").is(":checked");
        if (ischeck) {
            $("div [name='divDataControl']").closest('.row').show();
        } else {
            $("div [name='divDataControl']").closest('.row').hide();
        }
    }
    $("#IsDataControl").change(function () {
        showDataControl();
    });
    $("#modifyPassword").change(function () {
        var modify = $("#modifyPassword").is(":checked");
        if (modify) {
            $("#passwordRow").show();
            modifyPassword = true;
            $("#password").rules("add", passwordRule);
            $("#password").val("");
            $("#password1").rules("add", passwordRule);
            $("#password1").val("");
            $("#btn_randomPwd").show();
            $("#passwordRule").show();
        } else {
            $("#passwordRow").hide();
            modifyPassword = false;
            $("#password").rules("remove");
            $("#password").val("");
            $("#password1").rules("remove");
            $("#password1").val("");
            $("#btn_randomPwd").hide();
            $("#passwordRule").hide();
        }

    });
    var passwordRule = {
        required: true,
        minlength: 8,
        maxlength: 32,
        spacePassword: true,
        regexPassword: true,
        successivePassword: true,
        namePassword: true,
        keyPassword: true,
        repeatPassword: true
    }
    /**
     * 隐藏显示隐私字段控制组件
     * */
    var showSensitiveFieldControl = function () {
        var ischeck = $("#IsSensitiveFieldControl").is(":checked");
        if (ischeck) {
            $("div [name='divSensitiveFieldControl']").closest('.row').show();
        } else {
            $("div [name='divSensitiveFieldControl']").closest('.row').hide();
        }
    }
    $("#IsSensitiveFieldControl").change(function (e) {
        showSensitiveFieldControl();
    });
    // #endregion

    $("#btn_randomPwd").click(function () {

        var password = complexPsw(10, 10);
        $("#password").val(password);
        $("#password1").val(password);
        copyValue(password);
        $('#randomPwdModal').modal('show');
        window.setTimeout(function () { $('#randomPwdModal').modal("hide"); }, 1000);
    });

    var copyValue = function (value) {
        const inputDom = document.createElement('input');
        inputDom.setAttribute('value', value);
        document.body.appendChild(inputDom);
        inputDom.select();
        document.execCommand('copy');
        document.body.removeChild(inputDom);
    };

    var complexPsw = function (min, max) {
        // 可以生成随机密码的相关数组
        var num = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9']
        var english = ['a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z']
        var ENGLISH = ['A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z']
        var special = ['-', '_', '#', "!", "@", "$", "%", "&", "*", "(", ")"]
        var config = num.concat(english).concat(ENGLISH).concat(special)

        // 先放入一个必须存在的
        var arr = []
        arr.push(getOne(num))
        arr.push(getOne(english))
        arr.push(getOne(ENGLISH))
        arr.push(getOne(special))

        // 获取需要生成的长度
        var len = min + Math.floor(Math.random() * (max - min + 1))

        for (var i = 4; i < len; i++) {
            // 从数组里面抽出一个
            arr.push(config[Math.floor(Math.random() * config.length)])
        }

        // 乱序
        var newArr = []
        for (var j = 0; j < len; j++) {
            newArr.push(arr.splice(Math.random() * arr.length, 1)[0])
        }

        // 随机从数组中抽出一个数值
        function getOne(arr) {
            return arr[Math.floor(Math.random() * arr.length)]
        }

        return newArr.join('')
    }

    $("#input_clear").click(function () {
        if ($("#password").attr("type") == "password") {
            $("#password").attr("type", "text");
            $("#input_clear").removeClass('glyphicon-eye-close').addClass('glyphicon-eye-open');
        } else {
            $("#password").attr("type", "password");
            $("#input_clear").removeClass('glyphicon-eye-open').addClass('glyphicon-eye-close');
        }
    });
    $("#input_clear1").click(function () {
        if ($("#password1").attr("type") == "password") {
            $("#password1").attr("type", "text");
            $("#input_clear1").removeClass('glyphicon-eye-close').addClass('glyphicon-eye-open');
        } else {
            $("#password1").attr("type", "password");
            $("#input_clear1").removeClass('glyphicon-eye-open').addClass('glyphicon-eye-close');
        }
    });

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
                    required: modifyPassword,
                    minlength: 8,
                    maxlength: 32,
                    spacePassword: modifyPassword,
                    regexPassword: modifyPassword,
                    successivePassword: modifyPassword,
                    namePassword: modifyPassword,
                    keyPassword: modifyPassword,
                    repeatPassword: modifyPassword
                },
                Password1: {
                    equalTo: "#password",
                    required: modifyPassword,
                    minlength: 8,
                    maxlength: 32,
                    spacePassword: modifyPassword,
                    regexPassword: modifyPassword,
                    successivePassword: modifyPassword,
                    namePassword: modifyPassword,
                    keyPassword: modifyPassword,
                    //repeatPassword: modifyPassword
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
                    //required: true,
                    email: true
                }
            },

            messages: {
                Name: {
                    required: "请填写账号"
                },
                Password: {
                    required: "请填写密码",
                    minlength: "密码长度不得小于8位",
                    maxlength: "密码长度不得大于32位",
                    spacePassword: "密码不能包含空格",
                    regexPassword: "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_\-+=<>.?:)等四种字符的组合",
                    successivePassword: "密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串",
                    namePassword: "不能使用您的用户名作为密码的全部或一部分",
                    keyPassword: "密码中不能包含mallcoo、mall等有特殊意义的字符串",
                    repeatPassword: "修改密码不能与之前五次密码重复"
                },
                Password1: {
                    required: "请填写确认密码",
                    equalTo: "两次输入的新密码不同",
                    minlength: "密码长度不得小于8位",
                    maxlength: "密码长度不得大于32位",
                    spacePassword: "密码不能包含空格",
                    regexPassword: "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_\-+=<>.?:)等四种字符的组合",
                    successivePassword: "密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串",
                    namePassword: "不能使用您的用户名作为密码的全部或一部分",
                    keyPassword: "密码中不能包含mallcoo、mall等有特殊意义的字符串",
                    //repeatPassword: "修改密码不能与之前五次密码重复"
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
        //验证输入的密码是否包含空格
        jQuery.validator.addMethod("spacePassword", function (password) {
            if (!modifyPassword) {
                return true;
            }
            if (password.indexOf(' ') < 0) {
                return true;
            }
            return false;
        }, "密码不得包含空格");

        //验证输入的密码规则
        jQuery.validator.addMethod("regexPassword", function (password) {
            if (!modifyPassword) {
                return true;
            }
            ////必须包含有数字和字母
            //var regu2 = /^(?![^a-zA-Z]+$)(?!\D+$).{6,}$/;
            //必须包含有数字、大小写字母、特殊符号
            var regu2 = /^(?=.*[0-9].*)(?=.*[A-Z].*)(?=.*[a-z].*)(?=.*[`~!@#$%^&*()_\-+=<>.?:"{}].*)/
            if (regu2.test(password)) {
                return true;
            } else { return false; }
        }, "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_\-+=<>.?:)等四种字符的组合");

        //验证输入是否连续字符
        jQuery.validator.addMethod("successivePassword", function (password) {
            if (!modifyPassword) {
                return true;
            }
            var arr = password.split('');
            var flag = true;
            var lowerPassword = password.toLowerCase();
            if (successiveStr.length > 0) {
                for (var i = 0; i < successiveStr.length; i++) {
                    if (lowerPassword.indexOf(successiveStr[i]) >= 0) {
                        return false;
                    }
                }
            }

            for (var i = 1; i < arr.length - 1; i++) {
                var firstIndex = arr[i - 1].charCodeAt();
                var secondIndex = arr[i].charCodeAt();
                var thirdIndex = arr[i + 1].charCodeAt();
                if (firstIndex == secondIndex && secondIndex == thirdIndex) {
                    return false;
                }
                if ((thirdIndex - secondIndex == 1) && (secondIndex - firstIndex == 1)) {
                    return false;
                }
            }
            return flag;
        }, "密码中不能包含111、aaa、123、qwe等带有明显规律的字符串");

        //验证输入的密码是否包含用户名
        jQuery.validator.addMethod("namePassword", function (password) {
            if (!modifyPassword) {
                return true;
            }
            password = password.toLowerCase();
            var name = $("#Name").val();
            if (name) {
                name = name.toLowerCase();
            }
            if (name && password.indexOf(name) >= 0) {
                return false;
            }
            else {
                return true;
            }
        }, "不能使用您的用户名作为密码的全部或一部分");

        //验证输入的密码是否包含定义的关键字
        jQuery.validator.addMethod("keyPassword", function (password) {
            if (!modifyPassword) {
                return true;
            }
            password = password.toLowerCase();
            var success = true;
            for (var i = 0; i < checkPasswordKey.length; i++) {
                if (password.indexOf(checkPasswordKey[i]) >= 0) {
                    return false;
                }
            }
            return success;

        }, "密码中不能包含mallcoo、mall等有特殊意义的字符串");

        //验证输入的密码是否重复
        jQuery.validator.addMethod("repeatPassword", function (password) {
            if (!modifyPassword) {
                return true;
            }
            var repeat = false;
            var userId = $("#selUserId").val();
            if (userId <= 0) {
                return true;
            }
            var md5pwd = CryptoJS.secret(password).toString();
            $.ajax({
                type: "POST",
                async: false,
                url: "/Account/CheckPasswordRepeat?uid=" + userId + "&pwd=" + md5pwd,
                success: function (res) {
                    if (res && res.m == 1) {

                        repeat = !res.d;
                    }
                },
                error: function (res) {

                }
            });
            return repeat;
        }, "修改密码不能与之前五次密码重复");

        //手机号规则
        $.validator.addMethod('mobile', function (value, element) {
            var length = value.length;
            return this.optional(element) || (length == 11 && /(^[0-9]{11}$)/.test(value));
        }, '请输入格式正确的手机号码');

        //保存卡户信息
        $('#btnSave').click(function () {
            postData();
        });
        //切换用户类型
        $('#identityType').change(function () {
            changeIdentityType($(this).val())
            clearSelMall();
        });
        //初始化加载用户类型
        changeIdentityType($('#identityType').val());
        selMallIDListChanged();
        //内部用户开设其他用户商场选择器加载所有商场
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
        //选择商场加载商家
        if ($("#shopIDList1")[0] != null) {
            $("#shopIDList1").select2({
                placeholder: "请输入商家名称",
                multiple: true,
                minimumInputLength: 1,
                ajax: {
                    type: "POST",
                    url: "/Service/GetShopList",
                    dataType: 'json',
                    data: function (term, page) {
                        var mallID = getMallID();
                        if (!mallID) {
                            return {
                                mallID: -1,
                                name: term, // search term
                                limit: 10,
                                isMustMalID: true
                            };
                        }
                        return {
                            mallID: mallID,
                            name: term, // search term
                            limit: 10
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
                        if (shop.Logo.substr(0, 2) == "mc") {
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
        $('#btnUnBind').click(function () {

            if (!confirm("确定要解绑该用户的动态口令吗？")) {
                return;
            }
            $.ajax({
                type: "POST",
                data: { userID: $("#selUserId").val() },
                url: "/Account/UnBindSecretKey",
                success: function (res) {
                    if (res) {
                        $('#modal_tip_body').html(res.message);
                        $('#modal_tip').modal('show');
                        if (res.code == 1) {
                            $("#googleAuthSecretKey").html("");
                        }
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                        }, 1000);
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试！');
                }
            });
        });

        //弹窗选择商场
        $("#seller_DivModal").click(function () {
            showMallSeller();
        });

        //切换用户类型
        $('#groupIDList').change(function () {
            clearSelMall();
        });

        //$('#password').onmouseover(function () {
        //    $("#passwordRule").show();
        //});

        showDataControl();
        showSensitiveFieldControl();

    }
    return {
        init: function () {
            handleForm();
            getpasswordKeyWord();
            window.selMallIDListChanged = selMallIDListChanged;
        }
    };
}();