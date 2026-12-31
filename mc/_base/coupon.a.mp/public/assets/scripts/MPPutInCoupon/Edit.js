/// <reference path="../app.js" />
/// <reference path="../../plugins/Jquery.json.js" />
/// <reference path="../../plugins/jquery-1.12.4.min.js" />

var Edit = {
    //后台发券模板ID
    MPPICRID: 0,
    //投放人数
    NumberOfPeople: 0,
    //手动添加券数量
    NumberOfManuaPeople: 0,
    //已选择的券模板集合[最后提交用]
    PutInInfoList: [],
    //是否允许修改
    IsUpdate: true,
    //第三方后台发券类型
    ThirdType: 0,
    //第三方后台发券筛选出来的用户数量
    ThirdCount: 0,
    //Title
    ThirdTitle: "",
    //券投放状态
    PutInState: "",
    //初始化
    init: function () {
        if (Edit.MPPICRID == 0) {
            Edit.MPPICRID = (Tools.GetParam('mppicrID') == null ? 0 : Tools.GetParam('mppicrID'));
        }
        //选择券按钮点击事件绑定
        $("#btn_SelectPutCoupon").click(function () {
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
        //手动添加数据
        $("#a_UserInfo_Add").click(function () {
            Edit.ManualAdd();
        });

        $('#txt_Title').keypress(function (e) {
            if (e.keyCode == 13) {
                e.preventDefault();
            }
        });
        $('#txt_Desc').keypress(function (e) {
            if (e.keyCode == 13) {
                e.preventDefault();
            }
        });

        if (Edit.ThirdType == 0 || Edit.ThirdType == 2) {//原来的逻辑保持不变
            if (Edit.MPPICRID > 0) {
                Edit.initLoad();
            } else {
                Edit.initUploadify();
            }
        } else {
            $("#txt_Title").val(Edit.ThirdTitle);
            $("#divputinobject").html("共计向<span style='color:red'>" + Edit.ThirdCount + "</span>人投放券");
            $("#div_tips").find(".help-block").html("注：提交后请在后台发券列表中查看状态，待变更为待投放时，点击发券进行投放");
            $("#div_UserInfo").hide();
            Edit.NumberOfPeople = Edit.ThirdCount;

            if (Edit.PutInState == 7) {//锁定
                $("#btn_Quit").show();//显示放弃按钮
                $("#btn_Quit").click(function () {
                    Edit.QuitMPPutInCoupon();
                })
            } else {//隐藏提交和放弃
                $("#btn_Save").hide();
            }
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
            data: JSON.stringify(postData),
            contentType: "application/json; charset=utf-8",
            url: "/api/coupon/API/MPPutInCoupon/GetMPPutInCouponRule/",
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                    return;
                }

                $("#txt_Title").val(res.Data.Title);
                $("#txt_Desc").val(res.Data.Desc);
                Edit.IsUpdate = res.Data.IsUpdate;
                //判断是否允许修改数据
                if (Edit.IsUpdate) {
                    Edit.initUploadify();
                } else {
                    //隐藏上传控件
                    $("#div_UserInfo_Upload").hide();
                    //隐藏添加按钮
                    $("#a_UserInfo_Add").hide().unbind();
                    //下载模板按钮隐藏
                    $("#a_mb_Upload").hide().unbind();
                    //隐藏文字信息
                    $("#div_tips").hide();
                    //隐藏全部删除按钮
                    $("#a_UserInfo_DeleteAll").hide().unbind();
                    //隐藏保存按钮
                    $("#btn_Save").hide().unbind();
                    //隐藏选券按钮
                    $("#btn_SelectPutCoupon").hide().unbind();
                    //禁用标题文本框
                    $("#txt_Title").attr("readonly", "readonly");
                    //禁用标题文本框
                    $("#txt_Desc").attr("readonly", "readonly");
                    //隐藏用户数据修改列
                    $("#table_UserInfo").find('th:eq(3)').hide();
                    //修改Title
                    $("#div_Title").text("查看后台发券");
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

        if (App.getBrowserVersion() < 10) {
            if (App.hasFlashPlayer()) {
                Edit.initUploadifyFlash();
            } else {
                //alert("检测到浏览器未安装或已禁用Flash插件，请安装或启用后重新访问该页面。");//不弹框，支持其他的方式传入数据
            }
        } else {
            Edit.InitUploadifyH5();
        }
    },


    //初始化H5的上传控件
    InitUploadifyH5: function () {
        $("#file_excel").uploadifive({
            'auto': true,
            'multi': false,
            'buttonText': "批量上传",
            'fileType': ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/vnd.ms-excel"],// "*.xlsx;*.xls;*.csv;",
            'width': 90,
            'height': 29,
            'queueID': "file_picture_queueID",
            'removeCompleted': true,
            'uploadScript': "/api/coupon/Import/ImportMPPutInCouponUserInfo",
            'onSelect': function (event, queueID, fileObj) {
                if (!Edit.VerifyTitle()) {
                    return;
                }
            },
            'onUpload': function () {
                //置灰并让不可点击
                $("#a_UserInfo_Add").attr("style", "opacity: 0.2").unbind();
                var pageContent = $("#formInfo");
                //App.blockUI(pageContent, false);
                //更新上传数据
                $('#file_excel').data('uploadifive').settings.formData = {
                    'mppicrID': Edit.MPPICRID,
                    'title': $("#txt_Title").val(),
                    'desc': $("#txt_Desc").val(),
                    'mallID': Tools.GetParam('mallID')
                };
            },
            'onProgress': function () {
                //$("#msg").show().text("文件上传中...");
                var pageContent = $("#formInfo");
                App.blockUI(pageContent, false);
            },
            'onError': function () {
                if (arguments[0] == "FORBIDDEN_FILE_TYPE") {
                    alert("上传的文件格式有误");
                }
            },
            'onUploadComplete': function (file, data) {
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

        var uploadstyle = " border: 1px solid #000;background: #FFF !important;color: #333 !important;border-color: #ccc !important;font-weight: normal;text-shadow: 0 0;";
        $("#uploadifive-file_excel").attr("style", $("#uploadifive-file_excel").attr("style") + uploadstyle)
    },

    //初始化Flash文件上传控件
    initUploadifyFlash: function () {
        //初始化文件上传控件
        $("#file_excel").uploadify({
            "auto": true,
            "multi": false,
            "width": 90,
            "height": 29,
            "queueID": "file_picture_queueID",
            "swf": "/assets/plugins/uploadify/uploadify.swf",
            "uploader": "/api/coupon/Import/ImportMPPutInCouponUserInfo",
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
                //置灰并让不可点击
                $("#a_UserInfo_Add").attr("style", "opacity: 0.2").unbind();
                var pageContent = $("#formInfo");
                App.blockUI(pageContent, false);
                //更新动态参数
                $("#file_excel").uploadify('settings', 'formData', {
                    'mppicrID': Edit.MPPICRID,
                    'title': $("#txt_Title").val(),
                    'desc': $("#txt_Desc").val(),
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
    //输入正整数
    PositiveInteger: function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    },
    //删除手动新增的投放对象
    DelField: function (obj) {
        $("#div_Delete_Meessage").text("你确定要删除该记录吗？");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind().click(function () {
            $(obj).parent().parent().remove();
            Edit.NumberOfManuaPeople--;

            //如果投放对象全部都被删除了，则可以重新按照没有投放对象的逻辑显示
            if (Edit.getPeopleCount() <= 0) {
                $("#a_file_upload").hide();
                $("#div_UserInfo_Upload").show();
            }
        });
    },
    //手动添加投放对象
    ManualAdd: function () {
        if ($("#txt_Title").val() == null || $("#txt_Title").val().replace(/\s/g, "") == "") {
            ShowError("标题不能为空,请先输入标题！");
            $("#file_picture_queueID").html("");
        } else {
            $("#div_UserInfo_Upload").hide();
            $("#a_file_upload").show();
            var str = '<tr><td style="display:none;"><input type="hidden" value="1" data-name="tdAddLine" /> </td><td><input type="text" data-name="txt_UserID" onkeyup="Edit.PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    Edit.PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value" maxlength="12" /></td><td ><input data-name="txt_Phone" type="text" onkeyup="Edit.PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    Edit.PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value" maxlength="11" /></td><td ><input data-name="txt_MenberCard" maxlength="20" type="text" /></td><td><a href="javascript:void(0);"  onclick="Edit.DelField(this)" class="btn default btn-xs black"><i class="icon-trash"></i>删除</a></td></tr>';
            $("#tbody_UserInfoList").prepend(str);
            $("#div_UserInfo").show();
            Edit.NumberOfManuaPeople++;
        }
    },
    //获取当前投放对象数量
    getPeopleCount: function () {
        return Edit.NumberOfPeople + Edit.NumberOfManuaPeople;
    },
    //打开选择券的弹层
    ShowSelectCouponModal: function () {

        if (Edit.ThirdType == 0 || Edit.ThirdType == 2) {//如果第三方的优惠券，则不进行数量校验
            if (Edit.IsUserInfoEmpty() == 1) {
                return;
            }
            if (Edit.IsUserInfoEmpty() == 0 && Edit.NumberOfPeople <= 0) {
                ShowError("请先填写投放对象信息");
                return;
            }
        }
        //加载数据加载中图标
        var pageContent = $('#div_CouponList');
        App.blockUI(pageContent, false);
        App.unblockUI(pageContent);
        $("#divConfirm").css("zIndex", 999999);
        $('#div_Modal_SelectCoupon').modal('show');
        // $.ajax({
        //     type: "Get",
        //     xhrFields: { withCredentials: true },
        //     url: "/a/coupon/CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID + "&platformsToShow=1,9",
        //     success: function (res) {
        //         console.log(res)
        //         $("#div_Modal_CouponList").html(res);
        //         App.unblockUI(pageContent);
        //         $("#divConfirm").css("zIndex", 999999);
        //         $('#div_Modal_SelectCoupon').modal('show');
        //     },
        //     error: function (res) {
        //         ShowError("加载数据失败!");
        //         App.unblockUI(pageContent);
        //     }
        // });
    },
    //每人最多领取更改
    EPMaxGetChange: function (td_total, td_EPMax) {
        if ($("#" + td_EPMax).val() != null && $("#" + td_EPMax).val() != "" && $("#" + td_EPMax).val() != "0") {
            if (Number($("#" + td_EPMax).val()) > 100) {
                ShowError("每人领取量已超出限制100,自动变更为1");
                $("#" + td_EPMax).focus();
                $("#" + td_EPMax).val("1");
            }
            var maxCount = Number($("#" + td_EPMax).val()) * Number(Edit.NumberOfPeople + Edit.NumberOfManuaPeople);
            $("#" + td_total).html(maxCount);
        } else {
            $("#" + td_EPMax).val("1");
        }
    },
    //保存已经选择的券到页面
    SaveSelectCouponToPage: function () {
        var trIdName = "tr_CouponRule_ls_";
        //获取已经选择的券模板数据
        // iframe 方式
        var CouponRuleInfo = document.getElementById('iFrame').contentWindow.confirmOn();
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
        if (CouponRuleInfo.StoreOverCount < (Edit.NumberOfPeople + Edit.NumberOfManuaPeople)) {
            ShowError("您选择的券，可用库存不足，请选择可用库存大于或等于【" + (Edit.NumberOfPeople + Edit.NumberOfManuaPeople) + "】的券");
            return;
        }

        var html = $($("#template_CouponRuleInfo").text()).clone();
        html.attr("id", trIdName + CouponRuleInfo.ID);
        html.find('td:eq(0)').html(CouponRuleInfo.TypeName);
        html.find('td:eq(1) span').html(CouponRuleInfo.RuleNo);
        html.find('td:eq(2) span').html(CouponRuleInfo.Name);
        html.find('td:eq(3)').html(CouponRuleInfo.StoreCount);
        html.find('td:eq(4) span').html(CouponRuleInfo.StoreOverCount);
        html.find('td:eq(5) span').html((Edit.NumberOfPeople + Edit.NumberOfManuaPeople));
        html.find('td:eq(5) span').attr("id", "td_StoreC" + CouponRuleInfo.ID);
        //html.find('td:eq(6)').html(1);
        html.find('td:eq(6) input:eq(0)').attr("id", "td_EPMaxGet" + CouponRuleInfo.ID);
        html.find('td:eq(6) input:eq(1)').attr("value", CouponRuleInfo.ID);
        html.find('td:eq(6) input:eq(0)').blur(function () {
            Edit.EPMaxGetChange("td_StoreC" + CouponRuleInfo.ID, "td_EPMaxGet" + CouponRuleInfo.ID);
        });
        html.find('td:eq(7) span').html(CouponRuleInfo.MallOrShopName);
        if (CouponRuleInfo.Verification == 3) {//选择商家
            var shopstr = ''
            if (CouponRuleInfo.Verification == 3) {
                if (CouponRuleInfo.JoinShopList.length > 0) {
                    shopstr = "";
                    CouponRuleInfo.JoinShopList.forEach(function (s) {
                        shopstr += "," + s.Name;
                    });
                    if (shopstr.indexOf(',') > -1) {
                        shopstr = shopstr.substr(1);
                    }
                    shopstr = "'" + shopstr + "'";
                }
            }
            html.find('td:eq(7) img').attr("src", Menu.siteUrl + 'assets/img/search.png');
            html.find('td:eq(7) img').click(function () {
                ShowStrShopTips(shopstr);
            });
        }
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
        CouponRule.StoreCount = (Edit.NumberOfPeople + Edit.NumberOfManuaPeople);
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
            url: "/api/coupon/API/MPPutInCoupon/DeleteCouponRulePutIn/",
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
        // $("#div_UserInfo_Page").html("");
        $("#tbody_UserInfoList").html("");
        //加载分页
        // $("#div_UserInfo_Page").html(resule.Page);
        // $("#div_UserInfo_Page").show();
        var trIdName = "tr_UserInfo_";
        //循环加载列表
        $(resule.Data).each(function (index, item) {
            var html = $($("#template_UserInfo").text()).clone();
            html.attr("id", trIdName + item.ID);
            html.find('td:eq(0)').html((item.UserID == 0 ? "--" : item.UserID));
            html.find('td:eq(1)').html(((item.PhoneNumber == "" || item.PhoneNumber == null) ? "--" : item.PhoneNumber));
            html.find('td:eq(2)').html(((item.CardNumber == "" || item.CardNumber == null) ? "--" : item.CardNumber));
            //html.find('td:eq(4)').html(item.IsEnable ? "否" : "是");
            //html.find('td:eq(5)').html((item.IsSuccess && item.IsSend ? "成功" : ((item.IsSuccess && !item.IsSend) ? "发送中" : "失败")));
            //html.find('td:eq(6)').html((item.IsSuccess ? "" : item.Desc));
            if (Edit.IsUpdate) {
                //删除
                html.find('td:eq(3) a:eq(0)').click(function () {
                    Edit.DeleteUserInfo(item.UserID, item.PhoneNumber, item.CardNumber);
                });
                //html.find('td:eq(4)').hide();
                //html.find('td:eq(5)').hide();
                //html.find('td:eq(6)').hide();
            } else {
                //删除
                html.find('td:eq(3) a:eq(0)').hide();
                html.find('td:eq(3)').hide();
                //html.find('td:eq(4)').show();
                //html.find('td:eq(5)').show();
                //html.find('td:eq(6)').show();
            }
            Edit.MPPICRID = item.MpPutInCouponRuleID;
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
        $("#div_UserInfo_Page").mcPager({
            pageIndex: 1,
            totalPageCount: resule.Count,
            pageSize: 10,
            ajaxProviderFormat: "Edit.UserInfo_PageSelect({0})"
        });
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
            data: JSON.stringify(postData),
            contentType: 'application/json; charset=UTF-8',
            url: "/api/coupon/API/MPPutInCoupon/GetByMPPutInCouponInfoPageList/",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    Edit.LoadUserInfo(res);
                    $("#div_UserInfo_Page").mcPager({
                        pageIndex: pageIndex,
                        totalPageCount: res.Count,
                        pageSize: 10,
                        ajaxProviderFormat: "Edit.UserInfo_PageSelect({0})"
                    });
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
    DeleteUserInfo: function (userID, phoneNumber, cardNumber) {
        $("#div_Delete_Meessage").text("你确定要删除该记录吗？");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind().click(function () {
            //加载等待
            var pageContent = $('#div_UserInfo');
            App.blockUI(pageContent, false);
            var postData = {
                MallID: Menu.mallID,
                MPPICRID: Edit.MPPICRID,
                UserID: userID,
                PhoneNumber: phoneNumber,
                CardNumber: cardNumber
            };

            $.ajax({
                type: "Post",
                data: postData,
                url: "/api/coupon/API/MPPutInCoupon/DeleteMPPutInCouponInfoByID/",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code == 1) {
                        Edit.UserInfo_PageSelect(1);
                        ShowError(res.Message);
                    } else {
                        ShowError(res.Message);
                    }
                },
                error: function (a, b, c) {
                    App.unblockUI(pageContent);
                }
            });
        });
    },
    //手动添加投放对象判断空
    IsUserInfoEmpty: function () {
        var isEmpty = 0; //0刚进入；1有错误；2通过
        var err = "";
        var indexCount = 0;
        var addLins = $("#table_UserInfo tbody tr");//找到行
        if (addLins.length > 0) {
            for (var i = 0; i < addLins.length; i++) {
                var tdAddLine = $.trim(addLins.eq(i).find('input[data-name="tdAddLine"]').val());
                if (tdAddLine != null && tdAddLine == "1") {
                    var InfoEn = {
                        UserID: $.trim(addLins.eq(i).find('input[data-name="txt_UserID"]').val()).replace(/\s/g, ""),
                        PhoneNumber: $.trim(addLins.eq(i).find('input[data-name="txt_Phone"]').val()).replace(/\s/g, ""),
                        MenberCard: $.trim(addLins.eq(i).find('input[data-name="txt_MenberCard"]').val()).replace(/\s/g, "")
                    };
                    if (Number(InfoEn.UserID) <= 0 && InfoEn.PhoneNumber.replace(/\s/g, "") == "" && InfoEn.MenberCard.replace(/\s/g, "") == "") {
                        err = "第" + (i + 1) + "行投放对象的用户信息未填写,请填写"
                        isEmpty = 1;
                        break;
                    }
                    if (InfoEn.UserID != null) {
                        isEmpty = 2;
                        NumberOfManuaPeople = i + 1;
                    }
                }
            }
        }
        if (isEmpty == 1) {
            ShowError(err);
            $("#file_picture_queueID").html("");
        }
        return isEmpty;
    },
    //判断券库存是否足够
    IsUserInfoKC: function () {
        var isEmpty = 0; //0刚进入；1有错误；2通过
        var err = "";
        var indexCount = 0;
        var selLins = $("#div_CouponList tbody tr");//找到行
        if (selLins.length > 0) {
            for (var i = 0; i < selLins.length; i++) {
                var InfoEn = {
                    couponName: $.trim(selLins.eq(i).find('span[data-name="td_CVName"]').text()),//券名称
                    beforeCount: $.trim(selLins.eq(i).find('input[data-name="putCount"]').val()),//原来投放的库存
                    afterCount: $.trim(selLins.eq(i).find('span[data-name="td_StoreCount"]').text()),//现在投放
                    EPMaxGet: $.trim(selLins.eq(i).find('input[data-name="EPMaxGet"]').val()),//每人最多领取
                    kyCount: $.trim(selLins.eq(i).find('span[data-name="td_KYStoreCount"]').text())//可用
                };
                var afterTFCount = Number(InfoEn.EPMaxGet) * (Edit.NumberOfPeople + Edit.NumberOfManuaPeople);

                //if (Number(InfoEn.afterCount) - Number(InfoEn.beforeCount) > Number(InfoEn.kyCount)) {
                if (Number(afterTFCount) - Number(InfoEn.beforeCount) > Number(InfoEn.kyCount)) {
                    err = "第" + (i + 1) + "行,您所选择的券【" + InfoEn.couponName + "】库存不足,请修改投放量或重新选择其他券";
                    isEmpty = 1;
                    break;
                }
            }
        }
        if (isEmpty == 1) {
            ShowError(err);
            $("#file_picture_queueID").html("");
        }
        return isEmpty;
    },
    //保存投放信息
    SaveMPPutInCoupon: function () {
        //标题验证
        if (!Edit.VerifyTitle()) {
            return;
        }

        if (Edit.IsUserInfoEmpty() == 1) {
            return;
        }

        if (Edit.ThirdType == 0 || Edit.ThirdType == 2) {
            //判断是否上传啦投放对象
            if (Edit.IsUserInfoEmpty() == 0 && (Edit.NumberOfPeople <= 0 || Edit.MPPICRID == 0)) {
                ShowError("请先填写投放对象信息");
                return;
            }
        }

        if (Edit.PutInInfoList.length == 0) {
            ShowError("请先选择券");
            return;
        }

        if (Edit.ThirdType == 0 || Edit.ThirdType == 2) {
            if ((Number(Edit.NumberOfPeople) + Number(Edit.NumberOfManuaPeople)) > 10000) {
                ShowError("上传失败，最多只可上传10000条数据！");
                return;
            }
        }

        if (Edit.IsUserInfoKC() == 1) {
            return;
        }
        //加载等待
        var pageContent = $('#formInfo');
        App.blockUI(pageContent, false);

        Edit.PutInInfoList = [];
        $("#div_CouponList tbody tr").each(function (i, tr) {
            var CouponRule = {
                CVRID: $(tr).find('input[data-name="ID"]').val(),
                CVRName: $(tr).find('span[data-name="td_CVName"]').text(),
                CVRRuleNo: $(tr).find('span[data-name="td_CVRuleNo"]').text(),
                EPMaxGet: $(tr).find('input[data-name="EPMaxGet"]').val(),
                StoreCount: $(tr).find('span[data-name="td_StoreCount"]').text(),
                PICMID: $(tr).find('input[data-name="PICMID"]').val(),
            };
            var peopleCount = Number(Edit.NumberOfPeople) + Number(Edit.NumberOfManuaPeople);
            CouponRule.StoreCount = peopleCount * Number(CouponRule.EPMaxGet);
            //有效
            Edit.PutInInfoList.push(CouponRule);
        });
        //console.log(Edit.PutInInfoList);

        var InfoList = [];
        $("#table_UserInfo tbody tr").each(function (i, tr) {
            var tdAddLine = $.trim($(tr).eq(0).find('input[data-name="tdAddLine"]').val());
            if (tdAddLine != null && tdAddLine == "1") {
                var InfoEn = {
                    UserID: $(tr).find('input[data-name="txt_UserID"]').val().replace(/\s/g, ""),
                    PhoneNumber: $(tr).find('input[data-name="txt_Phone"]').val().replace(/\s/g, ""),
                    //MenberCard: $(tr).find('span[data-name="txt_MenberCard"]').val()
                    MenberCard: $(tr).find('input[data-name="txt_MenberCard"]').val().replace(/\s/g, "")
                };
                //手动增加的券
                InfoList.push(InfoEn);
            }
        });

        var postData = {};
        postData.MallID = Menu.mallID;
        postData.MPPICRID = Edit.MPPICRID;
        postData.Title = $("#txt_Title").val().trim();
        postData.Desc = $("#txt_Desc").val().trim();
        postData.PutInInfoList = Edit.PutInInfoList;
        postData.InfoList = InfoList;
        postData.ThirdType = Edit.ThirdType;
        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/coupon/API/MPPutInCoupon/SaveMPPutInCoupon/",
            success: function (res) {
                App.unblockUI(pageContent);
                Edit.MPPICRID = res.Count;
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
                    //msg += "请删除已经添加的券重新选择一次券或调整每人发放量！";
                }
                ShowError(msg);
                setTimeout(function () {
                    if (msg == "保存成功！") {
                        $('#modal_tip').modal('hide');
                        window.location.href = '/a/coupon/MPPutInCoupon/Index?mallID=' + Menu.mallID + '&groupID=' + Tools.GetParam('groupID');
                    }
                }, 2000);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },

    //放弃当前的数据保存
    QuitMPPutInCoupon: function () {

        $("#div_Delete_Meessage").text("是否放弃此页面内所有操作记录与数据");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind().click(function () {
            var pageContent = $('#formInfo');
            var postData = {};
            postData.MallID = Menu.mallID;
            postData.MPPICRID = Edit.MPPICRID;
            $.ajax({
                type: "Post",
                data: postData,
                url: "/API/MPPutInCoupon/QuitMPPutInCoupon/",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code != 1) {
                        ShowError(res.Message);
                        return;
                    }
                    window.location.href = '/a/coupon/MPPutInCoupon/index?mallid=' + Menu.mallID + '&groupID=' + Tools.GetParam('groupID');
                },
                error: function (a, b, c) {
                    App.unblockUI(pageContent);
                }
            });
        });
    },

    //加载券模板数据
    LoadCouponRule: function (res) {
        if (Tools.GetParam("type") != null && Tools.GetParam("type") != 0) {
            App.unblockUI($('#formInfo'));
            return;
        }

        var trIdName = "tr_CouponRule_ls_";
        $(res.Data.PutInCouponInfoList).each(function (index, item) {
            var html = $($("#template_CouponRuleInfo").text()).clone();
            html.attr("id", trIdName + item.CVRID);
            html.find('td:eq(0)').html(item.TypeName);
            html.find('td:eq(1) span').html(item.RuleNo);
            html.find('td:eq(2) span').html(item.Name);
            html.find('td:eq(3)').html(item.StoreCount);
            html.find('td:eq(4) span').html(item.StoreOverCount);
            html.find('td:eq(5) span').html(item.PutInStoreCount);
            html.find('td:eq(5) span').attr("id", "td_StoreC" + item.CVRID);
            if (Edit.IsUpdate) {
                html.find('td:eq(6) input:eq(0)').attr("id", "td_EPMaxGet" + item.CVRID);
                html.find('td:eq(6) input:eq(0)').val(item.EPMaxGet);
                html.find('td:eq(6) input:eq(1)').attr("value", item.CVRID);
                html.find('td:eq(6) input:eq(2)').attr("value", item.PICMID);
                html.find('td:eq(6) input:eq(3)').attr("value", item.PutInStoreCount);
                html.find('td:eq(6) input:eq(0)').blur(function () {
                    Edit.EPMaxGetChange("td_StoreC" + item.CVRID, "td_EPMaxGet" + item.CVRID);
                });
            } else {
                html.find('td:eq(6)').html(item.EPMaxGet);
            }
            //html.find('td:eq(6) input:eq(1)').attr("value", item.CVRID);

            html.find('td:eq(7) span').html((item.Verification == 2 ? "项目" : "商家"));
            if (item.Verification == 3) {//选择商家               
                html.find('td:eq(7) img').attr("src", Menu.siteUrl + 'assets/img/search.png');
                html.find('td:eq(7) img').click(function () {
                    ShowError(item.JoinShopList);
                });
            }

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
        $("#div_Delete_Meessage").text("一旦清空后无法恢复，且会删除之前所选择的券，是否确认清空？");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind().click(function () {
            if (Edit.MPPICRID > 0) {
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
                        Edit.NumberOfPeople = 0;
                        //删除本地用户信息
                        $("#tbody_UserInfoList").html("");
                        $("#div_UserInfo_Page").html("");
                        //隐藏用户信息列表
                        $("#div_UserInfo").hide();
                        ShowError(res.Message);

                        Edit.PutInInfoList = [];
                        $("#tbody_CouponList").html('<tr><td colspan="9" style="text-align:center;">请选择券</td></tr>');
                    },
                    error: function (a, b, c) {
                        App.unblockUI(pageContent);
                    }
                });
            } else {
                Edit.NumberOfManuaPeople = 0;
                $("#tbody_UserInfoList").html("");
                Edit.PutInInfoList = [];
                $("#tbody_CouponList").html('<tr><td colspan="9" style="text-align:center;">请选择券</td></tr>');
            }

        });
    },
    //验证标题[正确返回true,异常返回false]
    VerifyTitle: function () {
        if ($("#txt_Title").val() == null || $("#txt_Title").val().replace(/\s/g, "") == "") {
            ShowError("标题不能为空,请先输入标题！");
            $("#file_picture_queueID").html("");
            return false;
        }
        if ($("#txt_Title").val().length > 30) {
            ShowError("标题不能超过30个字符！");
            $("#file_picture_queueID").html("");
            return false;
        }
        if ($("#txt_Desc").val() != null && $("#txt_Desc").val().length > 20) {
            ShowError("备注不能超过20个汉字！");
            $("#file_picture_queueID").html("");
            return false;
        }
        return true;
    }
};