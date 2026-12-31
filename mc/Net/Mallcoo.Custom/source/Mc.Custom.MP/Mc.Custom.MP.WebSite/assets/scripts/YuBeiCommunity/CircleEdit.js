var Edit = function () {
    var circleModel = JSON.parse($("#hidModel").val());
    //处理上传
    var handleUploadify = function () {
        //var folder = "mc";

        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForSmallImageUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 70, 1));
                        $("#SmallImage").val(App.img_folder + "/" + resJSON.filePath);
                        $("#photoUploadify").parent("div").siblings("span").remove();
                    });

                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("ThumbnailPhotoUploadify", "上传", 56, 25, "divThumbnailQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#ThumbnailPhotoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 1));
                        $("#BackGroundImage").val(App.img_folder + "/" + resJSON.filePath);
                        $("#ThumbnailPhotoUploadify").parent("div").siblings("span").remove();
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //列表图
        App.uploadifive("ListPhotoUrlUploadify", "上传", 56, 25, "divListQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#ListPhotoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 1));
                        $("#ListImage").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //初始化图片组件
        App.uploadifive("confirmImgUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传2MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 688) {
                        //    window.alert("请上传宽度为688px的图片");
                        //    return false;
                        //}
                        //if (ph != 1036) {
                        //    window.alert("请上传高度为1036px的图片");
                        //    return false;
                        //}
                        $("#confirmImg").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 120, 1));
                        $("#confirmImgUrl").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //初始化图片组件
        App.uploadifive("HomePageRecommendUploadify", "上传", 56, 25, "divHomePageRecommendForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传2MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 120) {
                            window.alert("请上传宽为120px,高为226px的图片");
                            return false;
                        }
                        if (ph != 226) {
                            window.alert("上传宽为120px,高为226px的图片");
                            return false;
                        }
                        $("#HomePageRecommendUrl").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
                        $("#HomePageRecommend").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemovePhoto').click(function () {
            $("#photoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
            $("#SmallImage").val('');
        });

        $('#btnThumbnailRemovePhoto').click(function () {
            $("#ThumbnailPhotoUrl").attr("src", $("#ThumbnailPhotoUrl").attr("defaultSrc"));
            $("#BackGroundImage").val('');
        });
        $('#btnListRemovePhoto').click(function () {
            $("#ListPhotoUrl").attr("src", $("#ListPhotoUrl").attr("defaultSrc"));
            $("#ListImage").val('');
        });
        $('#btnHomePageRecommend').click(function () {
            $("#HomePageRecommendUrl").attr("src", $("#HomePageRecommendUrl").attr("defaultSrc"));
            $("#HomePageRecommend").val('');
        });
    }

    var AddPhoto = function (id) {
        App.uploadifive("ThumbnailPhotoUploadify_" + id, "上传", 56, 25, "divCircleQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#img_" + id).attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 50, 1));
                        $("#phonto_" + id).val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

    };

    // 选择券
    var circleSelectCoupon = function () {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
            success: function (res) {
                $("#hxTitle").data("type", "1").text("新增券");
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowReward").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    var couponTemplate =
        "{{if(it!=null){}}"
        + " <tr data-type='{{=it.Type}}'>"
        + "<td>{{=it.ID}}</td>"
        + "<td>--</td>"
        + "<td class='line-limit-length'><span title='{{=it.Name}}'>{{=it.Name}}</span></td>"
        + "<td>{{=it.TypeName}}</td>"
        + "<td>{{=it.StoreCount}}</td>"
        + "<td>{{=it.StoreOverCount}}</td>"
        + "<td data-val='1' data-srcval='1'><a class='btn btn-xs green' onclick='Edit.updatePutInCount(this)'><i class='icon-edit icon-white'></i><span>1</span></a></td>"
        + "<td>1</td>"
        + "<td>{{=it.MallOrShopName}}</td>"
        + "<td>{{=(it.IsPwdForVerify?'是':'否')}}<input type='hidden' value='{{=it.IsPwdForVerify}}'></td>"
        + "<td><input name='rank' class='form-control'  style='width: 50px;text-align: center;' value='0' onkeyup='this.value=this.value.replace(/\D/g,'0')' /></td >"
        + "<td><img src='" + $("#defaultImg").val() + "' style='width: 46px;height:34px;' class='pic' id='img_{{=it.ID }}' /><input type='hidden' id='phonto_{{=it.ID}}'  value=''/></td>"
        + "<td style='display: none;'><input value='{{=it.YXQ}}' /></td>"
        + "<td>"
        + "<div class='col-md-6'>"
        + "<div class='fileupload fileupload-new' style='height: 10px;' data-provides='fileupload'>"
        + "<div style='height:50px;'>"
        + "<input type='file' style='display: none;' id='ThumbnailPhotoUploadify_{{=it.ID}}' name='Uploadify'/>"
        + "</div>"
        + "</div>"
        + "<div id='divCircleQueueForUploadify' style='margin-top:5px;display:none;'></div>"
        + "</div>"
        + "<a class='btn btn-default' onclick='Edit.deleteCouponRow(this)' style='height: 26px;line-height: 13px;font-size: 13px;margin-top:5px;'>删除</a>"
        + "</td>"
        + " </tr>"
        + "{{}}}";

    var headerBannerTemplate = "{{if(it!=null){}}"
        + "{{for(var i in it){}}"
        + " <tr>"
        + "        <td>{{=(parseInt(i)+1)}}</td>"
        + "                  <td><img style='width:60px;' src='{{= App.ImgBaseURL + App.img_folder + '/'+ App.getNewImage(it[i].Photo, 60, 1)}}'/><input type='hidden' value='{{=it[i].Photo}}'></td>"
        + "                 <td>{{=it[i].Name}}</td>"
        + "                 <td>{{=it[i].Link}}</td>"
        + "                 <td><a href='javascript: void(0);' target='_self' class='c-sort-row' onclick = 'Edit.moveUpFuncItem({{=i}},1,this)'><i class='fa fa-angle-up'></i></a><a href='javascript:void(0);' class='c-sort-row'onclick='Edit.moveDownFuncItem({{=i}},1,this)'><i class='fa fa-angle-down'></i></a></td>"
        + "                 <td><a href='javascript: void(0); ' class='btn default btn-xs purple' onclick = 'Edit.editFuncItem({{=i}},1); '><i class='icon-edit'></i>编辑</a><a href='javascript: void (0); ' class='btn default btn-xs black'  onclick = 'Edit.delFuncItem({{=i}},1);'><i class='icon-trash'></i>删除</a></td>"
        + "              </tr>"
        + "               {{}}}"
        + "               {{}}}";


    //排序-上
    var moveUpFuncItem = function (index, code, obj) {
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getCurItemList(code)
            list[index] = list.splice(index - 1, 1, list[index])[0];
            formatTable(code, list)
        }
    }
    //排序-下
    var moveDownFuncItem = function (index, code, obj) {
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getCurItemList(code)
            list[index] = list.splice(index + 1, 1, list[index])[0];
            formatTable(code, list)
        }
    }

    // 添加券
    var doAddContent = function () {
        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            return;
        }
        //是否已添加
        var isadded = false;
        $.each($("#tblCoupon tbody tr").find("td:eq(0)"), function (index, item) {
            if ($.trim($(item).text()) == selectedCoupon.ID) {
                isadded = true;
                App.showTips("券" + selectedCoupon.Name + "已添加,请勿重复添加!");
                return false;
            }
        });
        if (isadded) {
            return;
        }
        $('#divShowReward').modal('hide');
        var list = doT.template(couponTemplate);
        $("#tblCoupon tbody").append(list(selectedCoupon));
        //绑定当前行上传按钮
        AddPhoto(selectedCoupon.ID);
        var count = $("#hidCounponCount").val();
        $("#hidCounponCount").val(parseInt(count) + 1);
    }
    var deleteCouponRow = function (target) {
        var pageContent = $('form')
        var putid = $(target).attr("data-id");
        //有投放ID调用投放接口删除已投放的券
        if (putid != null && putid != "" && putid > 0) {
            var postData =
            {
                putid: putid,
                circle: circleModel
            };

            $.ajax({
                type: "Post",
                xhrFields: { withCredentials: true },
                url: "/YuBei/DeleteCoupon",
                data: postData,
                success: function (res) {
                    if (res.resulMsg == "") {
                        alert("删除券成功");
                        App.unblockUI(pageContent);
                    } else {
                        alert(res.resulMsg);
                        App.unblockUI(pageContent);
                    }
                },
                error: function (res) {
                    App.showTips('删除券失败');
                    App.unblockUI(pageContent);
                }
            });
        }

        $(target).closest("tr").remove();
        var count = $("#hidCounponCount").val();
        $("#hidCounponCount").val(parseInt(count) - 1);
    }
    var CouponSingleCheck = function (target) {
        var cval = $(target).val();
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("单次发放数量需为正整数!");
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(5)").data("val") || "0");
        if (!(canUse > 0)) {
            $(target).val("");
            App.showTips("请先输入投放量!");
            return;
        }
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("单次发放数量不可大于投放量!");
            $(target).val(canUse);
            return;
        }
    }
    //格式化表格
    var formatTable = function (code, list) {
        console.log(code, list)
        if (code == 1) {
            $("#divFuncItems_FocusPhoto table tbody").empty()
            var doTTemplate = doT.template(headerBannerTemplate);
            console.log(doTTemplate(list))
            $("#divFuncItems_FocusPhoto table tbody").append(doTTemplate(list));
            $("#divFuncItems_FocusPhoto table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
            $("#divFuncItems_FocusPhoto table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
            $("#hidBannerImgCount").val(list.length)
        } 
    }

    $('#btnSave').click(function () {
        var form = $('#formMedal');
        if (form.validate().form()) {
            var pageContent = $('form');
            var bannerList = getCurItemList(1);
            var couponList = getCurItemList(3);
            App.blockUI(pageContent, false);
            var formData = form.serializeObject();
            var id = $("#hidCircleId").val();
            var cicleNo = $("#hidCircleNo").val();
            var label = $("#Label").val();
            circleModel.Id = id;
            circleModel.MallID = Menu.mallID;
            circleModel.CircleNo = cicleNo;
            circleModel.Name = formData.Name;
            circleModel.Desc = formData.Desc;
            circleModel.SmallImage = formData.SmallImage;
            circleModel.BackGroundImage = formData.BackGroundImage;
            circleModel.ListImage = formData.ListImage
            circleModel.BaseJoinCount = formData.BaseJoinCount;
            circleModel.Rank = formData.Rank;
            circleModel.Label = label;
            circleModel.CouponList = couponList;
            circleModel.BannerList = bannerList;
            circleModel.EnglishName = formData.EnglishName;
            circleModel.HomePageRecommend = formData.HomePageRecommend;

            $.ajax({
                type: "Post",
                xhrFields: { withCredentials: true },
                url: "/YuBei/SaveCircle",
                data: circleModel,
                success: function (res) {
                    if (res.resulMsg == "") {
                        App.showTips('操作成功！', 2000, function () {
                            window.location.href = "/YuBei/CircleList?mallID=" + Menu.mallID + "&groupID=" + App.getQueryStringByName('groupID');
                        });
                        App.unblockUI(pageContent);
                    } else {
                        App.showTips(res.resulMsg)
                        App.unblockUI(pageContent);
                    }
                },
                error: function (res) {
                    App.showTips('保存数据失败!');
                    App.unblockUI(pageContent);
                }
            });
        }
    });
    //获取
    var getCurItemList = function (code) {
        var curList = []
        if (code == 1) {//获取头组件banner
            $("#divFuncItems_FocusPhoto table tbody tr").each(function () {
                var title = $(this).find("td:eq(2)").text()
                var link = $(this).find("td:eq(3)").text()
                var imgUrl = $(this).find("td:eq(1) input").val()
                curList.push({
                    Name: title,
                    Link: link,
                    Photo: imgUrl
                })
            })
        }
        //圈子包含的券
        if (code == 3) {
            $("#tbCouponList tr").each(function (index, item) {
                var ruleID = $(item).find("td").eq(0).text();//券编码
                var putID = $(item).find("td").eq(1).text(); //券投放ID
                var name = $(item).find("td").eq(2).text().trim();//券名称
                var storeCount = $(item).find("td").eq(4).text();//库存
                var storeOverCount = $(item).find("td").eq(5).text();//可用库存
                var putInCount = $(item).find("td").eq(6).text();//投放量
                var remainCount = $(item).find("td").eq(7).text();//剩余量
                var mallOrShopName = $(item).find("td").eq(8).text();//发放方
                var isPwdForVerify = $(item).find("td").eq(9).find("input").val();//是否支持口令验证
                var rank = $(item).find("td").eq(10).find("input").val();//权重
                var type = $(item).attr("data-type");//券种类
                var photo = $(item).find("td").eq(11).find("input").val();//图片
                var yxq = $(item).find("td").eq(12).find("input").val().trim();//有效期
                yxq = yxq != "undefined" ? yxq : "";
                var circleNo = $("#hidCircleNo").val();//圈子编号
                var ucount = $(item).find("td").eq(6).data("ucount");//更改投放数
                var pushTime = $(item).attr("data-pushtime");
                curList.push({
                    RuleID: ruleID,
                    PutID: putID,
                    Name: name,
                    CircleNo: circleNo,
                    StoreCount: storeCount,
                    StoreOverCount: storeOverCount,
                    PutInCount: putInCount,
                    RemainCount: remainCount,
                    MallOrShopName: mallOrShopName,
                    IsPwdForVerify: isPwdForVerify,
                    Type: type,
                    ValidityPeriod: yxq,
                    Rank: rank,
                    Photo: photo,
                    UpdatePutInCount: ucount,
                    pushTime: pushTime
                })
            })
        }
        return curList;
    }
    //修改投放量
    var updateCountRow;
    var UpdatePutInCount = function (target) {
        updateCountRow = target;
        $("#UpdatePutInCount").val("");
        $("#UpdatePutInCount").closest('.form-group').removeClass('has-error');
        $("#divUpdatePutIn").modal("show");
    }
    //保存修改
    var DoUpdatePutInCount = function () {
        var count = $("#UpdatePutInCount").val();
        var newpuCount = parseInt($(updateCountRow).closest("td").data("ucount") || "0");
        if (count != "" && !/^-?\d+$/.test(count)) {
            //App.showTips("调整投放量需为整数!");
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        if (parseInt(count) < 0 || count == "") {
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        var zf = $("input[name='updatestock']:checked").val();
        if (zf == 'False') {
            count = "-" + count;
        }

        if (parseInt(count) != 0) {
            //投放量
            var allCount = parseInt($(updateCountRow).find("span").text());
            if (allCount + parseInt(count) <= 0) {
                $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
                $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">投放量不能小于0!</span>');
                return;
            }
            //剩余量
            var remainCount = parseInt($(updateCountRow).closest("tr").find("td:eq(7)").text());
            if (remainCount + parseInt(count) <= 0) {
                $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
                $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">剩余量不能小于0!</span>');
                return;
            }
            //可用库存
            var canUse = parseInt($(updateCountRow).closest("tr").find("td:eq(5)").text());
            var updateUse = allCount + parseInt(count);
            if (updateUse > canUse) {
                $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
                $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">投放量不可大于可用数量!</span>');
                return;
            }

            newpuCount = newpuCount + parseInt(count);
            $(updateCountRow).closest("td").data("ucount", newpuCount);
            $(updateCountRow).closest("tr").find("td:eq(5)").data("val", parseInt(allCount + parseInt(count)));
            $(updateCountRow).closest("tr").find("td:eq(7)").text(parseInt(remainCount + parseInt(count)))
            $(updateCountRow).find("span").text(parseInt(allCount + parseInt(count)));
        }
        updateCountRow = null;
        $("#divUpdatePutIn").find(".help-block").remove();
        $(".has-error").removeClass("has-error");
        $("#formCoupon").validate().resetForm();
        $("#divUpdatePutIn").modal("hide");
    }

    ///弹出地址框
    var doshowConfirmContent = function (code, content, index) {
        var pageContent = $('#divComContent');
        App.blockUI(pageContent, false);
        if (code == 5) {
            $("#contentPictureImg").attr("src", $("#contentPictureImg").attr("defaultsrc"))
            $(":input", "#divConfirmConFrom")
                .not(":button", ":reset", "hidden", "submit")
                .val("")
                .removeAttr("checked")
                .removeAttr("selected");
            if (content) {
                $("#confirmCode").val(code)
                $("#confirmIndex").val(index)
                $("#newsTitle").val(content.Name)
                $("#btnName").val(content.Photo)
                $("#newsLinkUrl").val(content.Link);
            }
            $("#divConfirmCon_FuncItem").modal("show");
            App.unblockUI(pageContent);
        } else if (code == 1) {
            $("#confirmImg").attr("src", $("#confirmImg").attr("defaultsrc"))
            $(":input", "#divConfirmFrom")
                .not(":button", ":reset", "hidden", "submit")
                .val("")
                .removeAttr("checked")
                .removeAttr("selected");
            if (content) {
                $("#divConfirmFrom #confirmCode").val(code)
                $("#divConfirmFrom #confirmIndex").val(index)
                $("#confirmTitle").val(content.Name)
                $("#confirmImg").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(content.Photo, 180, 1));
                $("#confirmImgUrl").val(content.Photo)
                $("#confirmLinkUrl").val(content.Link)
            }
            $("#divConfirm_FuncItem").modal("show");
            App.unblockUI(pageContent);
        } else if (code == 2) {
            $(":input", "#divConfirmNewsFrom")
                .not(":button", ":reset", "hidden", "submit")
                .val("")
                .removeAttr("checked")
                .removeAttr("selected");
            if (content) {
                $("#confirmConIndex").val(index)
                $("#newsTitle").val(content.title)
                $("#btnName").val(content.btnName)
                $("#newsLinkUrl").val(content.link)
            }
            $("#divConfirmNews_FuncItem").modal("show");
            App.unblockUI(pageContent);
        }

    }

    var handleEdit1 = function () {
        var form = $("#divConfirmFrom")
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                //confirmTitle: {
                //    required: true,
                //    maxlength: 20,
                //},
                confirmImgUrl: {
                    required: true
                },
                //confirmLinkUrl: {
                //    required: true
                //}
            },
             messages: {
                confirmTitle: {
                    required: "请输入标题"
                },
                confirmImgUrl: {
                    required: "请上传图片"
                },
                confirmLinkUrl: {
                    required: "请输入跳转链接"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

    }

    var ColoseFuncItem = function ()
    {
        $(".has-error").removeClass("has-error");
        $("#divConfirmFrom").validate().resetForm(); 
    }

    var ClosePutInCount = function ()
    {
        $("#divUpdatePutIn").find(".help-block").remove();
        $(".has-error").removeClass("has-error");
        $("#formCoupon").validate().resetForm();
        $("#divUpdatePutIn").modal("hide");
    }

    //弹出框保存内容
    var doAddConfirmContent = function (code) {
        handleEdit1()
        var form = $("#divConfirmFrom")
        if (form.validate().form()) {
            var code = $("#confirmCode").val()
            var index = $("#confirmIndex").val()
            var confirmTitle = $("#confirmTitle").val()
            var confirmLinkUrl = $("#confirmLinkUrl").val()
            var confirmImg = $("#confirmImgUrl").val()
            var confirmImgUrl = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(confirmImg, 60, 1)
            var list = getCurItemList(1)
            if (index) {
                list[index] = {
                    Name: confirmTitle,
                    Link: confirmLinkUrl,
                    Photo: confirmImg
                }
            } else {
                list.push({
                    Name: confirmTitle,
                    Link: confirmLinkUrl,
                    Photo: confirmImg
                })
            }
            formatTable(1, list);
            $("#divConfirm_FuncItem").modal('hide')
        } else {
            console.log("验证未通过")
        }

    }

    //$("#btnCancel").on("click", function () {
    //    window.close();
    //});

    //编辑
    var editFuncItem = function (index, code) {
        var list = getCurItemList(code)
        if (list[index]) {
            doshowConfirmContent(code, list[index], index)
        }
    }
    //删除
    var delFuncItem = function (index, code) {
        var list = getCurItemList(code)
        list.splice(index, 1)
        formatTable(code, list)
    }

    //删除图片
    var delConfirmImg = function (obj) {
        var $imgInput = $(obj).siblings("input")
        var $img = $(obj).parent().siblings(".fileupload-new").find("img")
        $imgInput.val("");
        $img.attr("src", $img.attr("defaultsrc"))
    }

    function GetCicleNameLength(that, maxLenth) {
        //当前输入字数
        var currentInputLength = $(that).val().length;
        $("#ciclenameLenth").html("当前已经输入" + currentInputLength + "字");
        if (currentInputLength > maxLenth) {
            var rangeoutlenth = currentInputLength - maxLenth;
            $(that).parent().find(".ciclenameLenth").html("当前输入" + currentInputLength + "字,超出<span style='color:red;'>" + rangeoutlenth + "</span>字");
        } else {
            $(that).parent().find(".ciclenameLenth").html("当前已经输入" + currentInputLength + "字");
        }
    }

    function getCicleEnglishNameLength(that, maxLenth) {
        //当前输入字数
        var currentInputLength = $(that).val().length;
        $("#cicleEnglishNameLenth").html("当前已经输入" + currentInputLength + "字");
        if (currentInputLength > maxLenth) {
            var rangeoutlenth = currentInputLength - maxLenth;
            $(that).parent().find(".cicleEnglishNameLenth").html("当前输入" + currentInputLength + "字,超出<span style='color:red;'>" + rangeoutlenth + "</span>字");
        } else {
            $(that).parent().find(".cicleEnglishNameLenth").html("当前已经输入" + currentInputLength + "字");
        }
    }

    function HideInputLenth()
    {
        $(".ciclenameLenth").html("");
    }
    //更新
    var update = function () {
        var form = $('#formMedal');
        if (form.validate().form()) {
            var pageContent = $('form');
            var bannerList = getCurItemList(1);
            App.blockUI(pageContent, false);
            var formData = form.serializeObject();
            var id = $("#hidCircleId").val();
            var cicleNo = $("#hidCircleNo").val();
            var label = $("#Label").val();
            circleModel.Id = id;
            circleModel.MallID = Menu.mallID;
            circleModel.CircleNo = cicleNo;
            circleModel.Name = formData.Name;
            circleModel.Desc = formData.Desc;
            circleModel.SmallImage = formData.SmallImage;
            circleModel.BackGroundImage = formData.BackGroundImage;
            circleModel.ListImage = formData.ListImage
            circleModel.BaseJoinCount = formData.BaseJoinCount;
            circleModel.Rank = formData.Rank;
            circleModel.Label = label;
            circleModel.BannerList = bannerList;
            circleModel.EnglishName = formData.EnglishName;
            circleModel.HomePageRecommend = formData.HomePageRecommend;

            $.ajax({
                type: "Post",
                xhrFields: { withCredentials: true },
                url: "/YuBei/UpdateBaseCircle",
                data: circleModel,
                success: function (res) {
                    if (res.resulMsg == "") {
                        App.showTips('操作成功！', 2000, function () {
                            window.location.href = "/YuBei/CircleList?mallID=" + Menu.mallID + "&groupID=" + App.getQueryStringByName('groupID');
                        });
                        App.unblockUI(pageContent);
                    } else {
                        App.showTips(res.resulMsg)
                        App.unblockUI(pageContent);
                    }
                },
                error: function (res) {
                    App.showTips('保存数据失败!');
                    App.unblockUI(pageContent);
                }
            });
        }
    }
    return {
        init: function () {
            handleUploadify();
            validateForm();
        },
        circleSelectCoupon: circleSelectCoupon,
        doAddContent: doAddContent,
        deleteCouponRow: deleteCouponRow,
        couponSingleCheck: CouponSingleCheck,
        addPhoto: AddPhoto,
        updatePutInCount: UpdatePutInCount,
        DoUpdatePutInCount: DoUpdatePutInCount,
        editFuncItem: editFuncItem,
        delFuncItem: delFuncItem,
        doshowConfirmContent: doshowConfirmContent,
        doAddConfirmContent: doAddConfirmContent,
        moveUpFuncItem: moveUpFuncItem,
        moveDownFuncItem: moveDownFuncItem,
        delConfirmImg: delConfirmImg,
        coloseFuncItem: ColoseFuncItem,
        closePutInCount: ClosePutInCount,
        getCicleNameLength: GetCicleNameLength,
        hideInputLenth: HideInputLenth,
        update: update,
        getCicleEnglishNameLength: getCicleEnglishNameLength
    };

}();

//表单校验
function validateForm() {
    var form = $("#formMedal");
    //validate初始化
    var error = $('.alert-danger', form);
    var success = $('.alert-success', form);
    $(form).validate({
        errorElement: 'span',
        errorClass: 'help-block',
        focusInvalid: true,
        ignore: "",
        rules: {
            Name: {
                required: true,
                minlength: 2,
                maxlength:40
            },
            Desc: {
                required: true,
                maxlength: 40
            },
            SmallImage: {
                required: true
            },
            BackGroundImage: {
                required: true
            },
            ListImage: {
                required: true
            },
            //hidCounponCount: {
            //    required: true,
            //    min: 2
            //},
            hidBannerImgCount:
            {
               // required: true,
                max: 4
            }
        },
        messages: {
            Name:
            {
                required: "请填写圈子名称",
                minlength: jQuery.format("圈子名称只能输入 2 到 40个文字"),
                maxlength: jQuery.format("圈子名称只能输入 2 到 40个文字"),
            },
            Desc:
            {
                required: "请输入简介",
                maxlength: jQuery.format("简介最多输入{0}个文字")
            },
            SmallImage: "请上传圈子缩略图",
            BackGroundImage: "请上传圈子背景图",
            ListImage:"请上传列表图",
            //hidCounponCount: "券不能为空且至少选择两张以上",
            hidBannerImgCount:"活动图片最多上传4张"
        },
        invalidHandler: function (event, validator) {
            success.hide();
            error.show();
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
        },
        success: function (label) {
            label.closest('.form-group').removeClass('has-error'); // set success class to the control group
        },
        submitHandler: function (form) {
            success.show();
            error.hide();
        }
    });
}
