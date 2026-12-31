var Edit = function () {
    var folder = "mc";

    //保存前验证
    var verify = function () {
        var flag = true;
        $(".help-block").each(function () {
            var html = $(this).html();
            if (html != "") {
                flag = false;
                console.log("flag=false");
                return flag;
            }
        });
        return flag;
    }

    var form = $('#form');

    // -----享道出行-----
    var xdcx = {
        postData : function () {
            if (form.validate().form()) {
                var pageContent = $('.form');
                App.blockUI(pageContent, false);

                // 表单数据
                var formData = form.serializeObject();
                //券规则配置
                formData.XDCXConfigSet = {};
                formData.XDCXConfigSet.DayTopType = $("input[name='DayTopType']:checked").val();
                formData.XDCXConfigSet.Amount = $("#Amount").val();
                formData.XDCXConfigSet.ExpireDays = $("#ExpireDays").val();

                formData.XDCXConfigSet.IsShow = formData.IsShow == "on";
                formData.XDCXConfigSet.Photo = formData.Photo;
                formData.XDCXConfigSet.Url = formData.Url;

                var postData = { formData: JSON.stringify(formData) };
                console.log(postData);
                //return true;
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: mpGlobalUtils.createRequestPath("/DiscountManage/XDCXRightsSave"),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res) {
                            App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                                window.location.reload();
                                //location.href = "/ParkExtend/List" + location.search;
                            });
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        App.showTips('保存失败，请重试!');
                    }
                });
            }
        },

        handle: function () {
            //$('#ExpireDays').blur(function () {
            //    var days = $(this).val();
            //    var reg = /^[1-9]{1,}[0-9]{0,}$/;//请输入大于0的整数
            //    if (reg.test(days)) {
            //        //var createDate = new Date(order.CreateTime.replace(/\-/g, "\/"));
            //        var nowDate = new Date();
            //        nowDate.setDate(nowDate.getDate() + days);//15天之内的可以申请
            //        var dateStr = "（截止日期" + nowDate.getFullYear() + "年" + (nowDate.getMonth()+1) + "月" + nowDate.getDate() + "日）";
            //        $("#ExpireDaysStr").text(dateStr);
            //    }
            //});
            //项目补贴显示
          

            App.uploadifive("photoUploadify", "上传", 56, 25, "divPhotoUploadify", folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.err == '') {
                        //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                        var upUrl = App.ImgBaseURL + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            console.log(pw, ph);
                            ////if (pw != 750 || ph != 340) {
                            ////    alert("您上传的图片为" + pw + "px*" + ph + "px，请上传750px*340px图片");
                            ////}
                            //if (pw < 750 || ph < 340) {
                            //    alert("您上传的图片为" + pw + "px*" + ph + "px，请上传不小于750px*340px图片");
                            //}
                            //else {
                                $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                                $("#photo").val(folder + "/" + resJSON.filePath);
                            //}
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            });

            $(document).on("click", '#btnRemovePhoto', function () {
                $("#imgPhoto").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
                $("#photo").val('');
            });


            var error = $('.alert-danger', form);
            var success = $('.alert-success', form);

            form.validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-block', // default input error message class
                focusInvalid: true, // do not focus the last invalid input
                ignore: "",
                rules: {
                    Amount: {
                        //required: true,
                        //digits: true,
                        //min: 0,
                        //number: true,
                        // UseNumberCheck: true,
                        NumberIntCheck: true,
                    },
                    ExpireDays: {
                        //required: true,
                        //digits: true,
                        //min: 0,
                        //number: true,
                        NumberIntCheck: true,
                    },
                },
                messages: {
                    Amount: {
                        //required: "请输入大于0的数字",
                        //digits: "请输入大于0的整数",
                        //min: "请输入大于0的整数",
                        //number: "请输入大于0的数字",
                        // UseNumberCheck: "请输入大于0的整数",
                        NumberIntCheck: "请输入大于0的整数",
                    },
                    ExpireDays: {
                        //required: "请输入大于0的数字",
                        //digits: "请输入大于0的整数",
                        //min: "请输入大于0的整数",
                        //number: "请输入大于0的数字",
                        NumberIntCheck: "请输入大于0的整数",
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

            //jQuery.validator.addMethod("UseNumberCheck", function (value, element) {
            //    var reg = /^[1-9]{1,}[0-9]{0,}$/;//请输入大于0的数字
            //    if ($("input[name='DayTopType']:checked").val() == 0 && value > 0 && !reg.test(value))
            //        return false;
            //    return true;
            //}, "请输入大于0的数字");

            //jQuery.validator.addMethod("NumberCheck", function (value, element) {
            //    var reg = /^(([0-9]+\.[0-9]{1,2})|([1-9]+[0-9]*))$/;//请输入大于0的数字
            //    if (value > 0 && !reg.test(value))
            //        return false;
            //    return true;
            //}, "最多保留2位小数");


            jQuery.validator.addMethod("NumberIntCheck", function (value, element) {
                var szReg = /^[0-9]+$/;
                //var reg = /^[1-9]{1,}[0-9]{0,}$/;//请输入大于0的整数
                if (!szReg.test(value))
                    return false;
                //if ($("input[name='DayTopType']:checked").val() == 1 && !reg.test(value))
                //    return false;
                if ($("input[name='DayTopType']:checked").val() == 1 && value <= 0)
                    return false;
                return true;
            }, "请输入大于0的整数");
        }
    }
    // -----享道出行 end-----

    // -----三里屯-----
    var slt = {
        postData: function () {
            if (form.validate().form()) {
                var pageContent = $('.form');
                App.blockUI(pageContent, false);

                // 表单数据
                var formData = form.serializeObject();
                //券规则配置
                formData.SltConfigSet = {};
                formData.SltConfigSet.UsedTotalDaily = formData.UsedTotalDaily;

                var postData = { formData: JSON.stringify(formData) };
                console.log(postData);
                //return true;
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: mpGlobalUtils.createRequestPath("/DiscountManage/SltRightsSave"),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res) {
                            App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                                window.location.reload();
                                //location.href = "/ParkExtend/List" + location.search;
                            });
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        App.showTips('保存失败，请重试!');
                    }
                });
            }
        },

        handle: function () {
        }
    }
    // -----三里屯 end-----

    // -----太古汇-----
    var tgh = {
        postData: function () {
            if (form.validate().form()) {
                var pageContent = $('.form');

                var cards = [];
                var flag = true;
                $(".card_item").each(function (index,item) {
                    var $this = $(this);
                    var cardGradeID = $this.find("[name='CardGradeID" + (index+1) + "']").val();
                    var cardGradeTitle = $this.find("[name='CardGradeID" + (index + 1) + "'] option:selected").text();
                    var memberTags = $this.find("[name='MemberTags" + (index + 1) + "']").val();
                    var shopConsumptionCount = $this.find("[name='ShopConsumptionCount" + (index + 1) + "']").val();
                    var discountTimeHours = $this.find("[name='DiscountTimeHours" + (index + 1) + "']").val();
                    var discountedAmount = $this.find("[name='DiscountedAmount" + (index + 1) + "']").val();

                    if (cardGradeID == "0") {
                        flag = false;
                        App.showTips("请选择会员卡", 4000);
                        return flag;
                    }
                    var exists = cards.findIndex(function (item, index, arr) {
                        return item.CardGradeID == cardGradeID;
                    })
                    //    if (exists > -1) {
                    //        flag = false;
                    //    App.showTips(cardGradeTitle + ":" + "有重复", 4000);
                    //        return flag;
                    //    }
                        cards.push({
                            CardGradeID: cardGradeID,
                            CardGradeTitle: cardGradeTitle,
                            MemberTags: memberTags,
                            ShopConsumptionCount: shopConsumptionCount,
                            DiscountTimeHours: discountTimeHours,
                        DiscountedAmount: discountedAmount * 100
                        });
                });
                if (!flag) { return false; }

                App.blockUI(pageContent, false);

                // 表单数据
                var formData = form.serializeObject();
                //券规则配置
                formData.TghConfigSet = {};
                formData.TghConfigSet.TghCardSetList = cards;
                formData.TghConfigSet.DayOfTime = $("#dayOfTime").val();

                var postData = { formData: JSON.stringify(formData) };
                console.log(postData);
                //return true;
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: mpGlobalUtils.createRequestPath("/DiscountManage/TghRightsSave"),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res) {
                            App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                                window.location.reload();
                                //location.href = "/ParkExtend/List" + location.search;
                            });
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        App.showTips('保存失败，请重试!');
                    }
                });
            }
        },

        handle: function () {
            $(document).on("click", ".item_ope_add", function () {
                var $this = $(this),
                    $item = $this.closest(".card_add").prev(),
                    indexValue = $item.find(".card_item").length + 1
                   // name = $this.closest(".wrap_item").find(".item_tit").text().replace("：", "")
                ;
                
                var temp = doT.template($("#tghConfig").html());
                var dataInter = {
                    "index": indexValue,
                    "cardConfigList": cardConfigList,
                    //"name_bouns": "name_bouns_" + name + "_" + indexValue,
                    //"name_price": "name_price_" + name + "_" + indexValue,
                    "bonusValue": "",
                    "priceValue": "",
                };
                $item.append(temp(dataInter));
            });

            $(document).on("click", ".item_ope_del", function () {
                var $this = $(this);
                $this.closest(".card_item").remove();
                $(".card_main").find(".card_item").each(function (index, item) {
                    $(item).find(".cardIndex").text((index + 1) + ".会员卡等级：");
                    $(item).find("select").eq(0).attr("name", "CardGradeID" + (index + 1));
                    $(item).find("input").eq(0).attr("name", "MemberTags" + (index + 1));
                    $(item).find("input").eq(1).attr("name", "ShopConsumptionCount" + (index + 1));
                    $(item).find("input").eq(2).attr("name", "DiscountTimeHours" + (index + 1));
                    $(item).find("input").eq(3).attr("name", "DiscountedAmount" + (index + 1));
                })

            })
        }
    }
    // -----太古汇 end-----

    // -----太古汇 券-----
    var tghcoupon = {
        postData: function () {
            if (form.validate().form()) {
                var pageContent = $('.form');

                App.blockUI(pageContent, false);

                // 表单数据
                var formData = form.serializeObject();
                //券规则配置
                formData.TghConfigSet = {};
                formData.TghConfigSet.UsedNumberDailyLimit = $("#usedNumberDailyLimit").val();

                var postData = { formData: JSON.stringify(formData) };
                console.log(postData);
                //return true;
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: mpGlobalUtils.createRequestPath("/DiscountManage/TghCouponRightsSave"),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res) {
                            App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                                window.location.reload();
                                //location.href = "/ParkExtend/List" + location.search;
                            });
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        App.showTips('保存失败，请重试!');
                    }
                });
            }
        },
    }
    // -----太古汇 end-----

    // -----天河城 券-----
    var thccoupon = {
        postData: function () {
            if (form.validate().form()) {
                var pageContent = $('.form');

                App.blockUI(pageContent, false);

                // 表单数据
                var formData = form.serializeObject();
                //券规则配置
                formData.ThcConfigSet = {};
                formData.ThcConfigSet.UsedNumberDailyLimit = $("#usedNumberDailyLimit").val();

                var postData = { formData: JSON.stringify(formData) };
                console.log(postData);
                //return true;
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: mpGlobalUtils.createRequestPath("/DiscountManage/ThcCouponRightsSave"),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res) {
                            App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                                window.location.reload();
                                //location.href = "/ParkExtend/List" + location.search;
                            });
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        App.showTips('保存失败，请重试!');
                    }
                });
            }
        },
    }
    // -----太古汇 end-----

    //初始化数据
    var handleEdit = function () {

        //保存数据
        $(document).on("click", '#btnSave', function () {
            if (!verify()) {
                return;
            }
            //享道出行
            if ((t == 1 && mallName == "") || mallName == "xdcx") {
                xdcx.postData();
            }
            //三里屯
            else if ((t == 2 && mallName == "") || mallName == "slt") {
                slt.postData();
            }
                //太古汇
            else if (mallName == "tgh") {
                tgh.postData();
            }
            else if (mallName == "tghcoupon") {
                tghcoupon.postData();
            }//天河城
            else if (mallName == "thccoupon") {
                thccoupon.postData();
            }
        });

    }

    return {
        init: function () {
            handleEdit();
            xdcx.handle();
            tgh.handle();

        }
    };
}();