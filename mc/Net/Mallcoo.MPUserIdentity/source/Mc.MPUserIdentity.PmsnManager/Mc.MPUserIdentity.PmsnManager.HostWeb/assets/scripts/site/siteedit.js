var SiteEdit = function () {


    //站点信息修改保存
    var SiteEditSave = function () {
        var form = $('#formInfo');
        if (form.validate().form()) {

            var formData = form.serializeObject();
            formData.ID = $("#ID").val();

            var rqData = {
                siteformInfo: JSON.stringify(formData)
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Site/PostSiteEdit",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success == true) {
                            alert("保存成功！");
                            window.location.href = '/Site/SiteList';
                        }else
                        {
                            alert(res.mess);
                        }
                    } else {

                    }
                },
                error: function (res) {
                }
            });
        }
    }

    var BasicRequired = function () {
        var form1 = $('#formInfo');
        var error = $('.alert-danger', form1);
        var success = $('.alert-success', form1);

        form1.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true
                },
                DomainName: {
                    required: true,
                }

            },

            messages: {
                Name: {
                    required: "请填写站点名称"
                },
                DomainName: {
                    required: "请填写站点域名"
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
    }

    //初始化
    var handleForm = function () {
        BasicRequired();
        $('#btnSave').click(function () {
            SiteEditSave();
        });
    }

    return {
        init: function () {
            handleForm();
        }
    };

}();