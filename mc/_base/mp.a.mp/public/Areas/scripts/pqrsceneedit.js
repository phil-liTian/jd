var PQRSceneEdit = function () {

    var form = $('#formInfo');

    var handleBasicInfo = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        var ruleList = {
            Scene: {
                required: true,
                maxlength: 30
            },
            BusinessType: {
                required: true,
            },
            ReplyTitle: {
                required: true,
                maxlength: 64
            },
            ReplyContent: {
                maxlength: 120
            },
            ReplyPhoto: {
                required: true,
            },
            URL: {
                required: true,
                url: true
            },
            ShopLocation: {
                mustSelectShop: true,
            },
            InputLocation: {
                mustInputLocation: true,
            },
            Remarks: {
                maxlength: 30
            }
        };

        var messageList = {
            Scene: {
                required: "请填写场景名称",
                maxlength: $.validator.format("{0} 字以内.")
            },
            BusinessType: {
                required: "请选择所属类别",
            },
            ReplyTitle: {
                required: "请填写回复标题",
                maxlength: $.validator.format("不要超过{0}个字.")
            },
            ReplyContent: {
                maxlength: $.validator.format("不要超过{0}个字.")
            },
            ReplyPhoto: {
                required: "请填写封面",
            },
            URL: {
                required: "请填写跳转链接",
                url: "请填写正确格式的链接"
            },
            ShopLocation: {
                mustSelectShop: "请选择投放点",
            },
            InputLocation: {
                mustInputLocation: "请填写投放点/人员名单",
            },
            Remarks: {
                maxlength: $.validator.format("不要超过{0}个字.")
            }
        };

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: ruleList,
            messages: messageList,

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        if ($("Remarks").is(":visible")) {
            $("#URL").rules("add", "maxlength");
        } else {
            $("#URL").rules("remove", "maxlength");
        }
    }

    jQuery.validator.addMethod("mustInputLocation", function (value, element) {
        return $.addRemove.data && $.addRemove.data.length > 0;
    }, "请输入投放点/人员名单");

    jQuery.validator.addMethod("mustSelectShop", function (value, element) {
        return $.getInfo.pushId.length > 0 && $.getInfo.pushName.length > 0;
    }, "请请选择投放点");

    var submitScene = function () {

        $("#btnSave").click(function () {

            if ($("#scene_url").is(":visible")) {
                $("#URL").rules("add", "required");
                $("#URL").rules("add", "url");
            } else {
                $("#URL").rules("remove", "required");
                $("#URL").rules("remove", "url");
            }

            //投放点和商店二选一， 控制其是否必填
            if ($("#location_shop").is(":visible") && $("#location_list").is(":hidden")) {
                $("#ShopLocation").rules("add", "mustSelectShop");
                $("#InputLocation").rules("remove", "mustInputLocation");
            } else {
                $("#InputLocation").rules("add", "mustInputLocation");
                $("#ShopLocation").rules("remove", "mustSelectShop");
            }

            if (form.validate().form()) {

                var data = form.serializeObject();

                var pageContent = $('.portlet-body');
                App.blockUI(pageContent, false);

                //解决disabled获取不到值的问题
                data.BusinessType = $("#BusinessType option:selected").val();

                if ($("#location_shop").is(":visible")) {
                    data.LocationList = $.getInfo.pushName;
                    data.ShopIDList = $.getInfo.pushId;
                } else {
                    data.LocationList = $.addRemove.data;
                }

                $.ajax({
                    url: "/PQR/PQRCode/SavePQRScene",
                    type: "POST",
                    data: "postData=" + encodeURIComponent(JSON.stringify(data)),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.success) {
                            App.showTips('保存成功');
                            window.location.href = "/PQR/PQRCode/PQRSceneList?mallID=" + data.MallID + "&groupID=1" + "&its=" + $("#business-type").val()
                        }
                        else {
                            App.showTips(res.message ||'保存失败');
                        }
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('保存失败，请重试！');
                    }
                });
            }
        });
    }

    var handleUploadify = function () {
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw> 800 || ph > 800) {
                            window.alert("请上传宽、高不超过800的图片,建议尺寸520PX*416PX");
                            return false;
                        }
                        var rate = (pw*100 / ph);
                        if (rate != 125) {
                            window.alert("请上传宽、高比5:4的图片,建议尺寸520PX*416PX");
                            return false;
                        }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Logo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    var BusinessTypeHandle = function () {

        $("#BusinessType").change(function () {
            var type = $(this).val();

            if (type == 4) {
                $('#location_shop').removeClass("hide").addClass("show");
                $('#location_list').removeClass("show").addClass("hide");
                GetShopList();
            }
            else {
                $('#location_shop').removeClass("show").addClass("hide");
                $('#location_list').removeClass("hide").addClass("show");
            }

            if (type == 1 || ($("#ActivityID").val() != undefined && $("#ActivityID").val() != "")) {
                $("#scene_url").hide();
                $("#remarks").hide();
            } else {
                $("#scene_url").show();
                $("#remarks").show();
            }

            getTips(type);
        });

        $("#AddLocation").click(function () {
            $("#InputLocationModal").modal('show');
        });

        $("#BatchUploadLocation").click(function () {
            $("#BatchInportModal").modal('show');
            $("#divError").html("");
        });

        $("#ExportLocation").click(function () {

            if ($.addRemove.length < 1) {
                App.showTips("没有可导出的投放点");
                return false;
            }

            var sceneName = $("#Scene").val();
            var exp = new Date();  
            exp.setTime(exp.getTime() + 600 * 2000);//过期时间 2分钟  
            document.cookie = "locationList=" + escape($.addRemove.data) + ";expires=" + exp.toGMTString() + ";Path=/";
            document.cookie = "sceneName=" + sceneName + ";expires=" + exp.toGMTString() + ";Path=/";

            window.location.href = "/PQR/PQRCode/ExportInputedLocation";
        });

        $(':radio[name="groupType"]').change(function () {
            var groupBy = $(this).val();
            GetShopList(groupBy);
        });

        $('#show-location-example').click(function () {
            $('#LocationExampleModal').modal('show');
        })
    };

    var GetShopList = function (groupType) {

        if ($("#location_shop").is(":visible")) {
            $.ajax({
                url: '/api/mp/Service/GetShopListV2',
                type: 'get',
                data: { mallId: $("#MallID").val(), groupBy: groupType || $(':radio[name="1"]').val() },
                success: function (result) {
                    if (result && result.m === 1) {
                        var selectedShopId = $("#shodId").val();
                        
                        $.getInfo.data = result.d.data;
                        $.getInfo.pushId = JSON.parse(selectedShopId);
                        $.getInfo.init();
                    }
                    else {
                        App.showTips("店铺获取失败！" || result.message);
                    }
                },
                error: function () {
                    App.showTips("店铺获取失败！");
                }
            });
        }
    }

    var getTips = function (businessType) {
        var result = String.Empty;
        var activityId = $("#ActivityID").val();

        if (activityId != "" && activityId != undefined) { //先判断业务，因为业务的businessType为4
            result = "用户扫码后收到的图文消息，点击进入对应详情页";
        }
        else if (businessType == 1) {  //停车场
            result = "用户扫码后收到的图文消息，点击进入停车场详情页";
        }
        else if (businessType == 2) {  //场内Wifi
            result = "用户扫码后收到的图文消息，点击进入一键连WiFi页面";
        }
        else {
            result = "用户扫码后收到的消息内容，为图文消息形式";
        }
        $("#reply-content-tips").text(result);

        if ($("#location-title-change-tip").nextAll("a").is(":hidden")) {
            $("#location-title-change-tip").nextAll("a").show();
        }

        if (businessType == 6 || $("#IsGroundStaff").val() === "True") { //地推人员

            $("#location-text-change").text("人员名单：");
            $("#AddLocation", "#location_list").text("添加名单");
            $(".data-title", ".data-container").text("当前名单");
            $(".modal-title", "#InputLocationModal").text("添加名单");
            $(".modal-title", "#LocationExampleModal").text("名单示例");
            $("span", "#InputLocationModal .modal-body div:first").text("请输入需要添加的名单，多个名单之间用逗号" + "\", \"" + "隔开");
            $("#location-title-change-tip").text("地推人员的名单表，精准的名单表可以方便统计每个地推人员的真实业绩；初次上传人员名单前，请先下载模板");

        } else {
            $("#location-text-change").text("投放点：");
            $("#AddLocation", "#location_list").text("添加投放点");
            $(".data-title", ".data-container").text("当前投放点");
            $(".modal-title", "#InputLocationModal").text("添加投放点");
            $(".modal-title", "#LocationExampleModal").text("投放点示例");
            $("span", "#InputLocationModal .modal-body div:first").text("请输入需要添加的投放点，多个投放点之间用逗号" + "\", \"" + "隔开");

            if (businessType == 4 || (activityId != "" && activityId != undefined)) {
                $("#location-title-change-tip").text("二维码张贴的位置，精细的投放点会让统计数据更为准确，方便了解宣传效果");
                $("#location-title-change-tip ~ a").hide();
            }
            else {
                $("#location-title-change-tip").text("二维码张贴的位置，精细的投放点会让统计数据更为准确，方便了解宣传效果；初次上传投放点前，请先下载模板");
            }
        }
    }

    return {
        init: function () {
            handleBasicInfo();
            handleUploadify();
            submitScene();
            BusinessTypeHandle();
            GetShopList();
            getTips($("#business-type").val());
        }
    };
}();

$(function () {
    var addRemove = {
        data: new Array(),
        count: 10,
        content: $('.data-content'),//容器
        btnExport: $("#ExportLocation"),
        isUpdate: $("#ID").val() != "" && $("#ID").val() != undefined,
        buttonDeleteAll: $('.data-button-delete-all'),//按钮
        inputLocationModal: $("#InputLocationModal"),
        tem: function (title) { return '<div>' + title + ' <span class="btn-del"></span></div>'; },
        init: function (type) {//初始化 || 传值表示初始化
            if (type) { this.content.html('加载中...'); this.buttonDeleteAll.hide(); this.content.removeClass('data-isScroll'); };
            this.data = new Array();
            this.getJson();
        },
        getJson: function () {
            var _this = this;
            _this.content.html('');
            //请求成功
            var locations = JSON.parse($("#LocationList").val()); //获取数据
            if (locations && Array.isArray(locations) && locations.length > 0) {
                this.data = new Array();
                for (var i = 0; i < locations.length; i++) {
                    _this.data.push(locations[i])
                }
                _this.addHtml();
                _this.buttonDeleteAll.show();
                _this.isEvent();
                console.log(_this.isUpdate);
                if (_this.isUpdate) {
                    _this.btnExport.show();
                }
            } else {
                _this.content.html('暂无数据');
                _this.btnExport.hide();
                _this.buttonDeleteAll.hide();
            }
        },
        addHtml: function (obj) {
            if (!obj) {
                obj = this.data;
            } else {
                for (var i = 0; i < obj.length; i++) {
                    this.data.push(obj[i]);
                };
            };
            var html = '', len = obj.length;
            for (var i = 0; i < len; i++) {
                html += this.tem(obj[i]);
            };
            this.content.append(html);
            if (len > 0) {
                if (this.isUpdate) {
                    this.btnExport.show();
                }
                //this.btnExport.show();
                this.isEvent();
                this.buttonDeleteAll.show();
                $("#locationApp").removeClass("hide").addClass("show");
            } else {
                this.content.html('暂无数据');
            }

            this.isScroll();
        },
        isScroll: function () {
            if (this.content.find('div').length > this.count) {
                this.content.addClass('data-isScroll');
            } else {
                this.content.removeClass('data-isScroll');
            }
        },
        reExp: function (arr) {
            var newArr = new Array(), len = arr.length;
            for (var i = 0; i < len; i++) {
                var sbcStr = this.toSBC(arr[i]);
                if ($.trim(sbcStr) !== '' && $.inArray(sbcStr, newArr) === -1) {
                    newArr.push($.trim(sbcStr));
                };
            };
            return newArr;
        },
        toSBC: function (str) { //转换成半角
            var result = "";
            for (var i = 0; i < str.length; i++) {
                var cCode = str.charCodeAt(i);
                //全角与半角相差（除空格外）：65248（十进制）
                cCode = (cCode >= 0xFF01 && cCode <= 0xFF5E) ? (cCode - 65248) : cCode;
                //处理空格
                cCode = (cCode == 0x03000) ? 0x0020 : cCode;
                result += String.fromCharCode(cCode);
            }
            return result;
        },
        reResetArr: function (index) {
            var resetArr = new Array();
            for (var i = 0; i < this.data.length; i++) {
                if (i !== index) {
                    resetArr[resetArr.length] = this.data[i];
                };
            };
            this.data = resetArr;
        },
        isEvent: function () {
            var that = this;
            that.buttonDeleteAll.unbind('click').bind('click', function () {

                if (confirm("确定清空列表？")) {
                    that.data = new Array();
                    that.content.html('暂无数据').removeClass('data-isScroll');
                    that.btnExport.hide();
                    that.buttonDeleteAll.hide();
                }
            });
            that.content.on('click', '.btn-del', function () {
                that.reResetArr($(this).parent().index());
                $(this).parent().remove();
                that.isScroll();
                if (that.data.length == 0) {
                    that.btnExport.hide();
                    that.buttonDeleteAll.hide();
                    that.content.html('暂无数据');
                }
            });
        }
    };

    addRemove.init('init');

    var push = $('#push');
    var pushData = new Array();

    push.change(function () {
        var v = $.trim($(this).val());
        if (v == '') { pushData = new Array(); return false; };

        if (v.indexOf('，') !== -1) { v = v.replace(/，/g, ','); $(this).val(v); };
        pushData = addRemove.reExp(v.split(','));
        var vStr = '';
        for (var i = 0; i < pushData.length; i++) {
            if (i > 0) {
                vStr += ',';
            };
            vStr += pushData[i];
        };
        push.val(vStr);
    });

    $('#add', addRemove.inputLocationModal).click(function () {
        if (push.val() == '') { push.focus(); };

        var myReg = /^[a-zA-Z0-9\u4e00-\u9fa5,，]+$/;
        if (!myReg.test(push.val())) {
            alert("不能输入特殊字符");
            return false;
        }

        if (addRemove.content.html() == '暂无数据') { addRemove.content.html(''); };

        for (var i = 0; i < pushData.length; i++) {
            if ($.inArray(pushData[i], addRemove.data) > -1) {
                alert("列表中已存在，请重新输入");
                return false;
            }
        };
        console.log(pushData)
        addRemove.addHtml(pushData);

        addRemove.inputLocationModal.modal("hide");

        push.val(''); pushData = new Array();
    });

    $.addRemove = addRemove;
})

$(document).ready(function () {

    Upload("Uploadify", StaticBaseUploadUrl + "/mc/adf0dd48-a7a4-4d80-8080-d98456d8e8aa.png", 120, 45, "", UpLoadType.File, function (file, data, response) {
        if (data != null) {
            data = JSON.parse(data);
            if (data.IsSuccess) {
                if (data.err) {
                    alert("部分上传成功,请看下面的提示", 2, 1, closeDialog());
                    $('#divError').html("");
                    $('#divError').show();
                    $('#divError').html(data.err);
                }
                else {
                    alert("全部上传成功", 2, 1, closeDialog());
                    $('#divError').html("");
                    $('#divError').hide();
                    $("#LocationList").val(data.data);
                    $.addRemove.init('init');
                    setTimeout(function () { $("#BatchInportModal").modal('hide') }, 1000);
                }
            }
            else {
                alert("上传失败,请看下面的提示", 2, 1, closeDialog());
                $('#divError').html("");
                $('#divError').show();
                $('#divError').html(data.err);
            }
        }
    });

    function Upload(fileID, btnImg, btnW, btnH, folder, scriptData, onUploadSuccess) {

        var _uploadify = $('#' + fileID).uploadify({
            'swf': '/assets/scripts/plugins/jquery-uploadify-v3.2.1/uploadify.swf',
            'uploader': '/PQR/PQRCode/Upload',
            'buttonImage': '/assets/img/btn_upload.png',
            'method': 'post',
            'cancelImg': '//i0.mallcoo.net/public/cms/mp/plugins/jquery-uploadify-v3.2.1/uploadify-cancel.png',
            'width': btnW,
            'height': btnH,
            'fileTypeExts': '*.xls;*.xlsx;',
            'fileTypeDesc': 'Excel Files (*.xls;)',
            'onUploadError': function (file, errorCode, errorMsg, errorString) {
                alert('The file ' + file.name + ' could not be uploaded: ' + errorString);
            },
            'onUploadSuccess': onUploadSuccess
        });
        $('#Uploadify-button').removeClass('uploadify-button');
    }
});


