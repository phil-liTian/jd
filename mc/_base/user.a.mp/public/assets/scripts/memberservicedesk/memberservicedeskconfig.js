var fieldModuleListObj = {
    VisibleFieldsNameList: [],
    SensitiveFieldsNameList: [],
    SelectBITagNameList: []
};

var curHandleKey = "";
var curHandleFieldCountKey = "";
var curHandleType = 0;

var Edit = function () {
    //var formopencard = $('#formOpenCard');
    var form = $('#formInfo');
    var _MallID = $("#MallID").val();
    var _ID = $("#ID").val();

    function doEdit() {
        var formData = form.serializeObject();
        formData.CanViewUserTag = $("#CanViewUserTag").is(":checked");
        formData.CanViewBITag = $("#CanViewBITag").is(":checked");
        formData.CanViewConsume = $("#CanViewConsume").is(":checked");

        /*if (fieldModuleListObj.VisibleFieldsNameList.length == 0) {
            App.showTips("请至少选择一个可见用户资料字段");
            return false;
        }*/
        if (formData.CanViewBITag == "true" && fieldModuleListObj.SelectBITagNameList.length == 0) {
            App.showTips("请至少选择一个BI标签组");
            return false;
        }


        formData.OperateList = [];
        $("input[type='checkbox'][name='OperateList']").each(function () {
            if ($(this).is(":checked")) {
                formData.OperateList.push($(this).val());
            }
        });

        formData.JumpList = [];
        $("input[type='checkbox'][name='JumpList']").each(function () {
            if ($(this).is(":checked")) {
                formData.JumpList.push($(this).val());
            }
        });

        var resList = [];
        var validRes = true;
        $("#divFuncItems table tbody tr[name='yesData']").each(function () {
            // 获取当前<tr>元素的data-Name属性值
            var name = $(this).attr("data-Name").trim();
            if (resList.findIndex(function (item) { return item.Name === name; }) === -1) {
                resList.push({
                    Name: $(this).attr("data-Name"),
                    Url: $(this).attr("data-Url"),
                    FieldList: $(this).attr("data-FieldList")
                });
            }
            else {
                validRes = false;
                return false;
            }

        });

        if (!validRes) {
            App.showTips("操作名称不可以重复");
            return false;
        }


        var pageContent = $('form');
        App.blockUI(pageContent, false)

        var postData = "formData=" + encodeURIComponent(JSON.stringify(formData))
            + "&visibleFieldsListData=" + encodeURIComponent(JSON.stringify(fieldModuleListObj.VisibleFieldsNameList))
            + "&sensitiveFieldsListData=" + encodeURIComponent(JSON.stringify(fieldModuleListObj.SensitiveFieldsNameList))
            + "&selectBITagListData=" + encodeURIComponent(JSON.stringify(fieldModuleListObj.SelectBITagNameList))
            + "&resListData=" + encodeURIComponent(JSON.stringify(resList))
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/MemberServiceDesk/MemberServiceDeskConfigDoEdit?mallID=" + $("#MallID").val()),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        App.showTips(res.success ? "保存成功！" : res.Message, 1500, function () {
                            window.location.reload();
                        });
                    }
                    else {
                        App.showTips(res.Message, 5000);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }
    ////////////////////// 自定义跳转业务管理  Start Function ///////////////////////////
    //添加列表项
    function addFuncItem() {

        var itemCount = $("#divFuncItems table tbody tr[name='yesData']").length;
        if (itemCount >= 8) {
            App.showTips("操作已取消，最多支持添加8个入口，无法再添加！");
            return;
        }

        $("#titleName").text("新增自定义跳转业务");
        $("#itemNum").val("");

        $("#FuncItemName").val("");
        $("#FuncItemUrl").val("");
        $("input[type='checkbox'][name='FuncItemFieldList']").each(function () {
            $(this).prop("checked", false);
            $(this).parent().attr("class", "");
        });

        $("#divConfirm_FuncItem").modal("show");
    }
    function isValidUrl(url) {
        // 正则表达式，用于检测以 http:// 或 https:// 开头的 URL
        var pattern = /^(https?:\/\/)/i;
        return pattern.test(url);
    }
    //确认增加或修改列表项
    function confirmFuncItem() {
        if ($("#FuncItemName").val().trim().length == 0) {
            App.showTips("操作名称不能为空");
            return;
        }
        if ($("#FuncItemUrl").val().trim().length == 0) {
            App.showTips("业务地址不能为空");
            return;
        }
        if (!isValidUrl($("#FuncItemUrl").val().trim())) {
            App.showTips("无效Url");
            return;
        }

        //删除“无数据”行
        if ($("#divFuncItems table tbody tr.nodata").length > 0) {
            $("#divFuncItems table tbody tr.nodata").remove();
        }

        var item = {};
        item.Name = $("#FuncItemName").val().trim();
        item.Url = $("#FuncItemUrl").val().trim();
        var fieldList = [];
        $("input[type='checkbox'][name='FuncItemFieldList']").each(function () {
            if ($(this).is(":checked")) {
                fieldList.push($(this).val());
            }
        });
        item.FieldListStr = fieldList.join(',');

        //列表展现
        if ($("#itemNum").val() == "") {//添加
            var num = $("#divFuncItems table tbody tr[name='yesData']").length;
            var template = $("#funcItemTRTemplate").html();
            var html = new EJS({ text: template }).render({ data: item, num: num == 0 ? 1 : num + 1 });
            $("#divFuncItems table tbody").append(html);

            reflashFuncItems();
        }
        else {//编辑

            var trIndex = $("#itemNum").val() - 1;
            var editTR = $("#divFuncItems table tbody tr")[trIndex];
            $($(editTR).find("td")[1]).text(item.Name);//名称
            $($(editTR).find("td")[2]).text(item.Url);//地址
            $($(editTR).find("td")[3]).text(item.FieldListStr);//带参
            $(editTR).attr("data-FieldList", fieldList);
            $(editTR).attr("data-Url", item.Url);
            $(editTR).attr("data-Name", item.Name);
        }

        $("#divConfirm_FuncItem").modal("hide");

    }

    function editFuncItem(obj) {
        $("#titleName").text("编辑自定义跳转业务");
        var fieldList = $(obj).closest("tr").attr("data-FieldList");
        var name = $(obj).closest("tr").attr("data-Name");
        var url = $(obj).closest("tr").attr("data-Url");

        var num = $(obj).closest("tr").attr("data-Num");

        $("#itemNum").val(num);
        $("#FuncItemName").val(name);
        $("#FuncItemUrl").val(url);

        //选中的参数
        $("input[type='checkbox'][name='FuncItemFieldList']").each(function () {
            var value = $(this).val();
            if (fieldList.includes(value)) {
                $(this).prop("checked", true);
                $(this).parent().attr("class", "checked");
            } else {
                $(this).prop("checked", false);
                $(this).parent().attr("class", "");
            }
        });

        $("#divConfirm_FuncItem").modal("show");
    }

    //删除列表项
    function delFuncItem(obj) {
        $(obj).closest("tr").remove();
        var dataTr = $("#divFuncItems table tbody");
        if ($(dataTr).find("tr[name='yesData']").length == 0) {
            var str = "<tr class='nodata'><td colspan='5' style='text-align: center;'>暂无数据</td></tr>";
            dataTr.append(str);
        }
        reflashFuncItems();
    }

    //移动、删除时重新展现列表项
    function reflashFuncItems() {
        //展现列表项
        //$("#divFuncItems table tbody").empty();
        var dataTr = $("#divFuncItems table tbody tr[name='yesData']");
        var num = 1;
        if (dataTr.length > 0) {

            $(dataTr).each(function () {
                $(this).find("td:eq(0)").text(num);
                $(this).attr("data-Num", num);
                $(this).find("td:eq(4) a").attr("disabled", false);
                num++;
            });

            $("#divFuncItems tr:eq(1) td:eq(4) a:eq(0)").attr("disabled", true);//第一行不允许上移
            $("#divFuncItems tr:last td:eq(4) a:eq(1)").attr("disabled", true);//最后一行不允许下移
        }
    }

    function moveUpFuncItem(obj) {
        var $tr = $(obj).closest("tr");
        if ($tr.index() != 0) {
            $tr.prev().before($tr);
        }

        reflashFuncItems();
    }

    function moveDownFuncItem(obj) {
        var trLength = $(obj).closest("tbody").find("tr").length;
        var $tr = $(obj).parents("tr");
        if ($tr.index() != trLength - 1) {
            $tr.next().after($tr);
        }

        reflashFuncItems();
    }

    /////////////////////////////// 自定义入口 End Function ///////////////////////////////


    function handleEdit() {

        $("#CanViewBITag").change(function () {
            if ($(this).is(":checked") == true) {
                $("#divBIMallID").show();
            } else {
                $("#divBIMallID").hide();
            }
        });

        //选择可见用户资料管理
        $("#seller_VisibleFields").click(function () {
            curHandleKey = "VisibleFieldsNameList";
            curHandleFieldCountKey = "spVisibleFieldsListCount";
            curHandleType = 1;
            initSelFieldList();
        });
        //选择脱敏可见用户资料管理
        $("#seller_SensitiveFields").click(function () {
            curHandleKey = "SensitiveFieldsNameList";
            curHandleFieldCountKey = "spSensitiveFieldsListCount";
            curHandleType = 2;
            initSelFieldList();
        });
        //选择BI标签组
        $("#seller_SelectBITag").click(function () {
            curHandleKey = "SelectBITagNameList";
            curHandleFieldCountKey = "spSelectBITagListCount";
            curHandleType = 3;
            initSelFieldList();
        });


    };

    //弹出选择字段控件
    function initSelFieldList() {
        var targetMallId = $("#MallID").val();
        if (curHandleType == 3 && $("#BIMallID").val() != "") {
            targetMallId = $("#BIMallID").val();
        }

        var renderData = {
            mallID: _MallID,
            targetMallId: targetMallId,
            type: curHandleType,
            title: '查看'
        };

        $.ajax({
            type: "POST",
            xhrFields: { withCredentials: true },
            data: {
                mallid: _MallID,
                targetMallId: targetMallId,
                type: curHandleType
            },
            url: mpGlobalUtils.createRequestPath("/MemberServiceDesk/ShowField?mallid=" + _MallID + "&targetMallId=" + targetMallId + "&type=" + curHandleType),
            success: function (res) {
                if (res && res.success) {
                    var data = res.Data || {};
                    renderData.fieldList = data.fieldList || data.FieldList || [];
                    renderData.selectedList = data.selectedList || data.SelectedList || [];
                }
                // 渲染字段选择弹出层
                mpGlobalUtils.renderNjkTemplate({
                    containerId: 'seller_Content',
                    templateId: 'b-template',
                    data: renderData
                });
                GetBusinesShopList(function () {
                    $('#seller_Modal').modal('show');
                });
            },
            error: function (res) {
                App.showTips('加载数据失败!');
            }
        });
    }

    function GetBusinesShopList(callback) {
        var seller_fieldNameList = [];
        var busines_fieldNameList = [];//字段数据（全量）
        var busine_lastSelData = [];//上次选择的数据
        //根据类型获取不同的弹出层数据
        var Get_Busines_ShopList = function () {
            var targetMallId = $("#hidSellerMallID").val();
            var type = $("#hidSellerType").val();
            if (targetMallId != null && Number(targetMallId) > 0) {
                var pageContent = $("#fieldSelList");
                var postData = {
                    mallId: $("#mallID").val(),
                    targetMallId: targetMallId,
                    type: type
                }
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    xhrFields: { withCredentials: true },
                    data: postData,
                    url: mpGlobalUtils.createRequestPath("/memberservicedesk/GetFieldItem"),
                    success: function (res) {

                        //加载数据
                        busines_fieldNameList = res.Data;

                        initSellerTemplate();
                        Busines_Active();
                        App.unblockUI(pageContent);
                        // callback && callback();
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        // callback && callback();
                    }
                });
                callback && callback();
            }
        };


        //底部选区数据
        var initSellerTemplate = function () {
            if (!$.isEmptyObject(busines_fieldNameList)) {
                var html = "<div class='select-item' > <div class='select-business-inner clearfix' >",
                    isCheck = false;
                $(busines_fieldNameList).each(function (index, item) {

                    if ($.isEmptyObject(seller_fieldNameList)) {
                        html += "<span class='s-check-busines-btn' data-item='" + item + "'>" + item + "</span>";
                    } else {
                        $(seller_fieldNameList).each(function (index3, item3) {
                            if (item3 == item) {
                                isCheck = true;
                            }
                        });
                        html += "<span class='s-check-busines-btn" + (isCheck ? " active" : "") + " 'data-item='" + item + "'>" + item + "</span>";
                        isCheck = false;
                    }
                });
                html += "</div></div>";

                $("#fieldSelList").html(html);
                Update_Busines_SelectData();
                busine_lastSelData = seller_fieldNameList;
            }
        };

        //更新全选按钮状态
        var Busines_Check_SelectAll = function () {
            //一级全选框
            var fieldLength = $('.s-check-busines-btn').length;
            if (fieldLength > 0 && fieldLength == $('.s-check-busines-btn.active').length) {
                $('#selectAllBtn').addClass('active');
            }
            else {
                $('#selectAllBtn').removeClass('active')
            }
        };

        //更新选取信息
        var Update_Busines_SelectData = function () {
            seller_fieldNameList = [];
            Busines_Check_SelectAll();
            $('.s-check-busines-btn').each(function () {
                if ($(this).hasClass('active')) {
                    seller_fieldNameList.push($(this).attr('data-item'));
                }
            });
            $("#" + curHandleFieldCountKey).html(seller_fieldNameList.length);
            fieldModuleListObj[curHandleKey] = seller_fieldNameList;

        };

        //事件
        var Busines_Active = function () {
            //单选
            $('.s-check-busines-btn').unbind('click').click(function () {
                $(this).toggleClass('active');
                Update_Busines_SelectData();
            });
            //一级全选
            $("#selectAllBtn").unbind('click').click(function () {
                $(this).toggleClass('active');
                if ($(this).hasClass('active')) {
                    $('.s-check-busines-btn').each(function () {
                        if (!$(this).hasClass('active')) {
                            $(this).addClass('active');
                        }
                    });
                } else {
                    $('.s-check-busines-btn').each(function () {
                        if ($(this).hasClass('active')) {
                            $(this).removeClass('active');
                        }
                    });
                }
                Update_Busines_SelectData();
            });

            //弹窗关闭，输入框内容重置
            $(".closeSellter").click(function () {
                $('.s-check-busines-btn').each(function () {
                    $(this).removeClass('active');
                    for (i in busine_lastSelData) {
                        if ($(this).attr('data-item') == busine_lastSelData[i]) {
                            $(this).addClass('active');
                        }
                    }
                });
                Update_Busines_SelectData();
            });
        };

        //初始加载
        $(document).ready(function () {
            seller_fieldNameList = fieldModuleListObj[curHandleKey];

            Get_Busines_ShopList();
            $("#btnConfirmSeller").click(function () {
                Update_Busines_SelectData();
            });
            if (typeof (busine_IsOnlyShow) == "undefined") {
                $("#btnConfirmSeller").show();
            } else {
                if (busine_IsOnlyShow) {
                    $("#btnConfirmSeller").hide();
                } else {
                    $("#btnConfirmSeller").show();
                }
            }
        });
    }

    return {
        init: function () {
            handleEdit();
            reflashFuncItems();
        },
        doEdit: doEdit,
        addFuncItem: addFuncItem,
        confirmFuncItem: confirmFuncItem,
        reflashFuncItems: reflashFuncItems,
        editFuncItem: editFuncItem,
        delFuncItem: delFuncItem,
        moveUpFuncItem: moveUpFuncItem,
        moveDownFuncItem: moveDownFuncItem,

        initSelFieldList: initSelFieldList
    };
}();