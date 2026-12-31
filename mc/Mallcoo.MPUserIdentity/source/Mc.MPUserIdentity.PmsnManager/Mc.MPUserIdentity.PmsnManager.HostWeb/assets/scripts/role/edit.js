var Edit = function () {
    var form = $('#formInfo');
    var beforeChange = "";//新增
    var isAdd = false;
    var currentSiteID = "";//更新时

    var postData = function () {
        if (form.validate().form()) {

            var selItem = null;
            if ($('#mallIDList1')[0] != null) {
                var chosenMall = $("#s2id_mallIDList1").find(".select2-chosen").text();
                if (chosenMall != null && chosenMall != "") {
                    $('#mallIDList1').val();
                    $("#mallID").val($('#mallIDList1').val());
                    $("#mallName").val(chosenMall);
                } else {
                    $("#mallID").val(0);
                    $("#mallName").val("");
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



            var formJson = form.serializeObject();

            var selSiteID = formJson.SiteIDList;
            formJson.SiteIDList = selSiteID.split(',');

            if (formJson.PermissionIDList == null || formJson.PermissionIDList == "") {
                window.alert("请选择角色权限点");
                return;
            } else {
                var sel = formJson.PermissionIDList;
                formJson.PermissionIDList = sel.split(',');
            }

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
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

                    $('#modal_tip_body').html('保存失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        }
        return false;
    }

    var showPermissionL = function ()
    {
        var siteIDS = $("#SiteIDList").val();
        var siteNas=$("#SiteIDName").val();
        if (siteIDS == "")
        {
            return;
        }
        var rqData = {
            roleid:$("#ID").val(),
            siteIDList: siteIDS.split(','),
            siteNameList: siteNas.split(',')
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
    
    //显示角色
    var showRole = function ()
    {
        //新增
        if (isAdd) {
            isAdd = false;
        } else {
            currentSiteID = "";
            //判断是删除的那个站点
            var siteIDList = $("#SiteIDList").val();//现有
            if (siteIDList == "") {
                currentSiteID = beforeChange;
                beforeChange = "";
            } else {
                //查询出取消的ID
                var arr = siteIDList.split(',');//现有值
                var ar1 = beforeChange.split(',');//新增值
                //把新增值多的数据查询出来
                ar1.forEach(function (s) {
                    if (arr.indexOf(s) == -1)
                    {
                        currentSiteID = s;
                    }
                });
                //把新增的数据中删除 已清理的项
                ar1.splice($.inArray(currentSiteID, ar1), 1);
                beforeChange = ar1.join(",", ar1);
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
        $("#s2id_mallIDList1").find(".select2-chosen").text("");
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
                }
                //,
                //PermissionIDList: {
                //    required: true
                //}
            },

            messages: {
                Name: {
                    required: "请填写名称"
                }
                //,
                //PermissionIDList: {
                //    required: "请选择角色"
                //}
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

        if ($("#SiteIDList")[0] != null) {
            $("#SiteIDList").select2({
                placeholder: "请输入站点名称",
                multiple: true,
                minimumInputLength: 1,
                ajax: {
                    type: "POST",
                    url: "/Service/GetSiteList",
                    dataType: 'json',
                    data: function (term, page) {
                        return {
                            name: term, // search term
                            limit: 10,
                            listSiteID: $("#CurrentSiteList").val()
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
                    var data = [];
                    var vals = element.val().split(",");
                    var texts = $('#SiteIDName').val().split(",");

                    if (vals != null) {
                        $.each(vals, function (i, v) {
                            data.push({ ID: v, FullName: texts[i] });
                        });
                    }

                    callback(data);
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
                    currentSiteID = mall.ID;
                    if (beforeChange == "")
                    { beforeChange = currentSiteID; } else { beforeChange = beforeChange + "," + currentSiteID; }
                    isAdd = true;
                    return mall.FullName;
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

        //站点选择
        $('#SiteIDList').change(function () {
            showRole();
        });
        isAdd = false;
        showPermissionL();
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