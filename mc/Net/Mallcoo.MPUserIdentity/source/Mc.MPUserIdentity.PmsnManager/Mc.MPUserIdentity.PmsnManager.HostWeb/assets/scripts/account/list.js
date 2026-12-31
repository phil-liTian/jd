var List = function () {
    var form = $('#formInfo');

    //更新用户状态
    var updateStatus = function (userID, status) {
        if ((status == 0 && confirm("确定要冻结该用户？")) || (status == 1 && confirm("确定把该用户置为正常状态？")) || (status == -1 && confirm("确定要删除该用户？"))) {
            var rqData = "userID=" + userID + "&status=" + status;

            var pageContent = $('#list');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Account/UpdateStatus",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err, 2000, function () {
                            searchData();//  window.location.reload();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('操作失败，请重试！');
                }
            });
        }
        return false;
    }
    //下载单个用户二维码
    var downLoadImage = function (userid, mid) {
        if (mid != 0 || ($("#mallID").val() != "0" && $("#mallID").val() != "")) {
            if (confirm("确定导出开户二维码?")) {
                App.blockUI(form, false);
                var _mid = mid;
                if (mid == 0) {
                    _mid = $("#mallID").val();
                }
                var rqData = "mallId=" + _mid;
                rqData += "&userId=" + userid;
                location.href = "/OpenAccount/DownLoadImg?" + rqData;

                App.unblockUI(form);
            }
        } else {
            App.showTips('请选择商场！');
        }
    };
    //异步导出开户二维码
    var ExportOpenUser = function (userid, mid) {
        if (mid != 0 || ($("#mallID").val() != "0" && $("#mallID").val() != "")) {
            if (confirm("确定导出开户二维码?")) {

                $.ajax({
                    type: "POST",
                    url: "/OpenAccount/CheckCount?mallId=" + $("#mallID").val() + "&userId=" + userid,
                    success:function(res) {
                        if (!res.success) {
                            App.showTips(res.message);
                            return;
                        } else {
                            $.ajax({
                                type: "POST",
                                url: "/OpenAccount/ExpoerOpenUser?mallId=" + $("#mallID").val() + "&userId=" + userid,
                                error: function (res) {
                                    App.showTips('操作失败，请重试！');
                                }
                            });
                            $("#downLoadUrlDiv").show();
                            //替换商场Id
                            var href = $("#link").attr("href");
                            var domain = href.substring(0, href.indexOf("?"));
                            $("#link").attr("href", domain + "?" + "mallID=" + $("#mallID").val() + "&groupID=6");
                            $("#divMpConfirm").modal('show');
                        }
                    },
                    error: function (res) {
                        App.showTips('操作失败，请重试！');
                        return;
                    }
                });
            }
        } else {
            App.showTips('请选择商场！');
        }
    };
    //搜索数据
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        //var rqData = "mid=" + ($("#mallID").val() == "" ? 0 : $("#mallID").val());
        //rqData += "&sid=" + ($("#shopID").val() == "" ? 0 : $("#shopID").val());
        //rqData += "&company=" + $("#company").val();
        //rqData += "&status=" + $("#status").val();
        //rqData += "&city=" + $("#city").val();
        //rqData += "&keywords=" + $("#keywords").val();
        //rqData += "&pageIndex=" + pageIndex;
        //rqData += "&pageSize=" + 10;
        //rqData += "&jsfunc=searchData";

        var rqData = {
            mid: $("#mallID").val() == "" ? 0 : $("#mallID").val(),
            sid: $("#shopID").val() == "" ? 0 : $("#shopID").val(),
            company: "",// $("#company").val(),
            status: $("#status").val(),
            flag: $("#flag").val(),
            city: "",// $("#city").val(),
            keywords: $("#keywords").val(),
            selIdentityType: $("#selIdentityType").val(),
            pageIndex: pageIndex,
            pageSize: 10,
            jsfunc: "searchData"
        };

        var pageSearch = $("#listWrap");
        App.blockUI(pageSearch, false);
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Account/ListView",
            success: function (res) {
                App.unblockUI(pageSearch);
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                    $(".tooltips").tooltip({ html: true, container: $('body') });
                }
                //固定表格右侧
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageSearch);
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }
    var showExport = function () {
        if (confirm("确定Excel导出帐号列表?")) {
            //var rqData = "mid=" + $("#mallID").val();
            //rqData += "&sid=" + $("#shopID").val();
            ////rqData += "&company=" + $("#company").val();
            //rqData += "&status=" + $("#status").val();
            //rqData += "&flag=" + $("#flag").val();
            ////rqData += "&city=" + $("#city").val();
            //rqData += "&selIdentityType=" + $("#selIdentityType").val();
            //rqData += "&keywords=" + $("#keywords").val();
            //rqData += "&jsfunc=searchData";

            //location.href = "/Account/ExportUserListView?" + rqData;
            // 新版下载地址
            var params = "?a=2";
            if (!!$("#mallID").val()) {
                params += "&mid=" + $("#mallID").val();
            }
            if (!!$("#shopID").val()) {
                params += "&sid=" + $("#shopID").val();
            }
            if (!!$("#status").val()) {
                params += "&status=" + $("#status").val();
            }
            if (!!$("#flag").val()) {
                params += "&flag=" + $("#flag").val();
            }
            if (!!$("#selIdentityType").val() && $("#selIdentityType").val() != 0) {
                params += "&userType=" + $("#selIdentityType").val();
            }
            if (!!$("#keywords").val()) {
                params += "&keyword=" + $("#keywords").val();
            }
            var baseUrl = $("#SiteDomain_Mp").val();
            var router = "/api/pmsn/account/export";
            var url = baseUrl + router + params;
            window.location.href = url;
        }
    }

    //删除选择的商场
    var ClearSelMall = function () {
        $("#mallID").val("");
        $("#mallName").val("");
        $("#s2id_mallID").find(".select2-chosen").text("");
    }

    //删除选择的商户
    var ClearSelShop = function () {
        $("#shopID").val("");
        $("#shopName").val("");
        $("#s2id_shopID").find(".select2-chosen").text("");
    }
    var initAutoComplete = function (complete) {
        complete.input.select2({
            ajax: {
                url: complete.url,
                dataType: 'json',
                quietMillis: 250,
                delay: 250,
                type: "POST",
                data: function (params) {
                    complete.textChanged && complete.textChanged(params);
                    return complete.data(params);
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter the remote JSON data
                    //这边一个注意事项：data中必须含有id的字段
                    return { results: data.data };
                },
                cache: true
            },
            //escapeMarkup: function (markup) { return markup; }, // let our custom formatter work
            minimumInputLength: 0,
            initSelection: function (element, callback) {
                // the input tag has a value attribute preloaded that points to a preselected repository's id
                // this function resolves that id attribute to an object that select2 can render
                // using its formatResult renderer - that way the repository name is shown preselected
                var id = $(element).val();
            },
            formatResult: complete.formatResult,
            formatSelection: complete.formatSelection,
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) { return m; }, // we do not want to escape markup since we are displaying html in results
        });
    };

    //初始化商场
    var InitMall = function () {
        initAutoComplete({
            input: $("#txt_mallName"),
            url: "/UserContent/GetCurrentUserMallList",
            data: function (params) {
                return {
                    mallName: params,
                    limit: 10
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.Name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.Name;
                }
                var markup = "<table class='movie-result'><tr>";

                if (repo.Logo !== "" && repo.Logo !== null && repo.Logo !== undefined) {

                    if (repo.Logo.substr(0, 2) == "mc") {
                        markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(repo.Logo, 50, 50) + "'/></td>";
                    } else {
                        markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(repo.Logo, 50, 50) + "'/></td>";
                    }
                } else {
                    markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                }
                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + repo.FullName + "</h5>";
                markup += "</td></tr></table>"
                return markup;

            },
            formatSelection: function (repo) {
                //$("#txt_mallName").val(repo.Name);                
                if (repo.id != "-1") {
                    //$("#s2id_txt_mallName").find(".select2-chosen").text(repo.FullName);
                    $("#mallID").val(repo.id);
                    //$("#txt_mallName").val(repo.Name);
                } else {
                    $("#s2id_txt_mallName").find(".select2-chosen").text("");
                    $("#mallID").val("");
                    $("#txt_mallName").val("");
                }
                return repo.FullName;
            }
        })
    };

    var handleForm = function () {

        $('#keywords').keypress(function (e) {
            if (e.which == 13) {
                searchData();
            }
        });

        $('#btnClearShop').click(function () {
            ClearSelShop();
        });

        $('#btnClearMall').click(function () {
            ClearSelMall();
        });

        $('#btnSearch').click(function () {
            searchData();
        });
        if ($("#hidIsInnerUse").val() == "1") {
            $("#mallID").select2({
                placeholder: "请输入商场名称",
                //multiple: true,
                minimumInputLength: 1,
                ajax: {
                    type: "POST",
                    url: "/Service/GetMallList",
                    dataType: 'json',
                    data: function (term, page) {
                        return {
                            name: term, // search term
                            limit: 10,
                            city: ""
                        };
                    },
                    results: function (data, page) { // parse the results into the format expected by Select2.
                        // since we are using custom formatting functions we do not need to alter remote JSON data
                        return {
                            results: data.malls
                        };
                    }
                },
                initSelection: function (element, callback) {
                    //var data = [];
                    //var vals = element.val().split(",");
                    //var texts = $('#mallName').val().split(",");

                    //if (vals != null) {
                    //    $.each(vals, function (i, v) {
                    //        data.push({ ID: v, FullName: texts[i] });
                    //    });
                    //}

                    var vals = element.val();
                    var texts = $('#mallName').val();

                    callback({ ID: vals, FullName: texts });
                },
                id: function (obj) {
                    return obj.ID;
                },
                formatResult: function (mall) {
                    //var folder = "mc";
                    var markup = "<table class='movie-result'><tr>";

                    if (mall.Logo !== "" && mall.Logo !== null && mall.Logo !== undefined) {

                        if (mall.Logo.substr(0, 2) == "mc") {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                        } else {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                        }
                    } else {
                        markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                    }

                    markup += "<td valign='top'><h5 style='margin-left:5px;'>" + mall.FullName + "</h5>";
                    markup += "</td></tr></table>"
                    return markup;
                }, // omitted for brevity, see the source of this page
                formatSelection: function (mall) {
                    return mall.FullName;
                }, // omitted for brevity, see the source of this page
                dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
                escapeMarkup: function (m) {
                    return m;
                } // we do not want to escape markup since we are displaying html in results
            });
        } else if ($("#hidIsInnerUse").val() == "2") {
            InitMall();
        };

        //ajax商家autocomplete
        //if ($("#shopIDList1")[0] != null) {
        var mallID = '';
        //if ($('#mallID')[0] != null) {
        //    mallID = $('#mallID option:first').val();
        //}

        $("#shopID").select2({
            placeholder: "请输入商家名称",
            //multiple: true,
            minimumInputLength: 1,
            ajax: {
                type: "POST",
                url: "/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallId: $("#mallID").val() == "" ? "0" : $("#mallID").val(),
                        name: term, // search term
                        limit: 10,
                        city: "",
                        isMustMalID: true
                    };
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter remote JSON data
                    return {
                        results: data.shops
                    };
                }
            },
            initSelection: function (element, callback) {
                //var data = [];
                //var vals = element.val().split(",");
                //var texts = $('#shopName').val().split(",");

                //if (vals != null) {
                //    $.each(vals, function (i, v) {
                //        data.push({ ID: v, FullName: texts[i] });
                //    });
                //}

                //callback(data);

                var vals = element.val();
                var texts = $('#shopName').val();

                callback({ ID: vals, FullName: texts });
            },
            id: function (obj) {
                return obj.ID;
            },
            formatResult: function (shop) {
                //var folder = "mc";
                var markup = "<table class='movie-result'><tr>";

                if (shop.Logo !== "" && shop.Logo !== null && shop.Logo !== undefined) {
                    if (shop.Logo.substr(0, 2) == "mc") {
                        markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
                    } else {
                        markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
                    }
                } else {
                    markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                }

                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + shop.FullName + "</h5>";
                markup += "</td></tr></table>"
                return markup;
            }, // omitted for brevity, see the source of this page
            formatSelection: function (shop) {
                return shop.FullName;
            }, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });
        searchData();
    }

    return {
        init: function () {
            handleForm();

            window.searchData = searchData;
            window.updateStatus = updateStatus;
            window.showExport = showExport;
        },
        ExportOpenUser: ExportOpenUser,
        downLoadImage: downLoadImage
    };
}();