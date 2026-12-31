﻿var ParkEdit = function () {
    var parkPageTemplateList = [];
    var rowid = 0;
    var form = $('#formPark');
    var placeholder = "";
    var flag = false;
    var version = $("#version").val();

    //项目补贴显示
    $(document).delegate('#IsSupportNoPwdPay-switch', 'switch-change', function (e, data) {
        if (data.value) {
            $("#AuthChannelsElement").show();
            // 渲染bootstrap样式
            $('#AuthChannelsElement').find('input[type="checkbox"]').uniform();
            var $input = $("input[name=AuthChannels]:checked");
            if ($input.length == 0) {
                $("div[data-name=zhifubao]").hide();
                $("div[data-name=weixin]").hide();
                //没有选择，设置无
                $("input[data-value=RightsPay]").click();
                $("input[name=AuthChannels]").closest("span").removeClass("checked");
                $("input[data-value=RightsPay]").closest("span").addClass("checked");
            }
            else {
                if ($input.val() == "AliPay") {
                    $("div[data-name=zhifubao]").show();
                    $("div[data-name=weixin]").hide();
                } else if ($input.val() == "WeiXinPay") {
                    $("div[data-name=zhifubao]").hide();
                    //$("div[data-name=weixin]").show();
                } else if ($input.val() == "RightsPay") {
                    $("div[data-name=zhifubao]").hide();
                    $("div[data-name=weixin]").hide();
                }
            }
            $("div[name=IsSupportRightsPay_wrap]").show();
        } else {
            $("#AuthChannelsElement").hide();
            $("div[data-name=zhifubao]").hide();
            $("div[data-name=weixin]").hide();
            $("div[name=IsSupportRightsPay_wrap]").hide();
        }
    });


    // 新增、编辑
    var postData = function () {
        const form = $('#formPark')
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();
            //formData.IsForInvoice = $("input[name='IsForInvoice']:checked").val() == "true";
            //formData.ForInvoiceDesc = $("#ForInvoiceDesc").val();
            formData.IsForInvoice = formData.IsForInvoice == "on";
            formData.IsSupportSpecailRegion = formData.IsSupportSpecailRegion == "on";
            formData.IsHideVacancy = formData.IsHideVacancy == "on";

            formData.IsShowParkLocation = formData.IsShowParkLocation == "on";
            formData.IsShowCarBindGuide = formData.IsShowCarBindGuide == "on";
            formData.IsShowParkZeroPay = formData.IsShowParkZeroPay == "on";

            // 停车按钮列表
            var trList = $("#ParkingButton tbody tr");
            var parkButtonAddList = [];
            if (trList.length > 0) {
                // 获取数据
                for (var i = 0; i < trList.length; i++) {
                    Function = {};
                    Function.ParentID = $.trim(trList.eq(i).find(".selectedValue").eq(0).attr("data-parentId"));
                    Function.ID = $.trim(trList.eq(i).find(".selectedValue").eq(0).attr("data-id"));
                    Function.Name = $.trim(trList.eq(i).find(".selectedValue").eq(0).html());
                    SubFunction = {};
                    SubFunction.ParentID = $.trim(trList.eq(i).find(".selectedValue").eq(1).attr("data-parentId"));
                    SubFunction.ID = $.trim(trList.eq(i).find(".selectedValue").eq(1).attr("data-id"));
                    SubFunction.Name = $.trim(trList.eq(i).find(".selectedValue").eq(1).html());
                    PageAttribute = {};
                    PageAttribute.ParentID = $.trim(trList.eq(i).find(".selectedValue").eq(2).attr("data-parentId"));
                    PageAttribute.ID = $.trim(trList.eq(i).find(".selectedValue").eq(2).attr("data-id"));
                    PageAttribute.Name = $.trim(trList.eq(i).find(".selectedValue").eq(2).html())
                    ParkingButton = {};
                    //ParkingButton.ButtonDefaultName = $.trim(trList.eq(i).find('[data-name="ButtonDefaultName"]').html());//功能按钮
                    ParkingButton.ButtonSort = i + 1;//排序
                    ParkingButton.Function = Function;
                    ParkingButton.SubFunction = SubFunction;
                    ParkingButton.PageAttribute = PageAttribute;
                    ParkingButton.ButtonShowName = $.trim(trList.eq(i).find('input[id="ButtonShowName"]').val());//显示名称
                    ParkingButton.ButtonIcon = $.trim(trList.eq(i).find('[data-name="ButtonIcon"]').html());//icon
                    ParkingButton.ButtonUrl = getUrlByVersion($.trim(trList.eq(i).find('input[id="ButtonUrl"]').val()));//按钮链接
                    ParkingButton.IsUsed = $.trim(trList.eq(i).find('input[id="IsUsed"]').is(":checked"));//是否启用
                    ParkingButton.Templates = parkPageTemplateList;
                    ParkingButton.ParkingButtonType = $.trim(trList.eq(i).find(".selectedValue").eq(0).attr("data-code"));//buttonFunctionArray[Function.ID];//按钮类型  
                    parkButtonAddList.push(ParkingButton);
                }
                //console.log(parkButtonAddList);
            }
            // 高级配置
            var parkAuthConfig = {};
            parkAuthConfig.IsSupportNoPwdPay = formData.IsSupportNoPwdPay == "on";
            parkAuthConfig.IsOnlyBind = formData.IsOnlyBind == "on";
            parkAuthConfig.IsSupportRightsPay = (parkAuthConfig.IsSupportNoPwdPay ? formData.IsSupportRightsPay == "on" : false);//权益停车,受免密支付结果影响
            parkAuthConfig.RightIsRefundWhenNoPwdPay = formData.RightIsRefundWhenNoPwdPay == "on";
            parkAuthConfig.IsEnterNotify = formData.IsEnterNotify == "on";
            parkAuthConfig.IsExitNotify = formData.IsExitNotify == "on";
            parkAuthConfig.IsRightsUsedOnlyByMember = formData.IsRightsUsedOnlyByMember == "on";
            parkAuthConfig.AuthChannels = formData.AuthChannels == null ? [] : formData.AuthChannels.split(",");


            var postData = {
                formData: JSON.stringify(formData),
                ParkingButton: JSON.stringify(parkButtonAddList),
                notifyPerson: $('#NotifyPerson').val(),
                ParkPageTemplate: JSON.stringify(parkPageTemplateList),
                ParkAuthConfig: JSON.stringify(parkAuthConfig)
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/ParkExtend/DoEditPark?mallID=" + $('#mallID').val()),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res) {
                        App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                            location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //环境类型（本地和测试|0，预生产|1，生产|2）
    var getPlaceholder = function (environment) {
        switch (environment) {
            case "1":
                placeholder = "-p";
                break;
            case "2":
                placeholder = "";
                break;
            default:
                placeholder = "-t";
                break;
        }
    }

    //下拉框去重验证
    var selectVerify = function (selectedValue) {
        flag = false;
        $("#ParkingButtonView tbody tr").each(function () {
            $(this).find(".selectedValue").each(function (i, e) {
                if ($(e).attr("data-id") == selectedValue) {
                    flag = true;
                }
            });
        });
    }

    //加载上传图片信息(logo)
    var handleLogo = function () {
        var folder = "mc";
        App.uploadifive("parkIndexLogoUploadify", "上传", 56, 25, "divParkIndexLogoUploadify", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        console.log(pw, ph);
                        //if (pw != 750 || ph != 340) {
                        //    alert("您上传的图片为" + pw + "px*" + ph + "px，请上传750px*340px图片");
                        //}
                        if (pw < 750 || ph < 340) {
                            alert("您上传的图片为" + pw + "px*" + ph + "px，请上传不小于750px*340px图片");
                        }
                        else {
                            $("#imgParkIndexLogo").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                            $("#parkIndexLogo").val(folder + "/" + resJSON.filePath);
                        }
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    //加载上传图片信息
    var handleUploadify = function () {
        var folder = "mc";
        App.uploadifive("ButtonIconUploadify", "上传", 56, 25, "divQueueForUploadify", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#imgButtonIcon").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                        $("#ButtonIcon").val(folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    //加载上传图片信息（扫码配置模板）
    var handleTemplate = function () {
        $('.imgUpload').each(function () {
            var count = $(this).attr('id').split('imgUpload')[1], folder = 'mc';
            App.uploadifive('imgUpload' + count, "选择图片", 101, 36, "", folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.err == '') {
                        //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                        var upUrl = App.ImgBaseURL + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#uploadhead" + count).attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 750, 1));
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            });
        });
    }

    //开始进行排序操作区域
    //置顶
    var ShiftTop = function (obj) {
        //获取第一行序号
        var firstValue = $(obj).parents("tbody").find("tr").eq(0).find('[data-name="RankSort"]').html();
        $(obj).parents("tbody").find("tr").each(function () {//循环所有行
            //如果当前行号大于循环行号 循环行号加1
            if (parseInt($(obj).parents("tr").find('[data-name="RankSort"]').html()) > parseInt($(this).find('[data-name="RankSort"]').html())) {
                $(this).find('[data-name="RankSort"]').html(parseInt($(this).find('[data-name="RankSort"]').html()) + 1);
            }
        })
        $(obj).parents("tr").find('[data-name="RankSort"]').html(firstValue);
        $(obj).parents("tbody").prepend($(obj).parents("tr"));
    }

    //上移
    var ShiftUp = function (obj) {
        var prevValue = $(obj).parents("tr").prev().find('[data-name="RankSort"]').html();
        var currValue = $(obj).parents("tr").find('[data-name="RankSort"]').html();

        $(obj).parents("tr").find('[data-name="RankSort"]').html(prevValue);
        $(obj).parents("tr").prev().find('[data-name="RankSort"]').html(currValue);
        $(obj).parents("tr").prev().before($(obj).parents("tr"));
    }

    //下移
    var ShiftDown = function (obj) {
        var nextValue = $(obj).parents("tr").next().find('[data-name="RankSort"]').html();
        var currValue = $(obj).parents("tr").find('[data-name="RankSort"]').html();
        $(obj).parents("tr").find('[data-name="RankSort"]').html(nextValue);
        $(obj).parents("tr").next().find('[data-name="RankSort"]').html(currValue);
        $(obj).parents("tr").next().after($(obj).parents("tr"));
    }

    //置底
    var ShiftBotton = function (obj) {
        var lenCount = $("#tblAwards tbody tr").length;
        //获取第最后行序号
        var lastValue = $(obj).parents("tbody").find("tr").eq(lenCount - 1).find('[data-name="RankSort"]').html();
        //循环所有行并将序号减一处理
        $(obj).parents("tbody").find("tr").each(function () {
            if (parseInt($(obj).parents("tr").find('[data-name="RankSort"]').html()) < parseInt($(this).find('[data-name="RankSort"]').html())) {
                $(this).find('[data-name="RankSort"]').html(parseInt($(this).find('[data-name="RankSort"]').html()) - 1);
            }
        })
        $(obj).parents("tr").find('[data-name="RankSort"]').html(lastValue);
        //把最后一行的序号给置底行
        $(obj).parents("tbody").append($(obj).parents("tr"));
    }
    //结束进行排序操作区域

    //加载Template
    var loadTemplate = function () {
        var html = "";
        $.each(parkPageTemplateList, function (i, e) {
            html += '<div class="div_Group" id="div_Group' + i + '">';
            html += '  <div class="form-group">';
            html += '     标题：<input type="text" value="' + e.Title + '" name="txt_departmentname" class="form-control" maxlength="10" id="txt_departmentname" placeholder="请输入步骤标题，最多不超过10个字符">';
            html += '      <label class="verify" style="display:none;color:#e15a5a">*标题不能为空</label>';
            html += '  </div>';
            html += '   <div class="form-group">';
            html += '       内容：<textarea style="height:200px;" type="text" name="txt_parentdepartment" maxlength="50" class="form-control" id="txt_parentdepartment" placeholder="请输入内容，最多不超过50个字" >' + e.Description + '</textarea>';
            html += '        <label class="verify" style="display:none;color:#e15a5a">*内容不能为空</label>';
            html += '   </div>';
            html += '    <div class="form-group">';
            html += '       <label for="txt_parentdepartment">图片：</label>';
            html += '      <div style="border:1px solid #e0dfdf;height:102px;width:102px;">';
            html += '           <img class="uploadhead" id="uploadhead' + i + '" style="width: 100px; height:100px" alt="" defaultsrc="" src="' + e.ImageUrl + '" />';
            html += '    </div>';
            html += '    <div>';
            html += '          <input class="imgUpload" id="imgUpload' + i + '" type="file" name="" value="" />';
            html += '     </div>';
            html += ' </div>';
            html += '  <div class="form-group" style="clear:both">';
            html += '      <div>';
            html += '            <p>请上传宽度为300px的图片，高度不限</p>';
            html += '           <p>但请为构图美观考虑</p>';
            html += '           <p>文本内容，最多输入50字</p>';
            html += '       </div>';
            html += '    </div>';
            if (i != parkPageTemplateList.length - 1) html += '    <hr style="height:2px;border:none;border-top:2px dotted #185598;" />';
            html += '</div>';
        });
        $("#myModal .modal-body").html(html);
        handleTemplate();
    }

    var InitTxtArticle = function () {
        $('#PayDesc').xheditor({
            tools: 'customize',       //注:使用的是v1.1.14老版本，需将tools值设置为'skin1'
            width: '720px',
            height: '380px',
            loadCSS: Menu.$SiteDomain_Res + "libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!" + Menu.$SiteDomain_Res + "libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
        });
    }

    //初始化下拉框
    var IntilSelect = function () {
        $("#ParkingButtonView tbody tr").each(function () {
            $(this).find(".dropdown-menu").each(function (i, e) {
                //历史数据问题（ParkingButtonType未保存）
                if (i == 0) {
                    //console.log($(e).parent().find(".selectedValue").attr("data-code"));
                    var code = buttonFunctionArray[$(e).parent().find(".selectedValue").attr("data-id")];
                    $(e).parent().find(".selectedValue").attr("data-code", code);
                    //console.log($(e).parent().find(".selectedValue").attr("data-code"));
                }
                if (i > 0) {
                    var id = $(e).parent().find(".selectedValue").attr("data-id");
                    //console.log(id);
                    var parentId = $(e).parent().find(".selectedValue").attr("data-parentId");
                    if (parentId == "0") {
                        return false;
                    }
                    if (parentId == "-1") {
                        parentId = $(e).parents("tr").find(".selectedValue:eq(" + (i - 1) + ")").attr("data-id");
                    }
                    if (id == "14" || id == "16") {
                        $(e).parents("tr").find("#operation").html("<a style='cursor:pointer;' class='editTemplate' onclick='EditTemplate()'>编辑操作</a>");
                    }
                    if (id == "13") {
                        $(e).parents("tr").find("#ButtonUrl").removeAttr("readonly");
                    }
                    $.ajax({
                        type: "POST",
                        data: { id: parentId, mallID: $('#mallID').val() },
                        url: mpGlobalUtils.createRequestPath("/ParkExtend/GetDict?mallID=" + $('#mallID').val()),
                        success: function (res) {
                            if (res && res.m === 1) {
                                var str = "";
                                var data = res.d || [];
                                for (var i = 0; i < data.length; i++) {
                                    var result = data[i];
                                    var defaultLink = getUrlByVersion(result.DefaultLink);
                                    //var defaultLink = res[i].DefaultLink;
                                    //if (defaultLink != null) {
                                    //    if (version == 0) {
                                    //        defaultLink = defaultLink.replace("mallcoo.cn/a/parking/", "mallcoo.cn/a/park/");
                                    //    } else {
                                    //        defaultLink = defaultLink.replace("mallcoo.cn/a/park/", "mallcoo.cn/a/parking/");
                                    //    }
                                    //}
                                    if (result.Name == "使用新版") { continue; }
                                    str += "<li><a onclick='OnSelected(this);' href='javascript:void(0);' data-parentId='" + result.ParentID + "' data-id='" + result.ID + "' data-code='" + result.Code + "' data-icon='" + result.DefaultIcon + "' data-link='" + defaultLink + "'>" + result.Name + "</a></li>"
                                }
                                $(e).html("");
                                $(e).append(str);
                            }
                            else {

                            }
                        },
                        error: function (res) {
                        }
                    });
                }
            });
        });
    };

    //初始化数据
    var handleEdit = function () {
       
        //加载logo
        handleLogo();
        $('#btnRemoveParkIndexLogo').click(function () {
            $("#imgParkIndexLogo").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
            $("#parkIndexLogo").val('');
        });

        //保存模板数据
        $("#btn_submit").click(function () {
            var templateId = $(this).parents("#myModal").find("#templateId").val();
            $(".verify").hide();
            var flag = false;
            $(".div_Group").each(function () {
                if ($(this).find("#txt_departmentname").val().length == 0) {
                    $(this).find("#txt_departmentname").next().show();
                    flag = true;
                }
                if ($(this).find("#txt_departmentname").val().length > 10) {
                    $(this).find("#txt_departmentname").next().html("*最多输入10个中文字符");
                    $(this).find("#txt_departmentname").next().show();
                    flag = true;
                }
                if ($(this).find("#txt_parentdepartment").val().length == 0) {
                    $(this).find("#txt_parentdepartment").next().show();
                    flag = true;
                }
                if ($(this).find("#txt_parentdepartment").val().length > 50) {
                    $(this).find("#txt_parentdepartment").next().html("*最多输入50个中文字符");
                    $(this).find("#txt_parentdepartment").next().show();
                    flag = true;
                }
            });
            if (!flag) {
                parkPageTemplateList = [];
                $(".div_Group").each(function () {
                    if ($(this).find("#txt_departmentname").val().trim() != "" && $(this).find("#txt_parentdepartment").val().trim() != "") {
                        ParkPageTemplate = {};
                        ParkPageTemplate.Title = $(this).find("#txt_departmentname").val().trim();
                        ParkPageTemplate.Description = $(this).find("#txt_parentdepartment").val().trim();
                        ParkPageTemplate.ImageUrl = $(this).find(".uploadhead").attr("src");
                        parkPageTemplateList.push(ParkPageTemplate);
                    }
                });

                $('#myModal').modal('hide');
            }
        });
        //上传图片按钮
        //$("#myModal").delegate('.imgUpload', "change", function (e) {
        //    var _this = $(this);
        //    for (var i = 0; i < e.target.files.length; i++) {
        //        var file = e.target.files.item(i);
        //        var freader = new FileReader();
        //        freader.readAsDataURL(file);

        //        freader.onload = function (e) {
        //            var src = e.target.result;
        //            _this.closest('.form-group').find('.uploadhead').attr("src", src);//closest最接近的列表元素或其子后代元素（只改变最近的元素图片）
        //        }
        //    }
        //});

        //一维二维码编辑模板
        $(".editTemplate").click(function () {
            if ($(this).prev().children().attr("class") == "checked") {
                loadTemplate();
                $('#myModal').modal();
            }
            return false;
        });

        //新增组
        $("#addGroup").click(function () {
            var index = $('.div_Group').length;
            if (index < 5) {
                var html = '';
                html += '<div class="div_Group" id="div_Group' + index + '">';
                if (index != 0) html += '    <hr style="height:2px;border:none;border-top:2px dotted #185598;" />';
                html += '  <div class="form-group">';
                html += '     标题：<input type="text" value="" name="txt_departmentname" class="form-control" maxlength="10" id="txt_departmentname" placeholder="请输入步骤标题，最多不超过10个字符">';
                html += '      <label class="verify" style="display:none;color:#e15a5a">*标题不能为空</label>';
                html += '  </div>';
                html += '   <div class="form-group">';
                html += '       内容：<textarea style="height:200px;" type="text" name="txt_parentdepartment" maxlength="50" class="form-control" id="txt_parentdepartment" placeholder="请输入内容，最多不超过50个字" />';
                html += '        <label class="verify" style="display:none;color:#e15a5a">*内容不能为空</label>';
                html += '   </div>';
                html += '    <div class="form-group">';
                html += '       <label for="txt_parentdepartment">图片：</label>';
                html += '      <div style="border:1px solid #e0dfdf;height:102px;width:102px;">';
                html += '           <img class="uploadhead" id="uploadhead' + index + '" style="width: 100px; height:100px" alt="" defaultsrc="" src="'+ App.ImgBaseURL +'"mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg" />';
                html += '    </div>';
                html += '    <div>';
                html += '          <input class="imgUpload" id="imgUpload' + index + '" type="file" name="" value="" />';
                html += '     </div>';
                html += ' </div>';
                html += '  <div class="form-group" style="clear:both">';
                html += '      <div>';
                html += '            <p>请上传宽度为300px的图片，高度不限</p>';
                html += '           <p>但请为构图美观考虑</p>';
                html += '           <p>文本内容，最多输入50字</p>';
                html += '       </div>';
                html += '    </div>';
                html += '</div>';

                $("#myModal .modal-body").append(html);
                handleTemplate();
            } else {
                $(".modal-footer").children("label").show().delay(3000).hide(1000);
            }

        });

        //删除最后一组模板配置
        $("#btn_delate").click(function () {
            $('.div_Group').last().remove();
        });


        //项目补贴显示
        $("#IsForInvoice-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#divInvoice").show();
            } else {
                $("#divInvoice").hide();
            }
        });

        if ($("#AuthChannelsElement .radio").length > 0) {
            $("#AuthChannelsElement .radio").css("padding","0");
        }

        $("input[name=AuthChannels]").click(function (e) {
            var $this = $(this), type = $this.attr('data-type'), $itemGroup = $('[data-group="' + type + '"]')
            console.log($itemGroup)
            if ($itemGroup.length == 0) {
                return;
            }
            if ($this.prop("checked")) {
                $itemGroup.show();
            } else {
                $itemGroup.hide();
            }

            //if ($(this).val() == "AliPay") {
            //    $("div[data-name=zhifubao]").show();
            //    $("div[data-name=weixin]").hide();
            //} else if ($(this).val() == "WeiXinPay") {
            //    $("div[data-name=zhifubao]").hide();
            //    //$("div[data-name=weixin]").show();
            //} else {
            //    $("div[data-name=zhifubao]").hide();
            //    $("div[data-name=weixin]").hide();
            //}
        });

        //if ($("input[name='IsForInvoice']:eq(0)").attr("checked") == "checked") {
        //    $("#divInvoice").show();
        //}

        //$("input[name='IsForInvoice']:eq(0)").click(function () {
        //    $("#divInvoice").show();
        //});

        //$("input[name='IsForInvoice']:eq(1)").click(function () {
        //    $("#divInvoice").hide();
        //});

        var postdata = {
            ID: $("#id").val()
        };

        $.ajax({
            type: "POST",
            data: postdata,
            url: mpGlobalUtils.createRequestPath("/ParkExtend/ParkingButtonView?mallID=" + $('#mallID').val()),
            success: function (res) {
                if (res && res.m === 1) {
                    var result = res.d || [];
                    // 默认按钮数据
                    var defaultParkingButtonList = [
                        {
                            ButtonDefaultName: "",
                            Function: null,
                            SubFunction: null,
                            PageAttribute: null,
                            ButtonShowName: "",
                            ButtonIcon: "",
                            ButtonUrl: "",
                            ParkingButtonType: 0,
                            IsUsed: false,
                            ButtonSort: 1
                        },
                        {
                            ButtonDefaultName: "",
                            Function: null,
                            SubFunction: null,
                            PageAttribute: null,
                            ButtonShowName: "",
                            ButtonIcon: "",
                            ButtonUrl: "",
                            ParkingButtonType: 0,
                            IsUsed: false,
                            ButtonSort: 2
                        },
                        {
                            ButtonDefaultName: "",
                            Function: null,
                            SubFunction: null,
                            PageAttribute: null,
                            ButtonShowName: "",
                            ButtonIcon: "",
                            ButtonUrl: "",
                            ParkingButtonType: 0,
                            IsUsed: false,
                            ButtonSort: 3
                        },
                        {
                            ButtonDefaultName: "",
                            Function: null,
                            SubFunction: null,
                            PageAttribute: null,
                            ButtonShowName: "",
                            ButtonIcon: "",
                            ButtonUrl: "",
                            ParkingButtonType: 0,
                            IsUsed: false,
                            ButtonSort: 4
                        },
                        {
                            ButtonDefaultName: "",
                            Function: null,
                            SubFunction: null,
                            PageAttribute: null,
                            ButtonShowName: "",
                            ButtonIcon: "",
                            ButtonUrl: "",
                            ParkingButtonType: 0,
                            IsUsed: false,
                            ButtonSort: 5
                        },
                    ];

                    if (result.ParkingButtonList) {
                        result.ParkingButtonList.forEach(function(item) {
                            if (item.ButtonIcon) {
                                item.ButtonIconFullUrl = imageUtility.getPhotoByUrl(item.ButtonIcon, 50, 50, 5);
                            }
                        })
                    }
                   
                    var data = {
                        ParkingBuutonDict: result.ParkingButtonDict,
                        ParkingButtonList: result.ParkingButtonList || defaultParkingButtonList,
                        DynamicImagePath: App.ImgBaseURL,
                    }

                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'ParkingButtonView',
                        templateId: 'ParkingButtonView-template',
                        data: data,
                    });

                    handleUploadify();
                    //删除上传过的图片信息
                    $('#btnRemoveButtonIcon').click(function () {
                        $("#imgButtonIcon").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
                        $("#ButtonIcon").val('');
                    });
                    // 渲染bootstrap样式
                    $('.make-switch').not(".has-switch")['bootstrapSwitch']();
                } else {
                    $('#ParkingButtonView').html("获取出错");
                }
            },
            error: function (res) {
            }
        });
        
        handleUploadify();
        ParkEdit.intilSelect();

        $("input[name='IsForInvoice']:eq(0)").click(function () {
            $("#divInvoice").show();
        });

        $("input[name='IsForInvoice']:eq(1)").click(function () {
            $("#divInvoice").hide();
        });

        $('#btnSave').click(function () {
            var falg = false;
            //补全地址
            var payUrl = "";
            var selectObj = $(this).parents("#formPark").prev().find(".selectedValue");
            var isUsed = $(this).parents("#formPark").prev().find("input[name='IsUsed']");
            isUsed.each(function (i, e) {
                if ($(e).attr("checked")) {
                    //按钮名称非空验证
                    var buttonShowName = $(e).parents("tr").find("#ButtonShowName");
                    if (buttonShowName.val().length == 0) {
                        buttonShowName.attr("placeholder", "*请输入按钮名称");
                        buttonShowName.css("border-color", "#ff0000");
                        buttonShowName.focus();
                        falg = true;
                    }

                    //链接有效性验证
                    var link = $(e).parents("tr").find("#ButtonUrl");
                    if (!Tools.isURL(link.val())) {
                        link.attr("placeholder", "*请输入正确的链接");
                        link.css("border-color", "#ff0000");
                        link.focus();
                        falg = true;
                    }
                }
            });
            selectObj.each(function (i, e) {
                if ($(e).attr("data-id") == "2" && $(e).parents('tr').find('input[id="IsUsed"]').is(":checked")) {
                    payUrl = $(e).parents("tr").find("#ButtonUrl").val();
                    console.log('payUrl', payUrl)
                    return false;
                }
            });
            selectObj.each(function (i, e) {
                //车位寻车||视频寻车
                if ($(e).attr("data-id") == "10" || $(e).attr("data-id") == "12" || $(e).attr("data-id") == "58") {
                    var url = $(e).parents("tr").find("#ButtonUrl").val();
                    //url = url.replace(url.substring(url.lastIndexOf("=") + 1, url.length), "{payurl}").replace("{payurl}", encodeURIComponent(payUrl));
                    if (url.indexOf("{payurl}") > -1) {
                        url = url.replace("{payurl}", encodeURIComponent(payUrl));
                    } else {
                        url = url.split('payurl=')[0] + 'payurl=' + encodeURIComponent(payUrl);
                        //console.log(url);
                    }

                    $(e).parents("tr").find("#ButtonUrl").val(url);
                }
            });
            if (falg) {
                return false;
            }

            //$("#ParkIndexLogo").val($("#imgButtonIcon_logo").attr("src").indexOf("mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0") >= 0 ? "" : $("#imgButtonIcon_logo").attr("src"));
            postData();
        });

        $('input[name="RemeberSpaceType"]').click(function () {
            if ($(this).val() == 1)
                $('#IsSupportCarSnapshotDiv').show();
            else
                $('#IsSupportCarSnapshotDiv').hide();
        });

        $('input[name="PaymentSearchType"]').click(function () {
            if ($(this).val() == 2) {
                $("#IsSupportNewTemplateToQrCode").show();

            } else {
                $("#IsSupportNewTemplateToQrCode").hide();
            }

            if ($(this).val() == 3) {
                $("#IsSupportNewTemplateToBarCode").show();
            } else {
                $("#IsSupportNewTemplateToBarCode").hide();
            }
        });

        ////初始化停车场ID
        //if ($("#ParkID").val() == "0") {
        //    $("#ParkID").val(1);
        //}

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

    }

    //表单验证
    var formValidate = function () {
        const form = $("#formPark")
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                //ParkID: {
                //    required: true,
                //    number: true
                //},
                Tel: {
                    required: true,
                },
                ParkCode: {
                    required: true,
                },
                ParkName: {
                    required: true
                },
                PayDesc: {
                    required: true
                },
                TotalCount: {
                    required: true,
                    digits: true
                },
                FloorNames: {
                    required: true,
                },
                CMSFloorNames: {
                    required: true,
                },
                //FeeTips: {
                //    required: true
                //},
            },

            messages: {
                //ParkID: {
                //    required: "停车场ID不能为空",
                //    number: "停车场ID为数字类型"
                //},
                Tel: {
                    required: "联系电话不能为空",
                },
                ParkCode: {
                    required: "停车场编号不能为空"
                },
                ParkName: {
                    required: "停车场不能为空"
                },
                PayDesc: {
                    required: "缴费说明不能为空"
                },
                TotalCount: {
                    required: "总车位不能为空",
                    digits: "请输入正确的格式"
                },
                FloorNames: {
                    required: "接口楼层不能为空",
                },
                CMSFloorNames: {
                    required: "cms楼层不能为空",
                },
                //FeeTips: {
                //    required: "收费标准不能为空"
                //},
            },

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
            },
        });
    };

    //保存数据
    var saveData = function () {
        $("#ParkingButton  tr[id=" + rowid + "]").find('input[id="ButtonShowName"]').val($('#ShowName').val());
        $("#ParkingButton  tr[id=" + rowid + "]").find('span[data-name="ButtonIcon"]').text($('#ButtonIcon').val());
        var photo = $('#ButtonIcon').val() == "" ? App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg" : App.ImgBaseURL + "/mc/" + App.getNewImage($('#ButtonIcon').val(), 80, 80);
        $("#ParkingButton  tr[id=" + rowid + "]").find('img[id="ButtonIcon"]').attr("src", photo);
        $('#divShowBasicDict').modal('hide');
    }

    //编辑 初始化编辑页面
    var editParkingCategory = function (elem) {
        const form = $("#formPark")
        form.validate().resetForm();
        isEdit = true;
        editTr = $(elem).parents("tr");
        var defaultImg = "";
        //将rowid付给全局变量rowid
        rowid = $(editTr).children("td:last").attr("id");
        var BasicDict = {
            ButtonDefaultName: $(editTr).find('span[data-name="ButtonDefaultName"]').text(),
            ButtonIcon: $(editTr).find('span[data-name="ButtonIcon"]').text()
        };
        if (BasicDict.ButtonDefaultName == "缴费") {
            defaultImg = "/assets/img/paymentIcon.png";
        } else if (BasicDict.ButtonDefaultName == "寻车") {
            defaultImg = "/assets/img/findcarIcon.png";
        }
        else if (BasicDict.ButtonDefaultName == "记车位") {
            defaultImg = "/assets/img/parkingspaceIcon.png";
        }
        else if (BasicDict.ButtonDefaultName == "预定车位") {
            defaultImg = "/assets/img/reservacarIcon.png";
        }
        else if (BasicDict.ButtonDefaultName == "缴费记录") {
            defaultImg = "/assets/img/reservacarIcon.png";
        }
        else {
            defaultImg = "/assets/img/parkingintegIcon.png";
        }

        //2015-04图片上传地址整合
        var photo = BasicDict.ButtonIcon == "" ? App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg" : App.ImgBaseURL + "/mc/" + App.getNewImage(BasicDict.ButtonIcon);
        $("#imgDefault").attr("src", defaultImg);
        $("#imgButtonIcon").attr("src", photo);
        $("#ButtonDefaultName").text(BasicDict.ButtonDefaultName);
        $("#ButtonIcon").val(BasicDict.ButtonIcon);
        $('#divShowBasicDict').modal('show');
    }

    //加载模板
    var EditTemplate = function () {
        loadTemplate();
        $('#myModal').modal();
    }

    //自定义首页按钮下拉框事件
    var OnSelected = function (e) {
        getPlaceholder(App.ParkMPEnvironmentType);
        var str = "";
        var buttonUrl = "";
        var selectName = $(e).html();//字典name
        var selectedValue = $(e).attr("data-id");//字典id
        //为了不新增字典数据，占时处理的代码
        if (selectedValue == 55) {
            selectedValue = 6;
        }
        var selectedCode = $(e).attr("data-code");//字典code
        var selectedLink = $(e).attr("data-link");//字典link
        var selectedIcon = $(e).attr("data-icon");//字典icon
        var selectparentId = $(e).attr("data-parentId");//字典parentId
        var selecte = $(e).parents(".dropdown").find(".selectedValue");//下拉框对象
        var count = parseInt($(e).parents(".dropdown-menu").attr("data-id"));//下拉框层级
        //改变下拉框值
        selecte.parents("tr").find("#IsUsed").removeAttr("checked");
        selecte.parents("tr").find("#IsUsed").parent().attr("class", "switch-off switch-animate");
        if (count == 0) {
            $(e).parents("tr").find(".dropdown-menu").each(function () {
                if ($(this).attr("data-id") == 2) {
                    $(this).parent().find(".selectedValue").html("无");
                    $(this).parent().find(".selectedValue").attr("data-id", "0");
                    $(this).parent().find(".selectedValue").attr("data-parentId", "0");
                    $(this).html("无");
                }
            })
        }
        if (selectparentId == "7") {
            if (selectedValue == "14") {
                $(e).parents("#divPageInfo").prev().find("input[name = 'IsSupportNewTemplateToBarCode']").attr("checked", "checked");
                $(e).parents("#divPageInfo").prev().find("input[name = 'IsSupportNewTemplateToQrCode']").attr("checked", "checked");
            } else {
                $(e).parents("#divPageInfo").prev().find("input[name = 'IsSupportNewTemplateToBarCode']").removeAttr("checked");
                $(e).parents("#divPageInfo").prev().find("input[name = 'IsSupportNewTemplateToQrCode']").removeAttr("checked");
            }
        }
        //自定义链接buttonurl可编辑
        if (selectedValue == "13") {
            $(e).parents("tr").find("#ButtonShowName").val("");
            $(e).parents("tr").find("#ButtonUrl").val("");
            $(e).parents("tr").find("#ButtonUrl").removeAttr("readonly");
        } else {
            $(e).parents("tr").find("#ButtonUrl").attr("readonly", "readonly");
        }
        if (selectedValue == "14") {
            $(e).parents("tr").find("#operation").html("<a style='cursor:pointer;' class='editTemplate' onclick='EditTemplate()'>编辑操作</a>");
        } else {
            $(e).parents("tr").find("#operation").html("无");
        }
        //Link
        //车辆管理
        if (selectedValue == "54" || selectedValue == "57") {
            buttonUrl = selectedLink.replace("{env}", placeholder).replace("{mallid}", $('#mallID').val());
            if ($('#id').val() != 0)
                buttonUrl = buttonUrl.replace("{pid}", $('#id').val());
            $(e).parents("tr").find("#ButtonUrl").val(buttonUrl);
        }
        //车辆管理
        if (selectedValue == "53" || selectedValue == "56") {
            selectVerify(selectedValue);
            if (flag)
                return false;
            $(e).parents("tr").find("#ButtonShowName").val(selectName);
        }
        //扫码支付
        if (selectedValue == "7") {
            selectVerify(selectedValue);
            if (flag)
                return false;
            buttonUrl = selectedLink.replace("{env}", placeholder).replace("{mallid}", $('#mallID').val());
            if ($('#id').val() != 0)
                buttonUrl = buttonUrl.replace("{pid}", $('#id').val());
            $(e).parents("tr").find("#ButtonUrl").val(buttonUrl);
            $(e).parents("tr").find("#ButtonShowName").val(selectName);

            var dataIcon = $(e).parents("tr").find(".dropdown-menu >li >a").eq(0).attr("data-icon1");
            var icon = App.ImgBaseURL + "/mc/" +App.getNewImage(dataIcon, 50, 50);
            $(e).parents("tr").find("#ButtonIcon").attr("src", icon);
            $(e).parents("tr").find("#ButtonIcon_href").next().html(dataIcon);
        }
        //车牌缴费
        if (selectedValue == "6") {
            selectVerify(selectedValue);
            if (flag)
                return false;
            buttonUrl = selectedLink.replace("{env}", placeholder).replace("{mallid}", $('#mallID').val());
            if ($('#id').val() != 0)
                buttonUrl = buttonUrl.replace("{pid}", $('#id').val());
            $(e).parents("tr").find("#ButtonUrl").val(buttonUrl);
            $(e).parents("tr").find("#ButtonShowName").val(selectName);

            var dataIcon = $(e).parents("tr").find(".dropdown-menu >li >a").eq(0).attr("data-icon");
            var icon = App.ImgBaseURL + "/mc/" + App.getNewImage(dataIcon, 50, 50);
            $(e).parents("tr").find("#ButtonIcon").attr("src", icon);
            $(e).parents("tr").find("#ButtonIcon_href").next().html(dataIcon);
        }
        //车位寻车
        if (selectedValue == "10") {
            selectVerify(selectedValue);
            if (flag)
                return false;
            buttonUrl = selectedLink.replace("{env}", placeholder).replace("{mallid}", $('#mallID').val());
            $(e).parents("tr").find("#ButtonUrl").val(buttonUrl);
            $(e).parents("tr").find("#ButtonShowName").val(selectName);
        }
        //视频寻车 无地图视频
        if (selectedValue == "12" || selectedValue == "58") {
            selectVerify(selectedValue);
            if (flag)
                return false;
            buttonUrl = selectedLink.replace("{env}", placeholder).replace("{mallid}", $('#mallID').val());
            if ($('#id').val() != 0)
                buttonUrl = buttonUrl.replace("{pid}", $('#id').val());
            $(e).parents("tr").find("#ButtonUrl").val(buttonUrl);
            if (selectedValue == "58") {
                $(e).parents("tr").find("#ButtonShowName").val(selectName.replace("无地图", ""));
            } else {
                $(e).parents("tr").find("#ButtonShowName").val(selectName);
            }
        }
        //记车位
        if (selectedValue == "9") {
            buttonUrl = selectedLink.replace("{env}", placeholder).replace("{mallid}", $('#mallID').val());
            $(e).parents("tr").find("#ButtonUrl").val(buttonUrl);
        }
        //记车位
        if (selectedValue == "3") {
            selectVerify(selectedValue);
            if (flag)
                return false;
            $(e).parents("tr").find("#ButtonShowName").val(selectName);
        }
        //DefaultProvince车牌头选择
        if (selectparentId == "6") {
            $(e).parents("#divPageInfo").prev().find("#DefaultProvince").val(selectName);
        }

        // 视频寻车图片展示与否
        if (selectparentId == "12") {
            if (selectedValue == "20")
                $('input[name="IsSupportCarSnapshot"]').attr("checked", "checked");
            else
                $('input[name="IsSupportCarSnapshot"]').removeAttr("checked")
        }
        //Icon
        if (selectparentId == 1) {
            var icon = App.ImgBaseURL + "/mc/" + App.getNewImage(selectedIcon, 50, 50);
            $(e).parents("tr").find("#ButtonIcon").attr("src", icon);
            $(e).parents("tr").find("#ButtonIcon_href").next().html(selectedIcon);
        }

        //联动下拉框数据拉取
        $.ajax({
            type: "POST",
            data: { id: selectedValue },
            url: mpGlobalUtils.createRequestPath("/ParkExtend/GetDict?mallID=" + $('#mallID').val()),
            success: function (res) {
                if (res) {
                    var data = res.d || [];
                    if (data.length > 0) {
                        for (var i = 0; i < data.length; i++) {
                            var result = data[i];
                            if (result.Name == "使用新版") { continue; }
                            str += "<li><a onclick='OnSelected(this);' href='javascript:void(0);' data-parentId='" + result.ParentID + "' data-id='" + result.ID + "' data-code='" + result.Code + "' data-icon='" + result.DefaultIcon + "' data-link='" + result.DefaultLink + "'>" + result.Name + "</a></li>"
                        }
                        //动态添加对应联动的下拉框
                        $(e).parents("tr").find(".dropdown-menu").each(function (i) {
                            if ($(this).attr("data-id") == count + 1) {
                                $(this).html("");
                                $(this).append(str);
                                $(this).parent().find(".selectedValue").html("未选择");
                                $(this).parent().find(".selectedValue").attr("data-id", -1);
                                $(this).parent().find(".selectedValue").attr("data-parentId", -1);
                            }
                        })
                    } else {
                        $(e).parents("tr").find(".dropdown-menu").each(function (i) {
                            if ($(this).attr("data-id") == count + 1) {
                                $(this).parent().find(".selectedValue").html("无");
                                $(this).parent().find(".selectedValue").attr("data-id", 0)
                                $(this).html("无");
                            }
                        })
                    }
                }
            },
            error: function (res) {
            }
        });

        //赋值
        selecte.html($(e).html());
        selecte.attr("data-id", selectedValue)
        selecte.attr("data-code", selectedCode)
        selecte.attr("data-parentId", selectparentId)
    }

    //改变停车场按钮配置的启用停用
    var ChangeParkingButton = function (obj) {
        var tr = $(obj).parents("tr");
        tr.find(".selectedValue").each(function (i, e) {
            if ($(e).attr("data-id") == "-1") {
                tr.find("#IsUsed").removeAttr("checked");
                tr.find("#IsUsed").parent().attr("class", "switch-off switch-animate");
                return false;
            }
        });
        //var isEnabled = $(obj).is(':checked');
        //var buttonName = $(obj).parents("tr").find('[data-name="ButtonDefaultName"]').html();
        ////缴费功能按钮启用
        //if (buttonName == "缴费" && isEnabled == true) {
        //    //车场是否支持在线支付显示
        //    $("#divParkOnlinePay").show();
        //    $("#IsPayment").val(isEnabled);

        //}//缴费功能按钮禁用
        //else if (buttonName == "缴费" && isEnabled == false) {
        //    //车场是否支持在线支付隐藏
        //    $("#divParkOnlinePay").hide();
        //    $("#IsPayment").val(isEnabled);
        //}//记车位功能按钮启用
        //else if (buttonName == "寻车" && isEnabled == true) {
        //    //记住车位与取出方式显示
        //    $("#divRememberParking").show();
        //    $("#IsParkingType").val(isEnabled);
        //} else if (buttonName == "寻车" && isEnabled == false) {
        //    //记住车位与取出方式隐藏
        //    $("#divRememberParking").hide();78
        //    $("#IsParkingType").val(isEnabled);
        //}
    }

    var getUrlByVersion = function (defaultLink) {
        if (defaultLink != null) {
            if (version == 0) {
                return defaultLink.replace("mallcoo.cn/a/parking/", "mallcoo.cn/a/park/");
            } else {
                return defaultLink.replace("mallcoo.cn/a/park/", "mallcoo.cn/a/parking/");
            }
        }
        return "";
    }

    var getBoxCheck = function (id) {
        var $inputs = $(".checkbox-list .checkbox-inline input");
        var textValue = "";
        $inputs.each(function (index, item) {
            var $this = $(this);
            if ($this.prop("checked")) {
                textValue += $this.val() + (",");
            }
        });
        $('#' + id).val((textValue == "") ? "" : textValue.substring(0, textValue.length - 1));
    }

    //按钮id 对应code
    var buttonFunctionArray = [];
    buttonFunctionArray["2"] = "0";
    buttonFunctionArray["4"] = "2";
    buttonFunctionArray["3"] = "1";
    buttonFunctionArray["53"] = "4";
    buttonFunctionArray["5"] = "3";
    buttonFunctionArray["55"] = "5";
    buttonFunctionArray["56"] = "6";

    return {
        init: function (templateList) {
            parkPageTemplateList = templateList;
            handleEdit();
            formValidate();
            InitTxtArticle();
            //handleUploadify();
            window.ChangeParkingButton = ChangeParkingButton;
            window.EditTemplate = EditTemplate;
            window.OnSelected = OnSelected;
        },
        ShiftTop: ShiftTop,
        ShiftBotton: ShiftBotton,
        ShiftUp: ShiftUp,
        ShiftDown: ShiftDown,
        editParkingCategory: editParkingCategory,
        saveData: saveData,
        intilSelect: IntilSelect,
        getBoxCheck: getBoxCheck,
    };
}();
