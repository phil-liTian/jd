var crmTwoUpgradeThreeSetting = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var postData = {
            subGroupIDName: $.trim($("#txt_subgroupinfo").val()),
            groupIDName: $.trim($("#txt_groupinfo").val()),
            mallId: $.trim($("#txt_mallId").val()),
            crmType: $("#crmType").val(),
            upStatus: $("#upStatus").val(),
            jsFunc: "searchData",
            pageIndex: pageIndex,
            pageSize: App.PageSize
        };

        var pageContent = $('#div_main1');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/user/CrmTwoUpgradeThree/CrmTwoUpgradeThreeListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });
        //alert($("#txt_mallId").val());
        return false;
    }

    var handleForm = function () {
        $('#txt_subgroupinfo,#txt_groupinfo').keypress(function (e) {
            if (e.which == 13) {
                searchData();
                return false;
            }
        });

        $('#btnSearch').click(function () {
            searchData();
        });

        //商家列表
        $("#txt_mallId").select2({
            placeholder: "请输入项目ID、项目名称搜索",
            minimumInputLength: 0,
            multiple: false,
            allowClear: true, //是否允许清空选中
            ajax: {
                type: "POST",
                url: "/api/user/CrmTwoUpgradeThree/GetMallList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        name: term, // search term
                        limit: 10
                    };
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter remote JSON data
                    return {
                        results: data.shops
                    };
                }
            },
            id: function (obj) {
                return obj.ID;
            },
            initSelection: function (element, callback) {
                var data = [];
                var vals = element.val().split(",");
                var texts = $('#txt_mallname').val().split(",");

                if (vals != null) {
                    $.each(vals, function (i, v) {
                        data.push({ ID: v, Name: texts[i] });
                    });
                }

                callback(data);
            },
            formatResult: function (shop) {
                var block = "";
                //var folder = "mc";
                var markup = "<table class='movie-result'><tr>";

                //if (shop.Logo !== "" && shop.Logo !== null && shop.Logo !== undefined) {
                //    markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
                //} else {
                //    markup += "<td valign='top'><img src='/a/user/assets/img/avatar.png'/></td>";
                //}


                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + "[" + shop.ID + "]" + shop.Name + "</h5>";
                //markup += "<td valign='top'><h5 style='margin-left:5px;'>" + '[' + block + shop.Floor + '层] ' + shop.Name + "</h5>";
                markup += "</td></tr></table>";

                return markup;
            }, // omitted for brevity, see the source of this page
            formatSelection: function (shop) {
                $("#txt_mallId").val(shop.ID);
                $("#txt_mallname").val("[" + shop.ID + "]" + shop.Name);
                return "[" + shop.ID + "]" + shop.Name;
            }, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });
    }

    var mallDetail = function (objItem) {
        $("#tb_MallDetail").html('');
        $("#divMallDetail").modal('show');
        var html = '';

        objItem = eval("(" + objItem + ")");

        $(objItem).each(function (i, item) {
            html += '<tr>';
            html += '    <td>';
            html += '        <div class="form-group col-md-12" style="padding-left: 0px; padding-right: 5px;">';
            html += '            ' + item.MallID + '';
            html += '        </div>';
            html += '    </td>';
            html += '    <td>';
            html += '        <div class="form-group col-md-12" style="padding-left: 0px; padding-right: 5px;">';
            html += '            ' + item.MallName + '';
            html += '        </div>';
            html += '    </td>';          
            html += '</tr>';
        });
        $("#tb_MallDetail").append(html);
    };
    return {
        init: function () {
            handleForm();
            window.searchData = searchData;
            searchData();
            window.mallDetail = mallDetail;
        },
    };
}();