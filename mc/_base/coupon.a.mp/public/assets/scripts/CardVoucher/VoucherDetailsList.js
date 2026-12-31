//最终返回的商家ID（核销商户控件）
var seller_shopIdList = [];
//最终返回的核销商户对象（核销商户控件）
var seller_mallShopList = [];
//最终返回的项目ID（适用项目控件）
var seller_mallIdList = [];

var VDLRule = {
    //临时记录ruleid，方便后面的查询快速查询【项目券模板ID】
    selectRuleID: 0,
    //临时记录ruleid，方便后面的查询快速查询【集团券模板ID】
    selectGroupRuleID: 0,
}

var VDL = function () {
    //页数
    var PageIndex = 1;
    //数量
    var PageSize = 20;

    var prePageId = ''

    var nextPageId = ''



    //适用项目上次选择的项目ID记录
    var joinmall_last_seller_mallIdList = [];
    //发券项目上次选择的项目ID记录
    var sendmall_last_seller_mallIdList = [];
    //核销项目上次选择的项目ID记录
    var operatormall_last_seller_mallIdList = [];

    //数据加载中
    var loading = false;

    //查找列表
    var getList = function (pageIndex, pageID, pageType) {
        if (loading) {
            ShowError("数据加载中， 请勿重复操作");
            return;
        }
        loading = true;

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = getPostData(pageIndex, pageID, pageType);
        postData.responseType = "json";

        var url = VDL.IsGroup ? "/api/coupon/GroupCouponInfo/VoucherDetailsListView" : "/api/coupon/CardVoucher/VoucherDetailsListView";
        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            url: url,
            contentType: "application/json;charset=UTF-8",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.code == 1 && res.data) {
                    var config = res.Config || {};
                    config.isGroup = !!VDL.IsGroup;
                    config.VCodeShow = res.data.VCodeShow;
                    var html = VDLListView.getListView(res.data, config);
                    $("#list").html(html);
                    $("#pager").html(res.data.pager);
                } else if (typeof res === "string") {
                    $("#list").html(res);
                } else {
                    $("#list").html("暂无数据");
                }

                loading = false;
                try {
                    if ($('#qtableCouponList').length > 0) {
                        // 如果表体只有 colspan 的"暂无数据"行，移除它让 DataTables 接管空状态显示
                        var $emptyRow = $('#qtableCouponList tbody tr td[colspan]').closest('tr');
                        if ($emptyRow.length) {
                            $emptyRow.remove();
                        }

                        // 销毁旧实例避免重复初始化冲突
                        if ($.fn.DataTable.isDataTable('#qtableCouponList')) {
                            $('#qtableCouponList').DataTable().destroy();
                        }

                        // 根据表头第二行实际列数动态生成 columns 配置，确保表头/表体列对齐
                        var columnCount = $('#qtableCouponList thead tr:eq(1) th').length;
                        var columns = [];
                        for (var ci = 0; ci < columnCount; ci++) {
                            columns.push({ defaultContent: '' });
                        }

                        $('#qtableCouponList').DataTable({
                            scrollY: "750px",
                            scrollX: true,
                            scrollCollapse: true,
                            paging: false,
                            order: [], //禁止自动排序
                            bSort: false, //禁止点击列自动排序
                            language: {
                                emptyTable: "暂无数据"
                            },
                            bFilter: false,   //去掉搜索框
                            info: "",         //去掉左下角信息
                            columns: columns, //明确列数避免参数推断错误
                            orderCellsTop: true //复合表头时使用第一行 thead 处理
                        });
                    }
                } catch (e) {
                    console.log(e)
                }

            },
            error: function () {
                loading = false;
                App.unblockUI(pageContent);
            }
        });
    }

    //获取查询条件对象
    var getPostData = function (pageIndex, pageID, pageType) {
        //获取表单中需要提交的数据
        var postData = jQuery.toObj("#form_ListSearch :input");

        postData.MallID = Tools.GetParam("mallID");
        postData.VCode = postData.VCode.replace(/ |\ /gi, '');

        postData.CardVoucherRuleID = VDLRule.selectRuleID;
        postData.GroupRuleID = VDLRule.selectGroupRuleID;

        postData.JoinMallIDList = joinmall_last_seller_mallIdList;
        postData.SendMallIDList = sendmall_last_seller_mallIdList;
        postData.OperatorMallIDIDList = operatormall_last_seller_mallIdList;

        //PutInChannelIDs 转为数组
        if (postData.PutInChannelIDs !== undefined && postData.PutInChannelIDs !== null && postData.PutInChannelIDs !== "") {
            postData.PutInChannelIDs = [postData.PutInChannelIDs];
        } else {
            postData.PutInChannelIDs = [];
        }

        //核销 项目/商户 ID集合
        postData.OperatorMallOrShopIDList = [];
        if (lastOperatorMallIDList.length > 0) { postData.OperatorMallOrShopIDList = postData.OperatorMallOrShopIDList.concat(lastOperatorMallIDList); }
        if (lastOperatorShopIDList.length > 0) { postData.OperatorMallOrShopIDList = postData.OperatorMallOrShopIDList.concat(lastOperatorShopIDList); }

        //转赠功能状态
        if (postData.IsDonation == 0) { postData.IsDonation = null; }

        postData.PageIndex = pageIndex;
        postData.PageSize = $("select[name='select-page-size']").val() || PageSize;
        postData.PageID = pageID;
        postData.PageType = pageType;

        return postData;
    }

    //判断是否任意搜索条件有值
    /*var searchDataCheck = function (postData) {
        var canSearch = false;
        if (postData.MPLevelType > 0) {
            return true;
        }
        if (postData.VCode) {
            return true;
        }
        if (postData.Name) {
            return true;
        }
        if (postData.GroupRuleNo || postData.RuleNo) {
            return true;
        }
        if (postData.PlatformType > 0 || postData.Type > 0 || postData.BlevelType > 0) {
            return true;
        }
        if (postData.CreateTimeBegin || postData.CreateTimeEnd) {
            return true;
        }
        if (postData.Mobile || postData.UserID > 0) {
            return true;
        }
        if (postData.Verification > 0 || postData.State > 0) {
            return true;
        }
        if (postData.EnableTimeBegin || postData.EnableTimeEnd) {
            return true;
        }
        if (postData.OverdueTimeBegin || postData.OverdueTimeEnd) {
            return true;
        }
        if (postData.PutInLevelType > 0 || postData.PutInChannelIDs) {
            return true;
        }

    }*/

    //导出excel
    var voucherDetailExport = function () {
        if (loading) {
            ShowError("数据加载中， 请勿重复操作");
            return;
        }
        loading = true;

        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        var postData = getPostData(1, 0, 0);

        var url = VDL.IsGroup ? "/api/coupon/GroupCouponInfo/voucherDetailExport" : "/api/coupon/CardVoucher/voucherDetailExport";

        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            timeout: 10000,
            contentType: "application/json;charset=UTF-8",
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.data.mess);
                loading = false;
                $('#divConfirm').modal('show');
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                loading = false;
            },
            complete: function (XMLHttpRequest, textStatus) {
                App.unblockUI(pageContent);
                loading = false;
                if (textStatus != "success") {
                    $("#divMsg").html("请等待一段时间后去下载页面下载");
                    $('#divConfirm').modal('show');
                }
            }
        });
    }

    //重置
    var resetSearch = function () {
        //1. 重置搜索条件
        $("input[name='VCode']").val("");
        $("input[name='Name']").val("");

        $('#s2id_txt_RuleNo').select2("val", "");
        $("#s2id_txt_RuleNo").find(".select2-chosen").text("");
        $("#txt_RuleNo").val("");
        $('#s2id_txt_GroupRuleNo').select2("val", "");
        $("#s2id_txt_GroupRuleNo").find(".select2-chosen").text("");
        $("#txt_GroupRuleNo").val("");
        $('#s2id_txt_Name').select2("val", "");
        $('#txt_Name').val("");
        $("#s2id_txt_Name").find(".select2-chosen").text("");
        VDLRule.selectRuleID = 0;
        VDLRule.selectGroupRuleID = 0;
        $("select[name='BlevelType']").val(0);

        $("select[name='PlatformType']").val(0);
        $("select[name='Type']").val(0);
        $("input[name='Mobile']").val("");
        $("input[name='UserID']").val("");
        $("select[name='Verification']").val(0);
        $("select[name='State']").val(0);
        $("input[name='EnableTimeBegin']").val("");
        $("input[name='EnableTimeEnd']").val("");
        $("input[name='OverdueTimeBegin']").val("");
        $("input[name='OverdueTimeEnd']").val("");
        $("select[name='PutInChannelIDs']").val("");
        $("input[name='ThirdPartyName']").val("");
        $("input[name='CreateTimeBegin']").val("");
        $("input[name='CreateTimeEnd']").val("");

        $("select[name='PutInLevelType']").val(0);
        $("select[name='IsDonation']").val(0);
        $("input[name='ThirdPartyIDs']").val("");
        $("input[name='ThirdPartyItemIDs']").val("");
        $("input[name='BussinessIDs']").val("");
        $("input[name='TraceIDs']").val("");

        $("select[name='UseState']").val(0);
        $("select[name='VerificationSource']").val(0);
        $("input[name='OperatorTimeBegin']").val("");
        $("input[name='OperatorTimeEnd']").val("");
        $("input[name='OperatorMallOrShopNameList']").val("");
        $("input[name='OperatorName']").val("");

        joinmall_last_seller_mallIdList = [];
        sendmall_last_seller_mallIdList = [];
        operatormall_last_seller_mallIdList = [];
        $("#joinMallNameShow").val("");
        $("#mallNameShow").val("");
        $("#OperatorMallNameShow").val("");
        $("#sendMallNameShow").val("");

        //核销对象 - 上次选择的项目ID集合
        lastOperatorMallIDList = [];
        lastOperatorMallNameShow = "";
        //核销对象 - 上次选择的商户ID集合
        lastOperatorMallShopList = [];
        lastOperatorShopIDList = [];
        lastOperatorMallShopNameShow = "";

        //时间默认值（重置可以清除时间默认值，但是需要选择一个别的条件才行）
        //setCreateTimeScopeDefault();

        //2.重置列表（重置查询条件后不会自动做查询）
        //getList(1);
    }

    //初始化适用项目控件数据
    //type：1|编辑，2|查看
    var InitSelMallList = function (type) {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
         $("#seller_Mall_Content").html($('#mallShowTemplate').html());
        window.dialogMallShow.init();
        App.unblockUI(pageContent);

        if (type == 2) {
            $("#btnConfirmSeller").hide();
        }
        $('#seller_Mall_Modal').modal('show');
        // $.ajax({
        //     type: "Get",
        //     xhrFields: { withCredentials: true },
        //     url: "/Module/MallShow?mgroupID=" + $("#GroupID").val(),
        //     success: function (res) {
        //         console.log(res)
        //         $("#seller_Mall_Content").html($('#mallShowTemplate').html());
        //         window.dialogMallShow.init();
        //         App.unblockUI(pageContent);

        //         if (type == 2) {
        //             $("#btnConfirmSeller").hide();
        //         }
        //         $('#seller_Mall_Modal').modal('show');
        //     },
        //     error: function (res) {
        //         App.showTips('加载数据失败!');
        //         App.unblockUI(pageContent);
        //     }
        // });
    }

    //初始化商户控件数据
    //type：1|编辑，2|查看
    var initSelShopList = function (type) {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $("#seller_Shop_Content").html($('#shopShowTemplate').html());
        window.dialogShopShow.init();
        App.unblockUI(pageContent);

        if (type == 2) {
            $("#btnShopConfirmSeller").hide();
        }
        $('#seller_Shop_Modal').modal('show');
        // $.ajax({
        //     type: "Get",
        //     xhrFields: { withCredentials: true },
        //     url: "/Module/ShopShow",
        //     success: function (res) {
        //         $("#seller_Shop_Content").html($('#shopShowTemplate').html());
        //         window.dialogShopShow.init();
        //         App.unblockUI(pageContent);

        //         if (type == 2) {
        //             $("#btnShopConfirmSeller").hide();
        //         }
        //         $('#seller_Shop_Modal').modal('show');
        //     },
        //     error: function (res) {
        //         App.showTips('加载数据失败!');
        //         App.unblockUI(pageContent);
        //     }
        // });
    }

    //核销对象 - 上次选择的项目ID集合
    var lastOperatorMallIDList = [];
    var lastOperatorMallNameShow = "";
    //核销对象 - 上次选择的商户ID集合
    var lastOperatorMallShopList = [];
    var lastOperatorShopIDList = [];
    var lastOperatorMallShopNameShow = "";
    //获取核销对象的 核销商户 弹窗的初始化选中数据
    var getInitMallShopList = function () {
        seller_mallShopList = lastOperatorMallShopList;

        if (seller_mallShopList.length == 0) {
            for (var i = 0; i < VDL.allMallInfoList.length; i++) {
                var mallInfo = VDL.allMallInfoList[i];
                seller_mallShopList.push({ MallID: mallInfo.ID, MallName: mallInfo.Name, ShopIDs: [] });
            }
        }
    }

    //将选择项目或商户的名称展示在文本框中
    var setMallShopNameShow = function () {
        var lastOperatorNameShow = "";
        if (lastOperatorMallNameShow != "") {
            lastOperatorNameShow = lastOperatorMallNameShow;
        }
        if (lastOperatorMallShopNameShow != "") {
            if (lastOperatorNameShow != "") {
                lastOperatorNameShow = lastOperatorNameShow + "；" + lastOperatorMallShopNameShow;
            }
            else {
                lastOperatorNameShow = lastOperatorMallShopNameShow;
            }
        }
        $("#operatorJoinShowName").val(lastOperatorNameShow);
    }

    var btnConfirmSellerClick = function () { };

    var btnShopConfirmSellerClick = function () { };


    var handleForm = function (obj) {
        var _that = obj;

        //初始日期
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });
        //初始日期2
        $('.date-picker2').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            //clearBtn: true,
            format: 'yyyy-mm-dd'
        });

        //发券时间默认显示为最近1个月
        setCreateTimeScopeDefault();

        //查询按钮点击事件
        $("#btnSearch").click(function () {
            getList(PageIndex);
        });

        //重置按钮点击事件
        $(document).delegate("#btnSearchReset", "click", resetSearch);

        //导出券数据 按钮点击事件
        $("#btnExport").click(function () {
            voucherDetailExport();
        });

        //券码输入
        $("#txt_Vcode").bind('input propertychange', function () {
            $(this).val(_that.formatVCode($(this).val(), ' '));
        });

        //更多高级查询条件 展开收缩
        $(".showmore").click(function () {
            if ($(this).hasClass("togclass")) {
                $(this).removeClass("togclass");
                $(this).find(".inner").text("更多高级查询条件");
                $(this).siblings(".qshowcons").css("max-height", "165px");
            } else {
                $(this).addClass("togclass");
                $(this).find(".inner").text("收起");
                $(this).siblings(".qshowcons").css("max-height", "inherit");
            };
        });

        //券列表，所有查看详情 点击事件
        $(document).delegate("#qtableCouponList a[class='a_couponDesc']", "click", function () {
            var desc = $(this).data("desc");
            var title = $(this).data("title");
            $("#div_CouponDescTitle").html(title);
            $('#div_CouponDescHtml').html(desc);
            $('#div_ShowCouponDesc').modal('show');
        });

        //券列表，查看适用项目 点击事件
        $(document).delegate("#qtableCouponList a[class='a_JoinMall']", "click", function () {
            seller_mallIdList = [];
            var desc = $(this).data("desc");
            desc = desc + ""; //如果只有一个ID，防止自动变更int类型
            seller_mallIdList = desc.split(",");
            InitSelMallList(2);
        });

        //券列表，查看核销商户 点击事件
        $(document).delegate("#qtableCouponList a[class='a_JoinShop']", "click", function () {
            seller_mallShopList = [];
            //适用项目
            var joinMallList = $(this).data("joinmalljson");
            //核销商户
            var joinShopList = $(this).data("joinshopjson");




            seller_mallShopList = shopShow.getChoseResult(joinMallList, joinShopList);
            console.log('33', seller_mallShopList);
            initSelShopList(2);
        });

        //表格点击后添加选中效果
        $(document).delegate("#qtableCouponList td", "click", function () {
            $("#qtableCouponList tr.trsd").removeClass('trsd');
            $(this).parent('tr').addClass('trsd');
        });

        //核销对象选择弹窗 点击事件
        $(document).delegate("#div_OperatorJoinIDList", "click", function () {
            var veri = Number($("input[name='search_Verification']:checked").val());
            if (veri == 2) {    //项目
                seller_mallIdList = lastOperatorMallIDList;
                btnConfirmSellerClick = function () {
                    //保存本次选择
                    lastOperatorMallIDList = seller_mallIdList;
                    lastOperatorMallNameShow = getMallShowName("；");

                    //将选择项目或商户的名称展示在文本框中
                    setMallShopNameShow();
                }

                InitSelMallList(1);
            }
            else if (veri == 3) {
                getInitMallShopList();

                btnShopConfirmSellerClick = function () {
                    //保存本次选择
                    lastOperatorMallShopList = seller_mallShopList;
                    lastOperatorMallShopNameShow = quanGlobalMasl.getShopShowName("；");
                    lastOperatorShopIDList = seller_shopIdList;

                    //将选择项目或商户的名称展示在文本框中
                    setMallShopNameShow();
                }

                initSelShopList(1);

            }
        });

        //适用项目查询条件 点击弹出选择项目控件 事件
        $(document).delegate("#div_JoinMallIDList", "click", function () {
            seller_mallIdList = joinmall_last_seller_mallIdList;

            btnConfirmSellerClick = function () {
                //保存本次选择
                joinmall_last_seller_mallIdList = seller_mallIdList;
                //将选择项目的名称展示在文本框中
                $("#joinMallNameShow").val(getMallShowName("；"));
            }

            InitSelMallList(1);
        });

        //发券项目查询条件 点击弹出选择项目控件 事件
        $(document).delegate("#div_SendMallList", "click", function () {
            seller_mallIdList = sendmall_last_seller_mallIdList;

            btnConfirmSellerClick = function () {
                //保存本次选择
                sendmall_last_seller_mallIdList = seller_mallIdList;
                //将选择项目的名称展示在文本框中
                $("#sendMallNameShow").val(getMallShowName("；"));
            }

            InitSelMallList(1);
        });

        //核销项目查询条件 点击弹出选择项目控件 事件
        $(document).delegate("#div_OperatorMallList", "click", function () {
            seller_mallIdList = operatormall_last_seller_mallIdList;

            btnConfirmSellerClick = function () {
                //保存本次选择
                operatormall_last_seller_mallIdList = seller_mallIdList;
                //将选择项目的名称展示在文本框中
                $("#OperatorMallNameShow").val(getMallShowName("；"));
            }

            InitSelMallList(1);
        });

        //适用项目控件 确定按钮 点击事件
        $(document).delegate("#btnConfirmSeller", "click", function () {
            btnConfirmSellerClick();
        });

        //核销商户控件 确定按钮 点击事件
        $(document).delegate("#btnShopConfirmSeller", "click", function () {
            btnShopConfirmSellerClick();
        });

        //券生命周期按钮点击事件
        $(document).delegate("a[name='a_couponLife']", "click", function () {
            //获取选择的券信息
            var tr = $(this).parent().parent();
            window.tr = tr;
            var couponInfo = {
                couponID: $(tr).children("td[name='id']").html(),
                ruleNo: $(tr).children("td[name='ruleNo']").children("a").html(),
                name: $(tr).children("td[name='name']").html(),
                platformType: $(tr).children("td[name='platformType']").html(),
                type: $(tr).children("td[name='type']").html(),
                vcode: $(tr).children("td[name='vcode']").html(),
                useState: $(tr).children("td[name='useState']").html()
            };
            if (couponInfo.ruleNo == undefined) {
                couponInfo.ruleNo = $(tr).children("td[name='ruleNo']").html();
            }
            if (VDL.IsGroup) {
                couponInfo.ruleNo = $(tr).children("td[name='groupRuleNo']").children("a").html();
            }

            var pageContent = $('#list');
            App.blockUI(pageContent, false);
            var postData = {
                MallID: $(tr).children("td[name='id']").data("mallid"),
                CVIID: couponInfo.couponID
            };
            $.ajax({
                type: "Post",
                data: postData,
                url: "/api/coupon/Api/CouponLife/GetLifeListByCoupon",
                success: function (res) {
                    App.unblockUI(pageContent);
                    var lifecycleListHtml = VDL.lifecycleListTemp({ listData: res.Data, couponInfo: couponInfo });
                    $("#div_CouponLifeCycleHtml").html(lifecycleListHtml);
                    $("#div_ShowCouponLifeCycle").modal("show");
                },
                error: function (a, b, c) {
                    App.unblockUI(pageContent);
                }
            });
        });
    }

    //发券时间默认显示为最近1个月
    function setCreateTimeScopeDefault() {
        var today = new Date();
        today.setMonth(today.getMonth() - 1);
        $("#txt_CreateTimeBegin").val(moment(today).format('YYYY-MM-DD'));
        $("#txt_CreateTimeEnd").val(moment(new Date()).format('YYYY-MM-DD'));
    }

    //地址栏带查询条件处理
    function urlSearchInit() {
        //手机号
        var mobile = Tools.GetParam("Mobile");
        if (mobile != null) {
            $("input[name='Mobile']").val(mobile);
        }
        //用户UID
        var userID = Tools.GetParam("uid");
        if (userID != null) {
            $("input[name='UserID']").val(userID);
        }
        //券码
        var vcode = Tools.GetParam("VCode");
        if (vcode != null) {
            $("input[name='VCode']").val(vcode);
        }
        //发券业务
        var picID = Tools.GetParam("picID");
        if (picID != null) {
            $("select[name='PutInChannelIDs']").val(picID);
        }
        //券使用状态
        var useState = Tools.GetParam("UseState");
        if (useState != null) {
            $("select[name='UseState']").val(useState);
        }
        //三级渠道ID
        var businessID = Tools.GetParam("businessID");
        if (businessID != null) {
            $("input[name='BussinessIDs']").val(businessID);
        }

        //券模板编号
        var ruleNo = Tools.GetParam("ruleNo");
        if (ruleNo != null) {
            var ruleNoLevelType = autoComplete.getLevelTypeByRuleNo(ruleNo);
            if (ruleNoLevelType == 1) {
                $("#s2id_txt_RuleNo").find(".select2-chosen").text(ruleNo);
                $("#txt_RuleNo").val(ruleNo);
            }
            else if (ruleNoLevelType == 2) {
                $("#s2id_txt_GroupRuleNo").find(".select2-chosen").text(ruleNo);
                $("#txt_GroupRuleNo").val(ruleNo);
            }
        }
    }

    //初始化    
    return {
        init: function () {
            handleForm(this);
            initAutoCompleteForPage();
            urlSearchInit();
            getList(PageIndex);
            windows.getList = getList;
        },
        formatVCode: function (vcode_old, char) {
            var vcode = vcode_old.replace(/ |\ /gi, '');
            var newVCode = "";
            for (var i = 0; i < vcode.length; i++) {
                if (i % 4 == 0 && i > 0) {
                    newVCode += char;
                }
                newVCode += vcode[i];
            }
            return newVCode;
        },
        getList: getList,
        //券生命周期弹窗模板
        lifecycleListTemp: null
    };

    //为当前页面初始化自动补全事件
    function initAutoCompleteForPage() {
        //初始化集团券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_GroupRuleNo"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: $("#GroupID").val(),
                    blevelType: 1
                };
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_GroupRuleNo").val(repo.ruleno);
                VDLRule.selectGroupRuleID = repo.name == "" ? 0 : repo.id;
                return autoComplete.pubFormatSelectionPart(repo);
            }
        });

        //初始化项目券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_RuleNo"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                var autoParams = {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                };
                if (VDL.IsGroup) { //集团层
                    autoParams.groupID = $("#GroupID").val();
                    autoParams.mallID = 0;
                    autoParams.blevelType = 3;
                }
                else { //项目层
                    autoParams.groupID = 0;
                    autoParams.mallID = Tools.GetParam('mallID');
                    autoParams.blevelType = 6;
                }
                return autoParams;
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_RuleNo").val(repo.ruleno);
                VDLRule.selectRuleID = repo.name == "" ? 0 : repo.id;
                return autoComplete.pubFormatSelectionPart(repo);
            }
        });

        //初始化券模板名称
        autoComplete.initAutoComplete({
            input: $("#txt_Name"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                var autoParams = {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10
                };
                if (VDL.IsGroup) { //集团层
                    autoParams.groupID = $("#GroupID").val();
                    autoParams.mallID = 0;
                    autoParams.blevelType = 1;
                }
                else { //项目层
                    autoParams.groupID = 0;
                    autoParams.mallID = Tools.GetParam('mallID');
                    autoParams.blevelType = 6;
                }
                return autoParams;
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                return autoComplete.ruleNameFormatSelection(repo, VDLRule);
            }
        });
    };

}();