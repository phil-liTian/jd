var CardInfo = {
    backPage: function () {
        if ($IsFromApp) {
            appNative.backPage();
        }
        else if (window.IsWXminiprogramEnv && wx.miniProgram) {
            window.wx.miniProgram.navigateBack({
                delta: 1
            })
        }
        else {
            if (document.referrer == '' && history.length == 1) {
                window.location.href = $HomeUrl;
                return;
            }
            history.go(-1);
        }
    },
    init: function () {
        var _this = this;
        var type = util.getQueryString('deposit');

        _this.getDepositConfig();

        history.pushState(null, null, document.URL);
        window.addEventListener('popstate', function () {

            if ($('#editDiv').is(":hidden")) {
                //history.go(-1);
                _this.backPage();
            } else {
                $('.isback').show();
                //history.pushState(null, null, document.URL);
            }

        });
        $('.cancel').on('click', function () {
            $('.isback').hide();
            history.pushState(null, null, document.URL);
        });
        $('.confirm').on('click', function () {
            //window.location.href = $SiteDomain + $mid + "/Deposit/MyDeposit";
            _this.backPage();
        });
        $('#showAgreement').on('click', function () {
            $('.useExplain').show();
        });
        $(".delbtn").on('click', function () {
            $(this).parents(".popup").hide();
        });

        $('#closeeye').on('click', function () {
            if ($(this).hasClass('closeeye')) {
                $(this).attr('class', 'eye');
            } else {
                $(this).attr('class', 'closeeye');
            }
            let pwdtype = $("#CardPwd").attr('type')
            if (pwdtype === "password") {
                $("#CardPwd").attr("type", "text");
            } else {
                $("#CardPwd").attr("type", "password");
            }

        });


        if (type == "open") {
            $('#showDiv').hide();
            $('#editDiv').show();
            $('.opencardpwd').show();
            window.document.title = "开通储值卡";
        } else {
            $('#showDiv').show();
            $('#editDiv').hide();
            $('.opencardpwd').hide();
            window.document.title = "修改信息";
        }

        //是否有子女
        $(".child_N").picker({
            cols: [
                {
                    textAlign: 'center',
                    values: ['有', '否']
                }
            ],
            onClose: function () {
                if ($(".child_N").val() == "有") {
                    var cInfo = doT.template($('#childInfo').html());
                    $("#addChild").before(cInfo(""));
                    _this.inputPickInit();
                } else {
                    if ($('.childItem').length > 0) {
                        $('.childItem').remove();
                    }
                }
            }
        });
        //有效证件
        $("#CertificateType").picker({
            cols: [
                {
                    textAlign: 'center',
                    values: ['身份证']
                }
            ]
        });
        _this.inputPickInit();
        _this.getRegionList();

        $("#editCardInfo").on('click', function () {
            $('#showDiv').hide();
            $('#editDiv').show();
        });
        $("#addChild").on('click', function () {
            if ($('.childItem').length >= 3) {
                lib.showError("最多添加三位孩子");
                return;
            }
            var cInfo = doT.template($('#childInfo').html());
            $(this).before(cInfo(""));
            $(".child_N").val('有');
            _this.inputPickInit();
        });
        $(document).delegate('.delChild', 'click', function () {
            $(this).parents('.childItem').remove();
            if ($('.childItem').length <= 0) {
                $(".child_N").val('否');
            }
        });
        $(document).delegate('#openbtn', 'click', function () {
            let redirectUrl = util.getQueryString('redirectUrl');
            if (util.isNullOrEmpty(redirectUrl)) {
                var url = $SiteDomain + $mid + "/Deposit/MyDeposit";
                app.gotoPage(url);
                return
            }
            app.gotoPage(decodeURIComponent(redirectUrl));
        });
        $(document).delegate('#openbtnfail', 'click', function () {
            $('#openfail').hide();
        });

        $('#checkbox1').on('click', function () {
            if ($(this).is(':checked')) {
                $(this).attr('checked', true)
            }
            else {
                $(this).attr('checked', false)
            }
        })
        $('.saveAndOpen').on('click', function () {
            $form = $("#formInfo");
            var formData = $form.serializeObject();

            var children = [];
            $('.childItem').each(function () {
                var child = {};
                $(this).children().find('input').each(function () {
                    var chileval = $(this).val();
                    if ($(this).hasClass("CName")) {
                        if (util.isNullOrEmpty(chileval)) {
                            lib.showError("请输入宝宝姓名");
                            return false;
                        }
                        child.CName = chileval;
                    } else if ($(this).hasClass("CGender")) {
                        if (chileval == "男") {
                            child.CGender = 1;
                        } else if (chileval == "女") {
                            child.CGender = 2;
                        } else {
                            child.CGender = 0;
                        }

                    } else if ($(this).hasClass("CBirthday")) {
                        child.CBirthday = chileval;
                    } else if ($(this).hasClass("CSchool")) {
                        child.CSchool = chileval;
                    }
                })
                if (jQuery.isEmptyObject(child)) {
                    return false;
                }
                children.push(child);
            })
            var msg = _this.formValid(formData);
            formData.HadChild = children.length;
            formData.Children = children;
            if (formData.Gender == "男") {
                formData.Gender = 1;
            } else if (formData.Gender == "女") {
                formData.Gender = 2;
            } else {
                formData.Gender = 0;
            }
            if (msg.length == 0) {
                _this.submitCardInfo(formData);
                return true;
            } else {
                lib.showError(msg);
                return false;
            }

        });
    },
    formValid: function (formdata) {
        var type = util.getQueryString('deposit');
        if (type == "open") {
            if (formdata.CardPwd.length == 0 || formdata.CardPwd.length < 6) {
                return "请输入6位数字";
            }
            if ($("#checkbox1").is(':checked')) {
            }
            else {
                return "请阅读并同意开卡协议";
            }
        }
        var card = $('#IdentificationNumber').val();
        //身份证号码为15位或者18位，15位时全为数字，18位前17位为数字，最后一位是校验位，可能为数字或字符X

        if (!util.isNullOrEmpty(card)) {
            var reg = /(^\d{15}$)|(^\d{17}(\d|X|x)$)/;
            if (reg.test(card) === false) {
                return "请输入正确的证件号码";
            }
        }

        if (formdata.Name.length == 0) {
            return "请输入姓名";
        }
        if (formdata.Gender.length == 0) {
            return "请选择性别";
        }
        if (formdata.Birthday.length == 0) {
            return "请选择出生年月";
        }
        if (formdata.Mobile.length == 0) {
            return "请输入手机号";
        }
        if (util.isNullOrEmpty(formdata.HadChild)) {
            return "请选择是否有宝宝";
        }
        var msg = "";
        if ($('.childItem').length > 0) {

            $('.childItem').each(function () {
                var cname = $(this).children().find('.CName').val();
                if (util.isNullOrEmpty(cname)) {
                    msg = "请输入宝宝姓名";
                    return false;
                }
            });
        }

        return msg;
    },
    submitCardInfo: function (pData) {
        var _this = this;
        var postData = {
            MallID: $mid,
            CardInfo: JSON.stringify(pData),
            CardNo: $('#CardNo').val(),
            BusinessSourceID: 20000,
            BusinessSourceData: "定制存储卡"
        }
        var type = util.getQueryString('deposit');
        if (type == "open") {
            $('#loadingtext').text("正在为您开通储值卡");
            $('#octext').text("恭喜您，储值卡开通成功");
            $('#oftext').text("抱歉，储值卡开通失败");

        } else {
            $('#loadingtext').text("正在为您修改会员信息");
            $('#octext').text("信息修改成功");
            $('#oftext').text("信息修改失败");
        }
        invokeAPI($SiteDomain_Custom_API + 'Deposit/SubmitCardInfo', postData, {
            successCallback: function (res) {
                //$('#depositLoading').hide();
                $('#opensuccess').show();
            }, errorCallback: function (err) {
                //$('#depositLoading').hide();
                $('#openfail').show();
                lib.showError(err.e);
            },
            showLoadingFun: function () {
                lib.hideLoading();
                $('#depositLoading').show();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
                $('#depositLoading').hide();
            }
        }, 1);
    },

    getRegionList: function () {
        var _this = this;
        var postData = {
            MallID: $mid,
        }
        invokeAPI($sp_api_home + 'Region/GetListV2', postData, {
            successCallback: function (res) {
                if (res.d) {
                    cityFn(res.d)
                    _this.cityInit();
                }
            }, errorCallback: function (err) {
            }
        });
    },
    getDepositConfig: function () {
        var _this = this;
        var postData = {
            MallID: $mid
        }
        invokeAPI($SiteDomain_Custom_API + 'Deposit/GetDepositConfig', postData, {
            successCallback: function (res) {
                if (res) {
                    $('#description').html(res.d.Agreement);
                }

            }, errorCallback: function () {

            }
        });
    },
    //省市区 12
    cityInit: function () {
        $('#City').cityPicker({
            title: "选择省市区",
            onChange: function (picker, values, displayValues) {
            },
            onClose: function () {
                $("#CityCodes").val($("#City").data("codes"));
            }
        });
    },
    //日期控件list判断是否可编辑
    inputPickInit: function () {
        $('.calendar_N').each(function () {
            $(this).mobiscroll().date({
                mode: 'mixed',
                display: 'bottom',
                lang: 'zh',
                'dateFormat': "yy-mm-dd",
                defaultValue: new Date(1985, 0, 1),
                maxDate: new Date()
            });
        });

        //性别
        $(".gender_N").picker({
            cols: [
                {
                    textAlign: 'center',
                    values: ['男', '女']
                }
            ]
        });

    },

















}
