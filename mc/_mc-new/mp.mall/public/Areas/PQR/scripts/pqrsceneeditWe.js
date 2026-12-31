var PQRSceneEditWe = function () {

    var form = $('#formInfo');
    var validate = function () { 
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

            ReplyContent: {
                maxlength: 120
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

            ReplyContent: {
                maxlength: $.validator.format("不要超过{0}个字.")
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
            //ignore: ".mc-sysfunction-root input",
            ignore: '.mc-sysfunction-root *', //跳转地址sysfunction，异步加载后不提示错误，顾改为.mc-sysfunction-root *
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

    }

    var loadImg = function () {
        App.uploadifive("imgUrlUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > 800 || ph > 800) {
                            window.alert("请上传宽、高不超过800的图片,建议尺寸520PX*416PX");
                            return false;
                        }
                        var rate = (pw * 100 / ph);
                        if (rate != 125) {
                            window.alert("请上传宽、高比5:4的图片,建议尺寸520PX*416PX");
                            return false;
                        }
                        $("#img_ImgUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#ImgUrl").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    var handleForm = function () {
        if (mallId == "") {
            alert("项目错误");
        }

        loadImg();

        $("#BusinessType").change(function () {
            var type = $(this).val();
            locationDisplay(type);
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

            window.location.href = "/api/mp/PQRCode/ExportInputedLocation";
        });

        $(':radio[name="groupType"]').change(function () {
            var groupBy = $(this).val();
            GetShopList(groupBy);
        });
        $(':radio[name="OpenModeType"]').change(function () {
            var openModeType = $(this).val();
            if (openModeType == 0) {
                $(".message").show();
                $(".miniprogram").hide();
                $(".ThirdAppID").show();
            }
            else {
                $(".message").hide();
                $(".miniprogram").show();
                $(".ThirdAppID").hide();
                $("#URL").val("");
                $("#ThirdAppID").val("");
                $("#WeAppID").val("");
                $(".url").hide();
                $(".appid").hide();
            }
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

            //投放点和商店二选一， 控制其是否必填
            if ($("#location_shop").is(":visible") && $("#location_list").is(":hidden")) {
                $("#ShopLocation").rules("add", "mustSelectShop");
                $("#InputLocation").rules("remove", "mustInputLocation");
            } else {
                $("#InputLocation").rules("add", "mustInputLocation");
                $("#ShopLocation").rules("remove", "mustSelectShop");
            }
            if ($("#message").is(":visible")) {
                appletMsgTypeChange(false);
            }
            else {
                appletMsgTypeChange(true);
            }
            if (form.validate().form()) {
                var data = form.serializeObject();
                data.WeAppName = $("#WeAppID option:selected").text();
                var TemplateMessageList = [];
                var TemplateMessage = {};
                var PQRTemplateParamList = [];
                var MessageContent = {};
                if (data.OpenModeType == 0) {
                    switch (data.AppletMsgType) {
                        case "1":
                            if (typeof (data.pickKey) == 'undefined') {
                                alert("请先获取模板信息");
                                return;
                            }
                            var key = data.pickKey.split(',');
                            var name = data.pickName.split(',');
                            var value = data.pickValue.split(',');
                            var color = data.pickColor.split(',');
                            for (var j = 0; j < key.length; j++) {
                                var PQRTemplateParam = { Key: key[j], Name: name[j], Value: value[j], Color: color[j] }
                                PQRTemplateParamList.push(PQRTemplateParam);
                            }
                            TemplateMessage.TemplateID = data.wechatTemplateId;
                            TemplateMessage.Title = data.ReplyTitle;
                            TemplateMessage.Demo = data.sample;
                            TemplateMessage.PQRTemplateParamList = PQRTemplateParamList;
                            TemplateMessageList.push(TemplateMessage);
                            break;
                        case "2":
                            // 文本
                            MessageContent.Title = "";
                            MessageContent.ImgUrl = "";
                            MessageContent.Content = $("#txtContent").val();
                            data.MessageContent = MessageContent;
                            break;
                        case "3":
                            // 小程序卡片
                            MessageContent.Title = $("#txtTitle").val();
                            MessageContent.ImgUrl = $("#ImgUrl").val();
                            MessageContent.Content = "";
                            data.MessageContent = MessageContent;
                            break;
                    }
                }
                var pageContent = $('.portlet-body');
                App.blockUI(pageContent, false);

                //解决disabled获取不到值的问题
                data.BusinessType = $("#BusinessType option:selected").val();

                var locationList = [];
                if ($("#location_shop").is(":visible")) {
                    locationList = toufang.getData();
                } else {
                    locationList = ipt_box.getData();
                }
                var vs = $('#WeAppID  option:selected').val();
                if (vs!="-100"&& !sysf.valid()) {
                    App.unblockUI(pageContent);
                    return false;
                }
                if (vs == "-100" && !$("#ThirdAppID").val()) {
                    App.showTips("请输入appid");
                    App.unblockUI(pageContent);
                    return false;
                }
                if (vs == "-100" && !$("#URL").val()) {
                    App.showTips("请输入跳转链接");
                    App.unblockUI(pageContent);
                    return false;
                }

                var postDatas = {
                    postData: encodeURIComponent(JSON.stringify(data)),
                    locationData: locationList,
                    templateMessage: TemplateMessage,
                    sysfunctionData: sysf.NaviRightSysfunctionRes != null ? JSON.stringify(sysf.NaviRightSysfunctionRes) : null,
                    ThirdAppID: $("#ThirdAppID").val()
                }; $.ajax({
                    url: "/api/mp/PQRCode/SavePQRSceneWe",
                    type: "POST",
                    data: JSON.stringify(postDatas),
                    contentType: 'application/json',
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.m === 1) {
                            App.showTips('保存成功');
                            window.location.href = "/a/mp/PQR/PQRCode/PQRSceneList?mallID=" + data.MallID + "&groupID=1" + "&its=" + $("#BusinessType").val()
                        }
                        else {
                            App.showTips(res.e || '保存失败');
                        }
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('保存失败，请重试！');
                    }
                });
            }
        });

        $("#AddMaterial").bind("click", addMaterial);

        $("input[name='mc-sysfunction-cmstype0']").live("click", function () {
            if ($("input[name='mc-sysfunction-cmstype0']:checked").val() == "3") {
                $('.sysfunction .mc-sysfunction-first').hide();
                $('.sysfunction .mc-sysfunction-second').hide();
                $('.sysfunction .mc-sysfunction-detail').hide();
                $('.sysfunction .mc-sysfunction-url').hide();
            }
            else {
                $('.sysfunction .mc-sysfunction-first').show();
                $('.sysfunction .mc-sysfunction-second').show();
                $('.sysfunction .mc-sysfunction-detail').show();
                $('.sysfunction .mc-sysfunction-url').show();
            }
        });


    }

    var select = function () {
        var vs = $('#WeAppID  option:selected').val();
        if (vs != "-100") {
            $(".sysUrl").show();
            $(".url").hide();
            $(".appid").hide();

            $("#URL").val("");
            $("#ThirdAppID").val("");
        } else {
            $(".sysUrl").hide();
            $(".url").show();
            
            $(".appid").show();
            
              
        }
    }

    jQuery.validator.addMethod("mustInputLocation", function (value, element) {
        return ipt_box.getData().length > 0;
    }, "请输入投放点/人员名单");

    jQuery.validator.addMethod("mustSelectShop", function (value, element) {
        return toufang.getData().length > 0
    }, "请请选择投放点");

    jQuery.validator.addMethod("sceneValid", function (value, element) {
        var myReg = /^[a-zA-Z0-9\u4e00-\u9fa5]+$/;
        return myReg.test(value);
    }, "不能输入特殊字符");

    var GetShopList = function (groupType) {
        if ($("#location_shop").is(":visible")) {
            $.ajax({
                url: '/api/mp/Service/GetShopListV2',
                type: 'get',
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
            if ( !locations ) return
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


    var addMaterial = function () {
        $("#htmlModal").modal("show");
        $("#ArticleModal").attr("src", "/a/weixin/ArticleTemplateModal/?mallID=" + mallId)
    }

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
                domain: $siteDomain,
                mallID: Tools.GetParam("mallID"),//MallID
                isEdit: !!$("#ID").val() ,//新增还是编辑
                resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
                resIDList: sysf.resIDList,//资源ID列表
                onChange: function () {//操作控件时，将当前控件的操作结果记录下来
                    if (sysf.isUpdateSysRes) {//isUpdateSysRes是自定义参数，是为了在操作控件时才赋值，而在展现控件时不赋值
                        //右侧系统功能
                        sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();//获取选择结果
                    }
                }
            });
            validate();
        },
        valid: function () {
            sysf.set();
            if (sysf.NaviRightSysfunctionRes == null) {//选了系统功能或自定义链接，但是又没选完时提示
                App.showTips("请设置跳转链接");
                return false;
            } if (sysf.NaviRightSysfunctionRes.success == false) {
                App.showTips("导航自定义按钮：" + sysf.NaviRightSysfunctionRes.err);
                return false;
            }
            return true;
        },
        //设置数据
        set: function () {
            sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();
        },
        //清除数据
        remove: function () {
            sysf.NaviRightSysfunctionRes = null;
        }
    }
    function cssFix() {
        //$(".radio-list").parent().parent().parent().css("margin-left", "0px")
        $(".radio-inline").css("margin-left", "20px").css("margin-right", "20px");
        $("input[type = 'radio']").css("margin-top", "2px");
        $(".mc-sysfunction-funtionurl").attr("placeholder", "输入该小程序对应的H5页面路径即可（仅支持https）");
        $(".mc-sysfunction-funtionurl").parent().css("padding-right", "0px");
    };

    function appletMsgTypeChange(miniProgram) {
        if (miniProgram) {
            $("#txtTitle").removeClass("required");
            $("#ImgUrl").removeClass("required");
            $("#txtContent").removeClass("required");
            $("#wechatTemplateId").removeClass("required");
            $("#sample").removeClass("required");
            return;
        }
        //获取当前按钮指
        var appletMsgType = $("#selAppletMsgType").val();
        switch (appletMsgType)
        {
            case "1":
                $("#wechatTemplateId").addClass("required");
                $("#sample").addClass("required");
                $("#txtTitle").removeClass("required");
                $("#ImgUrl").removeClass("required");
                $("#txtContent").removeClass("required");

                $("#appletTempMsgDiv").show();
                $("#appletCardDiv").hide();
                $("#appletRemarkDiv").hide();
                break;
            case "2":
                $("#wechatTemplateId").removeClass("required");
                $("#sample").removeClass("required");
                $("#txtTitle").removeClass("required");
                $("#ImgUrl").removeClass("required");
                $("#txtContent").addClass("required");

                $("#appletTempMsgDiv").hide();
                $("#appletCardDiv").hide();
                $("#appletRemarkDiv").show();
                break;
            case "3":
                $("#wechatTemplateId").removeClass("required");
                $("#sample").removeClass("required");
                $("#txtTitle").addClass("required");
                $("#ImgUrl").addClass("required");
                $("#txtContent").removeClass("required");

                $("#appletTempMsgDiv").hide();
                $("#appletCardDiv").show();
                $("#appletRemarkDiv").hide();
                break;
        }
    };

    return {
        init: function () {
            handleForm();
            var type = $("#WeAppType").val();
            if (type == "1") {
                $("#WeAppID").find('option[value="-100"]').prop("selected", true);
            }

            if (!$('#ID').val()) {
            }
            else {
                var sysfId = $("#SysfunctionResID").val();
                sysf.resIDList.push(sysfId);
                PQRSceneEditWe.select();
                
            }
            
            
            sysf.load();
            cssFix();
            //validate();
            locationDisplay($("#business-type").val());
            getTips($("#business-type").val());
            $("#selAppletMsgType").change(function () {
                appletMsgTypeChange();
            });
            //if (!$('#ID').val() && $("#selAppletMsgType").val() == "3") {
            //    $("#sample").html("1");
            //}
            appletMsgTypeChange();
        },
        select: select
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
                alert("投放点'" + d[i].Location + "'有重复");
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
            alert("投放点'" + v + "'有重复");
            return false;
        }
        return true;
    }
}

$(document).ready(function () {

    $("#Uploadify").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "",

            'fileType': [
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/vnd.ms-excel"
            ],
            'width': 120,
            'height': 45,
            'removeCompleted': true,
            'uploadScript': '/api/mp/PQRCode/UploadV2', 
            'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
            'onProgress': function () {
            },
            'onError': function () {
                if (arguments[0] == "FORBIDDEN_FILE_TYPE") {
                    alert("上传的文件格式有误");
                } else {
                    alert("请使用正确的模板文件");
                }
            },

            'onUploadComplete': function (file, data) {
                if (data != null) {
                    $('#divError').html("");
                    $('#divError').hide();
                    data = JSON.parse(data);
                    if (data.IsSuccess) {
                        if (data.err) {
                            alert("部分上传成功,请看下面的提示", 2, 1, closeDialog());
                            $('#divError').html(data.err);
                            $('#divError').show();
                        } else {
                            ipt_box.importPicked(data.data, "#temp_data");
                            $('#divError').html("全部上传成功");

                            setTimeout(function () { $("#BatchInportModal").modal('hide') }, 1000);
                        }
                    } else {
                        alert("上传失败,请看下面的提示", 2, 1, closeDialog());
                        $('#divError').html(data.err);
                        $('#divError').show();
                    }
                }
            }
        });
    $('#Uploadify-button').removeClass('uploadify-button');

    var getbtn = $('#getTemplateInfo');
    getbtn.on('click', function () {
        getBtnClicked();
    });
    var sceneId = Tools.GetParam("sceneId");
    if (sceneId != "" && sceneId != null && sceneId != "undifined") {
        if ($("#selAppletMsgType").val() == "1") {
            getTemplateMessage();//编辑时获取模板信息
        }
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

function getTemplateMessage() {
    var form = $('#formInfo');
    App.blockUI(form, false);
    var sceneId = Tools.GetParam("sceneId");
    $.ajax({
        type: 'post',
        data: {
            sceneId: sceneId,
        },
        url: '/api/mp/PQRCode/getTemplateMessage',
        success: function (res) {
            if (res.m === 1) {
                var html = $('#we_template').html();
                var s = nunjucks.renderString(html, { opts: res.result });
                $("#wechatInfoContainer").html(s)
                App.unblockUI(form);
                $("input[name='pickColor']").colorpicker({
                    format: 'hex'
                });
                $("input[name='pickColor']").blur(function () {
                    $(this).siblings("span").css("background-color", $(this).val());
                }).click(function () {
                    $(this).siblings("span").css("background-color", $(this).val());
                });  
            }
        },
        error: function () {
            App.unblockUI(form);
            App.showTips('获取模板信息失败，请重试!');
        }
    });
}

function getBtnClicked() {
    var form = $('#formInfo');
    var appId = $("#wechatTemplateId").val();
    if (appId == "") {
        return;
    }
    var mallID = $("#MallID").val();
    App.blockUI(form, false);
    $.ajax({
        type: 'post',
        data: {
            mallId: mallID,
            appId: appId,
        },
        url: '/api/mp/PQRCode/WechatTemplateInfo',
        success: function (res) {
            if (res.m === 1) {
                var html = $('#we_template').html();
                var s = nunjucks.renderString(html, { opts: res.result });
                $("#wechatInfoContainer").html(s)
                App.unblockUI(form);
                $("input[name='pickColor']").colorpicker({
                    format: 'hex'
                });
                $("input[name='pickColor']").blur(function () {
                    $(this).siblings("span").css("background-color", $(this).val());
                }).click(function () {
                    $(this).siblings("span").css("background-color", $(this).val());
                });
            } else {
                App.unblockUI(form);
                App.showTips(res.e);
            }
        },
        error: function () {
            App.unblockUI(form);
            App.showTips('获取模板信息失败，请重试!');
        }
    });
}