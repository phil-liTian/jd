var List = function () {
    $gift_inner = null

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = "mallId=" + $('#MallID').val();
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/XHJ/HomeGiftsList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
        return false;
    }

    var ImgmodalShow = function (then) {
        if ($(then).parents("tr").find("select").val() == 0) {
            $("#ConfigImgModal").data("ele", then)
            $("#imgActivityPicture").attr("src", List.defaultImg);
            $("#ConfigImgModal").modal("show");
        }
    }

    function ChangeSelect(then) {
        
        let val = $(then).val()
        let parent = $(then).parents("tr")
        parent.find("[name='img']").html("添加图片")
        $.each(parent.find("input"), function (index, ele) {
            $(ele).val("")
        })
        if (val == 0) {
            parent.find("[name='Url']").attr("disabled", "disabled")
            parent.find("[name='title']").removeAttr("readonly")
            parent.find("[name='AppId']").removeAttr("disabled")
            parent.find("[name='Path']").removeAttr("disabled")
            parent.find("[name='extraData']").removeAttr("disabled")
        }
        else {
            parent.find("[name='Url']").removeAttr("disabled")
            parent.find("[name='title']").attr("readonly", "readonly")
            parent.find("[name='AppId']").attr("disabled", "disabled")
            parent.find("[name='Path']").attr("disabled", "disabled")
            parent.find("[name='extraData']").attr("disabled", "disabled")
            selectGift(then)
        }
    }

    var typeChange = function (then) {
        ChangeSelect(then);
    }

    var handleForm = function () {
        $("#btnAdd").click(function () {
            let html = "<tr>"
            html += "<td></td >"
            html += "<td><select onchange='List.typeChange(this)' name='type' class='form-control' style='width:80px; display: inline-block;'><option value='0'>活动</option><option value='1'>礼品</option></select></td>"
            html += "<td><input name='title' onclick='List.ChangeGift(this)' class='form-control' style='width:70px;  display: inline-block;'></td>"
            html += "<td style='width:200px; '><a name='img' href='javascript:void(0);' onclick='List.ImgmodalShow(this)'>添加图片</a></td>"
            html += "<td><input disabled='disabled' name=Points class='form-control' style=' display: inline-block;' ></td>"
            html += "<td><input name='Url' disabled='disabled' class='form-control' style='width: 180px; display: inline-block;'></td>"
            html += "<td><input name='AppId' class='form-control' style=' display: inline-block;'></td>"
            html += "<td><input name='Path' class='form-control' style=' display: inline-block;'></td>"
            html += "<td><input name='extraData' class='form-control' style=' display: inline-block;'></td>"
            html += "<td><input name='weight' type='number'  class='form-control' style=' display: inline-block;'></td>"
            html += "<td>"
            html += "<a href='javascript: void (0);' onclick='List.Save(this)' class='btn default btn - xs black'><i class='icon-save'></i>保存 </a>"
            html += "<a href='javascript: void (0);' onclick='List.DelRow(this)' class='btn default btn - xs black'><i class='icon-remove'></i>删除 </a>"
            html += "</td>"
            html += "</tr >"
            $(".List").append(html)

        });
        $('#btnSearch').click(function () {
            searchData();
        });
        App.uploadifive("imgActivityUploadify", "上传", 56, 25, "divActivityUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传4MB 以内的图片");
                        return false;
                    }
                    if (fileType != "png" && fileType != "jpg") //png、jpg、jpeg
                    {
                        window.alert("请选择PNG/JPG格式的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "_330x330_0." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 330 || ph != 330) {
                            window.alert("请上传330*330的图片");
                            return false;
                        }
                        $("#imgActivityPicture").attr("src", upUrl);
                        $("#imgActivityPicture").data("srcdata", App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $("#btnSaveImg").click(function () {
            if (!$("#imgActivityPicture").data("srcdata")) {
                App.showTips('未选择图片!');
                return false
            }
            let imgAtag = $("#ConfigImgModal").data("ele")
            $(imgAtag).html("<img src='" + $("#imgActivityPicture").attr("src") + "'>");
            $(imgAtag).data("srcdata", $("#imgActivityPicture").data("srcdata"))
            $("#ConfigImgModal").modal("hide");
        });
    }

    var DelRow = function (Id) {

        if (confirm("确定删除这条积分换礼配置吗？")) {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: { "id": Id, mallID: $("#MallID").val() },
                url: "/XHJ/DelHomeGifts",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips("删除成功", 500, function () {
                            searchData()
                        });
                    } else {
                        App.showTips(res.err);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }


    }
    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }
    var validateData = function (postjson) {
        if (isNullOrEmpty(postjson.Type) && (postjson.Type != 1 || postjson.Type!=0)) {
            App.showTips('类型错误!');
            return false;
        }
        if (isNullOrEmpty(postjson.Title) ) {
            App.showTips('标题不能为空');
            return false;
        }
        if (isNullOrEmpty(postjson.Img) ) {
            App.showTips('图片不能为空!');
            return false;
        }
        if (postjson.Type == 0) {
            if (isNullOrEmpty(postjson.AppId)) {
                App.showTips('小程序ID不能为空!');
                return false;
            }
            if (isNullOrEmpty(postjson.Path)) {
                App.showTips('小程序路径不能为空!');
                return false;
            }
        }
        else if (postjson.Type == 1) {
            if (isNullOrEmpty(postjson.Url)) {
                App.showTips('链接地址不能为空!');
                return false;
            }
        }
        if (isNullOrEmpty(postjson.weight)) {
            App.showTips('权重不能为空!');
            return false;
        }
        return true;
    }

    var Save = function (then) {
        let tr = $($(then).parents("tr"));
        let postjson = tr.data("datajson")
        if (!postjson) {
            postjson = {}
        }
        postjson["Type"] = tr.find("[name='type']").val()
        postjson["Title"] = tr.find("[name='title']").val()
        postjson["Img"] = tr.find("[name='img']").data("srcdata")
        postjson["Points"] = tr.find("[name='Points']").val()
        postjson["Url"] = tr.find("[name='Url']").val()
        postjson["AppId"] = tr.find("[name='AppId']").val()
        postjson["Path"] = tr.find("[name='Path']").val()
        postjson["extraData"] = tr.find("[name='extraData']").val()
        postjson["weight"] = tr.find("[name='weight']").val()
        postjson["MallID"] = $("#MallID").val()
        console.info(postjson)
        if (validateData(postjson)) {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: postjson,
                url: "/XHJ/SaveHomeGifts",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips("保存成功", 500, function () {
                            searchData()
                        });
                    } else {
                        App.showTips(res.err);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }

    var DelActivityPicture = function () {
        $("#imgActivityPicture").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#ActivityImg").val("");
    }
    var selectGift = function (obj) {
        $gift_inner = obj
        var pageContent = $(document);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: List.siteDomain_Gift + "GiftPop/PopList?mallId=" + Menu.mallID,
            success: function (res) {
                $("#divShowGiftList").html(res);
                $("#divShowGift").modal("show")
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    var doSelectGift = function () {
        var selectGift = confirmGiftOn();
        if (!selectGift) {
            return
        }
        console.info(selectGift)
        
        $($gift_inner).parents("tr").find("[name='title']").val(selectGift.Name)
        let imgarry = []
        let image = "";
        if (isNullOrEmpty(selectGift.Thumbnail)) {
            imgarry = selectGift.Photo.split(".")
            image = selectGift.Photo
        }
        else {
            imgarry = selectGift.Thumbnail.split(".")
            image = selectGift.Thumbnail
        }
        $($gift_inner).parents("tr").find("[name='img']").html("<img src='" + List.defaultImgBasePath + (imgarry[0].replace(/\//g, "").replace("sp_mall", "sp_mall/")) + "_330x330_0." + imgarry[1] + "'>")
        $($gift_inner).parents("tr").find("[name='img']").data("srcdata", image)
        $($gift_inner).parents("tr").find("[name='Points']").val(selectGift.Bonus)
        $($gift_inner).parents("tr").find("[name='Url']").val(List.giftUrl.replace("{giftid}", selectGift.ID)) 

        
        $("#divShowGift").modal('hide')
    }
    var hidderGift = function () {
        $($gift_inner).find("[value='0']").attr("selected", true)
        ChangeSelect($gift_inner)
        $("#divShowGift").modal('hide')
    }

    var ChangeGift = function (then) {
        if ($(then).parents("tr").find("select").val() == 1) {
            selectGift($(then).parents("tr").find("select"))
        }
    }



    return {
        init: function () {
            handleForm();
            searchData();
        },
        searchData: searchData,
        DelRow: DelRow,
        DelActivityPicture: DelActivityPicture,
        ImgmodalShow: ImgmodalShow,
        typeChange: typeChange,
        doSelectGift: doSelectGift,
        hidderGift: hidderGift,
        Save: Save,
        ChangeGift: ChangeGift
    };
}();