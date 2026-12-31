
var List = function () {
    var _MallID = $('#MallID').val();

    //当前是否正在处理数据
    var isHandleing = false;
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + _MallID;
        rqData += "&status=" + 1;
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/MemberPlusPriceSpec/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    // 使用新的渲染函数处理响应数据
                    if (typeof res === 'object' && res.Code === 1 && res.Data.list) {
                        var strHtml = nunjucks.renderString($("#MemberPlusPriceSpecListTemplate").html(), res.Data);
                        $('#divList').html(strHtml);
                        
                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.Data.pageIndex,
                            pageSize: res.Data.pageSize,
                            className: "pagination",
                            totalPageCount: res.Data.totalCount,
                            ajaxProviderFormat: "searchData({0})"
                        });
                    } else if (typeof res === 'string') {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                    }
                } else {
                    $('#divList').html('<div class="tableinner fixed_table"><table class="table table-bordered table-hover"><tbody><tr><td style="text-align: center">暂无数据....</td></tr></tbody></table></div>');
                }
                fixedTableColumn('', '', '2');
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    //添加列表项
    function addFuncItem() {
        showFuncItemConfirm();
    }
    function editFuncItem(specId, isDel = false) {
        var item;
        var rqData = {
            mallID: _MallID,
            SpecId: specId
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/MemberPlusPriceSpec/EditSpec",
            async: false,
            success: function (res) {
                if (res && res.Code === 1 && res.Data) {
                    item = res.Data;
                } else {
                    App.showTips("获取规格失败，请重试！");
                }
            },
            error: function (res) {
                App.showTips("获取规格失败，请重试！");
            }
        });
        console.log('item, specId, isDel', item, specId, isDel);
        
        showFuncItemConfirm(item, specId, isDel);
    }

    //根据类型设置添加选项
    function showFuncItemConfirm(item, editNum, isDel) {
        isHandleing = false;

        var action = !item ? "新增" : "编辑";
        var spec;

        initModal();

        if (isDel) {
            action = "查看";
            $(".modal-footer").css('display', 'none');
            $("#PriceSpecName").attr("readonly", "readonly");
            $("#IndateType_RelativeCycle").attr("readonly", "readonly");
            $("#IndateType_Fixed").attr("readonly", "readonly");
            $("#FixedDateBegin").attr("readonly", "readonly");
            $("#FixedDateEnd").attr("readonly", "readonly");
            $("#ValidDate").attr("readonly", "readonly");
            $("#CashPrice").attr("readonly", "readonly");
            $("#OriginalPrice").attr("readonly", "readonly");
            $("#SaleCountLimit").attr("readonly", "readonly");
            $("#SumSaleLimit").attr("readonly", "readonly");
            $("#Rank").attr("readonly", "readonly");
            $("#Tag").attr("readonly", "readonly");
        }
        if (item) {//编辑
            // spec = JSON.parse(item.rulesJson);
            spec = item;

            //规格ID
            $("#itemNum").val(editNum);

            //名称
            $("#PriceSpecName").val(spec.PriceSpecName);

            //时长
            if (spec.IndateType == 1) {
                doRadioChecked("IndateType_RelativeCycle");
                $("#ValidDate").val(spec.ValidDate.Year > 0 ? spec.ValidDate.Year : spec.ValidDate.Day > 0 ? spec.ValidDate.Day : spec.ValidDate.Quarter > 0 ? spec.ValidDate.Quarter : spec.ValidDate.Month);
                $("#ValidDateType").val(spec.ValidDate.Year > 0 ? 2 : spec.ValidDate.Day > 0 ? 3 : spec.ValidDate.Quarter > 0 ? 4 : 1);
            }
            else if (spec.IndateType == 2) {
                doRadioChecked("IndateType_Fixed");
                $("#FixedDateBegin").val(getDateFormat(new Date(spec.FixedDateBegin)));
                $("#FixedDateEnd").val(getDateFormat(new Date(spec.FixedDateEnd)));
            }

            //价格
            $("#OriginalPrice").val(spec.OriginalPrice);

            //是否C端售卖
            if (spec.IsSaleOnClient == false) {
                $("input:radio[name=IsSaleOnClient][value=0]").attr("checked", true);
                $("input:radio[name=IsSaleOnClient][value=0]").parent().attr("class", "checked");
                $("input:radio[name=IsSaleOnClient][value=1]").attr("checked", false);
                $("input:radio[name=IsSaleOnClient][value=1]").parent().attr("class", "");
            } else {
                $("input:radio[name=IsSaleOnClient][value=0]").attr("checked", false);
                $("input:radio[name=IsSaleOnClient][value=0]").parent().attr("class", "");
                $("input:radio[name=IsSaleOnClient][value=1]").attr("checked", true);
                $("input:radio[name=IsSaleOnClient][value=1]").parent().attr("class", "checked");
            }
            //可购买时间
            $("#Active_StartTime").val(spec.Active_StartTime != null ? getDateFormat(new Date(spec.Active_StartTime)) : "");
            $("#Active_EndTime").val(spec.Active_EndTime != null ? getDateFormat(new Date(spec.Active_EndTime)) : "");

            //活动价格
            $("#CashPrice").val(spec.CashPrice == 0 ? "" : spec.CashPrice);

            //活动时间
            $("#Event_StartTime").val(spec.Event_StartTime != null ? getDateFormat(new Date(spec.Event_StartTime)) : "");
            $("#Event_EndTime").val(spec.Event_EndTime != null ? getDateFormat(new Date(spec.Event_EndTime)) : "");

            //限购次数
            $("#SaleCountLimit").val(spec.SaleCountLimit == 0 ? "" : spec.SaleCountLimit);
            $("#SumSaleLimit").val(spec.SumSaleLimit == 0 ? "" : spec.SumSaleLimit);

            //限制 1.初次开通可用 2. 续费可用 3.切换卡级 4.激活
            if (spec.SaleScopeLimits != null)
                spec.SaleScopeLimits.forEach(v => {
                    $("input[name='SaleScopeLimits'][value='" + v + "']").attr("checked", true);
                    $("input[name='SaleScopeLimits'][value='" + v + "']").parent().attr("class", "checked");
                })

            //权重
            $("#Rank").val(spec.Rank);

            //标签
            $("#Tag").val(spec.Tag);
        }

        initCardLevelID($('#CardLevelID'), _MallID, spec == null ? null : spec.CardLevelID);

        $("#divConfirm_FuncItem .modal-title").text(action);
        $("#divConfirm_FuncItem").modal("show");

        isHandleing = false;
    }

    //初始化新增/编辑 Modal页面
    function initModal() {
        //时间选择器
        laydateStart("Active_StartTime");
        laydateEnd("Active_EndTime");

        laydateStart("Event_StartTime");
        laydateEnd("Event_EndTime");

        laydateStart("FixedDateBegin");
        laydateEnd("FixedDateEnd");

        //页面初始化
        $("#itemNum").val("");
        $("#PriceSpecName").val("");
        doRadioChecked("IndateType_RelativeCycle");
        $("#ValidDate").val("");
        $("#ValidDateType").val("1");//默认月
        $("#OriginalPrice").val("");
        $("input:radio[name=IsSaleOnClient][value=0]").attr("checked", false);
        $("input:radio[name=IsSaleOnClient][value=0]").parent().attr("class", "");
        $("input:radio[name=IsSaleOnClient][value=1]").attr("checked", false);
        $("input:radio[name=IsSaleOnClient][value=0]").parent().attr("class", "");
        $("#Active_StartTime").val("");
        $("#Active_EndTime").val("");
        $("#CashPrice").val("");
        $("#Event_StartTime").val("");
        $("#Event_EndTime").val("");
        $("#SaleCountLimit").val("");
        $("#SumSaleLimit").val("");
        $("#Rank").val("0");
        $("#Tag").val("");
        $("input[name='SaleScopeLimits']").each(
            function () {
                $(this).attr("checked", false);
                $(this).parent().attr("class", "");
            });

        $(".modal-footer").css('display', 'block');
        $("#PriceSpecName").removeAttr("readonly");
        $("#ValidDate").removeAttr("readonly");
        $("#CashPrice").removeAttr("readonly");
        $("#OriginalPrice").removeAttr("readonly");
        $("#SaleCountLimit").removeAttr("readonly");
        $("#SumSaleLimit").removeAttr("readonly");
        $("#Rank").removeAttr("readonly");
        $("#Tag").removeAttr("readonly");
    }

    //操作单选按钮
    function doRadioChecked(id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).attr("checked", true);
        }
        $.uniform.update();
    }

    //时间选择器-开始时间
    function laydateStart(id) {
        laydate.render({
            elem: '#' + id
            , type: 'datetime'
            , min: getDateFormat(new Date())
        });
    }

    //时间选择器-结束时间
    function laydateEnd(id) {
        laydate.render({
            elem: '#' + id
            , type: 'datetime'
            , min: getDateFormat(new Date())
            , ready: function (date) {
                if ($.trim($('#' + id).val()) == '') {
                    this.dateTime.hours = 23;
                    this.dateTime.minutes = 59;
                    this.dateTime.seconds = 59;
                }
            }
        });
    }

    function initCardLevelID(elecment, mallID, selectedCardLevelID) {
        elecment.append("<option disabled hidden value='-1'>数据加载中...</option>");

        var rqData = {
            mallID: mallID
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/memberPlusCardLevel/List?mallID=" + mallID,
            async: false,
            success: function (res) {
                if (res && res.Code === 1 && res.Data && res.Data.cardLevelList) {
                    var cardLevelsl = res.Data.cardLevelList;
                    elecment.empty();
                    elecment.html("<option value='0'>全部</option>");
                    for (var i = 0; i < cardLevelsl.length; i++) {
                        var selected = (selectedCardLevelID != "" && cardLevelsl[i].ID == selectedCardLevelID) ? "selected" : "";
                        elecment.append("<option " + selected + " value=" + cardLevelsl[i].ID + ">" + cardLevelsl[i].CardLevelName + "</option>");
                    }
                    elecment.removeAttr("disabled");
                    elecment.trigger("change");
                } else {
                    App.showTips("获取卡级失败，请重试！");
                }
            },
            error: function (res) {
                App.showTips("获取卡级失败，请重试！");
            }
        });
    }

    //确认增加或修改列表项
    function confirmFuncItem() {
        if (!checkData()) {
            return;
        }

        var form = $('#formFuncItem');
        var formJson = form.serializeObject();

        formJson.IsSaleOnClient = $("input[name='IsSaleOnClient']:checked").val();
        formJson.IsSaleOnClient = formJson.IsSaleOnClient == 0 ? false : true;
        formJson.ValidDate = {
            Year: formJson.ValidDateType == 2 ? formJson.ValidDate : 0,
            Quarter: formJson.ValidDateType == 4 ? formJson.ValidDate : 0,
            Month: formJson.ValidDateType == 1 ? formJson.ValidDate : 0,
            Day: formJson.ValidDateType == 3 ? formJson.ValidDate : 0,
        };

        if (formJson.SaleScopeLimits != undefined)
            formJson.SaleScopeLimits = formJson.SaleScopeLimits.split(',');
        formJson.MallID = _MallID;
        formJson.ID = $("#itemNum").val();

        App.blockUI(form, false);

        $.ajax({
            type: "POST",
            data: JSON.stringify(formJson),
            contentType: "application/json; charset=UTF-8",
            url: "/api/vip/MemberPlusPriceSpec/DoSave",
            success: function (res) {
                App.unblockUI(form);
                if (res && res.Code === 1) {
                    App.showTips("保存成功！", 1500, function () {
                        window.location.href = "/a/vip/MemberPlusPriceSpec/List.html?mallID=" + _MallID + "&groupID=" + Tools.GetParam('groupID');
                    });
                } else {
                    App.showTips(res.err || "保存失败，请重试!", 1500, function () {
                        isHandleing = false;
                    });
                }
            },
            error: function (res) {
                App.unblockUI(form);
                App.showTips("保存失败，请重试!");
                isHandleing = false;
            }
        });

    }

    function checkData() {

        if (isHandleing) {
            App.showTips("处理数据中，请稍等！");
            return false;
        }
        isHandleing = true;

        if (util.isNullOrEmpty($("#PriceSpecName").val())) {
            App.showTips("名称不能为空！");
            isHandleing = false;
            return false;
        }
        if ($("#CardLevelID").val() <= 0) {
            App.showTips("请选择付费会员卡级！");
            isHandleing = false;
            return false;
        }
        if (util.isNullOrEmpty($("#Active_StartTime").val()) || util.isNullOrEmpty($("#Active_EndTime").val())) {
            App.showTips("可购买时间不能为空！");
            isHandleing = false;
            return false;
        }
        if (new Date($("#Active_StartTime").val()) >= new Date($("#Active_EndTime").val())) {
            App.showTips("可购买截止时间不能小于可购买开始时间！");
            isHandleing = false;
            return false;
        }

        if ($("#IndateType_Fixed").prop("checked")) {
            if (util.isNullOrEmpty($("#FixedDateBegin").val()) || util.isNullOrEmpty($("#FixedDateEnd").val())) {
                App.showTips("有效期固定时间范围不能为空！");
                isHandleing = false;
                return false;
            }
            if (new Date($("#FixedDateBegin").val()) >= new Date($("#FixedDateEnd").val())) {
                App.showTips("有效期结束时间必须要大于开始时间！");
                isHandleing = false;
                return false;
            }
            if (new Date($("#FixedDateBegin").val()) <= new Date($("#Active_StartTime").val())) {
                App.showTips("有效期开始时间不能早于可购买开始时间！");
                isHandleing = false;
                return false;
            }
            if (new Date($("#FixedDateEnd").val()) <= new Date($("#Active_EndTime").val())) {
                App.showTips("有效期结束时间不能早于可购买结束时间！");
                isHandleing = false;
                return false;
            }
        }
        else {
            if (util.isNullOrEmpty($("#ValidDate").val())) {
                App.showTips("时长不能为空！");
                isHandleing = false;
                return false;
            }
            var dateType = parseInt($("#ValidDateType").val());
            if (($("#ValidDate").val() < 1 || $("#ValidDate").val() > 99) && dateType !== 3) {
                App.showTips("时长必须大于等于1，小于等于99！");
                isHandleing = false;
                return false;
            }
            if (($("#ValidDate").val() < 1 || $("#ValidDate").val() > 999999999) && dateType === 3) {
                App.showTips("时长必须大于等于1，小于等于999999999！");
                isHandleing = false;
                return false;
            }
        }

        if (util.isNullOrEmpty($("#OriginalPrice").val())) {
            App.showTips("价格不能为空！");
            isHandleing = false;
            return false;
        }
        if ($("#OriginalPrice").val() <= 0 || $("#OriginalPrice").val() > 9999.99) {
            App.showTips("价格不能小于0.01,大于9999.99！");
            isHandleing = false;
            return false;
        }
        if (!util.isNullOrEmpty($("#Event_StartTime").val()) || !util.isNullOrEmpty($("#Event_EndTime").val())) {
            if ($("#CashPrice").val() < 0.01 || $("#CashPrice").val() > 9999.99) {
                App.showTips("活动时间不为空时，活动价格不能小于0.01,大于9999.99！");
                isHandleing = false;
                return false;
            }
        }
        if (new Date($("#Event_StartTime").val()) >= new Date($("#Event_EndTime").val())) {
            App.showTips("活动截止时间不能小于活动开始时间！");
            isHandleing = false;
            return false;
        }
        if ($("#SaleCountLimit").val() < 0 || $("#SaleCountLimit").val() > 99999) {
            App.showTips("每人可购买次数不能小于0，大于99999！");
            isHandleing = false;
            return false;
        }
        if ($("#SumSaleLimit").val() < 0 || $("#SumSaleLimit").val() > 99999) {
            App.showTips("总共可购买次数不能小于0，大于99999！");
            isHandleing = false;
            return false;
        }
        if (!util.isNullOrEmpty($("#SumSaleLimit").val()) && !util.isNullOrEmpty($("#SaleCountLimit").val())
            && parseInt($("#SumSaleLimit").val()) < parseInt($("#SaleCountLimit").val())) {
            App.showTips("每人可购买次数不可大于总共可购买次数，请重新设置。");
            isHandleing = false;
            return false;
        }
        return true;
    }

    //处理表单
    var handleForm = function () {
        $("#btnSearch").click(function () {
            searchData();
        });

        $("#ValidDateType").change(function () {
            $("#ValidDate").val("");
            var dateType = parseInt($("#ValidDateType").val());
            if (dateType === 3) {
                $("#ValidDate").attr("maxlength", 9)
            } else {
                $("#ValidDate").attr("maxlength", 2)
            }
        });
        //提示
        $("p.frm_tips").hover(function () {
            $(this).siblings("a.frm_tips").show();
        }, function () {
            $(this).siblings("a.frm_tips").hide();
        });
    }

    var beginChangeStatus = function (id, status) {
        if (status) {
            changeEnabledStatus(id);
        }
        else {
            changeDisabledStatus(id);
        }
    }

    //启用
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").unbind("click");
        $("#btnEnabled").one("click", (function () {
            changeStatus(_MallID, id, 1);
        }));
    }

    //禁用
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").unbind("click");
        $("#btnDisabled").one("click", (function () {
            changeStatus(_MallID, id, 0);
        }));
    }

    //删除
    var beginDelete = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").unbind("click");
        $("#btnConfirm").one("click", (function () {
            changeStatus(_MallID, id, -1);
        }));
    }

    var changeStatus = function (mallID, id, status) {
        var action;
        if (status == -1) {
            action = "删除";
        }
        else if (status == 1) {
            action = "启用";
        }
        else if (status == 0) {
            action = "禁用";
        }
        else {
            return;
        }
        var successMsg = action + "成功！";
        var errorMsg = action + "失败，请重试!";


        var rqData = {
            mallID: mallID,
            id: id,
            status: status
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/memberpluspricespec/changestatus",
            success: function (res) {
                if (res && res.Code == 1) {
                    App.showTips(successMsg, 1500);
                    searchData();
                } else {
                    App.showTips(res.Message || errorMsg, 1500);
                }
            },
            error: function (res) {
                App.showTips(errorMsg);
            }
        });
    }


    return {
        init: function () {
            handleForm();
            searchData();

            window.searchData = searchData;
        },
        changeEnabledStatus: changeEnabledStatus,
        changeDisabledStatus: changeDisabledStatus,
        beginChangeStatus: beginChangeStatus,
        beginDelete: beginDelete,
        editFuncItem: editFuncItem,
        addFuncItem: addFuncItem,
        confirmFuncItem: confirmFuncItem,
    };
}();

