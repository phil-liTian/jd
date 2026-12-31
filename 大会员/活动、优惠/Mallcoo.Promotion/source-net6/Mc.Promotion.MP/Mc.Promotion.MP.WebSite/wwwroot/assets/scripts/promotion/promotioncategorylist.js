var PromotionCategoryList = function () {
    var form = $('#form');
    var selNodePosition = 0;

    var success = function (operation) {
        //operation 保存/删除等等
        $('#modal_tip_body').html(operation+'成功!');
        $('#modal_tip').modal('show');
        setTimeout(function () {
            $('#modal_tip').modal('hide');
            window.location.reload();
        }, 2000);
    };
    var fail = function (operation,res) {
        $('#modal_tip_body').html(operation + '失败，请重试!' + res.err);
        $('#modal_tip').modal('show');
        setTimeout(function () {
            $('#modal_tip').modal('hide');
            window.location.reload();
        }, 3000);
    }
    var error = function (operation,res) {
        $('#modal_tip_body').html(operation + '异常，请重试!' + res.statusText + "("+res.status+")，"+ res.responseText);
        $('#modal_tip').modal('show');
        //setTimeout(function () {
        //    $('#modal_tip').modal('hide');
        //}, 2000);
    }

    //勾选图片效果
    //$("#form .selectImg").bind("mouseover", function () {
    //    $(this).addClass("hover");
    //});

    //$("#form .selectImg").bind("mouseout", function () {
    //    $(this).removeClass("hover");
    //});

    //$("#form .selectedRight").bind("click", function () {
    //    $(this).parents(".selectImg").siblings().removeClass("actived");
    //    $(this).parents(".selectImg").addClass("actived");
    //});
    //$("#form .mask").bind("click", function () {
    //    $(this).parents(".selectImg").siblings().removeClass("actived");
    //    $(this).parents(".selectImg").addClass("actived");
    //});


    var showJSTree = function () {
        var postData = {
            mallId: $("#MallID").val(),
            usedForType: $('#usedForType').val()
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/a/hui/Promotion/GetPromotionCategoryList_JSTree",
            success: function (res) {
                if (res != null && res != "") {
                    tree_create(res.data);
                    if (res.success == false) {
                        $('#modal_tip_body').html(res.err);
                        $('#modal_tip').modal('show');
                    }
                }
                else {
                    tree_create(null);
                }
            },
            error: function (res) {

                $('#modal_tip_body').html('搜索失败，请重试!'+res.responseText);
                $('#modal_tip').modal('show');
                //setTimeout(function () {
                //    $('#modal_tip').modal('hide');
                //}, 2000);
            }
        });
    };

    //创建树
    var tree_create = function (data) {

        $("#tree_category").jstree({
            "core": {
                "themes": {
                    "responsive": false
                },
                // so that create works
                "check_callback": true,
                'data':data
            },
            "types": {
                "default": {
                    "icon": false//"fa fa-folder icon-state-warning icon-lg"
                },
                "file": {
                    "icon": "fa fa-file icon-state-warning icon-lg"
                }
            },
            "state": { "key": "demo2" },
            "plugins": ["dnd", "state", "types"],//["contextmenu", "dnd", "state", "types"]
           
        });

        var ref = $('#tree_category').jstree(true);
        ref.select_node('-1');

        //选中事件处理
        $("#tree_category").bind("select_node.jstree", function (e, data) {
            form.show();
            var ref = $('#tree_category').jstree(true);
            //初始化编辑页面
            var ID = data.selected[0];
            var sel = ref.get_selected();
            //if (ID == "-1" || data.selected.length>1) {//根节点
            //    form.hide();
            //    return;
            //}
            //else {
            //    form.show();
            //}
            var parentID = ref.get_parent(data.selected);
            var pathLevel = ref.get_path(sel).length;
            //本身为根节点，即无父节点，根节点的parentID = -1
            if (parentID == "#") {
                parentID = -1;
                if ($("#hid_its").val() == "1") {
                    $("#spName").html("首页标题");
                }
                $('#cb_NotShowInList').closest('.form-group').hide();
                $('#IsLookBackShow').closest('.form-group').show();
                $('#IsOpenActFilterTag').closest('.form-group').show();
                $('#noticeDiv').show();
				$('#IsSupportBilling').closest('.form-group').show();
            }
            else {
                if ($("#hid_its").val() == "1") {
                    $("#spName").html("分类名称");
                }
                $('#cb_NotShowInList').closest('.form-group').show();
                $('#IsLookBackShow').closest('.form-group').hide();
                $('#IsOpenActFilterTag').closest('.form-group').hide();
                $('#noticeDiv').hide();
				$('#IsSupportBilling').closest('.form-group').hide();
            }

            $('#ID').val(ID);
            $('#ParentID').val(parentID);
            $('#Name').val(ref.get_text(data.selected));
            $.uniform.update($("#cb_NotShowInList").attr("checked", false))
            $(".selectImg.actived").removeClass("actived");
            $("#img_TypeIcon").attr("src", App.FullDefaultSrc);
            $('#hi_TypeIcon').val('');
            $("#img_Photo").attr("src", App.FullDefaultSrc);
            $('#hi_Photo').val('');
            $("#img_CalendarBGImg").attr("src", App.FullDefaultSrc);
            $('#hi_CalendarBGImg').val('');


            $('#Level').val('');
            $('#Rank').val('');
            $.uniform.update($("input[name='bonusRadio']").attr("checked", false));
            $(".selectImg").hide();
            typeid = "";
            if (ID > 0) {
                var model = getDetail(ID);
                if (model != null) {
                    if (model.PromotionDisplayStyle!=null) {
                        $("#div_" + model.PromotionDisplayStyle).show();
                        $.uniform.update($("#minusBonusRadio" + model.PromotionDisplayStyle).attr("checked", true));
                        typeid = model.PromotionDisplayStyle;
                    }

                    $.uniform.update($("#cb_NotShowInList").attr("checked", model.NotShowInList))
                    //分类图标
                    if (model.TypeIcon != null && model.TypeIcon != "") {
                        $("#img_TypeIcon").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(model.TypeIcon, 100, 100));
                    }
                    $('#hi_TypeIcon').val(model.TypeIcon);
                    //头图
                    if (model.Photo != null && model.Photo != "") {
                        $("#img_Photo").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(model.Photo, 500, 1));
                    }
                    $('#hi_Photo').val(model.Photo);
                    //日历背景图片
                    if (model.CalendarBGImg != null && model.CalendarBGImg != "") {
                        $("#img_CalendarBGImg").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(model.CalendarBGImg, 500, 1));
                    }
                    $('#hi_CalendarBGImg').val(model.CalendarBGImg);

                    $('#Level').val(model.Level);
                    $('#Rank').val(model.Rank);
                    $("#txtPhotoWidth").val(model.PhotoWidth);
                    $("#txtPhotoHeight").val(model.PhotoHeight);
                    $("#txtMidPhotoForListWidth").val(model.MidPhotoForListWidth);
                    $("#txtMidPhotoForListHeight").val(model.MidPhotoForListHeight);

                    $.uniform.update($("[name='SendTimeType']" + ":checked").attr("checked", false));
                    $.uniform.update($($("[name='SendTimeType']" + "[value=" + model.SendTimeType + "]")).attr("checked", true));
                    if (model.SendTimeType == 1) {
                        $("#PreDays").val(model.PreDays);
                        $("#advTime").val(model.PreTime);
                        $("#advHours").val("");
                        $("#advHours").attr("readOnly", true);
                    } else {
                        $("#PreDays").val("");
                        $("#advTime").val("");
                        $("#advHours").val(model.PreHours);
                        $("#PreDays").attr("readOnly", true);
                        $("#advTime").attr("readOnly", true);
                    }
                    doToggle("IsLookBackShow", model.IsLookBackShow);
                    doToggle("IsOpenActFilterTag", model.IsOpenActFilterTag);
                    doToggle("IsNotShowInHome", model.IsNotShowInHome);
                    if ($("#usedForType").val() == "Activity") {
                        if (Menu.site_HuiUrl == "") {
                            Menu.site_HuiUrl = "https://m.mallcoo.cn/a/hui/";
                        }
                        var copyUrl = Menu.site_HuiUrl + model.MallID + "/promotion/list?cateID=" + model.ID + "&t=1&orderF=5&subCateID=-1&isNew=true";
                        $("#txtCategoryUrl").val(copyUrl);
                    }
                    doToggle("IsSupportBilling", model.ID > 0 && model.ParentID == -1 ? model.IsSupportBilling:false);
                    doToggle("IsSupportMerchantCreation", model.IsSupportMerchantCreation);
                    if (model.IsSupportMerchantCreation) {
                        doToggle("IsOpenMerchantReview", model.IsOpenMerchantReview);
                    } else {
                        $("#divIsOpenMerchantReview").hide();
                        doToggle("IsOpenMerchantReview", false);
                    }
                    doToggle("IsAntiBrushing", model.IsAntiBrushing);
                    doToggle("IsEnableSliderVerification", model.IsAntiBrushing ? model.IsEnableSliderVerification : false);
                    if (model.ID > 0 && model.ParentID == -1 ? model.IsSupportBilling : false) {
                        $("#billingDiv").show();
                    } else {
                        $("#billingDiv").hide();
                    }
                    $("#GoodsClassifyNo").val(model.GoodsClassifyNo);
                    if (model.GoodsNo == 0) {
                        $("#GoodsNo").val("");
                    } else {
                        $("#GoodsNo").val(model.GoodsNo);
                    }
                    $("#GoodsName").val(model.GoodsName);                   
                    if (model.GoodsRate == 0) {
                        $("#GoodsRate").val("");
                    } else {
                        $("#GoodsRate").val(model.GoodsRate);
                    }
                    $("#NormsName").val(model.NormsName);
                    $("#Unit").val(model.Unit);
                }
            }

            if (pathLevel == 2) {//只有一级有图标
                $('#img_TypeIcon').closest('.row').show();
                $('#IsNotShowInHome').closest('.row').show();
                $('#txtCategoryUrl').closest('.row').show();
            } else {
                $('#img_TypeIcon').closest('.row').hide();
                $('#IsNotShowInHome').closest('.row').hide();
                $('#txtCategoryUrl').closest('.row').hide();
            }

            if (parentID == -1) {//只有顶级有头图
                $('#img_Photo').closest('.row').show();
                $('#IsAntiBrushing').closest('.row').show();
                $('#IsSupportMerchantCreation').closest('.row').show();
                $('#img_CalendarBGImg').closest('.row').show();
                if ($("#IsAntiBrushing").is(":checked")) {
                    $('#divSliderVerification').show();
                } else {
                    doToggle("IsEnableSliderVerification", false);
                    $('#divSliderVerification').hide();
                }

                $(".photoCustomized").show();
            } else {
                $('#img_Photo').closest('.row').hide();
                $('#IsAntiBrushing').closest('.row').hide();
                $('#IsSupportMerchantCreation').closest('.row').hide();
                $('#img_CalendarBGImg').closest('.row').hide();
                $('#divSliderVerification').hide();
                $(".photoCustomized").hide();
            }

            //$(".selectImg").closest(".row").show();
            $("#btnDel").show();
            if (ref.is_parent(data.selected)) {
                ////有子分类的情况下，内容的展现方式隐藏
                //$(".selectImg").closest(".row").hide();
                //有子分类隐藏删除按钮
                $("#btnDel").hide();
            }

        });



        //移动事件处理
        $("#tree_category").bind("move_node.jstree", function (e, data) {
            console.info(e);
            console.info(data);
            if (data.parent == "#") {
                $('#modal_tip_body').html('无效操作，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                    window.location.reload();
                }, 3000);
                return;
            }

            //取得下一节点
            var nextid = getNextID(data.node.id);

            var parentID = data.parent;
            var postData = {
                id: data.node.id,
                parentID: parentID,
                position: data.position,
                nextid: nextid
            };

            //非叶子节点不能变更父节点（最多两级）
            //父节点为根节点或父节点的父节点为根节点（最多两级）
            var operation = "修改";
            $.ajax({
                type: "POST",
                data: postData,
                url: "/a/hui/Promotion/PromotionCategoryUpdateParent",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success == true) {
                            success(operation);
                            window.location.reload();
                        }
                        else {
                            //fail(operation, res);
                            $('#modal_tip_body').html(res.err);
                            $('#modal_tip').modal('show');
                            setTimeout(function () {
                                $('#modal_tip').modal('hide');
                                window.location.reload();
                            }, 3000);
                        }
                    }
                },
                error: function (res) {
                    $('#modal_tip_body').html(operation + '异常，请重试!' + res.err);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                        window.location.reload();
                    }, 3000);
                }
            });
        });

        $("#tree_category").bind("loaded.jstree", function (e, data) {
            //data.instance.open_all();//展开所有
            //展开一级菜单
            var rootID = data.instance.get_children_dom("#")[0].id;
            data.instance.open_node(rootID);
        });
    }

    //创建节点
    function tree_createnode() {
        var ref = $('#tree_category').jstree(true);
        var sel = ref.get_selected();
        if (!sel.length) { alert('请先选择一个节点'); return false; }
        sel = sel[0];
        if (ref.get_node("0")) { alert('存在未保存的新节点：' + ref.get_node("0").text); return false; }

        var pathLevel = ref.get_path(sel).length;
        if (!pathLevel) { alert('请先选择一个节点'); return false; }
        //至多建立四个一级分类；
        //if (pathLevel == 1 && ref.get_children_dom(sel).length >= 4) { alert('至多建立四个一级分类'); return false; }
        //一级分类下至多建立10个二级分类
        if (pathLevel == 2 && ref.get_children_dom(sel).length >= 10) { alert('一级分类下至多建立10个二级分类'); return false; }
        //无三级分类
        if (pathLevel >= 3) { alert('无三级分类'); return false; }

        //创建节点，取消所有选中，然后选中新节点，初始化编辑页面
        sel = ref.create_node(sel, { "id":"0", "text": "" });
        if (sel) {
            ref.deselect_all();
            ref.select_node(sel);//在选取事件处理方法中进行初始化编辑页面
        }

        return true;
    };

    //获取分类详情 同步访问
    function getDetail(id) {
        var model;
        var postData = {
            id: id,
            mallID: Tools.GetParam("mallid")
        };
        var operation = "获取分类详情";
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/a/hui/Promotion/GetPromotionCategory",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success == true) {
                        
                        //success(operation);
                        model = res.data;
                        model.PreTime = res.pretime;
                    }
                    else {
                        fail(operation,res);
                    }
                }
            },
            error: function (res) {
                error(operation,res);
            }
        });
        return model;
    }



    //添加分类事件
    $('#addCategory').click(function () {
        var isOK = tree_createnode();
        if (isOK) {
            $("#billingDiv").hide();
            $("#minusBonusRadio1").parent("span").addClass("checked");
            $("#div_1").show();
            typeid = 1;
        }
    });

    //改名事件
    $('#Name').change(function () {
        var newName = $(this).val();

        var cgID = $('#ID').val();

        var ref = $('#tree_category').jstree(true);
        ref.set_text(cgID, newName);
    });
    /**
     支持开票变更
     */
    $("#IsSupportBilling").change(function () {
        if ($("#IsSupportBilling").is(":checked")) {
            $("#billingDiv").show();
        } else {
            $("#GoodsClassifyNo").val("");
            $("#GoodsNo").val("");
            $("#GoodsName").val("");
            $("#GoodsRate").val("");
            $("#NormsName").val("");
            $("#Unit").val("");
            $("#billingDiv").hide();
        }
    });

    var getNextID = function(id){
        //取得下一节点
        var nextid;
        var ref = $('#tree_category').jstree(true);
        var next_dom = ref.get_next_dom(id);
        if (next_dom != false && next_dom.length>0) {
            nextid = next_dom[0].id;//上个节点id
        }
        if (nextid == "0") {//新节点则继续往下取
            nextid = getNextID(nextid);
        }
        return nextid;
    }

    //保存事件
    $('#btnSave').click(function () {
        if (!typeid) { alert("请选择内容展现方式"); return false; }

        //取得下一节点
        var nextid = getNextID($("#ID").val());

        var formJson = form.serializeObject();

        formJson.PromotionDisplayStyle = typeid;
        formJson.NotShowInList = $('#cb_NotShowInList').is(":checked");
        formJson.IsLookBackShow = $("#IsLookBackShow").is(":checked");
        formJson.IsOpenActFilterTag = $("#IsOpenActFilterTag").length > 0 ? $("#IsOpenActFilterTag").is(":checked") : false;
        formJson.IsNotShowInHome = $("#IsNotShowInHome").is(":checked");
		formJson.IsSupportBilling = $("#IsSupportBilling").is(":checked");
        if(formJson.Name==null || formJson.Name=="")
        {
            alert("分类名称不能为空");
            return
        }
        if (formJson.Name.length>15) {
            alert("分类名称必须在15个字以内");
            return
        }
        if (formJson.ParentID == -1 && formJson.Photo == "")
        {
            alert("根分类头图为必填");
            return
        }
        var sendType = $("input[name='SendTimeType']:checked").val();

		if (sendType == "1") {
            // 提前天
            if ($("#PreDays").val() == "" || $("#advTime").val() == "" || $("#advTime").val().indexOf("_") > -1) {
                alert("请输入消息通知推送时间");
                return
            }
        } else {
            // 提前小时
            if ($("#advHours").val() == "") {
                alert("请输入消息通知推送时间");
                return
            }
        }
        formJson.PreDays == "" ? (formJson.PreDays=0): formJson.PreDays;
        formJson.PreHours == "" ? (formJson.PreHours = 0) : formJson.PreHours;
        formJson.PhotoWidth == "" ? "750" : formJson.PhotoWidth;
        // 如果是活动且是一级菜单
        if (formJson.ParentID == -1 && $("#usedForType").val() == "Activity" && $("#IsSupportBilling").is(":checked")) {
            if (formJson.GoodsClassifyNo == "") {
                App.showTips("商品分类编码不能为空");
                return;
            }
            if (formJson.GoodsNo == "" || formJson.GoodsNo == "0") {
                App.showTips("商品编码不能为空");
                return;
            }
            if (formJson.GoodsName == "") {
                App.showTips("商品名称不能为空");
                return;
            }
            if (formJson.GoodsRate == "") {
                App.showTips("税率不能为空");
                return;
            }
            if (Number(formJson.GoodsRate) < 1 || Number(formJson.GoodsRate) > 99) {
                App.showTips("请输入正确得税率值");
                return;
            }
            if (formJson.Unit == "") {
                App.showTips("单位不能为空");
                return;
            }
        } else {
            formJson.GoodsClassifyNo = "";
            formJson.GoodsNo = 0;
            formJson.GoodsName = "";
            formJson.Unit = "";

        }
        if (formJson.ParentID == -1) {
            formJson.PhotoWidth = ($("#txtPhotoWidth").val() == "" || $("#txtPhotoWidth").val() == "0") ? "750" : $("#txtPhotoWidth").val();
            formJson.PhotoHeight = ($("#txtPhotoHeight").val() == "" || $("#txtPhotoHeight").val() == "0") ? "340" : $("#txtPhotoHeight").val();
            formJson.MidPhotoForListWidth = ($("#txtMidPhotoForListWidth").val() == "" || $("#txtMidPhotoForListWidth").val() == "0") ? "370" : $("#txtMidPhotoForListWidth").val();
            formJson.MidPhotoForListHeight = ($("#txtMidPhotoForListHeight").val() == "" || $("#txtMidPhotoForListHeight").val() == "0") ? "230" : $("#txtMidPhotoForListHeight").val();
        } else {
            formJson.PhotoWidth = 0;
            formJson.PhotoHeight = 0;
            formJson.MidPhotoForListWidth = 0;
            formJson.MidPhotoForListHeight = 0;
        }
		if (formJson.ParentID == -1 && $("#usedForType").val() == "Activity") {
            formJson.IsAntiBrushing = $("#IsAntiBrushing").is(":checked");
            formJson.IsEnableSliderVerification = $("#IsEnableSliderVerification").length > 0 ? $("#IsEnableSliderVerification").is(":checked") : false;
            formJson.IsSupportMerchantCreation = $("#IsSupportMerchantCreation").is(":checked");
            if (formJson.IsSupportMerchantCreation) {
                formJson.IsOpenMerchantReview = $("#IsOpenMerchantReview").is(":checked");
            } else {
                formJson.IsOpenMerchantReview = false;
            }
        } else {
            formJson.IsAntiBrushing = false;
            formJson.IsEnableSliderVerification = false;
            formJson.IsSupportMerchantCreation = false;
            formJson.IsOpenMerchantReview = false;
        }

        if (formJson.GoodsNo == "") {
            formJson.GoodsNo = 0;
        }
        if (formJson.GoodsRate == "") {
            formJson.GoodsRate = 0;
        }

        var operation = "保存";
        $.ajax({
            type: "POST",
            data: "postData=" + encodeURIComponent(JSON.stringify(formJson)) + "&nextid=" + nextid + "&mallID=" + Tools.GetParam("mallid"),
            url: "/a/hui/Promotion/DoPromotionCategoryEdit",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success == true) {
                        success(operation);
                    }
                    else {
                        fail(operation,res);
                    }
                }
            },
            error: function (res) {
                error(operation,res);
            }
        });
    });

    //删除事件
    $('#btnDel').click(function () {
        //if (window.confirm('确认删除') == false) {
        //    return false;
        //}
        var ref = $('#tree_category').jstree(true);
        var sel = ref.get_selected();
        if (!sel.length) { return false; }

        //不能删除根节点
        var pathLevel = ref.get_path(sel).length;
        if (pathLevel == 1) {
            alert('不能删除根节点');
            return false;
        }

        //当前分类下有子分类，请先删除子分类！
        if (ref.get_children_dom(sel).length > 0) {
            alert('当前分类下有子分类，请先删除子分类！');
            return false;
        }

        var selID = sel[0];

        //判断此分类是否存在活动
        var operation = "查此分类是否存在活动";
        if (selID > 0) {
            var postData = {
                usedForType: $('#usedForType').val(),
                categoryID: selID,
                parentCategoryID: $('#ParentID').val()
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/a/hui/Promotion/GetPromotionListByCategory",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success == true) {
                            if (res.hasPromotion == true) {//存在活动
                                $('#promIDList').html(res.promIDList);
                                $('#divConfirm .modal-body .normal').hide();
                                $('#divConfirm .modal-body .list').show();
                                $('#divConfirm').modal('show');

                                $("#btnConfirm").click(function () {
                                    doDelete(selID);
                                });
                            }else{
                                $('#divConfirm .modal-body .normal').show();
                                $('#divConfirm .modal-body .list').hide();
                                $('#divConfirm').modal('show');

                                $("#btnConfirm").click(function () {
                                    doDelete(selID);
                                });
                            }
                        }
                        else {
                            fail(operation, res);
                        }
                    }
                },
                error: function (res) {
                    error(operation, res);
                }
            });

        }
        else {
            $('#divConfirm .modal-body .normal').show();
            $('#divConfirm .modal-body .list').hide();
            $('#divConfirm').modal('show');

            $("#btnConfirm").click(function () {
                doDelete(selID);
            });
        }
    });

    //执行删除操作
    var doDelete = function (selID) {
        //未入库的节点直接删除节点即可
        if (selID == "0") {
            var ref = $('#tree_category').jstree(true);
            ref.delete_node(selID);
            $("#btnConfirm").unbind("click");
            window.location.reload();
        }
        else {
            var operation = "删除";
            $.ajax({
                type: "POST",
                data: "id=" + selID + "&mallID=" + Tools.GetParam("mallid"),
                url: "/a/hui/Promotion/PromotionCategoryDelete",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success == true) {
                            success(operation);
                        }
                        else {
                            //fail(operation, res);
                        }
                    }
                },
                error: function (res) {
                    //error(operation, res);
                }
            });
            $("#btnConfirm").unbind("click");
        }
    }

    //开关按钮操作
    var doToggle = function (obj, flag) {
        if ($("#" + obj).length == 0) { return; }
        if (flag == true) {
            $("#" + obj).parent().attr("class", "switch-on switch-animate");
            $("#" + obj).attr("checked", true);
        } else {
            $("#" + obj).parent().attr("class", "switch-off switch-animate");
            $("#" + obj).attr("checked", false);
        }
    };

    ////复制事件
    //$('#btnCopy').click(function () {
    //    window.clipboardData.setData("Text", $("#promIDList").html());//非ie用不了
    //});

    var typeid;
    var selectModule = function (id) {
        $(".selectImg").hide();
        $("#div_" + id).show();
        typeid = id;
        if (id==1) {
            $("#m1").show();
            $("#m5").hide();
        } else if (id==5) {
            $("#m1").hide();
            $("#m5").show();
        } else {
            $("#m1").hide();
            $("#m5").hide();
        }
    }

    //初始化图片相关数据
    var initImages = function () {
        //初始化分类图标上传控件
        $("#img_TypeIcon").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        /*MpTools.uploadifiveCustom("up_TypeIcon", "上传", 56, 25, "div_QueueForUploadify_TypeIcon", App.img_folder, App.UpLoadType.File,4, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw < 88 || pw != ph) {
                            window.alert("请上传宽、高 1:1，最小宽度 88 PX ，大小在4M 以内的图片。建议尺寸 88 PX * 88 PX。支持png/jpg/jpeg/gif格式，RGB模式。");
                            return false;
                        }
                     
                        $("#img_TypeIcon").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 100, 100));
                        $("#hi_TypeIcon").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });*/
        $('#btn_RemoveTypeIcon').click(function () {
            $("#img_TypeIcon").attr("src", App.FullDefaultSrc);
            $("#hi_TypeIcon").val('');
        });

        //初始化头图上传控件
        $("#img_Photo").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        /*MpTools.uploadifiveCustom("up_Photo", "上传", 56, 25, "div_QueueForUploadify_Photo", App.img_folder, App.UpLoadType.File,4, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;

                    App.imgLoad(upUrl, function (pw, ph,size) {
                        if (pw < 750 || (ph * 75!= pw * 34)) {
                            window.alert("请上传宽、高 75:34，最小宽度 750 PX ，大小在4M 以内的图片。建议尺寸 750 PX * 340 PX。支持png/jpg/jpeg/gif格式，RGB模式。");
                            return false;
                        }
                     
                      
                        $("#img_Photo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#hi_Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });*/
        //初始化日历背景图上传控件
        $("#img_CalendarBGImg").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        /*MpTools.uploadifiveCustom("up_CalendarBGImg", "上传", 56, 25, "div_QueueForUploadify_CalendarBGImg", App.img_folder, App.UpLoadType.File, 4, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;

                    App.imgLoad(upUrl, function (pw, ph, size) {
                        if (pw !=686 || ph!=110) {
                            window.alert("请上传尺寸686 PX * 110 PX的背景图，大小在2M 以内的图片。支持png/jpg/jpeg/gif格式，RGB模式。");
                            return false;
                        }


                        $("#img_CalendarBGImg").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#hi_CalendarBGImg").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });*/
        $('#btn_RemovePhoto').click(function () {
            $("#img_Photo").attr("src", App.FullDefaultSrc);
            $("#hi_Photo").val('');
        });
        $('#btn_RemoveCalendarBGImg').click(function () {
            $("#img_CalendarBGImg").attr("src", App.FullDefaultSrc);
            $("#hi_CalendarBGImg").val('');
        });

        //  var tips = MpTools.getUploadPhotoTips(1, 88, 88, 4);
        var tips = "";// MpTools.getUploadPhotoTips(30, 88, 88, 4);
        $("#spanTips_TypeIcon").html("请上传宽、高 1:1，最小宽度 88 PX ，大小在4M 以内的图片。建议尺寸 88 PX * 88 PX。支持png/jpg/jpeg/gif格式，RGB模式。");
     //   tips = MpTools.getUploadPhotoTips(1, 750, 340, 4);
        $("#spanTips_Photo").html("请上传宽、高 75:34，最小宽度 750 PX ，大小在4M 以内的图片。建议尺寸 750 PX * 340 PX。支持png/jpg/jpeg/gif格式，RGB模式。");
        //   tips = MpTools.getUploadPhotoTips(1, 750, 340, 4);
        $("#spanTips_CalendarBGImg").html("请上传尺寸686 PX * 110 PX 的背景图，大小在2M 以内的图片。支持png/jpg/jpeg/gif格式，RGB模式。");

        //$(".make-switch").bootstrapSwitch();

        $('.up_PhotoUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [75, 34],
                'autoCropWidth': 750,
                'autoCropHeight': 340,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "up_PhotoUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#img_Photo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hi_Photo").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
        // 日历
        $('.up_CalendarBGImgUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [686, 110],
                'autoCropWidth': 686,
                'autoCropHeight': 110,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "up_CalendarBGImgUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#img_CalendarBGImg").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hi_CalendarBGImg").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
        //分类图标
        $('.up_TypeIconUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
               //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [1, 1],
                'autoCropWidth': 88,
                'autoCropHeight': 88,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "up_TypeIconUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#img_TypeIcon").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hi_TypeIcon").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });

    };

    return {
        //main function to initiate the module
        init: function () {
            form.hide();
            showJSTree();
            //初始化图片相关数据
            initImages();
            window.selectModule = selectModule;

            $("#advTime").inputmask("datetime", {
                inputFormat: "HH:MM:ss",
                outputFormat: "HH:MM:ss",
                inputEventOnly: false,
                placeholder: '__ __ 000'
            });
            $("input[type='radio'][name='SendTimeType']").change(function () {
                var sendType = $("input[name='SendTimeType']:checked").val();
                if (sendType == "1") {
                    // 提前多少天
                    $("#PreDays").attr("readonly", false);
                    $("#advTime").attr("readonly", false);
                    $("#advHours").val("");
                    $("#advHours").attr("readonly", true);
                } else {
                    // 提前多少小时
                    $("#PreDays").val("");
                    $("#advTime").val("");
                    $("#PreDays").attr("readonly", true);
                    $("#advTime").attr("readonly", true);
                    $("#advHours").val("24");
                    $("#advHours").attr("readonly", false);
                }
            });
            $("#btnResetPhotoSize").click(function () {
                $("#txtPhotoWidth").val("750");
                $("#txtPhotoHeight").val("340");
                $("#txtMidPhotoForListWidth").val("370");
                $("#txtMidPhotoForListHeight").val("230");
            });
            $("#IsSupportMerchantCreation").change(function () {
                if ($("#IsSupportMerchantCreation").is(":checked")) {
                    $("#divIsOpenMerchantReview").show();
                } else {
                    doToggle("IsOpenMerchantReview", false);
                    $("#divIsOpenMerchantReview").hide();
                }
            });
            // 防刷验证开关变更时控制滑块验证开关的显示
            $("#IsAntiBrushing").change(function () {
                if ($("#IsAntiBrushing").is(":checked")) {
                    $("#divSliderVerification").show();
                } else {
                    doToggle("IsEnableSliderVerification", false);
                    $("#divSliderVerification").hide();
                }
                $.uniform.update();
            });
            $("#btnCopyCategoryUrl").click(function () {
                $("#txtCategoryUrl").select();
                document.execCommand("Copy");
                alert("复制成功");
               /* navigator.clipboard.writeText($("#txtCategoryUrl").val()).then(() => {
                    this.$message.success("复制成功");
                });*/
            });
        }

    };

}();