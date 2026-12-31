/// <reference path="../../plugins/jquery-1.10.2.min.js" />

//最终返回的商场ID
var seller_mallIdList = [];
var CVL = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 20,
    //数据
    PageData: [],
    //导入ID
    ImportID: 0,
    //ErrList导出错误数据
    ErrList: {},
    //编号
    RuleNo: "",
    //导出地址
    ImportUrl: "",
    //临时记录ruleid，方便后面的查询快速查询（商场券模板ID）
    selectRuleID: "",
    //临时记录ruleid，方便后面的查询快速查询（集团券模板ID）
    selectGroupRuleID: "",
    //临时记录ruleid，方便后面的查询快速查询（商户券模板ID）
    selectShopRuleID: "",
    //商户券 适用商户
    selectShopID: -1,
    //微信券模板列表页面
    WxCouponRuleListUrl: "",
    //券模板信息展示模板
    RuleInfoTemp: null,
    //数据加载中
    loading: false,
    //初始化
    init: function () {
        //商场券/集团券 切换点击
        $(document).delegate("a[name='a_BlevelType']", "click", CVL.changeBlevelType);

        //只看有可用库存的券模板勾选事件
        $(document).delegate("#cb_isStock", "change", function () {
            CVL.PageSelect(1);
        });

        //设置券码扫码打开环境
        $(document).delegate("#btn_LiteappSetting", "click", CVL.showLiteappSetting);

        //批量添加按钮
        $(document).delegate("#btn_batchImport", "click", CVL.showBatchImport);

        //设置小程序扫码环境确认保存
        $(document).delegate("#btn_SaveLiteappSetting", "click", CVL.saveCommonCodeSet);

        //券渠道导航
        CVL.platformNavigation();
        $("a[name='a_temp']").attr("href", window.location.origin + "/upload/ThirdVCode/example.xlsx");
        CVL.InitScroll();

        CVL.urlSearchInit();

        CVL.initDate();

        CVL.PageSelect(1);

        $('#div_Import').on('hide.bs.modal', function () {
            $("#div_UpdateStoreCount").modal('hide');
        });

        //批量添加弹框关闭时重置内容
        $('#div_BatchImport').on('hide.bs.modal', function () {
            $("#file_batchImport").show();
            $("#file_batchImport_queueID").show().html("");
            $("#div_batchImportResult").html("");
        });

        //初始化批量导入按钮事件
        CVL.initBatchImportEvents();

        CVL.initUploadify();

        $("#btnPutOn").click(function () {
            if ($("input[name='PutInChannel']:checked").val() == undefined) {
                alert('未选择投放方式，请选择');
            }
            else {
                CVL.PutOn();
            }
        });
        $("#btnExport").click(function () {
            CVL.ErrExport();
        });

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
    },
    //初始化上传控件
    initUploadify: function () {
        if (App.getBrowserVersion() < 10) {
            if (App.hasFlashPlayer()) {
                CVL.initUploadifyFlash();
            } else {
                //alert("检测到浏览器未安装或已禁用Flash插件，请安装或启用后重新访问该页面。");//不弹框，支持其他的方式传入数据
            }
        } else {
            CVL.InitUploadifyH5();
        }
    },

    //初始化H5的上传控件
    InitUploadifyH5: function () {
        var pageContent = $("#loddingDiv");
        $("#file_excel").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "上传文件",
            'width': 90,
            'height': 29,
            'queueID': "file_picture_queueID",
            'removeCompleted': true,
            'uploadScript': "/Import/ImportThirdVCode",
            'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
            'onUpload': function () {
                $('#file_excel').data('uploadifive').settings.formData = {
                    'cvrid': CVL.ImportID,
                    'ruleNo': CVL.RuleNo,
                    'mallID': Tools.GetParam('mallID')
                };
            },
            'onProgress': function () {
                App.blockUI(pageContent, false);
            },
            'onError': function () {
                if (arguments[0] == "FORBIDDEN_FILE_TYPE") {
                    alert("上传的文件格式有误");
                }
            },
            'onUploadComplete': function (file, data) {
                App.unblockUI(pageContent);
                $("#file_excel").hide();
                $("#cardvoucherlimitmsg").hide();
                $("a[name='a_temp']").hide();
                $("#file_picture_queueID").hide().html("");
                var data = $.parseJSON(data);
                $("#divThirdCode").show();
                $("#divExport").hide();

                //上传的Excel文件验证
                if (data.Code != 1) {
                    ShowError(data.Message);
                    return false;
                }

                if (data != null && data.data != null && data.data.length > 0)//有错误数据
                {
                    ErrList = data.data;
                    var _trStr = "";
                    data.data.forEach(function (s) {
                        _trStr += '<tr><td style="text-align:center;">' + s.VCode.Code + '</td><td style="text-align:center;">' + s.Message + '</td></tr>';
                    });
                    if (_trStr != "") {
                        $("#divExport").show();
                    }
                    $("#div_thirdCodeList").html(_trStr);
                    $("#div_thirdCodeListJUMP").hide();
                    $("#tab_thirdCodelist").show();
                    $("#downloadmodel").show();

                    var _str = "";
                    if (data.Code == 1) {

                        _str = "Excel数据共" + data.ocount + "条，导入失败" + data.errCount + "条，导入成功" + data.suCount + "条";

                        $.ajax({
                            type: "Post",
                            data: { vclist: JSON.stringify(ErrList) },
                            url: "/CardVoucher/ErrListExport",
                            success: function (res) {
                                CVL.ImportUrl = res;
                            }
                        });
                    }
                    else {
                        _str = data.Message;
                    }
                }
                else {
                    _str = "Excel数据共" + data.ocount + "条，导入失败" + data.errCount + "条，导入成功" + data.suCount + "条";
                    $("#tab_thirdCodelist").hide();
                    var msg = "<a href='{0}'>详情</a>";
                    var herf = window.location.origin + "/CardVoucher/ThirdPartyVCodeList?mallID=" + Tools.GetParam("mallID") + "&groupID=1&cvrid=" + CVL.ImportID + "&ruleNo=" + CVL.RuleNo + "&state=3";
                    msg = msg.format(herf);
                    $("#div_thirdCodeListJUMP").html(msg);
                    $("#div_thirdCodeListJUMP").show();
                }
                $("#divThirdVCodeResult").html(_str);
            }
        });
    },

    //初始化Flash文件上传控件
    initUploadifyFlash: function () {
        var pageContent = $("#loddingDiv");
        //初始化文件上传控件
        $("#file_excel").uploadify({
            "auto": true,
            "multi": false,
            "width": 90,
            "height": 25,
            "queueID": "file_picture_queueID",
            "swf": "/assets/plugins/uploadify/uploadify.swf",
            "uploader": "/Import/ImportThirdVCode",
            "buttonText": "上传文件",
            "fileTypeDesc": "Excel Files",
            "successTimeout": "2000",
            "onSelect": function (file) {
            },
            "onUploadStart": function () {
                App.blockUI(pageContent, false);
                //更新动态参数
                $("#file_excel").uploadify('settings', 'formData', {
                    'cvrid': CVL.ImportID,
                    'ruleNo': CVL.RuleNo,
                    'mallID': Tools.GetParam('mallID')
                });
            },
            "onUploadProgress": function () {
                App.blockUI(pageContent, false);
            },
            "onUploadSuccess": function (file, data, response) {
                App.unblockUI(pageContent);
                $("#file_excel").hide();
                $("#cardvoucherlimitmsg").hide();
                $("a[name='a_temp']").hide();
                $("#file_picture_queueID").hide().html("");
                var data = $.parseJSON(data);
                $("#divThirdCode").show();
                $("#divExport").hide();

                //上传的Excel文件验证
                if (data.Code != 1) {
                    ShowError(data.Message);
                    return false;
                }

                if (data != null && data.data != null && data.data.length > 0)//有错误数据
                {
                    ErrList = data.data;
                    var _trStr = "";
                    data.data.forEach(function (s) {
                        _trStr += '<tr><td style="text-align:center;">' + s.VCode.Code + '</td><td style="text-align:center;">' + s.Message + '</td></tr>';
                    });
                    if (_trStr != "") {
                        $("#divExport").show();
                    }
                    $("#div_thirdCodeList").html(_trStr);
                    $("#div_thirdCodeListJUMP").hide();
                    $("#tab_thirdCodelist").show();
                    $("#downloadmodel").show();

                    var _str = "";
                    if (data.Code == 1) {

                        _str = "Excel数据共" + data.ocount + "条，导入失败" + data.errCount + "条，导入成功" + data.suCount + "条";

                        $.ajax({
                            type: "Post",
                            data: { vclist: JSON.stringify(ErrList) },
                            url: "/CardVoucher/ErrListExport",
                            success: function (res) {
                                CVL.ImportUrl = res;
                            }
                        });
                    }
                    else {
                        _str = data.Message;
                    }
                }
                else {
                    _str = "Excel数据共" + data.ocount + "条，导入失败" + data.errCount + "条，导入成功" + data.suCount + "条";
                    $("#tab_thirdCodelist").hide();
                    var msg = "<a href='{0}'>详情</a>";
                    var herf = window.location.origin + "/CardVoucher/ThirdPartyVCodeList?mallID=" + Tools.GetParam("mallID") + "&groupID=1&cvrid=" + CVL.ImportID + "&ruleNo=" + CVL.RuleNo + "&state=3";
                    msg = msg.format(herf);
                    $("#div_thirdCodeListJUMP").html(msg);
                    $("#div_thirdCodeListJUMP").show();
                }
                $("#divThirdVCodeResult").html(_str);

                //CVL.PageSelect(CVL.PageIndex);
            },
            "formData": {
                'cvrid': CVL.ImportID,
                'ruleNo': CVL.RuleNo,
                'mallID': Tools.GetParam('mallID')
            },
        });
    },

    //券渠道导航
    platformNavigation: function () {
        $.ajax({
            type: "Get",
            url: "/CVRuleTemp/SelCVRule/PlatformNavigation?platformType=1&mallID=" + Menu.mallID,
            success: function (res) {
                $("#div_platformNavigation").html(res);

            },
            error: function (res) {
                alert('加载数据失败!');
            }
        });
    },
    //地址栏带查询条件处理
    urlSearchInit: function () {
        //券模板编号
        var ruleNo = Tools.GetParam("ruleNo");
        if (ruleNo != null) {
            $("#s2id_txt_RuleNo").find(".select2-chosen").text(ruleNo);
            $("#txt_RuleNo").val(ruleNo);

            //时间紧急，来不及写一个完整逻辑，此处逻辑后续如果需要再调整
            //逻辑问题：$("a[name='a_BlevelType'][data-bleveltype='3']").click();会额外触发一次CVL.PageSelect(1)，导致查询到的数据会跳
            /*var ruleNoLevelType = autoComplete.getLevelTypeByRuleNo(ruleNo);

            if (ruleNoLevelType == 1) {
                //默认进来就是商场券，无需再切换
                //$("a[name='a_BlevelType'][data-bleveltype='2']").click();
                $("#s2id_txt_RuleNo").find(".select2-chosen").text(ruleNo);
                $("#txt_RuleNo").val(ruleNo);
            }
            else if (ruleNoLevelType == 2) {
                $("a[name='a_BlevelType'][data-bleveltype='3']").click();
                $("#s2id_txt_GroupRuleNo").find(".select2-chosen").text(ruleNo);
                $("#txt_GroupRuleNo").val(ruleNo);
            }
            else if (ruleNoLevelType == 3) {
                $("a[name='a_BlevelType'][data-bleveltype='7']").click();
                $("#s2id_txt_ShopRuleNo").find(".select2-chosen").text(ruleNo);
                $("#txt_ShopRuleNo").val(ruleNo);
            }*/
        }
    },

    //分页
    PageSelect: function (pageIndex) {
        var postData = {};
        postData.mallID = Tools.GetParam("mallID");
        postData.cvr = {};
        postData.cvr.RuleNo = $("#txt_RuleNo").val().trim();
        postData.cvr.GroupRuleNo = $("#txt_GroupRuleNo").val().trim();
        postData.cvr.Name = $("#txt_Name").val().trim();
        postData.cvr.Type = $("#sel_Type").val();
        postData.cvr.State = $("#ddl_Status").val();
        postData.cvr.WXCheckState = $("#ddl_WXCheckState").val();
        postData.cvr.Verification = $("#ddl_Verification").val();
        postData.cvr.ID = CVL.selectRuleID;
        postData.cvr.GroupRuleID = CVL.selectGroupRuleID;
        postData.cvr.ShopRuleID = CVL.selectShopRuleID;

        postData.cvr.ShopID = CVL.selectShopID;

        postData.cvr.ActiveStatus = $("#ddl_ActiveStatus").val();

        if ($("#ddl_IsPwdForVerify").val() != "") {
            postData.cvr.IsPwdForVerify = $("#ddl_IsPwdForVerify").val();
            postData.isPWDVer = true;
        }

        if ($("#ddl_IsThirdVCode").val() != "") {
            postData.cvr.IsThirdVCode = $("#ddl_IsThirdVCode").val();
            postData.isThirdVCode = true;
        }

        postData.blevelType = $("#bleveltype").val();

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
            url: "/CardVoucher/CardVoucherPage",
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

        var bleveltype = Number($("#bleveltype").val());
        switch (bleveltype) {
            case 2: //商场券
                CVL.LoadData_Mall(pageData);
                break;
            case 3: //集团分配至商场券
                CVL.LoadData_GroupToMall(pageData);
                break;
            case 7: //商户券
                CVL.LoadData_Shop(pageData);
                break;
        }

        //加载分页
        $("#div_Page").html(pageData.page);
        //设置减免金额/抵扣额度
        CVL.setReduceShow();
    },
    //加载数据（商场券）
    LoadData_Mall: function (pageData) {
        $("#thead_Title").html($("#CVLTableTitleTemplate").text());

        $(pageData.data).each(function (index, item) {
            var html = $($("#CVLTemplate").text()).clone();
            html.removeClass("Hide");

            html.find('td:eq(0)').attr("data-ruleid", item.ID).attr("data-cvtypeid", item.Type);
            html.find('td:eq(0)').html(item.ID);
            html.find('td:eq(1)').html(item.RuleNo);
            html.find('td:eq(2)').html(item.TypeDesc);
            html.find('td:eq(3)').text(item.Name);
            //设置减免金额/抵扣额度
            CVL.setReduceDesc(html, item, 4);

            //设置抵扣条件
            var deductible = CVL.getDeductibleDesc(item.Type, item.Deductible);

            html.find('td:eq(5)').text(deductible);

            html.find('td:eq(6)').text(CVL.getMoneyDesc(item.SingleCosts));
            html.find('td:eq(7)').text(CVL.getMoneyDesc(item.Subsidy));

            html.find('td:eq(8)').text(item.IndateDesc);
            html.find('td:eq(9)').text((item.IsThirdVCode ? "是" : "否"));

            html.find('td:eq(10)').text(item.StoreCount);
            if (CVL.PermissionEdit == 'True') {
                var td8 = "{0}&nbsp;<i class='icon-edit mouseHand' onclick='CVL.ShowUpdateStoreCountDiv({1},{2},\"{3}\",{4},{5},{6})'></i>";
                td8 = td8.format(item.StoreOverCount, item.ID, item.IsThirdVCode, item.RuleNo, item.StoreCount, item.StoreOverCount, 'this');
                html.find('td:eq(11)').html(td8);
            }
            else {
                html.find('td:eq(11)').html(item.StoreOverCount);
            }

            var updateusername = CVL.getUpdateUserName(item.UpdateName, item.CreateName);
            var verificationstrmsg = CVL.getVerificationstrMsg(item.Verification);

            html.find('td:eq(12)').text(verificationstrmsg);
            html.find('td:eq(13)').text(item.IsDonation ? "允许转赠" : "不可转赠");
            html.find('td:eq(14)').text(item.IsGetCode ? "是" : "否");
            html.find('td:eq(15)').text(item.CodePutInCount);
            html.find('td:eq(16)').text(item.IsPwdForVerify ? "开启" : "关闭");
            html.find('td:eq(17)').text((moment(item.CreateTime).format("YYYY-MM-DD HH:mm:ss")));
            html.find('td:eq(18)').text((moment(item.UpdateTime).format("YYYY-MM-DD HH:mm:ss")) + "," + updateusername);


            html.find('td:eq(19) a:eq(0)').click(function () {
                window.open("CardVoucherEdit?cvrid=" + item.ID + "&mallid=" + Tools.GetParam("mallid") + "&groupID=" + Tools.GetParam("groupID") + "&cvTypeID=" + item.Type);
            });

            if (item.IsThirdVCode) {
                //导入第三方VCode
                html.find('td:eq(19) a:eq(1)').click(function () {
                    CVL.ShowImportVCode(item.ID, item.RuleNo);
                });
            } else {
                html.find('td:eq(19) a:eq(1)').addClass("hide");
            }

            //复制
            html.find('td:eq(19) a:eq(2)').click(function () {
                CVL.copy(item.ID, item.Name);
            });

            //券码导出
            html.find('td:eq(19) a:eq(3)').click(function () {
                CVL.codeExport(item.RuleNo);
            });

            //删除
            html.find('td:eq(19) a:eq(4)').click(function () {
                CVL.Delete(item.ID);
            });

            if (item.Type == 7) {
                html.find('td:eq(19) a:eq(3)').hide();
            }

            if (!item.IsPutIn) {
                html.find('td:eq(19) a:eq(4)').show();
                html.find('td:eq(19) a:eq(5)').hide();
            }

            //商户核销才显示导出适用商户按钮
            if (item.Verification == 3) {
                html.find('td:eq(19) a:eq(6)').show();
                html.find('td:eq(19) a:eq(6)').click(function () {
                    CVL.joinShopExport(item.ID);
                });
            }

            $("#tbody_Data").append(html);
            $("#divList").scroll();
        });
    },
    //加载数据（集团分配至商场券）
    LoadData_GroupToMall: function (pageData) {
        $("#thead_Title").html($("#CVLTableTitleTemplate_GroupToMall").text());

        $(pageData.data).each(function (index, item) {

            var html = $($("#CVLTemplate_GroupToMall").text()).clone();
            html.removeClass("Hide");

            html.find('td:eq(0)').attr("data-ruleid", item.ID).attr("data-cvtypeid", item.Type).attr("data-mgroupid", item.GroupID);
            html.find('td:eq(0)').html(item.ID);
            html.find('td:eq(1)').html(item.GroupRuleNo);
            html.find('td:eq(2)').html(item.RuleNo);
            html.find('td:eq(3)').html(item.TypeDesc);
            html.find('td:eq(4)').text(item.Name);
            //设置减免金额/抵扣额度
            CVL.setReduceDesc(html, item, 5);

            //设置抵扣条件
            var deductible = CVL.getDeductibleDesc(item.Type, item.Deductible);

            html.find('td:eq(6)').text(deductible);

            html.find('td:eq(7)').text(CVL.getMoneyDesc(item.SingleCosts));
            html.find('td:eq(8)').text(CVL.getMoneyDesc(item.Subsidy));

            html.find('td:eq(9)').text(item.IndateDesc);

            html.find('td:eq(10)').text(item.StoreCount);
            html.find('td:eq(11)').html(item.StoreOverCount);
            //适用商场
            html.find('td:eq(12)').click(function () {
                CVL.showJoinMall(item.JoinMallList, item.GroupID);
            });

            var updateusername = CVL.getUpdateUserName(item.UpdateName, item.CreateName);
            var verificationstrmsg = CVL.getVerificationstrMsg(item.Verification);

            html.find('td:eq(13)').text(verificationstrmsg);

            //核销商户
            if (item.Verification == 3) {
                html.find('td:eq(14) a span').text(item.JoinShopList.length);
                html.find('td:eq(14)').click(function () {
                    CVL.showJoinShop(item.JoinMallList, item.JoinShopList);
                });
            }
            else {
                html.find('td:eq(14) a').hide();
            }

            html.find('td:eq(15)').text((moment(item.CreateTime).format("YYYY-MM-DD HH:mm:ss")));
            html.find('td:eq(16)').text((moment(item.UpdateTime).format("YYYY-MM-DD HH:mm:ss")) + "," + updateusername);

            if (!item.IsPutIn) {
                html.find('td:eq(17) a:eq(1)').hide();
            }

            //商户核销才显示导出适用商户按钮
            if (item.Verification == 3) {
                html.find('td:eq(17) a:eq(2)').show();
                html.find('td:eq(17) a:eq(2)').click(function () {
                    CVL.joinShopExport(item.ID);
                });
            }

            $("#tbody_Data").append(html);
            $("#divList").scroll();
        });
    },
    //加载数据（商户券）
    LoadData_Shop: function (pageData) {
        $("#thead_Title").html($("#CVLTableTitleTemplate_Shop").text());

        $(pageData.data).each(function (index, item) {

            var html = $($("#CVLTemplate_Shop").text()).clone();
            html.removeClass("Hide");

            html.find('td:eq(0)').attr("data-ruleid", item.ID).attr("data-cvtypeid", item.Type).attr("data-shopid", item.ShopID);
            html.find('td:eq(0)').html(item.ID);

            if (item.CreateLevelType == 1) { //商户自建券模板
                html.find('td:eq(1)').html(item.RuleNo);
            }
            else { //商户赠送至商场的券模板
                html.find('td:eq(1)').html(item.ShopRuleNo);
                html.find('td:eq(2)').html(item.RuleNo);
            }
            if (item.JoinShopList && item.JoinShopList.length > 0) {
                html.find('td:eq(3)').html(item.JoinShopList[0].Name);
            }
            html.find('td:eq(4)').html(item.TypeDesc);
            html.find('td:eq(5)').text(item.Name);
            //设置减免金额/抵扣额度
            CVL.setReduceDesc(html, item, 6);

            //设置抵扣条件
            var deductible = CVL.getDeductibleDesc(item.Type, item.Deductible);

            html.find('td:eq(7)').text(deductible);

            html.find('td:eq(8)').text(CVL.getMoneyDesc(item.SingleCosts));
            html.find('td:eq(9)').text(CVL.getMoneyDesc(item.Subsidy));

            html.find('td:eq(10)').text(item.IndateDesc);

            html.find('td:eq(11)').text(item.StoreCount);
            html.find('td:eq(12)').html(item.StoreOverCount);

            html.find('td:eq(13)').html(item.AreBestowal ? "赠与券" : "");

            var updateusername = CVL.getUpdateUserName(item.UpdateName, item.CreateName);
            html.find('td:eq(14)').text((moment(item.CreateTime).format("YYYY-MM-DD HH:mm:ss")));
            html.find('td:eq(15)').text((moment(item.UpdateTime).format("YYYY-MM-DD HH:mm:ss")) + "," + updateusername);

            html.find('td:eq(16)').text(item.ActiveStatusDesc);
            html.find('td:eq(16)').addClass(ruleAudit.getActiveDescClass(item.ActiveStatus));

            html.find('td:eq(17) a:eq(0)').text(ruleAudit.getActiveBtnHtml(item.ActiveStatus));

            //券状态操作按钮（驳回状态不展示任何激活操作）
            if (item.ActiveStatus == 4) {
                html.find('td:eq(17) a:eq(0)').hide();
            }
            else {
                html.find('td:eq(17) a:eq(0)').click(function () {
                    ruleAudit.getRuleAuditInfo(item.ID, item.ShopID, item.ActiveStatus);
                });
            }

            //如果没有审核权限，则不显示审核相关按钮
            if (!CVL.cv_Config_ShopRuleAudit) {
                html.find('td:eq(17) a:eq(0)').hide();
            }

            if (!item.IsPutIn || item.CreateLevelType == 1) {
                html.find('td:eq(17) a:eq(2)').hide();
            }

            $("#tbody_Data").append(html);
            $("#divList").scroll();
        });
    },
    //适用商户导出excel
    joinShopExport: function (ruleID) {
        if (CVL.loading) {
            ShowError("数据加载中， 请勿重复操作");
            return;
        }
        CVL.loading = true;

        var postData = {
            MallID: Tools.GetParam("mallID"),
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
    //查询条件动态展示
    searchShow: function () {
        var bleveltype = Number($("#bleveltype").val());
        switch (bleveltype) {
            case 2: //商场券
                $("#div_GroupRuleNo").hide();
                $("#div_ShopRuleNo").hide();
                $("#div_ShopName").hide();
                $("#div_IsThirdVCode").show();
                $("#div_Verification").show();
                $("#div_IsPwdForVerify").show();
                $("#btn_addRule").show();
                $("#btn_batchImport").show();
                $("#div_ActiveStatus").hide();
                $("#btn_ConfigAudit").hide();
                $("#btn_LiteappSetting").show();
                break;
            case 3: //集团分配至商场券
                $("#div_GroupRuleNo").show();
                $("#div_Verification").show();
                $("#div_ShopRuleNo").hide();
                $("#div_IsThirdVCode").hide();
                $("#div_IsPwdForVerify").hide();
                $("#div_ShopName").hide();
                $("#btn_addRule").hide();
                $("#btn_batchImport").hide();
                $("#div_ActiveStatus").hide();
                $("#btn_ConfigAudit").hide();
                $("#btn_LiteappSetting").hide();
                break;
            case 7: //商户券
                $("#div_ShopRuleNo").show();
                $("#div_ShopName").show();
                $("#div_GroupRuleNo").hide();
                $("#div_IsThirdVCode").hide();
                $("#div_Verification").hide();
                $("#btn_addRule").hide();
                $("#btn_batchImport").hide();
                $("#div_ActiveStatus").show();
                $("#btn_ConfigAudit").show();
                $("#btn_LiteappSetting").hide();
                break;
        }
    },
    //获取抵扣金额描述
    getDeductibleDesc: function (type, deductible) {
        var deductibleDesc = "--";
        var typeInt = Number(type);
        if (typeInt == 1 || typeInt == 2) {
            if (Number(deductible) > 0) {
                deductibleDesc = "满" + deductible + "元";
            }
        }
        return deductibleDesc;
    },
    //获取金额展示描述
    getMoneyDesc: function (money) {
        var moneyDesc = "--";
        if (Number(money) > 0) {
            moneyDesc = money + "元";
        }
        return moneyDesc;
    },
    //获取核销方名称
    getVerificationstrMsg: function (verification) {
        var verificationstrmsg = "";
        if (verification == 2) {
            verificationstrmsg = "商场";
        }
        if (verification == 3) {
            verificationstrmsg = "商户";
        }

        return verificationstrmsg
    },
    //获取修改人名称
    getUpdateUserName: function (updateName, createName) {
        var updateusername = "";
        if (updateName) {
            updateusername = updateName;
        }
        else {
            updateusername = createName;
        }
        return updateusername
    },
    //设置减免金额/抵扣额度 展示值
    setReduceDesc: function (html, item, tdIndex) {
        switch (Number(item.Type)) {
            case 1:
                html.find('td:eq(' + tdIndex + ')').text(item.ReduceMoney + "元");
                break;
            case 2:
                html.find('td:eq(' + tdIndex + ')').text(item.DiscountAmount + "折");
                break;
            case 3:
            case 7:
                var str = "";
                if (item.ExchangeInfo != null) {
                    if (item.ExchangeInfo.length > 15) {
                        str = item.ExchangeInfo.substring(0, 15) + "...";
                        html.find('td:eq(' + tdIndex + ')').text(str).attr("Title", item.ExchangeInfo);
                    } else {
                        html.find('td:eq(' + tdIndex + ')').text(item.ExchangeInfo);
                    }
                }
                break;
            case 4:
                var str = "";
                if (item.YouHuiInfo.length >= 15) {
                    str = item.YouHuiInfo.substring(0, 15) + "...";
                    html.find('td:eq(' + tdIndex + ')').text(str).attr("Title", item.YouHuiInfo);
                } else {
                    html.find('td:eq(' + tdIndex + ')').text(item.YouHuiInfo);
                }
                break;
            case 5:
                html.find('td:eq(' + tdIndex + ')').text("抵消" + (item.InsteadMoney > 0 ? item.InsteadMoney + "元" : item.InsteadTime + "分钟"));
                break;
            default:
                html.find('td:eq(' + tdIndex + ')').text(item.ReduceMoney);
                break;
        }
    },
    //设置减免金额/抵扣额度 显示/隐藏
    setReduceShow: function () {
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
                $(".th_changeOne").text("折扣额度");
                $(".th_reduceMoney").hide();
                break;
        }
    },
    //导入VCode
    ShowImportVCode: function (id, ruleNo) {
        $("#file_excel").show();
        $("#cardvoucherlimitmsg").show();
        $("#file_picture_queueID").show();
        //清理
        $("#divThirdCode").hide();
        $("#tab_thirdCodelist").hide();
        $("#divThirdVCodeResult").html("");
        $("#div_thirdCodeList").html("");

        CVL.ImportID = id;
        CVL.RuleNo = ruleNo;
        $("#div_Import").modal('show');
    },
    //批量添加券弹框
    showBatchImport: function () {
        $("#file_batchImport").show();
        $("#file_batchImport_queueID").show().html("");
        $("#div_batchImportResult").html("");
        $("#div_BatchImport").modal('show');
    },
    //批量导入事件初始化（使用 uploadifive 上传方式）
    initBatchImportEvents: function () {
        $("#btn_downloadBatchTemplate").off("click").on("click", function () {
            window.location.href = window.location.origin + "/template/%E5%88%B8%E6%A8%A1%E6%9D%BF%E5%AF%BC%E5%85%A5%E6%A8%A1%E6%9D%BF.xlsx";
        });

        var pageContent = $("#batchImportLoddingDiv");
        $("#file_batchImport").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "上传文件",
            'width': 90,
            'height': 29,
            'queueID': "file_batchImport_queueID",
            'removeCompleted': true,
            'uploadScript': "/CardVoucher/BatchImportCVRule",
            'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
            'onUpload': function () {
                $('#file_batchImport').data('uploadifive').settings.formData = {
                    'mallID': Tools.GetParam('mallID')
                };
            },
            'onProgress': function () {
                App.blockUI(pageContent, false);
            },
            'onError': function () {
                if (arguments[0] == "FORBIDDEN_FILE_TYPE") {
                    alert("上传的文件格式有误");
                }
            },
            'onUploadComplete': function (file, data) {
                App.unblockUI(pageContent);
                $("#file_batchImport").hide();
                $("#file_batchImport_queueID").hide().html("");
                var res = $.parseJSON(data);
                if (res.Code == 1) {
                    $("#div_batchImportResult").html("<span style='color:green;'>导入成功：" + res.Message + "</span>");
                    CVL.PageSelect(CVL.PageIndex);
                } else {
                    $("#div_batchImportResult").html("<span style='color:red;'>导入失败：" + res.Message + "</span>");
                }
            }
        });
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
            postData.mallID = Tools.GetParam("mallID");
            $.ajax({
                type: "Post",
                data: postData,
                url: "/CardVoucher/CardVoucherDelete",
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
            postData.mallID = Tools.GetParam("mallID");
            $.ajax({
                type: "Post",
                data: postData,
                url: "/CardVoucher/CardVoucherCopy",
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
    //券码导出
    codeExport: function (ruleNo) {
        var couponCodeExportUrl = $("#couponCodeExportUrl").val();
        couponCodeExportUrl = couponCodeExportUrl + ruleNo;

        window.open(couponCodeExportUrl);
    },
    //设置小程序券码打开环境
    showLiteappSetting: function () {
        openLiteAppSet(Tools.GetParam("mallID"));
    },
    //保存小程序券码环境设置
    saveCommonCodeSet: function () {
        saveCodeSet(function (result) {
            if (result) {
                ShowErrMess("保存成功", true);
                $('#divSetLiteApp').modal('hide');
            }
            else {
                ShowErrMess("保存失败", true);
            }
        });
    },
    //导出错误数据
    ErrExport: function () {
        if (CVL.ImportUrl == "") {
            alert("导出失败，请重新操作!")
        }
        else {
            window.location.href = CVL.ImportUrl;
            $("#div_Import").modal('hide');
        }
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
        //判断是否为第三方券

        if (isThirdVCode) {
            $('#txt_LessenStoreCount').attr('placeholder', '大于0的整数');
            $("#div_usc2").show();
            $("#div_usc1").hide();
            $("#btn_export").click(function () {
                CVL.ShowImportVCode(id, ruleNo);
            });
            $("#btn_DSC").unbind().click(function () {
                CVL.LessenStoreCount(id);
            });
        } else {
            $("#div_usc1").show();
            $("#div_usc2").hide();
            $("#btn_USC").unbind().click(function () {
                CVL.UpdateStoreCount(id);
            });
        }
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
        postData.mallID = Tools.GetParam("mallID");
        if ($("#inlineRadio3").is(":checked")) {
            postData.storeCount = $("#txt_UpdateStoreCount").val().trim();
        }
        else {
            postData.storeCount = '-' + $("#txt_UpdateStoreCount").val().trim();
        }

        $.ajax({
            type: "Post",
            data: postData,
            url: "/CardVoucher/OperatingCouponRuleStoreCount",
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
    //减少库存
    LessenStoreCount: function (id) {
        if ($("#txt_LessenStoreCount").val().getBytesLength() == 0) {
            ShowErrMess('请输入需要减少库存数量', true);
            return true;
        }
        if (!Tools.isPositiveNum($("#txt_LessenStoreCount").val())) {
            ShowErrMess('减少库存的数量必须为正整数', true);
            return true;
        }
        if ($("#inlineRadio2").is(":checked")) {
            if (Number($("#txt_LessenStoreCount").val()) > Number($("#td_StoreOverGount").html())) {
                ShowErrMess('可用库存不足', true);
                return true;
            }
        }

        if (Number($("#txt_LessenStoreCount").val()) < 1) {
            ShowErrMess('减少库存的数量不能小于1', true);
            return true;
        }
        $("#btn_DSC").attr("disabled", true).text("数据提交中...");
        var postData = {};
        postData.id = id;
        postData.mallID = Tools.GetParam("mallID");
        postData.count = $("#txt_LessenStoreCount").val().trim();
        $.ajax({
            type: "Post",
            data: postData,
            url: "/CardVoucher/LessenStoreCount",
            success: function (res) {
                if (res.Code == 1) {
                    CVL.PageSelect(CVL.PageIndex);
                    $("#div_UpdateStoreCount").modal('hide');
                }
                //ShowError(res.Message);
                var msg = "<h4>成功减少【{0}】库存，减少失败【{1}】库存。</h4><a href='{2}'>详情</a>";
                var href = window.location.origin + "/CardVoucher/ThirdPartyVCodeList?mallID=" + Tools.GetParam("mallID") + "&groupID=1&cvrid=" + id + "&state=1";
                msg = msg.format(res.Data, (Number($("#txt_LessenStoreCount").val()) - Number(res.Data)), href);
                //$("#div_Result").html(msg);
                ShowErrMess(msg, true);
                $("#btn_DSC").removeAttr("disabled", true).text("确定");
            },
            error: function (a, b, c) {
                ShowErrMess("减少失败", true);
                $("#btn_DSC").removeAttr("disabled", true).text("确定");
            }
        });
    },

    //为当前页面初始化自动补全事件
    initAutoCompleteForPage: function () {
        //初始化集团券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_GroupRuleNo"),
            url: "/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: $("#groupID").val(),
                    blevelType: 1
                };
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_GroupRuleNo").val(repo.ruleno);
                CVL.selectGroupRuleID = repo.id;
                if (repo.id != "-1") {
                    $("#txt_Name").val(repo.name);
                } else {
                    $("#txt_Name").val("");
                }
                return repo.ruleno;
            }
        });

        //初始化商户券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_ShopRuleNo"),
            url: "/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID'),
                    blevelType: 7
                };
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_ShopRuleNo").val(repo.ruleno);
                CVL.selectRuleID = repo.id;
                if (repo.id != "-1") {
                    $("#txt_Name").val(repo.name);
                } else {
                    $("#txt_Name").val("");
                }
                return repo.ruleno;
            }
        });

        //初始化商场券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_RuleNo"),
            url: "/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                var blevelType = Number($("#bleveltype").val());
                if (blevelType == 7) { blevelType = 8; }
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID'),
                    blevelType: Number($("#bleveltype").val())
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

        //初始化适应商户
        autoComplete.initAutoComplete({
            input: $("#txt_ShopName"),
            url: "/Service/AutoCompleteShop",
            data: function (params) {
                return {
                    name: params,
                    mallID: Tools.GetParam('mallID'),
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name;
                return markup;
            },
            formatSelection: function (repo) {
                CVL.selectShopID = repo.id;
                $("#s2id_txt_ShopName").find(".select2-chosen").text(repo.name);
            }
        });
    },
    //点击券投放渠道按钮，跳转券投放渠道
    turnToCouponPutIn: function (_that) {
        var ruleid = $(_that).parent().siblings().eq(0).data("ruleid");
        window.open(Menu.siteUrl + "CardVoucher/CardVoucherPutInChannel" + location.search + "&PlatformType=1&ruleid=" + ruleid);
    },
    //点击查看，跳转集团券模板查看页面
    trunToGroupRuleInfo: function (_that) {
        var ruleid = $(_that).parent().siblings().eq(0).data("ruleid");
        var cvtypeid = $(_that).parent().siblings().eq(0).data("cvtypeid");
        var mgroupid = $(_that).parent().siblings().eq(0).data("mgroupid");
        window.open(Menu.siteUrl + "GroupRule/CardVoucherView?mgroupID=" + mgroupid + "&cvrid=" + ruleid + "&cvTypeID=" + cvtypeid);
    },
    //点击查看，跳转商户券模板查看页面
    trunToShopRuleInfo: function (_that) {
        var ruleid = $(_that).parent().siblings().eq(0).data("ruleid");
        var cvtypeid = $(_that).parent().siblings().eq(0).data("cvtypeid");
        var shopid = $(_that).parent().siblings().eq(0).data("shopid");
        window.open(Menu.siteUrl + "ShopRule/CardVoucherView?mallID=" + Tools.GetParam("mallID") + "&shopID=" + shopid + "&cvrid=" + ruleid + "&cvTypeID=" + cvtypeid + "&groupID=1");
    },

    //tab切换
    changePlatformType: function (e) {
        var platformType = $(e).parent().val();
        switch (platformType) {
            case 3: //微信券
                window.location.href = $("#wxCouponRuleListUrl").val();
                break;
            case 5: //武商券
                window.location.href = $("#wushangRuleListUrl").val();
                break;
            case 6: //云闪付券
                window.location.href = $("#yunshanfuRuleListUrl").val();
                break;
            case 7: //昂捷券
                window.location.href = $("#enjoyitRuleListUrl").val();
            case 8: //科传券
                window.location.href = $("#kechuanRuleListUrl").val();
                break;
        }
    },

    //商场层的 商场券/集团券/商户券 切换
    changeBlevelType: function () {
        var bleveltype = $(this).data("bleveltype");
        $("#bleveltype").val(bleveltype);

        //按钮选中样式变化
        $(this).parent().children("a").removeClass("green");
        $(this).addClass("green");

        //清空券模板自动补全的查询条件
        CVL.selectRuleID = 0;
        CVL.selectGroupRuleID = 0;
        CVL.selectShopRuleID = 0;
        $("#txt_GroupRuleNo").val("");
        $("#txt_RuleNo").val("");
        $("#txt_Name").val("");
        $("#s2id_txt_Name").find(".select2-chosen").text("");
        $("#s2id_txt_RuleNo").find(".select2-chosen").text("");
        $("#s2id_txt_GroupRuleNo").find(".select2-chosen").text("");
        $("#ddl_IsThirdVCode").val("");
        $("#ddl_IsPwdForVerify").val("");

        CVL.searchShow();

        //重新加载列表数据
        CVL.PageSelect(1);
    },
    //显示适用商场弹窗
    showJoinMall: function (joinMallList, mgroupID) {
        seller_mallIdList = [];
        for (var i = 0; i < joinMallList.length; i++) {
            seller_mallIdList.push(joinMallList[i].ID);
        }
        CVL.initJoinMallSel(mgroupID);
    },
    //显示适用商户
    showJoinShop: function (joinMallList, joinShopList) {
        seller_mallShopList = shopShow.getChoseResult(joinMallList, joinShopList);
        CVL.initSelShopList();
    },
    //初始化商场选择控件
    initJoinMallSel: function (mgroupID) {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Module/MallShow?mgroupID=" + mgroupID,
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

    //初始化操作按钮滚动事件
    InitScroll: function () {
        $("#divList").scroll(function () {//给table外面的div滚动事件绑定一个函数
            var right = $("#divList table").width() - $("#divList").width() - $("#divList").scrollLeft();//获取滚动的距离
            var trs = $("#divList table tr");//获取表格的所有tr
            trs.each(function (i) {//对每一个tr（每一行）进行处理
                CVL.initScrollCss("td", this, right);
                CVL.initScrollCss("th", this, right);
                //$(this).children("td[name='scrollFixed']").css({ "position": "relative", "top": "0px", "right": right, "background-color": "white" });
            });
        });
    },
    initScrollCss: function (lineName, e, right) {
        $(e).children(lineName + "[name='scrollFixed']").css({ "position": "relative", "top": "0px", "right": right, "background-color": "white" });
    },

    //初始化日期选择器
    initDate: function () {
        //创建时间默认显示为最近1年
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