var pageLoad = function () {
    let validatedayunum = function (val, bval) {
        if (val <= bval) {
            return false
        }
        return true;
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
    let isNotNullOrEmpty = function (value) {
        return !isNullOrEmpty(value)
    }
    var validateConfig = {
        "_ValidateFun": function (formdata, valadateKey,showMessageFun) {
            let then = this;
            if (valadateKey) {
                then = this[valadateKey]
            }
            if (then._notValidate) {
                return true
            }
            if (!formdata || formdata.length==0) {
                App.showTips(then._message);
                return false
            }
            for (let key in then) {
                if (key in formdata) {
                    if (then[key]._ComplexType) {
                        let tempresult = this._ValidateFun(formdata[key], key, showMessageFun)
                        if (!tempresult) {
                            return tempresult;
                        }
                    } else {
                        for (let index in then[key].validate) {
                            if (!then[key].validate[index].fun(formdata[key], formdata)) {
                                if (showMessageFun) {
                                    if (!then[key].validate[index]._NoShowMsg) {
                                        showMessageFun(then[key].validate[index].message)
                                    }
                                }
                                return false
                            }
                        }
                    }
                }
            }
            return true
        },
        "MallID": {
            "validate":
                [
                    { fun: isNotNullOrEmpty, message: "商场id错误" },
                    { fun: function (mallid) { if (mallid <= 0) { return false } return true }, message: "商场id错误" },
                ]
        },
        "Name": {
            "validate":
            [
                { fun: isNotNullOrEmpty, message: "试用品名不能为空" },
        ]
        },
        "Weight": {
            "validate":
                [
                    { fun: isNotNullOrEmpty, message: "权重不能为空" },
                    { fun: function (val) { if (val <= 0) { return false } return true }, message: "权重必须大于0" },
                ]
        },
        "Totaltock": {
            "validate":
            [
                { fun: isNotNullOrEmpty, message: "库存不能为空" },
                { fun: function (val) { return validatedayunum(val, 0) }, message: "库存必须大于0" },
        ]
        },
        "Limit": {
            "validate":
                [
                    { fun: isNotNullOrEmpty, message: "限购份数不能为空" },
                    { fun: function (val) { return validatedayunum(val, 0) }, message: "限购份数大于0" },
                    {
                        fun: function (val, data) {
                            return parseInt(val) <= parseInt(data.Totaltock) 
                        }, message: "限购份数不能大于库存数"
                    },
                ]},
        "Photo": {
            "validate": [
                { fun: isNotNullOrEmpty, message: "头图不能为空" },
            ]
        },
        "Sketch": {
            "validate": [
                { fun: isNotNullOrEmpty, message: "略缩图不能为空" },
            ]
        },
        "Begin": {
            "validate": [
                { fun: isNotNullOrEmpty, message: "上架时间不能为空" },
            ]
        },
        "End": {
            "validate": [
                { fun: isNotNullOrEmpty, message: "下架时间不能为空" },
            ]
        },
        "InvitationPortalBegin": {
            "validate": [
                {
                    fun: function (val, formdata) {
                        if (formdata.HasInvitationPortal && isNullOrEmpty(val)) {
                            return false;
                        }
                        return true
                    }, message: "邀新开始时间不能为空"
                },
            ]
        },
        "InvitationPortalEnd": {
            "validate": [
                {
                    fun: function (val, formdata) {
                        if (formdata.HasInvitationPortal && isNullOrEmpty(val)) {
                            return false;
                        }
                        return true
                    }, message: "邀新结束时间不能为空"
                },
            ]
        },
        "Condition": {
            "_ComplexType": true,
            "ExchangeBeginTime": {
                "validate": [
                    {
                        fun: isNotNullOrEmpty, message: "兑换开始时间不能为空"
                    }
                ]
            },
            "ExchangeEndTime": {
                "validate": [
                    {
                        fun: isNotNullOrEmpty, message: "兑换结束时间不能为空"
                    }
                ]
            },
            "ApplyGuide": {
                "validate": [
                    {
                        fun: isNotNullOrEmpty, message: "申请须知不能为空"
                    }
                ]
            },
            "Points": {
                "validate": [
                    {
                        fun: function (value) {
                            if (isNotNullOrEmpty(value) && !isNaN(parseInt(value))) {
                                return true
                            }
                            return false
                        }, message: "所需积分错误"
                    }
                ]
            },
            "CardLevel": {
                "validate": [
                    {
                        fun: function (value, data) {
                            if (data.NeedMember && (value.length == 0 || value == null)) {
                                return false;
                            }
                            return true
                        }, message: "未选择卡等级"
                    }
                ]
            },
            "MemberTags": {
                "validate": [
                    {
                        fun: function (value, data) {
                            if (data.NeedMemberTag && (value.length == 0 || value == null)) {
                                return false;
                            }
                            return true
                        }, message: "未选择标签"
                    }
                ]
            },
        },
        "PutIncoupon": {
            "_ComplexType": true,
            "_message": "未选择试用商品券",
            "PutInCount": {
                "validate": [
                    {
                        fun: function (value, data) {
                            if (!isNaN(parseInt(value)) && value <= 0) {
                                return false
                            }
                            return true
                        }, message: "试用商品券投放量必须大于0"
                    }
                ]
            },
            "RewardCount": {
                "validate": [
                    {
                        fun: function (value, data) {
                            if (!isNaN(parseInt(value)) && value <= 0) {
                                return false
                            }
                            return true
                        }, message: "单次发放数量必须大于0"
                    }
                ]
            }
        },
        "TrialReport": {
            "_ComplexType": true,
            "DeadlineTime": {
                "validate": [
                    {
                        fun: function (val, data) {
                            if (data.NeedReport && isNullOrEmpty(val)) {
                                return false
                            }
                            return true
                        }, message: "报告截止提交时间不能为空"
                    },
                ]
            },
            "TrialReportDescription": {
                "validate": [
                    {
                        fun: function (val, data) {
                            if (data.NeedReport && isNullOrEmpty(val)) {
                                return false
                            }
                            return true
                        }, message: "试用说明不能为空"
                    },
                ]
            },
            "RewardDescription": {
                "validate": [
                    {
                        fun: function (val, data) {
                            if (data.NeedReport &&data.HasReward&& isNullOrEmpty(val)) {
                                return false
                            }
                            return true
                        }, message: "奖励说明不能为空"
                    },
                ]
            },
            "RewardCount": {
                "validate": [
                    {
                        fun: function (val, data) {
                            if (data.HasReward && (isNullOrEmpty(val) || isNaN(parseInt(val))) || parseInt(val)<=0) {
                                return false
                            }
                            return true
                        }, message: "全局奖励名额不能必须大于0"
                    },
                ]
            },
            "CouponsReward": {
                "_message": "未选择奖励券",
                "validate": [
                    {
                        fun: function (val, data) {
                            if (data.HasCoupon && (val == null || val.length == 0)) {
                                App.showTips("奖励券不能为空")
                                return false
                            } else {
                                for (var index in val) {
                                    if (!isNaN(parseInt(val[index].PutInCount)) && val[index].PutInCount <= 0) {
                                        App.showTips(`第${parseInt(index) + 1}行奖励券投放量必须大于0`)
                                        return false
                                    }
                                    if (!isNaN(parseInt(val[index].RewardCount)) && val[index].RewardCount <= 0) {
                                        App.showTips(`第${parseInt(index) + 1}行奖励券单次发放数量必须大于0`)
                                        return false
                                    }
                                }
                            }
                            console.info(val, data)
                            return true;
                        },
                        _NoShowMsg: true
                    },
                ]
            },
            "Points": {
                "validate": [
                    {
                        fun: function (val, data) {
                            if (data.HasPoint && (isNullOrEmpty(val) || isNaN(parseInt(val))) || parseInt(val) <= 0) {
                                return false
                            }
                            return true;
                        }, message: "奖励积分必须大于0"
                    },
                ]
            },
            "HasReward": {
                "validate": [
                    {
                        fun: function (val, data) {
                            if (val) {
                                if (data.HasPoint || data.HasCoupon) {
                                    return true
                                } else {
                                    return false
                                }
                            }
                        }, message: "必须选择一个奖励"
                    },
                ]

            }
        }
    }
    var updateCountRow

    var SelectCoupon = function (type) {
        if (type == 1 && !$("#btnAddRewardCoupon").data("canclick")) {
            return
        }
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
            success: function (res) {
                $("#hxTitle").data("type", type);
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

    var doAddContent = function () {
        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            return;
        }
        let rongqi = "";
        if ($("#hxTitle").data("type") == 0) {
            rongqi = "tabOnTrialProductCoupon";
            $("#btnAddOnTrialProductCoupon").hide()
        }
        else if ($("#hxTitle").data("type") ==1) {
            rongqi = "tabRewardCoupon";
        }
        // 是否已添加
        var isadded = false;
        $.each($("#" + rongqi+" tbody tr").find("td:eq(0)"), function (index, item) {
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
        $("#hxTitle").data("type")
        let tr = list(selectedCoupon)
        if ($("#hxTitle").data("type") == 0) {
            tr = $(tr);
            let val = $(tr).data("val")
            val.RewardCount = 1
            $(tr).data("val", val)
            $(tr).find("td:eq(8) input").val(1);
            $(tr).find("td:eq(8) input").attr("readonly", "readonly")
            debugger
        }
        $("#" + rongqi + " tbody").append(tr);
    }

    var deleteCouponRow = function (target) {
        if ($(target).parents("#tabOnTrialProductCoupon")) {
            $("#btnAddOnTrialProductCoupon").show()
            $("#btnAddOnTrialProductCoupon").parent().removeClass("hide")
        }
        $(target).closest("tr").remove();
    }

    var CouponCountCheck = function (target) {
        var cval = $(target).val();
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("投放量需为正整数!");
            $(target).closest("tr").find("td:eq(5)").text("");
            let trval = $(target).parents("tr").data("val")
            trval.PutInCount = 0
            trval.RemainCount = 0
            $(target).parents("tr").data("val", trval)
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(3)").text());
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("投放量不可大于可用数量!");
            $(target).val(canUse);
            $(target).parent("td").next().text(canUse);

            let trval = $(target).parents("tr").data("val")
            trval.PutInCount = canUse
            trval.RemainCount = canUse
            $(target).parents("tr").data("val", trval)
            return;
        }
        $(target).parent("td").next().text(thisUse);
        let trval = $(target).parents("tr").data("val")
        trval.PutInCount = thisUse
        trval.RemainCount = thisUse
        $(target).parents("tr").data("val", trval)
    }

    var CouponSingleCheck = function (target) {
        let trval = $(target).parents("tr").data("val")
        var cval = $(target).val();
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            let trval = $(target).parents("tr").data("val")
            trval.RewardCount = 0
            $(target).parents("tr").data("val", trval)
            App.showTips("单次发放数量需为正整数!");
            return;
        }
        var canUse = trval.PutInCount
        if (!(canUse > 0)) {
            $(target).val("");
            let trval = $(target).parents("tr").data("val")
            trval.RewardCount = 0
            $(target).parents("tr").data("val", trval)
            App.showTips("请先输入投放量!");
            return;
        }
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("单次发放数量不可大于投放量!");
            $(target).val(canUse);
            trval.RewardCount = canUse
            $(target).parents("tr").data("val", trval)
            return;
        }
        trval.RewardCount = thisUse
        $(target).parents("tr").data("val", trval)
    }

    var UpdatePutInCount = function (target) {
        updateCountRow = target;
        $("#UpdatePutInCount").val("");
        $("#UpdatePutInCount").closest('.form-group').removeClass('has-error');
        $("#divUpdatePutIn").modal("show");
    }
    
    var DoUpdatePutInCount = function () {
        var count = $("#UpdatePutInCount").val();
        let updateCountRowdata = $(updateCountRow).closest("tr").data("val")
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
            var allCount = updateCountRowdata.PutInCount;
            if (allCount + parseInt(count) < 0) {
                $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
                $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">投放量必须大于0!</span>');
                return;
            }

            var remainCount = updateCountRowdata.RemainCount;
            var newpuCount = updateCountRowdata.UpdatePutInCount;
            newpuCount = newpuCount + parseInt(count);

            if (remainCount + newpuCount > updateCountRowdata.StoreOverCount) {
                $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
                $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">投放量大于可用量!</span>');
                return;
            }
            updateCountRowdata.UpdatePutInCount += parseInt(count)
            updateCountRowdata.PutInCount = updateCountRowdata.PutInCount + parseInt(count)
            updateCountRowdata.RemainCount = updateCountRowdata.RemainCount + parseInt(count)
            console.info(updateCountRowdata)
            $(updateCountRow).find("span").text(updateCountRowdata.PutInCount)
            $(updateCountRow).closest("tr").find("td:eq(5)").text(updateCountRowdata.RemainCount)
        }
        updateCountRow = null;
        $("#divUpdatePutIn").modal("hide");
    }

    let InitDateTimeInput = function (selecter,paramter) {
        opotion = {
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            }
        }
        if (paramter) {
            opotion= $.extend(opotion, paramter)
        }
        $(selecter).data("opotion", opotion)
        $(selecter).daterangepicker(opotion);
        $(selecter).on('apply.daterangepicker', function (ev, picker) {
            let opotion= $(selecter).data("opotion")

            if (opotion.singleDatePicker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $(this).data("val", picker.startDate.format('YYYY-MM-DD HH:mm:ss'))
            }
            else {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                $(this).data("begin", picker.startDate.format('YYYY-MM-DD HH:mm:ss'))
                $(this).data("end", picker.endDate.format('YYYY-MM-DD HH:mm:ss'))
            }
        });
        $(selecter).on('cancel.daterangepicker', function (ev, picker) {
            let opotion = $(this).data("opotion")
            $(this).val('');
            if (opotion.singleDatePicker) {
                $(this).data("val", null)
            }
            else {
                $(this).data("begin", null)
                $(this).data("end", null)
            }
        });
    }

    let InitSwitchInput = function (selecter, onSwitchChange) {
        $(selecter).bootstrapSwitch({
            //切换事件
            //onSwitchChange: function (event, state) {
            //    console.log(state);  //true/false
            //    //...处理对应的事件
            //}
            onSwitchChange: function (event, state) {
                $(this).data("val", state)
                onSwitchChange(event, state)
            }
        });
    }

    let InitCheckBox = function (selecter, Onchange) {
        $(selecter).change(function () {
            let checked = $(this).attr("checked")
            if (checked) {
                checked = true
            }
            else {
                checked = false
            }
            $(this).data("val", checked)
            Onchange(this, checked)
        })
    }



    //新增、编辑
    var postData = function () {

        var f = $('form');
        let formdata = $(f).serializeObject()
        if (App.getQueryStringByName('Copy') == "True") {
            formdata.ID = 0;
        }
        formdata.Begin = formdata.BeginEnd.split(" ~ ")[0]
        formdata.End = formdata.BeginEnd.split(" ~ ")[1]
        formdata.DataStatus=0

        formdata.HasInvitationPortal = formdata.HasInvitationPortal == "on" ? true : false
        if (formdata.HasInvitationPortal) {
            formdata.InvitationPortalBegin = formdata.InvitationPortalBeginEnd.split(" ~ ")[0]
            formdata.InvitationPortalEnd = formdata.InvitationPortalBeginEnd.split(" ~ ")[1]
        }
        formdata.Condition = {
            ExchangeBeginTime: formdata.ExchangeBeginEnd.split(" ~ ")[0],
            ExchangeEndTime: formdata.ExchangeBeginEnd.split(" ~ ")[1],
            ApplyGuide: window.filterXSSVal(formdata.Condition_ApplyGuide),
            NeedMember: formdata.Condition_NeedMember == "on" ? true : false,
            NeedMemberTag: formdata.Condition_NeedMemberTag == "on" ? true : false,
            Points: formdata.Condition_Points,
            CardLevel:[],
            MemberTags:[]
        }

        if (formdata.Condition.NeedMember) {
            $.each($("#CardList").find("input"), function (index, ele) {
                if ($(ele).attr("checked") == "checked") {
                    formdata.Condition.CardLevel.push($(ele).val())
                }
            })
        }
        if (formdata.Condition.NeedMemberTag) {
            formdata.Condition.MemberTags = $("#menberTags .seller_tag .has-Business-Select-Num").data("tagsid")
        }
        formdata.PutIncoupon=$("#tabOnTrialProductCoupon  tbody tr ").data("val")

        formdata.TrialReport = {
            NeedReport: formdata.TrialReport_NeedReport == "on" ? true : false
        }
        if (formdata.TrialReport.NeedReport) {
            formdata.TrialReport.DeadlineTime = formdata.TrialReport_DeadlineTime
            formdata.TrialReport.TrialReportDescription = window.filterXSSVal(formdata.TrialReport_TrialReportDescription);
            formdata.TrialReport.HasReward = formdata.TrialReport_HasReward == "on" ? true : false
            if (formdata.TrialReport.HasReward) {
                formdata.TrialReport.RewardCount = formdata.TrialReport_RewardCount
                formdata.TrialReport.RewardDescription = window.filterXSSVal(formdata.TrialReport_RewardDescription)
                formdata.TrialReport.HasPoint = formdata.TrialReport_HasPoint == "on" ? true : false
                formdata.TrialReport.HasCoupon = formdata.TrialReport_HasCoupon == "on" ? true : false
                formdata.TrialReport.CouponsReward = []
                if (formdata.TrialReport.HasPoint) {
                    formdata.TrialReport.Points = formdata.TrialReport_Points
                }
                if (formdata.TrialReport.HasCoupon) {
                    $.each($("#tabRewardCoupon tbody tr"), function (index, ele) {
                        formdata.TrialReport.CouponsReward.push($(ele).data("val"))
                    })
                    
                }
            }
        }
        console.info(JSON.stringify(formdata))

        if (validateConfig._ValidateFun(formdata, null, App.showTips)) {
            App.blockUI(f, false);
            $(f).find("#btnSave").attr("disabled", true);
            $.ajax({
                url: "/THGC/SaveOnTrialProduct",    //请求的url地址
                dataType: "json",   //返回格式为json
                contentType: "application/json",
                data: JSON.stringify(formdata),    //参数值
                type: "POST",   //请求方式
                success: function (res) {
                    //请求成功时处理
                    if (res.success == true) {                    
                        App.unblockUI(f );
                        App.showTips('保存成功!', 500, function () {
                            location.href = "/THGC/OnTrialProductIndex?groupID=6&mallID=" + Menu.mallID;
                        });
                    } else {
                        App.unblockUI(f );
                        App.showTips(res.message);
                        $("#btnSave").attr("disabled", false);
                    }
                },
                error: function (res) {
                    //请求出错处理
                    $("#btnSave").attr("disabled", false);
                    App.unblockUI(f );
                    App.showTips('处理失败，请重试!');
                }
            });
        }
    }

    var couponTemplate = "{{if(it!=null){}}"
        + " <tr data-val='{{=JSON.stringify({PutID:0,RuleID:it.ID,Name:it.Name,StoreCount:it.StoreCount,StoreOverCount:it.StoreOverCount,PutInCount:0,UpdatePutInCount:0,RemainCount:0,MallOrShopName:it.MallOrShopName,IsPwdForVerify:it.IsPwdForVerify,RewardCount:0})}}'>"
        + "<td>{{=it.ID}}</td>"
        +"<td>{{=it.Name}}</td>"
        + "<td>{{=it.StoreCount}}</td>"
        + "<td>{{=it.StoreOverCount}}</td>"
        + "<td><input type='text' class='form-control input-inline input-small' onkeyup='pageLoad.CouponCountCheck(this)'> </td>"
        + "<td>-</td>"
        + "<td>{{=it.MallOrShopName}}</td>"
        + "<td>{{=(it.IsPwdForVerify?'否':'是')}}</td>"
        + "<td><input type='text' class='form-control input-inline input-small' onkeyup='pageLoad.CouponSingleCheck(this)'> </td>"
        + "<td><a class='btn btn-default green' onclick='pageLoad.deleteCouponRow(this)'>删除</a></td>"
        + "</tr>"
        + "{{}}}";
    var handleEdit = function () {
        $('#TrialReport_TrialReportDescription').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: 560,
            height: 380,
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });

        $('#Condition_ApplyGuide').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: 560,
            height: 380,
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });
        $('#TrialReport_RewardDescription').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: 560,
            height: 380,
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });

        App.uploadifive("imgSketchUploadify", "上传", 56, 25, "divSketchUploadify", App.img_folder, App.UpLoadType.File, function () {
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
                        console.info(pw, ph);
                        if (pw != 160) {
                            window.alert("请上传宽度为160px的图片");
                            return false;
                        }
                        if (ph != 160) {
                            window.alert("请上传高度为160px的图片");
                            return false;
                        }
                        $("#imgSketchPicture").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#Sketch").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        App.uploadifive("imgSharePhotoUploadify", "上传", 56, 25, "divQueueForShareUploadify", App.img_folder, App.UpLoadType.File, function () {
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
                        console.info(pw, ph);
                        if (pw != 750) {
                            window.alert("请上传宽度为750px的图片");
                            return false;
                        }
                        if (ph != 340) {
                            window.alert("请上传高度为340px的图片");
                            return false;
                        }
                        $("#imgBackgroundPicture").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        InitDateTimeInput("#BeginEnd")
        InitDateTimeInput("#ExchangeBeginEnd")
        InitDateTimeInput("#TrialReport_DeadlineTime", { "singleDatePicker": true })
        InitDateTimeInput("#InvitationPortalBeginEnd")
        InitSwitchInput("#Condition_NeedMember", function (event, state) {
            if (state) {
                $("#CardList").removeClass("hide")
            }
            else {
                $("#CardList").addClass("hide")
            }
        })
        InitSwitchInput("#Condition_NeedMemberTag", function (event, state) {
            if (state) {
                $("#menberTags").removeClass("hide")
            }
            else {
                $("#menberTags").addClass("hide")
                $(".selectTagList").html("")
                $(".has-Business-Select-Num").attr("data-tagsid", []).attr("data-tagsname", "").html(0);
            }
        })
        InitSwitchInput("#TrialReport_NeedReport", function (event, state) {
            if (state) {
                $("#divNeedReport").removeClass("hide")
            }
            else {
                $("#divNeedReport").addClass("hide")
            }
        })
        InitSwitchInput("#TrialReport_HasReward", function (event, state) {
            if (state) {
                $("#divHasReward").removeClass("hide")
            }
            else {
                $("#divHasReward").addClass("hide")
            }
        })
        InitSwitchInput("#HasInvitationPortal", function (event, state) {
            if (state) {
                $("#divInvitationPortalBeginEnd").removeClass("hide")
            }
            else {
                $("#divInvitationPortalBeginEnd").addClass("hide")
            }
        })
        InitCheckBox("#TrialReport_HasPoint", function (then, val) {
            if (val) {
                $("#TrialReport_Points").removeAttr("disabled")
            } else {
                $("#TrialReport_Points").attr("disabled", "disabled")
            }
        })
        InitCheckBox("#TrialReport_HasCoupon", function (then, val) {
            if (val) {
                $(".divAddRewardCoupon").removeClass("hide")
            }
            else {
                $(".divAddRewardCoupon").addClass("hide")
            }
            $("#btnAddRewardCoupon").data("canclick", val)
        })

        $(".seller_tag").click(function () {
            var opShop;
            App.blockUI(opShop, false);
            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                url: "/QDJinMao/SelectTags?mallID=" + Tools.GetParam("mallID") + "&ruleid=" + Tools.GetParam("ruleid"),
                success: function (res) {
                    $("#seller_Content").html(res);
                    App.unblockUI(opShop);
                    $('#seller_Modal').modal('show');
                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                    App.unblockUI(opShop);
                }
            });
        });

        $("#btnSave").click(function () {
            postData()
        })
        $("#goback").click(function () {
            location.href = "/THGC/OnTrialProductIndex?groupID=6&mallID=" + Menu.mallID;

        })
    }

    var addTags = function (sids) {
        $(".has-Business-Select-Num").data("tagsid", sids).data("tagsname", sids).html(sids.length);
        var html = "";
        $(sids).each(function (index, item) {
            if (index < 35) {
                html += "<button type='button' class='btn btn-sm btn-default gactive btn-tag seller_tag' style='margin:0 10px 10px 0;' data-tagid='" + item.TagID + "' data-tagname='" + item.TagTypeID + "'>" + item.TagName + "</button>";
            }
        });
        $(".selectTagList").html(html);


        $("#Condition_NeedMemberTag").data("val", sids)
    };

    var DelPhoto = function () {
        $("#imgBackgroundPicture").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#Photo").val("");
    }
    var DelSketch = function () {
        $("#imgSketchPicture").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#Sketch").val("");
    }


    return {
        init: function () {
            handleEdit();
        },
        addTags: addTags,
        SelectCoupon: SelectCoupon,
        doAddContent: doAddContent,
        deleteCouponRow: deleteCouponRow,
        CouponCountCheck: CouponCountCheck,
        CouponSingleCheck: CouponSingleCheck,
        UpdatePutInCount: UpdatePutInCount,
        DoUpdatePutInCount: DoUpdatePutInCount,
        DelPhoto: DelPhoto,
        DelSketch: DelSketch
    };
}();