;
var Edit = function () {
    var form = $('#formData');
    var totalInviteRule = 5;

    //新增、编辑
    var postData = function () {
        if (form.validate().form())
        {
            var pageContent = $('form');
            
            var formData = form.serializeObject();
            // 活动时间
            var timeArea = formData.TimeArea.split('~');
            formData.StartTime = timeArea[0];
            formData.EndTime = timeArea[1];
            // 分享
            formData.ShareContent = { Title: formData.ShareContentTitle, Desc: "", Poster: formData.PosterPhoto };
            formData.UserShareContent = { Title: formData.UserShareContentTitle, Desc: "", Poster: formData.SharePhoto };


            var checkFlag = true;
            formData.MallID = Menu.mallID;
            formData.IsRewardBonus = false;
            formData.IsRewardCoupon = false;
            formData.IsRewardGame = false;
            formData.InviteRewardRuleList = [];

            //阶梯奖励 人数不能重复。。。 后面人数要大于前面
            var ruleInvitingCount = 0;
            var inviteRules = $(".InviteRule");
            $.each(inviteRules, function (index, inviteRule) {
                var ruleObj = {};

                $(inviteRule).find('.InvitingCount').removeClass('has-error');
                $(inviteRule).find('.RewardUpperLimit').removeClass('has-error');
                ruleObj.InviteRewardRuleNo = $(inviteRule).find("input[data-name='InviteRewardRuleNo']").val();
                ruleObj.InvitingCount = $(inviteRule).find("input[data-name='InvitingCount']").val();
                if (!Tools.isPositiveNum(ruleObj.InvitingCount) || parseInt(ruleObj.InvitingCount) == 0) {
                    checkFlag = false;
                    $(inviteRule).find('.InvitingCount').addClass('has-error');
                    App.showTips('奖励规则中每成功邀请人数为大于0的正整数!');
                    return false;
                }
                if (parseInt(ruleObj.InvitingCount) <= ruleInvitingCount) {
                    checkFlag = false;
                    $(inviteRule).find('.InvitingCount').addClass('has-error');
                    App.showTips('阶梯奖励规则配置中邀请人数需大于上一规则邀请人数!');
                    return false;
                }
                ruleInvitingCount = parseInt(ruleObj.InvitingCount);

                ruleObj.RewardUpperLimit = $(inviteRule).find("input[data-name='RewardUpperLimit']").val();
                if (!Tools.isPositiveNum(ruleObj.RewardUpperLimit) || parseInt(ruleObj.RewardUpperLimit) == 0) {
                    checkFlag = false;
                    $(inviteRule).find('.RewardUpperLimit').addClass('has-error');
                    App.showTips('邀请奖励上限为大于0的正整数!');
                    return false;
                }
                let ruleIsRewardBonus = $(inviteRule).find("input[data-name='IsRewardBonus']").attr("checked");
                // 是否奖励积分
                ruleObj.IsRewardBonus = ruleIsRewardBonus == "checked";
                if (ruleIsRewardBonus == "checked") {
                    formData.IsRewardBonus = true;
                }
                if (ruleObj.IsRewardBonus) {
                    ruleObj.RewardBonus = $(inviteRule).find("input[data-name='RewardBonus']").val();
                    if (!Tools.isPositiveNum(ruleObj.RewardBonus) || parseInt(ruleObj.RewardBonus) == 0) {
                        checkFlag = false;
                        App.showTips('奖励积分为大于0的正整数!');
                        return false;
                    }
                }

                // 是否奖励券
                let ruleIsRewardCoupon = $(inviteRule).find("input[data-name='IsRewardCoupon']").attr("checked");
                ruleObj.IsRewardCoupon = ruleIsRewardCoupon == "checked";
                if (ruleIsRewardCoupon == "checked") {
                    formData.IsRewardCoupon = true;
                }

                if (ruleObj.IsRewardCoupon) {
                    var coupons = $(inviteRule).find(".tblCoupon table tbody tr");// $("#tblCoupon tbody tr");
                    if (coupons.length == 0) {
                        checkFlag = false;
                        App.showTips('请选择需要投放的券!');
                        return false;
                    }
                    ruleObj.CouponRuleList = [];
                    $.each(coupons, function (index, coupon) {
                        var cobj = {};
                        cobj.RuleID = $.trim($(coupon).find("td:eq(0)").text());
                        cobj.PutID = $.trim($(coupon).find("td:eq(1)").text()) || "0";
                        cobj.Name = $.trim($(coupon).find("td:eq(2)").text());
                        cobj.StoreCount = $.trim($(coupon).find("td:eq(3)").text());
                        cobj.StoreOverCount = $.trim($(coupon).find("td:eq(4)").text());

                        // 投放量
                        var putInCount = $(coupon).find("td:eq(5)").data("srcval") || "0";
                        if (parseInt(putInCount) < 0) {
                            checkFlag = false;
                            App.showTips('券的投放量需大于0!');
                            return false;
                        }

                        cobj.UpdatePutInCount = $(coupon).find("td:eq(5)").data("ucount");
                        cobj.PutInCount = parseInt(putInCount);

                        cobj.RemainCount = $.trim($(coupon).find("td:eq(6)").text());
                        cobj.MallOrShopName = $.trim($(coupon).find("td:eq(7)").text());
                        cobj.IsPwdForVerify = $.trim($(coupon).find("td:eq(8)").text()) == "是" ? true : false;

                        // 投放量
                        var sendCount = $(coupon).find("td:eq(9)").find("input").val() || "0";
                        if (parseInt(sendCount) <= 0) {
                            checkFlag = false;
                            App.showTips('单次发放数量需大于0!');
                            return false;
                        }
                        if (parseInt(sendCount) > 99) {
                            checkFlag = false;
                            App.showTips('单次发放数量需小于100!');
                            return false;
                        }

                        cobj.RewardCount = parseInt(sendCount);
                        ruleObj.CouponRuleList.push(cobj);
                    });
                }
                if (!checkFlag) {
                    return false;
                }
                // 是否奖励抽奖机会
                let ruleIsRewardGame = $(inviteRule).find("input[data-name='IsRewardGame']").attr("checked");
                ruleObj.IsRewardGame = ruleIsRewardGame == "checked";
                if (ruleIsRewardGame == "checked") {
                    formData.IsRewardGame = true;
                }
                if (ruleObj.IsRewardGame) {
                    var games = $(inviteRule).find(".tblGame table tbody tr");// $("#tblGame tbody tr");
                    if (games.length == 0) {
                        App.showTips('请选择需要添加的抽奖活动!');
                        return;
                    }
                    ruleObj.RewardGameList = [];
                    $.each(games, function (index, game) {
                        var gobj = {};
                        gobj.TypeName = $.trim($(game).find("td:eq(0)").text());
                        gobj.ID = $.trim($(game).find("td:eq(1)").text());
                        gobj.Name = $.trim($(game).find("td:eq(2)").text());
                        var date_s = $.trim($(game).find("td:eq(3)").text()).split("~");
                        gobj.EStartTime = date_s[0];
                        gobj.EEndTime = date_s[1];
                        gobj.Status = $.trim($(game).find("td:eq(5)").text()) == "正常" ? 1 : 0;;
                        // 投放量
                        var rewardCount = $(game).find("td:eq(4)").find("input").val() || "0";
                        if (parseInt(rewardCount) <= 0) {
                            checkFlag = false;
                            App.showTips('抽奖机会需大于0!');
                            return false;
                        }
                        gobj.RewardCount = parseInt(rewardCount);
                        ruleObj.RewardGameList.push(gobj);


                    });
                }
                if (!checkFlag) {
                    return false;
                }

                //邀请人奖励不可为空
                if (!ruleObj.IsRewardCoupon && !ruleObj.IsRewardGame && !ruleObj.IsRewardBonus) {
                    checkFlag = false;
                    App.showTips('请邀请奖励添加奖励内容!');
                    return false;
                }

                formData.InviteRewardRuleList.push(ruleObj);

            });

            if (!checkFlag) {
                return false;
            }

            //邀请人奖励不可为空
            if (!formData.IsRewardCoupon && !formData.IsRewardGame && !formData.IsRewardBonus) {
                App.showTips('请选择奖励内容!');
                return false;
            }

            // 被邀请人奖励，可以不配置
            // 被邀请人 积分奖励
            formData.IsRewardBonusFriends = formData.IsRewardBonusFriends == "on";
            if (formData.IsRewardBonusFriends) {
                if (!Tools.isPositiveNum(formData.RewardBonusFriends)) {
                    App.showTips('奖励积分为大于0的正整数!');
                    return;
                }
            }

            // 被邀请人 券奖励
            formData.IsRewardCouponFriends = formData.IsRewardCouponFriends == "on";
            formData.CouponRuleListFriends = [];
            if (formData.IsRewardCouponFriends) {
                var coupons = $("#tblCouponFriends tbody tr");
                if (coupons.length == 0) {
                    App.showTips('请选择被邀请人奖励需要投放的券!');
                    return;
                }
                $.each(coupons, function (index, coupon) {
                    var cobj = {};
                    cobj.RuleID = $.trim($(coupon).find("td:eq(0)").text());
                    cobj.PutID = $.trim($(coupon).find("td:eq(1)").text()) || "0";
                    cobj.Name = $.trim($(coupon).find("td:eq(2)").text());
                    cobj.StoreCount = $.trim($(coupon).find("td:eq(3)").text());
                    cobj.StoreOverCount = $.trim($(coupon).find("td:eq(4)").text());

                    // 投放量
                    var putInCount = $(coupon).find("td:eq(5)").data("srcval") || "0";
                    if (parseInt(putInCount) < 0) {
                        checkFlag = false;
                        App.showTips('被邀请人奖励券的投放量需大于0!');
                        return false;
                    }

                    cobj.UpdatePutInCount = $(coupon).find("td:eq(5)").data("ucount");
                    cobj.PutInCount = parseInt(putInCount);

                    cobj.RemainCount = $.trim($(coupon).find("td:eq(6)").text());
                    cobj.MallOrShopName = $.trim($(coupon).find("td:eq(7)").text());
                    cobj.IsPwdForVerify = $.trim($(coupon).find("td:eq(8)").text()) == "是" ? true : false;

                    // 投放量
                    var sendCount = $(coupon).find("td:eq(9)").find("input").val() || "0";
                    if (parseInt(sendCount) <= 0) {
                        checkFlag = false;
                        App.showTips('被邀请人奖励券单次发放数量需大于0!');
                        return false;
                    }
                    if (parseInt(sendCount) > 99) {
                        checkFlag = false;
                        App.showTips('被邀请人奖励券单次发放数量需小于100!');
                        return false;
                    }
                    cobj.RewardCount = parseInt(sendCount);
                    formData.CouponRuleListFriends.push(cobj);
                });
            }
            if (!checkFlag) {
                return;
            }

            // 被邀请人 游戏奖励
            formData.IsRewardGameFriends = formData.IsRewardGameFriends == "on";
            formData.RewardGameListFriends = [];
            if (formData.IsRewardGameFriends) {
                var games = $("#tblGameFriends tbody tr");
                if (games.length == 0) {
                    App.showTips('请选择被邀请人奖励需要添加的抽奖活动!');
                    return;
                }
                $.each(games, function (index, game) {
                    var gobj = {};
                    gobj.TypeName = $.trim($(game).find("td:eq(0)").text());
                    gobj.ID = $.trim($(game).find("td:eq(1)").text());
                    gobj.Name = $.trim($(game).find("td:eq(2)").text());
                    var date_s = $.trim($(game).find("td:eq(3)").text()).split("~");
                    gobj.EStartTime = date_s[0];
                    gobj.EEndTime = date_s[1];
                    gobj.Status = $.trim($(game).find("td:eq(5)").text()) == "正常" ? 1 : 0;;
                    // 投放量
                    var rewardCount = $(game).find("td:eq(4)").find("input").val() || "0";
                    if (parseInt(rewardCount) <= 0) {
                        checkFlag = false;
                        App.showTips('被邀请人奖励抽奖机会需大于0!');
                        return false;
                    }
                    gobj.RewardCount = parseInt(rewardCount);
                    formData.RewardGameListFriends.push(gobj);
                });
            }
            if (!checkFlag) {
                return;
            }

            formData.InviteDetail = window.filterXSSVal(formData.InviteDetail);
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: formData,
                url: "/InviteActivity/DoInviteEditV2",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/InviteActivity/List?mallID=" + Menu.mallID + "&groupID=6";
                            }
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //处理上传
    var handleUploadify = function () {

        App.uploadifive("LogoUploadify_Photo", "上传", 56, 25, "divQueueForUploadify_Photo", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传2MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750) {
                            window.alert("请上传宽度为750px的图片");
                            return false;
                        }
                        if (ph != 548) {
                            window.alert("请上传高度为548px的图片");
                            return false;
                        }
                        $("#Photo_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });


        App.uploadifive("LogoUploadify_PosterPhoto", "上传", 56, 25, "divQueueForUploadify_PosterPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传2MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 500) {
                            window.alert("请上传宽度为500px的图片");
                            return false;
                        }
                        if (ph != 500) {
                            window.alert("请上传高度为500px的图片");
                            return false;
                        }
                        $("#PosterPhoto_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#PosterPhoto").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });


        App.uploadifive("LogoUploadify_SharePhoto", "上传", 56, 25, "divQueueForUploadify_SharePhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传4MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 500) {
                            window.alert("请上传宽度为500px的图片");
                            return false;
                        }
                        if (ph != 400) {
                            window.alert("请上传高度为500px的图片");
                            return false;
                        }
                        $("#SharePhoto_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#SharePhoto").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });



    }

    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength: 30,
                },
                InviteDetail: {
                    required: true
                },
                TimeArea: {
                    required: true
                },
                ShareContentTitle: {
                    required: true,
                    maxlength:30
                },
                //Photo: {
                //    required: true
                //},
                PosterPhoto: {
                    required:true
                },
                UserShareContentTitle: {
                    required: true,
                    maxlength: 50
                },
                SharePhoto: {
                    required: true
                },
            },

            messages: {
                //Photo: {
                //    required: "请上传首页头图"
                //},
                ShareContentTitle: {
                    required:"请输入海报下方标题"
                },
                PosterPhoto: {
                    required: "请上传分享海报图"
                },
                UserShareContentTitle: {
                    required: "请输入转发标题"
                },
                SharePhoto: {
                    required: "请上传转发预览图"
                },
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

        $('#TimeArea').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(1, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD HH:mm:ss'), moment().format('YYYY-MM-DD HH:mm:ss')],
                '后7天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(7, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '后30天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(30, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '这个月': [moment().format('YYYY-MM') + '-01 00:00:00', moment().format('YYYY-MM') + '-' + moment().daysInMonth() + " 00:00:00"],
                '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01' + " 00:00:00", moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth() + " 00:00:00"],
            },
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });

        $('#TimeArea').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + '~' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#TimeArea').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        handleUploadify();

        $('#btnSave').click(function () {
            postData();
            return;
            
            $.ajax({
                type: "POST",
                data: { mallID: Menu.mallID, id: $("#ID").val() },
                url: "/InviteActivity/IsHasOnlineActivity",
                success: function (res) {
                    if (res.success) {
                        if ($("#Status").val() == "2" && confirm("已有正在进行的邀请活动，是否覆盖当前邀请活动？"))
                        {
                            postData();
                        }
                        else {
                            postData();
                        }
                    }
                    else {
                        if ($("#Status").val() == "1")
                        {
                            App.showTips("当前无法保存为已下线状态，需至少存在一条已上线状态的邀请活动!");
                            return false;
                        }
                        else {
                            postData();
                        }
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试!');
                }
            });
        });

    }

    var delPhoto = function (d) {
        $("#" + d + "_img").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#" + d).val("");
    }

    var xhEditor = function () {
        //初始化
        $('#InviteDetail').xheditor({
            tools: 'skin1',
            width: '720px',
            //以下是添加代码
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            //以上是添加代码
            height: '380px',
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
        
    }

    var Preview = function (oid) {
        $("#divShow_mobilebox").modal("show").find(".mp-inner").html(window.filterXSSVal($("#" + oid).val()));
    }

    var inviteRewardCoupon;
    var SelectCoupon = function (type, target) {
        inviteRewardCoupon = target;

        var pageContent = $('form');
        App.blockUI(pageContent, false);
        //$("#hxTitle").data("type", "1").text("新增券");
        if (type == 1) {
            $("#hxTitle").data("type", "11").text("新增券");
        } else {
            $("#hxTitle").data("type", "1").text("新增券");
        }

        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
            success: function (res) {
                
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowReward").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    var couponTemplate = "{{if(it!=null){}}"
    + " <tr>"
    + "        <td>{{=it.ID}}</td>"
    + "<td></td>"
    + "                <td>{{=it.Name}}</td>"
    + "                  <td>{{=it.StoreCount}}</td>"
    + "                    <td>{{=it.StoreOverCount}}</td>"
    + "                    <td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.CouponCountCheck(this)'> </td>"
    + "                     <td>-</td>"
    + "                     <td>{{=it.MallOrShopName}}</td>"
    + "                     <td>{{=(it.IsPwdForVerify?'否':'是')}}</td>"
    + "             <td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.CouponSingleCheck(this)'> </td>"
    + "              <td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>"
    + "              </tr>"
    + "               {{}}}";
    var addGame = function (lottery) {
        if ($("#hxTitle").data("type") == "2") {

            var inviteRewardGameTable = $(inviteRewardGame).parents("div[data-name='DivIsRewardGame']").next().find('table tbody');
            var inviteRewardGameTableTr = $(inviteRewardGame).parents("div[data-name='DivIsRewardGame']").next().find('table tbody tr');

            // 是否已添加
            var isadded = false;
            //$.each($("#tblGame tbody tr").find("td:eq(1)"), function (index, item) {
            //    if ($.trim($(item).text()) == lottery.ID) {
            //        isadded = true;
            //        App.showTips("游戏" + lottery.Name + "已添加,请勿重复添加!");
            //        return false;
            //    }
            //});

            $.each($(inviteRewardGameTableTr).find("td:eq(1)"), function (index, item) {
                if ($.trim($(item).text()) == lottery.ID) {
                    isadded = true;
                    App.showTips("游戏" + lottery.Name + "已添加,请勿重复添加!");
                    return false;
                }
            });

            if (isadded) {
                return;
            }
            var approw = "<tr>";
            approw += "<td>" + lottery.TypeName + "</td>";
            approw += "<td>" + lottery.ID + "</td>";
            approw += "<td>" + lottery.Name + "</td>";
            approw += "<td>" + lottery.DisplayTimeBegin.replace("T", " ").split("+")[0] + "~" + lottery.DisplayTimeEnd.replace("T", " ").split("+")[0] + "</td>";
            approw += "<td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.GameCountCheck(this)'></td>";
            approw += "<td>" + (lottery.Status == 1 ? "正常" : "冻结") + "</td>";
            approw += "<td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>";
            approw += "</tr>";
            $('#divShowReward').modal('hide');
            //$("#tblGame tbody").append(approw);
            $(inviteRewardGameTable).append(approw);

        } else if ($("#hxTitle").data("type") == "21") {
            // 是否已添加
            var isadded = false;
            $.each($("#tblGameFriends tbody tr").find("td:eq(1)"), function (index, item) {
                if ($.trim($(item).text()) == lottery.ID) {
                    isadded = true;
                    App.showTips("游戏" + lottery.Name + "已添加,请勿重复添加!");
                    return false;
                }
            });
            if (isadded) {
                return;
            }
            var approw = "<tr>";
            approw += "<td>" + lottery.TypeName + "</td>";
            approw += "<td>" + lottery.ID + "</td>";
            approw += "<td>" + lottery.Name + "</td>";
            approw += "<td>" + lottery.DisplayTimeBegin.replace("T", " ").split("+")[0] + "~" + lottery.DisplayTimeEnd.replace("T", " ").split("+")[0] + "</td>";
            approw += "<td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.GameCountCheck(this)'></td>";
            approw += "<td>" + (lottery.Status == 1 ? "正常" : "冻结") + "</td>";
            approw += "<td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>";
            approw += "</tr>";
            $('#divShowReward').modal('hide');
            $("#tblGameFriends tbody").append(approw);
        }
       
    }

        //添加券，添加抽奖机会
    var doAddContent = function () {
        if ($("#hxTitle").data("type") == "2" || $("#hxTitle").data("type") == "21") {
            // 游戏
            var lottery = lotteryConfirmOn();
            addGame(lottery);

            return;
        }
        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            return;
        }
        if ($("#hxTitle").data("type") == "1") {

            let inviteRewardCouponTable = $(inviteRewardCoupon).parents("div[data-name='DivIsRewardCoupon']").next().find('table tbody');
            let inviteRewardCouponTableTr = $(inviteRewardCoupon).parents("div[data-name='DivIsRewardCoupon']").next().find('table tbody tr');

            // 是否已添加
            var isadded = false;
            //$.each($("#tblCoupon tbody tr").find("td:eq(0)"), function (index, item) {
            //    if ($.trim($(item).text()) == selectedCoupon.ID) {
            //        isadded = true;
            //        App.showTips("券" + selectedCoupon.Name + "已添加,请勿重复添加!");
            //        return false;
            //    }
            //});
            $.each($(inviteRewardCouponTableTr).find("td:eq(0)"), function (index, item) {
                if ($.trim($(item).text()) == selectedCoupon.ID) {
                    isadded = true;
                    App.showTips("券" + selectedCoupon.Name + "已添加,请勿重复添加!");
                    return false;
                }
            });
            if (isadded) {
                return;
            }

            $('#divShowReward').modal('hide');
            var list = doT.template(couponTemplate);
            //$("#tblCoupon tbody").append(list(selectedCoupon));
            $(inviteRewardCouponTable).append(list(selectedCoupon));

        } else if ($("#hxTitle").data("type") == "11") {
            // 是否已添加
            var isadded = false;
            $.each($("#tblCouponFriends tbody tr").find("td:eq(0)"), function (index, item) {
                if ($.trim($(item).text()) == selectedCoupon.ID) {
                    isadded = true;
                    App.showTips("券" + selectedCoupon.Name + "已添加,请勿重复添加!");
                    return false;
                }
            });
            if (isadded) {
                return;
            }

            $('#divShowReward').modal('hide');
            var list = doT.template(couponTemplate);
            $("#tblCouponFriends tbody").append(list(selectedCoupon));
        }

    }

    var deleteCouponRow = function (target) {
        $(target).closest("tr").remove();
    }

    var CouponCountCheck = function (target) {
        var cval = $(target).val();
        if (!Tools.isPositiveNum(cval))
        {
            $(target).val("");
            $(target).closest("td").data("srcval", "").data("val", "");
            App.showTips("投放量需为正整数!");
            $(target).closest("tr").find("td:eq(6)").text("");
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(4)").text());
        var thisUse = parseInt(cval);
        if(thisUse>canUse)
        {
            App.showTips("投放量不可大于可用数量!");
            $(target).val(canUse);
            $(target).closest("td").data("srcval", canUse).data("val", canUse);
            $(target).closest("tr").find("td:eq(6)").text(canUse);
            return;
        }
        $(target).closest("td").data("srcval", thisUse).data("val", thisUse);
        $(target).closest("tr").find("td:eq(6)").text(thisUse);
    }

    var CouponSingleCheck = function (target) {
        var cval = $(target).val();
        if (cval=="")
        {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("单次发放数量需为正整数!");
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(5)").data("val")||"0");
        if (!(canUse > 0))
        {
            $(target).val("");
            App.showTips("请先输入投放量!");
            return;
        }
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("单次发放数量不可大于投放量!");
            $(target).val(canUse);
            return;
        }
    }

    var GameCountCheck = function (target) {
        var cval = $(target).val();
        if (cval == "")
        {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("奖励抽奖机会次数需为正整数!");
            return;
        }
    }

    var inviteRewardGame;
    var SelectGame = function (type, target) {
        inviteRewardGame = target;

        var pageContent = $('form');
        App.blockUI(pageContent, false);
        //$("#hxTitle").data("type", "2").text("新增抽奖");

        if (type == 1) {
            $("#hxTitle").data("type", "21").text("新增抽奖");
        } else {
            $("#hxTitle").data("type", "2").text("新增抽奖");
        }

        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: { mid: Menu.mallID, type: 1, jsFunc: "Edit.InterfaceEject", pageIndex: 1, pageSize:10},
            url: Menu.siteUrl_LotteryMp+"LotteryTemp/selLottery/List?mallid=" + Menu.mallID,
            success: function (res) {
                
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowReward").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    var updateCountRow;
    var UpdatePutInCount = function (target) {
        updateCountRow = target;
        $("#UpdatePutInCount").val("");
        $("#UpdatePutInCount").closest('.form-group').removeClass('has-error');
        $("#divUpdatePutIn").modal("show");
    }
    
    var DoUpdatePutInCount = function () {
        var count = $("#UpdatePutInCount").val();
        var newpuCount = parseInt($(updateCountRow).closest("td").data("ucount") || "0");
        if (count != "" && !/^-?\d+$/.test(count)) {
            //App.showTips("调整投放量需为整数!");
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        if (parseInt(count) < 0) {
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        var zf = $("input[name='updatestock']:checked").val();
        if (zf == 'False')
        {
            count = "-" + count;
        }

        //var putInCount = $(coupon).find("td:eq(5)").data("srcval") || "0";
        //cobj.UpdatePutInCount = $(coupon).find("td:eq(5)").data("ucount");
        //cobj.PutInCount = parseInt(putInCount);
        //cobj.RemainCount = $.trim($(coupon).find("td:eq(6)").text());


        if (parseInt(count) != 0)
        {
            //最新投放量
            var allCount = parseInt($(updateCountRow).find("span").text());
            if (allCount + parseInt(count) < 0)
            {
                App.showTips("投放量不能小于0!");
                return;
            }
            var remainCount = parseInt($(updateCountRow).closest("tr").find("td:eq(6)").text());
            newpuCount = newpuCount + parseInt(count);

            $(updateCountRow).closest("td").data("ucount", newpuCount);
            $(updateCountRow).closest("tr").find("td:eq(5)").data("val", parseInt(remainCount + newpuCount));
            //入库投放量
            var tbCount = parseInt($(updateCountRow).closest("td").data("srcval"));
            $(updateCountRow).find("span").text(parseInt(tbCount + newpuCount));
        }
        updateCountRow = null;
        $("#divUpdatePutIn").modal("hide");
    }

    var ConfirmClose = function () {
        $("#confirmModal").modal("show");
    }

    var doConfirmClose = function () {
        $("#confirmModal").modal("hide");
        location.href = "/InviteActivity/List?mallID=" + Menu.mallID + "&groupID=6";
    }
    //复制邀请活动地址
    var doCopyLinkUrl = function () {

        $("#txtLinkUrl").select();
        document.execCommand("Copy");
        alert("邀请活动地址复制成功");
    };


    //邀请奖励内容，互斥，只能选一种；
    var SwitchTab = function (target) {
        var refId = $(target).attr("data-name");
        var opid = "Div" + refId;
        console.log("refId = " + refId);

        if ($(target).is(':checked')) {
            //$("div[data-name='" + opid + "']").show(); 
            $(target).parents('.InviteRule').find("div[data-name='" + opid + "']").show();
        }
        else {
            //$("div[data-name='" + opid + "']").hide();
            $(target).parents('.InviteRule').find("div[data-name='" + opid + "']").hide();
        }
    }
    var SwitchTabFriend = function (target) {
        var refId = $(target).attr("id");
        var opid = "Div" + refId
        if ($(target).is(':checked')) {
            $("div[data-name='" + opid + "']").show();
        }
        else {
            $("div[data-name='" + opid + "']").hide();
        }
    }

    //切换邀请奖励 类型；邀请人奖励/被邀请人奖励
    var SelectInvite = function (type) {
        if (type == 1) {
            if ($('#InviteRuleButton').hasClass('btn-primary')) {
                return;
            }
            $('#InviteRuleButton').addClass('btn-primary');
            $('#BeInviteRuleButton').removeClass('btn-primary');
            $('.Invite').show();
            $('.BeInvite').hide();
        } else {
            if ($('#BeInviteRuleButton').hasClass('btn-primary')) {
                return;
            }
            $('#InviteRuleButton').removeClass('btn-primary');
            $('#BeInviteRuleButton').addClass('btn-primary');
            $('.Invite').hide();
            $('.BeInvite').show();
        }
    }

    //添加邀请人奖励规则 最多5种奖励规则
    var AddInviteRule = function (target) {

        var inviteRule = doT.template($('#templateInviteRule').html());
        var str = inviteRule({});

        var $obj = $(str);
        $("#addInviteRule").before($obj);

        //最多5个
        if ($(".InviteRule").length >= totalInviteRule) {
            $("#addInviteRule").hide();
        }
        $("#addInviteRule").prev().find('.make-switch').bootstrapSwitch();
    }

    //删除邀请人奖励规则
    var DeleteInviteRule = function (target) {
        $(target).parents('.InviteRule').remove();
        //最多5个
        if ($(".InviteRule").length < totalInviteRule) {
            $("#addInviteRule").show();
        }
        // 释放已投放的券

    }


    return {
        init: function () {
            xhEditor();
            handleEdit();

            //$("#formData").delegate(".InviteRule .toggle", "change", function () {
            //    let name = $(this).attr("data-name");
            //    if ($(this).is(':checked')) {
            //        let toggleList = $(this).parents('.InviteRule').find('.toggle');
            //        $.each(toggleList, function (index, toggle) {
            //            let toggleName = $(toggle).attr("data-name");
            //            if (toggleName != name && $(toggle).is(':checked')) {
            //                $(toggle).val([]).trigger('change');
            //            }
            //        });
            //    }
            //});
        },
        SwitchTab: SwitchTab,
        Preview: Preview,
        SelectCoupon: SelectCoupon,
        doAddContent: doAddContent,
        deleteCouponRow: deleteCouponRow,
        CouponCountCheck: CouponCountCheck,
        CouponSingleCheck: CouponSingleCheck,
        SelectGame: SelectGame,
        GameCountCheck: GameCountCheck,
        UpdatePutInCount: UpdatePutInCount,
        DoUpdatePutInCount: DoUpdatePutInCount,
        ConfirmClose: ConfirmClose,
        doConfirmClose: doConfirmClose,
        delPhoto: delPhoto,
        doCopyLinkUrl: doCopyLinkUrl,
        SelectInvite: SelectInvite,
        AddInviteRule: AddInviteRule,
        DeleteInviteRule: DeleteInviteRule,
        SwitchTabFriend: SwitchTabFriend,

    };
}();