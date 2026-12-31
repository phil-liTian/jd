var Edit = function () {

    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }
    //判断是否时间格式
    var testTime = function (value) {
        var regTime = /^([0-2][0-9]):([0-5][0-9]):([0-5][0-9])$/;
        return regTime.test(value);
    }

    var fileUpload = function () {
        if (App.getBrowserVersion() < 10) {
            if (App.hasFlashPlayer()) {
                initUploadifyFlash();
            } else {
                //alert("检测到浏览器未安装或已禁用Flash插件，请安装或启用后重新访问该页面。");//不弹框，支持其他的方式传入数据
            }
        } else {
            InitUploadifyH5();
        }
    }

    //h5控件初始化
    function InitUploadifyH5() {
        $("#file_excel").uploadifive({
            'auto': true,
            'multi': false,
            'buttonText': "批量上传",
            'fileType': ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/vnd.ms-excel"],// "*.xlsx;*.xls;*.csv;",
            "width": 90,
            "height": 25,
            //'queueID': "file_excel_queueID",
            'removeCompleted': true,
            'fileObjName': 'file',
            'uploadScript': "/api/mp/PQRTCodeV2/excelImport",
            'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
            'onSelect': function (event, queueID, fileObj) {
            },
            'onUpload': function () {
                $('#file_excel').data('uploadifive').settings.formData = {
                    'mallId': Tools.GetParam('mallID'),
                    'dpType': $("#selDPType").val()
                };
            },
            'onProgress': function () { },
            'onError': function () {
                if (arguments[0] == "FORBIDDEN_FILE_TYPE") {
                    alert("上传的文件格式有误");
                }
            },
            'onUploadComplete': function (file, data) {
                var data = $.parseJSON(data);
                //V2响应：data.m=1表示API层成功，data.d为ExcelImportV2Response（success/message/data/errors）
                if (data.m !== 1) {
                    //API层失败，错误消息在data.e
                    $("#BatchInportModal").modal('hide');
                    $("#divMsg2").html(data.e || "导入失败");
                    $("#divTipsForm2").modal('show');
                } else if (!data.d || !data.d.success) {
                    //业务层失败，错误消息在data.d.message，errors为逐行明细
                    var errMsg = (data.d && data.d.message) || "导入失败";
                    if (data.d && data.d.errors && data.d.errors.length > 0) {
                        errMsg += "<br>" + data.d.errors.join("<br>");
                    }
                    $("#BatchInportModal").modal('hide');
                    $("#divMsg2").html(errMsg);
                    $("#divTipsForm2").modal('show');
                } else {
                    var importList = data.d.data || [];
                    if (importList.length > 0) {
                        var str = '';
                        importList.forEach(function (item) {
                            var _sid = ""; var _tname = "";
                            if (item.shopId != null) {
                                _sid = item.shopId;
                            }
                            if (item.deliveryName != null) {
                                _tname = item.deliveryName;
                            }
                            if ($("#selDPType").val() == "1") {
                                str += '<tr><td style="text-align:center;width:100px;" data-name="txt_ShopID"><input type="text" value="' + _sid + '" /></td><td style="text-align:center;width:180px;" data-name="txt_TicketName"><input type="text"  value="' + _tname + '"/></td><td style="text-align:center;width:180px;"  data-name="txt_TicketCount"><input type="text" onkeyup="PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value"  value="' + item.deliveryCount + '" maxlength="9"/></td><td style="text-align:center;width:80px;"><a href="javascript:void(0)" onclick="Edit.delField(this)">删除</a></td></tr>';
                            } else {
                                str += '<tr><td style="text-align:center;width:100px;" data-name="txt_ShopID"><input type="text" value="" /></td><td style="text-align:center;width:180px;" data-name="txt_TicketName"><input type="text"  value="' + _tname + '"/></td><td style="text-align:center;width:180px;"  data-name="txt_TicketCount"><input type="text" onkeyup="PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value"  value="' + item.deliveryCount + '" maxlength="9"/></td><td style="text-align:center;width:80px;"><a href="javascript:void(0)" onclick="Edit.delField(this)">删除</a></td></tr>';
                            }
                        });

                        $("#tblist").prepend(str);
                        $("#BatchInportModal").modal('hide');

                        $("#divTabDPoint").show();
                    }
                }
            }
        });
    }

    //flash上传控件初始化
    function initUploadifyFlash() {
        $("#file_excel").uploadify({
            "auto": true,
            "multi": false,
            "width": 90,
            "height": 25,
            //"queueID": "file_picture_queueID",
            "swf": "/assets/plugins/uploadify/uploadify.swf",
            "uploader": "/api/mp/PQRTCodeV2/excelImport",
            "fileObjName": "file",
            "buttonText": "批量上传",
            "fileTypeDesc": "Image Files",
            "fileTypeExts": "*.xlsx;*.xls;",
            "removeCompleted": false,
            "onSelect": function (file) {
            },
            "onUploadStart": function () {
                //更新动态参数
                //$("#file_excel").uploadify('settings', 'formData', {
                //    'mallID': Tools.GetParam('mallID')
                //});
            },
            "onUploadProgress": function () {
                //console.log("文件上传中");
            },
            "onUploadSuccess": function (file, data, response) {
                var data = $.parseJSON(data);
                //V2响应：data.m=1表示API层成功，data.d为ExcelImportV2Response（success/message/data/errors）
                if (data.m !== 1) {
                    //API层失败，错误消息在data.e
                    $("#BatchInportModal").modal('hide');
                    $("#divMsg2").html(data.e || "导入失败");
                    $("#divTipsForm2").modal('show');
                } else if (!data.d || !data.d.success) {
                    //业务层失败，错误消息在data.d.message，errors为逐行明细
                    var errMsg = (data.d && data.d.message) || "导入失败";
                    if (data.d && data.d.errors && data.d.errors.length > 0) {
                        errMsg += "<br>" + data.d.errors.join("<br>");
                    }
                    $("#BatchInportModal").modal('hide');
                    $("#divMsg2").html(errMsg);
                    $("#divTipsForm2").modal('show');
                } else {
                    var importList = data.d.data || [];
                    if (importList.length > 0) {
                        var str = '';
                        importList.forEach(function (item) {
                            var _sid = ""; var _tname = "";
                            if (item.shopId != null) {
                                _sid = item.shopId;
                            }
                            if (item.deliveryName != null) {
                                _tname = item.deliveryName;
                            }
                            if ($("#selDPType").val() == "1") {
                                str += '<tr><td style="text-align:center;width:100px;" data-name="txt_ShopID"><input type="text" value="' + _sid + '" /></td><td style="text-align:center;width:180px;" data-name="txt_TicketName"><input type="text"  value="' + _tname + '"/></td><td style="text-align:center;width:180px;"  data-name="txt_TicketCount"><input type="text" onkeyup="PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value"  value="' + item.deliveryCount + '" maxlength="9"/></td><td style="text-align:center;width:80px;"><a href="javascript:void(0)" onclick="Edit.delField(this)">删除</a></td></tr>';
                            } else {
                                str += '<tr><td style="text-align:center;width:100px;" data-name="txt_ShopID"><input type="text" value="" /></td><td style="text-align:center;width:180px;" data-name="txt_TicketName"><input type="text"  value="' + _tname + '"/></td><td style="text-align:center;width:180px;"  data-name="txt_TicketCount"><input type="text" onkeyup="PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value"  value="' + item.deliveryCount + '" maxlength="9"/></td><td style="text-align:center;width:80px;"><a href="javascript:void(0)" onclick="Edit.delField(this)">删除</a></td></tr>';
                            }
                        });

                        $("#tblist").prepend(str);
                        $("#BatchInportModal").modal('hide');

                        $("#divTabDPoint").show();
                    }
                }
            },
            "formData": {
                'mallId': Tools.GetParam('mallID'),
                'dpType': $("#selDPType").val()
            },
        });
        return false;
    }




    //图片初始化
    var imageInit = function () {
        //初始化封面图片上传
        App.uploadifive("fileReplyImg", "上传", 56, 25, "fileReplyImg", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > 500 || ph > 500) {
                            $("#divMsg2").html("请上传宽、高不超过500px的图片,建议尺寸200PX*200PX");
                            $("#divTipsForm2").modal('show');
                            return false;
                        }
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 850, 1);
                        $("#imgReply").attr("src", src);
                        $("#ReplyImg").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    // App.showTips(resJSON.err);
                    App.showTips(resJSON.e || resJSON.d.msg);
                }
            }
        });

        // 小程序卡片图片
        App.uploadifive("fileReplyImg_Card", "上传", 56, 25, "fileReplyImg_Card", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > 500 || ph > 500) {
                            $("#divMsg2").html("请上传宽、高不超过500px的图片,建议尺寸200PX*200PX");
                            $("#divTipsForm2").modal('show');
                            return false;
                        }
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 850, 1);
                        $("#imgReply_Card").attr("src", src);
                        $("#ReplyImg_Card").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    App.showTips(resJSON.err);
                }
            }
        });
    }

    //跳转链接改变
    var jumpTypeChange = function () {
        $("#CardType").val(0);
        $("#JumpLink").val("");
        $("#ThirdPartyID").val(0);
        $("#ThirdPartyTypeID").val(0);
        $("#ThirdPartyUrl").val(0);
        $("#ThirdPartyName").val("");
        var jumpTypeValue = $("#JumpType").val();
        $("#tbodyTr").html('<tr><td colspan="9" style="text-align:center;">请选择券</td><td><input type="hidden" id="hidTr" value="11" /></td></tr>');
        $("#InterfacetbodyTr").html('');
        $("#btnSel").attr("disabled", false);

        switch (jumpTypeValue) {
            case "1": //抽奖
                $("#btnSelDiv").show();
                $("#showTipDiv").hide();
                $("#showLotteryTipDiv").show();
                $("#btnSel").html("选择抽奖");
                $("#divListOrDetail").hide();
                $("#categoryDiv").hide();
                $("#JumpLinkDiv").hide();
                break;
            case "2": //领券页面
                $("#btnSelDiv").show();
                $("#showTipDiv").show();
                $("#showLotteryTipDiv").hide();
                $("#btnSel").html("选择券");
                $("#divListOrDetail").hide();
                $("#categoryDiv").hide();
                $("#JumpLinkDiv").hide();
                break;
            case 3: //积分领取页面
                //暂时不做
                break;
            case "4": //活动
                $("#btnSelDiv").hide();
                $("#showTipDiv").hide();
                $("#showLotteryTipDiv").hide();
                $("#btnSel").html("");
                $("#divListOrDetail").show();
                $("#selListOrDetail").val(0);
                //$("#btnDetailSel").show();
                $("#categoryDiv").hide();
                $("#JumpLinkDiv").hide();
                break;
            case "5": //优惠
                $("#btnSelDiv").hide();
                $("#btnSel").html("");
                $("#showTipDiv").hide();
                $("#showLotteryTipDiv").hide();
                $("#divListOrDetail").show();
                $("#selListOrDetail").val(0);
                //$("#btnDetailSel").show();
                $("#categoryDiv").hide();
                $("#JumpLinkDiv").hide();
                break;
            case "6": //外部链接
                $("#btnSelDiv").hide();
                $("#showTipDiv").hide();
                $("#showLotteryTipDiv").hide();
                $("#divListOrDetail").hide();
                $("#categoryDiv").hide();
                $("#JumpLinkDiv").show();
                break;
            default: // 未选择跳转类型
                $("#btnSelDiv, #showTipDiv, #showLotteryTipDiv, #divListOrDetail, #categoryDiv, #JumpLinkDiv").hide();
                break;
        }

    }

    //添加一行记录
    var addOneField = function () {
        var str = '<tr><td style="text-align:center;width:100px;" data-name="txt_ShopID"><input type="text" /></td><td style="text-align:center;width:180px;" data-name="txt_TicketName"><input type="text" /></td><td style="text-align:center;width:180px;"  data-name="txt_TicketCount"><input type="text" onkeyup="PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value" maxlength="9" /></td><td style="text-align:center;width:80px;"><a href="javascript:void(0)" onclick="Edit.delField(this)">删除</a></td></tr>';
        $("#tblist").prepend(str);
    }


    //清空所有数据
    var delAllField = function () {
        if (confirm("确定清空全部数据吗")) {
            $("#tblist").html("");
            $("#divTabDPoint").hide();
        }
    }

    //删除当前行
    var delField = function (obj, isCoupon) {
        if (confirm("确定要删除改行记录吗")) {
            $(obj).parent().parent().remove();
            if (isCoupon == 1) {
                $("#btnSel").attr("disabled", false);
            }
        }
    }

    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    //一级菜单值变化时
    var thirdMenuChange = function () {
        var oneValue = $("#selOneID").val();
        if (oneValue == "0") {
            $("#selTwoID").html('<option value="0">--请选择--</option>');
        } else {
            callInterface(oneValue);
        }
    }

    //数据提交
    var formPost = function () {
        $("#btn_Save").attr("disabled", true)
        if (formTips()) {
            var form = $("#formInfo");
            App.blockUI(form, false);
            if (form.validate().form) {
                var formData = form.serializeObject();
                formData.EndTime = $("#EndTime_Date").val() + " " + $("#EndTime_HH").val();
                var jumpTypeValue = $("#JumpType").val();
                if (jumpTypeValue == "1") {//抽奖
                    formData.EPCount = $("#txt_lotteryDrawCount").val();
                } else if (jumpTypeValue == "2") {//领券                   
                    formData.EPCount = $("#txt_couponEpMax").val();
                }
                formData.JumpContent = {
                    Type: $("#selListOrDetail").val(),
                    OneID: $("#selOneID").val(),
                    TowID: $("#selTwoID").val()
                }

                //获取投放点数据
                var pointArr = [];
                var pointList = $("#tbPointList tbody tr");
                if (pointList.length > 0) {
                    for (var i = 0; i < pointList.length; i++) {
                        var DeliveryPoint = {};
                        if ($("#selDPType").val() == "1") {
                            DeliveryPoint.ThirdPartyID = $.trim(pointList.eq(i).find('[data-name="txt_ShopID"] input').val());
                        }
                        DeliveryPoint.ThirdPartyName = $.trim(pointList.eq(i).find('[data-name="txt_TicketName"] input').val());
                        DeliveryPoint.StoreCount = $.trim(pointList.eq(i).find('[data-name="txt_TicketCount"] input').val());
                        //DeliveryPoint.DownloadCount = $.trim(pointList.eq(i).find('[data-name="txt_TicketCount"] input').val());
                        DeliveryPoint.MallID = $("#hidMallID").val();
                        DeliveryPoint.DPType = $("#selDPType").val();

                        pointArr.push(DeliveryPoint);
                    }
                }

                //获取数据
                switch (formData.MessageType) {
                    case "1":// 图文
                        formData.JumpApplet = "";
                        formData.ThirdAppID = "";
                        break;
                    case "2":// 小程序卡片
                        formData.ReplyImg = $("#ReplyImg_Card").val();
                        formData.ReplyDesc = "";
                        formData.JumpApplet = $("#WeAppID").val();
                        formData.ThirdAppID = "";
                        //formData.JumpLink = "";
                        if (formData.JumpApplet == "-100") {
                            formData.ThirdAppID = $("#txtappId").val();
                            formData.JumpLink = $("#txtThirdUrl").val();
                        }
                        break;
                    case "3":// 小程序文本
                        formData.ReplyTitle = "";
                        formData.ReplyImg = "";
                        formData.JumpApplet = $("#WeAppID").val();
                        formData.ReplyDesc = $("#txtContent").val();
                        formData.ThirdAppID = "";
                        //formData.JumpLink = "";
                        if (formData.JumpApplet == "-100") {
                            formData.ThirdAppID = $("#txtappId").val();
                            formData.JumpLink = $("#txtThirdUrl").val();
                        }
                        break;
                }


                // V2 接口：POST + JSON，请求体为 { ticket, deliveryPoints }
                // 字段名从 PascalCase 映射为 V2 小驼峰
                var ticket = {
                    mallID: formData.MallID,
                    name: formData.Name,
                    dpType: formData.DPType,
                    endTime: formData.EndTime,
                    messageType: formData.MessageType,
                    jumpApplet: formData.JumpApplet,
                    thirdAppID: formData.ThirdAppID,
                    replyTitle: formData.ReplyTitle,
                    replyDesc: formData.ReplyDesc,
                    replyImg: formData.ReplyImg,
                    jumpType: formData.JumpType,
                    thirdPartyID: formData.ThirdPartyID,
                    thirdPartyName: formData.ThirdPartyName,
                    thirdPartyTypeID: formData.ThirdPartyTypeID,
                    thirdPartyUrl: formData.ThirdPartyUrl,
                    cardType: formData.CardType,
                    jumpLink: formData.JumpLink,
                    epCount: formData.EPCount,
                    jumpContent: formData.JumpContent ? {
                        type: formData.JumpContent.Type,
                        oneID: formData.JumpContent.OneID,
                        towID: formData.JumpContent.TowID
                    } : null
                };

                // 第三方小程序不使用普通跳转配置，提交前再次清理，避免隐藏字段残留。
                if ((ticket.messageType == "2" || ticket.messageType == "3") && ticket.jumpApplet == "-100") {
                    ticket.jumpType = 0;
                    ticket.thirdPartyID = "";
                    ticket.thirdPartyName = "";
                    ticket.thirdPartyTypeID = 0;
                    ticket.thirdPartyUrl = "";
                    ticket.cardType = 0;
                    ticket.epCount = 0;
                    ticket.jumpContent = null;
                } else {
                    ticket.thirdAppID = "";
                }

                var deliveryPoints = [];
                for (var i = 0; i < pointArr.length; i++) {
                    deliveryPoints.push({
                        thirdPartyID: pointArr[i].ThirdPartyID,
                        thirdPartyName: pointArr[i].ThirdPartyName,
                        storeCount: pointArr[i].StoreCount
                    });
                }

                var postData = {
                    ticket: ticket,
                    deliveryPoints: deliveryPoints
                };

                $.ajax({
                    type: "POST",
                    data: JSON.stringify(postData),
                    contentType: 'application/json',
                    url: "/api/mp/PQRTCodeV2/dataChange",
                    success: function (res) {
                        App.unblockUI(form);
                        if (!res.d?.success) {
                            $("#divMsg2").html(res.d.message);
                            $("#divTipsForm2").modal('show');
                            $("#btn_Save").attr("disabled", false)
                        } else {
                            window.location.href = '/a/mp/PQR/PQRTCode/List?groupID=1&mallid=' + $("#hidMallID").val();
                        }
                    },
                    error: function (res) {
                        App.unblockUI(form);
                    }
                });
            }
            App.unblockUI(form);
        }
    };

    //调用接口获取分类信息
    var callInterface = function (id) {
        $("#selTwoID").html('<option value="0">--请选择--</option>');
        id = id || 0;
        var type = 0;
        var jumpTypeValue = $("#JumpType").val();
        switch (jumpTypeValue) {
            case "4":
                type = 1;
                break;
            case "5":
                type = 2;
                break;
        }
        var postData = {
            MallID: $("#hidMallID").val(),
            CategoryType: type,
            CategoryID: id
        }
        var pageContent = $('#selListOrDetail');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json',
            url: "/api/mp/Promotion/GetCategoryTypeList",
            // url: Menu.siteUrl_API_Home10 + "Promotion/GetCategoryTypeList",
            success: function (res) {
                if (res.m == 1) {
                    var str = '<option value="0">--请选择--</option>';
                    if (res.d.length > 0) {
                        res.d.forEach(function (item) {
                            str += '<option value="' + item.CategoryID + '">' + item.CategoryName + '</option>';
                        });
                    }
                    if (id == 0) {
                        $("#selOneID").html(str);
                    } else {
                        $("#selTwoID").html(str);
                    }
                }
            },
            error: function (res) {

                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
    }

    // 活动43、优惠33选中详细
    var LoadInterfaceInfo = function (pageIndex) {
        var pageContent = $('#mc-detail-list-div');
        var jumpTypeValue = $("#JumpType").val();
        var type = 0;
        switch (jumpTypeValue) {
            case "4":
                type = 43;
                break;
            case "5":
                type = 33;
                break;
        }
        App.blockUI(pageContent, false);
        var postData = {
            mallID: $("#hidMallID").val(),
            type: type,
            keyword: $("#txt_keyWord_Info").val(),
            jsFunc: "Edit.LoadInterfaceInfo",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }
        //debugger;
        $.ajax({
            type: "POST",
            xhrFields: { withCredentials: true },
            data: postData,
            url: "/Sysfunction/SysfunctionListView",
            success: function (res) {
                //debugger;
                App.unblockUI(pageContent);
                pageContent.html(res);
                $('.mc-sysfunction-modal').modal('show');

            },
            error: function (res) {
                //alert("获取列表失败");
                App.unblockUI(pageContent);
            }
        });
    };
    var choose = function (id, title, pic, url, startTime, endTime, content) {
        title = decodeURIComponent(title);

        //获取数据  得到活动、优惠的ID与名称
        $("#ThirdPartyID").val(id);
        $("#ThirdPartyName").val(title);

        $("#selDetail").html('<option value="' + id + '" selected>' + title + '</option>');
        $("#selDetail").val(id);

        $('.mc-sysfunction-modal').modal('hide');
        //debugger;
    }
    var deleteCouponRow = function (target) {
        $("#ThirdPartyID").val(0);
        $("#ThirdPartyName").val("");
        $("#ThirdPartyTypeID").val(0);
        $("#ThirdPartyUrl").val("");
        $(target).closest("tr").remove();
    }
    function confirmGameHandle() {
        let isadd = false
        let gameSelected = this.gameSelected;
        $.each($("#InterfacetbodyTr tr"), function (index, ele) {
            if ($(ele).data("t") != null && $(ele).data("t").gameId == gameSelected.gameId) {
                isadd = true
            }
        })
        if (isadd) {
            App.showTips("抽奖" + gameSelected.gameName + "已添加,请勿重复添加!");
            $("#divShowRewardv2").modal("hide");
            return
        }
        var approw = "<tr data-t='" + JSON.stringify(gameSelected) + "'>";
        approw += "<td>" + gameSelected.gameTypeName + "</td>";
        approw += "<td>" + gameSelected.gameId + "</td>";
        approw += "<td>  <p class='actionName'>" + gameSelected.gameName + "</p></td>";
        approw += "<td>" + gameSelected.LotteryTime + "</td>";
        approw += "<td><input id='txt_lotteryDrawCount' type='text' class='form-control input-inline input-small' onkeyup='Edit.GameCountCheck(this)'></td>";
        approw += "<td>" + (gameSelected.Status == 1 ? "正常" : "冻结") + "</td>";
        approw += "<td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>";
        approw += "</tr>";
        $("#ThirdPartyID").val(gameSelected.gameId);
        $("#ThirdPartyTypeID").val(gameSelected.gameTypeCode);
        $("#ThirdPartyUrl").val(gameSelected.gameUrl);
        $("#InterfacetbodyTr").append(approw)
        $("#divShowRewardv2").modal("hide");
    }
    var GameCountCheck = function (target) {
        var cval = $(target).val();
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("奖励抽奖机会次数需为正整数!");
            return;
        }
    }
    //调用接口返回数据（1:抽奖;4:活动;5:优惠;）
    var InterfaceEject = function (pageIndex) {
        var pageContent = $('#btnSelDiv');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#hidMallID").val(),
            id: $("#ThirdPartyID").val(),
            type: $("#JumpType").val(),
            keyword: $("#txt_keyword").val(),
            jsFunc: "Edit.InterfaceEject",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PQR/PQRTCode/GetInterfaceData",
            success: function (res) {
                $("#divShowInterface").html(res);
                App.unblockUI(pageContent);
                $('#divModel').modal('show');

            },
            error: function (res) {
                //alert("获取列表失败");
                App.unblockUI(pageContent);
            }
        });

    }

    //选择券或抽奖或其他
    var eject = function () {
        var jumpTypeValue = $("#JumpType").val();
        switch (jumpTypeValue) {
            case "1"://抽奖
                //$("#hxInterfaceTitle").html("获取抽奖数据");
                //InterfaceEject();
                $("#divShowRewardv2").modal("show");
                break;
            case "2"://奖券
                ejectCoupon($("#hidMallID").val());
                break;
            case "4"://活动
                $("#hxInterfaceTitle").html("获取活动数据");
                break;
            case "5"://优惠
                $("#hxInterfaceTitle").html("获取优惠数据");
                break;

        }
    }

    //弹出券选择
    var ejectCoupon = function (mallid) {
        //计算现需库存
        var storeCount = getStoreCount();
        if (Number(storeCount) == 0) {
            //alert("库存必须为大于0的整数");
            $("#divMsg2").html("请先添加投放点并填写投放点数量");
            $("#divTipsForm2").modal('show');
        } else {

            if ($("#hidTr").val() == "11") {
                $("#tbodyTr").html("");
            }
            if ($("#tbodyTr").html().replace(/\s/g, "") != "") {
                $("#divMsg2").html("只能添加一种券");
                $("#divTipsForm2").modal('show');
                return;
            } else {
                var pageContent = $('#btnSelDiv');
                App.blockUI(pageContent, false);
                $('#divcouponModel').modal('show');
                $('#divShowCardVoucher').html(`<iframe style="width:100%;height:800px;border:0;" id="couponFrame" name="couponFrame" src="https://mp-base.mallcoo.net/a/coupon/CVRuleTemp/SelCVRule/List?mallID=${mallid}&type=7&platformsToShow=1'" />`)
                // $.ajax({
                //     type: "Get",
                //     xhrFields: { withCredentials: true },
                //     url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + mallid,
                //     success: function (res) {
                //         $("#divShowCardVoucher").html(res);
                //         App.unblockUI(pageContent);

                //         $('#divcouponModel').modal('show');
                //     },
                //     error: function (res) {
                //         App.showTips('加载数据失败!');
                //         App.unblockUI(pageContent);
                //     }
                // });
            }
        }
    }

    //确认券选择
    var couponSure = function () {
        // var selectedCoupon = confirmOn();
        var selectedCoupon = document.getElementById('couponFrame').contentWindow.confirmOn();
        if (selectedCoupon == "") {
            return;
        }
        //计算现需库存
        var storeCount = getStoreCount();
        //判断数量是否够
        if (Number(storeCount) > Number(selectedCoupon.StoreOverCount)) {
            //alert("您选择的券，可用库存不足，请选择可用库存大于等于【" + storeCount + "】的券");
            $("#divMsg2").html("您选择的券，可用库存不足，请选择可用库存大于等于【" + storeCount + "】的券");
            $("#divTipsForm2").modal('show');
        }
        //else if (Number(storeCount) == 0) {
        //    //alert("库存必须为大于0的整数");
        //    $("#divMsg2").html("库存必须为大于0的整数");
        //    $("#divTipsForm2").modal('show');
        //}
        else {
            var template = TempJS.retCouponTemp();
            var html = new EJS({ text: template }).render({ data: selectedCoupon });
            $("#tbodyTr").html(html);
            $("#ThirdPartyID").val(selectedCoupon.ID);
            $("#ThirdPartyName").val("");
            $("#CardType").val(selectedCoupon.Type);
            $("#btnSel").attr("disabled", true);
            $('#divcouponModel').modal('hide');
        }
    }

    //Interface接口确认
    var interfaceSure = function () {
        var selectInterface = selectInterData;
        //获取数据
        if (selectInterface == "" || selectInterface.ID == null) {
            //alert("请选择数据");
            $("#divMsg2").html("请选择数据");
            $("#divTipsForm2").modal('show');
            return;
        }

        //var template = $("#InterfaceTemp").html();
        var template = TempJS.retLotteryTemp();
        var html = new EJS({ text: template }).render({ data: selectInterface });
        $("#InterfacetbodyTr").html(html);
        $("#btnSel").attr("disabled", true);
        $("#ThirdPartyID").val(selectInterface.ID);
        $("#ThirdPartyName").val("");
        $('#divModel').modal('hide');
    }

    // 小程序跳转
    var appletJumpLinkChange = function () {
        var appid = $("#WeAppID").val();
        // 切换小程序时清空普通跳转配置，防止旧券、活动或外部链接继续生效。
        $("#JumpType").val("0").trigger("change");
        $("#selListOrDetail, #selDetail, #selOneID, #selTwoID").val("0");
        if (appid == "-100") {
            $("#hasJumpUrl").hide();
            $("#theThirdAppIDDiv").show();
        } else {
            $("#txtappId, #txtThirdUrl").val("");
            $("#hasJumpUrl").show();
            $("#theThirdAppIDDiv").hide();
        }
    }

    // 回复内容 
    var messageTypeChange = function () {
        var contentType = $("#selMessageType").val();
        $("#JumpLink, #txtappId, #txtThirdUrl").val("");
        switch (contentType) {
            case "1":
                // 图文
                $("#titleDiv").show();
                $("#pictextDiv").show();
                $("#appletTextDiv").hide();
                $("#appletCardDiv").hide();

                $("#WeAppID").val("");
                $("#appletAppIDDiv").hide();
                $("#theThirdAppIDDiv").hide();
                $("#hasJumpUrl").show();
                break;
            case "2":
                // 小程序卡片
                $("#titleDiv").show();
                $("#pictextDiv").hide();
                $("#appletTextDiv").hide();
                $("#appletCardDiv").show();

                $("#WeAppID").val("");
                $("#appletAppIDDiv").show();
                $("#theThirdAppIDDiv").hide();
                $("#hasJumpUrl").show();
                break;
            case "3":
                // 小程序文本消息
                $("#titleDiv").hide();
                $("#pictextDiv").hide();
                $("#appletTextDiv").show();
                $("#appletCardDiv").hide();

                $("#WeAppID").val("");
                $("#appletAppIDDiv").show();
                $("#theThirdAppIDDiv").hide();
                $("#hasJumpUrl").show();

                break;
        }
    }

    //初始化
    var handleForm = function () {

        imageInit();
        // 根据默认选中的回复内容类型，初始化对应区域的显示/隐藏
        messageTypeChange();
        //投放点类型变更
        $("#selDPType").change(function () {
            $("#tblist").html("");
        });

        //增加一行
        $("#hrefAddOneField").click(function () {
            addOneField();
            $("#divTabDPoint").show();
        });
        //清空全部
        $("#hrefDelAll").click(function () {
            delAllField();
        });
        //弹出页面
        $("#btnSel").click(function () {
            eject();
        });
        //跳转链接变更
        $("#JumpType").change(function () {
            jumpTypeChange();
        });

        //上传
        $("#BatchUploadLocation").click(function () {
            $("#file_updiv").html('<div class="row"><div class="col-md-6 col-md-offset-3"><input type="file" style="width: 100px;" id="file_excel" /></div></div>');
            fileUpload();
            $("#BatchInportModal").modal('show');
        });

        //一级菜单改变时
        $("#selOneID").change(function () {
            thirdMenuChange();
        });

        //详细或列表change
        $("#selListOrDetail").change(function () {

            $("#selDetail").html('<option value="0" selected>请选择</option>');
            $("#selDetail").val(0);

            if ($("#selListOrDetail").val() == "1") {
                $("#selDetail").parent().hide()
                //$("#btnDetailSel").hide();
                $("#JumpLinkDiv").hide();
                $("#JumpLink").val("");
                callInterface(0);
                $("#categoryDiv").show();
            }
            else if ($("#selListOrDetail").val() == "0") {
                $("#selDetail").parent().hide()
                $("#categoryDiv").hide();
                $("#JumpLink").val("");
                $("#JumpLinkDiv").hide();
            }
            else {
                //$("#btnDetailSel").show();
                $("#categoryDiv").hide();
                $("#JumpLink").val("");
                $("#selDetail").parent().show()
                $("#JumpLinkDiv").hide();
            }
        });

        //提交数据
        $("#btn_Save").click(function () {
            formPost();
        });
        //确认选择券
        $("#btnCouponSure").click(function () {
            couponSure();
        });

        //获取接口数据
        $("#btnInterSearch").click(function () {
            InterfaceEject();
        });

        //确认选择接口返回数据
        $("#btnInterfaceSure").click(function () {
            interfaceSure();
        });
        // 回复内容变更
        $("#selMessageType").change(function () {
            messageTypeChange();
        });
        // 小程序跳转
        $("#WeAppID").change(function () {
            appletJumpLinkChange();
        });

        Inputmask("hh:mm:ss").mask($(".inputmask"));


        var setCurDate = new Date();
        var curdDate = new Date(setCurDate.setDate(setCurDate.getDate() + 1)).toLocaleDateString();
        var endDate = new Date(setCurDate.setDate(setCurDate.getDate() + 29)).toLocaleDateString();

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        }).on("click", function (ev) {
            $(".form_datetime").datepicker("setStartDate", curdDate);
            $(".form_datetime").datepicker("setEndDate", endDate);
        });

    }

    var EndtTime_DateChange = function () {
        if ($("#EndTime_Date").val() == "") {
            //alert("请选择失效日期");
            $("#divMsg2").html("请选择失效日期");
            $("#divTipsForm2").modal('show');
            return false;
        }
    }

    //计算需要库存
    var getStoreCount = function () {
        var _storeCount = 0;
        var pointList = $("#tbPointList tbody tr");
        if (pointList.length > 0) {
            for (var i = 0; i < pointList.length; i++) {
                var ticketCount = $.trim(pointList.eq(i).find('[data-name="txt_TicketCount"] input').val());
                if (!isNaN(ticketCount)) {
                    _storeCount += Number(ticketCount);
                } else {
                    return 0;
                }
            }
        }
        return _storeCount;
    }

    //特殊字符验证
    var specharsValid = function (value) {
        var reg = /^[a-zA-Z0-9\u4e00-\u9fa5]+$/;
        return reg.test(value);
    }

    //必填
    var formTips = function () {
        //if ($("#txtName").val().trim().replace(/[^\u0000-\u00ff]/g, "aa").length == 0 || $("#txtName").val().trim().replace(/[^\u0000-\u00ff]/g, "aa").length > 60) {
        if ($("#txtName").val().trim().length == 0 || $("#txtName").val().trim().length > 30) {
            //alert("场景名称必须30个汉字以内");
            $("#divMsg2").html("场景名称必须30个汉字以内");
            $("#divTipsForm2").modal('show');
            $("#btn_Save").attr("disabled", false)
            return false;
        }
        if (!specharsValid($("#txtName").val())) {
            $("#divMsg2").html("场景名称不能包含特殊字符");
            $("#divTipsForm2").modal('show');
            $("#btn_Save").attr("disabled", false)
            return false;
        }

        if (!specharsValid($("#txtName").val())) {
            $("#divMsg2").html("场景名称不能包含特殊字符");
            $("#divTipsForm2").modal('show');
            $("#btn_Save").attr("disabled", false)
            return false;
        }

        if ($("#tblist").html().trim() == "") {
            //alert("请添加投放点数据");
            $("#divMsg2").html("请添加投放点数据");
            $("#divTipsForm2").modal('show');
            $("#btn_Save").attr("disabled", false)
            return false;
        }

        var _dPType = $("#selDPType").val();

        var pointArr = [];
        var pointList = $("#tbPointList tbody tr");
        if (pointList.length > 0) {
            for (var i = 0; i < pointList.length; i++) {
                var deliveryPoint = {};
                deliveryPoint.ThirdPartyID = $.trim(pointList.eq(i).find('[data-name="txt_ShopID"] input').val());
                deliveryPoint.ThirdPartyName = $.trim(pointList.eq(i).find('[data-name="txt_TicketName"] input').val());
                deliveryPoint.StoreCount = $.trim(pointList.eq(i).find('[data-name="txt_TicketCount"] input').val());
                deliveryPoint.DownloadCount = $.trim(pointList.eq(i).find('[data-name="txt_TicketCount"] input').val());
                deliveryPoint.MallID = $("#hidMallID").val();
                deliveryPoint.DPType = $("#selDPType").val();

                var reg = /^[1-9]\d*$/;
                if (_dPType == "1" && (!reg.test(deliveryPoint.ThirdPartyID) || Number(deliveryPoint.ThirdPartyID) <= 0)) {
                    //alert("第" + (i + 1) + "行投放点商户ID有误");
                    $("#divMsg2").html("第" + (i + 1) + "行投放点商户ID有误");
                    $("#divTipsForm2").modal('show');
                    $("#btn_Save").attr("disabled", false)
                    return;
                }
                if (deliveryPoint.ThirdPartyName == "") {
                    //alert("第" + (i + 1) + "行投放点投放名称为空");
                    $("#divMsg2").html("第" + (i + 1) + "行投放点投放名称为空");
                    $("#divTipsForm2").modal('show');
                    $("#btn_Save").attr("disabled", false)
                    return;
                }
                if (!specharsValid(deliveryPoint.ThirdPartyName)) {
                    $("#divMsg2").html("第" + (i + 1) + "行投放点投放名称不能包含特殊字符");
                    $("#divTipsForm2").modal('show');
                    $("#btn_Save").attr("disabled", false)
                    return;
                }
                if (!reg.test(deliveryPoint.StoreCount) || Number(deliveryPoint.StoreCount) <= 0) {
                    //alert("第" + (i + 1) + "行投放点投放数量有误");
                    $("#divMsg2").html("第" + (i + 1) + "行投放点投放数量有误");
                    $("#divTipsForm2").modal('show');
                    $("#btn_Save").attr("disabled", false)
                    return;
                }

                pointArr.push(deliveryPoint);
            }
        }

        if ($("#EndTime_Date").val() == "") {
            //alert("请选择失效日期");
            $("#divMsg2").html("请选择失效日期");
            $("#divTipsForm2").modal('show');
            $("#btn_Save").attr("disabled", false)
            return false;
        }
        //失效日期最多30天拿当前时间比较
        var curDate = new Date();

        //失效日期
        var arr = $("#EndTime_Date").val().split("-");
        var starttime = new Date(arr[0], arr[1], arr[2]);
        var starttimes = starttime.getTime();

        //当前日期
        var arrs = curDate.toLocaleDateString().split("/");
        var lktimeStart = new Date(arrs[0], arrs[1], arrs[2]);
        var lktimeStart = lktimeStart.getTime();

        if (starttimes < lktimeStart) {
            //alert('失效日期不能小于当前日期');
            $("#divMsg2").html("失效日期不能小于当前日期");
            $("#divTipsForm2").modal('show');
            $("#btn_Save").attr("disabled", false)
            return false;
        }

        //30天
        var b = new Date(curDate.setDate(curDate.getDate() + 30)).toLocaleDateString();
        var arrs = b.split("/");
        var lktime = new Date(arrs[0], arrs[1], arrs[2]);
        var lktimes = lktime.getTime();

        if (starttimes > lktimes) {
            //alert('失效日期不能大于当前时间30天');
            $("#divMsg2").html("失效日期不能大于当前时间");
            $("#divTipsForm2").modal('show');
            $("#btn_Save").attr("disabled", false)
            return false;
        }

        // 获取选中的回复内容类型
        var msgType = $("#selMessageType").val();
        if (msgType == "1" || msgType == "2") {
            //if ($("#txt_ReplyTitle").val().trim().replace(/[^\u0000-\u00ff]/g, "aa").length == 0 || $("#txt_ReplyTitle").val().trim().replace(/[^\u0000-\u00ff]/g, "aa").length > 128) {
            if ($("#txt_ReplyTitle").val().trim().length == 0 || $("#txt_ReplyTitle").val().trim().length > 64) {
                //alert("回复内容标题必须64个汉字以内");
                $("#divMsg2").html("回复内容标题必须64个汉字以内");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
        }
        if (msgType == "1") {
            if ($("#txt_ReplyDesc").val().trim().length != 0 && $("#txt_ReplyDesc").val().trim().length > 120) {
                //alert("回复内容摘要必须120个汉字以内");
                $("#divMsg2").html("回复内容摘要必须64个汉字以内");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }

            if ($("#ReplyImg").val() == "") {
                $("#divMsg2").html("请上传回复封面图片");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
        }

        if (msgType == "2") {
            if ($("#ReplyImg_Card").val() == "") {
                $("#divMsg2").html("请上传小程序卡片图片");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
        }

        if (msgType == "3") {
            if ($("#txtContent").val() == "") {
                $("#divMsg2").html("请填写文本消息内容");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
        }
        var isThirdPartyApplet = (msgType == "2" || msgType == "3") && $("#WeAppID").val() == "-100";
        if (msgType == "1") {
            //WeAppID

            if ($("#JumpType").val() == "0") {
                //alert("请选择跳转链接");
                $("#divMsg2").html("请选择跳转链接");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
        } else {
            var weappId = $("#WeAppID").val();
            if (weappId == "") {
                $("#divMsg2").html("请选择跳转小程序");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
            if (isThirdPartyApplet) {
                if (!$.trim($("#txtappId").val())) {
                    $("#divMsg2").html("请填写第三方小程序appid");
                    $("#divTipsForm2").modal('show');
                    $("#btn_Save").attr("disabled", false);
                    return false;
                }
                if (!/^https:\/\//i.test($.trim($("#txtThirdUrl").val()))) {
                    $("#divMsg2").html("请填写以https://开头的第三方小程序跳转链接");
                    $("#divTipsForm2").modal('show');
                    $("#btn_Save").attr("disabled", false);
                    return false;
                }
            } else if ($("#JumpType").val() == "0") {
                $("#divMsg2").html("请选择跳转链接");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false);
                return false;
            }
        }

        //如果选择的是抽奖或奖券
        var jumpTypeValue = isThirdPartyApplet ? "0" : $("#JumpType").val();
        var thirdPartyID = $("#ThirdPartyID").val();//第三方ID(抽奖、奖券)
        if (jumpTypeValue == "1") {//抽奖
            if (thirdPartyID == "" || thirdPartyID == "0") {
                //alert("请选择抽奖");
                $("#divMsg2").html("请选择抽奖");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
            var lotteryDrawCount = $("#txt_lotteryDrawCount").val();
            if (lotteryDrawCount == "" || lotteryDrawCount == "0") {
                //alert("请填写每人抽奖次数");
                $("#divMsg2").html("请填写每人抽奖次数");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
        } else if (jumpTypeValue == "2") {//领券
            if (thirdPartyID == "" || thirdPartyID == "0") {
                //alert("请选择券");
                $("#divMsg2").html("请选择券");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
            var couponEPMaxCount = $("#txt_couponEpMax").val();
            if (couponEPMaxCount == "" || couponEPMaxCount == "0") {
                //alert("请填写每人最多领取数量");
                $("#divMsg2").html("请填写每人最多领取数量");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
        } else if (jumpTypeValue == "3") {//积分暂不做

        } else if (jumpTypeValue == "4") {//活动
            if ($("#selListOrDetail").val() == "1" && $("#selOneID").val() == "0") {
                // 选择列表
                $("#divMsg2").html("请选择活动列表数据");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            } else if ($("#selListOrDetail").val() == "2" && $("#selDetail").val() == "0") {
                //alert("请复制活动地址到URL");
                $("#divMsg2").html("请选择活动分类");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            } else if ($("#selListOrDetail").val() == "0") {
                $("#divMsg2").html("请选择活动数据");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
            }
        } else if (jumpTypeValue == "5") {//优惠
            if ($("#selListOrDetail").val() == "1" && $("#selOneID").val() == "0") {
                //alert("请复制优惠地址到URL");
                $("#divMsg2").html("请选择优惠列表数据");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            } else if ($("#selListOrDetail").val() == "2" && $("#selDetail").val() == "0") {
                //alert("请复制活动地址到URL");
                $("#divMsg2").html("请选择优惠分类");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            } else if ($("#selListOrDetail").val() == "0") {
                $("#divMsg2").html("请选择优惠数据");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
            }
        } else if (jumpTypeValue == "6") {//外部链接
            if ($("#JumpLink").val().trim() == "") {
                //alert("请填写外部链接URL");
                $("#divMsg2").html("请填写外部链接URL");
                $("#divTipsForm2").modal('show');
                $("#btn_Save").attr("disabled", false)
                return false;
            }
        }



        return true;

    }

    return {
        init: function () {
            handleForm();
            window.PositiveInteger = PositiveInteger;
            window.choose = choose;
            $("#pageIframe").attr("src", Menu.MpSiteUrl + "commpage/game?mallID=" + Tools.GetParam('mallID') + "&channelNo=25&key=" + Math.random())
            $("#pageIframe").on('load', function (e) {
                var LuckDrawType = 1;
                e.target.contentWindow.postMessage(
                    {
                        type: "mp-pagemessage",
                        fromSource: { LuckDrawType }
                    },
                    "*"
                );
            })
            window.addEventListener("message", e => {
                let { type, fromSource, searchData } = e.data;
                if (type == "mp-gamemessage") {
                    this.gameSelected = {
                        gameTypeCode: searchData.LotteryType,
                        gameTypeName: fromSource.LotteryTypeName,
                        gameId: fromSource.LotteryID,
                        gameName: fromSource.LotteryName,
                        startTime: fromSource.StarTime,
                        endTime: fromSource.EndTime,
                        times: 1,
                        imageUrl: "",
                        Status: 1,
                        gameUrl: fromSource.Url,
                        LotteryTime: fromSource.LotteryTime,
                    }
                }
            });
        },
        GameCountCheck: GameCountCheck,
        confirmGameHandle: confirmGameHandle,
        delField: delField,
        deleteCouponRow: deleteCouponRow,
        LoadInterfaceInfo: LoadInterfaceInfo
    }
}();