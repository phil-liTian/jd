var PQRSceneEdit = function () {
    var mallId = Tools.GetParam('mallID');
    console.log('mallId', mallId);
    
    var rype = $('#Rype').val()
    var form = $('#formInfo');
    var handleForm = function () {
        if (mallId == "") {
            alert("项目错误");
        }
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
            URL: {
                required: true,
                url: true
            },
            ReplyTitle: {
                required: true,
                maxlength: 64
            },

            ReplyPhoto: {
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
            URL: {
                required: "请填写跳转链接",
                url: "请填写正确格式的链接"
            },
            ReplyTitle: {
                required: "请填写回复标题",
                maxlength: $.validator.format("不要超过{0}个字.")
            },
            ReplyPhoto: {
                required: "请填写封面",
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
            }
            else {
                $(".message").hide();
                $(".miniprogram").show();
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
            var data = form.serializeObject();
            //投放点和商店二选一， 控制其是否必填
            if ($("#location_shop").is(":visible") && $("#location_list").is(":hidden")) {
                $("#ShopLocation").rules("add", "mustSelectShop");
                $("#InputLocation").rules("remove", "mustInputLocation");
            } else {
                $("#InputLocation").rules("add", "mustInputLocation");
                $("#ShopLocation").rules("remove", "mustSelectShop");
            }
            if ($("#message").is(":visible") && $("#miniprogram").is(":hidden")) {
                if (data.ReplyType == "2") {
                    $("#ReplyTitle").rules("add", "required");
                    $("#Logo").rules("add", "required");
                }
                else {
                    $("#ReplyTitle").rules("remove", "required");
                    $("#Logo").rules("remove", "required");
                }
                $("#WeAppID").removeClass("required");
            }
            else {
                $("#ReplyTitle").rules("remove", "required");
                $("#Logo").rules("remove", "required");
                $("#WeAppID").addClass("required");
            }
            if (form.validate().form()) {
                if (data.OpenModeType == 1) {
                    var vs = $('#WeAppID  option:selected').val();
                    if (vs != "-100" && !sysf.valid()) {
                        App.unblockUI(pageContent);
                        return false;
                    }
                    if (vs == "-100" && !$("#ThirdAppID").val()) {
                        App.showTips("请输入appid");
                        App.unblockUI(pageContent);
                        return false;
                    }
                    if (vs == "-100" && !$("#weURL").val()) {
                        App.showTips("请输入跳转链接");
                        App.unblockUI(pageContent);
                        return false;
                    }
                    data.URL = data.weURL;
                }
                else {

                    if (data.ReplyType == "3" && (data.ArticleRefID == "-999" || data.ArticleRefID <= 0)) {
                        alert("请选择回复素材");
                        return;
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
                var postData = {
                    postData: encodeURIComponent(JSON.stringify(data)),
                    locationData: locationList.map(function (item) {
                        return { id: item.ID, location: item.Location };
                    }),
                    sysfunctionData: sysf.NaviRightSysfunctionRes != null ? JSON.stringify(sysf.NaviRightSysfunctionRes) : null,
                    ThirdAppID: $("#ThirdAppID").val()
                }; $.ajax({
                    url: "/api/mp/PQRCode/SavePQRSceneV3",
                    type: "POST",
                    data: JSON.stringify(postData),
                    contentType: 'application/json',
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.m === 1) {
                            App.showTips('保存成功');
                            window.location.href = "/a/mp/PQR/PQRCode/PQRSceneList?mallID=" + $("#MallID").val() + "&groupID=1" + "&its=" + $("#BusinessType").val()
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
        if (rype == "" || rype == "Null" || rype=="0") {
            isShowReply(2);
        }
        else {

            isShowReply(rype);
        }

        $("#AddMaterial").bind("click", addMaterial);
        $("#ReplyType").bind("change", replyType);

        console.log('a===>', $("#ReplyType").val());
        
        if ($("#ReplyType").val()=="3")
        {
            getArticle(articleRefID);
        }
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
        if ($("#miniprogram").is(":visible") && $("#message").is(":hidden")) {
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
    }
    jQuery.validator.addMethod("mustInputLocation", function (value, element) {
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
                    if (resJSON.fileSize / (1024 * 1024) > 1) {
                        window.alert("请上传小于1MB 以内的图片");
                        return false;
                    }
                    App.imgLoad(upUrl, function (pw, ph) {                       
                        if (pw > 500 || ph > 500) {
                            window.alert("请上传宽、高不超过500PX，大小在 1MB 以内的图片.建议尺寸200PX*200PX的图片");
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
        $("#ArticleModal").attr("src", "/Weixin/ArticleTemplateModal/?mallID=" + mallId)
    }
    console.log(' App.currentDomainUrl',  App.currentDomainUrl);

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
                // domain: App.currentDomainUrl,
                domain: App.currentDomainUrl ? App.currentDomainUrl.replace(/\/$/, '') : App.currentDomainUrl,
                mallID: Tools.GetParam("mallID"),//MallID
                isEdit: !!$("#ID").val(),//新增还是编辑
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
        $(".sysfunction .radio-inline").css("margin-left", "20px").css("margin-right", "20px");
        $(".sysfunction input[type = 'radio']").css("margin-top", "2px");
        $(".mc-sysfunction-funtionurl").attr("placeholder", "输入该小程序对应的H5页面路径即可（仅支持https）");
        $(".mc-sysfunction-funtionurl").parent().css("padding-right", "0px");
    }

    var replyType = function () {
        var d = $(this).val();
        console.log('d', d);
        
        isShowReply(d);
    }

    var isShowReply = function (type) {
        if (type == 3) {
            $("#isRichText").hide();
            $("#isMultRichText").show();
            //  vali(ruleList2, messageList2);
            if (JSON.stringify($("#ReplyTitle").rules()) != "{}") {
                $("#ReplyTitle").rules("remove", "required");
                $("#ReplyTitle").rules("remove", "maxlength");
            }
            if (JSON.stringify($("#Logo").rules()) != "{}") {
                $("#Logo").rules("remove", "required");
            }
            if (JSON.stringify($("#URL").rules()) != "{}") {
                $("#URL").rules("remove", "required");
                $("#URL").rules("remove", "url");
            }

            $("#ReplyTitle").val("多图文");
            $("#Logo").val("");
            $("#URL").val("");
            $("#name").val("");
            $("#Remarks").val("");

            $("#rowSva").css({ "margin-left": "200px" });

        }
        if (type == 2) {

            $("#ArticleRefID").val("-999");

            $("#isRichText").show();
            $("#isMultRichText").hide();
            $("#multRichTextContent").hide();
            //  vali(ruleList, messageList);
          
            if (JSON.stringify($("#ReplyTitle").rules()) == "{}") {
              $("#ReplyTitle").rules("add", { required: true, maxlength: 64 });
            }
            if (JSON.stringify($("#Logo").rules()) == "{}") {
                $("#Logo").rules("add", "required");
            }
            if (JSON.stringify($("#URL").rules()) == "{}") {
                $("#URL").rules("add", "required");
                $("#URL").rules("add", "url");
            }
          
            $("#rowSva").css({ "margin-left": "320px" });

        }
    

    }

    var getArticle = function (id) {
        var url = "/api/mp/weixin/DoArticleTemplateGet";
        $.ajax({
            type: "POST",
            // dataType: 'json',
            // data: { "id": id },
            contentType: "application/json",
            data: JSON.stringify({ "id": id }),
            url: url,
            success: function (res) {
                var model = res.d.data;
                console.log(model);
                if (model) {
                    var htmlStr = '<div class="weixinItem" data-refid=' + id + '><div class="picks_container"><ul class="editList">';
                    for (var key in model.ArticleList) {
                        htmlStr += '<li><div class="first editModel"><div class="photo"><img src="'
                                    + formatImgUrl(model.ArticleList[key].Thumb)
                                    + '"></div><h4 data-category="" data-type="" data-refid class="photo_bottom">'
                                    + model.ArticleList[key].Title
                                    + '</h4><input type="hidden" name="hidWebImg" value="" autocomplete="off"></div></li>';
                    }

                    htmlStr += '</ul></div></div>';
                    // $("#Keyword").attr("data-refid", id);
                    $("#multRichTextContent").show();
                    $("#showMultRich").html($(htmlStr));
                }
            },
            error: function (res) {

            }
        });
    }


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
                console.log('sysfId', sysfId);
                
                sysf.resIDList.push(sysfId);
                PQRSceneEdit.select();

            }
            sysf.load();
            cssFix();
            handleUploadify();

            locationDisplay($("#business-type").val());
            getTips($("#business-type").val());
        },
        getArticle: getArticle,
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
            'fileObjName': 'fileData',
            'uploadScript': Menu.siteUrl+"api/mp/PQRCode/UploadV2",
            'onUpload': function () {
                $('#Uploadify').data('uploadifive').settings.formData = {
                    'mallId': Tools.GetParam('mallID')
                };
            },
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
//提供iframe中保存选中图文消息ID
function setTemplateId(id) {
    //debugger;
    if (id == undefined || id=="")
    {
        return;
    }
    $("#ArticleRefID").val(id);
    $("#htmlModal").modal("hide");
    PQRSceneEdit.getArticle(id);
}


//提供iframe中取消图文消息
function cancleTemplateId() {
    $("#htmlModal").modal("hide");
}

//提供iframe中编辑多图文
function editArticleHref() {
    $("#ArticleModal").attr("src", "/Weixin/ArticleTemplateEdit?mallID=" + mallId + "&isFromMenuEdit=true&isBack=true");
}

function gotoArticleModal() {
    $("#ArticleModal").attr("src", "/Weixin/ArticleTemplateModal/?mallID=" + mallId);
}

