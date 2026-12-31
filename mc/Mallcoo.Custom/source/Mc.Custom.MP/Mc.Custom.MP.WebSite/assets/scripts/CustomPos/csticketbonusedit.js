var Edit = function () {

    let save = function () {
        let f = $($(this).parents("form"))
        let isok = true;
        //$.each($("form"), function (index, f) {
        $(f).find("#CardNoMobile").blur();
        if (!$(f).validate().form()) {
            isok = false
        } else {
            var amount = $(f).find("#Amount").val();
            if (amount >= 100000) {
                if (confirm(`积分的消费金额较大，确认要继续吗？`)) {
                    isok = true;
                } else {
                    isok = false;
                }
            }
        }
        //})
        if (isok) {
            $(f).find(".delbtn").addClass("display-hide")
            postData(f);
        }
    }

    let UnionGift = [], selectActivity = [],arryData = [];
    var temporaryCardno = 0;
    let UnionNo = 0;
    let indexNum = 100;
    var navigatorDevice;
    var constraints = {
        video: { width: 4000 },
        audio: false
    };

    let initShopSelect2 = function (selecter) {
        selecter.select2({
            placeholder: "商户名/快速查询号",
            minimumInputLength: 1,
            multiple: false,
            ajax: {
                type: "POST",
                url: "/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallId: $("#MallID").val(),
                        name: term,
                        limit: 10
                    };
                },
                results: function (data, page) {
                    return {
                        results: data.shops
                    };
                }
            },
            id: function (obj) {
                return obj.ID;
            },
            formatResult: function (shop) {
                var markup = "<table class='movie-result'><tr>";

                if (shop.Logo !== "" && shop.Logo !== null && shop.Logo !== undefined) {
                    markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
                } else {
                    markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                }

                if (shop.Block != null && shop.Block != "") {
                    block = shop.Block + "/";
                }
                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + shop.Name + "</h5>";
                markup += "</td></tr></table>"

                return markup;
            },
            formatSelection: function (shop) {
                $(this.element[0]).next().val(shop.Name)
                return shop.Name;
            },
            dropdownCssClass: "bigdrop",
            escapeMarkup: function (m) {
                return m;
            }
        });
    }

    let initinputmask = function (selecter, options) {
        selecter.inputmask("datetime", options);
    }

    let initFormValidate = function (selecter) {
        var error = $('.alert-danger', selecter);
        var success = $('.alert-success', selecter);
        let rules = {
            TradeDate: {
                required: true,
                MaskDate: true
            },
            TradeTime: {
                required: true,
                MaskDate: true
            },
            CardNoMobile: {
                required: true,
                MaskDate: true
            },
            Amount: {
                required: true,
                //number: true,
                isFloatGteZero: true,
                maxlength: 9,
                max: 10000000
            },
            ShopName: {
                required: true,
            },
            Desc: {
                maxlength: 30
            }
        }
        let messages = {
            TradeDate: {
                required: "请输入消费日期",
                MaskDate: "日期格式不正确"
            },
            TradeTime: {
                required: "请输入消费时间",
                MaskDate: "时间格式不正确"
            },
            CardNoMobile: {
                required: function () {
                    selecter.find("#lab_CardNo").text('');
                    selecter.find("#lab_Mobile").text('');
                    selecter.find("#lab_MallCardLevel").text('');
                    selecter.find("#lab_MallCardBonus").text('');
                    selecter.find("#lab_CreateTime").text('');
                    selecter.find("#lab_ApplyTime").text('');
                    selecter.find("#lab_MallCardDetail").unbind("click");
                    selecter.find("#divMallCardInfo").hide();
                    return "请输入会员卡号/手机号";
                },
            },
            ShopName: {
                required: "请输入商户名称"
            },
            Amount: {
                required: "请输入消费金额",
                //number: "请输入合法数字",
                isFloatGteZero: "请输入大于0的值",
                maxlength: "最多输入9位",
                max: "最大输入1000万"
            },
            Desc: {
                maxlength: "三十个汉字以内"
            }
        }
        if ($("#MallID").val() == "10237") {
            rules["SerialNo"] = {
                required: true
            }
            messages["SerialNo"] = {
                required: "请输入交易流水号"}
        }

        selecter.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: rules,

            messages: messages,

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
    }

    let createSimg = function (parentele, baseUrl) {
        let src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(baseUrl, 1080, 1);
        let imagstemp = $("#tempimages").clone();
        imagstemp.css("display", "")
        imagstemp.find("img").attr("src", src)
        imagstemp.find(".closeimg").click(function () {
            let listimages = $(this).parents(".con-left").find("#csTicketPhoto").data("list")
            if (listimages && listimages.length > 0) {
                listimages.forEach((ele, index) => {
                    if (ele === baseUrl) {
                        listimages.splice(index, 1)
                    }
                });
            }
            if (listimages.length > 0) {
                if ($(this).parents(".con-left").find("#imageSrc").attr("src").indexOf(baseUrl[0]) >= 0) {
                    $(this).parents(".con-left").find("#imageSrc").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(listimages[0], 1080, 1))
                }
            } else {
                $(this).parents(".con-left").find("#imageSrc").attr("src", "")
            }
            $(this).parent().remove();
        });
        imagstemp.click(function () {
            $(this).parents(".con-left").find("#imageSrc").attr("src", src)
        })
        parentele.find(".allImgs").append(imagstemp)
    }
    function validFieldPromotionType(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择优惠类型" } });
    }
    function validFieldPromotionAmount(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, isFloatGteZero: true, maxlength: 9, max: 10000000, messages: { required: "请填写优惠金额", isFloatGteZero: "请输入大于0的值", maxlength: "最多输入9位", max: "最大输入1000万" } });
    }
    function validFieldPayAmount(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, isFloatAndZero: true, maxlength: 9, max: 10000000, messages: { required: "请填写支付金额", isFloatAndZero: "请输入大于等于0的值", maxlength: "最多输入9位", max: "最大输入1000万" } });
    }
    //添加规则
    function validFieldPayType(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择支付方式" } });
    }
    //删除消费优惠明细
    var delConsumePayDetail = function (obj) {
        $(obj).closest("tr").remove();
    }

    //添加消费优惠详情
    let addConsumePromotionDetail = function () {
        var newRowID = indexNum = indexNum + 1;
        var promotionType_newRowID = "PromotionType_" + newRowID;
        var promotionDesc_newRowID = "PromotionDesc_" + newRowID;
        var promotionAmount_newRowID = "PromotionAmount_" + newRowID;
        var thtml = '<tr name="yesData"><td><div class="form-group" style="margin:0;"><select name="' + promotionType_newRowID + '" class="form-control"><option value="">请选择</option>';
        thtml += $("#consPromotionType").val();
        thtml += '</select ></div></td ><td><div class="form-group" style="margin:0;"><input type="text" name="' + promotionDesc_newRowID + '" class="form-control"></div></td><td><div class="form-group" style="margin:0;"><input type="text" maxlength="9" name="' + promotionAmount_newRowID + '" class="form-control"></div></td><td>';
        thtml += '<a href="javascript:void(0);" class="btn default btn-xs black" onclick="Edit.delConsumePayDetail(this);"><i class="icon-trash"></i>删除 </a></td></tr>';

        $("#divConsumePromotionDetail tbody").append(thtml);

        var addtr = $('#divConsumePromotionDetail tbody').find("tr[name='yesData']:last");
        //初始化验证
        validFieldPromotionType($(addtr).find("td:eq(0)").find("[name='" + promotionType_newRowID + "']"));
        validFieldPromotionAmount($(addtr).find("td:eq(2)").find("[name='" + promotionAmount_newRowID + "']"));
    };

    //添加消费支付详情
    let addConsumePayDetail = function () {
        var newRowID = indexNum = indexNum + 1;
        var payType_newRowID = "PayType_" + newRowID;
        var payNo_newRowID = "PayNo_" + newRowID;
        var payAmount_newRowID = "PayAmount_" + newRowID;
        var thtml = '<tr name="yesData"><td><div class="form-group" style="margin:0;"><select name="' + payType_newRowID + '" class="form-control"><option value="">请选择</option>';
        thtml += $("#consPayType").val();
        thtml += '</select ></div></td ><td><div class="form-group" style="margin:0;"><input type="text" name="' + payNo_newRowID + '" class="form-control"></div></td><td><div class="form-group" style="margin:0;"><input type="text" maxlength="9" name="' + payAmount_newRowID + '" class="form-control"></div></td><td>';
        thtml += '<a href="javascript:void(0);" class="btn default btn-xs black" onclick="Edit.delConsumePayDetail(this);"><i class="icon-trash"></i>删除 </a></td></tr>';

        $("#divConsumePayDetail tbody").append(thtml);

        var addtr = $('#divConsumePayDetail tbody').find("tr[name='yesData']:last");
        //初始化验证
        validFieldPayType($(addtr).find("td:eq(0)").find("[name='" + payType_newRowID + "']"));
        validFieldPayAmount($(addtr).find("td:eq(2)").find("[name='" + payAmount_newRowID + "']"));
    };

    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }

    function RefreshStatus(UnionNo) {
        let refresh = function () {
            $.ajax({
                url: "/CustomPos/RefreshStatus?UnionNo=" + UnionNo + "&mallid=" + $("#MallID").val(),    //请求的url地址
                dataType: "json",   //返回格式为json
                contentType: "application/json",
                type: "POST",   //请求方式
                success: function (res) {
                    if (!res.Result) {
                        Interval = setTimeout(refresh, 300);
                    } else {
                        $("#btnAdd").show();
                        $("#unionSome").show();
                        $("#btnRedeemgifts").attr("disabled", false);
                        clearTimeout(Interval)
                    }
                },
                error: function (res) {
                    //请求出错处理
                    App.unblockUI(pageContent);
                    App.showTips('处理失败，请重试!');
                }
            });
        }
        var Interval = setTimeout(refresh, 300);

    }

    //新增、编辑
    var postData = function (f) {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        //$.each(pageContent, function (index, f) {
           let formdata = $(f).serializeObject()
            formdata.IsDefaultPosNo = getIsDefaultPosNo();
            formdata.TradeTime = formdata.TradeDate + " " + formdata.TradeTime;
            formdata.MallID = $("#MallID").val()
            formdata.UID = formdata.UserID
            formdata.CsTicketPhotos = $(f).find("#csTicketPhoto").data("list")

            var consumePayList = [];
            $.each($(f).find("#divConsumePayDetail tbody tr[name='yesData']"), function (i, value) {
                consumePayList.push({
                    PayType: $(value).find("td:eq(0) select").val(),
                    PayNo: $(value).find("td:eq(1) input").val(),
                    Amount: $(value).find("td:eq(2) input").val(),
                });
            });


            var promotionAmountSum = 0;
            var consumePromotionList = [];
            $.each($(f).find("#divConsumePromotionDetail tbody tr[name='yesData']"), function (i, value) {
                promotionAmountSum += parseInt($(value).find("td:eq(2) input").val());
                consumePromotionList.push({
                    PromotionType: $(value).find("td:eq(0) select").val(),
                    Desc: $(value).find("td:eq(1) input").val(),
                    Amount: $(value).find("td:eq(2) input").val(),
                });
            });
            if (isNullOrEmpty(formdata.PromotionTotalAmount) || formdata.PromotionTotalAmount == "0" || formdata.PromotionTotalAmount == undefined) {
                formdata.PromotionTotalAmount = promotionAmountSum;
            }

            formdata.ConsumePayList = consumePayList;
        formdata.ConsumePromotionList = consumePromotionList;
        formdata.UnionNo = UnionNo
        if (App.getQueryStringByName('IsDefaultPosNo') == "True" && !formdata.DeviceID) {
            App.unblockUI(pageContent);
            App.showTips('换礼消费时POS机号不能为空');
            return;
        }
        //})
        $(f).find("#btnSave").attr("disabled", true);
        $.ajax({
            url: "/CustomPos/DoCsTicketBonusEdit",    //请求的url地址
            dataType: "json",   //返回格式为json
            contentType: "application/json",
            data: JSON.stringify(formdata),    //参数值
            type: "POST",   //请求方式
            success: function (res) {
                //请求成功时处理
                if (res.success == true) {
                    $(".closeimg").hide()
                    UnionNo = res.Item1;
                    RefreshStatus(UnionNo);
                    $("#thenUserid").val(formdata.UID)
                    $(".snapBtn2").attr("disabled", true);
                    $(".snapBtn2").css("background-color", "#c8c8c8")
                    $(f).find(".CancelRelationbtn").removeClass("display-hide")
                    $(f).data("dataid", res.id)
                    App.unblockUI(pageContent);
                    App.showTips('处理成功!');
                } else {
                    App.unblockUI(pageContent);
                    App.showTips(res.err);
                    $("#btnSave").attr("disabled", false);
                }
            },
            error: function (res) {
                //请求出错处理
                $("#btnSave").attr("disabled", false);
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }

    var handleEdit = function () {
        try {
            navigatorDevice = navigator.mediaDevices.enumerateDevices();
        }
        catch (e) {
            console.info(e)
        }

        if (navigatorDevice) {
            navigatorDevice.then(function (devices) {
                if (devices) {
                    var medias = []
                    devices.forEach(function (v, i) {
                        if (v.kind == 'videoinput') {
                            medias.push(v)
                        }
                    });
                    //if (medias.length == 0) {
                    //    $("#snapBtn").hide();
                    //    $("#snapBtn2").hide();
                    //    $(".snapBtn").css('left', '40%')
                    //}

                    var videoList = document.getElementById('videoList')
                    for (var i = 0; i < medias.length; i++) {
                        var list = document.createElement("li")
                        var names = medias[i].label.split(" ")
                        list.setAttribute("deviceId", medias[i].deviceId)
                        list.setAttribute("onclick", 'checkfunc(this)')
                        list.innerHTML = names[0]
                        videoList.appendChild(list)
                    }
                }
            });
        }

        let additems = function () {
            let subitem = $(".subItem").first().clone();
            ClearSubItem(subitem)
            $(".form-body").append(subitem)

            $("#btnRedeemgifts").attr("disabled", "disabled");
            $(".btnAdd").hide();
            $("#unionSome").hide();
        }

        $(".btnAdd").click(additems)

        initFormValidate($("form"))

        $("#Amount").inputmask("decimal", { digits: 2, allowMinus: false });

        $("#btnRedeemgifts").attr("disabled", true);

        // 判断浮点数value是否大于0
        jQuery.validator.addMethod("isFloatGteZero", function (value, element) {
            value = parseFloat(value);
            return this.optional(element) || value > 0;
        }, "请输入大于0的值");
        // 判断浮点数value是否大于等于0
        jQuery.validator.addMethod("isFloatAndZero", function (value, element) {
            value = parseFloat(value);
            return this.optional(element) || value >= 0;
        }, "请输入大于等于0的值");

        jQuery.validator.addMethod("MaskDate", function (value, element) {
            return value.indexOf("_") <= 0;
        }, "格式不正确");

        $('#CardNoMobile').focus();
        //商家列表
        initShopSelect2($("#ShopID"));
        $('#Redeemgifts').on('show.bs.modal', function () {
            loadarryData(function () {
                $("#txtActivity").select2("val", " ");
                $("#txtRedeemgifts").select2("val", " ");
                if ($('#remark').is(':checked')) {
                    $('#remark').attr("checked", 'false')
                }
                $.ajax({
                    type: "POST",
                    data: { MallID: $("#MallID").val() },
                    url: "/CustomPos/ITCGiftUnionActivities",
                    success: function (res1) {
                        if (res1.Success) {
                            UnionGift = res1.Data
                        }
                    },
                    error: function (res) {
                    }
                });
            })
        });

        $("#UserPosTicketBonus #CheckAll").click(function () {
            if ($(this).attr("checked")) {
                $("#UserPosTicketBonus tbody input[type='checkbox']").attr("checked", "checked")
            } else {
                $("#UserPosTicketBonus tbody input[type='checkbox']").removeAttr("checked")
            }
        })

        $("#btnunionSome").click(function () {
            ids = [];
            $("#UserPosTicketBonus tbody tr").each(function (index, ele) {
                if ($(ele).find("input[type='checkbox']").attr("checked")) {
                    ids.push($(ele).find("input[type='checkbox']").data("id"))
                }
            });
            $.ajax({
                type: "POST",
                data: { unionId: UnionNo, ids:ids },
                url: "/CustomPos/UpUnionNo",
                success: function (res) {
                    $('#unionSomeModal').modal('hide')
                    App.showTips('关联成功');

                },
                error: function (res) {
                    App.showTips('处理失败，请重试!');
                }
            });
        })

        $("#btnNew").click(function () {
            $('#unionSomeModal').modal('hide')
            additems()
            //document.location = Menu.siteUrl + "/CustomPos/CsTicketBonusEdit?mallID=" + $("#MallID").val() + "&uid=" + $("#thenUserid").val() + "&IsDefaultPosNo=" + App.getQueryStringByName("IsDefaultPosNo") +"&groupID=6"
        })

        $('#unionSomeModal').on('show.bs.modal', function (obj) {
            $.ajax({
                type: "POST",
                data: { mallid: $("#MallID").val(), Uid: $("#thenUserid").val(), noshowUnionId: UnionNo },
                url: "/CustomPos/UserCsTicketBonusList",
                success: function (res) {
                    let html = "";
                    res.forEach(x => {
                        if (UnionNo == x.UnionNo) {
                            html += `<tr class='checkeds'><td> 已关联</td><td>${x.CardNo}</td><td>${x.Amount}</td><td>${x.ShopName}</td><td>${x.StrApprovedTime}</td></tr >`

                        } else {
                            html += `<tr><td> <input type='checkbox' data-id=${x.ID}></td><td>${x.CardNo}</td><td>${x.Amount}</td><td>${x.ShopName}</td><td>${x.StrApprovedTime}</td></tr >`
                        }
                    });
                    $("#UserPosTicketBonus tbody").html(html);
                },
                error: function (res) {
                    App.showTips('处理失败，请重试!');
                }
            });
        });

        $("#txtActivity").select2({
            placeholder: "请选择活动",
            tags: function () {
                let temp = []
                arryData.filter(function (item) { return item.Type == 0 }).forEach(item => {
                    temp.push({ id: item.ID, text: item.Name })
                })
                return temp
            },
            formatSelection: function (shop) {
                return shop.text;
            },
        });

        $('#txtActivity').on("change", function (e) {
            if (e.added) {
                selectActivity.push(e.added)
            } else if (e.removed) {
                selectActivity.forEach((x, index) => {
                    if (x.id == e.removed.id) {
                        delete selectActivity[index]
                    }
                })
            }
            $("#txtRedeemgifts").select2("val", "");
        });

        $("#txtRedeemgifts").select2({
            placeholder: "请选择礼品",
            tags: function () {
                let tempUnionGift = []
                $("#txtActivity").select2("val").forEach(x => {
                    UnionGift.forEach(k => {
                        if (k.ActivityId == x) {
                            k.GiftId.forEach(j => {
                                tempUnionGift.push(j)
                            })
                        }
                    })
                })
                let temp = []
                arryData.filter(function (item) {
                    return (item.Type == 1 && tempUnionGift.indexOf(item.ID) >= 0)
                }).forEach(item => {
                    if ($("#txtRedeemgifts").val().indexOf(item.Name.trim()) == -1) {
                        //temp.push(item.Name.trim())
                        temp.push({ "id": item.ID, "text": item.Name.trim() })
                    }
                })
                return temp
            },
            formatSelection: function (shop) {
                return shop.text;
            }
        });
        $("#txtRedeemgifts").on("change", function (e) {
            if (e.added) {
                let count = 0
                while (true) {
                    count = prompt("请输入赠送礼品数:", "1");
                    if (isNaN(Number(count)) || Number(count) <= 0) {
                        continue
                    }
                    break;
                }
                $(e.currentTarget).select2({
                    tags: function () {
                        let tempUnionGift = []
                        $("#txtActivity").select2("val").forEach(x => {
                            UnionGift.forEach(k => {
                                if (k.ActivityId == x) {
                                    k.GiftId.forEach(j => {
                                        tempUnionGift.push(j)
                                    })
                                }
                            })
                        })
                        let temp = []
                        arryData.filter(function (item) {
                            return (item.Type == 1 && tempUnionGift.indexOf(item.ID) >= 0)
                        }).
                            forEach(item => {
                                if ($("#txtRedeemgifts").val().indexOf(item.Name.trim()) == -1) {
                                    if (e.added.id == item.ID) {
                                        item.count = count
                                    }
                                    let d = { "id": item.ID, "text": item.Name, "count": item.count }
                                    temp.push(d)
                                }
                            })
                        temp.find(x => x.id == e.added.id).count = count
                        return temp
                    },
                    formatSelection: function (shop) {
                        return `${shop.text}【${shop.count}】`;
                    }
                })
            }
        })
        //通过
        $('#btnSave').click(save);
        //兑换礼品

        $("#btnSaveRedeemgifts").click(function () {
            $(".CancelRelationbtn").hide()
            let Giftdetails = $("#txtRedeemgifts").val();
            let giftIds = $("#txtRedeemgifts").select2("val");
            let mallId = $("#MallID").val();
            let ActivityName = ""
            selectActivity.forEach(x => {
                if (x) {
                    ActivityName += x.text + ","
                }
            })
            ActivityName = ActivityName.substr(0, ActivityName.length - 1)
            if (ActivityName.trim() == "") {
                App.showTips('请选择活动');
                return;
            }
            if (Giftdetails.trim() == "") {
                App.showTips('请选择礼品信息');
                return;
            }
            if (!UnionNo) {
                App.showTips('未选择小票！');
                return;
            }
            if (!mallId) {
                App.showTips('商场id不能为空！');
                return;
            }
            $("#btnRedeemgifts").attr("disabled", true);
            $.ajax({
                type: "POST",
                data: { id: 0, UnionNo: UnionNo, Giftdetails: Giftdetails, mallId: mallId, ActivityName: ActivityName, giftIds: arryData.filter(x => giftIds.indexOf(x.ID) != -1).map(x => { return { "id": x.ID, "count": x.count } }), ActivityIds: selectActivity.map(x => x.id) },
                url: "/CustomPos/RedeemGifts",
                success: function (res) {
                    if (res.success) {
                        App.showTips('处理成功!');
                        setTimeout(() => {
                            window.location.reload();
                        }, 1000)
                    } else {
                        App.showTips(res.msg);
                    }
                },
                error: function (res) {
                    $("#btnRedeemgifts").attr("disabled", false);
                    App.showTips('处理失败，请重试!');
                }
            });
        });

        $("#btnback").click(function () {
            window.location.href = "/CustomPos/CsTicketBonusList" + "?mallID=" + $("#MallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
        });

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNoMobile").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
            $("#CardNoMobile").blur();
        }

        if ($("#CardNoMobile").val() != "") {
            $("#CardNoMobile").blur();
        }
        initinputmask($("#TradeDate"), {
            inputFormat: "yyyy-mm-dd",
            outputFormat: "yyyy-mm-dd",
            inputEventOnly: false,
            placeholder: '___ __ __',
            oncomplete: function () {
                $(this).parent().next().find("input").focus()
            }
        })

        initinputmask($("#TradeTime"), {
            inputFormat: "HH:MM:ss",
            outputFormat: "HH:MM:ss",
            inputEventOnly: false,
            placeholder: '__ __ 000'
        })
        $("#btnIsShowDetail").click(function () {
            var isShow = $(this).attr("data-IsShow");
            if (isShow == "true") {
                $(this).attr("data-IsShow", false);
                $(this).find("i").removeClass("icon-arrow-up").addClass("icon-arrow-down");
                $(this).find("span").text("展开详细字段");
                $("#divPayPromotionDetail").attr("style", "display:none");
                $.cookie('_CsTicketDetailShow', 'false', { expires: $CookieExpiresDays, path: $CookieCommonDomain });

            } else {
                $(this).attr("data-IsShow", true);
                $(this).find("i").removeClass("icon-arrow-down").addClass("icon-arrow-up");
                $(this).find("span").text("收起详细字段");
                $("#divPayPromotionDetail").attr("style", "display:block");
                $.cookie('_CsTicketDetailShow', 'true', { expires: $CookieExpiresDays, path: $CookieCommonDomain });
            }
        });
        var detailShow = $.cookie("_CsTicketDetailShow");
        if (!isNullOrEmpty(detailShow) && detailShow == "true") {
            $("#btnIsShowDetail").attr("data-IsShow", true);
            $("#btnIsShowDetail").find("i").removeClass("icon-arrow-down").addClass("icon-arrow-up");
            $("#btnIsShowDetail").find("span").text("收起详细字段");
            $("#divPayPromotionDetail").attr("style", "display:block");
        }
    }

    let ClearSubItem = function (subitem) {
        subitem.find(".delbtn").removeClass("display-hide")
        $.each(subitem.find("input,textarea"), function (index, ele) {
            if (ele.id != "TradeDate" && ele.id != "DeviceID" && ele.id != "CardNoMobile") {
                $(ele).val("")
            }
        })
        subitem.find("#divSpan div").remove()
        subitem.find("#CardNoMobile").blur();
        //subitem.find("#CardNoMobile").val("ITC0000")
        subitem.find(".con-left #imageSrc").attr("src", "");
        subitem.find(".itemImg ").remove()
        initShopSelect2(subitem.find("#ShopID"));
        subitem.find("#divMallCardInfo .form-group div:eq(0) div div:eq(0) #lab_CardNo").text("")
        subitem.find("#divMallCardInfo .form-group div:eq(0) div div").not(":eq(0)").find("label:eq(1)").text("")
        subitem.find("#divMallCardInfo").hide();
        initinputmask(subitem.find("#TradeDate"), {
            inputFormat: "yyyy-mm-dd",
            outputFormat: "yyyy-mm-dd",
            inputEventOnly: false,
            placeholder: '___ __ __',
            oncomplete: function () {
                $(this).parent().next().find("input").focus()
            }
        })

        initinputmask(subitem.find("#TradeTime"), {
            inputFormat: "HH:MM:ss",
            outputFormat: "HH:MM:ss",
            inputEventOnly: false,
            placeholder: '__ __ 000'
        })

        subitem.find("#btnIsShowDetail").click(function () {
            var isShow = $(this).attr("data-IsShow");
            if (isShow == "true") {
                $(this).attr("data-IsShow", false);
                $(this).find("i").removeClass("icon-arrow-up").addClass("icon-arrow-down");
                $(this).find("span").text("展开详细字段");
                $("#divPayPromotionDetail").attr("style", "display:none");
                $.cookie('_CsTicketDetailShow', 'false', $CookieExpiresDays, '', $CookieCommonDomain);

            } else {
                $(this).attr("data-IsShow", true);
                $(this).find("i").removeClass("icon-arrow-down").addClass("icon-arrow-up");
                $(this).find("span").text("收起详细字段");
                $("#divPayPromotionDetail").attr("style", "display:block");
                $.cookie('_CsTicketDetailShow', 'true', $CookieExpiresDays, '', $CookieCommonDomain);
            }
        });

        initFormValidate(subitem.find("form"))

        subitem.find("#btnSave").attr("disabled", false);
        subitem.find(".CancelRelationbtn").addClass("display-hide");

        subitem.find(".snapBtn2").attr("disabled", false);
        subitem.find(".snapBtn2").css("background-color", "#3598dc")

        subitem.find('#btnSave').click(save);

    }

    var DeleteItem = function (obj) {
        $(obj).parents(".subItem").remove();
        RefreshStatus(UnionNo);
    }

    var CardNoMobileblur = function (obj) {
        let subItem = $(obj).parents(".subItem")
        $(obj).val($(obj).val().replace(/\s+/g, ""));
        if ($(obj).valid() == false) {
            subItem.find("#lab_CardNo").text('');
            subItem.find("#lab_Mobile").text('');
            subItem.find("#lab_UserName").text('');
            subItem.find("#lab_MallCardBonus").text('');
            subItem.find("#lab_CreateTime").text('');
            subItem.find("#lab_ApplyTime").text('');
            subItem.find("#lab_MallCardDetail").unbind("click");
            subItem.find("#divMallCardInfo").hide();
            return;
        }
        $.ajax({
            type: "POST",
            data: "cardNoMobile=" + $(obj).val() + "&mallId=" + $("#MallID").val(),
            url: "/Service/CheckUserBonusAdd",
            success: function (res) {
                if (res.success == false) {
                    var gotoUrl = "/Member/MallMemberEdit?mallID=" + $("#MallID").val();
                    if (Menu.crmType == 3) {
                        gotoUrl = SiteDomain_CRMMp + gotoUrl;
                    }
                    var str = '<a style="color:blue;margin-left:15px;" target="_blank" href="' + gotoUrl + '">去新增会员</a>';
                    subItem.find("#UserID").closest('.form-group').addClass('has-error');
                    subItem.find("#UserID").closest('.form-group').find('.help-block').html(res.err + str);
                    subItem.find("#UserID").val("");
                    subItem.find("#lab_CardNo").text('');
                    subItem.find("#lab_Mobile").text('');
                    subItem.find("#lab_UserName").text('');
                    subItem.find("#lab_MallCardBonus").text('');
                    subItem.find("#lab_CreateTime").text('');
                    subItem.find("#lab_ApplyTime").text('');
                    subItem.find("#lab_MallCardDetail").unbind("click");
                    subItem.find("#divMallCardInfo").hide();
                }
                else {
                    subItem.find("#UserID").val(res.userID);

                    subItem.find("#lab_CardNo").text(res.CardNo + " (" + res.CardTitle + ")");
                    subItem.find("#lab_Mobile").text(res.Mobile);
                    if (res.UserName != "" && res.UserName != null && res.UserName != undefined) {
                        subItem.find("#lab_UserName").text(res.UserName);
                    } else {
                        subItem.find("#lab_UserName").text("");
                    }

                    subItem.find("#lab_MallCardBonus").text(res.bonus);
                    subItem.find("#lab_CreateTime").text(res.CreateTime);
                    subItem.find("#lab_ApplyTime").text(res.ApplyTime);
                    subItem.find("#lab_MallCardDetail").unbind("click");
                    subItem.find("#lab_MallCardDetail").click(function () {
                        window.open("/Member/UserInfoDetail?userid=" + res.userID + "&mallID=" + res.MallID + "");
                    });
                    subItem.find("#divMallCardInfo").show();
                }
            },
            error: function (res) {
                subItem.find("#UserID").val("");
                subItem.find("#lab_CardNo").text('');
                subItem.find("#lab_Mobile").text('');
                subItem.find("#lab_UserName").text('');
                subItem.find("#lab_MallCardBonus").text('');
                subItem.find("#lab_CreateTime").text('');
                subItem.find("#lab_ApplyTime").text('');
                subItem.find("#lab_MallCardDetail").unbind("click");
                subItem.find("#divMallCardInfo").hide();
            }
        });
    }

    function loadarryData(fun) {
        $.ajax({
            type: "POST",
            data: { MallID: $("#MallID").val() },
            url: "/CustomPos/ListGiftOrActivity",
            success: function (res) {
                if (res.success == true && res.result != null && res.result.length > 0) {
                    arryData = []
                    res.result.forEach(item => {
                        arryData.push(item)
                    });
                    if (fun) {
                        fun()
                    }
                }
            },
            error: function (res) {
            }
        });

    }



    ///拍照代码V2 Start
    function getMedia(obj, type) {
        let listimgs = $(obj).parents(".con-left").find("#csTicketPhoto").data("list")
        if (!listimgs) {
            listimgs = [];
        }
        if (listimgs.length >= 4) {
            alert("最多只能添加4张照片");
            return false;
        } else {
            $("#myModal").data("currItem", obj)
            $("#uploadBtn").hide();
            $("#myModal").modal("show")
            var canvas = document.getElementById("canvas");
            var ctx = canvas.getContext('2d');
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            //$(obj).parents(".con-left").find("#snapBtn2").hide();

            var showcanvas = document.getElementById("showcanvas");
            showcanvas.src = ''

            //获得video摄像头区域
            var video = document.getElementById("video");
            //这里介绍新的方法，返回一个 Promise对象
            // 这个Promise对象返回成功后的回调函数带一个 MediaStream 对象作为其参数
            // then()是Promise对象里的方法
            // then()方法是异步执行，当then()前的方法执行完后再执行then()内部的程序
            // 避免数据没有获取到
            //开启摄像头

            promise = navigator.mediaDevices.getUserMedia(constraints);
            promise.then(function (MediaStream) {
                video.srcObject = MediaStream;
                video.play();
                $("#takePhoto").show()
            }).catch(function (err) {
                $('.photook').hide()
                $('.photoerr').show()
            })

        }
    }

    function takePhoto() {

        //获得Canvas对象
        var video = document.getElementById("video");
        var canvas = document.getElementById("canvas");
        var ctx = canvas.getContext('2d');

        canvas.width = video.videoWidth
        canvas.height = video.videoHeight
        ctx.drawImage(video, 0, 0, video.videoWidth, video.videoHeight);
        $("#uploadBtn").show();
        var baseUrl = canvas.toDataURL('image/jpeg');
        var showcanvas = document.getElementById("showcanvas");
        showcanvas.src = baseUrl
    }

    function uploadCanvasImg() {
        var canvas = document.getElementById("canvas");
        var baseUrl = canvas.toDataURL('image/jpeg');
        $($("#myModal").data("currItem")).parents(".con-left").find("#imageSrc").attr("src", baseUrl)
        var fileName = "ass.jpg"
        var data = baseUrl
        var folder = 'sp_mall'
        var IsWaterMark = ''
        var WaterMarkType = ''
        UploadBase64(fileName, folder, data, IsWaterMark, WaterMarkType)
    }

    function UploadBase64(fileName, folder, data, IsWaterMark, WaterMarkType) {
        $(".upload-loading").show()
        $.ajax({
            type: "post",
            url: "//upload.mallcoo.cn/UpLoad/UpLoadBase64",
            dataType: "text",
            data: "fileName=" + fileName + "&baseFolder=&folder=" + folder + "&IsWaterMark=" + IsWaterMark + "&WaterMarkType=" + WaterMarkType + "&data=" + encodeURIComponent(data),
            success: function (res) {
                $(".upload-loading").hide()
                $($("#myModal").data("currItem")).parents(".con-left").find("#uploadBtn").hide();
                $($("#myModal").data("currItem")).parents(".con-left").find("#csTicketPhoto").val(App.img_folder + "/" + JSON.parse(res).filePath.replace(/\//g, ""));

                let listimgs = $($("#myModal").data("currItem")).parents(".con-left").find("#csTicketPhoto").data("list")
                if (!listimgs) {
                    listimgs = [];
                }
                listimgs.push(App.img_folder + "/" + JSON.parse(res).filePath.replace(/\//g, ""))
                $($("#myModal").data("currItem")).parents(".con-left").find("#csTicketPhoto").data("list", listimgs)
                createSimg($($("#myModal").data("currItem")).parents(".con-left"), App.img_folder + "/" + JSON.parse(res).filePath.replace(/\//g, ""));
                if (navigatorDevice) {
                    navigatorDevice.then(function (devices) {
                        if (devices) {
                            var medias = []
                            devices.forEach(function (v, i) {
                                medias.push(v.kind)
                            });
                            //if (medias.indexOf('videoinput') == -1) {
                            //    $($("#myModal").data("currItem")).parents(".con-left").find("#snapBtn").hide();
                            //    $($("#myModal").data("currItem")).parents(".con-left").find("#snapBtn2").hide();
                            //}
                        }
                    });
                }

                ///关闭摄像头
                try {
                    promise.then(function (MediaStream) {
                        console.log(MediaStream.getTracks())
                        MediaStream.getTracks()[0].stop();
                        $("#takePhoto").hide()
                    })
                } catch (ex) { }
            },
            error: function (err) { },
            complete: function (res) { }
        });
    }

    function closeModal() {
        ///关闭摄像头
        try {
            promise.then(function (MediaStream) {
                console.log(MediaStream.getTracks())
                MediaStream.getTracks()[0].stop();
                $("#takePhoto").hide()
            })
        } catch (ex) { }
    }

    function getlocalimgurl(event) {
        let listimgs = $(event).parents(".con-left").find("#csTicketPhoto").data("list")
        if (!listimgs) {
            listimgs = [];
        }
        if (listimgs.length >= 4) {
            alert("最多只能添加4张照片");
            return false;
        }
        var name = event.files[0].name;//获取上传的文件名
        var file = event.files[0]
        var formData = new FormData();
        formData.append("file", file);
        formData.append("folder", "sp_mall");
        formData.append("UpLoadFileType", 1);
        $.ajax({
            url: "//upload.mallcoo.cn/",
            type: "POST",
            data: formData,
            processData: false, // ⑧告诉jQuery不要去处理发送的数据
            contentType: false, // ⑨告诉jQuery不要去设置Content-Type请求头
            success: function (res) {
                $(event).parents(".con-left").find("#uploadBtn").hide();
                if (navigatorDevice) {
                    navigatorDevice.then(function (devices) {
                        if (devices) {
                            var medias = []
                            devices.forEach(function (v, i) {
                                medias.push(v.kind)
                            });
                            //if (medias.indexOf('videoinput') == -1) {
                            //    $(event).parents(".con-left").find("#snapBtn").hide();
                            //    $(event).parents(".con-left").find("#snapBtn2").hide();
                            //    $(event).parents(".con-left").find(".snapBtn2").css('left', '180px')
                            //}
                        }
                    });
                }
                var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + JSON.parse(res).filePath.replace(/\//g, ""), 1080, 1)
                $(event).parents(".con-left").find("#csTicketPhoto").val(App.img_folder + "/" + JSON.parse(res).filePath.replace(/\//g, ""));

                listimgs.push(App.img_folder + "/" + JSON.parse(res).filePath.replace(/\//g, ""))
                $(event).parents(".con-left").find("#csTicketPhoto").data("list", listimgs)
                $(event).parents(".con-left").find("#imageSrc").attr("src", src);
                createSimg($(event).parents(".con-left"), App.img_folder + "/" + JSON.parse(res).filePath.replace(/\//g, ""));
            },
            error: function (responseStr) {
                console.log("上传失败啦，请检查！");
            }
        });
    }

    //切换摄像头
    function checkfunc(id) {
        //关闭摄像头
        try {
            promise.then(function (MediaStream) {
                console.log(MediaStream.getTracks())
                MediaStream.getTracks()[0].stop();
                $("#takePhoto").hide()
            })
        } catch (ex) { }

        var deviceId = { exact: $(id).attr('deviceId') }
        constraints.video.deviceId = deviceId

        var imageSrc = document.getElementById("imageSrc");
        if (imageSrc.src.indexOf('data:image') > -1) {
            getMedia(id,2)
        } else {
            getMedia(id)
        }

    }

    //左右旋转
    function rotate_img(obj, add) {
        let count = $(obj).data("angle")
        if (add) {
            count++
            if (count == 4) {
                count = 0
            }
        } else {
            count--
            if (count == -4) {
                count = 0
            }
        }
        $(obj).data("angle", count)
        _deg = count * 90;
        _rotate = 'rotate(' + _deg + 'deg)';
        scale = 'scale(1)';
        $(obj).parents(".con-left").find("#imageSrc")[0].style.webkitTransform = _rotate + scale;
        $(obj).parents(".con-left").find("#imageSrc").css({
            "top": 0,
            "left": 0
        });

    }

    ////拍照代码V2 End

    function CancelRelation(then) {

        if ($("form").length > 1) {
            $.ajax({
                type: "POST",
                data: { id: $(then).parents("form").data("dataid"), MallId: $("#MallID").val() },
                url: "/CustomPos/CancelRelation",
                success: function (res) {
                    App.showTips('取消关联成功');
                    DeleteItem(then)
                },
                error: function (res) {
                    App.showTips('处理失败，请重试!');
                }
            });
        } else {
            App.showTips("至少需要保留一笔消费");
        }
    }
    function getIsDefaultPosNo(){
        let queryString = window.location.search;

        // 创建一个URLSearchParams对象来解析查询字符串
        let searchParams = new URLSearchParams(queryString);

        if (searchParams.has("IsDefaultPosNo")) {
            return searchParams.get("IsDefaultPosNo").toLocaleLowerCase()=="true"
        } else {
            return false
        }
    }
    return {
        init: function () {
            handleEdit();
        },
        uploadCanvasImg: uploadCanvasImg,
        closeModal: closeModal,
        getlocalimgurl: getlocalimgurl,
        checkfunc: checkfunc,
        getMedia: getMedia,
        takePhoto: takePhoto,
        DeleteItem: DeleteItem,
        CardNoMobileblur: CardNoMobileblur,
        rotate_img: rotate_img,
        addConsumePromotionDetail: addConsumePromotionDetail,
        addConsumePayDetail: addConsumePayDetail,
        delConsumePayDetail: delConsumePayDetail,
        CancelRelation: CancelRelation
    };
}();