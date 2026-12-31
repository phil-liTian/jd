var Edit = function () {

    var form = $("#formEdit");

    var handleForm = function () {
        $('.article-switch').bootstrapSwitch();
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span',
            errorClass: 'help-block',
            focusInvalid: false,
            ignore: '.mc-sysfunction-root *', //跳转地址sysfunction，异步加载后不提示错误，顾改为.mc-sysfunction-root *
            rules: {
                Title: {
                    required: true,
                },
                RefPage: {
                    required: true,
                },
                StartTime: {
                    required: true,
                },
                EndTime: {
                    required: true,
                    checkEndTime: true,
                },
                Photo: {
                    required: true,
                },
                Rank: {
                    digits: true,
                }
            },
            messages: {
                Title: {
                    required: "请输入广告标题",
                },
                RefPage: {
                    required: "请选择展示位置",
                },
                StartTime: {
                    required: "请选择展示开始时间",
                },
                EndTime: {
                    required: "请选择展示结束时间",
                    checkEndTime: "结束时间必须大于开始时间",
                },
                Photo: {
                    required: "请选择广告图片",
                },
                Rank: {
                    digits: "权重为大于等于0的整数",
                }
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) {
                $(element).parents('.col-md-9').parent().addClass('has-error');
                //$(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).parents('.col-md-9').parent().removeClass('has-error');
                //$(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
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

        $(".form_datetime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
        //展示位置变更
        $('#refPage').change(function () {
            setRefPage();
        });
        //保存
        $('.btn-primary').click(function () {
            save();
        });
        //监听 modal 第一次出现之后 初始化 swiper
        var showTemFlag = true;
        $('#divSwiper').on('shown.bs.modal', function () {
      
            if (showTemFlag) {
                showTemFlag = false;
                var mySwiper = new Swiper('.swiper-container', {
                    prevButton: '.swiper-button-prev',
                    nextButton: '.swiper-button-next',
                    //切换结束时，告诉我现在是第几个slide
                    onSlideChangeEnd: function (swiper) {
                        activeIndex = swiper.activeIndex;
                    }
                });
            }
        })
        //图片索引
        var activeIndex = 0;
        //下载
        $('.swiper-toolsbar').click(function () {
            var imgUrl = Menu.siteUrl + "/assets/img/float_" + (activeIndex + 1) + ".png";
            DownLoadIMG(imgUrl);
        });

        jQuery.validator.addMethod("checkEndTime", function (value, element) {
            var bt = $("#startTime").val();
            var et = $('#endTime').val();
            return bt < et;
        }, "展示结束时间必须大于开始时间");
        //$("#removeLink").live("click", function () {
        //    console.log($("input[name='mc-sysfunction-cmstype0']:checked ").val());
        //});
        $("#HasCloseBtn").change(function () {
            if ($(this).is(':checked')) {
                // $(".isShow-IsDisplayOnList").show();
                $(this).val("1");
                $(".closeADS").show();
            }
            else {
                $(this).val("0");
                //   $(".isShow-IsDisplayOnList").hide();
                $(".closeADS").hide();
            }
        });

    
        if (hasColose != "False") {
            $(".closeADS").show();
        }
        else {
            $(".closeADS").hide();
        }


        $("#chkArticle1").click(function () {
            var h2 = $(".positionADS img").height();
            h2 == null ? 0 : h2;
            if ($(this).val() == "2")
            {
                $(".positionADS").css({ "top": "" + (568 - h2) + "px" })
              
            }

        })
        $("#chkArticle2").click(function () {
            var h2 = $(".positionADS img").height();
            h2 == null ? 0 : h2;
            if ($(this).val() == "1") {
                $(".positionADS").css({ "top": "0px" })
            }

        })

        $(':radio[name="DisPlayType"]').change(function () {
            var displayType = $(this).val();
            setDisplayType(displayType);
        });


    }
    //上传图片
    var handleUploadify = function () {
        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750 || ph > 700) { // 
                            App.showTips('图片尺寸不符!');
                            return;
                        }
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1);
                        $("#imgPhoto").attr("src", src);
                        $("#photo").val(App.img_folder + "/" + resJSON.filePath);
                        setTempMaskImage();
                        $('#photo').next().text('');
                        var h3 = $(".positionADS img").height();
                        var h0 = (320 * ph) / 750;

                        if ($("#chkArticle1").is(':checked')) {
                            $(".positionADS").css({ "top": "" + (568 - Math.floor(h0) ) + "px" })
                        } else {
                            $(".positionADS").css({ "top": "0px" })
                        }
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }
    //删除图片
    var delPhoto = function () {
        $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.DefaultSrc).attr("defaultsrc", App.ImgBaseURL + "/" + App.DefaultSrc);
        $("#photo").val("");
        $('.maskADS').hide();
    }
    //设置左侧遮罩图片
    var setTempMaskImage = function () {
        var src = $("#imgPhoto").attr("src");
        $('.maskADS img').attr('src', src);
        $('.maskADS').show();
    }
    //设置展示位置默认值
    var setRefPage = function () {
        $('#refPageID').val($('#refPage').val());
        $('#pageName').val($('#refPage').find('option:selected').text());
    }
    //保存
    var save = function () {
        if (form.validate().form()) {
            var data = form.serializeObject();
            if (data.DisPlayType == 1) {
                if (!data.UserGroup) {
                    App.showTips("请选择适用人群");
                    return;
                }
                if (!data.Trigger) {
                    App.showTips("请选择触发条件");
                    return;
                }
            }
            data.HasCloseBtn = $("#HasCloseBtn").is(':checked');// $("#HasCloseBtn").val()=="1"?true:false;
            var refLink = $("input[name='mc-sysfunction-cmstype0']:checked ").val();
            if (refLink == 0) {
                sysf.remove();
            }
            else {
                if (!sysf.valid())
                    return false;
            }
            var funcContent = sysf.get();

            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);
            data.SysfunctionResText = funcContent != null ? funcContent.ResDesc : "";
            if (data.DisPlayType == 2) {
                data.UserGroup = 0;
                data.Trigger = 0;
                data.CommpageID = $("#Hid_CommpageID").val();
                if (!data.CommpageID) {
                    App.showTips("请添加高级设置");
                    return;
                }
            }
            var postData = {
                formData: JSON.stringify(data),
                sysfunctionData: funcContent != null ? JSON.stringify(funcContent) : null,

            };

            $.ajax({
                url: "/Advers/AdsFloat/AdvertisementFloatDoEdit",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips("保存成功", 1500, function () {
                            //window.location.reload();
                            window.location.href = "/Advers/AdsFloat/AdvertisementFloatList?groupID=7&mallID=" + $("#mallID").val();
                            //location.href = history.go(-1);
                        });
                    }
                    else {
                        App.showTips(res.message || res.err || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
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
                domain: siteDomain_MP,//MP后台的域名mp-t.mallcoo.cn
                mallID: $("#mallID").val(),//MallID
                isEdit: $("#id").val() > 0,//新增还是编辑
                resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
                resIDList: sysf.resIDList,//资源ID列表
                showSysOption: false,
                showMiniOption: true, //显示小程序跳转
                showNoOption: true,//显示“无”选项
                onChange: function () {//操作控件时，将当前控件的操作结果记录下来
                    if (sysf.isUpdateSysRes) {//isUpdateSysRes是自定义参数，是为了在操作控件时才赋值，而在展现控件时不赋值
                        //右侧系统功能
                        sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();//获取选择结果
                        //console.log(sysf.NaviRightSysfunctionRes);
                    }
                }
            });
        },
        //验证
        valid: function () {
            sysf.set();
            //var sysfuncRes = sysf.get();
            if (sysf.NaviRightSysfunctionRes == null) {//选了系统功能或自定义链接，但是又没选完时提示
                App.showTips("请设置跳转链接");
                return false;
            } if (sysf.NaviRightSysfunctionRes.success == false) {
                App.showTips("导航自定义按钮：" + sysf.NaviRightSysfunctionRes.err);
                return false;
            }
            return true;
        },
        //取数据
        get: function () {
            return sysf.NaviRightSysfunctionRes;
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

    var setDisplayType = function (disPlayType) {
        if (disPlayType == 1) {
            $(".normalDisplay").show();
            $(".highDisplay").hide();
            if ($("#userGroup").val() == 5) {
                $("#memberCardShow").show();
            } else {
                $("#memberCardShow").hide();
            }
        } else {
            $(".normalDisplay").hide();
            $(".highDisplay").show();
            $("#memberCardShow").hide();
        }
    }
    // 显示优惠核心配置
    var addCoreContent = function () {
        $("#divShowCore").modal('show');
    };
    //监听弹框内部发送表单填写的信息
    var getPayMessage = function () {
        window.addEventListener("message", e => {
            //let { type } = e.data;
            let { type, fromSource } = e.data;
            if (type == "mp-paymessage") {
                let { resResult, titledata } = fromSource
                if (titledata && titledata.BusiTypeName != "" && titledata.SceneName != "") {
                    $("#hxCoreTitle2").html(`<span style="color: rgb(48, 48, 48); font-weight: bold;">${titledata.BusiTypeName} ${titledata.SceneName}</span> <text style="font-weight: normal;color: rgb(96, 98, 102);">${$("#ID").val() == "0" ? "" : $("#ID").val() || ""}</text>`)
                }

                this.dialogSelectPayVisible = false;
                var res = e.data.fromSource.resResult;
                if (res.m == 1) {
                    var commpageID = res.d.ID;
                    $("#Hid_CommpageID").val(commpageID);
                    $("#divShowCore").modal('hide');
                    var framUrl = $("#Hid_Commpage").val() + "?mallID=" + $("#MallID").val() + "&SceneID=" + $("#Hid_Commpage_SceneID").val() + "&BusiType=" + $("#Hid_Commpage_BusiType").val() + "&ID=" + commpageID;
                    if ($("#ID").val() != "" && $("#ID").val() != "0") {
                        framUrl += "&BusinessID=" + $("#ID").val();
                    }
                    $("#iframeCore").attr("src", framUrl);
                }
            }
            if (type == "mp-paypoststart") {
                //this.isConfirmDisabled = true;
                //保存按钮禁用
                $("#btnCoreConfirm").prop("disabled", false);
            }
            if (type == "mp-paypostend") {
                //this.isConfirmDisabled = false;
                // 保存按钮启用
            }
        });
    };
    //向弹框内部要信息
    var confirmPayHandle = function () {
        document.getElementById("iframeCore").contentWindow.postMessage(
            {
                type: "mp-wantmessage"
            },
            "*"
        );
    };
    // 
    var getMessage = function () {
        window.addEventListener("message", e => {
            this.dialogSelectInfoVisible = false;
            let { type, fromSource } = e.data;
            if (type == "mp-shopmessage") {
                console.log(fromSource, "fromSon2");
            }
        });
    };

    return {
        init: function () {
            //$('select').select2();

            handleForm();
            handleUploadify();

            if ($('#id').val() == 0) {
                setRefPage();
                //$('input[name="mc-sysfunction-cmstype0"]').eq(0).click();
            }
            else {
                setTempMaskImage();
                var sysfId = $("#sysfunctionResID").val();
    
                sysf.resIDList.push(sysfId);
                //sysf.edit();
              
                App.imgLoad($("#imgPhoto").attr("src"), function (pw, ph) {
                    // var h1 = $(".positionADS img").height();
                  //  $("#title").val(ph);

                    var h0 = (320 * ph) / pw;

                    if (fp == "2") {
                        $(".positionADS").css({ "top": "" + (568 - h0) + "px" })

                    } else {
                        $(".positionADS").css({ "top": "0px" })
                    }

                });

            }
            var displayType = $("input[name='DisPlayType']:checked ").val();
            //if (displayType == 2)
                getPayMessage();
            setDisplayType(displayType);
            sysf.load();

            //setTimeout(function () {
            //    var wu = "";
            //    var floatHtml = $("<label class=\"radio-inline\"><input id=\"removeLink\" type=\"radio\" "+wu+" name=\"mc-sysfunction-cmstype0\" value=\"3\">无</label>");
            //    //$('.radio-list').append(floatHtml);
            //    //var html = `<label class="radio-inline mc-sysfunction-cmstype-miniprogram" >
            //    //            <input type="radio" name="mc-sysfunction-cmstype0" value="3">小程序跳转
            //    //        </label>`;
            //    //$('.radio-list').append(html);
            //    if ($("#sysfunctionResID").val() == 0)
            //        $('#removeLink').attr("checked", true);
            //    $(floatHtml).on("click", function () {

            //      //  var d2 = $(this).parent().parent().parent().parent().parent().parent().find(".row");//.css({ "background": "red" })  //siblings().hide();
            //        var d2 = $(".mc-sysfunction-root").children(".row");
                 
            //      $(d2[1]).hide();
            //      $(d2[2]).hide();

            //    })


            //    //$('.radio-list').append("<label class=\"radio-inline\"><input id=\"removeLink\" type=\"radio\" name=\"mc-sysfunction-cmstype0\" value=\"3\">无跳转</label>");
            //    //if ($("#sysfunctionResID").val() == 0)
            //    //    $('#removeLink').attr("checked", true);
            //}, 500)
            //$('input[type="radio"]').iCheck({
            //    checkboxClass: 'icheckbox_minimal',
            //    radioClass: 'iradio_minimal',
            //});
        },
        //getPageLocationListData: getPageLocationListData,
        //save: save,
        //sysf:sysf,
        delPhoto: delPhoto,
        // 优惠核心
        addCoreContent: addCoreContent,
        getPayMessage: getPayMessage,
        confirmPayHandle: confirmPayHandle,
        getMessage: getMessage,
    };
}();
//下载图片
function DownLoadIMG(src) {
    var $a = $("<a></a>").attr("href", src).attr("download", src);
    $a[0].click();
}

