var List = function () {
    var form = $('#formInfo');

    //搜索数据
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $("#mallID").val() ;
        rqData += "&shopID=" + $("#shopID").val() ;
        rqData += "&company=" + $("#company").val();
        rqData += "&status=" + $("#status").val();
        rqData += "&city=" + $("#city").val();
        rqData += "&keywords=" + $("#keywords").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Account/WeakPasswordUserListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                //固定表格右侧
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }
    var showExport = function () {
        var rqData = "mallID=" + $("#mallID").val();
        rqData += "&shopID=" + $("#shopID").val();
        rqData += "&company=" + $("#company").val();
        rqData += "&status=" + $("#status").val();
        rqData += "&city=" + $("#city").val();
        rqData += "&keywords=" + $("#keywords").val();
        rqData += "&jsfunc=searchData";
        rqData += "&isWeakPwd=1";//筛选出弱口令

        location.href = "/Account/ExportListView?" + rqData;

    }


    //强化弱口令
    var strengthenPwd = function () {
        if (confirm("确定要重置所有弱口令")) {
            var rqData = "mallID=" + $("#mallID").val();
            rqData += "&shopID=" + $("#shopID").val();
            rqData += "&company=" + $("#company").val();
            rqData += "&status=" + $("#status").val();
            rqData += "&city=" + $("#city").val();
            rqData += "&keywords=" + $("#keywords").val();
            rqData += "&jsfunc=searchData";
            rqData += "&isWeakPwd=1";//筛选出弱口令

            var pageContent = $('#list');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Account/StrengthenPwd",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                            window.location.reload();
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

    var handleForm = function () {

        $('#keywords').keypress(function (e) {
            if (e.which == 13) {
                searchData();
            }
        });

        $('#btnSearch').click(function () {
            searchData();
        });


        $('#btnClearShop').click(function () {
            ClearSelShop();
        });

        $('#btnClearMall').click(function () {
            ClearSelMall();
        });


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
                        city:  ""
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
                    markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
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


        //ajax商家autocomplete
        //if ($("#shopIDList1")[0] != null) {
            var mallID = '';
            if ($('#mallID')[0] != null) {
                mallID = $('#mallID option:first').val();
            }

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
                            mallID: mallID,
                            name: term, // search term
                            limit: 10,
                            city: $('#city').val() ? $('#city').val().join() : ""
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
                        markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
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
        

    }

    return {
        init: function () {
            handleForm();

            window.searchData = searchData;
            window.showExport = showExport;
            window.strengthenPwd = strengthenPwd;

        }
    };
}();