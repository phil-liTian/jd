
var Edit = function () {

    var form = $("#formEdit");

    var handleForm = function () {
        form = $("#formEdit");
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
                    required: "请选择遮罩图片",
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
        $('#btn_RemoveItemPhoto').click(function () {
            $("#img_ItemPhoto").attr("src", App.FullDefaultSrc);
            $("#hi_ItemPhoto").val('');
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
        $('#userGroup').click(function () {
            if ($("#userGroup").val() == 5) {
                $("#memberCardShow").show();
            } else {
                $("#memberCardShow").hide();
            }
        });
        upDowmScrollPicRow("table_ScrollPic");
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
            var imgUrl = Menu.siteUrl + "/assets/img/temui_" + (activeIndex + 1) + ".png";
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
        $(':radio[name="DisPlayType"]').on('change', function () {
            var displayType = this.value;
            setDisplayType(displayType);
        });

    }
    //上传图片
    var handleUploadify = function () {
        $("#img_ItemPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_ItemPhoto", "上传", 56, 25, "div_QueueForUploadify_ItemPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    var imgSrc;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750 || ph > 800) {
                            window.alert("请上传宽度固定为750像素，高度不超过800像素的图片");
                            return false;
                        }
                        imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 390, 60);
                        $("#img_ItemPhoto").attr("src", imgSrc);
                        $("#hi_ItemPhoto").val(App.img_folder + "/" + resJSON.filePath);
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
        $("#img_ItemPhoto").attr("src", App.FullDefaultSrc);
        $("#hi_ItemPhoto").val('');
    }
    //设置左侧遮罩图片
    var setTempMaskImage = function () {
        var src = $("#table_ScrollPic").find("img").eq(0).data("src");

        var imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(src, 390, 60);
        //var src = $("#table_ScrollPic").find("img")[0].src;
        $('.maskADS img').attr('src', imgSrc);
        $('.maskADS').show();
    }
    //设置展示位置默认值
    var setRefPage = function () {
        $('#refPageID').val($('#refPage').val());
        $('#pageName').val($('#refPage').find('option:selected').text());
        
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


    var confirmScrollPic = function () {
        var item = $("#formScrollPic").serializeObject();

        // 图片 
        if ((item.Picture == "" || item.Picture == null)) {
            App.showTips("滚屏图片必填一张");
            return;
        }

        var refLink = $("input[name='mc-sysfunction-cmstype0']:checked ").val();
        if (refLink == 0) {
            sysf.remove();
        }
        else {
            if (!sysf.valid())
                return false;
        }
        var funcContent = sysf.get();
        if (funcContent != null) {
            funcContent.ID = $("#sysfunctionResID").val();
        }
        var postData = {
            sysfunctionData: funcContent != null ? JSON.stringify(funcContent) : null,
        };

        $.ajax({
            url: "/api/content/advers/saveSysfunction",
            type: "POST",
            async: false,//同步
            data: postData,
            success: function (res) {
                if (res?.d?.bizCode === 1) {
                    $("#sysfunctionResID").val(res.d.data);
                    item.SysfunctionResID = res.d.data;
                }
                else if(res?.d) {
                    App.showTips(res.d.msg || '操作失败');
                    return;
                }
            },
            error: function () {
                App.showTips('操作失败，请重试！');
                return;
            }
        });
        if (!!sysf.get()) {
            item.ResDesc = sysf.get().ResDesc;
        }

        var template = $("#scrollPic_Template").html();
        // 判断已存在数量
        var _Num = $("#table_ScrollPic tbody tr").length + 1;
        if (item.PicRowID != "" && item.PicRowID != null && item.PicRowID > 0) {
            _Num = item.PicRowID;
        }
        var html = new EJS({ text: template }).render({ data: item, num: _Num });

        if (item.PicRowID != "" && item.PicRowID != null && item.PicRowID > 0)//编辑
        {
            var $currRow = $("#table_ScrollPic tbody tr:eq(" + (item.PicRowID - 1) + ")");
            $currRow.after($(html));
            $currRow.remove();
        }
        else {
            $("#table_ScrollPic tbody").append($(html)[0]);
        }
        upDowmScrollPicRow("table_ScrollPic");

        $("#divScrollPic").modal("hide");
    }

    var upDowmScrollPicRow = function (tableId) {
        var allTrs = $("#" + tableId + " tbody").find("tr");
        // 重置tr上移下移动状态
        if (allTrs.length > 1) {
            // 全部置为可移动
            allTrs.find("td[data-name='UpDownIcon'] a").removeAttr("disabled");
            var firstTr = $("#" + tableId + " tbody").find("tr:first");
            firstTr.find("td[data-name='UpDownIcon'] a:first").attr("disabled", "disabled");
            var lastTr = $("#" + tableId + " tbody").find("tr:last");
            lastTr.find("td[data-name='UpDownIcon'] a:last").attr("disabled", "disabled");
        }
    }

    var moveUpSrollPic = function (target, type) {
        var $tr = $(target).parents("tr");
        if ($tr.index() != 0) {
            $tr.fadeOut().fadeIn();
            var currRowNum = $tr.find("td:first").text();
            $tr.find("td:first").text($tr.prev().find("td:first").text());
            $tr.prev().find("td:first").text(currRowNum);
            $tr.prev().before($tr);

        }
        // 重置上移下移状态
        upDowmScrollPicRow(type == 1 ? "table_ScrollPic" : "divPluginType_table");
    }

    var addScrollPic = function () {
        if ($("#table_ScrollPic tbody tr").length >= 5) {
            App.showTips("添加失败，最多5张滚屏图片");
            return;
        }
        sysf.remove();
        $("#divScrollPic input[type='text']").val("");

        $("input[name='PicRowID']").val("");
        $("input[name='PRowID']").val("");
        $("#img_ItemPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        $("#img_Item1Photo").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);

        $("#sysfunctionResID").val(0);

        $(".sysfunction").emptyCommonSysfunction();
        
        // 初始化 sysfunction 组件
        sysf.load();

        $("#divScrollPic").modal("show");
    }

    var editSrollPic = function (target) {
        sysf.remove();
        //初始赋空
        //$("#formScrollPic").find("input").val("");
        $("#img_ItemPhoto").attr("defaultsrc", "");

        var $tr = $(target).parents("tr");
        $("input[name='PicRowID']").val($tr.find("td:eq(0)").text());
        $("input[name='PRowID']").val($tr.find("td:eq(0)").data("id"));
        $("input[name='Title']").val($tr.find("td:eq(2)").find("span").text());

        $("#img_ItemPhoto").attr("defaultsrc", $tr.find("td:eq(1)").find("img").attr("src")).attr("src", $tr.find("td:eq(1)").find("img").attr("src"));
        $("input[name='Picture']").val($tr.find("td:eq(1)").find("img").data("src"));
        $("#sysfunctionResID").val($tr.find("td:eq(3)").attr("title"));

        var sysfId = parseInt(!$("#sysfunctionResID").val() ? 0 : $("#sysfunctionResID").val());
        
        // 先初始化 sysfunction 组件
        sysf.load();
        
        // 然后设置已有数据
        setTimeout(function() {
            $(".sysfunction").setCommonSysfunction(0, null, sysfId);
        }, 100);

        $("#divScrollPic").modal("show");
    }

    var moveDownSrollPic = function (target, type) {
        var $tr = $(target).parents("tr");
        $tr.fadeOut().fadeIn();
        var currRowNum = $tr.find("td:first").text();
        $tr.find("td:first").text($tr.next().find("td:first").text());
        $tr.next().find("td:first").text(currRowNum);
        $tr.next().after($tr);
        // 重置上移下移状态
        upDowmScrollPicRow(type == 1 ? "table_ScrollPic" : "divPluginType_table");
    }

    var refreshTable = function (tableId) {
        var allTrs = $("#" + tableId + " tbody").find("tr");
        if (allTrs.length > 0) {
            allTrs.each(function (index, item) {
                $(item).find("td:first").text((index + 1));
            });
        }
        upDowmScrollPicRow(tableId);
    }

    var delSrollPic = function (target) {
        $(target).parents("tr").remove();
        refreshTable("table_ScrollPic");
    }

    //保存
    var save = function () {
        if (form.validate().form()) {
            var data = form.serializeObject();
            if (data.DisPlayType == 1  ) {
                if (!data.UserGroup) {
                    App.showTips("请选择适用人群");
                    return;
                }
                if (!data.Trigger) {
                    App.showTips("请选择触发条件");
                    return;
                }
                if ( data.UserGroup == 5 && !data.CardID) {
                    App.showTips("请选择会员卡等级");
                    return;
                }
            }

            
            data.CardName = $("#cardLevel option:selected").text();
            // 滚屏图片
            var scrollpics = $("#table_ScrollPic tbody tr");
            var scrollList = [];
            if (scrollpics.length > 0) {
                scrollpics.each(function (index, item) {
                    if ($(item).find("img").length > 0) {
                        $(item).find("img").each(function (index, item1) {

                        })
                    }
                    scrollList.push({
                        ID: $(item).find("td:eq(0)").data("id"),
                        Sort: $(item).find("td:eq(0)").text(),
                        Picture: $($(item).find("img")[0]).data("src"),
                        Title: $(item).find("td:eq(2) span").text(),
                        SysfunctionResID: $(item).find("td:eq(3)").attr("title"),
                        ResDesc: $(item).find("td:eq(4)").attr("title")
                    });
                });
            } else {
                App.showTips("请添加遮罩图片");
                return;
            }

            data.ScrollPictureList = scrollList;
            data.Title = data.Mtitle;
            //var refLink = $("input[name='mc-sysfunction-cmstype0']:checked ").val();
            //if (refLink == 0) {
            //    sysf.remove();
            //}
            //else {
            //    if (!sysf.valid())
            //        return false;
            //}
            //var funcContent = sysf.get();
            if (data.DisPlayType == 2) {
                data.UserGroup = 0;
                data.Trigger = 0;
                data.CommpageID = $("#Hid_CommpageID").val();
                if (!data.CommpageID) {
                    App.showTips("请添加高级设置");
                    return;
                }
            }

            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            data.MallID = Menu.mallID

            var postData = {
                adsMaskRequest: data,
                sysfunctionResRequest: {}
                //sysfunctionData: funcContent != null ? JSON.stringify(funcContent) : null,
            };
            let url = "/api/content/advers/advertisementMaskDoEdit"
            $.ajax({
                url: url,
                type: "POST",
                contentType: 'application/json',
                data: JSON.stringify(postData),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res?.d?.bizCode == 1) {
                        App.showTips("保存成功", 1500, function () {
                            //window.location.reload();
                            window.location.href = "/a/content/Advers/AdsMask/AdvertisementMaskList?groupID=7&mallID=" + Menu.mallID;
                            //location.href = history.go(-1);
                        });
                    }
                    else {
                        App.showTips(res?.d?.msg || res.err || '操作失败');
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
            try {
                $(".sysfunction").commonSysfunction({
                    // domain: siteDomain_MP,//MP后台的域名
                    domain: Menu.$SiteDomain2,
                    mallID: Menu.mallID,//MallID
                    isEdit: !!$("input[name='PicRowID']").val(),//新增还是编辑
                    resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
                    resIDList: sysf.resIDList,//资源ID列表
                    supportKeyup: true,
                    showMiniOption: true, //显示小程序跳转
                    showNoOption: true,//显示“无”选项
                    onChange: function () {//操作控件时，将当前控件的操作结果记录下来
                        if (sysf.isUpdateSysRes) {//isUpdateSysRes是自定义参数，是为了在操作控件时才赋值，而在展现控件时不赋值
                            //右侧系统功能
                            sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();//获取选择结果
                            console.log('Sysfunction changed:', sysf.NaviRightSysfunctionRes);
                        }
                    }
                });
                console.log('Sysfunction loaded successfully');
            } catch (error) {
                console.error('Error loading sysfunction:', error);
                App.showTips('跳转链接组件加载失败，请刷新页面重试');
            }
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
                if (titledata && titledata.BusiTypeName && titledata.SceneName) {
                    $("#hxCoreTitle2").html(`<span style="color: rgb(48, 48, 48); font-weight: bold;">${titledata.BusiTypeName} ${titledata.SceneName}</span> <text style="font-weight: normal;color: rgb(96, 98, 102);">${$("#ID").val() == "0" ? "" : $("#ID").val() || ""}</text>`)
                }
                this.dialogSelectPayVisible = false;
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
    //加载页面位置配置数据
    var getadvertisementMaskEdit = function () {
        $.ajax({
            url: "/api/content/advers/advertisementMaskEdit",
            type: "GET",
            data: {
                mallID: Number(Menu.mallID),
                id: Tools.GetParam("id")
            },
            success: function (res) {
                if(res?.d?.data) {
                    const _data = Menu.toCamelCaseKeys(res.d.data)
                    const { pageLocations, menberCardList, adsMask, commPageUrl } = _data
                    var actionsContainer = document.getElementById('adme-actions');
                    var template = document.getElementById('adme-actions-template').innerHTML;
                    if(adsMask?.scrollPictureList?.length) {
                        adsMask.scrollPictureList.forEach(item => {
                            item.thumbnailUrl = item.picture ? Menu.GetImageUrl(item.picture, 150, 30) : ''
                        });
                    }
                    actionsContainer.innerHTML = nunjucks.renderString(template, adsMask || {
                        displayType: 1,
                        rank: 0
                    });
                    if (pageLocations != null) {
                        const RefPageID = adsMask?.refPageId
                        $.each(pageLocations, function (index, item) {
                            var id = item.id ;
                            var name = item.pageName;
                            $("#refPage").append("<option value='" + id + "' "+ (RefPageID == id ? 'selected' : '') +">" + name + "</option>");
                        });
                    }
                    if (menberCardList != null) {
                        const CardID = adsMask?.cardId
                        $.each(menberCardList, function (index, item) {
                            var id = item.id ;
                            var name = item.title;
                            $("#cardID").append("<option value='" + id + "' "+ (CardID == id ? 'selected' : '') +">" + name + "</option>");
                        });
                    }
                    const id = Tools.GetParam("id")
                    $('#ID').val(id);
                    if (commPageUrl) {
                        try {
                            var _commUrl = new URL(commPageUrl);
                            var _commBase = _commUrl.origin + _commUrl.pathname;
                            $('#Hid_Commpage').val(_commBase);
                            $('#Hid_CommpageID').val(_commUrl.searchParams.get('ID') || '');
                            $('#Hid_Commpage_SceneID').val(_commUrl.searchParams.get('SceneID') || '');
                            $('#Hid_Commpage_BusiType').val(_commUrl.searchParams.get('BusiType') || '');
                        } catch (e) { }
                    }
                    $('#iframeCore').attr('src', commPageUrl);
                    // 
                    App.initUniform()
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            },
            complete: function () {
                handle()
            },
        });

    }
    var handle = function() {
        handleForm();
        handleUploadify();
        if(Tools.GetParam("id")) {
            $('#id').val(Tools.GetParam("id"))
        }
        if ($('#id').val() == '') {
            setRefPage();
            //$('input[name="mc-sysfunction-cmstype0"]').eq(0).click();
        }
        else {
            setTempMaskImage();

            //sysf.edit();
        }
        var displayType = $("input[name='DisPlayType']:checked ").val();
        //if (displayType == 2)
            getPayMessage();
        setDisplayType(displayType);
        // sysf.load();
    }
    return {
        init: function () {
            //$('select').select2();
            
            getadvertisementMaskEdit();
            
        },
        delPhoto: delPhoto,
        addScrollPic: addScrollPic,
        confirmScrollPic: confirmScrollPic,
        editSrollPic: editSrollPic,
        moveUpSrollPic: moveUpSrollPic,
        delSrollPic: delSrollPic,
        moveDownSrollPic: moveDownSrollPic,
        confirmPayHandle: confirmPayHandle,
        // 优惠核心
        addCoreContent: addCoreContent,
        getPayMessage: getPayMessage,
        getMessage: getMessage,
    };
}();
//下载图片
function DownLoadIMG(src) {
    var $a = $("<a></a>").attr("href", src).attr("download", src);
    $a[0].click();
}

