/// <reference path="../app.js" />
/// <reference path="../../plugins/Jquery.json.js" />
/// <reference path="../../plugins/jquery-1.12.4.min.js" />

var Edit = {
    //后台发券模板ID
    MPPICRID: 0,
    //投放人数
    NumberOfPeople: 0,
    //已选择的券模板集合[最后提交用]
    PutInInfoList: [],
    //是否允许修改
    IsUpdate: true,
    //初始化
    init: function () {
        Edit.MPPICRID = (Tools.GetParam('mppicrID') == null ? 0 : Tools.GetParam('mppicrID'));
        //选择券按钮点击事件绑定
        $("#btn_SelectCoupon").click(function () {
            Edit.ShowSelectCouponModal();
        });
        //选券页面保存按钮点击事件绑定
        $("#btn_Modal_SelectCoupon").click(function () {
            Edit.SaveSelectCouponToPage();
        });
        //保存按钮点击事件绑定
        $("#btn_Save").click(function () {
            Edit.SaveMPPutInCoupon();
        });
        //删除全部用户信息按钮点击事件绑定
        $("#a_UserInfo_DeleteAll").click(function () {
            Edit.DeleteUserInfoAll();
        });
        //隐藏用户发券结果列
        $("#table_UserInfo").find('th:eq(4)').hide();
        $("#table_UserInfo").find('th:eq(5)').hide();
        $("#table_UserInfo").find('th:eq(6)').hide();
        //$("#table_UserInfo").find('th:eq(7)').hide();
        if (Edit.MPPICRID > 0) {
            Edit.initLoad();
        } else {
            Edit.initUploadify();
        }
    },
    //初始化修改页面数据
    initLoad: function () {
        var postData = {};
        postData.MallID = Menu.mallID;
        postData.MPPICRID = Edit.MPPICRID;
        //加载等待
        var pageContent = $('#formInfo');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/MPPutInCoupon/GetMPPutInCouponRule/",
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                    return;
                }

                $("#txt_Title").val(res.Data.Title);
                Edit.IsUpdate = res.Data.IsUpdate;
                //判断是否允许修改数据
                if (Edit.IsUpdate) {
                    Edit.initUploadify();
                } else {
                    //隐藏上传控件
                    $("#div_UserInfo_Upload").hide();
                    //隐藏全部删除按钮
                    $("#a_UserInfo_DeleteAll").hide().unbind();
                    //隐藏保存按钮
                    $("#btn_Save").hide().unbind();
                    //隐藏选券按钮
                    $("#btn_SelectCoupon").hide().unbind();
                    //禁用标题文本框
                    $("#txt_Title").attr("readonly", "readonly");
                    //隐藏用户数据修改列
                    $("#table_UserInfo").find('th:eq(3)').hide();
                    //隐藏用户发券结果列
                    $("#table_UserInfo").find('th:eq(4)').show();
                    $("#table_UserInfo").find('th:eq(5)').show();
                    $("#table_UserInfo").find('th:eq(6)').show();
                    $("#table_UserInfo").find('th:eq(7)').show();
                    //修改Title
                    //$("#div_Title").text("后台发券详情");
                }
                Edit.LoadCouponRule(res);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //初始化文件上传控件
    initUploadify: function () {
        //初始化文件上传控件
        $("#file_excel").uploadify({
            "auto": true,
            "multi": false,
            "width": 90,
            "height": 29,
            "queueID": "file_picture_queueID",
            "swf": "/assets/plugins/uploadify/uploadify.swf",
            "uploader": "/Import/ImportMPPutInCouponUserInfo",
            "buttonText": "批量上传",
            "fileTypeDesc": "Image Files",
            "fileTypeExts": "*.xlsx;*.xls;*.csv;",
            //每添加一个文件至上传队列时触发该事件。
            "onSelect": function (file) {
                //$("#file_picture_queueID").hide();
                //标题验证
                if (!Edit.VerifyTitle()) {
                    return;
                }
            },
            //在开始上传之前的瞬间会触发该事件。
            "onUploadStart": function () {
                var pageContent = $("#formInfo");
                App.blockUI(pageContent, false);
                //更新动态参数
                $("#file_excel").uploadify('settings', 'formData', {
                    'mppicrID': Edit.MPPICRID,
                    'title': $("#txt_Title").val(),
                    'mallID': Tools.GetParam('mallID')
                });
            },
            //上传进度更新时触发该事件。
            "onUploadProgress": function () {
                //$("#msg").show().text("文件上传中...");
                var pageContent = $("#formInfo");
                App.blockUI(pageContent, false);
            },
            //每一个文件上传成功时触发该事件。
            "onUploadSuccess": function (file, data, response) {
                var pageContent = $("#formInfo");
                App.unblockUI(pageContent);
                //清空进度条
                $("#file_picture_queueID").hide().html("");
                //获取返回的数据
                var resule = $.parseJSON(data);
                if (resule.Code != 1) {
                    ShowError(resule.Message);
                    return;
                }
                //加载用户信息
                Edit.LoadUserInfo(resule);
            },
        });
    },
    //打开选择券的弹层
    ShowSelectCouponModal: function () {
        if (Edit.NumberOfPeople <= 0) {
            ShowError("请先上传待投放的用户信息");
            return;
        }
        //判断是否已经选择过券
        if (Edit.PutInInfoList.length > 0) {
            ShowError("每次只能选择一张券，如果需要更改，请先删除已经选择的券，再重新添加");
            return;
        }
        //加载数据加载中图标
        var pageContent = $('#div_CouponList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //url: Menu.siteUrl + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID + "&type=1,2,3",
            url: Menu.siteUrl + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
            success: function (res) {
                $("#div_Modal_CouponList").html(res);
                App.unblockUI(pageContent);

                $('#div_Modal_SelectCoupon').modal('show');
            },
            error: function (res) {
                ShowError("加载数据失败!");
                App.unblockUI(pageContent);
            }
        });
    },
    //保存已经选择的券到页面
    SaveSelectCouponToPage: function () {
        var trIdName = "tr_CouponRule_ls_";
        //获取已经选择的券模板数据
        var CouponRuleInfo = confirmOn();
        if (CouponRuleInfo == "") {
            return;
        }
        //判断当前的券是否已经选择过
        for (var index in Edit.PutInInfoList) {
            if (Edit.PutInInfoList[index].CVRID == CouponRuleInfo.ID) {
                ShowError("已经选择过相同的券");
                return;
            }
        }

        //判断选择的券是否库存充足
        if (CouponRuleInfo.StoreOverCount < Edit.NumberOfPeople) {
            ShowError("您选择的券，可用库存不足，请选择可用库存大于或等于【" + Edit.NumberOfPeople + "】的券");
            return;
        }

        var html = $($("#template_CouponRuleInfo").text()).clone();
        html.attr("id", trIdName + CouponRuleInfo.ID);
        html.find('td:eq(0)').html(CouponRuleInfo.TypeName);
        html.find('td:eq(1)').html(CouponRuleInfo.RuleNo);
        html.find('td:eq(2)').html(CouponRuleInfo.Name);
        html.find('td:eq(3)').html(CouponRuleInfo.StoreCount);
        html.find('td:eq(4)').html(CouponRuleInfo.StoreOverCount);
        html.find('td:eq(5)').html(Edit.NumberOfPeople);
        html.find('td:eq(6)').html(1);
        html.find('td:eq(7)').html(CouponRuleInfo.MallOrShopName);
        html.find('td:eq(8)').html((CouponRuleInfo.IsPwdForVerify ? "是" : "否"));
        //删除
        html.find('td:eq(9) a:eq(0)').click(function () {
            Edit.DeleteCouponRule(trIdName + CouponRuleInfo.ID, CouponRuleInfo.ID, 0);
        });

        //判断是否需要清空已经选择的券列表
        if (Edit.PutInInfoList.length == 0) {
            $("#tbody_CouponList").html("");
        }

        $("#tbody_CouponList").append(html);

        //把已经选择的券加入已选择集合
        var CouponRule = {};
        CouponRule.CVRID = CouponRuleInfo.ID;
        CouponRule.PICMID = 0;
        CouponRule.StoreCount = Edit.NumberOfPeople;
        Edit.PutInInfoList.push(CouponRule);

        $('#div_Modal_SelectCoupon').modal('hide');
    },
    //删除券模板
    DeleteCouponRule: function (trID, cvrID, picmID) {
        $("#div_Delete_Meessage").text("你确定要删除该记录吗？");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind().click(function () {
            //加载等待
            var pageContent = $('#div_UserInfo');
            App.blockUI(pageContent, false);
            if (picmID > 0) {
                //服务器删除已选择的券模板
                Edit.ServerDeleteCouponRule(trID, cvrID, picmID);
            } else {
                //本地删除已选择的券模板
                Edit.LocalDeleteCouponRule(trID, cvrID);
                App.unblockUI(pageContent);
                ShowError("删除成功");
            }
        });
    },
    //服务器删除已选择的券模板
    ServerDeleteCouponRule: function (trID, cvrID, picmID) {
        var postData = {};
        postData.MPPICRID = Edit.MPPICRID;
        postData.MallID = Menu.mallID;
        postData.PICMID = picmID;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/MPPutInCoupon/DeleteCouponRulePutIn/",
            success: function (res) {
                if (res.Code == 1) {
                    //本地删除券模板
                    Edit.LocalDeleteCouponRule(trID, cvrID);
                    App.unblockUI($('#div_UserInfo'));
                    ShowError("删除成功");
                } else {
                    App.unblockUI($('#div_UserInfo'));
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI($('#div_UserInfo'));
            }
        });
    },
    //删除本地已选择的券模板
    LocalDeleteCouponRule: function (trID, cvrID) {
        $("#" + trID).remove();
        var PutInInfoList = [];
        $(Edit.PutInInfoList).each(function (index, item) {
            if (item.CVRID != cvrID) {
                PutInInfoList.push(item);
            }
        });
        Edit.PutInInfoList = PutInInfoList;
    },
    //加载用户信息 
    LoadUserInfo: function (resule) {
        $("#div_UserInfo_Page").html("");
        $("#tbody_UserInfoList").html("");
        //加载分页
        $("#div_UserInfo_Page").html(resule.Page);
        $("#div_UserInfo_Page").show();
        var trIdName = "tr_UserInfo_";
        //循环加载列表
        $(resule.Data).each(function (index, item) {
            var html = $($("#template_UserInfo").text()).clone();
            html.attr("id", trIdName + item.ID);
            html.find('td:eq(0)').html((item.UserID == 0 ? "--" : item.UserID));
            html.find('td:eq(1)').html(((item.PhoneNumber == "" || item.PhoneNumber == null) ? "--" : item.PhoneNumber));
            html.find('td:eq(2)').html(((item.CardNumber == "" || item.CardNumber == null) ? "--" : item.CardNumber));
            html.find('td:eq(4)').html(item.IsEnable ? "否" : "是");
            //html.find('td:eq(5)').html(item.IsSend ? "是" : "否");
            html.find('td:eq(5)').html((item.IsSuccess && item.IsSend ? "成功" : ((item.IsSuccess && !item.IsSend) ? "发送中" : "失败")));
            html.find('td:eq(6)').html((item.IsSuccess ? "" : item.Desc));
            if (Edit.IsUpdate) {
                //删除
                html.find('td:eq(3) a:eq(0)').click(function () {
                    Edit.DeleteUserInfo(item.ID);
                });
                html.find('td:eq(4)').hide();
                //html.find('td:eq(5)').hide();
                html.find('td:eq(5)').hide();
                html.find('td:eq(6)').hide();
            } else {
                //删除
                html.find('td:eq(3) a:eq(0)').hide();
                html.find('td:eq(3)').hide();
                html.find('td:eq(4)').show();
                //html.find('td:eq(5)').show();
                html.find('td:eq(5)').show();
                html.find('td:eq(6)').show();
            }

            Edit.MPPICRID = item.MPPutInCouponRuleID;
            $("#tbody_UserInfoList").append(html);
        });
        if (resule.Data != null || resule.Data != "") {
            Edit.NumberOfPeople = resule.Count;
            //更新库存
            $("#td_StoreCount").text(resule.Count);
            $("#div_UserInfo").show();

            var PutInInfoList = [];
            $(Edit.PutInInfoList).each(function (index, item) {
                item.StoreCount = Edit.NumberOfPeople;
                PutInInfoList.push(item);
            });
            Edit.PutInInfoList = PutInInfoList;
        }
    },
    //用户信息分页
    UserInfo_PageSelect: function (pageIndex) {
        //加载等待
        var pageContent = $('#div_UserInfo');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.MPPICRID = Edit.MPPICRID;
        postData.MallID = Menu.mallID;
        postData.PageSize = 10;
        postData.PageIndex = pageIndex;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/MPPutInCoupon/GetByMPPutInCouponInfoPageList/",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    Edit.LoadUserInfo(res);
                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //删除用户信息
    DeleteUserInfo: function (mppiciID) {
        $("#div_Delete_Meessage").text("你确定要删除该记录吗？");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind().click(function () {
            //加载等待
            var pageContent = $('#div_UserInfo');
            App.blockUI(pageContent, false);
            var postData = {};
            postData.MPPICIID = mppiciID;
            postData.MallID = Menu.mallID;
            $.ajax({
                type: "Post",
                data: postData,
                url: "/API/MPPutInCoupon/DeleteMPPutInCouponInfoByID/",
                success: function (res) {
                    App.unblockUI(pageContent);
                    Edit.UserInfo_PageSelect(1);
                    ShowError(res.Message);
                },
                error: function (a, b, c) {
                    App.unblockUI(pageContent);
                }
            });
        });
    },
    //保存投放信息
    SaveMPPutInCoupon: function () {
        //标题验证
        if (!Edit.VerifyTitle()) {
            return;
        }

        //判断是否上传啦投放对象
        if (Edit.NumberOfPeople <= 0 || Edit.MPPICRID == 0) {
            ShowError("请先上传待投放的用户信息");
            return;
        }

        if (Edit.PutInInfoList.length == 0) {
            ShowError("请先选择券");
            return;
        }

        var postData = {};
        postData.MallID = Menu.mallID;
        postData.MPPICRID = Edit.MPPICRID;
        postData.Title = $("#txt_Title").val().trim();
        postData.PutInInfoList = Edit.PutInInfoList;
        //加载等待
        var pageContent = $('#formInfo');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/MPPutInCoupon/SaveMPPutInCoupon/",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code != 1) {
                    ShowError(res.Message);
                    return;
                }
                var msg = "保存成功！";
                $(res.Data).each(function (index, item) {
                    if (!item.IsSuccess) {
                        msg = msg + "券名称为【" + item.CVRName + "】的券保存失败，失败原因为：【" + item.Message + "】；"
                    }
                });
                if (msg != "保存成功！") {
                    msg += "因为有券选择失败所以本条数据目前处于锁定状态，如果想要恢复正常状态，请删除已经添加的券重新选择一次券即可！";
                }
                ShowError(msg);
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                    window.location.href = '/MPPutInCoupon/index?mallid=' + Menu.mallID + '&groupID=' + Tools.GetParam('groupID');

                }, 2000);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //加载券模板数据
    LoadCouponRule: function (res) {
        var trIdName = "tr_CouponRule_ls_";
        $(res.Data.PutInCouponInfoList).each(function (index, item) {
            var html = $($("#template_CouponRuleInfo").text()).clone();
            html.attr("id", trIdName + item.CVRID);
            html.find('td:eq(0)').html(item.TypeName);
            html.find('td:eq(1)').html(item.RuleNo);
            html.find('td:eq(2)').html(item.Name);
            html.find('td:eq(3)').html(item.StoreCount);
            html.find('td:eq(4)').html(item.StoreOverCount);
            html.find('td:eq(5)').html(item.PutInStoreCount);
            html.find('td:eq(6)').html(1);
            html.find('td:eq(7)').html((item.Verification == 2 ? "商场" : "商家"));
            html.find('td:eq(8)').html((item.IsPwdForVerify ? "是" : "否"));

            if (Edit.IsUpdate) {
                //删除
                html.find('td:eq(9) a:eq(0)').click(function () {
                    Edit.DeleteCouponRule((trIdName + item.CVRID), item.CVRID, item.PICMID);
                });
            } else {
                //删除
                html.find('td:eq(9) a:eq(0)').hide();
                html.find('td:eq(9)').html("--");
            }

            //判断是否需要清空已经选择的券列表
            if (Edit.PutInInfoList.length == 0) {
                $("#tbody_CouponList").html("");
            }

            $("#tbody_CouponList").append(html);
            //把已经选择的券加入已选择集合
            var CouponRule = {};
            CouponRule.CVRID = item.CVRID;
            CouponRule.PICMID = item.PICMID;
            CouponRule.StoreCount = (Edit.NumberOfPeople == 0 ? item.PutInStoreCount : Edit.NumberOfPeople);
            Edit.PutInInfoList.push(CouponRule);
        });
        App.unblockUI($('#formInfo'));
        Edit.UserInfo_PageSelect(1);
    },
    //删除全部用户信息
    DeleteUserInfoAll: function () {
        $("#div_Delete_Meessage").text("你确定要删除全部投放对象吗，一旦删除无法恢复只能重新上传！");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind().click(function () {
            //加载等待
            var pageContent = $('#div_UserInfo');
            App.blockUI(pageContent, false);
            var postData = {};
            postData.MPPICRID = Edit.MPPICRID;
            postData.Title = $("#txt_Title").val();
            postData.MallID = Menu.mallID;
            $.ajax({
                type: "Post",
                data: postData,
                url: "/API/MPPutInCoupon/DeleteMPPutInCouponInfoAll/",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code != 1) {
                        ShowError(res.Message);
                        return;
                    }
                    //删除本地用户信息
                    $("#tbody_UserInfoList").html("");
                    $("#div_UserInfo_Page").html("");
                    //隐藏用户信息列表
                    $("#div_UserInfo").hide();
                    ShowError(res.Message);
                },
                error: function (a, b, c) {
                    App.unblockUI(pageContent);
                }
            });
        });
    },
    //验证标题[正确返回true,异常返回false]
    VerifyTitle: function () {
        if ($("#txt_Title").val() == null || $("#txt_Title").val() == "") {
            ShowError("标题不能为空，请先输入标题！");
            $("#file_picture_queueID").html("");
            return false;
        }
        if ($("#txt_Title").val().length > 30) {
            ShowError("标题不能超过30个字符！");
            $("#file_picture_queueID").html("");
            return false;
        }
        return true;
    }
};