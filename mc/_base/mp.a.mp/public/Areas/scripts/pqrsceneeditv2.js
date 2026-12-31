var PQRSceneEdit = function () {

    var form = $('#formInfo');

    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        var ruleList = {
            Scene: {
                required: true,
                maxlength: 30,
                sceneValid: true,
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
                maxlength: $.validator.format("{0} 字以内."),
                sceneValid: "不能输入特殊字符",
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

        $("#BusinessType").change(function () {
            var type = $(this).val();
            locationDisplay(type);
            //debugger
            //if (type == 4) {
            //    $('#location_shop').removeClass("hide").addClass("show");
            //    $('#location_list').removeClass("show").addClass("hide");
            //    $('#locationApp').removeClass("show").addClass("hide");
            //    GetShopList();
            //}
            //else {
            //    $('#location_shop').removeClass("show").addClass("hide");
            //    $('#location_list').removeClass("hide").addClass("show");
            //    $('#locationApp').removeClass("hide").addClass("show");
            //}

            //if (type == 1 || ($("#ActivityID").val() != undefined && $("#ActivityID").val() != "")) {
            //    $("#scene_url").hide();
            //    $("#remarks").hide();
            //} else {
            //    $("#scene_url").show();
            //    $("#remarks").show();
            //}

            getTips(type);
        });

        $("#AddLocation").click(function () {
            $("#InputLocationModal").modal('show');
            $("#push").val("");
            $("#pushID").val("0");
            if ($("#BusinessType").val() == 6 || $("#IsGroundStaff").val() === "True") { //地推人员
                $("span", "#InputLocationModal .modal-body div:first").text("请输入需要添加的名单，多个名单之间用逗号" + "\", \"" + "隔开");

            } else {
                $("span", "#InputLocationModal .modal-body div:first").text("请输入需要添加的投放点，多个投放点之间用逗号" + "\", \"" + "隔开");
            }
        });

        $("#BatchUploadLocation").click(function () {
            $("#BatchInportModal").modal('show');
            $("#divError").html("");
        });

        $("#ExportLocation").click(function () {

            //if ($.addRemove.length < 1) {
            //    App.showTips("没有可导出的投放点");
            //    return false;
            //}
            var locationList = [];
            if ($("#location_shop").is(":visible")) {
                locationList = toufang.getData();
            } else {
                locationList = ipt_box.getData();
            } console.log(locationList)
            if (locationList.length < 1) {
                App.showTips("没有可导出的投放点");
                return false;
            }
            var arr = [];
            for (var i = 0; i < locationList.length; i++) {
                arr.push(locationList[i].Location);
            }

            var sceneName = $("#Scene").val();
            var exp = new Date();
            exp.setTime(exp.getTime() + 600 * 2000);//过期时间 2分钟  
            document.cookie = "locationList=" + escape(arr) + ";expires=" + exp.toGMTString() + ";Path=/";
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

        $('#add').click(function () {
            var push = $.trim($('#push').val().replaceAll("，", ","));
            if (push == '') { $('#push').focus(); return false; };
            if (push.substring(push.length - 1) == ",") {
                push = push.substring(0, push.length - 1);
            }
            var myReg = /^[a-zA-Z0-9\u4e00-\u9fa5,，]+$/;
            if (!myReg.test(push)) {
                alert("不能输入特殊字符");
                return false;
            }
            var locations = push.split(",");
            for (var i = 0; i < locations.length; i++) {
                if (charCodeLen(locations[i]) > 44) {
                    alert("投放点不能超过44个字符");
                    return false;
                }
            }

            var locationID = $("#pushID").val();
            if (locationID > 0) {
                if ($("div [data-id=" + locationID + "]").data("version") == "1") {
                    alert("历史已投放的数据不能编辑");
                    return false;
                }
                if (push != $("div [data-id=" + locationID + "]").text()) {
                    if (ipt_box.compare(push) == false) {
                        return false
                    }
                    $("div [data-id=" + locationID + "]").text(push);
                }
            }
            else {
                //var locations = push.split(",");
                var arr = locations.map(function (n) {
                    return { Location: n, ID: 0 }
                })
                if (ipt_box.createPicked(arr, "#temp_data") == false) {
                    return false
                }
            }
            $('#InputLocationModal').modal('hide');
            $('#locationApp').removeClass("hide").addClass("show");
            $('#push').val("");
        });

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

                var locationList = [];
                if ($("#location_shop").is(":visible")) {
                    //data.LocationList = $.getInfo.pushName;
                    //data.ShopIDList = toufang.getData();
                    locationList = toufang.getData();
                } else {
                    //data.LocationList = $.addRemove.data;
                    locationList = ipt_box.getData();
                }

                var postData = {
                    postData: encodeURIComponent(JSON.stringify(data)),
                    locationData: locationList,
                }; $.ajax({
                    url: "/PQR/PQRCode/SavePQRSceneV2",
                    type: "POST",
                    data: postData,
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.success) {
                            App.showTips('保存成功');
                            window.location.href = "/PQR/PQRCode/PQRSceneList?mallID=" + data.MallID + "&groupID=1" + "&its=" + $("#BusinessType").val()
                        }
                        else {
                            App.showTips(res.message || '保存失败');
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

    jQuery.validator.addMethod("mustInputLocation", function (value, element) {
        //return true;
        //return $.addRemove.data && $.addRemove.data.length > 0;
        return ipt_box.getData().length > 0;
    }, "请输入投放点/人员名单");

    jQuery.validator.addMethod("mustSelectShop", function (value, element) {
        return toufang.getData().length > 0
        //return $.getInfo.pushId.length > 0 && $.getInfo.pushName.length > 0;
    }, "请请选择投放点");

    jQuery.validator.addMethod("sceneValid", function (value, element) {
        var myReg = /^[a-zA-Z0-9\u4e00-\u9fa5]+$/;
        return myReg.test(value);
    }, "不能输入特殊字符");
    var handleUploadify = function () {
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 900 || ph != 500) {
                            window.alert("请上传 900PX*500PX的图片");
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

    var GetShopList = function (groupType) {
        if ($("#location_shop").is(":visible")) {
            $.ajax({
                url: '/Service/GetShopListV2',
                type: 'post',
                data: { mallId: $("#MallID").val(), groupBy: groupType || $(':radio[name="1"]').val() },
                success: function (result) {
                    if (result && result.m === 1) {
                        window.toufang = new Toufang({
                            el: $('#toufang_shop'),
                            data_options: result.d.data,
                            data_picked: JSON.parse($("#shodId").val())
                        });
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

            $("#location-text-change").html("<span class=\"required red\">*</span>人员名单：");
            $("#AddLocation", "#location_list").text("添加名单");
            $(".data-title", ".data-container").text("当前名单");
            $(".modal-title", "#InputLocationModal").text("添加/编辑名单");
            $(".modal-title", "#LocationExampleModal").text("名单示例");
            $("span", "#InputLocationModal .modal-body div:first").text("请输入需要添加的名单，多个名单之间用逗号" + "\", \"" + "隔开");
            $("#location-title-change-tip").text("地推人员的名单表，精准的名单表可以方便统计每个地推人员的真实业绩；初次上传人员名单前，请先下载模板；如未确定投放点名称，可以用序号代替，之后再进行修改");

        } else {
            $("#location-text-change").html("<span class=\"required red\">*</span>投放点：");
            $("#AddLocation", "#location_list").text("添加投放点");
            $(".data-title", ".data-container").text("当前投放点");
            $(".modal-title", "#InputLocationModal").text("添加/编辑投放点");
            $(".modal-title", "#LocationExampleModal").text("投放点示例");
            $("span", "#InputLocationModal .modal-body div:first").text("请输入需要添加的投放点，多个投放点之间用逗号" + "\", \"" + "隔开");
            if (businessType == 4 || (activityId != "" && activityId != undefined)) {
                $("#location-title-change-tip").text("二维码张贴的位置，精细的投放点会让统计数据更为准确，方便了解宣传效果");
                $("#location-title-change-tip ~ a").hide();
            }
            else {
                $("#location-title-change-tip").text("二维码张贴的位置，精细的投放点会让统计数据更为准确，方便了解宣传效果；初次上传投放点前，请先下载模板；如未确定投放点名称，可以用序号代替，之后再进行修改");
            }
        }
    }

    var locationDisplay = function (businessType) {
        if (businessType == 4) {
            $('#location_shop').removeClass("hide").addClass("show");
            $('#location_list').removeClass("show").addClass("hide");
            $('#locationApp').removeClass("show").addClass("hide");
            GetShopList();
        }
        else {
            $('#location_shop').removeClass("show").addClass("hide");
            $('#location_list').removeClass("hide").addClass("show");
            $('#locationApp').removeClass("hide").addClass("show");

            var locations = $("#LocationList").val();
            ipt_box.init(JSON.parse(locations));
        }
        if (businessType == 1 || ($("#ActivityID").val() != undefined && $("#ActivityID").val() != "")) {
            $("#scene_url").hide();
            $("#remarks").hide();
        } else {
            $("#scene_url").show();
            $("#remarks").show();
        }
    }

    return {
        init: function () {
            handleForm();
            handleUploadify();
            //GetShopList();
            locationDisplay($("#business-type").val());
            getTips($("#business-type").val());
        },
    };
}();
//商户类别投放
function Toufang(opts) {
    this.opts = $.extend({}, opts);
    this.$el = opts.el;
    this.init();
}
Toufang.prototype = {
    init: function () {
        var d = this.opts.data_options;
        this.format(d, this.opts.data_picked);
        this.template(d);
        this.check();
    },
    // 历史状态合并,把 历史数据往基础数据上插入 status
    format: function (d1, d2) {
        d2.forEach(function (item) {
            //filter(item.ID)
            filter(item)
        })
        function filter(id) {
            var temp_idx;
            for (var i = 0, n = d1.length; i < n; i++) {
                var result = d1[i].Shops.filter(function (item) {
                    return item.ShopId == id;
                })
                // object 寻址查值特性
                if (result.length > 0) {
                    result[0].status = 'picked';
                    return false
                }
            }
        }
    },
    // js 模板 渲染历史，选项数据
    template: function (d) {
        this.$el.addClass('toufang_panel');
        var html = $('#shop_template').html();
        var s = nunjucks.renderString(html, { opts: d });

        this.$el.html(s)
    },
    // 选择
    check: function () {
        var _this = this;
        this.$el.find('.title input').click(function () {
            var $item = $(this).closest('.item');
            var check = this.checked;
            $item.find('.box input[disabled!=disabled]').each(function () {
                this.checked = check;
            })
            //_this.getData();
        })
        this.$el.find('.box input').click(function () {
            var $item = $(this).closest('.item');
            var len1 = $item.find('.box input').length;
            var len2 = $item.find('.box :checked').length;
            if (len1 == len2) {
                $item.find('.title input')[0].checked = true;
            }
            if (len2 == 0) {
                $item.find('.title input')[0].checked = false;
            }
            if (len2 < len1) {
                $item.find('.title input')[0].checked = false;
            }
            //_this.getData();
        })
    },
    //获取数据
    getData: function () {
        var arr = [];
        this.$el.find('.box input:checked').each(function () {
            var id = $(this).data('id');
            var location = $(this).parent(0).text();
            arr.push({ ID: id, Location: location });
        })
        return arr;
        //console.log(arr.join('|'))
    },
}

//其他类别投放
var ipt_box = {
    init: function (d) {
        var _this = this;
        // 初始化历史数据
        this.createPicked(d, "#picked_data");

        //// 添加
        //$('#btn_ditui').click(function () {
        //    var v = $.trim($('#input_ditui').val());
        //    if (v != '') {
        //        var arr = v.split(',');
        //    }
        //    arr = arr.map(function (a) {
        //        return { name: a, id: 0 }
        //    })
        //    _this.createPicked(arr, '#temp_data')
        //})

        // 修改
        $('#toufang_ditui').delegate('.glyphicon-pencil', 'click', function () {
            $("#InputLocationModal").modal("show");
            $("#pushID").val($(this).prev().data("id"));
            $("#push").val($(this).prev().text());
            if ($("#BusinessType").val() == 6 || $("#IsGroundStaff").val() === "True") { //地推人员
                $("span", "#InputLocationModal .modal-body div:first").text("人员名单限制44个字符，不包含特殊符号");
            } else {
                $("span", "#InputLocationModal .modal-body div:first").text("投放点限制44个字符，不包含特殊符号");
            }
        })

        // 删除
        $('#toufang_ditui').delegate('.glyphicon-remove', 'click', function () {
            var $el = $(this).closest('.inner');
            $el.remove();
        })
    },
    createPicked: function (d, el) {
        if (d == null) { return false; }

        var arr = [];
        for (var i = 0; i < d.length; i++) {
            if (arr.indexOf(d[i].Location) > -1) {
                alert("投放点‘" + d[i].Location + "’有重复");
                return false;
            }
            arr.push(d[i].Location);
        }

        for (var i = 0, n = d.length; i < n; i++) {
            if (this.compare(d[i].Location) == false) {
                return false;
            }
        }

        var html = $('#ipt_template').html();
        var s = nunjucks.renderString(html, { opts: d });
        $(el).append(s);
        return true;
    },
    importPicked: function (d, el) {
        var arr = []
        $('.ipt_location').each(function () {
            arr.push($(this).text());
        })
        var data = [];
        for (var i = 0; i < d.length; i++) {
            if (arr.indexOf(d[i].Location) < 0) {
                data.push({ ID: 0, Location: d[i].Location });
            }
        }
        if (data.length > 0) {
            var html = $('#ipt_template').html();
            var s = nunjucks.renderString(html, { opts: data });
            $(el).append(s);
        }
    },
    getData: function () {
        var arr = [];
        $('.ipt_location').each(function () {
            arr.push({ ID: $(this).data("id"), Location: $(this).text() });
        })
        return arr;
        //console.log(arr.join('|'))
    },
    // 比对重复数据
    compare: function (v) {
        var arr = []
        $('.ipt_location').each(function () {
            arr.push($(this).text());
        })
        if (arr.indexOf(v) > -1) {
            alert("投放点‘" + v + "’有重复");
            return false;
        }
        return true;
    }
}

//var ipt_data = [
//    { name: '地推1', id: '1' },
//    { name: '地推2', id: '2' },
//    { name: '地推3', id: '3' }
//]

//ipt_box.init(ipt_data);

$(document).ready(function () {

    Upload("Uploadify", StaticBaseUploadUrl + "/mc/adf0dd48-a7a4-4d80-8080-d98456d8e8aa.png", 120, 45, "", UpLoadType.File, function (file, data, response) {
        console.log(data);
        if (data != null) {
            data = JSON.parse(data);
            $('#divError').html("");
            $('#divError').show();
            if (data.IsSuccess) {
                if (data.err) {
                    alert("部分上传成功,请看下面的提示", 2, 1, closeDialog());
                    //$('#divError').html("");
                    //$('#divError').show();
                    $('#divError').html(data.err);
                }
                else {
                    ipt_box.importPicked(data.data, "#temp_data");
                    //alert("全部上传成功", 2, 1, closeDialog());
                    //$('#divError').hide();
                    //$("#LocationList").val(data.data);
                    $('#divError').html("全部上传成功");

                    setTimeout(function () { $("#BatchInportModal").modal('hide') }, 1000);
                }
            }
            else {
                alert("上传失败,请看下面的提示", 2, 1, closeDialog());
                //$('#divError').html("");
                //$('#divError').show();
                $('#divError').html(data.err);
            }
        }
    });

    function Upload(fileID, btnImg, btnW, btnH, folder, scriptData, onUploadSuccess) {

        var _uploadify = $('#' + fileID).uploadify({
            'swf': '/assets/scripts/plugins/jquery-uploadify-v3.2.1/uploadify.swf',
            'uploader': '/api/mp/PQRCode/UploadV2',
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

//字符长度
function charCodeLen(str) {
    var len = 0;
    for (var i = 0; i < str.length; i++) {
        if (str.charCodeAt(i) > 127 || str.charCodeAt(i) == 94) {
            len += 2;
        } else {
            len++;
        }
    }
    return len;
}

