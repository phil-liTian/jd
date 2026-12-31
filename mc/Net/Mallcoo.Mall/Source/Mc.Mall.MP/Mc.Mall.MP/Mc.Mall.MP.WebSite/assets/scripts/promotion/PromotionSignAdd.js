var PromotionSign = function () {
    var Initial = function () {
        //初始化图片上传
        InitialUpImgs($(".up_img"));
        //初始化时间控件
        InitialTimes($(".timelist"));
        // $('.textarea-box').maxlength({ alwaysShow: true, placement: 'top' });

        $("#btn_Save").click(function () {
            $('#showMsg').modal('show');
        });
        $("#btn_Ok").click(function () {
            submitSignUp();
        });

        $("#btn_Cancel").click(function () {
            $('#showMsg2').modal('show');
        });
        $("#btn_Ok2").click(function () {
            location.href = "/Promotion/PromotionSignList?mallID=" + mallID + "&activityId=" + activityId + "&groupID=1";
        })

        $("#userPhone").blur(function () {
            phoneBlur(this);
        })

    }

    var phoneBlur = function (t) {
        var userPhone = $(t).val();
        if (userPhone != "") {
            if (!isMobile(userPhone)) {
                $("#msgPhone").text("手机号码格式错误!")
                return false;
                //ShowMsg("手机号码格式错误!");
            }

            var reqData = { mallID: mallID, activityId: activityId, userPhone: userPhone, };
            $.ajax({
                type: "POST",
                data: reqData,
                url: "/Promotion/PromotionSignDecide",
                success: function (res) {
                    if (res.Code != 200) {
                        $("#msgPhone").text(res.msg)
                    }
                    else {
                        $("#msgPhone").text("若该手机号对应的用户不存在，则将自动生成新用户(初始密码为:aaa111)。")
                    }
                }
            });

        }

    }
    //数据提交
    var submitSignUp = function () {
        var url = "";
        var reqData;
        if (editType && editId > 0) //修改操作
        {
            url = "/Promotion/PromotionSignEdit";
            reqData = { mallID: mallID, activityId: activityId, models: undefined, editId: editId }
        }
        else {

            var userPhone = $("#userPhone").val();
            if (userPhone == "") {
                ShowMsg("请输入手机号码!");
                return;
            }
            else {
                if (!isMobile(userPhone)) {
                    ShowMsg("手机号码格式错误!");
                }
            }

            url = "/Promotion/PromotionSignAdd";
            reqData = { mallID: mallID, activityId: activityId, userPhone: userPhone, models: undefined }
        }
        var list = model;
        if (list != null) {
            reqData.models = getProvincelist(list);
        }

        if (!reqData.models && !isNullOrEmpty(reqData.models)) {
            return false;
        }
        var pageContent = $('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: reqData,
            url: url,
            success: function (res) {
                if (res.Code == 200) {
                    App.unblockUI(pageContent);
                    alert(res.msg);

                    location.href = "/Promotion/PromotionSignList?mallID=" + mallID + "&activityId=" + activityId + "&groupID=1";

                }
                else {
                    App.unblockUI(pageContent);
                    alert(res.msg);
                }
            },
            error: function (res) {

                App.unblockUI(pageContent);
                alert("报名提交失败")
            }
        });
    };
    //拼接数据
    var getProvincelist = function (list) {
        var data = [];
        for (var i = 0; i < list.length; i++) {
            var each = {};
            var val = $("#" + list[i].ID).val();
            var v = $("#" + list[i].ID);
            var key = $(v).attr("kesy");
            var k;
            if (list[i].IsMust) {
                switch (list[i].Type) {
                    case 1:
                    case 2:
                    case 3:
                        val = $("#" + list[i].ID).val();
                        k = "";
                        if (isNullOrEmpty(val)) {
                            ShowMsg('请输入' + list[i].Desc);
                            return false;
                            break;
                        }
                        break;
                    case 4:
                        val = $("#input[name='" + list[i].ID + "']:checked").val();
                        k = "";
                        if (isNullOrEmpty(val)) {
                            ShowMsg('请输入' + list[i].Desc);
                            return false;
                            break;
                        }
                        break;
                    case 6:
                        val = $("#time" + list[i].ID).val();
                        k = "";
                        if (isNullOrEmpty(val)) {
                            ShowMsg('请选择' + list[i].Desc);
                            return false;
                            break;
                        }
                        break;
                    case 9:
                        val = $("#" + list[i].ID).val();
                        k = "";
                        if (isNullOrEmpty(val)) {
                            ShowMsg('请输入' + list[i].Desc);
                            return false;
                            break;
                        }
                        else {
                            if (!isNum(val)) {
                                ShowMsg(list[i].Desc + "格式出错,请输入数字");
                                return false;
                                break;
                            }
                        }
                        break;
                    case 5://多选框
                        val = [];
                        k = [];
                        $("#d" + list[i].ID + ":checked").each(function () {
                            k.push($(this).val());
                            val.push($(this).attr("sName"));
                        })
                        if (val.length <= 0) {
                            ShowMsg('请选择' + list[i].Desc);
                            return false;
                            break;
                        }
                        break;
                    case 7:
                        k = [];
                        val = $("#txt" + list[i].ID).find("option:selected").text();
                        k.push($("#txt" + list[i].ID).val());
                        if ($("#txt" + list[i].ID).val() == "-1") {
                            ShowMsg('请选择' + list[i].Desc);
                            return false;
                            break;
                        }
                        break;
                    case 8:
                        val = [];
                        k = [];
                        var val1 = $("#Province_" + list[i].ID).find("option:selected").text();
                        var k1 = $("#Province_" + list[i].ID).val();

                        if (isNullOrEmpty(val1) || val1 == "-1") {
                            ShowMsg('请选择' + list[i].Desc);
                            return false;
                            break;
                        }
                        var val2 = $("#City_" + list[i].ID).find("option:selected").text();
                        var k2 = $("#City_" + list[i].ID).val();
                        if (isNullOrEmpty(val2) || val2 == "-1") {
                            ShowMsg('请选择' + list[i].Desc);
                            return false;
                            break;
                        }
                        var val3 = $("#County_" + list[i].ID).find("option:selected").text();
                        var k3 = $("#County_" + list[i].ID).val();
                        //if (isNullOrEmpty(val3)) {
                        //    ShowMsg('请选择区');
                        //    return false;
                        //    break;
                        //}

                        k.push(k1);
                        k.push(k2);
                        k.push(k3);

                        val.push(val1);
                        val.push(val2);
                        val.push(val3);
                        break;
                    case 10:
                        val = $("#hi_Photo" + list[i].ID).val();
                        if (isNullOrEmpty(val)) {
                            ShowMsg('请选择' + list[i].Desc);
                            return false;
                            break;
                        }
                        break;
                }
            }
            else {
                switch (list[i].Type) {
                    case 1:
                    case 2:
                    case 3:
                        val = $("#" + list[i].ID).val();
                        k = "";
                        break;
                    case 4:
                        val = $("#input[name='" + list[i].ID + "']:checked").val();
                        k = "";
                        break;
                    case 6:
                        val = $("#time" + list[i].ID).val();
                        k = "";
                        break;
                    case 9:
                        val = $("#" + list[i].ID).val();
                        k = "";

                        if (val != "" && !isNum(val)) {
                            ShowMsg(list[i].Desc + "格式出错,请输入数字");
                            return false;
                            break;
                        }

                        break;
                    case 5://多选框
                        val = [];
                        k = [];
                        $("#d" + list[i].ID + ":checked").each(function () {
                            k.push($(this).val());
                            val.push($(this).attr("sName"));
                        })
                        break;
                    case 7:
                        k = [];
                        val = $("#txt" + list[i].ID).find("option:selected").text();
                        k.push($("#txt" + list[i].ID).val());
                        if ($("#txt" + list[i].ID).val() == "-1") {
                            val = "";
                        }
                        break;
                    case 8:
                        val = [];
                        k = [];
                        var val1 = $("#Province_" + list[i].ID).find("option:selected").text();
                        var k1 = $("#Province_" + list[i].ID).val();
                        if (k1 == "-1" || k1 === null) {
                            val1 = "";
                        }
                        var val2 = $("#City_" + list[i].ID).find("option:selected").text();
                        var k2 = $("#City_" + list[i].ID).val();
                        if (k2 == "-1" || k2 === null) {
                            val2 = "";
                        }
                        var val3 = $("#County_" + list[i].ID).find("option:selected").text();
                        var k3 = $("#County_" + list[i].ID).val();
                        if (k3 == "-1" || k3 === null) {
                            val3 = "";
                        }
                        if (k1 != null) {
                            k.push(k1);
                            val.push(val1);
                        }
                        if (k2 != null) {
                            k.push(k2);
                            val.push(val2);
                        }
                        if (k3 != null) {
                            k.push(k3);
                            val.push(val3);
                        }


                        //k.push(k1);
                        //k.push(k2);
                        //k.push(k3);

                        //k1==null?val.push(""):val.push(val1);
                        //k2 == null ? val.push("") : val.push(val2);
                        //k3==null?val.push(""): val.push(val3);
                        break;
                    case 10:
                        val = $("#hi_Photo" + list[i].ID).val();
                        break;
                }

            }


            if (list[i].PromotionSignFieldType == 9 && !isNullOrEmpty(val)) {
                if (!isNum(val)) {
                    ShowMsg(list[i].Desc + "格式出错");
                    return false;
                    break;
                }
            }

            if (!(list[i].MaxLength == 0 && list[i].MinLength == 0)) {
                if (!isNullOrEmpty(val)) {
                    if (val.length >= list[i].MinLength && val.length <= list[i].MaxLength) {

                    }
                    else {
                        ShowMsg(list[i].Desc + '的指定长度为' + list[i].MinLength + '至' + list[i].MaxLength + "位");
                        return false;
                        break;
                    }
                }
            }
            if (list[i].PromotionSignFieldType == 3) {//如果是邮箱，判断邮箱的正确性
                if (!isNullOrEmpty(val) && !isEmail(val)) {
                    ShowMsg('您的电子邮件格式不正确');
                    return false;
                    break;
                }
            }
            if (list[i].OpenMallCardField == 8) {//身份证
                if (!isNullOrEmpty(val) && !isCardNo(val)) {
                    ShowMsg('您的身份证格式不正确');
                    return false;
                    break;
                }
            }

            each.ID = list[i].ID;
            each.Name = list[i].Name;
            each.PromotionSignFieldType = list[i].PromotionSignFieldType;
            each.Desc = list[i].Desc;
            each.Key = getString(k);
            each.Value = getString(val);
            data.push(each);
        }

        return data;
    }

    var getString = function (obj) {

        if (typeof obj === "string") {
            return obj;
        }
        else if (typeof obj === "object" && obj.constructor == Array) {
            var str = "";
            for (var i = 0; i < obj.length; i++) {
                if (i == 0) {
                    str += obj[i];
                }
                else {
                    str += "," + obj[i];
                }
            }
            return str;
        }
        else {
            return obj;
        }
    }
    //弹出消息
    var ShowMsg = function (msg) {
        alert(msg);
    }
    //是否为数字
    var isNum = function (value) {

        var tNum = /^[0-9]*$/;
        if (value != undefined && value != "" && tNum.test(value)) {
            return true;
        }
        else return false;
    }

    //是否为手机号
    var isMobile = function (value) {

        var tMobile = /^1[0-9]\d{9}$/;
        if (value != undefined && value != "" && tMobile.test(value)) {
            return true;
        }
        else return false;
    }

    //身份证号码为15位或者18位，15位时全为数字，18位前17位为数字，最后一位是校验位，可能为数字或字符X  
    var isCardNo = function (value) {
        var tCardNo = /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/;
        if (value != undefined && value != "" && tCardNo.test(value)) {
            return true;
        } else return false;
    }

    //是否是正确的邮件格式
    var isEmail = function (value) {
        var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        if (value != undefined && value != "" && filter.test(value)) {
            return true;
        } else {
            return false;
        }
    }
    //为空
    var isNullOrEmpty = function (txt) {
        if (txt == null || String.prototype.trim.call(txt) === "") {
            return true;
        }
        else {
            return false;
        }
    }
    //时间控件初始化
    var InitialTimes = function (timelist) {

        for (var i = 0; i < timelist.length; i++) {
            var sid = $(timelist[i]).attr("id");
            $('#' + sid).daterangepicker({
                singleDatePicker: true,
                autoUpdateInput: false,
                showDropdowns: true
            },
		    function (start, end, label) {
		        //$('#' + sid).val(start.format('YYYY-MM-DD'));
		        // alert('开始时间: ' + start.format('YYYY-MM-DD'));
		    });
            $('#' + sid).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD'));
            });
        }
    }
    var InitialUpImgs = function (list) {
        var oid = -1;
        for (var i = 0; i < list.length; i++) {
            var sid = $(list[i]).attr("id");
            var opid = $(list[i]).attr("opid");

            upload(sid, "上传", 56, 25, "div_QueueForUploadify" + opid, App.img_folder, App.UpLoadType.File, function (s) {
                oid = $(s).attr("opid");

            }, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.err == '') {
                        $("#img_Photo" + oid).attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#hi_Photo" + oid).val(App.img_folder + "/" + resJSON.filePath);
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            });
        }
    }
    var upload = function (fileID, btnText, btnW, btnH, queueID, folder, fileType, onupload, onComplete) {

        if (App.getBrowserVersion() < 10) {
            if (App.hasFlashPlayer()) {
                App.uploadify(fileID, App.ImgBaseURL + "mc/adf0dd48-a7a4-4d80-8080-d98456d8e8aa.png", 90, 20, folder, fileType, onComplete);
            } else {
                alert("检测到浏览器未安装或已禁用Flash插件，请安装或启用后重新访问该页面。");
            }
        } else {
            var _uploadify = $('#' + fileID).uploadifive({
                'auto': true,
                'multi': false,
                'buttonText': btnText,
                'buttonClass': 'button-size',//自定义样式
                'width': btnW,
                'height': btnH,
                'queueID': queueID,
                'removeCompleted': true,
                'formData': { 'folder': folder, 'UpLoadFileType': fileType },
                'uploadScript': App.UploadBaseURL,
                'onSelect': function () {

                },
                'onUpload': function () {
                    onupload(this);
                },
                'onError': function () {
                    if (arguments[3] != null) {
                        window.alert('上传错误请重试，代码：' + arguments[3].info);
                    }
                },
                'onUploadComplete': function (file, data) {
                    onComplete(null, null, file, data);
                }
            });
        }
    }
    var getCity = function (obj) {
        $.ajax({
            type: "GET",
            url: "/Promotion/GetCityCounty?tId=2&pid=" + $(obj).val(),
            timeout: 2000,
            success: function (res) {
                var html = "";
                if (res.isOk) {
                    for (var i = 0; i < res.data.length; i++) {
                        html += "<option value='" + res.data[i].ID + "'>" + res.data[i].Name + "</option>";
                    }
                }
                var cid = $(obj).attr("id").split('_')[1];
                $("#City_" + cid).find("option").remove();
                $("#County_" + cid).find("option").remove();
                $("#City_" + cid).append(html);

                // alert($("#City_" + cid).val());
                getCounty($("#City_" + cid));
            }
        });
    }
    var getCounty = function (obj) {
        $.ajax({
            type: "GET",
            url: "/Promotion/GetCityCounty?tId=3&pid=" + $(obj).val(),
            timeout: 2000,
            success: function (res) {
                var html = "";
                if (res.isOk) {
                    for (var i = 0; i < res.data.length; i++) {
                        html += "<option value='" + res.data[i].ID + "'>" + res.data[i].Name + "</option>";
                    }
                }
                var cid = $(obj).attr("id").split('_')[1];
                $("#County_" + cid).find("option").remove();
                $("#County_" + cid).append(html);
            }
        });
    }

    var removeImg = function (t, id) {
        $("#img_Photo" + id).attr("src", App.FullDefaultSrc);
        $("#hi_Photo" + id).val('');
    }

    return {
        init: function () {
            Initial();
        },
        getCity: getCity,
        getCounty: getCounty,
        removeImg: removeImg,
    };

}();