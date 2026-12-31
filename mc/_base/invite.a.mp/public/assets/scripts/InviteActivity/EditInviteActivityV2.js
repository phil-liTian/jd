;
var Edit = function () {
    var form = $('#formData');
    var totalInviteRule = 5;

    //新增、编辑
    var postData = function () {
        var form = $('#formData');
        if (form.length && form.validate().form())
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

            formData.ActivityType = $("input[name='ActivityType']:checked").val();
            if (formData.ActivityType == null) {
                App.showTips('请选择邀新方式!');
                return false;
            }
            if (formData.ActivityType == 2) {
                if (formData.BusinessConfigId == null || formData.BusinessConfigId <= 0) {
                    App.showTips('请选择企微二维码!');
                    return false;
                }
            }

            let activityItSelf = $("input[name='ItSelf']").attr("checked");
            formData.ItSelf = activityItSelf == "checked";
            debugger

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
                        cobj.YXQ = $.trim($(coupon).find("td:eq(0)").data("yxq"));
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
                        checkFlag = false;
                        App.showTips('请选择需要添加的抽奖活动!');
                        return;
                    }
                    ruleObj.RewardGameList = [];
                    $.each(games, function (index, game) {
                        debugger
                        var gobj = {};
                        if ($(game).data("t").TypeId) {
                            gobj.TypeId = $(game).data("t").TypeId
                        } else {
                            gobj.TypeId = $(game).data("t").gameTypeCode
                        }
                        if ($(game).data("t").Url) {
                            gobj.Url = $(game).data("t").Url
                        } else {
                            gobj.Url = $(game).data("t").gameUrl
                        }
                        gobj.TypeName = $.trim($(game).find("td:eq(0)").text());
                        gobj.ID = $.trim($(game).find("td:eq(1)").text());
                        gobj.Name = $.trim($(game).find("td:eq(2)").text());
                        var date_s = $.trim($(game).find("td:eq(3)").text()).split("至");
                        gobj.EStartTime = date_s[0];
                        gobj.EEndTime = date_s[1];
                        gobj.Status = $.trim($(game).find("td:eq(5)").text()) == "正常" ? 1 : 0;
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


                // 是否奖励团购机会
                let ruleIsRewardTuan = $(inviteRule).find("input[data-name='IsRewardTuan']").attr("checked");
                ruleObj.IsRewardTuan = ruleIsRewardTuan == "checked";
                if (ruleIsRewardTuan == "checked") {
                    formData.IsRewardTuan = true;
                }
                if (ruleObj.IsRewardTuan) {
                    let tuans = $(inviteRule).find(".tblTuan table tbody tr");// $("#tblGame tbody tr");
                    if (tuans.length == 0) {
                        checkFlag = false;
                        App.showTips('请选择需要添加的抽奖活动!');
                        return;
                    }
                    ruleObj.RewardTuanList = [];
                    $.each(tuans, function (index, tuan) {
                        let tuanobj = $(tuan).data("d");
                        if (!tuanobj.Count) {
                            checkFlag = false;
                            App.showTips('团购机会需大于0!');
                            return false;
                        }
                        ruleObj.RewardTuanList.push(tuanobj);
                    });
                }

                // 是否奖励满赠机会
                let ruleIsRewardManZeng = $(inviteRule).find("input[data-name='IsRewardManzeng']").attr("checked");
                ruleObj.IsRewardManZeng = ruleIsRewardManZeng == "checked";
                if (ruleIsRewardManZeng == "checked") {
                    formData.IsRewardManZeng = true;
                }
                if (ruleObj.IsRewardManZeng) {
                    let manzengs = $(inviteRule).find(".tblManzeng table tbody tr");// $("#tblGame tbody tr");
                    if (manzengs.length == 0) {
                        checkFlag = false;
                        App.showTips('请选择需要添加的满赠活动!');
                        return;
                    }
                    ruleObj.RewardManZengList = [];
                    $.each(manzengs, function (index, manzeng) {
                        var manzengobj = $(manzeng).data("d");
                        if (!manzengobj.Count) {
                            checkFlag = false;
                            App.showTips('满赠机会需大于0!');
                            return false;
                        }
                        ruleObj.RewardManZengList.push(manzengobj);
                    });
                }


                //邀请人奖励不可为空
                if (!ruleObj.IsRewardCoupon && !ruleObj.IsRewardGame && !ruleObj.IsRewardBonus && !ruleObj.IsRewardTuan && !ruleObj.IsRewardManZeng) {
                    checkFlag = false;
                    App.showTips('请选择邀请人奖励内容!');
                    return false;
                }
                formData.InviteRewardRuleList.push(ruleObj);

            });

            if (!checkFlag) {
                return false;
            }

            //邀请人奖励不可为空
            if (!formData.IsRewardCoupon && !formData.IsRewardGame && !formData.IsRewardBonus && !formData.IsRewardTuan && !formData.IsRewardManZeng) {
                checkFlag = false;
                App.showTips('请选择被邀请人奖励内容!');
                return false;
            }

            // 被邀请人奖励，可以不配置
            // 被邀请人 积分奖励
            formData.IsRewardBonusFriends = formData.IsRewardBonusFriends == "on";
            if (formData.IsRewardBonusFriends) {
                if (!Tools.isPositiveNum(formData.RewardBonusFriends)) {
                    checkFlag = false;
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
                    checkFlag = false;
                    App.showTips('请选择被邀请人奖励需要投放的券!');
                    return;
                }
                $.each(coupons, function (index, coupon) {
                    var cobj = {};
                    cobj.RuleID = $.trim($(coupon).find("td:eq(0)").text());
                    cobj.YXQ = $.trim($(coupon).find("td:eq(0)").data("yxq"));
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
                    checkFlag = false;
                    App.showTips('请选择被邀请人奖励需要添加的抽奖活动!');
                    return;
                }
                $.each(games, function (index, game) {
                    var gobj = {};
                    if ($(game).data("t").TypeId) {
                        gobj.TypeId = $(game).data("t").TypeId
                    } else {
                        gobj.TypeId = $(game).data("t").gameTypeCode
                    }
                    if ($(game).data("t").Url) {
                        gobj.Url = $(game).data("t").Url
                    } else {
                        gobj.Url = $(game).data("t").gameUrl
                    }
                    gobj.TypeName = $.trim($(game).find("td:eq(0)").text());
                    gobj.ID = $.trim($(game).find("td:eq(1)").text());
                    gobj.Name = $.trim($(game).find("td:eq(2)").text());
                    var date_s = $.trim($(game).find("td:eq(3)").text()).split("至");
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

            // 被邀请人 团购机会
            formData.IsRewardTuanFriends = formData.IsRewardTuanFriends == "on";
            if (formData.IsRewardTuanFriends) {
                let tuans = $("#tblTuanFriends tbody tr");
                if (tuans.length == 0) {
                    checkFlag = false;
                    App.showTips('请选择被邀请人奖励需要添加的抽奖活动!');
                    return;
                }
                formData.RewardTuanListFriends = [];

                $.each(tuans, function (index, tuan) {
                    let tuanobj = $(tuan).data("d");
                    if (!tuanobj.Count) {
                        checkFlag = false;
                        App.showTips('团购机会需大于0!');
                        return false;
                    }
                    formData.RewardTuanListFriends.push(tuanobj);
                });
            }
            // 被邀请人 满赠机会
            formData.IsRewardManZengFriends = formData.IsRewardManZengFriends == "on";
            if (formData.IsRewardManZengFriends) {
                let manzengs = $("#tblManzengFriends tbody tr");
                if (manzengs.length == 0) {
                    checkFlag = false;
                    App.showTips('请选择被邀请人奖励需要添加的满赠活动!');
                    return;
                }
                formData.RewardManZengListFriends = [];

                $.each(manzengs, function (index, manzeng) {
                    var manzengobj = $(manzeng).data("d");
                    if (!manzengobj.Count) {
                        checkFlag = false;
                        App.showTips('满赠机会需大于0!');
                        return false;
                    }
                    formData.RewardManZengListFriends.push(manzengobj);
                });
            }
            if (!checkFlag) {
                return;
            }

            //2022/3/14 xss
            formData.InviteDetail = window.filterXSSVal(formData.InviteDetail);

            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                contentType: 'application/json',
                data: JSON.stringify(
                    formData
                ),
                url: '/api/invite/InviteActivity/DoInviteEditV2',
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.m==1 ? "保存成功！" : res.err, 1500, function () {
                            if (res.m==1) {
                                location.href = `${Menu.sitePath}/InviteActivity/InviteList?mallID=${Menu.mallID}&groupID=${Menu.groupID()}`;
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


        $('.LogoUploadify_Photo').cropper({
            message: {
                'iframeUrl': `${Menu.SiteDomain_MP}a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [750, 548],
                'autoCropWidth': 750,
                'autoCropHeight': 548,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "LogoUploadify_Photo") {
                    var resJSON = data.resJSON;
                    if (resJSON != null && !qyUtil.isNullOrEmpty(resJSON.filePath)) {
                        $("#Photo_img").attr("src",Tools.getImageUrl(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    }
                }
            }
        })

        $('.LogoUploadify_PosterPhoto').cropper({
            message: {
                'iframeUrl': `${Menu.SiteDomain_MP}a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [582, 316],
                'autoCropWidth': 582,
                'autoCropHeight': 316,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "LogoUploadify_PosterPhoto") {
                    var resJSON = data.resJSON;
                    if (resJSON != null && !qyUtil.isNullOrEmpty(resJSON.filePath)) {
                        $("#PosterPhoto_img").attr("src", Tools.getImageUrl(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#PosterPhoto").val(App.img_folder + "/" + resJSON.filePath);
                    }
                }
            }
        })

        $('.LogoUploadify_SharePhoto').cropper({
            message: {
                'iframeUrl': `${Menu.SiteDomain_MP}a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [5, 4],
                'autoCropWidth': 500,
                'autoCropHeight': 400,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "LogoUploadify_SharePhoto") {
                    var resJSON = data.resJSON;
                    if (resJSON != null && !qyUtil.isNullOrEmpty(resJSON.filePath)) {
                        $("#SharePhoto_img").attr("src", Tools.getImageUrl(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#SharePhoto").val(App.img_folder + "/" + resJSON.filePath);
                    }
                }
            }
        })


        //App.uploadifive("LogoUploadify_Photo", "上传", 56, 25, "divQueueForUploadify_Photo", App.img_folder, App.UpLoadType.File, function () {
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var fileType = resJSON.fileType.toLowerCase();
        //            if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
        //            {
        //                window.alert("请选择PNG、JPG、JPEG格式的图片");
        //                return false;
        //            }
        //            if (resJSON.fileSize / (1024 * 1024) > 4) {
        //                window.alert("请上传2MB 以内的图片");
        //                return false;
        //            }
        //            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                if (pw != 750) {
        //                    window.alert("请上传宽度为750px的图片");
        //                    return false;
        //                }
        //                if (ph != 548) {
        //                    window.alert("请上传高度为548px的图片");
        //                    return false;
        //                }
        //                $("#Photo_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
        //                $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
        //            });
        //        }
        //        else {
        //            window.alert(resJSON.err);
        //        }
        //    }
        //});


        //App.uploadifive("LogoUploadify_PosterPhoto", "上传", 56, 25, "divQueueForUploadify_PosterPhoto", App.img_folder, App.UpLoadType.File, function () {
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var fileType = resJSON.fileType.toLowerCase();
        //            if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
        //            {
        //                window.alert("请选择PNG、JPG、JPEG格式的图片");
        //                return false;
        //            }
        //            if (resJSON.fileSize / (1024 * 1024) > 4) {
        //                window.alert("请上传2MB 以内的图片");
        //                return false;
        //            }
        //            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                if (pw != 582) {
        //                    window.alert("请上传宽度为582px的图片");
        //                    return false;
        //                }
        //                if (ph != 316) {
        //                    window.alert("请上传高度为316px的图片");
        //                    return false;
        //                }
        //                $("#PosterPhoto_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
        //                $("#PosterPhoto").val(App.img_folder + "/" + resJSON.filePath);
        //            });
        //        }
        //        else {
        //            window.alert(resJSON.err);
        //        }
        //    }
        //});


        //App.uploadifive("LogoUploadify_SharePhoto", "上传", 56, 25, "divQueueForUploadify_SharePhoto", App.img_folder, App.UpLoadType.File, function () {
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var fileType = resJSON.fileType.toLowerCase();
        //            if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
        //            {
        //                window.alert("请选择PNG、JPG、JPEG格式的图片");
        //                return false;
        //            }
        //            if (resJSON.fileSize / (1024 * 1024) > 4) {
        //                window.alert("请上传4MB 以内的图片");
        //                return false;
        //            }
        //            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                if (pw != 500) {
        //                    window.alert("请上传宽度为500px的图片");
        //                    return false;
        //                }
        //                if (ph != 400) {
        //                    window.alert("请上传高度为500px的图片");
        //                    return false;
        //                }
        //                $("#SharePhoto_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + Tools.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
        //                $("#SharePhoto").val(App.img_folder + "/" + resJSON.filePath);
        //            });
        //        }
        //        else {
        //            window.alert(resJSON.err);
        //        }
        //    }
        //});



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
            loadCSS: "//mpres-crm.joycity.mobi/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//mpres-crm.joycity.mobi/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
        
    }

    var Preview = function (oid) {
        var val = $("#" + oid).val();// $("#" + $(this).attr('data-id') + "").val()
        var filterval = window.filterXSSVal(val);
        $("#divShow_mobilebox").modal("show").find(".mp-inner").html(filterval);

        //$("#divShow_mobilebox").modal("show").find(".mp-inner").html($("#" + oid).val());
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
                // 仅注入正文 HTML，剥离外部 <script src> 标签：
                // 后端页面会重新加载 jQuery，导致 $.validator / $.fn.select2 失效
                //（addMethod、select2 is not a function 报错）。
                // 保留内联 <script>（confirmOn 等选择逻辑依赖它），由父页面的 jQuery 执行。
                res = res.replace(/<script\b[^>]*\bsrc=[^>]*><\/script\s*>/gi, '');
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
    + "        <td data-yxq='{{=it.YXQ}}'>{{=it.ID}}</td>"
    + "<td></td>"
    + "                <td>{{=it.Name}}</td>"
    + "                  <td>{{=it.StoreCount}}</td>"
    + "                    <td>{{=it.StoreOverCount}}</td>"
    + "                    <td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.CouponCountCheck(this)'> </td>"
    + "                     <td>-</td>"
    + "                     <td>{{=it.MallOrShopName}}</td>"
    + "                     <td>{{=(it.IsPwdForVerify?'是':'否')}}</td>"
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
            approw += "<td>" + lottery.DisplayTimeBegin.replace("T", " ").split("+")[0] + "至" + lottery.DisplayTimeEnd.replace("T", " ").split("+")[0] + "</td>";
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
            approw += "<td>" + lottery.DisplayTimeBegin.replace("T", " ").split("+")[0] + "至" + lottery.DisplayTimeEnd.replace("T", " ").split("+")[0] + "</td>";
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
        if ($("#hxTitle").data("type") == "30" || $("#hxTitle").data("type") == "31") {
            // 团购
            doAddTuanContent()
            return;
        }
        if ($("#hxTitle").data("type") == "40" || $("#hxTitle").data("type") == "41") {
            // 满赠
            addmanzeng()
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
    var TuanCountCheck = function (target) {
        var cval = $(target).val();
        if (cval == "") {
            $(target).val($(target).parents("tr").data("d").Count)
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val($(target).parents("tr").data("d").Count)
            App.showTips("团购机会次数需为正整数!");
            return;
        }
        $(target).parents("tr").data("d").Count = cval
    }
    var ManzengCountCheck = function (target) {
        var cval = $(target).val();
        if (cval == "") {
            $(target).val($(target).parents("tr").data("d").Count)
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val($(target).parents("tr").data("d").Count)
            App.showTips("满赠机会次数需为正整数!");
            return;
        }
        $(target).parents("tr").data("d").Count = cval
        console.info($(target).parents("tr").data("d"))
    }

    var inviteRewardGame;
    var SelectGame = function (type, target) {
        $("#addGarm").data("type", type)
        inviteRewardGame = target
        $("#divShowRewardv2").modal("show");
    }

    function confirmGameHandle() {
        let isadd = false
        let gameSelected = this.gameSelected;
        let txttblGame = "#tblGame"
        if ($("#addGarm").data("type") == 1) {
            txttblGame = "#tblGameFriends"
        }
        $.each($(inviteRewardGame).parents(".row:eq(0)").next().find(txttblGame + " tbody tr"), function (index, ele) {
            if ($(ele).data("t").ID == gameSelected.gameId) {
                isadd = true
            }
        })
        if (isadd) {
            App.showTips("抽奖" + gameSelected.gameName + "已添加,请勿重复添加!");
            $("#divShowRewardv2").modal("hide");
            return
        }
        gameSelected.ID = gameSelected.gameId
        var approw = "<tr data-t='" + JSON.stringify(gameSelected) + "'>";
        approw += "<td>" + gameSelected.gameTypeName + "</td>";
        approw += "<td>" + gameSelected.gameId + "</td>";
        approw += "<td><p class='actionName'>" + gameSelected.gameName + "</p></td>";
        approw += "<td>" + gameSelected.LotteryTime + "</td>";
        approw += "<td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.GameCountCheck(this)'></td>";
        approw += "<td>" + (gameSelected.Status == 1 ? "正常" : "冻结") + "</td>";
        approw += "<td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>";
        approw += "</tr>";
        $(inviteRewardGame).parents(".row:eq(0)").next().find(txttblGame + " tbody").append(approw)
        $("#divShowRewardv2").modal("hide");
    }


    var inviteRewardtuan
    var doSelectTuan = function (type, target) {
        inviteRewardtuan = target
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: `${Menu.sitePath}/Tuan/IndexModal?mallId=` + Menu.mallID,
            success: function (res) {
                // 剥离外部 <script src> 标签（与 SelectCoupon 一致）：
                // IndexModal 页面会重新加载 jQuery，覆盖父页面的 $/jQuery，
                // 导致 $.data() 缓存丢失（hxTitle 的 data-type 读不到），
                // 进而 doAddContent 的类型判断全部失配，落到 confirmOn() 报错。
                res = res.replace(/<script\b[^>]*\bsrc=[^>]*><\/script\s*>/gi, '');
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#hxTitle").data("type", "3" + type).text("新增团购");
                $("#divShowReward").modal("show");
                 // 延迟执行以确保内容已渲染
                setTimeout(function() {
                    // 尝试多种方式初始化
                    if (typeof window.initTuanListInModal !== 'undefined') {
                        window.initTuanListInModal();
                    } else if (typeof window.TuanList !== 'undefined') {
                        window.TuanList.init();
                    } else if (typeof window.appInit !== 'undefined') {
                        window.appInit();
                    } else {
                        console.log('No TuanList initialization function found');
                    }
                }, 100);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    var doAddTuanContent = function () {
        var selectedTuan = confirmTuanOn();
        let isadd = false
        let tabtuan = "#tblTuan"

        if ($("#hxTitle").data("type") == "31") {
            tabtuan = "#tblTuanFriends"
        }
        $.each($(inviteRewardtuan).parents(".row:eq(0)").next().find(tabtuan + " tbody tr"), function (index, ele) {
            if ($(ele).data("d").ID == selectedTuan.ID) {
                isadd = true
            }
        });
        if (isadd) {
            App.showTips("团购" + selectedTuan.Name + "已添加,请勿重复添加!");
            $("#divShowReward").modal("hide");
            return
        }
        $(inviteRewardtuan).parents(".row:eq(0)").next().find(tabtuan + " tbody").append(`<tr data-d='${JSON.stringify(selectedTuan)}'><td>${selectedTuan.ID}</td><td><p class='actionName'>${selectedTuan.Name}</p></td><td>${selectedTuan.txtType}</td><td>${selectedTuan.TagName}</td><td>${selectedTuan.GoodsNumber}</td><td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.TuanCountCheck(this)'></td><td><a class='btn btn-default green' onclick='tuandelthis(this)'>删除</a></td></tr >`)
        $("#divShowReward").modal('hide')
    }

    var inviteRewardmanzeng
    // 满赠列表数据属性转义（用于 data-t 属性，防止 JSON 中的引号破坏 HTML 结构）
    var manzengEscapeAttr = function (str) {
        return String(str == null ? '' : str)
            .replace(/&/g, '&amp;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;');
    }
    // 满赠列表单元格文本转义
    var manzengEscapeHtml = function (str) {
        return String(str == null ? '' : str)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;');
    }
    // 前端渲染满赠列表表格（结构参考 Views/Manzeng/ListView.cshtml）
    var renderManzengListView = function (dataList) {
        var html = '<div class="tableinner fixed_table">';
        html += '<table class="table table-striped table-bordered table-hover">';
        html += '<thead><tr>';
        html += '<th style="text-align: center">选择</th>';
        html += '<th>活动id</th>';
        html += '<th>活动名称</th>';
        html += '<th>活动时间</th>';
        html += '<th>展示时间</th>';
        html += '<th>计算规则</th>';
        html += '<th>计算方式</th>';
        html += '</tr></thead>';
        if (dataList && dataList.length > 0) {
            html += '<tbody class="manzengyingxiaohuodong">';
            for (var i = 0; i < dataList.length; i++) {
                var invite = dataList[i];
                html += '<tr>';
                html += '<td style="text-align: center"><input name="Checked" type="radio" data-t="' + manzengEscapeAttr(JSON.stringify(invite)) + '" /></td>';
                html += '<td>' + manzengEscapeHtml(invite.IBRID) + '</td>';
                html += '<td>' + manzengEscapeHtml(invite.IBRName) + '</td>';
                html += '<td>' + manzengEscapeHtml(invite.EnableBeginTime) + ' <br/> ' + manzengEscapeHtml(invite.EnableEndTime) + '</td>';
                html += '<td>' + manzengEscapeHtml(invite.ShowBeginTime) + ' <br/> ' + manzengEscapeHtml(invite.ShowEndTime) + '</td>';
                html += '<td>' + manzengEscapeHtml(invite.CalcuRuleDesc) + '</td>';
                html += '<td>' + manzengEscapeHtml(invite.CalcuWayDesc) + '</td>';
                html += '</tr>';
            }
            html += '</tbody>';
        } else {
            html += '<tbody><tr><td colspan="7" style="text-align: center;">暂无数据</td></tr></tbody>';
        }
        html += '</table></div>';
        html += '<div id="pagerManzeng"></div>';
        return html;
    }
    // 拉取满赠列表 JSON 并前端渲染（供翻页复用）
    var loadManzengList = function (pageIndex) {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            xhrFields: { withCredentials: true },
            url: `/api/invite/Manzeng/ListView`,
            contentType: "application/json",
            data: JSON.stringify({
                mallId: Menu.mallID,
                pageIndex: pageIndex || 1,
                pageSize: 10
            }),
            success: function (res) {
                App.unblockUI(pageContent);
                var dataList = [];
                var pager = { pageIndex: 1, pageSize: 10, totalCount: 0 };
                if (res && res.m === 1 && res.d) {
                    dataList = res.d.data || [];
                    pager = {
                        pageIndex: res.d.pageIndex || 1,
                        pageSize: res.d.pageSize || 10,
                        totalCount: res.d.totalCount || 0
                    };
                } else if (res && typeof res === 'object' && res.data) {
                    dataList = res.data || [];
                    pager = {
                        pageIndex: res.pageIndex || 1,
                        pageSize: res.pageSize || 10,
                        totalCount: res.totalCount || 0
                    };
                }
                $("#divShowCardVoucher").html(renderManzengListView(dataList));
                // 行点击选中单选框
                $("#divShowCardVoucher tbody tr").click(function () {
                    $(this).find("td:eq(0) input[type=radio]").prop("checked", true);
                });
                // 分页
                $("#pagerManzeng").mcPager({
                    pageIndex: pager.pageIndex,
                    pageSize: pager.pageSize,
                    totalPageCount: pager.totalCount,
                    className: "pagination",
                    ajaxProviderFormat: "Edit.loadManzengList({0})"
                });
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    // 读取当前选中的满赠活动（替代原注入 HTML 中的全局 confirmManzengOn）
    var confirmManzengOn = function () {
        return $("#divShowCardVoucher .manzengyingxiaohuodong tr").find("td:eq(0) input[type=radio]:checked").data("t");
    }
    var doSelectManzeng = function (type, target) {
        inviteRewardmanzeng = target
        $("#hxTitle").data("type", "4" + type).text("新增满赠");
        $("#divShowReward").modal("show");
        loadManzengList(1);
    }
    var addmanzeng = function () {
        var manzeng = confirmManzengOn()
        let isadd = false

        let manzengtab = "#tblManzeng"

        if ($("#hxTitle").data("type") == "41") {
            manzengtab = "#tblManzengFriends"
        }

        $.each($(inviteRewardmanzeng).parents(".row:eq(0)").next().find(manzengtab + " tbody tr"), function (index, ele) {
            if ($(ele).data("d").IBRID == manzeng.IBRID) {
                isadd = true
            }
        });
        if (isadd) {
            App.showTips("满赠" + manzeng.IBRName + "已添加,请勿重复添加!");
            $("#divShowReward").modal("hide");
            return
        }
        $(inviteRewardmanzeng).parents(".row:eq(0)").next().find(manzengtab + " tbody").append(`<tr data-d='${JSON.stringify(manzeng)}'><td>${manzeng.IBRID}</td><td><p class='actionName'>${manzeng.IBRName}</p></td><td><p>${manzeng.txtEnableTime.split("~")[0]}</p><p>${manzeng.txtEnableTime.split("~")[1]}</p></td><td><p>${manzeng.txtShowTime.split("~")[0]}</p><p>${manzeng.txtShowTime.split("~")[1]}</p></td><td>${manzeng.CalcuRuleDesc}</td><td>${manzeng.CalcuWayDesc}</td><td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.ManzengCountCheck(this)'></td><td><a class='btn btn-default green' onclick='tuandelthis(this)'>删除</a></td></tr >`)
        $("#divShowReward").modal('hide')
    }

    tuandelthis = function (then) {
        $(then).parents("tr").remove()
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
        location.href = `${Menu.sitePath}/InviteActivity/InviteList?mallID=${Menu.mallID}&groupID=${Menu.groupID()}`;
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

            // 设置图片回显
            var photoSrc = $("#Photo_img").attr("data-originalsrc");
            $("#Photo_img").attr("src", Tools.getImageUrl(photoSrc, 290));
            
            var posterPhotoSrc = $("#PosterPhoto_img").attr("data-originalsrc");
            $("#PosterPhoto_img").attr("src", Tools.getImageUrl(posterPhotoSrc, 290));
            
            var sharePhotoSrc = $("#SharePhoto_img").attr("data-originalsrc");
            $("#SharePhoto_img").attr("src", Tools.getImageUrl(sharePhotoSrc, 290));

            // 初始化时根据当前选中的 ActivityType 设置 DivIsActivityType 和 DivIsActivityType_check 的显示状态
            var currentActivityType = $("input[name='ActivityType']:checked").val();
            if (currentActivityType == "2") {
                $("#DivIsActivityType").css("display", "block");
                $("#DivIsActivityType_check").css("display", "block");
            } else {
                $("#DivIsActivityType").css("display", "none");
                $("#DivIsActivityType_check").css("display", "none");
            }

            //活动商品种类限购 - 使用事件委托处理动态渲染的元素
            $(document).on('change', "input[name='ActivityType']", function () {
                var value = $(this).val();
                if (value == "1") {
                    $("#DivIsActivityType").css("display", "none");
                    $("#DivIsActivityType_check").css("display", "none");
                }
                else if (value == "2") {
                    $("#DivIsActivityType").css("display", "block");
                    $("#DivIsActivityType_check").css("display", "block");
                }
            });


            $('#chooseCode').click(function () {
                var mallid = $("#MallID").val();
                qyUtil.init({
                    iframeId: 'modalID',
                    iframeUrl: Menu.SiteDomain_MP + "a/commpage/wecom/selectcode?mallID=" + mallid,//https://mp-t.mallcoo.cn
                    confirmBtnId: 'btnWXConfirm',
                    data: {
                        businessConfigId: $("#businessConfigId").val(),
                        qrCodeId: $("#qrCodeId").val(),
                        businessCode: Menu.enterpriseBusinessCode,
                        openType: 1,
                    },
                    confirm: function (e) {
                        debugger;
                        console.log(e);
                        $("#businessConfigId").val(e.businessConfigId);
                        $("#qrCodeId").val(e.qrCodeId);
                        $("#qrCodeLabel").text(e.businessConfigId + " (已选择)");
                    }
                })
            });


            //$("#pageIframe").attr("src"," https://f.mp-t.mallcoo.cn:8087/a/commpage/game?mallID=10008"+"&key=" + Math.random())
            $("#pageIframe").attr("src", Menu.MpSiteUrl + "commpage/game?mallID=" + Menu.mallID + "&channelNo=25&key=" + Math.random())
            $("#pageIframe").on('load', function (e) {
                var LuckDrawType = 1;
                e.target.contentWindow.postMessage(
                    {
                        type: "mp-pagemessage",
                        fromSource: { LuckDrawType }
                    },
                    "*"
                );
            })
            window.addEventListener("message", e => {
                let { type, fromSource, searchData } = e.data;
                if (type == "mp-gamemessage") {
                    this.gameSelected = {
                        gameTypeCode: searchData.LotteryType,
                        gameTypeName: fromSource.LotteryTypeName,
                        gameId: fromSource.LotteryID,
                        gameName: fromSource.LotteryName,
                        startTime: fromSource.StarTime,
                        endTime: fromSource.EndTime,
                        times: 1,
                        imageUrl: "",
                        Status: 1,
                        gameUrl: fromSource.Url,
                        LotteryTime: fromSource.LotteryTime,
                    }
                }
            });
            $('.make-switch').bootstrapSwitch();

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
        TuanCountCheck: TuanCountCheck,
        ManzengCountCheck: ManzengCountCheck,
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
        confirmGameHandle: confirmGameHandle,
        doSelectTuan: doSelectTuan,
        doSelectManzeng: doSelectManzeng,
        loadManzengList: loadManzengList

    };
}();