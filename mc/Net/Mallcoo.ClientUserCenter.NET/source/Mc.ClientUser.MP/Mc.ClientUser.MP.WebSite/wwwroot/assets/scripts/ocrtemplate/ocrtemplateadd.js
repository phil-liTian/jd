let Add = {
    initTradeNoOut: function(){
        $('select[name="TradeNoOut"]').change(function(){
            let tradeNoOut = $(this).val();
            // 流水号类型、流水号前置词、流水号起始位、流水号基础长度、流水号最小长度字段必填
            if(tradeNoOut === '1'){
                $('.trade-no-out-check .required').show();
                $('.trade-no-out-check .form-control').attr('required', 'required');
            }else{
                $('.trade-no-out-check .required').hide();
                $('.trade-no-out-check .form-control').removeAttr('required');
            }
        });
    },
    initShopSelect: function(){
        let postData = {
            mallID: $('input[name="MallID"]').val()
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/OCRTemplate/GetShopListByMallID",
            success: function (res) {
                if (res != null && res != "") {
                    let html = "<option value=''>请选择</option>";
                    $.each(res.shops, function (i, item) {
                        html += "<option value='" + item.ID + "'>" + item.Name + "(" + item.ID + ") </option>";
                    });

                    $("#ShopID").html(html);
                }
            }
        });
    },
    initSave: function(){
        $('#btnSave').click(function () {
            let form = $('#form');
            if (form.validate().form()) {
                App.blockUI(form, false);
                let formData = form.serializeObject();
                // 提交请求
                $.ajax({
                    type: "POST",
                    data: formData,
                    url: "/OCRTemplate/OCRTemplateSave",
                    success: function (res) {
                        if (res && res.errors && res.errors.length > 0) {
                            let errors ={};
                            for (let errorsKey in res.errors) {
                                let item = res.errors[errorsKey];
                                errors[item.Name] = item.Message;
                            }
                            $('#form').validate().showErrors(errors)
                        }
                        if (res.success == true) {
                            App.showTips("提交成功！", 3000, function () {
                                App.unblockUI(form);
                                window.location.reload();
                            });
                        } else {
                            App.unblockUI(form);
                            App.showTips(res.mess);
                        }
                    },
                    error: function (res) {
                        App.unblockUI(form);
                        App.showTips('处理失败，请重试!');
                    }
                });
            }
        });
    },
    initForm: function(){

        let form = $('#form');
        let error = $('.alert-danger', form);
        let success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        $.validator.methods.gt = function (value, element, param) {
            let prev = $(param).val();
            if (!value || value == "" || !prev || prev == "")
                return true;
            return parseInt(value) >= parseInt(prev);
        };

    },
    init: function(){
        this.initTradeNoOut();
        this.initShopSelect();
        this.initForm();
        this.initSave();
    }
}