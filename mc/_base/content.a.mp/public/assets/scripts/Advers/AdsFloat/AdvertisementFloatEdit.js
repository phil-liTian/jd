var Edit = function () {

    var form = $("#formEdit");
    var fp;
    var hasColose

    var handleForm = function () {
        form = $("#formEdit");
        $('.article-switch').bootstrapSwitch();
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span',
            errorClass: 'help-block',
            focusInvalid: false,
            ignore: '.mc-sysfunction-root *',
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
            invalidHandler: function (event, validator) {
                success.hide();
                error.show();
            },
            highlight: function (element) {
                $(element).parents('.col-md-9').parent().addClass('has-error');
            },
            unhighlight: function (element) {
                $(element).parents('.col-md-9').parent().removeClass('has-error');
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error');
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
            },1);
            $(this).parent().parent().find("input").val("");
        });
        
        $('#refPage').change(function () {
            setRefPage();
        });
        
        $('.btn-primary').click(function () {
            save();
        });
        
        var showTemFlag = true;
        $('#divSwiper').on('shown.bs.modal', function () {
            if (showTemFlag) {
                showTemFlag = false;
                var mySwiper = new Swiper('.swiper-container', {
                    prevButton: '.swiper-button-prev',
                    nextButton: '.swiper-button-next',
                    onSlideChangeEnd: function (swiper) {
                        activeIndex = swiper.activeIndex;
                    }
                });
            }
        });
        
        var activeIndex = 0;
        $('.swiper-toolsbar').click(function () {
            var imgUrl = Menu.siteUrl + "/assets/img/float_" + (activeIndex + 1) + ".png";
            DownLoadIMG(imgUrl);
        });

        jQuery.validator.addMethod("checkEndTime", function (value, element) {
            var bt = $("#startTime").val();
            var et = $('#endTime').val();
            return bt < et;
        }, "展示结束时间必须大于开始时间");

        $("#HasCloseBtn").change(function () {
            if ($(this).is(':checked')) {
                $(this).val("1");
                $(".closeADS").show();
            }
            else {
                $(this).val("0");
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
            h2 = h2 == null ? 0 : h2;
            if ($(this).val() == "2") {
                $(".positionADS").css({ "top": "" + (568 - h2) + "px" });
            }
        });
        
        $("#chkArticle2").click(function () {
            var h2 = $(".positionADS img").height();
            h2 = h2 == null ? 0 : h2;
            if ($(this).val() == "1") {
                $(".positionADS").css({ "top": "0px" });
            }
        });

        $(':radio[name="DisPlayType"]').change(function () {
            var displayType = $(this).val();
            setDisplayType(displayType);
        });
    }
    
    var handleUploadify = function () {
        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750 || ph > 700) {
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
                            $(".positionADS").css({ "top": "" + (568 - Math.floor(h0)) + "px" });
                        } else {
                            $(".positionADS").css({ "top": "0px" });
                        }
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }
    
    var delPhoto = function () {
        var defaultSrc = App.FullDefaultSrc
        $("#imgPhoto").attr("src", defaultSrc).attr("defaultsrc", defaultSrc);
        $("#photo").val("");
        $('.maskADS').hide();
    }
    
    var setTempMaskImage = function () {
        var src = $("#imgPhoto").attr("src");
        $('.maskADS img').attr('src', src);
        $('.maskADS').show();
    }
    
    var setRefPage = function () {
        $('#refPageID').val($('#refPage').val());
        $('#pageName').val($('#refPage').find('option:selected').text());
    }
    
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
            data.HasCloseBtn = $("#HasCloseBtn").is(':checked');
            
            var refLink = $("input[name='mc-sysfunction-cmstype0']:checked").val();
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
                url: "/api/content/advers/advertisementFloatDoEdit",
                type: "POST",
                contentType: 'application/json',
                data: JSON.stringify(postData),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res?.d?.bizCode == 1) {
                        App.showTips("保存成功", 1500, function () {
                            window.location.href = "/a/content/Advers/AdsFloat/AdvertisementFloatList?groupID=7&mallID=" + Menu.mallID;
                        });
                    }
                    else {
                        App.showTips(res?.d?.msg || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    
    var sysf = {
        resIDList: [],
        isUpdateSysRes: true,
        NaviRightSysfunctionRes: null,
        
        load: function (callback) {
            $(".sysfunction").commonSysfunction({
                domain: Menu.$SiteDomain2,
                mallID: Menu.mallID,
                isEdit: $("#id").val() > 0,
                resList: [],
                resIDList: sysf.resIDList,
                showMiniOption: true,
                showNoOption: true,
                onChange: function () {
                    if (sysf.isUpdateSysRes) {
                        sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();
                    }
                }
            });
        },
        
        valid: function () {
            sysf.set();
            if (sysf.NaviRightSysfunctionRes == null) {
                App.showTips("请设置跳转链接");
                return false;
            }
            if (sysf.NaviRightSysfunctionRes.success == false) {
                App.showTips("导航自定义按钮：" + sysf.NaviRightSysfunctionRes.err);
                return false;
            }
            return true;
        },
        
        get: function () {
            return sysf.NaviRightSysfunctionRes;
        },
        
        set: function () {
            sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();
        },
        
        remove: function () {
            sysf.NaviRightSysfunctionRes = null;
        }
    }

    var setDisplayType = function (disPlayType) {
        if (disPlayType == 1) {
            $(".normalDisplay").show();
            $(".highDisplay").hide();
        } else {
            $(".normalDisplay").hide();
            $(".highDisplay").show();
        }
    }
    
    var addCoreContent = function () {
        $("#divShowCore").modal('show');
    };
    
    var getPayMessage = function () {
        window.addEventListener("message", e => {
            let { type, fromSource } = e.data;
            if (type == "mp-paymessage") {
                let { resResult, titledata } = fromSource;
                if (titledata && titledata.BusiTypeName != "" && titledata.SceneName != "") {
                    $("#hxCoreTitle2").html(`<span style="color: rgb(48, 48, 48); font-weight: bold;">页面管理 浮动广告</span> <text style="font-weight: normal;color: rgb(96, 98, 102);">${$("#ID").val() == "0" ? "" : $("#ID").val() || ""}</text>`);
                }

                var res = e.data.fromSource.resResult;
                if (res.m == 1) {
                    var commpageID = res.d.ID;
                    $("#Hid_CommpageID").val(commpageID);
                    $("#divShowCore").modal('hide');
                    var framUrl = $("#Hid_Commpage").val() + "?mallID=" + Menu.mallID + "&SceneID=" + $("#Hid_Commpage_SceneID").val() + "&BusiType=" + $("#Hid_Commpage_BusiType").val() + "&ID=" + commpageID;
                    if ($("#ID").val() != "" && $("#ID").val() != "0") {
                        framUrl += "&BusinessID=" + $("#ID").val();
                    }
                    $("#iframeCore").attr("src", framUrl);
                }
            }
            if (type == "mp-paypoststart") {
                $("#btnCoreConfirm").prop("disabled", false);
            }
            if (type == "mp-paypostend") {
                $("#btnCoreConfirm").prop("disabled", false);
            }
        });
    };
    
    var confirmPayHandle = function () {
        document.getElementById("iframeCore").contentWindow.postMessage(
            {
                type: "mp-wantmessage"
            },
            "*"
        );
    };
    const pageData = {
        mallID: Menu.mallID,
        adsFloat: {
            ID: 0,
            Title: '',
            Environment: '1,2,3',
            RefPageID: 0,
            RefPage: '',
            PageName: '',
            DisPlayType: 1,
            UserGroup: 0,
            Trigger: 0,
            StartTime: '',
            EndTime: '',
            FixedPosition: 2,
            HasCloseBtn: true,
            Photo: '',
            SysfunctionResID: '',
            CommpageID: '',
            Rank: 0,
            Status: 0,
            src: App.FullDefaultSrc,
            defaultSrc: App.FullDefaultSrc
        },
        pageLocations: [],
        commPageUrl: ''
    }
    var container = document.getElementById('adfe-actions');
    var template = document.getElementById('adfe-actions-template').innerHTML;
    var getEdit = function() {
        return new Promise((resolve, reject) => {
            $.ajax({
                url: "/api/content/advers/advertisementFloatEdit",
                type: "GET",
                data: {
                    mallID: Number(Menu.mallID),
                    id: Tools.GetParam("id") || 0
                },
                success: function (res) {
                    if(res?.d?.data) {
                        pageData.pageLocations = res.d.data.pageLocations;
                        pageData.commPageUrl = res.d.data.commPageUrl
                        if(res.d.data.adsFloat) {
                            pageData.adsFloat = res.d.data.adsFloat;
                            fp = pageData.adsFloat.FixedPosition;
                            hasColose = pageData.adsFloat.HasCloseBtn;
                            if(pageData.adsFloat?.Photo) {
                                pageData.adsFloat.src = Menu.GetImageUrl(pageData.adsFloat.Photo, 320, 320)
                            }
                        }
                        container.innerHTML = nunjucks.renderString(template, pageData);
                        const id = Tools.GetParam("id") || 0
                        $('#ID').val(id);
                        if (pageData.commPageUrl) {
                            try {
                                var _commUrl = new URL(pageData.commPageUrl);
                                var _commBase = _commUrl.origin + _commUrl.pathname;
                                $('#Hid_Commpage').val(_commBase);
                                $('#Hid_CommpageID').val(_commUrl.searchParams.get('ID') || '');
                                $('#Hid_Commpage_SceneID').val(_commUrl.searchParams.get('SceneID') || '');
                                $('#Hid_Commpage_BusiType').val(_commUrl.searchParams.get('BusiType') || '');
                            } catch (e) { }
                        }
                        $('#iframeCore').attr('src', pageData.commPageUrl);
                        $("#imgPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
                        App.initUniform();
                        resolve();
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.initUniform();
                    resolve();
                },
            });
        })
    }

    return {
        init: async function () {
            await getEdit()
            handleForm();
            handleUploadify();

            if (!Tools.GetParam("id")) {
                setRefPage();
            }
            else {
                
                setTempMaskImage();
                var sysfId = $("#sysfunctionResID").val();
                sysf.resIDList.push(sysfId || pageData.adsFloat.SysfunctionResID);
                
                App.imgLoad($("#imgPhoto").attr("src"), function (pw, ph) {
                    var h0 = (320 * ph) / pw;

                    if (fp == "2") {
                        $(".positionADS").css({ "top": "" + (568 - Math.floor(h0)) + "px" });
                    } else {
                        $(".positionADS").css({ "top": "0px" });
                    }
                });
            }
            
            var displayType = $("input[name='DisPlayType']:checked").val();
            getPayMessage();
            setDisplayType(displayType);
            sysf.load();
        },
        delPhoto: delPhoto,
        addCoreContent: addCoreContent,
        getPayMessage: getPayMessage,
        confirmPayHandle: confirmPayHandle,
    };
}();

function DownLoadIMG(src) {
    var $a = $("<a></a>").attr("href", src).attr("download", src);
    $a[0].click();
}