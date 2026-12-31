var Edit = function () {
    //var formopencard = $('#formOpenCard');
    var form = $('#formInfo');
    var _MallID = $("#MallID").val();
    var _ID = $("#ID").val();

    function doEdit() {
        //var itemCount = $("#divFuncItems table tbody tr[name='yesData']").length;
        //if (itemCount <=0) {
        //    App.showTips("请添加自定义口信息");
        //    return;
        //}
        //var formOpenCardData = formopencard.serializeObject();
        var formData = form.serializeObject();
        if (formData.IsDiyCardTitile=="true" && formData.DiyCardTitle=="")
        {
            App.showTips("请输入自定义卡Title名称");
            return false;
        }

        //formData.IsDefaultRedirect = formOpenCardData.IsDefaultRedirect;
        //formData.RedirectUrl = formOpenCardData.RedirectUrl;

        //var isDefaultRedirect = $("input[type='radio'][name='IsDefaultRedirect']").value

        if (formData.CardNoShowWays == undefined)
        {
            App.showTips("请选择卡号展示方式");
            return false;
        }

        if (formData.IsShowInfoBar == "on") {
            formData.IsShowInfoBar = true;
            formData.InfoShowContent = [];
            $("input[type='checkbox'][name='infomaction']").each(function () {
                if ($(this).is(":checked"))
                {
                    formData.InfoShowContent.push($(this).val());
                }
            });

            if (formData.InfoShowContent == "")
            {
                App.showTips("请选择展示内容");
                return false;
            }
        } else {
            formData.IsShowInfoBar = false;
        }

        var resList = [];
        $("#divFuncItems table tbody tr[name='yesData']").each(function () {
            resList.push({
                Name: $(this).attr("data-Name"),
                SysfunctionRes:$(this).attr("data-SysfunctionRes")==""?null: JSON.parse($(this).attr("data-SysfunctionRes")),
                SysfunctionResID: $(this).attr("data-SysfunctionResID"),
                ResDesc: $(this).attr("data-ResDesc")
            });
        });


        //if (resList == "")
        //{
        //    App.showTips("请添加自定义入口信息");
        //    return false;
        //}

        var resActionList = [];
        $("#divActionFuncItems table tbody tr[name='yesData']").each(function () {
            resActionList.push({
                Name: $(this).attr("data-Name"),
                SysfunctionRes: $(this).attr("data-SysfunctionRes") == "" ? null : JSON.parse($(this).attr("data-SysfunctionRes")),
                SysfunctionResID: $(this).attr("data-SysfunctionResID"),
                ResDesc: $(this).attr("data-ResDesc")
            });
        });

        var resPrivilegeList = [];
        $("#divPrivilegeFuncItems table tbody tr[name='yesData']").each(function () {
            resPrivilegeList.push({
                Name: $(this).attr("data-Name"),
                PrivilegeDesc: $(this).attr("data-PrivilegeDesc"),
                PrivilegeStartTime: $(this).attr("data-PrivilegeStartTime"),
                PrivilegeEndTime: $(this).attr("data-PrivilegeEndTime"),
                SysfunctionRes: $(this).attr("data-SysfunctionRes") == "" ? null : JSON.parse($(this).attr("data-SysfunctionRes")),
                SysfunctionResID: $(this).attr("data-SysfunctionResID"),
                ResDesc: $(this).attr("data-ResDesc")
            });
        });

        var pageContent = $('form');
        App.blockUI(pageContent, false);

        var postData = "formData=" + encodeURIComponent(JSON.stringify(formData))
            + "&resListData=" + encodeURIComponent(JSON.stringify(resList))
        + "&resActionListData=" + encodeURIComponent(JSON.stringify(resActionList))
        + "&resPrivilegeListData=" + encodeURIComponent(JSON.stringify(resPrivilegeList))
        // MpService 中缺少此接口，暂时保留 $.ajax 调用
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/user/AliPay/AliPayCRMConfigDoEdit?mallID=" + $("#MallID").val(),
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
    ////////////////////// 自定义入口 Start Function ///////////////////////////
    //添加列表项
    function addFuncItem() {

        var itemCount = $("#divFuncItems table tbody tr[name='yesData']").length;
        if (itemCount >= 8) {
            App.showTips("操作已取消，最多支持添加8个入口，无法再添加！");
            return;
        }
       
        $("#titleName").text("新增自定义入口");
        $("#itemNum").val("");
        $("#FuncItemName").val("");

        $("#divConfirm_FuncItem .sysfunction").emptyCommonSysfunction();
        $("#divConfirm_FuncItem").modal("show");
    }

    //确认增加或修改列表项
    function confirmFuncItem() {
        if ($("#FuncItemName").val().length == 0) {
            App.showTips("入口名称不能为空");
            return;
        }

        //删除“无数据”行
        if ($("#divFuncItems table tbody tr.nodata").length > 0) {
            $("#divFuncItems table tbody tr.nodata").remove();
        }

        var sysfuncRes = $("#divConfirm_FuncItem .sysfunction").getSysfunctionResult();
        if (sysfuncRes.success == false) {
            App.showTips(sysfuncRes.err);
            return;
        }

        var item = {};
        item.Name = $("#FuncItemName").val().trim();
        item.SysfunctionRes =JSON.stringify(sysfuncRes);
        item.ResDesc = sysfuncRes.ResDesc;

        //列表展现
        if ($("#itemNum").val() == "") {//添加
            var num = $("#divFuncItems table tbody tr[name='yesData']").length;
            var template = $("#funcItemTRTemplate").html();
            var html = new EJS({ text: template }).render({ data: item, num: num==0?1:num+1 });
            $("#divFuncItems table tbody").append(html);

            reflashFuncItems();
        }
        else {//编辑

            var trIndex = $("#itemNum").val() - 1;
            var editTR = $("#divFuncItems table tbody tr")[trIndex];
            $($(editTR).find("td")[1]).text(item.Name);//名称
            //打开内容
            //var _ResDesc = item.ResDesc.length <= 16 ? item.ResDesc : (item.ResDesc.substring(0, 16) + "...");
            $($(editTR).find("td")[2]).text(item.ResDesc);
            $($(editTR).find("td")[2]).attr("title", item.ResDesc);//tooltip
            $(editTR).attr("data-SysfunctionRes", item.SysfunctionRes);
            $(editTR).attr("data-ResDesc", item.ResDesc);
            $(editTR).attr("data-Name", item.Name);

        }

        $("#divConfirm_FuncItem").modal("hide");

    }

    function editFuncItem(obj) {
        $("#titleName").text("编辑自定义入口");
        var sysfunctionResID = $(obj).closest("tr").attr("data-SysfunctionResID");
        var sysfunctionRes = $(obj).closest("tr").attr("data-SysfunctionRes");
        var name = $(obj).closest("tr").attr("data-Name");
        var num = $(obj).closest("tr").attr("data-Num");
        //清空
        $("#FuncItemName").val("");

        $("#itemNum").val(num);
        $("#FuncItemName").val(name);

        $("#divConfirm_FuncItem .sysfunction").setCommonSysfunction(0, sysfunctionRes==""?"":JSON.parse(sysfunctionRes), sysfunctionResID);

        $("#divConfirm_FuncItem").modal("show");
    }

    //删除列表项
    function delFuncItem(obj) {
        $(obj).closest("tr").remove();
        var dataTr = $("#divFuncItems table tbody");
        if ($(dataTr).find("tr[name='yesData']").length == 0)
        {
            var str = NoDataTemplate.div();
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
                $(this).find("td:eq(3) a").attr("disabled",false);
                num++;
            });

            $("#divFuncItems tr:eq(1) td:eq(3) a:eq(0)").attr("disabled", true);//第一行不允许上移
            $("#divFuncItems tr:last td:eq(3) a:eq(1)").attr("disabled", true);//最后一行不允许下移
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

    //////////////////////////////  卡行动点 Start Function //////////////////////////////
    //添加列表项
    function addActionFuncItem() {

        var itemCount = $("#divActionFuncItems table tbody tr[name='yesData']").length;
        if (itemCount >= 4) {
            App.showTips("操作已取消，最多支持添加4个行动点，无法再添加！");
            return;
        }

        $("#actionTitleName").text("新增卡行动点");
        $("#actionItemNum").val("");
        $("#ActionFuncItemName").val("");

        $("#divActionConfirm_FuncItem .sysfunction").emptyCommonSysfunction();
        $("#divActionConfirm_FuncItem").modal("show");
    }

    //确认增加或修改列表项
    function confirmActionFuncItem() {
        if ($("#ActionFuncItemName").val().length == 0) {
            App.showTips("卡行动名称不能为空");
            return;
        }

        //删除“无数据”行
        if ($("#divActionFuncItems table tbody tr.nodata").length > 0) {
            $("#divActionFuncItems table tbody tr.nodata").remove();
        }

        var sysfuncRes = $("#divActionConfirm_FuncItem .sysfunction").getSysfunctionResult();
        if (sysfuncRes.success == false) {
            App.showTips(sysfuncRes.err);
            return;
        }

        var item = {};
        item.Name = $("#ActionFuncItemName").val().trim();
        item.SysfunctionRes = JSON.stringify(sysfuncRes);
        item.ResDesc = sysfuncRes.ResDesc;

        //列表展现
        if ($("#actionItemNum").val() == "") {//添加
            var num = $("#divActionFuncItems table tbody tr[name='yesData']").length;
            var template = $("#funcItemActionTRTemplate").html();
            var html = new EJS({ text: template }).render({ data: item, num: num == 0 ? 1 : num + 1 });
            $("#divActionFuncItems table tbody").append(html);

            reflashActionFuncItems();
        }
        else {//编辑

            var trIndex = $("#actionItemNum").val() - 1;
            var editTR = $("#divActionFuncItems table tbody tr")[trIndex];
            $($(editTR).find("td")[1]).text(item.Name);//名称
            //打开内容
            //var _ResDesc = item.ResDesc.length <= 16 ? item.ResDesc : (item.ResDesc.substring(0, 16) + "...");
            $($(editTR).find("td")[2]).text(item.ResDesc);
            $($(editTR).find("td")[2]).attr("title", item.ResDesc);//tooltip
            $(editTR).attr("data-SysfunctionRes", item.SysfunctionRes);
            $(editTR).attr("data-ResDesc", item.ResDesc);
            $(editTR).attr("data-Name", item.Name);

        }

        $("#divActionConfirm_FuncItem").modal("hide");

    }

    function editActionFuncItem(obj) {
        $("#actionTitleName").text("编辑卡行动点");
        var sysfunctionResID = $(obj).closest("tr").attr("data-SysfunctionResID");
        var sysfunctionRes = $(obj).closest("tr").attr("data-SysfunctionRes");
        var name = $(obj).closest("tr").attr("data-Name");
        var num = $(obj).closest("tr").attr("data-Num");
        //清空
        $("#ActionFuncItemName").val("");

        $("#actionItemNum").val(num);
        $("#ActionFuncItemName").val(name);

        $("#divActionConfirm_FuncItem .sysfunction").setCommonSysfunction(0, sysfunctionRes == "" ? "" : JSON.parse(sysfunctionRes), sysfunctionResID);

        $("#divActionConfirm_FuncItem").modal("show");
    }

    //删除列表项
    function delActionFuncItem(obj) {
        $(obj).closest("tr").remove();
        var dataTr = $("#divActionFuncItems table tbody");
        if ($(dataTr).find("tr[name='yesData']").length == 0) {
            var str = NoDataTemplate.div();
            dataTr.append(str);
        }
        reflashActionFuncItems();
    }

    //移动、删除时重新展现列表项
    function reflashActionFuncItems() {
        //展现列表项
        //$("#divFuncItems table tbody").empty();
        var dataTr = $("#divActionFuncItems table tbody tr[name='yesData']");
        var num = 1;
        if (dataTr.length > 0) {

            $(dataTr).each(function () {
                $(this).find("td:eq(0)").text(num);
                $(this).attr("data-Num", num);
                $(this).find("td:eq(3) a").attr("disabled", false);
                num++;
            });

            $("#divActionFuncItems tr:eq(1) td:eq(3) a:eq(0)").attr("disabled", true);//第一行不允许上移
            $("#divActionFuncItems tr:last td:eq(3) a:eq(1)").attr("disabled", true);//最后一行不允许下移
        }
    }

    function moveUpActionFuncItem(obj) {
        var $tr = $(obj).closest("tr");
        if ($tr.index() != 0) {
            $tr.prev().before($tr);
        }

        reflashActionFuncItems();
    }

    function moveDownActionFuncItem(obj) {
        var trLength = $(obj).closest("tbody").find("tr").length;
        var $tr = $(obj).parents("tr");
        if ($tr.index() != trLength - 1) {
            $tr.next().after($tr);
        }

        reflashActionFuncItems();
    }

    //////////////////////////////  卡行动点 End Function //////////////////////////////

    //////////////////////////////  外部权益 Start Function //////////////////////////////
    //添加列表项
    function addPrivilegeFuncItem() {

        var itemCount = $("#divPrivilegeFuncItems table tbody tr[name='yesData']").length;
        if (itemCount >= 10) {
            App.showTips("操作已取消，最多支持添加10个外部权益，无法再添加！");
            return;
        }

        $("#privilegeTitleName").text("新增外部权益");
        $("#privilegeItemNum").val("");
        $("#PrivilegeFuncItemName").val("");
        $("#PrivilegeDesc").val("");
        $("#PrivilegeStartTime").val("");
        $("#PrivilegeEndTime").val("")
        $("#divPrivilegeConfirm_FuncItem .sysfunction").emptyCommonSysfunction();
        $("#divPrivilegeConfirm_FuncItem").modal("show");
    }

    //确认增加或修改列表项
    function confirmPrivilegeFuncItem() {
        if ($("#PrivilegeFuncItemName").val().length == 0) {
            App.showTips("外部权益标题不能为空");
            return;
        }
        if ($("#PrivilegeDesc").val().length == 0) {
            App.showTips("权益描述不能为空");
            return;
        }
        if ($("#PrivilegeStartTime").val().trim() == "")
        {
            App.showTips("权益开始时间不能为空");
            return;
        }
        if ($("#PrivilegeEndTime").val().trim() == "") {
            App.showTips("权益结束时间不能为空");
            return;
        }

        var reg = new RegExp("-", "g");
        var startTime = Date.parse($("#PrivilegeStartTime").val().replace(reg, "/"));
        var endTime = Date.parse($("#PrivilegeEndTime").val().replace(reg, "/"));

        if (endTime <= startTime)
        {
            App.showTips("权益结束时间必须晚于权益开始时间");
            return;
        }
        
        //删除“无数据”行
        if ($("#divPrivilegeFuncItems table tbody tr.nodata").length > 0) {
            $("#divPrivilegeFuncItems table tbody tr.nodata").remove();
        }

        var sysfuncRes = $("#divPrivilegeConfirm_FuncItem .sysfunction").getSysfunctionResult();
        if (sysfuncRes.success == false) {
            App.showTips(sysfuncRes.err);
            return;
        }

        var item = {};
        item.Name = $("#PrivilegeFuncItemName").val().trim();
        item.PrivilegeDesc = $("#PrivilegeDesc").val().trim();
        item.PrivilegeStartTime = $("#PrivilegeStartTime").val().trim();
        item.PrivilegeEndTime = $("#PrivilegeEndTime").val().trim();
        item.SysfunctionRes = JSON.stringify(sysfuncRes);
        item.ResDesc = sysfuncRes.ResDesc;

        //列表展现
        if ($("#privilegeItemNum").val() == "") {//添加
            var num = $("#divPrivilegeFuncItems table tbody tr[name='yesData']").length;
            var template = $("#funcItemPrivilegeTRTemplate").html();
            var html = new EJS({ text: template }).render({ data: item, num: num == 0 ? 1 : num + 1 });
            $("#divPrivilegeFuncItems table tbody").append(html);

            reflashPrivilegeFuncItems();
        }
        else {//编辑

            var trIndex = $("#privilegeItemNum").val() - 1;
            var editTR = $("#divPrivilegeFuncItems table tbody tr")[trIndex];
            $($(editTR).find("td")[1]).text(item.Name);//名称
            $($(editTR).find("td")[2]).text(item.PrivilegeDesc);
            $($(editTR).find("td")[3]).text(item.PrivilegeStartTime);
            $($(editTR).find("td")[4]).text(item.PrivilegeEndTime);
            //打开内容
            //var _ResDesc = item.ResDesc.length <= 16 ? item.ResDesc : (item.ResDesc.substring(0, 16) + "...");
            $($(editTR).find("td")[5]).text(item.ResDesc);
            $($(editTR).find("td")[5]).attr("title", item.ResDesc);//tooltip
            $(editTR).attr("data-SysfunctionRes", item.SysfunctionRes);
            $(editTR).attr("data-ResDesc", item.ResDesc);
            $(editTR).attr("data-Name", item.Name);
            $(editTR).attr("data-PrivilegeDesc", item.PrivilegeDesc);
            $(editTR).attr("data-PrivilegeStartTime", item.PrivilegeStartTime);
            $(editTR).attr("data-PrivilegeEndTime", item.PrivilegeEndTime);

        }

        $("#divPrivilegeConfirm_FuncItem").modal("hide");

    }

    function editPrivilegeFuncItem(obj) {
        $("#privilegeTitleName").text("编辑外部权益");
        var sysfunctionResID = $(obj).closest("tr").attr("data-SysfunctionResID");
        var sysfunctionRes = $(obj).closest("tr").attr("data-SysfunctionRes");
        var name = $(obj).closest("tr").attr("data-Name");
        var num = $(obj).closest("tr").attr("data-Num");
        var privilegeDesc = $(obj).closest("tr").attr("data-PrivilegeDesc");
        var privilegeStartTime = $(obj).closest("tr").attr("data-PrivilegeStartTime");
        var privilegeEndTime = $(obj).closest("tr").attr("data-PrivilegeEndTime");
        //清空
        $("#PrivilegeFuncItemName").val("");

        $("#privilegeItemNum").val(num);
        $("#PrivilegeFuncItemName").val(name);
        $("#PrivilegeDesc").val(privilegeDesc);
        $("#PrivilegeStartTime").val(privilegeStartTime);
        $("#PrivilegeEndTime").val(privilegeEndTime);

        $("#divPrivilegeConfirm_FuncItem .sysfunction").setCommonSysfunction(0, sysfunctionRes == "" ? "" : JSON.parse(sysfunctionRes), sysfunctionResID);

        $("#divPrivilegeConfirm_FuncItem").modal("show");
    }

    //删除列表项
    function delPrivilegeFuncItem(obj) {
        $(obj).closest("tr").remove();
        var dataTr = $("#divPrivilegeFuncItems table tbody");
        if ($(dataTr).find("tr[name='yesData']").length == 0) {
            var str = NoDataTemplate.div();
            dataTr.append(str);
        }
        reflashPrivilegeFuncItems();
    }

    //移动、删除时重新展现列表项
    function reflashPrivilegeFuncItems() {
        //展现列表项
        //$("#divFuncItems table tbody").empty();
        var dataTr = $("#divPrivilegeFuncItems table tbody tr[name='yesData']");
        var num = 1;
        if (dataTr.length > 0) {

            $(dataTr).each(function () {
                $(this).find("td:eq(0)").text(num);
                $(this).attr("data-Num", num);
                //$(this).find("td:eq(6) a").attr("disabled", false);
                num++;
            });

            //$("#divPrivilegeFuncItems tr:eq(1) td:eq(6) a:eq(0)").attr("disabled", true);//第一行不允许上移
            //$("#divPrivilegeFuncItems tr:last td:eq(6) a:eq(1)").attr("disabled", true);//最后一行不允许下移
        }
    }

    function moveUpPrivilegeFuncItem(obj) {
        var $tr = $(obj).closest("tr");
        if ($tr.index() != 0) {
            $tr.prev().before($tr);
        }

        reflashPrivilegeFuncItems();
    }

    function moveDownPrivilegeFuncItem(obj) {
        var trLength = $(obj).closest("tbody").find("tr").length;
        var $tr = $(obj).parents("tr");
        if ($tr.index() != trLength - 1) {
            $tr.next().after($tr);
        }

        reflashPrivilegeFuncItems();
    }

    function trimTrailingSlash(url) {
        if (url && url.slice(-1) === '/') {
            return url.slice(0, -1);
        }
        return url;
    }

    //////////////////////////////  外部权益 End Function //////////////////////////////

    function handleEdit() {
        $(".sysfunction").commonSysfunction({
            domain: trimTrailingSlash(SiteDomain_MallMp),//MP后台的域名http://mp-t.mallcoo.cn
            mallID: _MallID || Tools.GetParam("mallID"),
            isEdit: _ID > 0,//新增还是编辑
            resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
            resIDList: [],//资源ID列表
            onChange: function () {//操作控件时，将当前控件的操作结果记录下来
            }
        });

        $(document).on("change", "#IsShowInfoBar", function () {
            if ($(this).is(":checked")) {
                $("#divInfomation").show();
            } else {
                $("#divInfomation").hide();
                $("input[type='checkbox'][name='infomaction']").parent().removeClass("checked");
            }
        });

        $('#PrivilegeStartTime').daterangepicker({
            "timePicker": true,
            "singleDatePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),
        }
//, function(start, end, label) {
    //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
//}
);

        $('#PrivilegeStartTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#PrivilegeStartTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        $('#PrivilegeEndTime').daterangepicker({
            "timePicker": true,
            "singleDatePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),
        }
//, function(start, end, label) {
    //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
//}
);

        $('#PrivilegeEndTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#PrivilegeEndTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    };

    return {
        init: function () {
            handleEdit();
            reflashFuncItems();
            reflashActionFuncItems();
            reflashPrivilegeFuncItems();
        },
        doEdit:doEdit,
        addFuncItem: addFuncItem,
        confirmFuncItem: confirmFuncItem,
        reflashFuncItems: reflashFuncItems,
        editFuncItem: editFuncItem,
        delFuncItem:delFuncItem,
        moveUpFuncItem: moveUpFuncItem,
        moveDownFuncItem: moveDownFuncItem,

        addActionFuncItem: addActionFuncItem,
        confirmActionFuncItem: confirmActionFuncItem,
        reflashActionFuncItems: reflashActionFuncItems,
        editActionFuncItem: editActionFuncItem,
        delActionFuncItem: delActionFuncItem,
        moveUpActionFuncItem: moveUpActionFuncItem,
        moveDownActionFuncItem: moveDownActionFuncItem,

        addPrivilegeFuncItem: addPrivilegeFuncItem,
        confirmPrivilegeFuncItem: confirmPrivilegeFuncItem,
        reflashPrivilegeFuncItems: reflashPrivilegeFuncItems,
        editPrivilegeFuncItem: editPrivilegeFuncItem,
        delPrivilegeFuncItem: delPrivilegeFuncItem,
        moveUpPrivilegeFuncItem: moveUpPrivilegeFuncItem,
        moveDownPrivilegeFuncItem: moveDownPrivilegeFuncItem
    };
}();