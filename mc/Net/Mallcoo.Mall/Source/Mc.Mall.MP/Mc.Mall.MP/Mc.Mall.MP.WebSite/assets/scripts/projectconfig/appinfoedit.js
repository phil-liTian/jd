var Edit = function () {
    var form = $('#form');

    //保存
    var saveSettings = function () {
        if (form.validate().form()) {
            var formJson = form.serializeObject();
            //if (formJson.IsDeveloper == "on") {
            //    formJson.IsDeveloper = true;
            //}
            //else {
            //    formJson.IsDeveloper = false;
            //}

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var certificatelist = [
            {
                "ID": 1,
                //"CertBytes":$("#Certificate1").val(),
                "IsSanBox": true,
                "CertPwd": $("#PushSecret").val()
            },
            {
                "ID": 2,
                //"CertBytes": $("#Certificate2").val(),
                "IsSanBox": false,
                "CertPwd": $("#PushSecret").val()
            },
            {
                "ID": 3,
                //"CertBytes": $("#Certificate3").val(),
                "IsSanBox": true,
                "CertPwd": $("#PushSecret").val()
            },
            {
                "ID": 4,
                //"CertBytes": $("#Certificate4").val(),
                "IsSanBox": false,
                "CertPwd": $("#PushSecret").val()
            }
            ];
            
            var postData = {
                data: encodeURIComponent(JSON.stringify(formJson)),
                certificatelist: encodeURIComponent(JSON.stringify(certificatelist)),
                certificate1: $("#Certificate1").val(),
                certificate2: $("#Certificate2").val(),
                certificate3: $("#Certificate3").val(),
                certificate4: $("#Certificate4").val()
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/ProjectConfig/DoSaveAppInfo",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                                window.location.reload();
                            });
                        } else {
                            App.showTips(res.err, 1500, function () {

                            });
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

    function Upload(elem){
        var _uploadify = $("#idCertificate" + elem).uploadify({
            'swf': '/assets/scripts/plugins/jquery-uploadify-v3.2.1/uploadify.swf',
            'uploader': '/Service/GetUploadFileContent',
            //'folder': folder,
            'buttonImage': '/assets/img/upfilelogo.png',
            //'buttonClass': 'uploadifybutton',
            //'rollover': true,
            'method': 'post',
            'cancelImg': '//i0.mallcoo.net/public/cms/mp/plugins/jquery-uploadify-v3.2.1/uploadify-cancel.png',
            'width': 66,
            'height': 20,
            //'scriptAccess': 'always',
            //'auto': true,
            //'multi': false,
            'fileTypeExts': '*.p12;',
            'fileTypeDesc': 'Excel Files (*.p12;)',
            'onUploadError': function (file, errorCode, errorMsg, errorString) {
                alert('The file ' + file.name + ' could not be uploaded: ' + errorString);
            },
            'onUploadSuccess': function (file, data, response) {
                if (data != null) {
                    var jsondata = JSON.parse(data);
                    if (jsondata.IsSuccess) {
                        var fileContent = jsondata.fileContent;
                        $("#Certificate" + elem).val(data);
                        $("#divc"+elem).show();
                    }
                    else {
                        showTip("更新失败," + jsondata.err, 2, 1, closeDialog());
                    }
                }
                //if (data!="" || data!=undefined) {
                //    $("#Certificate").val(data);
                //} else {
                //    showTip("更新失败," + data.err, 2, 1, closeDialog());
                //}
            }
        });
    }

    //处理表单
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                OSType: {
                    required: true,
                },
                ProjectAppID: {
                    required: true,
                },
                Name: {
                    required: true,
                    maxlength:30
                }
            },

            messages: {
                OSType: {
                    required: "请选择操作系统类型",
                },
                ProjectAppID: {
                    required: "请选择APP信息配置关联名称",
                },
                Name: {
                    required: "请输入APP名称",
                    maxlength: "名称长度不超过30个字符"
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
            saveSettings();
        });
        //$(".make-switch").bootstrapSwitch();

        Upload("1");
        Upload("2");
        Upload("3");
        Upload("4");

    }

    return {
        init: function () {
            handleForm();
        },
    };
}();