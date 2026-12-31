var Edit = function () {
    var form = $('#formInfo');
    var beforeChange = "";//新增
    var isAdd = false;
    var currentSiteID = "";//更新时
    var beforeSiteID = "";//更新前

    var postData = function () {
        if (form.validate().form()) {
            var formJson = form.serializeObject();
            var selSiteID = formJson.SiteIDList;
            if (!selSiteID) {
                tip("请选择站点")
                return false;
            }
            formJson.SiteIDList = selSiteID.split(',');

            formJson.PermissionIDList = [];
            $("input[name='PermissionIDList']:checked").each(function (v, e) {
                formJson.PermissionIDList.push(e.value)
            })
            if (formJson.PermissionIDList.length == 0) {
                tip("请选择权限")
                return false;
            }
            formJson.RoleType = $("input[type='radio'][name='RoleType']:checked").val();
            if ($("#mallIDList").length > 0 && !$("#mallIDList").is(':hidden')) {
                formJson.MallName = $("#mallIDList option:selected").text();
            }
            if ($("#mallIDList1").length > 0 && !$("#s2id_mallIDList1").is(':hidden')) {
                formJson.MallName = $("#s2id_mallIDList1").find(".select2-chosen").text();
            }
            if ($("#mallGroupIDList").length > 0 && !$("#mallGroupIDList").is(':hidden')) {
                formJson.MallGroupName = $("#mallGroupIDList option:selected").text();
            }
            if ($("#mallGroupIDList1").length > 0 && !$("#s2id_mallGroupIDList1").is(':hidden')) {
                formJson.MallGroupName = $("#s2id_mallGroupIDList1").find(".select2-chosen").text();
            }
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formJson)) + "&iscopy=" + $("#iscopy").val(),
                url: "/Role/PostEdit",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        $('#modal_tip_body').html(res.success ? "保存成功！" : res.err);
                        $('#modal_tip').modal('show');
                        if (res.success) {
                            setTimeout(function () {
                                $('#modal_tip').modal('hide');
                                window.location.href = "/Role/List/";
                            }, 2000);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    tip('保存失败，请重试!');
                }
            });
        }
        return false;
    }

    var tip = function (message) {
        $('#modal_tip_body').html(message);
        $('#modal_tip').modal('show');
        setTimeout(function () {
            $('#modal_tip').modal('hide');
        }, 2000);
    }

    var showPermissionL = function () {
        var siteIDS = $("#SiteIDList").val();
        beforeSiteID = siteIDS;
        //var siteNas = $("#SiteIDName").val();
        if (siteIDS == "" || siteIDS == null) {
            return;
        }
        var rqData = {
            roleid: $("#ID").val(),
            siteIDList: siteIDS,
            iscopy: $("#iscopy").val()
            //siteNameList: siteNas.split(',')
        }
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Role/EditListView1",
            success: function (res) {
                if (res != null && res != "") {

                    $('#roleSelDiv').append(res);
                }
            },
            error: function (res) {

            }
        });

    }

    //取两个数组不一样的数据
    Array.prototype.intersect = function (b) {
        if (b == null || b.length <= 0) {
            return [];
        }
        var flip = {};
        var res = [];
        for (var i = 0; i < b.length; i++) flip[b[i]] = i;
        for (i = 0; i < this.length; i++)
            if (flip[this[i]] == undefined) res.push(this[i]);
        return res;
    }

    //显示角色
    var showRole = function () {
        currentSiteID = "";
        if ($("#SiteIDList").val() == null) {
            //删除全部
            $("#roleSelDiv").html("");
            beforeSiteID = "";
            return;
        }
        else {
            var siteIDList = $("#SiteIDList").val();//现有
            if (beforeSiteID == "" || beforeSiteID == null) {
                //新增 
                currentSiteID = siteIDList;
                beforeSiteID = siteIDList;
            } else {
                var addSiteid = siteIDList.intersect(beforeSiteID);
                if (addSiteid.length > 0)//新增
                {
                    currentSiteID = addSiteid.join(",", addSiteid);
                } else {
                    //减少
                    var plussiteid = beforeSiteID.intersect(siteIDList);
                    if (plussiteid.length > 0) {
                        currentSiteID = plussiteid.join(",", plussiteid);
                    }
                }

                beforeSiteID = siteIDList;
            }
        }
        if (currentSiteID != "") {
            var rqData = {
                siteID: currentSiteID,
                id: $("#ID").val()
            }

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Role/EditListView",
                success: function (res) {
                    if (res != null && res != "") {
                        //判断是增加还是删除 
                        if ($("#SiteID" + currentSiteID).val() == undefined) {
                            //如果是增加
                            $('#roleSelDiv').append(res);

                        } else {
                            //如果是删除
                            $("#SiteID" + currentSiteID).remove();
                        }
                    }
                },
                error: function (res) {

                }
            });
        }
    }

    //选择权限点
    var permissionCheck = function (obj, id) {
        var currentPermissionIDList = $("#hdPermissionIDList").val();
        if (obj.checked == true) {
            if (currentPermissionIDList == "") {
                currentPermissionIDList = id;
            } else {
                currentPermissionIDList = currentPermissionIDList + "," + id;
            }
        } else {
            var arr = currentPermissionIDList.split(",");
            arr.forEach(function (s) {
                if (s == id) {
                    arr.splice($.inArray(s, arr), 1)
                }
            });
            currentPermissionIDList = arr.join(",", arr);
        }
        $("#hdPermissionIDList").val(currentPermissionIDList);
    }

    //清除选择的商场
    var clearMallName = function () {
        $("#mallIDList1").val("");
        $("#mallID").val("");
        $("#mallName").val("");
        $("#s2id_mallIDList1").find(".select2-chosen").text("请输入商场名称");
    }
    //清除选择的集团
    var clearMallGroupName = function () {
        $("#mallGroupIDList1").val("");
        $("#mallGroupID").val("");
        $("#mallGroupName").val("");
        $("#s2id_mallGroupIDList1").find(".select2-chosen").text("请输入集团名称");
    }
    //切换角色类型
    var rotypeChange = function (roleType, clear) {
        var mallIDList;
        var groupIDList;
        if ($("#mallIDList").length > 0) {
            mallIDList = $("#mallIDList");
        }
        if ($("#mallIDList1").length > 0) {
            mallIDList = $("#mallIDList1");
        }
        if ($("#mallGroupIDList").length > 0) {
            groupIDList = $("#mallGroupIDList");
        }
        if ($("#mallGroupIDList1").length > 0) {
            groupIDList = $("#mallGroupIDList1");
        }
        if (roleType == "1") {
            $("#divMallList").hide();
            $("#divMallGroupList").hide();
            $("#divMallList1").hide();
            $("#divMallGroupList1").hide();
            mallIDList.rules("remove", "required");
            groupIDList.rules("remove", "required");
            if (clear) {
                clearMallName();
                clearMallGroupName();
            }

        }
        else if (roleType == "2") {
            $("#divMallList").hide();
            $("#divMallGroupList").show();
            $("#divMallList1").hide();
            $("#divMallGroupList1").show();
            mallIDList.rules("remove", "required");
            groupIDList.rules("add", { required: true, messages: { required: "请选择集团" } });
            if (clear) {
                clearMallName();
                clearMallGroupName();
            }
        }
        else if (roleType == "3") {
            $("#divMallList").show();
            $("#divMallGroupList").hide();
            $("#divMallList1").show();
            $("#divMallGroupList1").hide();
            mallIDList.rules("add", { required: true, messages: { required: "请选择商场" } });
            groupIDList.rules("remove", "required");
            if (clear) {
                clearMallName();
                clearMallGroupName();
            }
        }
    }

    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true
                },
                RoleType: {
                    required: true
                },
                SiteIDList: {
                    required: true
                },
                PermissionIDList: {
                    required: true
                }
            },

            messages: {
                Name: {
                    required: "请填写名称"
                },
                RoleType: {
                    required: "请选择角色类型"
                },
                SiteIDList: {
                    required: "请选择站点"
                },
                PermissionIDList: {
                    required: "请选择权限点"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-9'));
            },

            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },

            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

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
                            city: $('#city').val() ? $('#city').val().join() : ""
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
        };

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
                    results: function (data, page) { // parse the results into the format expected by Select2.
                        // since we are using custom formatting functions we do not need to alter remote JSON data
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
                    //var folder = "mc";
                    var markup = "<table class='movie-result'><tr>";

                    if (mallGroup.Logo !== "" && mallGroup.Logo !== null && mallGroup.Logo !== undefined) {
                        if (mall.Logo.substr(0, 2) == "mc") {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(mallGroup.Logo, 50, 50) + "'/></td>";
                        } else {
                            markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.mp_img_folder + "/" + App.getNewImage(mallGroup.Logo, 50, 50) + "'/></td>";
                        }
                    } else {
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
        };

        $('#btnSave').click(function () {
            postData();
        });

        $('#btnClearMall').click(function () {
            clearMallName();
        });

        $('#btnClearMallGroup').click(function () {
            clearMallGroupName();
        });

        //站点选择
        $('#SiteIDList').change(function () {
            showRole();
        });
        isAdd = false;
        showPermissionL();
        //角色类型切换
        $("input[type='radio'][name='RoleType']").change(function () {
            rotypeChange($(this).val(), true);
        });
        rotypeChange($("input[type='radio'][name='RoleType']:checked").val(), false);
    }

    return {
        init: function () {
            handleForm();
            window.clearMallName = clearMallName;
            window.showRole = showRole;
            window.permissionCheck = permissionCheck;
        }
    };
}();