//会员信息
function UserInfo(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类
    var defaultUserInfoStyleImg = "sp_mall/6d/g5/63/14-7120-407a-a17b-7fd2cc16c332.png";
    var defaultAccountSet = "sp_mall/6e/ga/63/d1-2ede-42b4-8c72-c977d9f82760.png";
    var defaultCard = "sp_mall/6a/g5/65/b0-7cd8-4f59-be23-8c22e50b28e2.png";
    var getCurPageItem = function () {
        return Edit.getCurPageItem();
    }
    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    var reflashLeft = function () {
        return Edit.reflashLeft();
    }

    var editPageItem = function () {
        var pageItem = this.Data;
        if (pageItem.ButtonList != null && pageItem.ButtonList.length > 0) {
            var flag = false;
            for (var i = 0; i < pageItem.ButtonList.length; i++) {
                if (pageItem.ButtonList[i].ButtonType == 4) {
                    flag = true;
                    break;
                }
            }
            if (!flag) {
                if (pageItem.UserInfoStyle == 5)
                    pageItem.ButtonList.push({ ButtonType: 4, Display: true });
                else
                    pageItem.ButtonList.push({ ButtonType: 4, Display: false });
            }
        }
        if (pageItem.BgColor == null || pageItem.BgColor == "" || pageItem.BgColor == "rgba(0,0,0,1)") {
            pageItem.BgColor = "";
        }
        if (pageItem.UserInfoStyle) {
            MpTools.selectRadio("UserInfoStyle", pageItem.UserInfoStyle, true);
        }
        if (pageItem.HasCardBg != $("#HasCardBg").is(":checked")) {
            $("#HasCardBg").trigger("click")
        }
        GoodPhoto.setPhotoValue($("#goodphoto_UserInfoBgPhoto"), { Photo: pageItem.UserInfoBgPhoto });
        if (pageItem.UserInfoStyle == 5) {
            setPhoto("#account_img", pageItem.SetUpIcon);
            setPhoto("#membershipcard_img", pageItem.CardIcon);
            $("#MainFontColor").val(pageItem.FontColor);
            $("#MainFontColor").siblings('.coner-color').css("background-color", pageItem.FontColor);

            $("#AssistFontColor").val(pageItem.SubFontColor);
            $("#AssistFontColor").siblings('.coner-color').css("background-color", pageItem.SubFontColor);

            $("#MemberGradeBgColor").val(pageItem.GradeBgColor);
            $("#MemberGradeBgColor").siblings('.coner-color').css("background-color", pageItem.GradeBgColor);

        } else {
            $("#MainFontColor,#AssistFontColor").closest(".row").hide();
        }
        $("#MemberBgColor").val(pageItem.BgColor);
        $("#MemberBgColor").siblings('.coner-color').css("background-color", pageItem.BgColor);
       
        
        if (pageItem.IsSeniorMember != $("#divUserInfo #ShowPayMember").is(":checked")) {
            $("#divUserInfo #ShowPayMember").trigger("click")
        }
        if (pageItem.SeniorMember.Content.length == 0) {
            pageItem.SeniorMember.Content.push({
                Title: "",
                SubTitle: "",
                Attributes: new Array(),
                SubAttributes: new Array(),
                Icon: "",
                LinkType: 1,
                LinkUrl: ""
            });
            pageItem.SeniorMember.Content.push({
                Title: "",
                SubTitle: "",
                Attributes: new Array(),
                SubAttributes: new Array(),
                Icon: "",
                LinkType: 1,
                LinkUrl: ""
            });
        }
        if (pageItem.IsSeniorMember) {
            setPhoto("#payMemberbg", pageItem.SeniorMember.BgPhoto);
            setPhoto("#payMember_leftimg", pageItem.SeniorMember.LeftIcon);
            setColor("#payMemberBgColor", pageItem.SeniorMember.BgColor);
            $(".unpaid .tmpl-title").val(pageItem.SeniorMember.Content[0].Title);
            assignment(pageItem.SeniorMember.Content[0].Attributes, ".unpaid", true);
            $(".unpaid").next().find(".tmpl-subtitle").val(pageItem.SeniorMember.Content[0].SubTitle);
            assignment(pageItem.SeniorMember.Content[0].SubAttributes, ".unpaid", false);
            //$("input[type=radio][name=UnPayMemberLink]").val(pageItem.SeniorMember.Content[0].LinkType);
            setPhoto("#unPayMember_rightimg", pageItem.SeniorMember.Content[0].Icon)
            MpTools.selectRadio("UnPayMemberLink", pageItem.SeniorMember.Content[0].LinkType, true);
            $("#txtUnPayMemberLink").val(pageItem.SeniorMember.Content[0].LinkUrl);
            $(".paid .tmpl-title").val(pageItem.SeniorMember.Content[1].Title);
            assignment(pageItem.SeniorMember.Content[1].Attributes, ".paid", true);
            $(".paid").next().find(".tmpl-subtitle").val(pageItem.SeniorMember.Content[1].SubTitle);
            assignment(pageItem.SeniorMember.Content[1].SubAttributes, ".paid", false);
            MpTools.selectRadio("PayMemberLink", pageItem.SeniorMember.Content[1].LinkType, true);
            //$("input[type=radio][name=PayMemberLink]").val(pageItem.SeniorMember.Content[1].LinkType);
            $("#txtPayMemberLink").val(pageItem.SeniorMember.Content[1].LinkUrl);
            setPhoto("#payMember_rightimg", pageItem.SeniorMember.Content[1].Icon)
        } else {
            MpTools.selectRadio("UnPayMemberLink", 1, true);
            MpTools.selectRadio("PayMemberLink", 1, true);
        }
        //会员信息导航列表
        showEditArea_UserInfoButtonList(pageItem);
    }
    var assignment = function (attrs, id, isMain) {
        for (var i = 0; i < attrs.length; i++) {
            var attr = attrs[i];
            switch (attr.Name) {
                case "font-size":
                    if (isMain) {
                        $(id + " .tmpl-font-size").val(attr.Value);
                    } else {
                        $(id).next().find(".tmpl-font-size").val(attr.Value);
                    }
                    break;
                case "color":
                    if (isMain) {
                        $(id + " .tmpl-color").val(attr.Value);
                        $(id + " .tmpl-color").siblings('.coner-color').find("i").css("background-color", attr.Value);

                    } else {
                        $(id).next().find(".tmpl-color").val(attr.Value);
                        $(id).next().find(".tmpl-color").siblings('.coner-color').find("i").css("background-color", attr.Value);
                    }
                    break;
                case "text-align":
                    if (isMain) {
                        $(id + " .tmpl-text-align").val(attr.Value);
                    } else {
                        $(id).next().find(".tmpl-text-align").val(attr.Value);
                    }
                    break;
                default:
            }
        }
    }
    var valid = function () {
        var pageItemList = Edit.getModel().PageItemList;
        var length = pageItemList.length;
        var pageItem;
        for (i = 0; i < length; i++) {
            if (pageItemList[i].PageAsse != 101) {//非会员信息
                continue;
            }
            pageItem = pageItemList[i];
            if (!pageItem) {
                continue;
            }

            if (pageItem.UserInfoStyle == 2) {//样式2背景图
                if (!pageItem.UserInfoBgPhoto) {
                    App.showTips("请上传会员信息背景图片");
                    Edit.editFunction(null, pageItem._pageItemIndex);
                    return false;
                }
            }
            else if (pageItem.UserInfoStyle == 4) {
                if (!pageItem.ButtonListExt || pageItem.ButtonListExt.length == 0) {
                    App.showTips("请上传会员信息图片");
                    Edit.editFunction(null, pageItem._pageItemIndex);
                    return false;
                }
            } else if (pageItem.UserInfoStyle == 5) {
                if (pageItem.IsSeniorMember) {
                    if (pageItem.SeniorMember.Content[0].Title && pageItem.SeniorMember.Content[0].Title.length > 50) {
                        App.showTips("未开通付费会员标题字数在50字以内");
                        return false;
                    } else if (pageItem.SeniorMember.Content[0].SubTitle && pageItem.SeniorMember.Content[0].SubTitle.length > 50) {
                        App.showTips("未开通付费会员副标题字数在50字以内");
                        return false;
                    } else if (pageItem.SeniorMember.Content[1].Title && pageItem.SeniorMember.Content[1].Title.length > 50) {
                        App.showTips("已开通付费会员标题字数在50字以内");
                        return false;
                    } else if (pageItem.SeniorMember.Content[1].SubTitle && pageItem.SeniorMember.Content[1].SubTitle.length > 50) {
                        App.showTips("已开通付费会员副标题字数在50字以内");
                        return false;
                    }
                }
            }
        }

        return true;
    }

    var handle = function () {
        //userinfo背景图片上传  当UserInfoStyle:1|height为444, 2|height为580
        var pattern_UserInfoBgPhoto = {
            whType: 1,
            width: 750,
            height: 444,
            mb: 4,
        };
        //会员信息背景图片
        GoodPhoto.init($("#goodphoto_UserInfoBgPhoto"), "UserInfoBgPhoto", pattern_UserInfoBgPhoto, function (resJSON) {
            chgUserInfoBgPhoto(App.img_folder + "/" + resJSON.filePath);
        }, function () {
            chgUserInfoBgPhoto("");
        });

        var chgUserInfoBgPhoto = function (photo) {

            var userInfo = getCurPageItem();
            userInfo.UserInfoBgPhoto = photo;
            reflashLeft();
        }

        //扩展按钮列表
        GoodButtons.init($("#goodbuttons_UserInfoButtonListExt"), "UserInfoButtonListExt", {
            pattern: {
                whType: 1,
                width: 750,
                height: 320,
                mb: 4
            },
            updateCallback: function (item, isEdit) {
                if (isEdit) {
                    chgButtonListExt(item);
                }
                else {
                    addButtonListExt(item);
                }
            },
            validCallback: function (item) {
                if (!item.Title) {
                    return "请填写标题";
                }
                if (!item.Photo) {
                    return "请上传图片";
                }
                if (item.SysfunctionRes.success == false && item.SysfunctionRes.CmsType > 0) {
                    return item.SysfunctionRes.err;
                }
                return "";
            },
            delCallback: function (index) {
                delButtonExt(index);
            },
            upCallback: function (index) {
                upButtonExt(index);
            },
            downCallback: function (index) {
                downButtonExt(index);
            }
        });

        var chgButtonListExt = function (item) {
            var userInfo = getCurPageItem();
            var tarButton;
            for (var i in userInfo.ButtonListExt) {
                if (userInfo.ButtonListExt[i].ID == item.ID) {
                    tarButton = userInfo.ButtonListExt[i];
                    break;
                }
            }
            if (!tarButton) {
                return;
            }

            setTargetButton(item, tarButton, true);

            reflashLeft();
        }
        var addButtonListExt = function (item) {
            var userInfo = getCurPageItem();
            if (!userInfo.ButtonListExt) {
                userInfo.ButtonListExt = [];
            }

            var tarButton = {};
            setTargetButton(item, tarButton);
            userInfo.ButtonListExt.push(tarButton);

            reflashLeft();
        }

        var delButtonExt = function (index) {
            var userInfo = getCurPageItem();
            userInfo.ButtonListExt.splice(index, 1);
            reflashLeft();
        }
        var upButtonExt = function (index) {
            var userInfo = getCurPageItem();
            GoodButtonUtil.moveUpItem(userInfo.ButtonListExt, index)
            reflashLeft();
        }
        var downButtonExt = function (index) {
            var userInfo = getCurPageItem();
            GoodButtonUtil.moveDownItem(userInfo.ButtonListExt, index)
            reflashLeft();
        }

        var setTargetButton = function (sourceButton, tarButton, isEdit) {
            if (!isEdit) {
                tarButton.ID = sourceButton.ID;
            }
            tarButton.Name = sourceButton.Title;
            tarButton.Photo = sourceButton.Photo;
            tarButton.PhotoWidth = sourceButton.PhotoWidth;
            tarButton.PhotoHeight = sourceButton.PhotoHeight;

            var res = sourceButton.SysfunctionRes;
            tarButton.SysfunctionRes = res;
            tarButton.ResDesc = res.ResDesc;
            if (res.CmsType == 0) {
                tarButton.SysfunctionResID = 0;
            }
            tarButton.Url = res.Url;
            tarButton.TarOption = res.TarOption;
        }

        $("#payMemberDiv .unpaid").next().find(".col-md-10").addClass("col-md-9");
        $("#payMemberDiv .unpaid").next().find(".col-md-10").removeClass("col-md-10");
        $("#payMemberDiv .paid").next().find(".col-md-10").addClass("col-md-9");
        $("#payMemberDiv .paid").next().find(".col-md-10").removeClass("col-md-10");

        //会员信息样式
        $("#divUserInfoStyle").change(function () {
            var userInfoStyle = $("#divUserInfoStyle [name=UserInfoStyle]:checked").val();
            userInfoStyle = parseInt(userInfoStyle);

            $("#goodphoto_UserInfoBgPhoto").closest(".row").hide();
            $("#divFuncItems_UIButtonList").closest(".row").hide();
            $("#goodbuttons_UserInfoButtonListExt").closest(".row").hide();
            switch (userInfoStyle) {
                case 1:
                case 2:
                    $("#goodphoto_UserInfoBgPhoto").closest(".row").show();
                    $("#divFuncItems_UIButtonList").closest(".row").show();
                    $("#payMemberDiv").hide();
                    $("#hasCardBgDiv").show();
                    $("#FontColor").closest(".row").show();
                    $("#MainFontColor,#AssistFontColor").closest(".row").hide();
                    $(".previewImg").hide();
                    $("#membershipcard_img,#account_img,#MemberGradeBgColor").closest(".row").hide();
                    break;

                case 3://没有背景图 (已废弃)
                    $("#divFuncItems_UIButtonList").closest(".row").show();
                    $("#payMemberDiv").hide();
                    $("#hasCardBgDiv").show();
                    $("#FontColor").closest(".row").show();
                    $("#MainFontColor,#AssistFontColor").closest(".row").hide();
                    $(".previewImg").hide();
                    $("#membershipcard_img,#account_img,#MemberGradeBgColor").closest(".row").hide();
                    break;
                case 4://只有扩展的图片列表 (已废弃)
                    $("#goodbuttons_UserInfoButtonListExt").closest(".row").show();
                    $("#payMemberDiv").hide();
                    $("#hasCardBgDiv").show();
                    $("#FontColor").closest(".row").show();
                    $("#MainFontColor,#AssistFontColor").closest(".row").hide();
                    $(".previewImg").hide();
                    $("#membershipcard_img,#account_img,#MemberGradeBgColor").closest(".row").hide();
                    break;
                case 5:
                    $("#goodphoto_UserInfoBgPhoto").closest(".row").show();
                    $("#divFuncItems_UIButtonList").closest(".row").show();
                    $("#payMemberDiv").show();
                    $("#hasCardBgDiv").hide();
                    $("#FontColor").closest(".row").hide();
                    $("#MainFontColor,#AssistFontColor").closest(".row").show();
                    $(".previewImg").show();
                    $("#membershipcard_img,#account_img,#MemberGradeBgColor").closest(".row").show();
                    break;

                default:
                    break;
            }
            var userInfo = getCurPageItem();
            if (userInfoStyle != 5) {
                for (var i = 0; i < userInfo.ButtonList.length; i++) {
                    if (userInfo.ButtonList[i].ButtonType == 4) {
                        userInfo.ButtonList[i].Display = false;
                        break;
                    }
                }
            }
            if (getIsChangeCurData() && userInfoStyle == 5) {
                for (var i = 0; i < userInfo.ButtonList.length; i++) {
                    if (userInfo.ButtonList[i].ButtonType == 4) {
                        userInfo.ButtonList[i].Display = true;
                        break;
                    }
                }

                userInfo.HasCardBg = false;
                if (userInfo.HasCardBg != $("#HasCardBg").is(":checked")) {
                    $("#HasCardBg").trigger("click")
                }
            }


            //改变图片尺寸
            var height = userInfoStyle == 1 ? 444 : userInfoStyle == 5 ? 290 : 580;
            GoodPhoto.setPattern($("#goodphoto_UserInfoBgPhoto"), {
                whType: 1,
                width: 750,
                height: height,
                mb: 4,
            }, true);

            if (userInfoStyle == 4 && userInfo.ButtonListExt) {
                var tmpButtons = [];
                for (var i in userInfo.ButtonListExt) {
                    var button = userInfo.ButtonListExt[i];
                    tmpButtons.push({
                        ID: button.ID,
                        Title: button.Name,
                        Photo: button.Photo,
                        SysfunctionResID: button.SysfunctionResID,
                        ResDesc: button.ResDesc
                    });
                }
                GoodButtons.setButtons($("#goodbuttons_UserInfoButtonListExt"), tmpButtons);
            }

            if (!getIsChangeCurData()) {
                if (userInfo.IsSeniorMember) {
                    $("#btnContent_Flow").show();
                } else {
                    $("#btnContent_Flow").hide();
                }
                return;
            }
            userInfo.UserInfoStyle = userInfoStyle;
            var templateStyle = userInfoStyle == 1 ? 101 : 102;//样式1模板1，样式2模板2
            var templateUserInfo = Edit.getTemplateUserInfo(templateStyle);
            userInfo.UserInfoBgPhoto = userInfoStyle == 5 ? defaultUserInfoStyleImg : templateUserInfo.UserInfoBgPhoto;
            //设置样式3默认值
            if (userInfoStyle == 5) {

                //if (userInfo.FontColor == "" || userInfo.FontColor == null) {
                    userInfo.FontColor = "rgba(255,255,255,1)";
                   
                    $("#MainFontColor").val(userInfo.FontColor);
                    $("#MainFontColor").siblings('.coner-color').css("background-color", userInfo.FontColor);
                  
                //}

               // if (userInfo.SubFontColor == "" || userInfo.SubFontColor == null) {
                    userInfo.SubFontColor = "rgba(255,255,255,1)";
                    $("#AssistFontColor").val(userInfo.SubFontColor);
                    $("#AssistFontColor").siblings('.coner-color').css("background-color", userInfo.SubFontColor);
               // }
               // if (userInfo.GradeBgColor == "" || userInfo.GradeBgColor == null) {
                    userInfo.GradeBgColor = "rgba(245,166,35,0.2)";
                     $("#MemberGradeBgColor").val(userInfo.GradeBgColor);
                $("#MemberGradeBgColor").siblings('.coner-color').css("background-color", userInfo.GradeBgColor);
                //}
                userInfo.BgColor = "rgba(255,255,255,1)";
                $("#MemberBgColor").val(userInfo.BgColor);
                $("#MemberBgColor").siblings('.coner-color').css("background-color", userInfo.BgColor);

            } else {
                userInfo.FontColor = "";
                setColor("#FontColor", "");

                userInfo.GradeBgColor = "";
                setColor("#MemberGradeBgColor", "");
                userInfo.IsSeniorMember = false;
                if (userInfo.IsSeniorMember != $("#divUserInfo #ShowPayMember").is(":checked")) {
                    $("#divUserInfo #ShowPayMember").trigger("click")
                }
            }
            if (userInfo.IsSeniorMember) {
                $("#btnContent_Flow").show();
            } else {
                $("#btnContent_Flow").hide();
            }
            setPhoto("#goodphoto_UserInfoBgPhoto", userInfo.UserInfoBgPhoto);
            //GoodPhoto.setPhotoValue($("#goodphoto_UserInfoBgPhoto"), { Photo: userInfo.UserInfoBgPhoto });
            showEditArea_UserInfoButtonList(userInfo);
            userInfo.SetUpIcon = userInfoStyle == 5 ? defaultAccountSet : "";
            userInfo.CardIcon = userInfoStyle == 5 ? defaultCard : "";
            setPhoto("#account_img", userInfo.SetUpIcon);
            setPhoto("#membershipcard_img", userInfo.CardIcon);
            reflashLeft();
        });

        //会员信息背景图类型
        $("#HasCardBg").change(function () {
            var hasCardBg = $("#HasCardBg").is(":checked");
            if (hasCardBg) {
                $("#divUserInfoBgType2").show();
            }
            else {
                $("#divUserInfoBgType2").hide();
            }

            if (!getIsChangeCurData()) {
                return;
            }
            var userInfo = getCurPageItem();
            userInfo.HasCardBg = hasCardBg;

            reflashLeft();
        });

        //会员信息按钮显示/隐藏
        $(".userinfo-display-btn").live("click", function () {
            var index = $(this).closest("tr").find("td:first").text() - 1;
            var userInfo = getCurPageItem();
            userInfo.ButtonList[index].Display = !userInfo.ButtonList[index].Display;

            showEditArea_UserInfoButtonList(userInfo);

            reflashLeft();
        });
        $("#noticeMsg").mouseover(function () {
            $("#noticeMsgDiv").css("display", "block");
        }).mouseout(function () {
            $("#noticeMsgDiv").css("display", "none");
        });
        $("#MainFontColor").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var userInfo = getCurPageItem();
            userInfo.FontColor = $(this).val();

            reflashLeft();
        });
        $("#AssistFontColor").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var userInfo = getCurPageItem();
            userInfo.SubFontColor = $(this).val();

            reflashLeft();
        });

        $("#MemberBgColor").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            pageItem.BgColor = $(this).val();
            reflashLeft();
        });
        $("#MemberGradeBgColor").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            pageItem.GradeBgColor = $(this).val();
            reflashLeft();
        });
        $("#payMemberBgColor").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            pageItem.SeniorMember.BgColor = $(this).val();
            reflashLeft();
        })
        //账号设置图标
        GoodPhoto.init($("#account_img"), "accountimg", {
            whType: 1,
            width: 36,
            height: 36,
            mb: 4,
        }, function (resJSON) {
            var photo = App.img_folder + "/" + resJSON.filePath;
            var userInfo = getCurPageItem();
            userInfo.SetUpIcon = photo;
            reflashLeft();
        }, function () {
            var userInfo = getCurPageItem();
            userInfo.SetUpIcon = "";
            reflashLeft();
        });
        //会员卡使用图标
        GoodPhoto.init($("#membershipcard_img"), "membershipcardimg", {
            whType: 1,
            width: 36,
            height: 36,
            mb: 4,
        }, function (resJSON) {
            var photo = App.img_folder + "/" + resJSON.filePath;
            var userInfo = getCurPageItem();
            userInfo.CardIcon = photo;
            reflashLeft();
        }, function () {
            var userInfo = getCurPageItem();
            userInfo.CardIcon = "";
            reflashLeft();
        });
        //付费会员背景图
        GoodPhoto.init($("#payMemberbg"), "payMemberbg", {
            whType: 1,
            width: 750,
            height: 120,
            mb: 4,
        }, function (resJSON) {
            var photo = App.img_folder + "/" + resJSON.filePath;

            var userInfo = getCurPageItem();
            userInfo.SeniorMember.BgPhoto = photo;
            reflashLeft();
        }, function () {
            var userInfo = getCurPageItem();
            userInfo.SeniorMember.BgPhoto = "";
            reflashLeft();
        });
        //付费会员左侧图
        GoodPhoto.init($("#payMember_leftimg"), "payMemberleftimg", {
            whType: 3,
            width: 0,
            height: 50,
            mb: 4,
        }, function (resJSON) {

            var photo = App.img_folder + "/" + resJSON.filePath;
            var userInfo = getCurPageItem();
            var config = GoodPhoto.getPhotoValueExt($("#payMember_leftimg"));
            userInfo.SeniorMember.LeftIcon = photo + "?w=" + config.PhotoWidth + "&h=" + config.PhotoHeight;
            reflashLeft();
        }, function () {
            var userInfo = getCurPageItem();
            userInfo.SeniorMember.LeftIcon = "";
            reflashLeft();
        });

        //已开通付费会员右侧图
        GoodPhoto.init($("#payMember_rightimg"), "payMemberrightimg", {
            whType: 3,
            width: 0,
            height: 50,
            mb: 4,
        }, function (resJSON) {
            var photo = App.img_folder + "/" + resJSON.filePath;

            var userInfo = getCurPageItem();
            var config = GoodPhoto.getPhotoValueExt($("#payMember_rightimg"))
            userInfo.SeniorMember.Content[1].Icon = photo + "?w=" + config.PhotoWidth + "&h=" + config.PhotoHeight;
            reflashLeft();
        }, function () {
            var userInfo = getCurPageItem();
            userInfo.SeniorMember.Content[1].Icon = "";
            reflashLeft();
        });
        //未开通付费会员右侧图
        GoodPhoto.init($("#unPayMember_rightimg"), "unPayMemberrightimg", {
            whType: 3,
            width: 0,
            height: 50,
            mb: 4,
        }, function (resJSON) {
            var photo = App.img_folder + "/" + resJSON.filePath;
            var userInfo = getCurPageItem();
            var config = GoodPhoto.getPhotoValueExt($("#unPayMember_rightimg"))
            userInfo.SeniorMember.Content[0].Icon = photo + "?w=" + config.PhotoWidth + "&h=" + config.PhotoHeight;
            reflashLeft();
        }, function () {
            var userInfo = getCurPageItem();
            userInfo.SeniorMember.Content[0].Icon = "";
            reflashLeft();
        });
        $("#divPayMemberLink").change(function () {
            var userInfo = getCurPageItem();
            var val = $("#divPayMemberLink [name=PayMemberLink]:checked").val();
            if (val == 2)
                $("#txtPayMemberLink").closest(".form-group").show();
            else
                $("#txtPayMemberLink").closest(".form-group").hide();

            userInfo.SeniorMember.Content[1].LinkType = val;
        })
        $("#divUnPayMemberLink").change(function () {
            var val = $("#divUnPayMemberLink [name=UnPayMemberLink]:checked").val();
            var userInfo = getCurPageItem();
            if (val == 2)
                $("#txtUnPayMemberLink").closest(".form-group").show();
            else
                $("#txtUnPayMemberLink").closest(".form-group").hide();

            userInfo.SeniorMember.Content[0].LinkType = val;
        });
        $("#txtPayMemberLink").change(function () {
            var userInfo = getCurPageItem();
            userInfo.SeniorMember.Content[1].LinkUrl = $("#txtPayMemberLink").val();
        });
        $("#txtUnPayMemberLink").change(function () {
            var userInfo = getCurPageItem();
            userInfo.SeniorMember.Content[0].LinkUrl = $("#txtUnPayMemberLink").val();
        })
        $("#divUserInfo").find(".tmpl-title").attr("maxlength", 50).attr("placeholder", "50个字以内");
        $("#divUserInfo").find(".tmpl-subtitle").attr("maxlength", 50).attr("placeholder", "50个字以内");
        $('.tmpl-color').live("keyup", function () {
            if (!$(this).val()) {
                $(this).siblings('.coner-color').find("i").css("background-color", "");
            }
        });

        $('#divUserInfo .colorpicker-component:not(.whole-background)').colorpicker({
            format: 'rgba'
        });

        $("#divUserInfo #ShowPayMember").live("change", function () {

            var pageItem = getCurPageItem();
            if ($("#divUserInfo #ShowPayMember").is(":checked")) {
                pageItem.IsSeniorMember = true;
                $(".paidEditArea,#configBtn").show();
                if (!getIsChangeCurData()) {
                    return;
                }

                //未加入的
                pageItem.SeniorMember.Content[0].Title = "加入超级会员";
                pageItem.SeniorMember.Content[0].SubTitle = "每月XXX元优惠券，每年约省XXX元";
                setAttr(pageItem.SeniorMember.Content[0].Attributes, "font-size", "16px");
                setAttr(pageItem.SeniorMember.Content[0].Attributes, "color", "#ffffff");
                setAttr(pageItem.SeniorMember.Content[0].Attributes, "text-align", "left");
                setAttr(pageItem.SeniorMember.Content[0].SubAttributes, "font-size", "12px");
                setAttr(pageItem.SeniorMember.Content[0].SubAttributes, "color", "#919191");
                setAttr(pageItem.SeniorMember.Content[0].SubAttributes, "text-align", "left");
                $(".unpaid .tmpl-title").val("加入超级会员");
                $(".unpaid .tmpl-font-size").val("16px");
                $(".unpaid .tmpl-color").val("#ffffff");
                setColor(".paid .tmpl-color", "#ffffff");
                $(".unpaid .tmpl-text-align").val("left");
                $(".unpaid").next().find(".tmpl-subtitle").val("每月XXX元优惠券，每年约省XXX元");
                $(".unpaid").next().find(".tmpl-font-size").val("12px");
                $(".unpaid").next().find(".tmpl-color").val("#919191");
                $(".unpaid").next().find(".tmpl-color").siblings('.coner-color').find("i").css("background-color", "#919191");
                $(".unpaid").next().find(".tmpl-text-align").val("left");
                //已加入
                pageItem.SeniorMember.Content[1].Title = "尊敬的超级会员";
                pageItem.SeniorMember.Content[1].SubTitle = "花小积分兑大权益";
                setAttr(pageItem.SeniorMember.Content[1].Attributes, "font-size", "16px");
                setAttr(pageItem.SeniorMember.Content[1].Attributes, "color", "#ffffff");
                setAttr(pageItem.SeniorMember.Content[1].Attributes, "text-align", "left");
                setAttr(pageItem.SeniorMember.Content[1].SubAttributes, "font-size", "12px");
                setAttr(pageItem.SeniorMember.Content[1].SubAttributes, "color", "#919191");
                setAttr(pageItem.SeniorMember.Content[1].SubAttributes, "text-align", "left");
                $(".paid .tmpl-title").val("尊敬的超级会员");
                $(".paid .tmpl-font-size").val("16px");
                $(".paid .tmpl-color").val("#ffffff");
                setColor(".paid .tmpl-color", "#ffffff");
                $(".paid .tmpl-text-align").val("left");
                $(".paid").next().find(".tmpl-subtitle").val("花小积分兑大权益");
                $(".paid").next().find(".tmpl-font-size").val("12px");
                $(".paid").next().find(".tmpl-color").val("#919191");
                $(".paid").next().find(".tmpl-color").siblings('.coner-color').find("i").css("background-color", "#919191");
                $(".paid").next().find(".tmpl-text-align").val("left");
                pageItem.SeniorMember.BgPhoto = "sp_mall/67/gd/66/52-4e88-4a41-aa4f-9f18fb7b10d7.png";
                pageItem.SeniorMember.LeftIcon = "sp_mall/65/gd/65/4a-bc45-40c7-85e7-bcf90267ccf5.png?w=60&h=50";
                pageItem.SeniorMember.Content[0].Icon = "sp_mall/62/g2/64/06-3cc2-44f7-aa27-8d301011f291.png?w=158&h=50";
                pageItem.SeniorMember.Content[1].Icon = "sp_mall/6b/ge/6d/01-253e-4c56-bbc4-22303ed7be0d.png?w=158&h=50";

                setPhoto("#payMemberbg", pageItem.SeniorMember.BgPhoto);
                setPhoto("#payMember_leftimg", pageItem.SeniorMember.LeftIcon);
                setPhoto("#unPayMember_rightimg", pageItem.SeniorMember.Content[0].Icon);
                setPhoto("#payMember_rightimg", pageItem.SeniorMember.Content[1].Icon);
            } else {
                pageItem.IsSeniorMember = false;
                pageItem.SeniorMember.BgPhoto = "";
                pageItem.SeniorMember.LeftIcon = "";
                setPhoto("#payMemberbg", "");
                setPhoto("#payMember_leftimg", "");
                $(".paidEditArea,#configBtn").hide();
            }

            if (pageItem.IsSeniorMember) {
                $("#btnContent_Flow").show();
            } else {
                $("#btnContent_Flow").hide();
            }
            reflashLeft();
        });
        $(".paid .tmpl-title").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            pageItem.SeniorMember.Content[1].Title = $(this).val();
            reflashLeft();
        })
        $(".paid .tmpl-font-size").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[1].Attributes, "font-size", $(this).val());
            reflashLeft();

        });
        $(".paid .tmpl-color").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[1].Attributes, "color", $(this).val());
            reflashLeft();
        });
        $(".paid .tmpl-text-align").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[1].Attributes, "text-align", $(this).val());
            reflashLeft();
        });
        $(".paid").next().find(".tmpl-subtitle").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            pageItem.SeniorMember.Content[1].SubTitle = $(this).val();
            reflashLeft();
        });
        $(".paid").next().find(".tmpl-font-size").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[1].SubAttributes, "font-size", $(this).val());
            reflashLeft();
        });
        $(".paid").next().find(".tmpl-color").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[1].SubAttributes, "color", $(this).val());
            reflashLeft();
        });
        $(".paid").next().find(".tmpl-text-align").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[1].SubAttributes, "text-align", $(this).val());
            reflashLeft();
        });

        $(".unpaid .tmpl-title").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            pageItem.SeniorMember.Content[0].Title = $(this).val();
            reflashLeft();
        })
        $(".unpaid .tmpl-font-size").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[0].Attributes, "font-size", $(this).val());
            reflashLeft();
        });
        $(".unpaid .tmpl-color").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[0].Attributes, "color", $(this).val());
            reflashLeft();
        });
        $(".unpaid .tmpl-text-align").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[0].Attributes, "text-align", $(this).val());
            reflashLeft();
        });
        $(".unpaid").next().find(".tmpl-subtitle").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            pageItem.SeniorMember.Content[0].SubTitle = $(this).val();
            reflashLeft();
        });
        $(".unpaid").next().find(".tmpl-font-size").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[0].SubAttributes, "font-size", $(this).val());
            reflashLeft();
        });
        $(".unpaid").next().find(".tmpl-color").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[0].SubAttributes, "color", $(this).val());
            reflashLeft();
        });
        $(".unpaid").next().find(".tmpl-text-align").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            setAttr(pageItem.SeniorMember.Content[0].SubAttributes, "text-align", $(this).val());
            reflashLeft();
        });
    }

    //展现会员信息导航列表
    var showEditArea_UserInfoButtonList = function (userInfo) {

        $("#divUserInfoButtonList tbody").empty();

        var trTmpl = "<tr><td>{0}</td><td>{1}</td><td>{2}</td></tr>";
        var opTmpl = '<a href="javascript:void(0);" class="btn default btn-xs purple userinfo-display-btn"><i class="icon-edit"></i>显示</a>';
        var btnNames = ["收藏店铺", "新消息", "签到", "积分"];
        $(userInfo.ButtonList).each(function (index, item) {
            if (!(userInfo.UserInfoStyle != 5 && item.ButtonType == 4)) {
                var op = item.Display ? opTmpl : opTmpl.replace("显示", "隐藏");

                var tr = trTmpl.replace("{0}", index + 1);//编号
                tr = tr.replace("{1}", btnNames[index]);//标题
                tr = tr.replace("{2}", op);//操作
                $("#divUserInfoButtonList tbody").append(tr);
            }
        });
    }

    //提取资源。包括选择“无”选项
    function getResItem(item) {
        var resItem = item && item.SysfunctionRes && (item.SysfunctionRes.success == true || item.SysfunctionRes.ID > 0 && item.SysfunctionRes.CmsType == 0) ? item.SysfunctionRes : null;
        return resItem;
    }
    //获取通用行组件要提交的系统功能资源列表。不存在则在数组中存为null。
    function getSysResList(pageItemList) {
        var resList = [];
        var buttonResList = [];

        $(pageItemList).each(function (index, item) {
            if (item.PageAsse != 101) {
                return true;
            }
            if (!item.ButtonListExt) {
                return true;
            }

            $(item.ButtonListExt).each(function (buttonIndex, button) {
                buttonResList = getResItem(button);
                resList = resList.concat(buttonResList);
            });

        });

        return resList;
    }

    var init = function () {
        handle();
    }

    var setColor = function (id, value) {
        $(id).val(value);
        $(id).siblings('.coner-color').find("i").css("background-color", value);
    }
    var setPhoto = function (id, value) {
        GoodPhoto.setPhotoValue($(id), { Photo: value });
    }
    var setAttr = function (attrs, name, value) {
        var isHave = false;
        for (var i = 0; i < attrs.length; i++) {
            if (attrs[i].Name == name) {
                attrs[i].Value = value;
                isHave = true;
                break;
            }
        }
        if (!isHave) {
            attrs.push({ Name: name, Value: value });
        }
    }

    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;

    this.showEditArea_UserInfoButtonList = showEditArea_UserInfoButtonList;
    this.getSysResList = getSysResList;

}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    UserInfo.prototype = new Super();
})();

var UserInfoInstance = new UserInfo();