var label = function () {
    var delList = [];

    var totalSource = 0;
    function delSource(id) {
        delList.push(id);
        $("#" + id + "_div").remove();
    }

    function removeSources() {

        if (delList.length == 0) {
            App.showTips("保存成功", 1000);
            $("#sourceModal").modal("hide");
            return;
        }
        $.post("/label/DelSources?mallID=" + $("#mallId").val(), { mallId: $("#mallId").val(), PhotoIds: delList }, function (res) {
            if (res.Code == 1) {
                App.showTips("保存成功", 1000);
                $("#sourceModal").modal("hide");
            } else {
                App.showTips("删除失败：" + res.Message, 1000);
                $("#sourceModal").modal("hide");
            }
        })
    }

    function getView() {
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);
        $.get("/label/ProductView?mallID=" + $("#mallId").val(), {}, function (res) {
            $("#divList").html(res);
            App.unblockUI(pageContent);
        });
    }

    function getSource(type = 1) {
        $.get("/label/GetSources?mallID=" + $("#mallId").val(), {}, function (res) {
            if (type == 1) {
                htmlInsert(res);
            } else {
                htmlInsert2(res);
            }
        });
    }
    //素材html插入
    function htmlInsert(res) {
        var html = "";
        if (res.Code == 1) {
            totalSource = res.Data.length;
            $("#countSpan").html(totalSource);
            for (var i = 0; i < res.Data.length; i++) {
                var item = res.Data[i];
                var delShow = "block";
                if (item.IsDefault && item.RID == 0) {
                    delShow = "none";
                }
                html += $("#tempDiv").html().replace(/\$0/g, item.ID).replace("$1", item.Url).replace("$2", delShow);
            }
            $("#sourceDiv").html(html);

        }
    }
    var selectSources = [];
    //选择素材html 插入
    function htmlInsert2(res) {
        var html = "";
        selectSources = [];
        var allImageLists = [];
        if (res.Code == 1) {
            for (var i = 0; i < res.Data.length; i++) {
                var item = res.Data[i];
                var delShow = "none";
                html += $("#tempDiv").html().replace(/\$0/g, item.ID).replace("$1", item.Url).replace("$2", delShow);
                allImageLists.push(item.ID);
            }
            $("#selectSourceDiv").html(html);
            $(".imgDiv").click(function () {
                var id = parseInt($(this).attr("data-id"));
                if ($(this).hasClass("imgDivActive")) {
                    selectSources.splice(selectSources.indexOf(id), 1);
                    $(this).removeClass("imgDivActive");
                } else {
                    if (selectSources.length >= 5) {
                        App.showTips("最多选择5个素材", 1000)
                        return;
                    }
                    selectSources.push(id);
                    $(this).addClass("imgDivActive");
                }
            });
            if (editItem != null && editItem.Photos != null) {
                selectSources = editItem.Photos;
                var delIds = [];
                for (var i = 0; i < selectSources.length; i++) {
                    if (allImageLists.indexOf(selectSources[i]) === -1) {
                        delIds.push(selectSources[i])
                        
                    }
                }
                for (var i = 0; i < delIds.length; i++) {
                    selectSources.splice(selectSources.indexOf(delIds[i]), 1);
                }
                for (var i = 0; i < editItem.Photos.length; i++) {
                    $("#" + editItem.Photos[i] + "_div .imgDiv").addClass("imgDivActive");
                }
            }
        }
    }

    function uploadSource() {
        var imgUrl = $("#uploadImg").val();
        if (imgUrl == null || imgUrl == "") {
            App.showTips("请先上传素材");
            return;
        }
        $.post("/label/AddSource?mallID=" + $("#mallId").val(), { mallId: $("#mallId").val(), imgUrl: $("#uploadImg").val() }, function (res) {
            if (res.Code == 1) {
                var item = res.Data;
                var html = $("#tempDiv").html().replace(/\$0/g, item.ID).replace("$1", item.Url).replace("$2", "block");
                $("#sourceDiv").append(html);
                totalSource += 1;
                $("#countSpan").html(totalSource);
                App.showTips("添加素材成功");
                $("#uploadModal").modal("hide");
            } else {
                App.showTips("添加失败：" + res.Message, 1000);
                $("#uploadModal").modal("hide");
            }
        });
    }


    function switchModal() {
        var progressiveVal = $(".progressive div.active").data("count");
        if (progressiveVal == 1 && $("#labelName").val().length == 0) {
            App.showTips("请输入标签名称");
            return;
        }

        var newProgressiveVal = (progressiveVal + 1);
        if (newProgressiveVal == 3) {
            newProgressiveVal = 1;
        }

        $(".progressive div.active").removeClass("active");
        $(".progressive div[data-count=" + newProgressiveVal + "]").addClass("active");

        $("#itemSelectFormInfo").hide();
        $("#itemSelectFormInfo2").hide();
        $("#btnCancel").hide();
        $("#btnConfirmOK").hide();
        if (newProgressiveVal == 1) {
            $("#itemSelectFormInfo").show();
            $("#btnSwitchModal").text("下一步");
            $("#btnSwitchModal").removeClass("default").addClass("blue");

            $("#btnCancel").show();
        }
        else {
            getSource(2);
            $("#itemSelectFormInfo2").show();
            $("#btnSwitchModal").text("上一步");
            $("#btnSwitchModal").removeClass("blue").addClass("default");
            $("#btnConfirmOK").show();
        }
    }

    var editItem = null;
    function editClick(obj) {
        editItem = obj;
        $("#labelName").val(obj.Name);
        var progressiveVal = $(".progressive div.active").data("count");
        if (progressiveVal > 1) {
            switchModal();
        }
        $("#adddModal").modal("show");
    }

    function relationSource(obj) {
        editItem = obj;
        $("#labelName").val(obj.Name);
        var progressiveVal = $(".progressive div.active").data("count");
        if (progressiveVal <= 1) {
            switchModal();
        }
        $("#adddModal").modal("show");
    }

    function updateStatusClick(id, status) {
        if (status == -1 || status == 0) {
            App.showConfirm({
                msg: "是否确认操作", yesBtnShow: true, yesBtnText: "确定", yesBtnCallback: function () {
                    updFunc(id, status);
                }, cancelBtnShow: true
            });
        } else {
            updFunc(id, status);
        }

    }
    function updFunc(id, status) {
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);
        $.post("/label/UpdateLabelStatus?mallID=" + $("#mallId").val(), { Id: id, status: status }, function (res) {
            if (res.Code == 1) {
                App.showTips("操作成功", 1000);
                App.unblockUI(pageContent);
                getView();
            }
        })
    }

    function saveLabel() {

        var id = editItem != null ? editItem.ID : 0;
        var name = $("#labelName").val();
        if (name == "" || name == null) {
            App.showTips("请输入标签名称", 1000)
            return;
        }
        if (selectSources.length == 0) {
            App.showTips("请选择标签素材", 1000)
            return;
        }
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);
        var postData = {
            Id: id,
            Name: name,
            Photos: selectSources,
            MallId: $("#mallId").val()
        }
        $.post("/label/SaveLabel?mallID=" + $("#mallId").val(), postData, function (res) {
            if (res.Code == 1) {
                App.showTips("操作成功", 1000);
                App.unblockUI(pageContent);
                getView();
                $("#adddModal").modal("hide");
            } else {
                App.showTips("操作失败：" + res.Message, 1000);
                App.unblockUI(pageContent);
            }
        })
    }


    return {
        init: function () {

            $("#labelSources").click(function () {
                getSource(1);
                delList = [];
                $("#sourceModal").modal("show");
            })

            $("#btnUploadSave").click(function () {
                uploadSource();
            })
            getView();
            GoodPhoto.init($("#img_div"), "img_div", {
                whType: 11,
                width: 120,
                height: 120,
                mb: 1,
                sugWidth: 0,
                sugHeight: 0,
                fileType: "png,jpeg,jpg"
            }, function (resJSON) {
                $("#uploadImg").val("mc/" + resJSON.filePath);
            }, function () {
                $("#uploadImg").val("");
            }, null, "请上传宽、高不超过120PX,1M以内的图片");

            $("#btnUpload").click(function () {
                $("#uploadModal").modal("show");
                $("#uploadImg").val("");
                GoodPhoto.setPhotoValue($("#img_div"), "");
            })
            $("#del_btn").click(function () {
                removeSources();
            })

            $("#addBtn").click(function () {
                editItem = null;
                $("#labelName").val("");
                var progressiveVal = $(".progressive div.active").data("count");
                if (progressiveVal > 1) {
                    switchModal();
                }
                $("#adddModal").modal("show");

            })

            $("#btnConfirmOK").click(function () {
                saveLabel();
            })

        },
        delSource: delSource,
        getView: getView,
        switchModal: switchModal,
        updateStatusClick: updateStatusClick,
        editClick: editClick,
        relationSource: relationSource


    }
}()