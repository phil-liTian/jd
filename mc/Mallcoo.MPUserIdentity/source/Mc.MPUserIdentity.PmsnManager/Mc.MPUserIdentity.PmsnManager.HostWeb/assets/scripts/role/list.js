var List = function () {
    var form = $('#formInfo');

    var deleteRole = function (roleID) {
        if (confirm("确定要删除该角色？")) {
            var rqData = "roleid=" + roleID;

            var pageContent = $('.portlet');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Role/DelRole",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        $('#modal_tip_body').html(res.success ? "操作成功！" : res.err);
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            window.location.reload();
                        }, 2000);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html('操作失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        }
        return false;
    }

    //复制角色
    var copyRole = function (roleID) {
        var rqData = "roleid=" + roleID;
        location.href = "/Role/CopyRole?" + rqData;
    }

    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var selItem = null;
        if ($('#mallIDList1')[0] != null) {
            if ($("#s2id_mallIDList1").find(".select2-chosen").text() != "") {
                selItem = $('#mallIDList1').select2('data');
                if (selItem == null) {
                    $("#mallID").val(0);
                    $("#mallName").val("");
                } else {
                    $("#mallID").val(selItem.ID);
                    $("#mallName").val(selItem.Name);
                }
            }
        } else {
            if ($('#mallIDList').val() > 0) {
                $("#mallID").val($('#mallIDList').val());
                $("#mallName").val($('#mallIDList option:selected').text());
            } else {
                $("#mallID").val(0);
                $("#mallName").val("");
            }
        }
        if ($("#mallID").val() == "")
            $("#mallID").val(0);

        if ($('#mallGroupIDList1')[0] != null) {
            if ($("#s2id_mallGroupIDList1").find(".select2-chosen").text() != "") {
                selItem = $('#mallGroupIDList1').select2('data');
                if (selItem == null) {
                    $("#mallGroupID").val(0);
                    $("#mallGroupName").val("");
                } else {
                    $("#mallGroupID").val(selItem.ID);
                    $("#mallGroupName").val(selItem.Name);
                }
            }
        } else {
            if ($('#mallGroupIDList').val() > 0) {
                $("#mallGroupID").val($('#mallGroupIDList').val());
                $("#mallGroupName").val($('#mallIDList option:selected').text());
            } else {
                $("#mallGroupID").val(0);
                $("#mallGroupName").val("");
            }
        }
        if ($("#mallGroupID").val() == "")
            $("#mallGroupID").val(0);

        var rqData = {
            mid: $("#mallID").val(),
            gid: $("#mallGroupID").val(),
            keyword: $("#keyword").val(),
            roleType: $("#RoleType").val(),
            jsFunc: "searchData",
            pageIndex: pageIndex,
            pageSize: 10
        }

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Role/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                //fixedTableColumn('', '', '1');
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

        return false;
    }

    var clearMallName = function () {
        $("#mallIDList1").val("");
        $("#mallID").val("");
        $("#mallName").val("");
        $("#s2id_mallIDList1").find(".select2-chosen").text("");
    }
    var clearMallGroupName = function () {
        $("#mallGroupIDList1").val("");
        $("#mallGroupID").val("");
        $("#mallGroupName").val("");
        $("#s2id_mallGroupIDList1").find(".select2-chosen").text("");
    }


    var handleForm = function () {

        //ajax商场autocomplete
        if ($("#mallIDList1")[0] != null) {
            $("#mallIDList1").select2({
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

                    if (mall.Logo !== "" && mall.Logo !== null && mall.Logo !== undefined && mall.ID < 10000) {
                        if (mall.Logo.substr(0, 2) == "mc") {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                        } else {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                        }
                    } else if (mall.Logo !== "" && mall.Logo !== null && mall.Logo !== undefined && mall.ID >= 10000) {
                        markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(mall.Logo, 50, 50) + "'/></td>";
                    }
                    else {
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
        }

        //ajax集团autocomplete
        if ($("#mallGroupIDList1")[0] != null) {
            $("#mallGroupIDList1").select2({
                placeholder: "请输入集团名称",
                minimumInputLength: 1,
                ajax: {
                    type: "POST",
                    url: "/Service/GetMallGroupList",
                    dataType: 'json',
                    data: function (term, page) {
                        return {
                            name: term,
                            limit: 10,
                        };
                    },
                    results: function (data, page) {
                        return {
                            results: data.mallGroups
                        };
                    }
                },
                initSelection: function (element, callback) {

                    var vals = element.val();
                    var texts = $('#mallGroupName').val();

                    callback({ ID: vals, FullName: texts });
                },
                id: function (obj) {
                    return obj.ID;
                },
                formatResult: function (mallGroup) {
                    var markup = "<table class='movie-result'><tr>";

                    if (mallGroup.Logo !== "" && mallGroup.Logo !== null && mallGroup.Logo !== undefined) {
                        markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(mallGroup.Logo, 50, 50) + "'/></td>";
                    }
                    else {
                        markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                    }
                    markup += "<td valign='top'><h5 style='margin-left:5px;'>" + mallGroup.FullName + "</h5>";
                    markup += "</td></tr></table>"
                    return markup;
                }, // omitted for brevity, see the source of this page
                formatSelection: function (mallGroup) {
                    return mallGroup.FullName;
                }, // omitted for brevity, see the source of this page
                dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
                escapeMarkup: function (m) {
                    return m;
                } // we do not want to escape markup since we are displaying html in results
            });
        }

        $('#btnSearch').click(function () {
            searchData();
        });

        $('#btnClearMall').click(function () {
            clearMallName();
        });
        $('#btnClearMallGroup').click(function () {
            clearMallGroupName();
        });

        searchData();
    }

    return {
        init: function () {
            handleForm();
            //searchData();//加载数据

            window.searchData = searchData;
            window.deleteRole = deleteRole;
            window.copyRole = copyRole;
        }
    };
}();