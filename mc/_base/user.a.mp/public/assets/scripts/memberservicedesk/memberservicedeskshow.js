var Show = function () {
    //var formopencard = $('#formOpenCard');
    var form = $('#formInfo');
    var _MallID = $("#MallID").val();
    var visibleTagHeight = 0;
    var visibleUserInfoHeight = 0;
    var visibledipOpRightHeight = 0;

    var searchType = 1;
    var firstTableType = 1;
    var secondTableType = 1;


    //用户会员查询
    var memberSearch = function () {
        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&type=" + $("#MemberSearchType").val().trim();
        rqData += "&key=" + encodeURIComponent(encodeURIComponent($("#MemberSearchKey").val().trim()));


        // 局部刷新时，移除所有的弹窗，否则会出现重复弹窗
        $('.custommodal').remove();
        $(".modal-backdrop").remove();
        $("body").removeClass("modal-open");

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/MemberServiceDesk/MemberSearchResultView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    var data = res.Data;
                    if (data && typeof data === 'object') {
                        var keys = Object.keys(data);
                        for (var i = 0; i < keys.length; i++) {
                            var key = keys[i];
                            var newKey = key.charAt(0).toLowerCase() + key.slice(1);
                            if (newKey !== key) {
                                data[newKey] = data[key];
                                delete data[key];
                            }

                        }
                        if (data?.user?.Avatar) {
                            // 老项目逻辑：完整http(s)地址直接使用，否则按60x60 FillUp生成缩放图
                            var avatar = data.user.Avatar;
                            if (avatar.indexOf('http://') > -1 || avatar.indexOf('https://') > -1) {
                                data.user.Avatar = avatar;
                            } else {
                                data.user.Avatar = MpTools.getPhotoByUrl(avatar, 60, 60, 2);
                            }
                        }
                        data.isHasOp = window.checkPermission && window.checkPermission(['MemberServiceDeskOp'])
                        data.mallID = $('#MallID').val()
                        data.groupID = App.getQueryStringByName('groupID')
                        data.siteDomain_CardVoucherMP = App.SiteDomain_CardVoucherMP
                        data.siteDomain_GiftMP = App.SiteDomain_GiftMP
                        data.siteDomain_MallMp = App.SiteDomain_MallMp
                        data.currentDateTime = mpGlobalUtils.formatDateTime(new Date()).split(' ')[0]
                        data.defaultAvatar = App.ImgBaseURL + App.DefaultSrc;
                    }

                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: data || {},
                    });
                    if (window.App && typeof App.initAjax === 'function') {
                        App.initAjax();
                    }
                    bindBaseInfo();
                    swithFirstTable(1);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;

    }

    //平台ID查询
    var platFormSearch = function () {
        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&type=" + $("#PlatFormSearchType").val().trim();
        rqData += "&key=" + encodeURIComponent(encodeURIComponent($("#PlatFormSearchKey").val().trim()));

        // var pageContent = $('#list').closest('.portlet');
        // App.blockUI(pageContent, false);

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/MemberServiceDesk/PlatFormSearchResultView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {

                    var data = res.Data;
                    if (data && typeof data === 'object') {
                        var keys = Object.keys(data);
                        for (var i = 0; i < keys.length; i++) {
                            var key = keys[i];
                            var newKey = key.charAt(0).toLowerCase() + key.slice(1);
                            if (newKey !== key) {
                                data[newKey] = data[key];
                                delete data[key];
                            }

                        }
                        data.mallID = $('#MallID').val()
                        data.groupID = App.getQueryStringByName('groupID')
                    }
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'platformsearchresultview-template',
                        data
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;

    }

    //注销日志查询
    var logOffSearchSearch = function () {
        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&type=" + $("#LogOffSearchType").val().trim();
        rqData += "&key=" + encodeURIComponent(encodeURIComponent($("#LogOffSearchKey").val().trim()));

        // var pageContent = $('#list').closest('.portlet');
        // App.blockUI(pageContent, false);

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/MemberServiceDesk/LogOffSearchResultView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'd-template',
                        data: res.Data
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;

    }

    var lastClickTime = 0;
    //切换一级table[基础信息、会员卡信息、积分信息]
    var swithFirstTable = function (type) {

        /*// 如果时间差小于1秒，则阻止默认行为
        if (new Date().getTime() - lastClickTime < 1000) {
            alert("请勿连续点击");
            return;
        }
        // 更新上一次点击时间戳
        lastClickTime = new Date().getTime();*/

        firstTableType = type;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&userId=" + $("#UserID").val();
        rqData += "&type=" + type;

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/MemberServiceDesk/FirstTableView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    var mockData = res.Data
                    var templateId = ''
                    if(type == 1){
                        templateId = 'b-base-template'
                    }else if(type == 2){
                        templateId = 'b-card-template'
                    }else if(type == 3){
                        templateId = 'b-bonus-template'
                    }

                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: templateId,
                        data: mockData
                    });

                    // $('#divList').html(res);
                    swithSecondTable(1);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    //切换二级table
    var swithSecondTable = function (type) {
        secondTableType = type;
        getSecondList(1);
    };

    //获取二级table的分页列表
    var getSecondList = function (pageIndex) {
        var pageContent = $('#secondDivList');
        App.blockUI(pageContent, false);
        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&userId=" + $("#UserID").val();
        rqData += "&firstTableType=" + firstTableType;
        rqData += "&secondTableType=" + secondTableType;
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/MemberServiceDesk/SecondTableView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                bh_pageIndex = 2;
                if (res != null && res != "") {
                    // $('#secondDivList').html(res);
                    var templateId = ''
                    if(firstTableType == 1){
                        if(secondTableType == 1){
                            templateId = 'b-base-mobile-template'
                        }else if (secondTableType == 2){
                            templateId = 'b-base-fre-template'
                        }else if (secondTableType == 3){
                            templateId = 'b-base-fre-template'
                        }else if (secondTableType == 4){
                           templateId = 'b-base-sns-template'
                        }else if (secondTableType == 5){
                            templateId = 'b-base-info-template'
                        }
                    }else if(firstTableType == 2){
                       templateId = 'b-card-list-template'
                    }else if(firstTableType == 3){
                        if(secondTableType == 1){
                            templateId = 'b-bonus-bhlist-template'
                        }else if (secondTableType == 2){
                            templateId = 'b-bonus-bhclear-template'
                        }else if (secondTableType == 3){
                            templateId = 'b-bonus-cslist-template'
                        }else if (secondTableType == 4){
                            templateId = 'b-bonus-zssk-template'
                        }
                    }

                    var mockData = res.Data
                    mockData.CardLevelDict = cardLevelDict
                    mockData.ConsBonusOriginDict = ConsBonusOriginDict
                    mockData.BonusVerifyStatusDict = BonusVerifyStatusDict

                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'secondDivList',
                        templateId: templateId,
                        data: mockData
                    });

                    if (firstTableType == 3 && secondTableType == 4) {
                        bindZsskHuidou();
                    }
                } else {
                    $('#secondDivList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    //用户修改记录的明细
    var selUserInfoChangeHistory = function (id) {

        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&userid=" + $('#UserID').val();
        rqData += "&historyid=" + id;

        var pageContent = $('#secondDivList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/Member/UserInfoChangeHistoryDetail",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divUserInfoChangeDetail").modal('show');
                if (res != null && res != "") {
                    // $('#UserInfoChangeHistList').html(res);
                    var mockData = {
                        list: res.Data.List,
                        pageIndex: res.Data.PageIndex,
                        pageSize: res.Data.PageSize,
                        totalCount: res.Data.TotalCount
                    }
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'UserInfoChangeHistList',
                        templateId: 'c-template',
                        data: mockData
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //执行注销用户弹窗操作
    var logoffUserShow = function (id) {
        $('#divLogOffUserDiv').modal('show');
        $("#btnLogOffUser").unbind().bind("click",
            (function () {
                var postData = {
                    id: id,
                    mallid: $("#MallID").val(),
                    remark: escape($("#LogOffUserRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/api/user/Member/DoLoginOffUser",
                    success: function (res) {
                        if (res != null && res != "") {
                            if (res.success) {
                                App.showTips(res.success ? "注销用户成功！" : res.Message, 1500, function () {
                                    $("#divLogOffUserDiv").modal("hide");
                                    memberSearch();
                                });
                            } else {
                                App.showTips(res.Message);
                            }
                        }
                    },
                    error: function (res) {
                        App.showTips('修改失败，请重试!');
                    }
                });
            }));
    };

    //执行用户启用操作
    var changeUserEnabledStatus = function (id) {
        $('#divUserEnabled').modal('show');
        $("#btnUserEnabled").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    mallID: $("#MallID").val(),
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/user/Member/ChangeEnabledStatus_User",
                    success: function (res) {
                        App.showTips(res.success ? "恢复成功！" : res.Message);
                        if (!res.success) {
                            setTimeout(function () {
                                memberSearch();
                            },
                                3000);
                        } else {
                            memberSearch();
                        }
                        $('#divUserEnabled').modal("hide");

                    },
                    error: function (res) {
                        App.showTips('恢复失败，请重试!');
                    }
                });
            }));

        $("#btnUserEnabledAll").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/user/Member/ChangeEnabledStatus_All?mallId=" + $("#MallID").val(),
                    success: function (res) {
                        App.showTips(res.success ? "恢复成功！" : res.Message);
                        if (!res.success) {
                            setTimeout(function () {
                                memberSearch();
                            },
                                3000);
                        } else {
                            memberSearch();
                        }
                        $('#btnUserEnabledAll').modal("hide");

                    },
                    error: function (res) {
                        App.showTips('恢复失败，请重试!');
                    }
                });
            }));
    };

    //执行用户禁用操作
    var changeUserDisabledStatus = function (id) {
        $('#divUserEnabled').modal('show');
        $("#btnUserEnabled").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    mallID: $("#MallID").val(),
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/user/Member/ChangeDisabledStatus_User",
                    success: function (res) {
                        App.showTips(res.success ? "冻结成功！" : res.Message);
                        memberSearch();
                        $('#divUserEnabled').modal("hide");
                    },
                    error: function (res) {
                        App.showTips('冻结失败，请重试!');
                    }
                });
            }));
        $("#btnUserEnabledAll").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/user/Member/ChangeDisabledStatus_All?mallId=" + $("#MallID").val(),
                    success: function (res) {
                        App.showTips(res.success ? "冻结成功！" : res.Message);
                        memberSearch();
                        $('#btnUserEnabledAll').modal("hide");
                    },
                    error: function (res) {
                        App.showTips('冻结失败，请重试!');
                    }
                });
            }));
    };

    //执行修改手机号弹窗操作
    var changeUserMobileShow = function (id) {
        $('#divChangeMobile').modal('show');
        //region 输入验证
        var formChangeMobile = $('#formChangeMobile');
        var error = $('.alert-danger', formChangeMobile);
        var success = $('.alert-success', formChangeMobile);
        formChangeMobile.validate({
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
        //endregion 输入验证

        $("#btnCode").unbind().bind("click",
            (function () {
                $('#VCode').rules("remove");
                $('#VCode').closest('.form-group ').removeClass("has-error");

                var mobileCode = $("#MobileCode").val();
                var mobileValue = $("#NewMobile").val().trim();
                if (mobileCode != undefined && mobileCode != "86") {
                    mobileValue = mobileCode + "-" + $("#NewMobile").val().trim();
                }

                if (formChangeMobile.validate().form()) {
                    $("#btnCode").attr("disabled", true);
                    var data = {
                        MallID: $("#MallID").val(),
                        UserID: $("#UserID").val(),
                        NewMobile: mobileValue
                    }
                    $.ajax({
                        type: "POST",
                        data: data,
                        url: "/api/user/Member/PostSendCode",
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
            }));
        $("#btnChangeMobile").unbind().bind("click",
            (function () {
                $('#VCode').rules("add", { required: true, messages: { required: "请输入验证码" } });
                if (formChangeMobile.validate().form()) {
                    var mobileCode = $("#MobileCode").val();
                    var mobileValue = $("#NewMobile").val().trim();
                    if (mobileCode != undefined && mobileCode != "86") {
                        mobileValue = mobileCode + "-" + $("#NewMobile").val().trim();
                    }

                    var data = {
                        MallID: $("#MallID").val(),
                        UserID: $("#UserID").val(),
                        NewMobile: mobileValue,
                        VCode: $("#VCode").val()
                    }
                    $.ajax({
                        type: "POST",
                        data: data,
                        url: "/api/user/Member/PostChangeMobile",
                        success: function (res) {
                            if (res.success) {
                                App.showTips(res.success ? "保存成功！" : res.Message, 1500, function () {
                                    //如果是用户会员查询-手机号，则更新下手机号
                                    if ($("#MemberSearchType").val().trim() == 1) {
                                        $("#MemberSearchKey").val(mobileValue);
                                    }
                                    memberSearch();

                                    $('#divChangeMobile').modal("hide");

                                });
                            } else {
                                App.showTips(res.Message);
                            }


                        },
                        error: function (res) {
                            App.showTips("操作失败，请重试！");
                        }
                    });
                }
            }));
    };

    //执行注销会员弹窗操作
    var logoffMallCardShow = function (id) {
        $('#divLoginOffMallCardTips').modal('show');
        $("#btnLoginOffMallCard").unbind().bind("click",
            (function () {
                var postData = {
                    id: id,
                    mallid: $("#MallID").val(),
                    remarks: escape($("#LogOffMemberRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/api/user/MemberBatch/DoLoginOffMallCard",
                    success: function (res) {
                        if (res != null && res != "") {
                            if (res.success) {
                                App.showTips(res.success ? "注销会员成功！" : res.Message, 1500, function () {
                                    memberSearch();
                                    $("#divLoginOffMallCardTips").modal("hide");
                                });
                            } else {
                                App.showTips(res.Message);
                            }
                        }
                    },
                    error: function (res) {
                        App.showTips('修改失败，请重试!');
                    }
                });
            }));
    };

    //执行会员启用操作
    var changeMemberEnabledStatus = function (id) {
        $('#divMemberEnabled').modal('show');
        $("#btnMemberEnabled").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    mallID: $("#MallID").val(),
                    remark: escape($("#UpdateMemberStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/user/Member/ChangeEnabledStatus_Member",
                    success: function (res) {
                        App.showTips(res.success ? "恢复成功！" : res.Message);
                        if (!res.success) {
                            setTimeout(function () {
                                memberSearch();
                            },
                                3000);
                        } else {
                            memberSearch();
                        }
                        $('#divMemberEnabled').modal('hide');

                    },
                    error: function (res) {
                        App.showTips('恢复失败，请重试!');
                        //$('#divMemberEnabled').remove();
                    }
                });
            }));
    };

    //执行会员禁用操作
    var changeMemberDisabledStatus = function (id) {
        $('#divMemberEnabled').modal('show');
        $("#btnMemberEnabled").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    mallID: $("#MallID").val(),
                    remark: escape($("#UpdateMemberStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/user/Member/ChangeDisabledStatus_Member",
                    success: function (res) {
                        App.showTips(res.success ? "冻结成功！" : res.Message);
                        memberSearch();
                        $('#divMemberEnabled').modal('hide');
                    },
                    error: function (res) {
                        App.showTips('冻结失败，请重试!');
                    }
                });
            }));
    };

    //执行调整会员等级操作
    var changeMemberCardLevel = function (id) {
        $('#divShowLevel').modal('show');
        $("#btnPostChangeLevel").unbind().bind("click",
            (function () {
                var gRemark = $("#gRemark").val();
                if ($("#isGradeComment").val() == 1) {
                    gRemark = $("#selRemark").val();
                }
                var postData = {
                    id: id,
                    mallid: $("#MallID").val(),
                    cardtypeid: $("#r_cardTypeID").val(),
                    cardtype: $("#r_cardTypeID").find("option:selected").text(),
                    remark: escape(gRemark)
                };

                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/api/user/Member/ChangeCardType",
                    success: function (res) {
                        if (res != null && res != "") {
                            if (res.success) {
                                App.showTips(res.success ? "会员等级修改成功！" : res.Message, 1500, function () {
                                    memberSearch();
                                    $("#divShowLevel").modal('hide');
                                });

                            } else {
                                App.showTips(res.Message);
                            }
                        }
                    },
                    error: function (res) {
                        App.showTips('修改失败，请重试!');
                    }
                });
            }));
    };

    //执行修改积分弹窗操作
    var changeBonusShow = function (id) {
        $('#divChangeBonus').modal('show');
        $(".ChangeBonus_form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-right',
            language: 'cn',
        });

        Inputmask("hh:mm:ss").mask($("#ChangeBonus_BonusTime_HH"));

        jQuery.validator.addMethod("IsIntGtZero", function (value, element) {
            value = parseInt(value);
            return this.optional(element) || value > 0;
        }, "请输入合法数字");

        var form_changeBonus = $('#formChangeBonus');
        var error = $('.alert-danger', form_changeBonus);
        var success = $('.alert-success', form_changeBonus);

        form_changeBonus.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                ChangeBonus_CardNo: {
                    required: true,
                },
                ChangeBonus_BonusTime_HH: {
                    required: true
                },
                ChangeBonus_txtBonus: {
                    required: true,
                    digits: true,
                    IsIntGtZero: true
                },
            },

            messages: {
                ChangeBonus_BonusTime_HH: {
                    required: "请输入积分时间"
                },
                ChangeBonus_txtBonus: {
                    required: "请输入积分",
                    digits: "请输入合法数字",
                    IsIntGtZero: "请输入合法数字"
                },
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

        $("#btnChangeBonus").unbind().bind("click",
            (function () {
                if (form_changeBonus.validate().form()) {
                    var checkedRadio = $("input[type='radio'][name='ChangeBonus_bonusRadio']:checked").val();
                    if (checkedRadio == "-") {
                        $("#ChangeBonus_Bonus").val(-$("#ChangeBonus_txtBonus").val());
                    } else {
                        $("#ChangeBonus_Bonus").val($("#ChangeBonus_txtBonus").val());
                    }

                    var bonus = $("#ChangeBonus_Bonus").val();
                    if (bonus != "") {
                        $('#btnChangeBonus').attr("disabled", "disabled");
                        //var form_changeBonus = $('#formChangeBonus');
                        var formData = form_changeBonus.serializeObject();
                        var btime = formData.ChangeBonus_BonusTime + " " + formData.ChangeBonus_BonusTime_HH;
                        delete formData.ChangeBonus_BonusTime_HH;

                        formData.BonusTime = btime;
                        formData.Bonus = bonus;
                        formData.CreatorID = $("#ChangeBonus_CreatorID").val();
                        formData.Desc = $("#ChangeBonus_Desc").val();
                        formData.KfDesc = $("#ChangeBonus_KfDesc").val();
                        formData.CardNo = $("#ChangeBonus_CardNo").val();
                        formData.MallID = $("#MallID").val();
                        formData.UserID = $("#UserID").val();


                        $.ajax({
                            type: "POST",
                            data: "postData=" + encodeURIComponent(JSON.stringify(formData)),
                            url: "/api/user/Bonus/DoUserBonusAdd?mallID=" + $("#MallID").val(),
                            success: function (res) {
                                if (res != null && res != "") {
                                    if (res.success == true) {
                                        $('#divChangeBonus').modal('hide');
                                        App.showTips("操作成功！", 1500, function () {
                                            memberSearch();
                                        });

                                    } else {
                                        App.showTips(res.Message, 2500);
                                        $('#btnChangeBonus').removeAttr("disabled");
                                    }
                                }
                            },
                            error: function (res) {
                                App.showTips("操作失败，请重试!", 2500);
                                $('#btnChangeBonus').removeAttr("disabled");
                            }
                        });
                    }
                    else {
                        App.showTips("增减积分为空，无法继续操作!", 2500);
                    }
                }
                else {
                    //App.showTips("", 2500);
                }
            }));
    };

    //标签最多显示两行控制
    function adjustTags() {

        visibleTagHeight = 0;
        var maxLine = 2;
        var line = 1;
        // 计算可见标签的总高度
        var labels = $("#tagList").find('label');
        if (labels.length > 0) {
            visibleTagHeight = labels.eq(0).outerHeight(true);
            var firstLablePositionTop = labels.eq(0).position().top;
            for (var i = 1; i < labels.length; i++) {
                if (labels[i]) {
                    var currentLablePositionTop = labels.eq(i).position().top;
                    if (currentLablePositionTop != firstLablePositionTop) {
                        if (line < 2) {
                            visibleTagHeight += labels.eq(i).outerHeight(true);
                        }
                        line = line + 1;
                        firstLablePositionTop = currentLablePositionTop;
                    }
                }
            }
        }

        if (line > maxLine) {
            $("#btnTagExpand").css("display", "block");// 显示展开
            $("#tagList").css('overflow', 'hidden');
            $("#labelTagMore").css("display", "block");
        } else {
            $("#btnTagExpand").css("display", "none");
            $("#tagList").css('overflow', 'visible'); // 不显示展开
            $("#labelTagMore").css("display", "none");
        }
        // 设置标签列表的高度，以显示前两行标签
        $("#tagList").css('height', visibleTagHeight + 'px');
    };

    //用户资料最多显示3行
    function adjustUserInfo() {
        visibleUserInfoHeight = 0;
        var maxLine = 3;

        // 计算可见的总高度
        var rows = $("#userInfoList").find('.row');;
        for (var i = 0; i < maxLine; i++) {
            if (rows[i]) {
                visibleUserInfoHeight += rows.eq(i).outerHeight(true);
            }
        }

        if (rows.length > maxLine) {
            $("#btnUserInfoExpand").css("display", "block");// 显示展开
            $("#userInfoList").css('overflow', 'hidden');
            $("#labelUserInfoMore").css("display", "block");
        } else {
            $("#btnUserInfoExpand").css("display", "none");// 不显示展开
            $("#userInfoList").css('overflow', 'visible');
            $("#labelUserInfoMore").css("display", "none");
        }
        // 设置
        $("#userInfoList").css('height', visibleUserInfoHeight + 'px');
    };

    //自定义调整最多展示1行，但是需要考虑默认的一行
    function adjustdipOpRight() {
        visibledipOpRightHeight = $("#dipOpLeft").outerHeight();
        var maxLine = 2;

        // 计算可见的总高度
        // 计算可见标签的总高度
        var actions = $("#dipOpRight").find('.actions');
        var firstActionPositionTop = actions.eq(0).position().top;
        var line = 1;
        for (var i = 1; i < actions.length; i++) {
            if (actions[i]) {
                var currentActionPositionTop = actions.eq(i).position().top;
                if (currentActionPositionTop != firstActionPositionTop) {
                    line = line + 1;
                }
            }
        }

        if (actions.length > 8) {
            $("#dipOpRightExpand").css("display", "block");// 显示展开
            $("#dipOpRight").css('overflow', 'hidden');
        } else {
            $("#dipOpRightExpand").css("display", "none");// 不显示展开
            $("#dipOpRight").css('overflow', 'visible');
        }
        // 设置
        $("#dipOpRight").css('height', visibledipOpRightHeight + 'px');
    };

    //积分历史列表
    var offsetTops = 1050;
    var bh_pageIndex = 2;
    var searchBonusData = function (reload) {
        event.preventDefault(); // 防止默认行为
        bh_pageIndex = bh_pageIndex || 2;
        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&uid=" + $("#UserID").val();
        rqData += "&pageIndex=" + bh_pageIndex;
        rqData += "&pageSize=" + 10;

        var pageContent = $('#secondDivList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/Member/GetBonusHistoryListByUser",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    var bonusStr = "";
                    var list = res.Data?.BonusHistoryList || [];
                    for (var i = 0; i < list.length; i++) {
                        var item = list[i];
                        bonusStr += "<tr class='tableTheadTbodyTr'><td>" + item.MallName + "</td><td>" + item.BonusTime + "</td><td>" + item.BonusType + "</td><td>" + item.Desc + "</td><td>" + item.Bonus + "</td></tr>";
                    }

                    if (bonusStr != "") {
                        $("#secondDivList tbody tr").addClass("tableTheadTbodyTr");

                        $("#secondDivList tbody").append(bonusStr);
                    }

                    if (list.length < 10) {
                        $("#secondDivList tfoot tr td").text("已加载全部数据....");
                    }

                    $("#secondDivList tbody").animate({ scrollTop: offsetTops }, 0);

                    bh_pageIndex += 1;
                    offsetTops += 700;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var zsskHuiDouListSearch = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&userid=" + $('#UID').val();
        rqData += "&startTime=" + $('#zsskTimeStart').val();
        rqData += "&endTime=" + $('#zsskTimeEnd').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=zsskHuiDouListSearch";

        //var pageContent = $('#bonusTable').closest('.portlet');
        var pageContent = $('#ZsskHuiDouList');
        App.blockUI(pageContent, false);

        // MpService 中缺少此接口，暂时保留 $.ajax 调用
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/Bonus/ZsskHuiDouListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    // $('#ZsskHuiDouList').html(res);
                    var mockData = {
                        list: res.Data.Data
                    }
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'ZsskHuiDouList',
                        templateId: 'zssk-huidou-list-template',
                        data: mockData
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    /**
     * 主入口函数：绑定页面基础信息相关的事件和初始化逻辑
     * 重构思路：将原本臃肿的函数按职责拆分为多个子函数，主函数仅作为流程调度入口，逻辑更清晰
     */
    function bindBaseInfo() {
        // 初始化各区域布局调整（保留原始调用）
        adjustTags();
        adjustUserInfo();
        adjustdipOpRight();

        // 绑定各区域的展开/收起功能
        bindExpandCollapseHandlers();

        // 绑定用户相关的操作按钮事件
        bindUserActionHandlers();

        // 绑定会员相关的操作按钮事件
        bindMemberActionHandlers();
    }

    // ==========================================
    // 区域一：展开/收起功能
    // ==========================================

    /**
     * 绑定所有展开/收起按钮的事件
     * 重构思路：原始代码中三处展开/收起逻辑高度重复，提取配置后统一处理，符合DRY原则
     */
    function bindExpandCollapseHandlers() {
        // 标签区域：包含"更多"提示标签
        bindToggleSection({
            buttonSelector: '#btnTagExpand',
            targetSelector: '#tagList',
            moreLabelSelector: '#labelTagMore',
            visibleHeight: visibleTagHeight
        });

        // 用户信息区域：包含"更多"提示标签
        bindToggleSection({
            buttonSelector: '#btnUserInfoExpand',
            targetSelector: '#userInfoList',
            moreLabelSelector: '#labelUserInfoMore',
            visibleHeight: visibleUserInfoHeight
        });

        // 权限区域：无"更多"提示标签，配置项可省略
        bindToggleSection({
            buttonSelector: '#dipOpRightExpand',
            targetSelector: '#dipOpRight',
            visibleHeight: visibledipOpRightHeight
        });
    }

    /**
     * 通用展开/收起绑定函数
     * @param {Object} config 配置对象
     * @param {string} config.buttonSelector 按钮选择器
     * @param {string} config.targetSelector 目标容器选择器
     * @param {string} [config.moreLabelSelector] "更多"提示标签选择器（可选）
     * @param {number} config.visibleHeight 收起状态下的固定高度
     * 
     * 重构思路：将状态判断、样式切换、文本更新逻辑内聚到一个通用函数中，
     * 避免三份几乎相同的代码维护风险，后续修改交互逻辑只需调整一处
     */
    function bindToggleSection(config) {
        var $button = $(config.buttonSelector);
        var $target = $(config.targetSelector);
        var $moreLabel = config.moreLabelSelector ? $(config.moreLabelSelector) : null;
        var visibleHeight = config.visibleHeight;

        $button.click(function (event) {
            event.preventDefault();

            // 判断当前状态：按钮文本为"展开"表示当前处于收起状态，需要展开
            var isExpanding = $button.html() === '展开';

            // 切换目标容器高度：展开时清除高度限制，收起时恢复限定高度
            $target.css('height', isExpanding ? '' : visibleHeight + 'px');

            // 同步切换按钮文本
            $button.html(isExpanding ? '收起' : '展开');

            // 如果存在"更多"提示标签，同步控制其显示/隐藏
            if ($moreLabel) {
                $moreLabel.css('display', isExpanding ? 'none' : 'block');
            }
        });
    }

    // ==========================================
    // 区域二：用户相关操作
    // ==========================================

    /**
     * 绑定用户操作按钮事件
     * 重构思路：将匿名回调函数替换为具名函数，便于调试和复用，代码语义更明确
     */
    function bindUserActionHandlers() {
        // 注销用户
        $('#logoffUserBtn').click(handleLogoffUser);

        // 冻结/解冻用户
        $('#changeUserStatusBtn').click(handleChangeUserStatus);

        // 修改手机号
        $('#changeMobileBtn').click(handleChangeMobile);
    }

    /**
     * 处理注销用户逻辑
     * 重构思路：独立为单一职责函数，仅处理用户注销流程，与其他操作解耦
     */
    function handleLogoffUser(event) {
        event.preventDefault();

        var userId = $('#UserID').val();

        // 校验用户ID有效性，无效时阻断操作
        if (userId == 0) {
            alert('当前用户无信息');
            return;
        }

        // 调用已有函数显示注销确认（保留原始调用）
        logoffUserShow(userId);
    }

    /**
     * 处理用户状态变更（冻结/解冻）
     * 重构思路：将状态判断逻辑封装，明确区分启用/禁用两种分支
     */
    function handleChangeUserStatus(event) {
        event.preventDefault();

        var userId = $('#UserID').val();
        var status = $('#UserStatus').val();

        // 根据状态值调用对应的处理函数（保留原始业务逻辑）
        if (status == 1) {
            changeUserDisabledStatus(userId);
        } else {
            changeUserEnabledStatus(userId);
        }
    }

    /**
     * 处理修改手机号
     * 重构思路：虽然逻辑简单，但独立为函数可保持事件绑定层与业务逻辑层的一致性
     */
    function handleChangeMobile(event) {
        event.preventDefault();
        changeUserMobileShow();
    }

    // ==========================================
    // 区域三：会员相关操作
    // ==========================================

    /**
     * 绑定会员操作按钮事件
     * 重构思路：将会员相关操作聚合管理，与用户信息操作分离，降低代码耦合度
     */
    function bindMemberActionHandlers() {
        // 注销会员
        $('#logOffMallCardBtn').click(handleLogOffMallCard);

        // 冻结/解冻会员
        $('#changeMemberStatusBtn').click(handleChangeMemberStatus);

        // 调整会员等级（修正原始注释错误）
        $('#changeLevelBtn').click(handleChangeMemberLevel);

        // 调整积分
        $('#changeBonusBtn').click(handleChangeBonus);
    }

    /**
     * 验证会员ID是否有效
     * @returns {string|null} 有效的会员ID或null
     * 
     * 重构思路：原始代码中四处重复校验" MallCardID == 0 "并弹出相同提示，
     * 提取为公共函数消除冗余，确保提示文案和时长统一，降低维护成本
     */
    function validateMallCardId() {
        var cardId = $('#MallCardID').val();

        if (cardId == 0) {
            App.showTips('当前用户无会员信息', 3000);
            return null;
        }

        return cardId;
    }

    /**
     * 处理注销会员
     */
    function handleLogOffMallCard(event) {
        event.preventDefault();

        var cardId = validateMallCardId();
        if (cardId === null) {
            return;
        }

        logoffMallCardShow(cardId);
    }

    /**
     * 处理会员状态变更（冻结/解冻）
     */
    function handleChangeMemberStatus(event) {
        event.preventDefault();

        var cardId = validateMallCardId();
        if (cardId === null) {
            return;
        }

        var status = $('#MemberStatus').val();

        if (status == 1) {
            changeMemberDisabledStatus(cardId);
        } else {
            changeMemberEnabledStatus(cardId);
        }
    }

    /**
     * 处理会员等级调整
     */
    function handleChangeMemberLevel(event) {
        event.preventDefault();

        var cardId = validateMallCardId();
        if (cardId === null) {
            return;
        }

        changeMemberCardLevel(cardId);
    }

    /**
     * 处理积分调整
     */
    function handleChangeBonus(event) {
        event.preventDefault();

        var cardId = validateMallCardId();
        if (cardId === null) {
            return;
        }

        // 原始逻辑中 changeBonusShow 无需传入ID，保持调用方式不变
        changeBonusShow();
    }

    function handleShow() {
        //清除
        $("#doClear").click(function () {
            $("#MemberSearchKey").val("");
            $("#PlatFormSearchKey").val("");
            $("#LogOffSearchKey").val("");

            //清除内容
            //$("#formShowResult").hide();//.remove();
            $('#list').html("");
        });

        //用户会员查询
        $('#MemberSearchBtn').click(function () {
            memberSearch();
        });

        //平台ID查询
        $('#PlatFormSearchBtn').click(function () {
            platFormSearch();
        });

        //注销日志查询
        $('#LogOffSearchBtn').click(function () {
            logOffSearchSearch();
        });

        //如果手机号有值，则默认触发一次会员查询
        if ($("#MemberSearchKey").val() != undefined && $("#MemberSearchKey").val() != "") {
            memberSearch();
        }
    };

    function bindZsskHuidou() {
        $('.date-picker').datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            language: 'cn',
        }).on("change", function (ev) {
            if ($("#zsskTimeEnd").val() != "" && $("#zsskTimeStart").val() != "") {

                var start = moment($("#zsskTimeStart").val(), 'YYYY-MM-DD');
                var end = moment($("#zsskTimeEnd").val(), 'YYYY-MM-DD');

                if (!start.isValid() || !end.isValid()) {
                    App.showTips('请确保输入的日期格式正确！');
                    return;
                }

                // 只变动年月，日期不变。如果日期不存在，则默认取月底最后一天
                var startTime = moment($("#zsskTimeStart").val()).add(3, "months").valueOf();
                var endTime = moment($("#zsskTimeEnd").val()).valueOf();

                if (endTime > startTime) {
                    App.showTips('开始日期和结束日期之间的时间间隔不得超过3个月！');
                    $("#zsskTimeEnd").val("");
                }
            }
        });

        $('#zsskHuiDouListSearch').click(function () {
            zsskHuiDouListSearch();
        });
    };

    return {
        init: function () {
            handleShow();
            // window.swithFirstTable = swithFirstTable;
            // window.swithSecondTable = swithSecondTable;
            // window.getSecondList = getSecondList;
            // window.selUserInfoChangeHistory = selUserInfoChangeHistory;
            // window.searchBonusData = searchBonusData;
            // window.zsskHuiDouListSearch = zsskHuiDouListSearch;
        },
        swithFirstTable: swithFirstTable,
        swithSecondTable: swithSecondTable,
        getSecondList: getSecondList,
        selUserInfoChangeHistory: selUserInfoChangeHistory,
        zsskHuiDouListSearch: zsskHuiDouListSearch,
        searchBonusData: searchBonusData
    };
}();