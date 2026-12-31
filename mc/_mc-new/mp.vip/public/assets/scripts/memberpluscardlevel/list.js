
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
            url: "/api/vip/memberPlusCardLevel/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    // 使用新的渲染函数处理响应数据
                    if (typeof res === 'object' && res.Code === 1 && res.Data.list) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        if (window.renderMemberPlusCardLevelTable) {
                            window.renderMemberPlusCardLevelTable(res.Data);
                        }
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#divList').html(res);
                    }
                } else {
                    $('#divList').html('<div class="tableinner fixed_table"><table class="table table-bordered table-hover"><tbody><tr><td style="text-align: center">暂无数据....</td></tr></tbody></table></div>');
                }
                fixedTableColumn('', '', '1');
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    // 渲染会员等级表格
    window.renderMemberPlusCardLevelTable = function(response) {
        if (typeof response === 'string') {
            $('#divList').html(response);
            return;
        }

        // 如果返回的是JSON数据，使用Nunjucks模板渲染
        if (response.list) {
            var template = $('#MemberPlusCardLevelListTemplate').html();
            var strHtml = nunjucks.renderString(template, response);
            $('#divList').html(strHtml);
            

            // 处理权限控制
            $('[data-permission-cell]').each(function() {
                var $element = $(this);
                var permission = $element.data('permission');
                if (permission) {
                    checkPermission([permission], $element[0]);
                }
            });

            // 初始化分页控件
            $("#pageContainer").mcPager({
                pageIndex: response.page,
                pageSize: response.pageSize,
                className: "pagination",
                totalPageCount: response.totalCount,
                ajaxProviderFormat: "searchData({0})"
            });
            return;
        }

        $('#divList').html('<div class="tableinner fixed_table"><table class="table table-bordered table-hover"><tbody><tr><td style="text-align: center">暂无数据....</td></tr></tbody></table></div>');
    }

    var ManualAdd = function () {
        if ($("#CardLevelName").val() == null || $("#CardLevelName").val().replace(/\s/g, "") == "") {
            ShowError("名称不能为空,请先输入名称！");
        } else {
            var str = '<tr><td style="display:none;"><input type="hidden" value="1" data-name="tdAddLine"/></td><td><input style="width:100px" type="text" data-name="txt_StartDay" onkeyup="List.PositiveInteger(this.value) == true ? this.value = \'\': this.value" onblur="List.PositiveInteger(this.value) == true ? this.value = \'\': this.value" maxlength="12"/> - <input style="width:100px" type="text" data-name="txt_EndDay" onkeyup="List.PositiveInteger(this.value) == true ? this.value = \'\': this.value" onblur="List.PositiveInteger(this.value) == true ? this.value = \'\': this.value" maxlength="12"/> 天</td><td><input style="width:100px" type="text" data-name="txt_Cash" maxlength="20" onkeyup="List.ClearNoNum(this)"/> 元</td><td><a href="javascript:void(0);" onclick="List.DelField(this)" class="btn default btn-xs black"><i class="icon-trash"></i>删除</a></td></tr>';
            $("#tbody_ExchangeCompensateList").append(str);
            $("#div_ExchangeCompensate").show();
        }
    }

    //输入正整数
    function PositiveInteger(value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }
    //删除手动新增的投放对象
    function DelField(obj) {
        $("#div_Delete_Meessage").text("你确定要删除该记录吗？");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind().click(function () {
            $(obj).parent().parent().remove();
        });
    }

    //过滤Decimal
    function ClearNoNum(obj) {
        obj.value = obj.value.replace(/[^\d.]/g, ""); //清除“数字”和“.”以外的字符  
        obj.value = obj.value.replace(/\.{2,}/g, "."); //只保留第一个. 清除多余的  
        obj.value = obj.value.replace(".", "$#$").replace(/\./g, "").replace("$#$", ".");
        obj.value = obj.value.replace(/^(\-)*(\d+)\.(\d\d).*$/, '$1$2.$3'); //只能输入两个小数  
        if (obj.value.indexOf(".") < 0 && obj.value != "") { //以上已经过滤，此处控制的是如果没有小数点，首位不能为类似于 01、02的金额 
            obj.value = parseFloat(obj.value);
            var p11 = /[^\d]/g;
            var p22 = /(\d{4})\d*$/g;
            var p44 = /(\d*)\4/g;
            obj.value = obj.value.replace(p11, "").replace(p22, "$1").replace(p44, "$1$2");
        }
    }
    //添加列表项
    function addFuncItem() {
        showFuncItemConfirm();
    }
    function editFuncItem(cardLevelId, isDel = false) {
        var cardLevel;

        var rqData = {
            mallID: _MallID,
            cardLevelID: cardLevelId
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/MemberPlusCardLevel/GetCardLevelByID",
            async: false,
            success: function (res) {
                cardLevel = res.Data;
            },
            error: function (res) {
                App.showTips("获取卡级失败，请重试！");
            }
        });

        showFuncItemConfirm(cardLevel, cardLevelId, isDel);
    }

    //根据类型设置添加选项
    function showFuncItemConfirm(item, cardLevelId, isDel) {
        isHandleing = false;

        var action = cardLevelId == undefined ? "新增" : "编辑";

        initModal();

        if (isDel) {
            action = "查看";
            $(".modal-footer").css('display', 'none');
            $("#CardLevelName").attr("readonly", "readonly");
            $("#ExchangeCardList").attr("readonly", "readonly");
            $("#Weight").attr("readonly", "readonly");
            $("#EstSavedMoney").attr("readonly", "readonly");
            $("#div_AddExchangeCompensate").hide();
        }

        if (item) {//编辑
            cardLevel = item.model;
            // cardLevel = JSON.parse(item.model);
            //卡级ID
            $("#itemNum").val(cardLevelId);

            //卡级名称
            $("#CardLevelName").val(cardLevel.CardLevelName);

            //付费会员卡样
            MpTools.setPhotoVal("Photo", cardLevel.Photo);

            //权重
            $("#Weight").val(cardLevel.Weight);

            //预计可省一年
            $("#EstSavedMoney").val(cardLevel.EstSavedMoney);

            //切换卡级补偿开关
            $("#IsExchangeCompensate").attr("checked", cardLevel.IsExchangeCompensate).trigger("change");

            //切换卡级补偿
            if (cardLevel.ExchangeCompensateList != null) {
                var ExchangeCompensateList = cardLevel.ExchangeCompensateList.sort(sortExchangeCompensateList);
                for (var j = 0; j < ExchangeCompensateList.length; j++) {
                    var startDay = ExchangeCompensateList[j].StartDay;
                    var endDay = ExchangeCompensateList[j].EndDay;
                    var cash = ExchangeCompensateList[j].Cash;
                    var str = '<tr><td style="display:none;"><input type="hidden" value="1" data-name="tdAddLine"/></td><td><input style="width:100px" type="text" value="' + startDay + '" data-name="txt_StartDay" onkeyup="List.PositiveInteger(this.value) == true ? this.value = \'\': this.value" onblur="List.PositiveInteger(this.value) == true ? this.value = \'\': this.value" maxlength="4"/> - <input style="width:100px" type="text" value="' + endDay + '" data-name="txt_EndDay" onkeyup="List.PositiveInteger(this.value) == true ? this.value = \'\': this.value" onblur="List.PositiveInteger(this.value) == true ? this.value = \'\': this.value" maxlength="4"/> 天</td><td><input style="width:100px" type="text" value="' + cash + '" data-name="txt_Cash" maxlength="20" onkeyup="List.ClearNoNum(this)"/> 元</td><td><a href="javascript:void(0);" onclick="List.DelField(this)" class="btn default btn-xs black"><i class="icon-trash"></i>删除</a></td></tr>';
                    $("#tbody_ExchangeCompensateList").prepend(str);
                }
            }

            initExchangeCardLists(cardLevelId, cardLevel);
        }


        $("#divConfirm_FuncItem .modal-title").text(action);
        $("#divConfirm_FuncItem").modal("show");

        isHandleing = false;
    }

    //初始化新增/编辑 Modal页面
    function initModal() {

        //页面初始化
        $("#itemNum").val("");
        $("#CardLevelName").val("");
        $("#EstSavedMoney").val("");
        $("#IsExchangeCompensate").attr("checked", false).trigger("change");
        $("#NoExchangeCardList").hide();
        $("#ExchangeCardList").show();
        $("input[name='ExchangeCardList']").each(
            function () {
                $(this).attr("checked", false);
                $(this).parent().parent().parent().attr("style", 'display:inline-block;');
                $(this).parent().attr("class", "");
            });
        $("#tbody_ExchangeCompensateList").html("");
        $("#div_AddExchangeCompensate").show();
        $(".modal-footer").css('display', 'block');
        $("#CardLevelName").removeAttr("readonly");
        $("#ExchangeCardList").removeAttr("readonly");
        $("#EstSavedMoney").removeAttr("readonly");
    }

    //初始化可切换卡列表
    function initExchangeCardLists(cardLevelId, cardLevel) {

        var exchangeCardLevels;
        if (cardLevelId != undefined) {
            exchangeCardLevels = cardLevel.ExchangeCardList != null ? cardLevel.ExchangeCardList.split(',') : null;
        }


        $("input[name='ExchangeCardList']").each(
            function () {
                if ($(this).val() == cardLevelId) {
                    // $(this).parent().parent().parent().attr("style", 'display:none;');
                }
            });

        if (exchangeCardLevels != null) {
            exchangeCardLevels.forEach(v => {
                $("input[name='ExchangeCardList'][value='" + v + "']").attr("checked", true);
                $("input[name='ExchangeCardList'][value='" + v + "']").parent().attr("class", "checked");
            })
        }
        if ($("input[name='ExchangeCardList']").length == 1 && $("input[name='ExchangeCardList']")[0].value == cardLevelId) {
            $("#NoExchangeCardList").show();
            $("#ExchangeCardList").hide();
        }
    }

    //确认增加或修改列表项
    function confirmFuncItem() {
        var form = $('#formFuncItem');
        var formJson = form.serializeObject();
        if (formJson.IsExchangeCompensate) {
            formJson.IsExchangeCompensate = true;
        }
        formJson.MallID = _MallID;
        formJson.ID = $("#itemNum").val();

        var ExchangeCompensateList = [];
        $("#table_ExchangeCompensate tbody tr").each(function (i, tr) {
            var tdAddLine = $.trim($(tr).eq(0).find('input[data-name="tdAddLine"]').val());
            if (tdAddLine != null && tdAddLine == "1") {
                var ExchangeCompensate = {
                    StartDay: $(tr).find('input[data-name="txt_StartDay"]').val().replace(/\s/g, ""),
                    EndDay: $(tr).find('input[data-name="txt_EndDay"]').val().replace(/\s/g, ""),
                    Cash: $(tr).find('input[data-name="txt_Cash"]').val().replace(/\s/g, "")
                };
                ExchangeCompensateList.push(ExchangeCompensate);
            }
        });
        formJson.ExchangeCompensateList = ExchangeCompensateList.sort(sortExchangeCompensateList);

        if (!checkData(formJson)) {
            return;
        }

        App.blockUI(form, false);

        $.ajax({
            type: "POST",
            data: JSON.stringify(formJson),
            contentType: "application/json;charset=UTF-8",
            url: "/api/vip/MemberPlusCardLevel/DoSave",
            success: function (res) {
                App.unblockUI(form);
                if (res.Code === 1) {
                    App.showTips(res.Code === 1 ? "保存成功！" : res.err, 1500, function () {
                        window.location.href = "/a/vip/MemberPlusCardLevel/List.html?mallID=" + _MallID + "&groupID=" + Tools.GetParam('groupID');
                    });
                } else {
                    App.showTips(res.err, 1500, function () {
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


    function checkData(formJson) {

        if (isHandleing) {
            App.showTips("处理数据中，请稍等！");
            return false;
        }
        isHandleing = true;

        if (util.isNullOrEmpty(formJson.CardLevelName)) {
            App.showTips("名称不能为空！");
            isHandleing = false;
            return false;
        }

        if (formJson.IsExchangeCompensate) {
            var err = checkExchangeCompensateList(formJson.ExchangeCompensateList);
            if (err != "") {
                App.showTips(err);
                isHandleing = false;
                return false;
            }
        }

        return true;
    }

    ///验证切换卡级补偿明细
    function checkExchangeCompensateList(List) {
        var err = "";

        if (List != null && List.length > 0) {
            for (var i = 0; i < List.length; i++) {
                if (Number(List[i].StartDay) <= 0 || Number(List[i].StartDay) > 9999 || Number(List[i].EndDay) <= 0 || Number(List[i].EndDay) > 9999) {
                    return "补偿剩余天数区间应该大于0，小于9999，请重新输入";
                }
                if (List[i].Cash <= 0) {
                    return "每个区间的补偿金额应该大于0，请重新输入";
                }
                if (Number(List[i].StartDay) > Number(List[i].EndDay)) {
                    return "每个区间的开始天数要小于等于结束天数，请重新输入";
                }
                for (var j = 0; j < List.length; j++) {
                    if (i != j) {
                        if ((Number(List[j].StartDay) <= Number(List[i].EndDay) && Number(List[j].StartDay) >= Number(List[i].StartDay))
                            || (Number(List[j].EndDay) <= Number(List[i].EndDay) && Number(List[j].EndDay) >= Number(List[i].StartDay))) {
                            return "切换卡级补偿中天数区间不能重叠，请重新输入";
                        }
                    }
                }
            }
        }
        else {
            return "请至少填写一条补偿明细！";
        }
        return err;
    }

    function sortExchangeCompensateList(a, b) {
        return Number(b.StartDay) - Number(a.StartDay);
    }

    //处理表单
    var handleForm = function () {

        //photo init
        ImgUploader.Create(1, $("#divPhoto"), "Photo", 1, 710, 420, 4);
        $("#divPhoto .thumbnail").css("width", 100);
        if ($("#divPhoto").data("photo")) {
            MpTools.setPhotoVal("Photo", $("#divPhoto").data("photo"));
        }

        $("#btnSearch").click(function () {
            searchData();
        });

        //手动添加数据
        $("#a_UserInfo_Add").click(function () {
            ManualAdd();
        });

        //展示切换卡级补偿
        $("#IsExchangeCompensate").change(function () {

            if ($("#IsExchangeCompensate").is(":checked")) {
                $("#div_ExchangeCompensate").show();
            }
            else {
                $("#div_ExchangeCompensate").hide();
            }
        })

        var inputFlag = true;
        $('#CardLevelName').on('compositionstart', function () {
            inputFlag = false;
        });
        $('#CardLevelName').on('compositionend', function () {
            inputFlag = true;
        });

        $("#CardLevelName").on("input", function (e) {
            var $that = $(this);
            var limitLen = $that.attr("maxcodelength")                      //定义所需字节数
            setTimeout(function () {
                if (inputFlag) {
                    $that[0].value = MpTools.autoMatchInput(limitLen, $that.val());
                }
            }, 0);
        });
        //提示
        $("p.frm_tips").hover(function () {
            $(this).siblings("a.frm_tips").show();
        }, function () {
            $(this).siblings("a.frm_tips").hide();
        });
    }

    var beginChangeStatus = function (id, status) {
        $(".modal-footer").css('display', 'block');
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
            url: "/api/vip/MemberPlusCardLevel/ChangeStatus",
            success: function (res) {
                App.showTips(res.Code === 1 ? successMsg : res.Message, 1500);
                searchData();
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
            window.ManualAdd = ManualAdd;
        },
        changeEnabledStatus: changeEnabledStatus,
        changeDisabledStatus: changeDisabledStatus,
        beginChangeStatus: beginChangeStatus,
        beginDelete: beginDelete,
        editFuncItem: editFuncItem,
        addFuncItem: addFuncItem,
        confirmFuncItem: confirmFuncItem,
        PositiveInteger: PositiveInteger,
        DelField: DelField,
        ClearNoNum: ClearNoNum,
    };
}();

