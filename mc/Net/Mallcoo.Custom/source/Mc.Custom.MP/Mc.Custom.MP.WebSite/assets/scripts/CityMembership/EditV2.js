var EditArticle = function () {
    var form = $('#formInfo');
    //var defaultData = {
    //    categoryId: categoryId, //初始值在页面上
    //    subCategoryIds: subCategoryIDs  //初始值在页面上
    //}

    var SwitchTab = function (target) {
        var refId = $(target).attr("id");
        var opid = "Div" + refId
        if ($(target).is(':checked')) {
            $("div[data-name='" + opid + "']").show();
        }
        else {
            $("div[data-name='" + opid + "']").hide();
        }
    }

    var Initial = function () {
        $('[data-toggle="tooltip"]').tooltip();

        $('#Content').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: 560,
            height: 380,
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });

        $("#IsRewardBonus").change(function () {
            if ($(this).is(':checked')) {

                $('#IsRewardCoupon').val([]).trigger('change');
                $('#IsRewardGame').val([]).trigger('change');

            }
   
        });

        $("#IsRewardCoupon").change(function () {
            if ($(this).is(':checked')) {
                $('#IsRewardBonus').val([]).trigger('change');
                $('#IsRewardGame').val([]).trigger('change');
            }
 
        });

        $("#IsRewardGame").change(function () {
            if ($(this).is(':checked')) {
                $('#IsRewardBonus').val([]).trigger('change');
                $('#IsRewardCoupon').val([]).trigger('change');
            }
        
        });

        //$("#SubCategory").on("change", function (e) {
    
        //})
        //$("#Category").change(function () {
        //    getSubCategory($("#MallID").val(), $(this).val());
        //});


        //头图
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的图片");
                        return false;
                    }
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph) { App.showTips("请上传宽高为1:1的图片"); return false; }//160*160
                        $("#TitleImage_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#TitleImage").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $("#btnPublish").click(function () {
            saveArticle(1);//保存发表
        });

    }


    var InitialForm2 = function () {
        //if ($("#Category").val() == "") {
        //    App.showTips("请选择一级分类");
        //    return false;
        //}
        //if ($("#SubCategory").val() == "") {
        //    App.showTips("请选择二级分类");
        //    return false;
        //}

        if ($("#Title").val() == "") {
            App.showTips("请填写权益标题");
            return false;
        }

        if ($("#TitleImage").val() == "") {
            App.showTips("请权益图片");
            return false;
        }

        if ($("#Content").val() == "") {
            App.showTips("请填写权益详情");
            return false;
        }

        var v_Rank = $("#Rank").val()
        if (v_Rank == "") {
            App.showTips("请填写排序权重");
            return false;
        }
        if (v_Rank.length > 6) {
            App.showTips("请填写排序权重");
            return false;
        }
        if (!Tools.CheckInt(v_Rank)) {
            App.showTips("请填写正整数字");
            return false;
        }

        return true;
    }

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
    }
    //判断是否为空字符或null
   var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }
    var saveArticle = function (status) {

        //验证
        if (!InitialForm2()) {
            return false;
        }
        if (form.validate().form()) {

            var formData = form.serializeObject();
            formData.IsScanQRCode = formData.IsScanQRCode == "on";

            // 奖励积分
            formData.IsRewardBonus = formData.IsRewardBonus == "on";
            if (formData.IsRewardBonus) {
                if (!Tools.isPositiveNum(formData.RewardBonus)) {
                    App.showTips('奖励积分为大于0的正整数!');
                    return;
                }
            }

            // 奖励券
            var checkFlag = true;
            formData.MallID = Menu.mallID;
            formData.IsRewardCoupon = formData.IsRewardCoupon == "on";
            if (formData.IsRewardCoupon) {
                var coupons = $("#tblCoupon tbody tr");
                if (coupons.length == 0) {
                    App.showTips('请选择需要投放的券!');
                    return;
                }
                formData.CouponRuleList = [];
                $.each(coupons, function (index, coupon) {
                    var cobj = {};
                    cobj.RuleID = $.trim($(coupon).find("td:eq(0)").text());
                    cobj.PutID = $.trim($(coupon).find("td:eq(0)").data('putid')) || "0";
                    cobj.Type = $.trim($(coupon).find("td:eq(0)").data('type'));
                    cobj.Name = $.trim($(coupon).find("td:eq(1)").text());
                    cobj.StoreCount = $.trim($(coupon).find("td:eq(2)").text());
                    cobj.StoreOverCount = $.trim($(coupon).find("td:eq(3)").text());

                    // 投放量
                    var putInCount = $(coupon).find("td:eq(4)").data("srcval") || "0";// $(coupon).find("td:eq(4)").find("input").val() || "0";
                    if (parseInt(putInCount) <= 0) {
                        checkFlag = false;
                        App.showTips('券的投放量需大于0!');
                        return false;
                    }

                    cobj.UpdatePutInCount = $(coupon).find("td:eq(4)").data("ucount");
                    cobj.PutInCount = parseInt(putInCount);

                    cobj.RemainCount = $.trim($(coupon).find("td:eq(5)").text());
                    cobj.MallOrShopName = $.trim($(coupon).find("td:eq(6)").text());
                    cobj.IsPwdForVerify = $.trim($(coupon).find("td:eq(7)").text()) == "是" ? true : false;

                    // 投放量
                    var sendCount = $(coupon).find("td:eq(8)").find("input").val() || "0";
                    if (parseInt(sendCount) <= 0) {
                        checkFlag = false;
                        App.showTips('单次发放数量需大于0!');
                        return false;
                    }
                    cobj.RewardCount = parseInt(sendCount);
                    formData.CouponRuleList.push(cobj);
                });
            }
            if (!checkFlag) {
                return;
            }
            // 游戏
            formData.IsRewardGame = formData.IsRewardGame == "on";
            if (formData.IsRewardGame) {
                var games = $("#tblGame tbody tr");
                if (games.length == 0) {
                    App.showTips('请选择需要添加的抽奖活动!');
                    return;
                }
                formData.RewardGameList = [];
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
                    formData.RewardGameList.push(gobj);
                });
            }
            if (!checkFlag) {
                return;
            }
          

            //formData.CategoryID = $("#Category").val();
            //formData.CategoryName = $("#Category option:selected").text();

            //formData.SubCategoryIDs = $("#SubCategory").val();
            //formData.SubCategoryID = $("#SubCategory").val();
            //var scids = $("#SubCategory").val();
            //if (scids != null && scids.length > 0) {
            //    formData.SubCategoryID = scids[0];
            //}
            //var snames = $("#SubCategory").val() ? $("#SubCategory option:selected").text() : "";
            //if (!isNullOrEmpty(snames)) {
            //    snames = snames.replace(/^\s+|\s+$/g, "");
            //    snames = snames.replace(/\s/g, '，')
            //}
            //formData.SubCategoryName = snames;

            formData.Content = window.filterXSSVal(formData.Content);
            //formData.Content = escape(data.Content);
            formData.Status = status;

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            //var postData = {
            //    postData: JSON.stringify(data)
            //};


            $.ajax({
                url: "/CityMembership/SaveMembershipRightV2",
                type: "POST",
                data: formData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                            window.location.href = "/CityMembership/List/?mallID=" + $("#MallID").val() + "&cmid=" + App.getQueryStringByName('cmid') + "&groupID=6";
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });

        }

    }


    //操作多选框
    var doChecked = function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).trigger('click');
        }
    }

    var delPhoto = function (d) {
        $("#" + d + "_img").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#" + d).val("");
    }

    //var getSubCategory = function (mallId, parentId) {
    //    $('#SubCategory').val([]).trigger('change');
    //    $("#SubCategory").html("");
    //    if (!parentId) {   //选择的一级分类是 "待选择"
    //        $("#SubCategory").append("<option value=''>待选择</option>");
    //    }
    //    else {
    //        $.ajax({
    //            url: "/ArticleCategory/GetSubCategory",
    //            type: "POST",
    //            data: { mallId: mallId, parentId: parentId },
    //            success: function (res) {
    //                $("#SubCategory").append("<option value=''>待选择</option>");
    //                if (res.success && res.data.length > 0) {
    //                    $.each(res.data, function (index, item) {
    //                        //$("#SubCategory").append("<option value='" + item.ID + "'>" + item.Title + "</option>");

    //                        if (item.ID == defaultData.subCategoryIds[0]) { //主要处理编辑时：刷新分类仍然选中待编辑的二级分类
    //                            $("#SubCategory").append("<option selected value='" + item.ID + "'>" + item.Title + "</option>");
    //                            $('#SubCategory').val([item.ID]).trigger('change');

    //                        } else {
    //                            $("#SubCategory").append("<option value='" + item.ID + "'>" + item.Title + "</option>");
    //                        }
    //                    });
    //                    //$('#SubCategory').val(defaultData.subCategoryIds).trigger('change');

    //                }
    //            },
    //            error: function () {
    //                App.showTips("获取二级分类列表失败");
    //            }
    //        });
    //    }
    //}



    var SelectCoupon = function (type) {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
            success: function (res) {
                if (type == 1) {
                    $("#hxTitle").data("type", "11").text("新增券");
                } else {
                    $("#hxTitle").data("type", "1").text("新增券");
                }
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
    + "        <td data-type='{{=it.Type}}'>{{=it.ID}}</td>"
    + "                <td>{{=it.Name}}</td>"
    + "                  <td>{{=it.StoreCount}}</td>"
    + "                    <td>{{=it.StoreOverCount}}</td>"
    + "                    <td><input type='text' class='form-control input-inline input-small' onkeyup='EditArticle.CouponCountCheck(this)'> </td>"
    + "                     <td>-</td>"
    + "                     <td>{{=it.MallOrShopName}}</td>"
    + "                     <td>{{=(it.IsPwdForVerify?'否':'是')}}</td>"
    + "             <td><input type='text' class='form-control input-inline input-small' onkeyup='EditArticle.CouponSingleCheck(this)'> </td>"
    + "              <td><a class='btn btn-default green' onclick='EditArticle.deleteCouponRow(this)'>删除</a></td>"
    + "              </tr>"
    + "               {{}}}";
    var addGame = function (lottery) {
        if ($("#hxTitle").data("type") == "2") {
            // 是否已添加
            var isadded = false;
            $.each($("#tblGame tbody tr").find("td:eq(1)"), function (index, item) {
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
            approw += "<td><input type='text' class='form-control input-inline input-small' onkeyup='EditArticle.GameCountCheck(this)'></td>";
            approw += "<td>" + (lottery.Status == 1 ? "正常" : "冻结") + "</td>";
            approw += "<td><a class='btn btn-default green' onclick='EditArticle.deleteCouponRow(this)'>删除</a></td>";
            approw += "</tr>";
            $('#divShowReward').modal('hide');
            $("#tblGame tbody").append(approw);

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
            approw += "<td><input type='text' class='form-control input-inline input-small' onkeyup='EditArticle.GameCountCheck(this)'></td>";
            approw += "<td>" + (lottery.Status == 1 ? "正常" : "冻结") + "</td>";
            approw += "<td><a class='btn btn-default green' onclick='EditArticle.deleteCouponRow(this)'>删除</a></td>";
            approw += "</tr>";
            $('#divShowReward').modal('hide');
            $("#tblGameFriends tbody").append(approw);

        }

    }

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
            // 是否已添加
            var isadded = false;
            $.each($("#tblCoupon tbody tr").find("td:eq(0)"), function (index, item) {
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
            $("#tblCoupon tbody").append(list(selectedCoupon));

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
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            $(target).closest("td").data("srcval", "").data("val", "");
            App.showTips("投放量需为正整数!");
            $(target).closest("tr").find("td:eq(5)").text("");
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(3)").text());
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("投放量不可大于可用数量!");
            $(target).val(canUse);
            $(target).closest("td").data("srcval", canUse).data("val", canUse);
            $(target).closest("tr").find("td:eq(5)").text(canUse);
            return;
        }
        $(target).closest("td").data("srcval", thisUse).data("val", thisUse);
        $(target).closest("tr").find("td:eq(5)").text(thisUse);
    }

    var CouponSingleCheck = function (target) {
        var cval = $(target).val();
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("单次发放数量需为正整数!");
            return;
        }
        //var canUse = parseInt($(target).closest("tr").find("td:eq(4)").find("input").val());
        var canUse = parseInt($(target).closest("tr").find("td:eq(4)").data("val") || "0");

        if (!(canUse > 0)) {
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
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("奖励抽奖机会次数需为正整数!");
            return;
        }
    }

    var SelectGame = function (type) {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl_LotteryMp + "LotteryTemp/selLottery/List?mallid=" + Menu.mallID,
            success: function (res) {
                if (type == 1) {
                    $("#hxTitle").data("type", "21").text("新增抽奖");
                } else {
                    $("#hxTitle").data("type", "2").text("新增抽奖");
                }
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




    //var reloadCategory = function () {
    //    $("#Category").html("");
    //    $.ajax({
    //        url: "/ArticleCategory/GetSubCategory",
    //        type: "POST",
    //        data: { mallId: $("#MallID").val(), parentId: 0 },
    //        success: function (res) {
    //            if (res.success && res.data.length > 0) {
    //                $("#Category").append("<option value=''>待选择</option>");
    //                $("#SubCategory").append("<option value=''>待选择</option>");

    //                $.each(res.data, function (index, item) {
    //                    if (item.ID == defaultData.categoryId) { //主要处理编辑时：刷新分类仍然选中待编辑的一级分类
    //                        $("#Category").append("<option selected value='" + item.ID + "'>" + item.Title + "</option>");
    //                        getSubCategory($("#MallID").val(), item.ID);
    //                    }
    //                    else {
    //                        $("#Category").append("<option value='" + item.ID + "'>" + item.Title + "</option>");
    //                    }
    //                });
    //            } else {
    //                $("#Category").append("<option value=''>待选择</option>");
    //                $("#SubCategory").append("<option value=''>待选择</option>");
    //            }
    //        },
    //        error: function () {
    //            App.showTips("获取一级分类列表失败");
    //        }
    //    });
    //}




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
        if (zf == 'False') {
            count = "-" + count;
        }

        if (parseInt(count) != 0) {
            // 剩余量
            var allCount = parseInt($(updateCountRow).find("span").text());
            if (allCount + parseInt(count) < 0) {
                App.showTips("投放量不能小于0!");
                return;
            }
            var remainCount = parseInt($(updateCountRow).closest("tr").find("td:eq(5)").text());
            newpuCount = newpuCount + parseInt(count);

            $(updateCountRow).closest("td").data("ucount", newpuCount);
            $(updateCountRow).closest("tr").find("td:eq(4)").data("val", parseInt(remainCount + newpuCount));
            $(updateCountRow).find("span").text(parseInt(remainCount + newpuCount));
        }
        updateCountRow = null;
        $("#divUpdatePutIn").modal("hide");
    }


    var ConfirmClose = function () {
        location.href = "/CityMembership/List?mallID=" + Menu.mallID + "&groupID=6" + "&cmid=" + cityMedalID;

    }

    var yulan = function () {
        var val = $(".content-yulan").val()
        var filterval = window.filterXSSVal(val);
        $("#divShow_mobilebox").modal("show").find(".mp-inner").html(filterval);
    }


    return {
        init: function () {
            Initial();
        },
        delPhoto: delPhoto,
        ConfirmClose: ConfirmClose,
        SwitchTab: SwitchTab,
        YuLan: yulan,
        SelectCoupon: SelectCoupon,
        doAddContent: doAddContent,
        deleteCouponRow: deleteCouponRow,
        CouponCountCheck: CouponCountCheck,
        CouponSingleCheck: CouponSingleCheck,
        SelectGame: SelectGame,
        GameCountCheck: GameCountCheck,
        UpdatePutInCount: UpdatePutInCount,
        DoUpdatePutInCount: DoUpdatePutInCount,
    }
}();
