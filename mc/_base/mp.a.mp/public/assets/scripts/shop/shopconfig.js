var ShopConfig = function () {

    //向上排序
    var sortItemUp = function (item) {
        var $tr = $(item).parents("tr");
        if ($tr.index() != 0) {
            $tr.prev().before($tr);
            var formid = $(item).parents("form").attr("id");
            SetArrow(formid);
            //SetSort(formid);
        }

    }

    //向下排序
    var sortItemDown = function (item) {
        var trLength = $(item).parents("tbody").children().length;
        var $tr = $(item).parents("tr");
        if ($tr.index() != trLength - 1) {
            $tr.next().after($tr);
            var formid = $(item).parents("form").attr("id");
            SetArrow(formid);
            //SetSort(formid);
        }
    }

    //设置箭头状态
    function SetArrow(formid) {
        var length = $("#" + formid).find("tbody tr").length;
        $("#" + formid).find("tbody tr").each(function (i, value) {
            if (i == 1) {
                $(value).find("[name='SortUp']").attr("disabled", true);
            } else {
                $(value).find("[name='SortUp']").attr("disabled", false);
            }
            if (i == length - 1) {
                $(value).find("[name='SortDown']").attr("disabled", true);
            } else {
                $(value).find("[name='SortDown']").attr("disabled", false);
            }
        });
    }

    $('#btnSave').click(function () {
        saveInfo();
    });

    var saveInfo = function () {
        var pageContent = $("#FormShopConfig");
        App.blockUI(pageContent, false);

        var shopList = $("#shopList").val();
        if ($("#IsRecommendShop").is(":checked")) {
            if (!$("#Photo").val()) {
                App.showTips("请上传栏位标题图片");
                App.unblockUI(pageContent);
                return;
            }
            if (shopList == null) {
                App.showTips("请选择1-4个推荐商户");
                App.unblockUI(pageContent);
                return;
            }
        }
        if (shopList != null && shopList != "" && shopList.length > 4) {
            App.showTips("最多选择4个推荐商户");
            App.unblockUI(pageContent);
            return;
        } else if (shopList == null) {
            shopList = "";
        }
        var data = [];
        $.each($('#FormShopConfig tbody tr'), function (i, value) {
            data.push({
                IsChecked: $(value).find("td:eq(0) input").is(":checked"),
                ShopSort: Number($(value).find("td:eq(1) input").val()),
                Name: $(value).find("td:eq(2) input").val(),
            })
        });
        var rqData = "data=" + JSON.stringify(data)
            + "&IsBranWallEnable=" + $("#IsRecommendShop").is(":checked")
            + "&BranWallPhoto=" + $("#Photo").val() 
            + "&RecommendShopList=" + shopList 
            + "&ShopListDisplayType=" + $("input[name='ShopListStyle']:checked").val();
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Shop/SaveShopConfig?mallID=" + $("#MallID").val(),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.m === 1) {
                        App.showTips("保存成功！", 1500, function () {
                            // setTimeout(function () {
                            //     window.location.reload();
                            // });
                        })
                    }
                    else {
                        App.showTips(res.e);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
            }
        });
    }

    var handleEdit = function () {

        //初始化栏位标题图片
        App.uploadifive("up_ShopPhoto", "上传", 56, 25, "div_QueueForUploadShop", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //胜利ar upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > 360 || ph != 48) {
                            var tips = "请上传高度为48PX，宽度不大于360PX，大小在 5M 以内的图片";
                            window.alert(tips);
                            return false;
                        }
                        $("#img_ShopPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //初始化推荐商户标题图片删除
        $('#btn_RemoveShopPhoto').click(function () {
            $("#img_ShopPhoto").attr("src", App.FullDefaultSrc);
            $("#Photo").val('');
        });
        var tips = "请上传高度为48PX，宽度不大于360PX，大小在 5M 以内的图片";
        $("#spanTips_Share").html(tips);

        $("#IsRecommendShop").change(function () {
            if ($(this).is(":checked")) {
                $(".uploadImg").show();
            } else {
                $(".uploadImg").hide();
            }
        });

        $("#Labels").select2({
            tags: ["",""],
            maximumInputLength: 10,
        });

        // 初始化动态渲染的 shopList select2
        if ($("#shopList").length > 0 && $("#shopList").data('select2') === undefined) {
            $("#shopList").select2({
                placeholder: "请选择商户",
                allowClear: true
            });
        }
        
    }

    return {
        init: function () {
            handleEdit();
            window.sortItemUp = sortItemUp;
            window.sortItemDown = sortItemDown;
        }
    };
}();