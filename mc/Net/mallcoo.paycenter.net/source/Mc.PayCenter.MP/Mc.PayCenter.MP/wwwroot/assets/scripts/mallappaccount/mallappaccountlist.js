var MallAppAccountList = function () {
    var searchList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var mallAppAccount = {};

        var postData = {
            mallID: Number($("#txt_MallId").val()),
            appId: Number($("#txt_AppId").val()),
            //enabled: $("#txt_AppId").val(),
            //customPayAccount: $("#txt_AppId").val(),
            jsFunc: "MallAppAccountList.searchList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallAppAccount/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var ClearSelMall = function () {
        $("#txt_MallId").val("");
        $("#s2id_txt_MallId").find(".select2-chosen").text("");
        $("#MallID").val("");
        $("#MallName").val("");
    }

    var handleForm = function () {
        $('#btnClearMall').click(function () {
            ClearSelMall();
        });

        $("#txt_MallId").select2({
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
                        markup += "<td valign='top'><img src='//i1.mallcoo.cn/mc/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                    } else {
                        markup += "<td valign='top'><img src='//i1.mallcoo.cn/sp_mall/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                    }
                } else {
                    markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                }

                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + mall.FullName + "</h5>";
                markup += "</td></tr></table>"
                return markup;
            }, // omitted for brevity, see the source of this page
            formatSelection: function (mall) {
                $("#MallID").val(mall.ID);
                $("#MallName").val(mall.Name);
                return mall.FullName;
            }, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });
        searchList();
    }

    return {
        init: function () {
            handleForm();
        },
        searchList: searchList
    }
}();