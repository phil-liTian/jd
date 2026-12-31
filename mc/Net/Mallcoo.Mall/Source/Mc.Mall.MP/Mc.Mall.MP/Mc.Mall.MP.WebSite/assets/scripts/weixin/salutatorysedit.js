var Edit = function () {
    //提供iframe中保存选中图文消息ID
    function setTemplateId(id) {
        $("#menuList .current").attr("data-refid", id);
        $("#htmlModal").modal("hide");
        getArticle(id);
    }

    //提供iframe中取消图文消息
    function cancleTemplateId() {
        $("#htmlModal").modal("hide");
    }

    //
    function getArticle(id) {
        var url = "/weixin/DoArticleTemplateGet";
        $.ajax({
            type: "POST",
            dataType: 'json',
            data: { "id": id },
            url: url,
            success: function (res) {
                var model = res.data;
                if (model) {
                    var htmlStr = '<div class="weixinItem" data-refid=' + id + '><div class="picks_container"><ul class="editList">';
                    for (var key in model.ArticleList) {
                        htmlStr += '<li><div class="first editModel"><div class="photo"><img src="'
                                    + model.ArticleList[key].Thumb
                                    + '"></div><h4 data-category="" data-type="" data-refid class="photo_bottom">'
                                    + model.ArticleList[key].Title
                                    + '</h4><input type="hidden" name="hidWebImg" value="" autocomplete="off"></div></li>';
                    }

                    htmlStr += '</ul></div></div>';
                    $("#Keyword").attr("data-refid", id);
                    $("#articleItem").html($(htmlStr));
                }
            },
            error: function (res) {

            }
        });
    }

    //
    function SalutatorysType(val) {
        switch (val) {
            case "text":
                $("#articleWrap").hide();
                $("#textWrap").show();
                break;
            case "article":
                $("#textWrap").hide();
                $("#articleWrap").show();
                var refID = $("#Keyword").attr("data-refid");
                if (refID != undefined && refID != "") {
                    getArticle(refID);
                }
                break;
        }
    }

    //提供iframe中编辑多图文
    function editArticleHref() {
        $("#ArticleModal").attr("src", "/Weixin/ArticleTemplateEdit?mallID=" + $('#MallID').val() + "&isFromMenuEdit=true");
    }
    function gotoArticleModal() {
        $("#ArticleModal").attr("src", "/Weixin/ArticleTemplateModal/?mallID=" + $("#MallID").val());
    }
    //更新文本区域
    function updataFormCurrentData() {
        var cmsType = $("#Keyword").attr("data-cmsType");
        $("#cmsTypeSelect").val(cmsType);
        //$("#SalutatorysType").trigger("change");
        SalutatorysTypeChange();
        SalutatorysType(cmsType);
    }

    function SalutatorysTypeChange() {
        var val;
        if ($("#radioText").is(":checked")) {
            val = $("#radioText").val();
        }
        else if ($("#radioArticle").is(":checked")) {
            val = $("#radioArticle").val();
        }
        else {
            return;
        }
        $("#Keyword").attr("data-cmsType", val);
        SalutatorysType(val);
    }

    function Del() {
        if (confirm("删除后，关注公众号的用户将不再收到该回复。确定删除？")) {
            var $keyword = $("#Keyword");
            var id = $keyword.attr("data-id");

            var postData = { "id": id };
            $.ajax({
                type: "POST",
                url: "/weixin/DelSalutatorys",
                dataType: 'json',
                data: postData,
                success: function (res) {
                    App.showTips(res.success ? "删除成功！" : res.err, 1500, function () {
                        if (res.success) {

                            window.location.href = "/weixin/SalutatorysEdit/?mallID=" + $("#MallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
                        }
                    });
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            })
        }
    }

    var handleEdit = function () {
        //欢迎词类型选择
        //$("#SalutatorysType").bind("change", function () {
        //    var val = $(this).val();
        //    $("#Keyword").attr("data-cmsType", val);
        //    SalutatorysType(val);
        //});
        $("#radioText").bind("change", function () {
            SalutatorysTypeChange();
        });
        $("#radioArticle").bind("change", function () {
            SalutatorysTypeChange();
        });



        //选择素材
        $("#editArticleBtn").bind("click", function () {
            $("#htmlModal").modal("show");
            $("#ArticleModal").attr("src", "/Weixin/ArticleTemplateModal/?mallID=" + $('#MallID').val())
        });

        updataFormCurrentData();

        //提交保存
        $("#btnSave").bind("click", function () {

            var $keyword = $("#Keyword");

            //var keywords = $keyword.val();
            //if (keywords == "") {
            //    alert("请输入欢迎词！")
            //    return false;
            //}
            var mallID = $keyword.attr("data-mallid");
            var id = $keyword.attr("data-id");

            var cmsType = $keyword.attr("data-cmsType");
            if (cmsType == undefined || cmsType == " ") {
                alert("请选择类型!")
                return false;
            }

            var text = $("#SalutatorysContent").val();
            var refID = $keyword.attr("data-refid");

            if (cmsType == "text") {
                if (text == undefined || text == "") {
                    alert("请输入回复内容!")
                    return false;
                }
            } else if (cmsType == "article") {
                if (refID == undefined || refID == "") {
                    alert("请关联素材!")
                    return false;
                }
            }

            var postData = { "mallID": mallID, "id": id, "cmsType": cmsType, "refID": refID, "text": escape(text) };

            $.ajax({
                type: "POST",
                url: "/weixin/DoSalutatorysSave",
                dataType: 'json',
                data: postData,
                success: function (res) {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        if (res.success) {

                            window.location.href = "/weixin/SalutatorysEdit/?id=" + res.data.ID + "&mallID=" + mallID + "&groupID=" + App.getQueryStringByName('groupID');
                        }
                    });
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            })
        });

    }

    return {
        init: function () {
            handleEdit();
            window.Del = Del;
            window.setTemplateId = setTemplateId;
            window.cancleTemplateId = cancleTemplateId;
            window.editArticleHref = editArticleHref;
            window.gotoArticleModal = gotoArticleModal;
        },
    };

}();