/// <reference path="../../plugins/jquery-1.10.2.min.js" />

//最终返回的商场ID
var seller_mallIdList = [];
var CVL = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //数据
    PageData: [],
    //导入ID
    ImportID: 0,
    //ErrList导出错误数据
    ErrList: {},
    //编号
    RuleNo: "",
    //是否启用微信券体系
    IsWXCoupon: true,
    //导出地址
    ImportUrl: "",
    //临时记录ruleid，方便后面的查询快速查询
    selectRuleID: "",

    //初始化
    init: function () {
        CVL.InitScroll();

        CVL.initDate();

        CVL.PageSelect(1);

        $("#inlineRadio1").click(function () {
            $("[name='thirdcodestorereduice']").addClass("sr-only");
            $("[name='thirdcodestoreadd']").removeClass("sr-only");
        });

        $("button[name='btn_esc']").click(function (e) {
            $("#div_UpdateStoreCount").modal('hide');
        });

        $("#inlineRadio2").click(function () {
            $("[name='thirdcodestorereduice']").removeClass("sr-only");
            $("[name='thirdcodestoreadd']").addClass("sr-only");
        });

        //只看有可用库存的券模板勾选事件
        $(document).delegate("#cb_isStock", "change", function () {
            CVL.PageSelect(1);
        });
    },

    //分页
    PageSelect: function (pageIndex) {
        var postData = {};
        postData.cvr = {};
        postData.cvr.GroupID = Tools.GetParam("mgroupID");
        postData.cvr.RuleNo = $("#txt_RuleNo").val().trim();
        postData.cvr.Name = $("#txt_Name").val().trim();
        postData.cvr.Type = $("#sel_Type").val();
        postData.cvr.State = $("#ddl_Status").val();
        postData.cvr.Verification = $("#ddl_Verification").val();
        postData.cvr.ID = CVL.selectRuleID;
        //只看有可用库存的券模板
        postData.isStock = $("#cb_isStock").prop("checked");

        //创建时间范围查询（有值才进行赋值）
        var createTimeBegin = $("#txt_CreateTimeBegin").val();
        var createTimeEnd = $("#txt_CreateTimeEnd").val();
        
        // 验证创建时间：结束时间不能早于开始时间
        if (createTimeBegin && createTimeEnd) {
            if (new Date(createTimeEnd) < new Date(createTimeBegin)) {
                ShowErrMess('创建时间结束日期不能早于开始日期', true);
                return;
            }
        }
        
        if (createTimeBegin) {
            postData.createTimeBegin = createTimeBegin;
        }
        if (createTimeEnd) {
            postData.createTimeEnd = createTimeEnd;
        }

        //修改时间范围查询（有值才进行赋值）
        var updateTimeBegin = $("#txt_UpdateTimeBegin").val();
        var updateTimeEnd = $("#txt_UpdateTimeEnd").val();
        
        // 验证修改时间：结束时间不能早于开始时间
        if (updateTimeBegin && updateTimeEnd) {
            if (new Date(updateTimeEnd) < new Date(updateTimeBegin)) {
                ShowErrMess('修改时间结束日期不能早于开始日期', true);
                return;
            }
        }
        
        if (updateTimeBegin) {
            postData.updateTimeBegin = updateTimeBegin;
        }
        if (updateTimeEnd) {
            postData.updateTimeEnd = updateTimeEnd;
        }

        postData.pageIndex = CVL.PageIndex = pageIndex;
        postData.pageSize = CVL.PageSize;

        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: postData,
            url: "/GroupRule/CardVoucherPage",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    CVL.PageData = res;
                    CVL.LoadData(res);
                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //加载数据
    LoadData: function (pageData) {

        $("#tbody_Data").html("");
        if (pageData.data == undefined) {
            pageData.data = pageData.Data;
            pageData.page = pageData.Page;
        }

        if (pageData.data.length == 0) {
            $("#tbody_Data").append("<tr><td colspan=\"999\" style=\"text-align: center;\">暂无数据</td></tr>")
        }
        $(pageData.data).each(function (index, item) {

            var html = $($("#CVLTemplate").text()).clone();
            html.removeClass("Hide");

            html.find('td:eq(0)').html(item.ID)
            html.find('td:eq(1)').html(item.RuleNo);
            html.find('td:eq(2)').html(item.TypeDesc);
            html.find('td:eq(3)').text(item.Name);
            //设置减免金额/抵扣额度
            switch (Number(item.Type)) {
                case 1:
                    html.find('td:eq(4)').text(item.ReduceMoney + "元");
                    break;
                case 2:
                    html.find('td:eq(4)').text(item.DiscountAmount + "折");
                    break;
                case 3:
                case 7:
                    var str = "";
                    if (item.ExchangeInfo != null) {
                        if (item.ExchangeInfo.length > 15) {
                            str = item.ExchangeInfo.substring(0, 15) + "...";
                            html.find('td:eq(4)').text(str).attr("Title", item.ExchangeInfo);
                        } else {
                            html.find('td:eq(4)').text(item.ExchangeInfo);
                        }
                    }
                    break;
                case 4:
                    var str = "";
                    if (item.YouHuiInfo.length >= 15) {
                        str = item.YouHuiInfo.substring(0, 15) + "...";
                        html.find('td:eq(4)').text(str).attr("Title", item.YouHuiInfo);
                    } else {
                        html.find('td:eq(4)').text(item.YouHuiInfo);
                    }
                    break;
                case 5:
                    html.find('td:eq(4)').text("抵消" + (item.InsteadMoney > 0 ? item.InsteadMoney + "元" : item.InsteadTime + "分钟"));
                    break;
                default:
                    html.find('td:eq(4)').text(item.ReduceMoney);
                    break;
            }

            //设置抵扣条件
            var deductible = "--";
            var typeInt = Number(item.Type);
            if (typeInt == 1 || typeInt == 2) {
                if (Number(item.Deductible) > 0) {
                    deductible = "满" + item.Deductible + "元";
                }
            }
            html.find('td:eq(5)').text(deductible);

            html.find('td:eq(6)').text(CVL.getMoneyDesc(item.SingleCosts));
            html.find('td:eq(7)').text(CVL.getMoneyDesc(item.Subsidy));

            html.find('td:eq(8)').text(item.IndateDesc);
            html.find('td:eq(9)').text(item.StoreCount);
            if (CVL.PermissionEdit == 'True') {
                var td8 = "{0}&nbsp;<i class='icon-edit mouseHand' onclick='CVL.ShowUpdateStoreCountDiv({1},{2},\"{3}\",{4},{5},{6})'></i>";
                td8 = td8.format(item.StoreOverCount, item.ID, item.IsThirdVCode, item.RuleNo, item.StoreCount, item.StoreOverCount, 'this');
                html.find('td:eq(10)').html(td8);
            }
            else {
                html.find('td:eq(10)').html(item.StoreOverCount);
            }

            //适用商场
            html.find('td:eq(11)').click(function () {
                CVL.showJoinMall(item.JoinMallList);
            });

            var updateusername = "";
            if (item.UpdateName) {
                updateusername = item.UpdateName;
            }
            else {
                updateusername = item.CreateName;
            }
            var verificationstrmsg = "";
            if (item.Verification == 2) {
                verificationstrmsg = "商场";
            }
            if (item.Verification == 3) {
                verificationstrmsg = "商户";
            }
            html.find('td:eq(12)').text(verificationstrmsg);

            //核销商户
            if (item.Verification == 3) {
                html.find('td:eq(13) a span').text(item.JoinShopList.length);
                html.find('td:eq(13)').click(function () {
                    CVL.showJoinShop(item.JoinMallList, item.JoinShopList);
                });
            }
            else {
                html.find('td:eq(13) a').hide();
            }

            html.find('td:eq(14)').text((moment(item.CreateTime).format("YYYY-MM-DD HH:mm:ss")));
            html.find('td:eq(15)').text((moment(item.UpdateTime).format("YYYY-MM-DD HH:mm:ss")) + "," + updateusername);


            //“操作”列
            var operateTD = html.find('td:eq(16)');
            //编辑
            operateTD.find('a[name="a_list_edit"]').click(function () {
                window.open("CardVoucherEdit?cvrid=" + item.ID + "&mgroupID=" + Tools.GetParam("mgroupID") + "&cvTypeID=" + item.Type);
            });

            //复制
            operateTD.find('a[name="a_list_copy"]').click(function () {
                CVL.copy(item.ID, item.Name);
            });

            //删除
            operateTD.find('a[name="a_list_delete"]').click(function () {
                CVL.Delete(item.ID);
            });


            if (!item.IsPutIn) {
                if (!item.IsDistrib) {  //没有投放和分配过，才显示删除按钮
                    operateTD.find('a[name="a_list_delete"]').show();
                }
                //没有投放过时，不显示去投放按钮
                operateTD.find('a[name="a_list_putin"]').hide();
            }
            //是否分配过
            if (!item.IsDistrib) {
                operateTD.find('a[name="a_list_distrib"]').hide();
            }

            //商户核销才显示导出适用商户按钮
            if (item.Verification == 3) {
                operateTD.find('a[name="a_list_joinshopexport"]').show();
                operateTD.find('a[name="a_list_joinshopexport"]').click(function () {
                    CVL.joinShopExport(item.ID);
                });
            }

            $("#tbody_Data").append(html);
            $("#divList").scroll();
        });
        //加载分页
        $("#div_Page").html(pageData.page);
        //设置减免金额/抵扣额度
        switch (Number($("#ddl_CVType").val())) {
            case 1:
                $(".th_changeOne").show();
                $(".th_reduceMoney").show();
                break;
            case 3:
            case 4:
                $(".th_changeOne").hide();
                $(".th_reduceMoney").hide();
                break;
            case 2:
            case 5:
                $(".th_changeOne").show();
                $(".th_reduceMoney").show();
                $("#th_changeOne").text("折扣额度");
                $(".th_reduceMoney").hide();
                break;
        }
    },
    //适用商户导出excel
    joinShopExport: function (ruleID) {
        if (CVL.loading) {
            ShowError("数据加载中， 请勿重复操作");
            return;
        }
        CVL.loading = true;

        var postData = {
            GroupID: Tools.GetParam("mgroupID"),
            RuleID: ruleID
        }

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "Post",
            contentType: "application/json",
            data: JSON.stringify(postData),
            timeout: 10000,
            url: "/CardVoucher/JoinShopExport",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsgConfirm").modal('show');
                $("#divMsg").html(res.Message);
                CVL.loading = false;
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                CVL.loading = false;

                $("#divMsgConfirm").modal('show');
                $("#divMsg").html("导出出错了，请刷新页面后重试");
            },
            complete: function (XMLHttpRequest, textStatus) {
                App.unblockUI(pageContent);
                CVL.loading = false;
                if (textStatus != "success") {
                    $("#divMsgConfirm").modal('show');
                    $("#divMsg").html("请等待一段时间后去下载页面下载");
                }
            }
        });
    },
    //获取金额展示描述
    getMoneyDesc: function (money) {
        var moneyDesc = "--";
        if (Number(money) > 0) {
            moneyDesc = money + "元";
        }
        return moneyDesc;
    },

    //删除
    Delete: function (id) {
        if (id <= 0) { return; }

        $("#p_confirmBody_delete").show();
        $("#p_confirmBody_copy").hide();
        $('#divConfirm').modal('show');
        $('#btnConfirm').unbind().click(function () {
            var postData = {};
            postData.id = id;
            postData.mgroupID = Tools.GetParam("mgroupID");
            $.ajax({
                type: "Post",
                data: postData,
                url: "/GroupRule/CardVoucherDelete",
                success: function (res) {
                    if (res.Code == 1) {
                        $("#div_DelMess").html(res.Message);
                        $("#div_DelCoupon").modal('show');
                        setTimeout(function () {
                            $("#div_DelCoupon").modal('hide');
                            CVL.PageSelect(CVL.PageIndex);
                        }, 2000);
                    } else {
                        ShowErrMess(res.Message, true);
                    }
                },
                error: function (a, b, c) {
                }
            });
        });
    },
    //复制
    copy: function (id, name) {
        if (id <= 0) { return; }

        $("#p_confirmBody_copy span").html(name);
        $("#p_confirmBody_delete").hide();
        $("#p_confirmBody_copy").show();
        $("#divConfirm").modal('show');
        $('#btnConfirm').unbind().click(function () {
            var postData = {};
            postData.id = id;
            postData.mgroupID = Tools.GetParam("mgroupID");
            $.ajax({
                type: "Post",
                data: postData,
                url: "/GroupRule/CardVoucherCopy",
                success: function (res) {
                    $("#divConfirm").modal('hide');
                    ShowErrMess(res.Message, true);
                    CVL.PageSelect(CVL.PageIndex);
                },
                error: function (a, b, c) {
                }
            });
        });
    },

    //显示适用商场
    showJoinMall: function (joinMallList) {
        seller_mallIdList = [];
        for (var i = 0; i < joinMallList.length; i++) {
            seller_mallIdList.push(joinMallList[i].ID);
        }
        CVL.initJoinMallSel();
    },
    //显示适用商户
    showJoinShop: function (joinMallList, joinShopList) {
        seller_mallShopList = shopShow.getChoseResult(joinMallList, joinShopList);
        CVL.initSelShopList();
    },
    //初始化商场选择控件
    initJoinMallSel: function () {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Module/MallShow",
            success: function (res) {
                $("#seller_Mall_Content").html(res);
                App.unblockUI(pageContent);

                $("#btnConfirmSeller").hide();
                $('#seller_Mall_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    },
    //初始化商户控件数据
    initSelShopList: function () {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Module/ShopShow",
            success: function (res) {
                $("#seller_Shop_Content").html(res);
                App.unblockUI(pageContent);

                $("#btnShopConfirmSeller").hide();
                $('#seller_Shop_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    },
    //时间格式化
    GetTime: function (time) {
        return (time.indexOf('Date') == 1 ? (Tools.DateFormat(time)).substring(0, 10) : time.substring(0, 10))
    },

    //显示修改库存的DIV  券模板ID、是否使用第三方券，券模板编号、券模板名称、总库存、可用库存
    ShowUpdateStoreCountDiv: function (id, isThirdVCode, ruleNo, storeCount, storeOverGount, _that) {
        $("#txt_UpdateStoreCount").val("");
        $("#txt_LessenStoreCount").val("");
        $("#td_RuleNo").html(ruleNo);

        $("#td_Name").html($(_that).parent().siblings().eq(3).html());
        $("#td_StoreCount").html(storeCount);
        $("#td_StoreOverGount").html(storeOverGount);

        $("#div_usc1").show();
        $("#btn_USC").unbind().click(function () {
            CVL.UpdateStoreCount(id);
        });
        $("#div_UpdateStoreCount").modal('show');
    },
    //更新库存
    UpdateStoreCount: function (id) {
        if ($("#txt_UpdateStoreCount").val().getBytesLength() == 0) {
            if ($("#inlineRadio3").is(":checked")) {
                ShowErrMess('请输入需要增加的库存数量', true);
                return true;
            }
            else {
                ShowErrMess('请输入需要减少的库存数量', true);
                return true;
            }
        }
        if (!Tools.isPositiveNum($("#txt_UpdateStoreCount").val())) {
            ShowErrMess('库存的数量必须为正整数', true);
            return true;
        }
        if ($("#inlineRadio3").is(":checked")) {
            if (Number($("#txt_UpdateStoreCount").val()) > 1000000) {
                ShowErrMess('单次增加库存数量不能超过100万！', true);
                return true;
            }
            if ((Number($("#txt_UpdateStoreCount").val()) + Number($("#td_StoreCount").html())).toString().length > 9) {
                ShowErrMess('库存总量不能超过九位数！', true);
                return true;
            }
        }
        if ($("#inlineRadio4").is(":checked")) {
            if (Number($("#txt_UpdateStoreCount").val()) > Number($("#td_StoreOverGount").html())) {
                ShowErrMess('可用库存不足', true);
                return true;
            }
        }
        $("#btn_USC").attr("disabled", true).text("数据提交中...");
        var postData = {};
        postData.id = id;
        postData.groupID = Tools.GetParam("mgroupID");
        if ($("#inlineRadio3").is(":checked")) {
            postData.storeCount = $("#txt_UpdateStoreCount").val().trim();
        }
        else {
            postData.storeCount = '-' + $("#txt_UpdateStoreCount").val().trim();
        }

        $.ajax({
            type: "Post",
            data: postData,
            url: "/GroupRule/OperatingCouponRuleStoreCount",
            success: function (res) {
                if (res.Code == 1) {
                    CVL.PageSelect(CVL.PageIndex);
                    $("#div_UpdateStoreCount").modal('hide');
                }
                ShowErrMess(res.Message, true);
                $("#btn_USC").removeAttr("disabled", true).text("确定");
            },
            error: function (a, b, c) {
                ShowErrMess("操作失败", true);
                $("#btn_USC").removeAttr("disabled", true).text("确定");
            }
        });
    },

    //为当前页面初始化自动补全事件
    initAutoCompleteForPage: function () {
        //初始化集团券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_RuleNo"),
            url: "/Service/AutoCompleteSuggestForCVR",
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
                $("#txt_RuleNo").val(repo.ruleno);
                CVL.selectRuleID = repo.id;
                if (repo.id != "-1") {
                    $("#txt_Name").val(repo.name);
                } else {
                    $("#txt_Name").val("");
                }
                return repo.ruleno;
            }
        });
    },
    //点击券投放渠道按钮，跳转券投放渠道
    turnToCouponPutIn: function (_that) {
        var ruleid = $(_that).parent().siblings().eq(0).text();
        window.open(Menu.siteUrl + "GroupPICM/CardVoucherPutInChannel" + location.search + "&PlatformType=1&ruleid=" + ruleid);
    },
    //点击券分配详情按钮，跳转券分配列表页面
    turnToBelong: function (_that) {
        var ruleid = $(_that).parent().siblings().eq(0).text();
        window.open(Menu.siteUrl + "GroupBelong/list" + location.search + "&ruleid=" + ruleid);
    },

    //初始化操作按钮滚动事件
    InitScroll: function () {
        $("#divList").scroll(function () {//给table外面的div滚动事件绑定一个函数
            var right = $("#divList table").width() - $("#divList").width() - $("#divList").scrollLeft();//获取滚动的距离
            var trs = $("#divList table tr");//获取表格的所有tr
            trs.each(function (i) {//对每一个tr（每一行）进行处理
                $(this).children("td[name='scrollFixed']").css({ "position": "relative", "top": "0px", "right": right, "background-color": "white" });
            });
        });
    },

    //初始化日期选择器
    initDate: function () {
        var today = new Date();
        var oneYearAgo = new Date();
        oneYearAgo.setFullYear(today.getFullYear() - 1);

        // 设置创建时间开始日期选择器
        $('#txt_CreateTimeBegin').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd',
            endDate: today  // 开始日期不能晚于今天
        });

        // 设置创建时间结束日期选择器
        $('#txt_CreateTimeEnd').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd',
            endDate: today  // 结束日期不能晚于今天
        });

        // 设置修改时间开始日期选择器
        $('#txt_UpdateTimeBegin').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd',
            endDate: today  // 开始日期不能晚于今天
        }).datepicker('setDate', oneYearAgo); // 直接设置日期值

        // 设置修改时间结束日期选择器
        $('#txt_UpdateTimeEnd').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd',
            endDate: today,  // 结束日期不能晚于今天
            //startDate: oneYearAgo  // 结束日期不能早于开始日期
        }).datepicker('setDate', today); // 直接设置日期值

    }

};