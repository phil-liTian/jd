//跳转按钮
var jumpButtonEdit = function () {
    //开关控制元素显示/隐藏
    function showSwitch() {
        var isJumpButton_Show = $("#cb_JumpButton_Show").prop("checked");
        if (isJumpButton_Show) {
            $("#div_tzan").show();
        } else {
            $("#div_tzan").hide();
        }
    }

    //跳转按钮显示/隐藏 开关切换
    function jumpButtonChecked(show) {
        CVE.doChecked("cb_JumpButton_Show", show);
        $("#cb_JumpButton_Show").trigger("change");
    }

    //加载数据
    function loadData() {
        if (!CVE.UpdateData.data.JumpButton) {
            return;
        }

        //加载系统资源ID
        $("#hidden_JumpButton_SysRefID").val(CVE.UpdateData.data.JumpButton.SysResID);

        //加载按钮名称
        $("#txt_JumpButton_Name").val(CVE.UpdateData.data.JumpButton.Name);

        //加载组件（在init中加载即可）
        //sysf.setCommonSysfunction(CVE.UpdateData.data.JumpButton.SysResID);

        //加载券跳转按钮开关
        jumpButtonChecked(CVE.UpdateData.data.JumpButton.Show);
    }



    //数据验证
    function checkData() {
        if (!$("#cb_JumpButton_Show").prop("checked")) {
            return true;
        }

        if ($("#txt_JumpButton_Name").val().trim().getBytesLength() == 0 || $("#txt_JumpButton_Name").val().trim().replace(/([^x00-xff])/g, "$1a").length > 20) {
            ShowErrMess('【按钮名称】必须在10个汉字以内', true);
            return false;
        }

        return sysf.valid();
    }

    //获取数据
    function getJumpButton() {
        var jumpButtonData = {
            Show: $("#cb_JumpButton_Show").prop("checked"),
            Name: $("#txt_JumpButton_Name").val().trim(),
            SysResID: $("#hidden_JumpButton_SysRefID").val()
        }

        return jumpButtonData;
    }

    //不展示券码选中时自动打开跳转按钮
    function doNotShowCodeToShow() {
        var isJumpButton_Show = $("#cb_JumpButton_Show").prop("checked");
        if (isJumpButton_Show) {
            return;
        }

        //打开跳转按钮
        jumpButtonChecked(true);
    }

    //停车券默认设置
    function parkingTicketDefaultSet() {
        //只处理停车券
        if (Number(Tools.GetParam("cvTypeID")) != 5) {
            return;
        }

        //编辑进入且跳转按钮有配置值时不处理（仅在新增进入时赋默认值）
        if (CVE.CVEID > 0 && (CVE.UpdateData.data.JumpButton && CVE.UpdateData.data.JumpButton.SysResID > 0)) {
            return;
        }

        //选中 不展示券码（会自动打开跳转按钮）
        CVE.doRadioChecked("rb_DoNotShowCode", true);
        $("#rb_DoNotShowCode").trigger("click");

        //设置按钮名称
        $("#txt_JumpButton_Name").val("去缴停车费");

        //选中 系统功能
        $("input[name='mc-sysfunction-cmstype0'][value=1]").attr("checked", true);
        $("input[name='mc-sysfunction-cmstype0'][value=1]").trigger("click");
        $.uniform.update();

        //选中 第一级的停车场
        $(".mc-sysfunction-first").val(100);
        $(".mc-sysfunction-first").trigger("change");

        //选中 第二级的停车场首页
        $(".mc-sysfunction-second").val(101);
        $(".mc-sysfunction-second").trigger("change");
    }


    return {
        init: function () {
            //跳转按钮开关 变更事件
            $(document).delegate("#cb_JumpButton_Show", "change", showSwitch);

            if (CVE.CVEID > 0) {
                if (CVE.UpdateData.data.JumpButton && CVE.UpdateData.data.JumpButton.SysResID > 0) {
                    sysf.resIDList.push(CVE.UpdateData.data.JumpButton.SysResID);
                }
            }

            sysf.load();
            sysf.cssFix();

            //停车券默认设置
            parkingTicketDefaultSet();
        },
        loadData: loadData,
        checkData: checkData,
        getJumpButton: getJumpButton,
        doNotShowCodeToShow: doNotShowCodeToShow
    }
}();


//sysfunction
var sysf = {
    //功能资源id
    resIDList: [],
    isUpdateSysRes: true,
    //当前选择资源结果
    NaviRightSysfunctionRes: null,
    //初始化
    load: function (callback) {
        $(".sysfunction").commonSysfunction({
            domain: Menu.$SiteDomain_MP,
            mallID: Menu.mallID || 0,//MallID
            isEdit: CVE.CVEID > 0,
            showMiniOption:true,
            resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
            resIDList: sysf.resIDList,//资源ID列表
            onChange: function () {//操作控件时，将当前控件的操作结果记录下来
                if (sysf.isUpdateSysRes) {//isUpdateSysRes是自定义参数，是为了在操作控件时才赋值，而在展现控件时不赋值
                    //右侧系统功能
                    sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();//获取选择结果
                }
            }
        });
    },
    valid: function () {
        sysf.getResult();
        if (sysf.NaviRightSysfunctionRes == null) {//选了系统功能或自定义链接，但是又没选完时提示
            App.showTips("请设置跳转链接");
            return false;
        } if (sysf.NaviRightSysfunctionRes.success == false) {
            App.showTips("导航自定义按钮：" + sysf.NaviRightSysfunctionRes.err);
            return false;
        }
        return true;
    },
    //获取结果
    getResult: function () {
        sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();
    },
    //编辑进入时设置值
    setCommonSysfunction: function (resID) {
        $(".sysfunction").setCommonSysfunction(0, null, resID)
    },
    //清除数据
    remove: function () {
        sysf.NaviRightSysfunctionRes = null;
    },
    cssFix: function () {
        $(".radio-list").parent().parent().parent().css("margin-left", "66px");
        $(".radio-list").parent().parent().parent().css("margin-top", "-26px");
        //$(".radio-inline").css("margin-left", "20px").css("margin-right", "20px");
        $("input[type = 'radio']").css("margin-top", "2px");
        $(".mc-sysfunction-funtionurl").attr("placeholder", "输入该小程序对应的H5页面路径即可（仅支持https）");
        $(".mc-sysfunction-funtionurl").parent().css("padding-right", "0px");
    }
}