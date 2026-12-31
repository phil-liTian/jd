/// <reference path="../common.js" />
/// <reference path="../zepto.min.js" />
/// <reference path="../app.js" />
/// <reference path="../global.js" />
/// <reference path="CouponUtil.js" />
/// <reference path="../jquery-2.2.4.min.js" />
;
var index = {
    //每页显示的数量
    pageSize: 10,
    //当前页码
    pageIndex: 1,
    //是否有数据
    isData: false,
    //是否结束加载数据
    isOver: false,
    //券类型 0：代表全部
    type: 0,
    //券状态 1：代表可用券 3：代表历史券
    UseState: 1,
    //已加载数据数量
    LoadDataCount: 0,
    //是否已调用过初始化方法
    isInit: false,
    //即将过期的券是否有数据
    isAboutToExpireCoupon: false,
    //添加券弹窗 - 确认添加按钮点击拦截
    addCouponLoading: false,
    //初始化
    init: function () {
        index.isInit = true;
        index.GetAboutToExpireCoupon();
        //可用券/历史券
        $(".archtype_menu .tabs span").click(function () {
            $(this).addClass("cur").siblings().removeClass("cur");
            index.GetState($(this).data("state"));
        })

        //兑换码-添加券按钮 点击事件
        $(document).delegate("#addCouponBtn", "click", index.addCouponShow);
        //兑换码表单绑定事件
        $(document).delegate("#codeInput", "input", index.codeInput);
        //兑换码表单清除按钮
        $(document).delegate("#formClearBtn", "click", function () {
            index.setCode("");
        });
        //兑换码表单放弃按钮
        $(document).delegate("#codeCancelBtn", "click", index.codeCancel);
        //兑换码表单确认添加按钮
        $(document).delegate("#codeConfirmBtn", "click", index.codeSubmit);

        //兑换码url传值
        index.getCode();
        //兑换码扫一扫
        $(document).delegate("#div_scan", "click", function () {
            if (!$IsFromMp) {
                ui_ctrl.showTip('请在微信中使用扫码');
                return;
            }
            mp.scanQRCode(1, 2, '', function callBack(res) {
                index.setCode(res);
            });
        });
    },
    //添加券获取传入兑换码
    getCode: function () {
        //获取url上传入的code值
        var code = util.getQueryString("code");
        if (code) {
            code = decodeURIComponent(code);
            index.setCode(code);
            $("#addCouponBtn").click();
            return;
        }

        //获取剪切板上的值（不支持）
    },
    setCode: function (code) {
        //如果扫描的是可扫码券码时，则只需要code后面的具体值去做文本框填充
        var codeIndex = code.indexOf("code=");
        if (codeIndex >= 0) {
            code = code.substring(codeIndex + 5);
        }

        $("#codeInput").val(code).focus().trigger("input");
    },
    //添加券按钮点击事件
    addCouponShow: function () {
        $(".mask").show();
        $("#addCouponPop").show();
    },
    //添加券表单绑定事件
    codeInput: function () {
        //临时方案，去掉分割和加-
        var val = $(this).val();
        if (val) {
            $("#codeConfirmBtn").removeAttr("disabled");
        } else {
            $("#codeConfirmBtn").attr("disabled", true);
        }
    },
    //兑换码表单放弃按钮
    codeCancel: function () {
        $(".mask").hide();
        $("#addCouponPop").hide();
        $("#formClearBtn").click();
        $("#addCouponPopForm").removeClass("error")
        $("#formError").html("")
    },
    //兑换码表单确认按钮
    codeSubmit: function () {
        if (index.addCouponLoading) {
            return
        }
        index.addCouponLoading = true;
        var code = $("#codeInput").val().replace(/-/g, "") // 去掉"-"后的值才是真正的提交券码
        var postData = {
            mallId: $mid,
            code: code
        };
        invokeAPI($SiteDomain_CouponCodeExport_API + "codeexchange/exchange", postData, {
            contentType: "application/json",
            successCallback: function (res) {
                index.addCouponLoading = false;
                if (res.d.bizCode == 1) {
                    //将兑换的券信息现在在列表最上面
                    var couponDto = res.d.data.couponRuleDetailDto;
                    var couponDetail = {
                        Name: couponDto.name,
                        Subtitle: couponDto.subtitle,
                        Type: couponDto.type,
                        CouponID: couponDto.couponId,
                        ValidityPeriodDescNew: couponDto.validityPeriodDescNew,
                        UseState: couponDto.useState,
                        State: 3, //刚兑换的券一定是正常的
                    };
                    var html = index.getCouponHtml(couponDetail, false);
                    html.find("div:eq(0)").addClass("new");
                    $("#div_OtherCoupon").prepend(html);

                    //关闭兑换弹窗
                    $("#codeCancelBtn").click();
                }
                else {
                    index.codeSubmitFail(res.d.msg);
                }
            },
            errorCallback: function (res) {
                index.addCouponLoading = false;
                index.codeSubmitFail(res.d.msg);
            },
            showLoadingFun: function () {
                $('#codeConfirmBtn').text("提交中");
            },
            hideLoadingFun: function () {
                $('#codeConfirmBtn').html('确认添加');
            }
        });
    },
    //兑换码失败处理
    codeSubmitFail: function (msg) {
        $("#addCouponPopForm").addClass("error");
        $("#formError").html(msg);
    },
    //控制添加券按钮展示
    codeShow: function () {
        if (index.UseState == 1) {
            $("#addCouponBtn").show();
        }
        else {
            $("#addCouponBtn").hide();
        }
    },
    //券类别选中事件
    typeSelect: function (event, inst) {
        var text = event.valueText;
        var value = inst.getVal();
        index.GetType(value);
    },
    //获取即将到期的券
    GetAboutToExpireCoupon: function () {
        var postData = {};
        postData.PageIndex = index.pageIndex;
        postData.PageSize = 999;
        postData.PageType = 2;
        postData.MallID = $mid;
        postData.PlatformTypeList = [1];//H5中暂时只显示猫酷券
        invokeAPI($SiteDomain_API + "mycoupon/GetAboutToExpireCoupon", postData, {
            successCallback: function (res) {
                if (res.d != null) {
                    index.isData = true;
                    index.isAboutToExpireCoupon = true;
                    //下一页
                    index.pageIndex += 1;
                    //加载数据
                    index.LoadCouponData(res.d, "div_AboutToExpireCoupon", false);
                    $("#div_AboutToExpireCoupon").show();
                    $("#h_AboutToExpireCoupon").show();
                }
                index.pageIndex = 1;
                index.GetNotAboutToExpireCoupon();
            }
        });
    },
    //获取非即将到期的券
    GetNotAboutToExpireCoupon: function () {
        //判断是否还需要继续加载数据
        if (index.isOver) {
            return;
        }
        index.isOver = true;
        var postData = {};
        postData.PageIndex = index.pageIndex;
        postData.PageSize = index.pageSize;
        postData.PageType = 2;
        postData.MallID = $mid;
        postData.PlatformTypeList = [1];//H5中暂时只显示猫酷券
        invokeAPI($SiteDomain_API + "mycoupon/GetNotAboutToExpireCoupon", postData, {
            successCallback: function (res) {
                if (res.d == null) {
                    index.isOver = true;
                    index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                    return;
                }
                if (index.isAboutToExpireCoupon) {
                    $("#h_OtherCoupon").show();
                }
                index.isData = true;
                //下一页
                index.pageIndex += 1;
                //加载数据
                index.LoadCouponData(res.d, "div_OtherCoupon", false);
                //设置已加载数据的数量
                index.LoadDataCount += res.d.length;
                //是否结束下拉加载数据
                index.isOver = (res.d.length < index.pageSize) ? true : false;
                if (index.isOver) {
                    $('#loadmsg').html('以上为全部');
                }
                //隐藏无数据提示
                $(".nodatas").hide();
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //加载券数据 data:待加载的数据 id:待加载数据容器的ID  isExpire:true 已经过期 false:未过期
    LoadCouponData: function (data, id, isExpire) {
        for (var i = 0; i < data.length; i++) {
            var html = index.getCouponHtml(data[i], isExpire);
            $("#" + id).append(html);
        }
    },
    getCouponHtml: function (item, isExpire) {
        //取得模板
        var html = $($("#div_CouponTemplate")).clone().removeAttr("style").removeAttr("id");
        //设置券ID
        html.find("div:eq(0)").attr(CUtil.couponIDName, item.CouponID);
        //设置券ICON的CSS
        html.find("div:eq(1)").addClass("icobg" + item.Type);
        //设置券类型简称
        html.find("div:eq(3)").find("em").text(CUtil.GetCouponTypeName(item.Type));
        //跳转详情页面
        html.find("div:eq(6)").on("click", function () {
            //if (!isExpire) {
            //券删除功能去掉了，所以过期的券也从此处跳转
            CUtil.Jump(item.CouponID);
            //}
        });

        html.find("div:eq(6)").find("span:eq(0)").text(item.Name);
        //设置券副标题
        html.find("div:eq(6)").find("span:eq(1)").text(item.Subtitle);
        //设置有效期
        if (item.ValidityPeriodDescNew && item.ValidityPeriodDescNew.length > 0) {
            html.find("div:eq(6)").find("span:eq(2)").find("span:eq(0)").text(item.ValidityPeriodDescNew);
        }
        else {  //没有有效期的不展示
            html.find("div:eq(6)").find("span:eq(2)").hide();
        }
        //历史券中显示“已过期”或“已使用”或“已作废”或“冻结”的标记
        if (item.UseState == 1 || item.UseState == 2 || item.UseState == 5 || item.State == 2) {
            //当券不可用时，将该券前面的图标置为灰色
            html.find("div:eq(0)").find("div[class='event_box']").addClass("ctype_ddd");

            html.find("div:eq(6)").find("span:eq(4)").show();
            //已使用
            if (item.UseState == 1) {
                html.find("div:eq(6)").find("span:eq(4)").addClass("staleicon");
            } else if (item.UseState == 2) { //已过期
                var className = item.State == 2 ? "freezeicon" : "expiredicon"; //已过期且冻结时，优先显示冻结
                html.find("div:eq(6)").find("span:eq(4)").addClass(className);
            } else if (item.UseState == 3) { //未使用且冻结
                html.find("div:eq(6)").find("span:eq(4)").addClass("freezeicon");
            }
            else if (item.UseState == 5) { //已作废
                html.find("div:eq(6)").find("span:eq(4)").addClass("invalidicon");
            }
        }
        else {
            html.find("div:eq(6)").find("span:eq(4)").hide();
        }
        html.find("i:eq(2)").hide();

        return html;
    },
    //获取分类下的券
    GetCouponByType: function () {
        //判断是否还需要继续加载数据
        if (index.isOver) {
            return;
        }
        index.isOver = true;
        var postData = {};
        postData.PageIndex = index.pageIndex;
        postData.PageSize = index.pageSize;
        postData.PageType = 2;
        postData.CouponTypeList = [index.type];
        postData.SearchType = index.UseState;
        postData.MallID = $mid;
        postData.PlatformTypeList = [1];//H5中暂时只显示猫酷券
        invokeAPI($SiteDomain_API + "mycoupon/GetCouponByType", postData, {
            successCallback: function (res) {
                if (res.d == null) {
                    index.isOver = true;
                    index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                    return;
                }
                index.isData = true;
                //下一页
                index.pageIndex += 1;
                //加载数据
                index.LoadCouponData(res.d, "div_OtherCoupon", false);
                //设置已加载数据的数量
                index.LoadDataCount += res.d.length;
                //是否结束下啦加载数据
                index.isOver = (res.d.length < index.pageSize) ? true : false;
                if (index.isOver) {
                    $('#loadmsg').html('以上为全部');
                }
                //隐藏无数据提示
                $(".nodatas").hide();
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //获取历史券
    GetHistoryCoupon: function () {
        //判断是否还需要继续加载数据
        if (index.isOver) {
            return;
        }
        index.isOver = true;
        var postData = {};
        postData.PageIndex = index.pageIndex;
        postData.PageSize = index.pageSize;
        postData.PageType = 2;
        if (index.type > 0) {
            postData.CouponTypeList = [index.type];
        }
        postData.MallID = $mid;
        postData.PlatformTypeList = [1];//H5中暂时只显示猫酷券
        invokeAPI($SiteDomain_API + "mycoupon/GetHistoryCoupon", postData, {
            successCallback: function (res) {
                if (res.d == null) {
                    index.isOver = true;
                    index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                    return;
                }
                index.isData = true;
                //下一页
                index.pageIndex += 1;
                //加载数据
                index.LoadCouponData(res.d, "div_OtherCoupon", true);
                //设置已加载数据的数量
                index.LoadDataCount += res.d.length;
                //是否结束下啦加载数据
                index.isOver = (res.d.length < index.pageSize) ? true : false;
                if (index.isOver) {
                    $('#loadmsg').html('以上为全部');
                }
                //隐藏无数据提示
                $(".nodatas").hide();
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //通过券类型查询的数据
    GetType: function (type) {
        index.type = type;
        index.Controllers();
    },
    //通过券状态查询数据
    GetState: function (state) {
        index.UseState = state;

        //控制添加券按钮展示
        index.codeShow();

        index.Controllers();
    },
    //路由
    Controllers: function () {
        index.pageIndex = 1;
        index.isOver = false;
        index.isData = false;
        index.LoadDataCount = 0;
        $(".nodatas").hide();
        $("#div_AboutToExpireCoupon").hide();
        $("#h_AboutToExpireCoupon").hide();
        $("#div_AboutToExpireCoupon").html("");
        $("#h_OtherCoupon").hide();
        $("#div_OtherCoupon").html("");
        if (index.type == 0 && index.UseState == 1) {
            index.GetAboutToExpireCoupon();
        } else if (index.type == 0 && index.UseState == 3) {
            index.GetHistoryCoupon();
        } else {
            index.GetCouponByType();
        }
    }
};