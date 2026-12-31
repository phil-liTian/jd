var AppInfoList = function () {
    //搜索
    var searchData = function (pageIndex) {

        pageIndex = pageIndex || 1;
        var rqData = {
            appInfoId: $("#AppInfoId").val(),
            appSettingID: $("#AppSettingID").val(),
            pageIndex: pageIndex,
            pageSize: 10,
            jsFunc: "searchData"
        };

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/AppSetting/AppInfoListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                //action
                fixedTableColumn('','','1');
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

    var handleForm = function () {

        //$('#keyword').keypress(function (e) {
        //    if (e.which == 13) {
        //        searchData();
        //        return false;
        //    }
        //});
        $('#btnSearch').click(function () {
            searchData();
        });
    }

    return {
        init: function () {
            handleForm();
            window.searchData = searchData;
            searchData();
        }
    };
}();


var AppInfoEdit = function () {

    var form = $('#formAppInfo');

    //保存
    var saveAppSettings = function () {
        $("#AppSettingID").removeAttr("disabled");
        $("#OSType").removeAttr("disabled");
        if (form.validate().form()) {
            var formJson = form.serializeObject();
            $.ajax({
                type: "POST",
                data: "data=" + encodeURIComponent(JSON.stringify(formJson)) + "&isAdd=" + $("#IsAdd").val() + "&appId=" + $("#hidID").val(),
                url: "/AppSetting/SaveAppInfoObj",
                success: function (res) {
                    if (res.result && $("#IsAdd").val().toUpperCase() == "TRUE") {
                        App.showTips("保存成功");
                        setTimeout(function () {
                            window.location.replace("/AppSetting/AppInfoEdit?appId=" + res.err);
                        }, 2000);
                    }
                    else
                        App.showTips(res.err);
                },
                error: function (res) {
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                ID: {
                    required: true,
                    number: true
                }
            },

            messages: {
                ID: {
                    required: "请填写表识Id",
                    number: "Id只能是数字"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                .closest('.form-group').removeClass('has-error'); // set error class to the control group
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

        $('#btnSave').click(function () {
            saveAppSettings();
        });


    }
   
    return {
        //main function to initiate the module
        init: function () {
            handleBasicInfo();
            handleUploadify();
        
            window.addFeeType = addFeeType;
            window.delFeeType = delFeeType;
        }
    };

}();