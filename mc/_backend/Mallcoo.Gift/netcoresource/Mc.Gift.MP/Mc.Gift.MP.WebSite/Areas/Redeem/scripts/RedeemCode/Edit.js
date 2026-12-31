var Edit = function () {

    var form = $('#formInfo');

    var handleBasicInfo = function () {
        debugger
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Title: {
                    required: true
                },
                Provider: {
                    required: true,
                },
                Count: {
                    required: true,
                    digits: true,
                    min: 1,
                    max:10000
                },
            },

            messages: {
                Title: {
                    required: "请填写标题"
                },
                Provider: {
                    required: "请填写发放方名称"
                },
                Count: {
                    required: "请填写兑换码数量",
                    digits: "兑换码数量请填写整数",
                    min: "兑换码数量必须为大于0的整数"
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-9'));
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

        $('#btnSave').click(function () {
            save();
        });

        $("#RedeemType").change(function () {
            var type = $(this).val();
            if (type == "Coupon") {//券
                $(".divCoupon").show();
                $(".divLink").hide();
            } else if (type == "Link") {
                $(".divCoupon").hide();
                $(".divLink").show();
            }
        })
        /* 初始化系统功能选择组件-开始 */
        var isUpdateSysRes = false;
        $(".sysfunction").commonSysfunction({
            //domain: App.currentDomainUrl,//MP后台的域名http://mp-t.mallcoo.cn
            domain: location.hostname.indexOf('mp-t') == -1 ? '//mp.mallcoo.cn/' : 'https://mp-t.mallcoo.cn/',
            mallID: Menu.mallID,//MallID
            isEdit: true,//新增还是编辑
            resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
            resIDList: [],//资源ID列表
            showNoOption: true,//显示“无”选项
            showMiniOption: true,//显示小程序选项
            onChange: function () {//操作控件时，将当前控件的操作结果记录下来
                if (isUpdateSysRes) {//isUpdateSysRes是自定义参数，是为了在操作控件时才赋值，而在展现控件时不赋值
                    var requestData = this.element.getSysfunctionResult();
                    if (requestData.CmsType === '0') {
                        this.element.find('~input').val('');
                    } else {
                        if (requestData.success === true) {
                            var that = this;
                            getSysFuncUrl(requestData, function (url) {
                                if (url.indexOf('//') == 0) {
                                    url = "https:" + url;
                                }
                                that.element.next().val(url);
                                that.element.next().next().val(JSON.stringify(requestData));
                                that.element.next().next().next().val(requestData.ResDesc);
                            })
                        } else {
                            //App.showTips(requestData.err);
                        }
                    }
                }
            }
        });
        isUpdateSysRes = true;
        //模态框初始化
        $('body').append($('.mc-sysfunction-modal'));
        /* 初始化系统功能选择组件-结束 */

        if (RedeemLink) {
            /*初始化系统功能数据*/
            var $sysfunc = $('#sysfunc_Link');
            //清空选择
            $sysfunc.emptyCommonSysfunction();

            $sysfunc.next().val(RedeemLink.JumpUrl);
            $sysfunc.next().next().val(RedeemLink.JumpUrlRes);
            $sysfunc.next().next().next().val(RedeemLink.JumpUrlTitle);
            if (RedeemLink.JumpUrlRes) {
                $sysfunc.setCommonSysfunction(0, JSON.parse(RedeemLink.JumpUrlRes));
            }
       /*初始化系统功能数据*/
        }
    }

    var save = function () {
        if (form.validate().form()) {
            var data = form.serializeObject();

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            if (data.RedeemType == "Coupon") {
                data.RedeemVoucher = VoucherCouponObj;

                if (VoucherCouponObj == null) {
                    App.unblockUI(pageContent);
                    App.showTips('请选择投放的券');
                    return false;
                }

                if (VoucherCouponObj.PutInCount < parseInt($("#Count").val())) {
                    App.unblockUI(pageContent);
                    App.showTips('兑换码数量不能大于投放券的可用数量');
                    return false;
                }
            } else if (data.RedeemType == "Link") {
                data.RedeemLink = {
                    JumpUrl: data.confirmLinkUrl,
                    JumpUrlTitle: data.confirmLinkUrl_resDesc,
                    JumpUrlRes: data.confirmLinkUrl_sysfuncRes,
                    IsSuitVisitor: data.IsSuitVisitor=="on"

                }
            }
            var postData = {
                postData: JSON.stringify(data)
            };
            $.ajax({
                url: "/Redeem/RedeemCode/SaveRedeemCode",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                            setTimeout(function () { window.location.href = "/Redeem/RedeemCode/List?mallID=" + $("#MallID").val() + "&groupID=" + Menu.groupID(); }, 500);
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

    var GetCouponView = function (mallid) {
        if (!/^[0-9]+.?[0-9]*$/.test($("#Count").val())) {
            App.showTips('输入兑换码数量不合法!');
            return false;
        }

        if ($("#Count").val() == "" || parseInt($("#Count").val()) <= 0)
        {
            App.showTips('请先输入兑换码数量!');
            return false;
        }

        if (VoucherCouponObj != null)
        {
            App.showTips('您已选择一张券,请先删除后再添加!');
            return false;
        }

        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + mallid,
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

    //var VoucherCouponObj = null;
    var doAddContent = function ()
    {
        var selectedCoupon = confirmOn();
        if (selectedCoupon == "")
        {
            //App.showTips('您未选择投放的券,请先选择投放的券!');
            $('#divShowReward').modal('hide');
            return false;
        }

        if (parseInt($("#Count").val()) > selectedCoupon.StoreOverCount)
        {
            App.showTips('您选择的券，可用库存不足，请选择可用库存大于等于【' + parseInt($("#Count").val()) + '】的券!');
            return false;
        }
        VoucherCouponObj = new Object();
        // 拼接html
        var trHtml = "<tr>";
        // 券种类
        VoucherCouponObj.VoucherTypeName = selectedCoupon.TypeName;
        VoucherCouponObj.VoucherType = selectedCoupon.Type;
        trHtml += "<td>" + selectedCoupon.TypeName + "</td>";
        // 券编号
        VoucherCouponObj.VoucherNo = selectedCoupon.RuleNo;
        trHtml += "<td>" + selectedCoupon.RuleNo + "</td>";
        // 券名称     
        VoucherCouponObj.VorcherName = selectedCoupon.Name;
        trHtml += "<td>" + selectedCoupon.Name + "</td>";
        // 库存
        VoucherCouponObj.StoreCount = selectedCoupon.StoreCount;
        trHtml += "<td>" + selectedCoupon.StoreCount + "</td>";
        //可用
        VoucherCouponObj.AvailableCount = selectedCoupon.StoreOverCount;
        trHtml += "<td>" + selectedCoupon.StoreOverCount + "</td>";
        //投放量
        VoucherCouponObj.PutInCount = $("#Count").val();
        trHtml += "<td id='PutInCount'>" + $("#Count").val() + "</td>";
        //剩余量
        VoucherCouponObj.RemainCount = selectedCoupon.StoreOverCount - parseInt($("#Count").val());
        // trHtml += "<td id='RemainCount'>" + (selectedCoupon.StoreOverCount - parseInt($("#Count").val())) + "</td>";
        // 修改成投放量
        trHtml += "<td id='RemainCount'>" + VoucherCouponObj.PutInCount + "</td>";
        // 发放方
        VoucherCouponObj.Provider = selectedCoupon.MallOrShopName;
        trHtml += "<td>" + selectedCoupon.MallOrShopName + "</td>";
        //是否核销验证
        VoucherCouponObj.IsVerification = selectedCoupon.IsPwdForVerify;
        trHtml += "<td>" + (selectedCoupon.IsPwdForVerify ? "是" : "否") + "</td>";
        trHtml += "<td><a id = 'CouponTd' class='btn btn-default green'>删除</a></td>";
        trHtml += "</tr>";
        $("#couponBody").html(trHtml);

        $(document).delegate("#CouponTd", "click", function () {
            $(this).parents('tr').remove();
            VoucherCouponObj = null;
         });

        $('#divShowReward').modal('hide');
        
        VoucherCouponObj.VoucherRuleID = selectedCoupon.ID;
        $('#VoucherRuleID').val(selectedCoupon.ID);
    }

    var Delete = function()
    {
        $("#CouponTd").parents('tr').remove();
        VoucherCouponObj = null;
    }

    var UpdateCount = function () {
        var count = $("#Count").val();
        if (!/^[0-9]+.?[0-9]*$/.test(count)) {
            App.showTips('输入兑换码数量不合法!');
            return false;
        }
       
        if (VoucherCouponObj != null)
        {
            if (VoucherCouponObj.AvailableCount < parseInt(count))
            {
                App.showTips('兑换码数量不可大于券的可用数量!');
                return false;
            }
            VoucherCouponObj.PutInCount = count;
            VoucherCouponObj.RemainCount = VoucherCouponObj.AvailableCount - parseInt(count);
            $("#PutInCount").text(count);
            //$("#RemainCount").text(VoucherCouponObj.AvailableCount - parseInt(count));
            $("#RemainCount").text(count);
        }
    }

    return {
        init: function () {
            handleBasicInfo();
        },
        GetCouponView: GetCouponView,
        doAddContent: doAddContent,
        UpdateCount: UpdateCount,
        Delete: Delete
    }
}();
