var PQRSceneList = function () {

    var codeWidth;

    var pageContent = $('#divList');

    var getList = function (pageIndex, businessType) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsfunc: "PQRSceneList.getList",
            keyword: $("#keyword").val() || "",
            businessType: businessType === undefined || businessType === "" ? ($("#business_type li.active").data("mode") || "") : businessType,
            mallId: $("#mallId").val()
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/PQRCode/PQRSceneListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var pagePQRLocationContent = $('#divPQRLocationList');

    var getPQRLocationList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsfunc: "PQRSceneList.getPQRLocationList",
            location: $("#locationname").val() || "",
            sceneId: $("#SceneId").val(),
            mallId: $("#mallId").val()
        };

        App.blockUI(pagePQRLocationContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/PQRCode/PQRLocationListView",
            success: function (res) {
                App.unblockUI(pagePQRLocationContent);

                if (res != null && res != "") {
                    $("#divPQRLocationList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pagePQRLocationContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var copyUrl = function (url) {
        //var strUrl = $("#Url").val();
        $("#transferurl").val('');
        $("#transferurl").val(url);
        if ($("#transferurl").val()) {
            $("#transferurl").show();
            $("#transferurl").select();
            document.execCommand("Copy");
            $("#transferurl").hide();
            alert("复制成功!");
        }
    }

    var handlePage = function () {

        //查询投放点
        $("#search_pqrlocation").click(function () {
            getPQRLocationList();
        });

        //查询二维码
        $("#search_pqrcode").click(function () {
            getList();
        });

        $("#add_pqrcode").click(function () {
            var url = $(this).attr("data-href");
            var its = $("#business_type li.active").data("mode") || "0";
            $(this).attr("data-href", url.slice(0, url.length - 1) + its);
        });

        //$("#divList").off().on("click", ".edit_scene", function () {
        //    var url = $(this).attr("data-href");
        //    var its = $("#business_type li.active").data("mode") || "0";
        //    $(this).attr("data-href", url.slice(0, url.length - 1) + its);
        //});


        //切换Tab
        $("#business_type li").click(function () {
            getList(1, $(this).data("mode"));

            //var tag = $(this).data("mode") || "0";

            //var url = $("#add_pqrcode").attr("data-href");
            //$("#add_pqrcode").attr("data-href", url.slice(0, url.length - 1) + tag);

            //$(".edit_scene").each(function (index, item) {
            //    var url = $(item).attr("data-href");

            //    $(item).attr("data-href", url.slice(0, url.length - 1) + tag);
            //});
        });

        //$("#download_code").click(function () {
        //    var width = codeWidth || $("input:radio[name='dimension_radio']:checked").data("width");
        //    var sceneId = $("#SceneId").val();
        //    var mallId = $("#mallId").val();
        //    window.location.href = "/PQRCode/DownLoadPQRCode?mallId=" + mallId + "&sceneId=" + sceneId + "&width=" + width;
        //})
        //下载 V2 
        $("#download_code").click(function () {
            var width = codeWidth || $("input:radio[name='dimension_radio']:checked").data("width");
            var sceneId = $("#SceneId").val();
            var mallId = $("#mallId").val();
            var addLogo = $("input[name='radio_addLogo']:checked").val() == 1 ? true : false;
            var checkedLocations = $("input[name='ckb_location']:checked");
            if (checkedLocations.length == 0) {
                App.showTips("请选择投放点"); return false;
            }
            var ids = "";
            checkedLocations.each(function (i, v) {
                if (i == 0) {
                    ids = $(this).attr("data-id");
                } else {
                    ids += "," + $(this).attr("data-id");
                }
            })
            //debugger;
            //window.location.href = "/PQRCode/DownLoadPQRCodeV2?mallId=" + mallId + "&sceneId=" + sceneId + "&width=" + width + "&addLogo=" + addLogo + "&locationIds=" + ids;
            var rqData = "mallId=" + mallId + "&sceneId=" + sceneId + "&width=" + width + "&addLogo=" + addLogo + "&locationIds=" + ids;
            $.ajax({
                type: "POST",
                url: "/PQRCode/DownLoadPQRCodeV3",
                data: rqData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.mess);
                    $("#divTipsForm").modal('show');
                },
                complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                    App.unblockUI(pageContent);
                    //$("#divMsg").html("请等待一段时间后去下载中心下载");
                    //$("#divTipsForm").modal('show');
                },
                error: function (res) {
                    alert("发生错误，导出失败！");
                }
            });
        })

        //解决 $("input:radio[name='dimension_radio']:checked").data("width") 有时候获取不到点击的值的问题
        $("input:radio[name='dimension_radio']").click(function () {
            codeWidth = $(this).data("width");
        })

        $("#divList").on("click", ".locationlist", function () {

            var businessType = $(this).attr("data-bt");
            var title = businessType == 6 ? "人员名单" : "投放点信息";
          
            //var locationList = JSON.parse($(this).attr("data-location-list"));
            //var html = "";
            //for (var i = 0; i < locationList.length; i++) {
            //    if (i === locationList.length - 1) { //最后一个元素
            //        html += locationList[i];
            //    }
            //    else {
            //        html += locationList[i] + "、";
            //    }
            //    if (i !== 0 && i % 5 == 0) {
            //        html += "<br>"
            //    }
            //}

/*            var html = "";
            var locationList = $(this).attr("data-location-list");
            var length = locationList.length;
            for (var i = 0; i < Math.ceil(length / 30) ; i++) {
                if (i == Math.ceil(length / 30) - 1) {
                    html += locationList.substr(i * 30, 30);
                }
                else {
                    html += locationList.substr(i * 30, 30) + "<br>";
                }
            }*/
            $("#ExportLocationModal").modal('show');
            $(".modal-title", "#ExportLocationModal").html(title);
            $("#SceneId").val($(this).attr("data-sceneid"));
            getPQRLocationList();
            //$("#ExportLocationModal #location").html("").html(html);

          
        });

        $("#export_location").click(function () {
            var sceneId = $("#SceneId").val();
            var mallId = $("#mallId").val();
            window.location.href = "/PQRCode/ExportLocationListV2?mallId=" + mallId + "&sceneId=" + sceneId;
        });
        //下载数量radio click
        $("input[name='radio_downNum']").click(function () {
            var all = $(this).val() == "1";
            if (all) {
                $("#locations_row").hide();
            }
            else {
                $("#locations_row").show();
            }
            $("input[name='ckb_location']").each(function (i, v) {
                $(this).attr("checked", all ? true : false);
            })
        })

        $("#keyword").keydown(function (event){
            if (event.keyCode === 13) {
                getList();
            }
        });
        $("#btnEnabled").click(function () {
            $(this).attr("disabled", true)
            var sceneId = $("#SceneId").val();
            $.ajax({
                type: "POST",
                url: "/PQRCode/PublicPQRCode",
                data: "sceneID=" + sceneId,
                success: function (res) {
                    if (res.success) {
                        $("#divEnabled").modal("hide");
                        App.showTips(res.message);
                        getList();
                    }
                    else {
                        $("#publishTipMsg").hide();
                        $("#publishErrorMsg").show(500);
                        $("#publishErrorMsg p:first-child").html(res.message);
                    }
                },
                complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                    $("#btnEnabled").attr("disabled", false)
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                    alert("发生错误，启用失败！");
                }
            });
        });
    };

    var DownloadSceneCode = function (sceneId) {
        $("#SceneId").val(sceneId);
        $("#DimensionModal").modal("show");
    }


    var ShowReplyDetail = function (type, sid, title, content, photo, createTime) {

        //debugger;
        if (type == "MultRichText") {
            getArticle(sid, title);
        }
        else {
            $("#ShowReplyDetailModal").modal("show");
            $("#ReplyTitle", "#ShowReplyDetailModal").text(title);
            $("#CreateTime", "#ShowReplyDetailModal").text(createTime);
            $("#ReplyContent", "#ShowReplyDetailModal").text(decodeURI(content));
            $("#imgLogo").attr("src", photo);
        }
    }
    var removeScene = function (secneId) {

        if (confirm("确认要删除吗?")) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/PQRCode/Remove",
                data: { mallId: $("#mallId").val(), sceneId: secneId },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('删除成功');
                        getList();
                    }
                    else {
                        App.showTips('删除失败，请重试！');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('删除失败，请重试！');
                }
            });
        }
    }

    var publishScene = function (sceneId, locCount) {
        $("#locInfo").hide();
        if (locCount > 5) {
            $(".locCount").html(locCount);
            $(".locTime").html(locCount / 5);
            $("#locInfo").show();
        }
        $("#SceneId").val(sceneId);
        $("#divEnabled").modal("show");
        $("#publishTipMsg").show();
        $("#publishErrorMsg").hide();
        $("#publishErrorMsg p:first-child").html("");
    }

    //弹出下载二维码
    var DownloadSceneCodeV2 = function (sceneId) {
        $("#SceneId").val(sceneId);
        $("#DimensionModal").modal("show");
        getLocationList(sceneId);
    }
    //获取投放点
    var getLocationList = function (sceneID) {
        $.ajax({
            type: "POST",
            data: { mallID: $("#mallId").val(), sceneID: sceneID },
            async: true,
            url: "/PQRCode/GetLocationList",
            success: function (res) {
                if (res != null && res != "" && res.d != null) {
                    var locHtml = "";
                    $(res.d).each(function (i, v) {
                        locHtml += "<label style=\"padding-right: 10px;\"><input type=\"checkbox\" name=\"ckb_location\" checked data-id=\"" + v.ID + "\"/>" + v.Location + "</label>";
                        console.log(v.Location);
                    });
                    $("#locations").html(locHtml);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var _sceneID;
    //弹出投放点变更记录
    var showLocationLogModal = function (sceneID) {
        _sceneID = sceneID;
        $('#divLocationLog').modal("show");
        getLocationLogList(1);
    }
    //获取投放点变更记录
    var getLocationLogList = function (pageIndex) {
        console.log(_sceneID);
        var logList = $('#div1List');
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsfunc: "PQRSceneList.getLocationLogList",
            //keyword: $("#keyword").val() || "",
            mallID: $("#mallId").val(),
            sceneID: _sceneID
        };
        App.blockUI(logList, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: true,
            url: "/PQRCode/PQRLocationLogListView",
            success: function (res) {
                App.unblockUI(logList);
                if (res != null && res != "") {
                    $("#div1List").html(res);
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(logList);
                App.showTips('操作失败，请重试！');
            }
        });
    };



    var getArticle = function (id, title) {
        var url = "/weixin/DoArticleTemplateGet";
        $.ajax({
            type: "POST",
            dataType: 'json',
            data: { "id": id },
            url: url,
            success: function (res) {
                var model = res.data;
                console.log(model);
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
                    $("#ShowReplyDetailModal2").modal("show");
                    $("#ReplyTitle", "#ShowReplyDetailModal").text(title);
                    $("#duotu").html($(htmlStr));
                }
            },
            error: function (res) {

            }
        });
    }

    return {
        init: function () {

            $('.show_poster').click(function () {
                $.fancybox.open([
                    {
                        href: '//i4.mallcoo.net/poster/%E6%B5%B7%E6%8A%A51.jpg'
                    }, {
                        href: '//i4.mallcoo.net/poster/%E6%B5%B7%E6%8A%A52.jpg'
                    }, {
                        href: '//i4.mallcoo.net/poster/%E6%B5%B7%E6%8A%A5_%E6%91%87%E4%B8%80%E6%91%87%E8%B5%A2%E5%A4%A7%E5%A5%96.jpg'
                    }, {
                        href: '//i4.mallcoo.net/poster/%E6%98%93%E6%8B%89%E5%AE%9D_%E5%81%9C%E8%BD%A6%E5%9C%BA%E8%87%AA%E5%8A%A9%E7%BC%B4%E8%B4%B9.jpg'
                    }
                ], {
                    beforeLoad: function () {
                        this.title = '<div style="text-align:right;"><a id="down_image" href="//i4.mallcoo.net/poster/poster.zip" style="font-size:x-large;">下载</a></div>'
                    },
                    helpers: {
                        title: { type: 'inside' }
                    }
                });
            })

            getList();
            handlePage();
        },
        remove: removeScene,
        publish: publishScene,
        getList: getList,
        DownloadSceneCode: DownloadSceneCode,
        ShowReplyDetail: ShowReplyDetail,
        DownloadSceneCodeV2: DownloadSceneCodeV2,
        showLocationLogModal: showLocationLogModal,
        getLocationLogList: getLocationLogList,
        getPQRLocationList: getPQRLocationList,
        copyUrl: copyUrl
    };
}();