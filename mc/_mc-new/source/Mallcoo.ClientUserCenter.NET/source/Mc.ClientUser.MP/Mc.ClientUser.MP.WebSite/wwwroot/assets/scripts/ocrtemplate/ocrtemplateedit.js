let Edit = {
    initTradeNoOut: function () {
        $('select[name="TradeNoOut"]').change(function () {
            let tradeNoOut = $(this).val();
            // 流水号类型、流水号前置词、流水号起始位、流水号基础长度、流水号最小长度字段必填
            if (tradeNoOut === '1') {
                $('.trade-no-out-check .required').show();
                $('.trade-no-out-check .form-control').attr('required', 'required');
            } else {
                $('.trade-no-out-check .required').hide();
                $('.trade-no-out-check .form-control').removeAttr('required');
            }
        });
    },
    initSave: function () {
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
                            let errors = {};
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
                        }
                        else {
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
    initForm: function () {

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
            var prev = $(param).val();
            if (!value || value == "" || !prev || prev == "")
                return true;
            return parseInt(value) >= parseInt(prev);
        };

    },
    initDefaultVersion: function () {
        let formData = $('#form').serializeObject();
        for (let id in formData) {
            if (id != "ID" && $('#' + id).val() != undefined) {
                $('#' + id).data('origin', $('#' + id).val());
            }
        }
        $('.form-control').unbind('change').change(function () {
            let origin = $(this).data('origin');
            if (origin === undefined) {
                return;
            }
            let val = $.trim($(this).val());
            if (origin !== val && !$(this).hasClass('form-control-change')) {
                $(this).addClass('form-control-change');
            }
        });
        // TODO: Ajax
    },
    //initCurrentVersionItem: function (data){
    //    let $that = $('.panel-body-version-item:first-child');
    //    $that.data('id', data['id']);
    //    $that.find('.UpdateOn').text(data['updateOn']);
    //    $that.find('.Updator').text(data['updator']);
    //    $that.find('.Remark').text(data['remark']);
    //},
    initSelectVersion: function (templateID, type) {
        let _that = this;
        $.ajax({
            type: "GET",
            url: "/OCRTemplate/GetOCRTemplateRecord?templateId=" + templateID + "&type=" + type,
            timeout: 2000,
            success: function (res) {
                _that.loadDefaultValue(res.data);
            },
            error: function (res) {
            }
        });
    },
    loadDefaultValue: function (data) {
        let _that = this;
        $('#currentVersion').text(data.Version);
        $('#selectShopID').text(data.ShopName + ' (' + data.ShopID + ')');
        let formData = $('#form').serializeObject();
        for (let id in formData) {
            if (id != "ID" && data[id] != undefined) {
                $('#' + id).val(data[id]);
                $('#' + id).data('origin', data[id]);
            }
        }
        $('.form-control').removeClass('form-control-change');
        $('.form-control').unbind('change').change(function () {
            let origin = $(this).data('origin');
            if (origin === undefined) {
                return;
            }
            let val = $.trim($(this).val());
            if (origin !== val && !$(this).hasClass('form-control-change')) {
                $(this).addClass('form-control-change');
            }
        });
        _that.initTradeNoOut();
    },
    initVersionItem: function (templateID) {
        let _that = this;
        $('#btnVersionItemMore').click(function () {
            let text = $(this).text();
            if (text === '更多') {
                $('.version-item-more').show();
                $(this).text('收起');
            } else {
                $('.version-item-more').hide();
                $(this).text('更多');
            }
        });
        $('.panel-body-version-item').click(function () {
            let thatclick = this;
            if ($(thatclick).hasClass('active')) {
                return;
            }
            var hasChange = $('.form-control').hasClass('form-control-change');
            if (hasChange) {
                $('#divConfirm').modal('show');
                $("#btnConfirm").one("click", (function () {
                    $('.panel-body-version-item').removeClass('active');
                    $(thatclick).addClass('active');
                    _that.initSelectVersion($(thatclick).data('id'), $(thatclick).data('type'));
                }));
            }
            else {
                $('.panel-body-version-item').removeClass('active');
                $(thatclick).addClass('active');
                _that.initSelectVersion($(thatclick).data('id'), $(thatclick).data('type'));
            }
        });
    },
    initOcrTemplatelock: function () {
        let _that = this;
        var rqData = {
            mallId: $("#MallID").val(),
            shopId: $("#ShopID").val(),
            templateId: $("#ID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/OCRTemplate/GetOcrTemplateLock",
            success: function (res) {
                let locks = $(".ocrTemplateLock");
                if (locks == undefined || locks.length == 0) {
                    return;
                }
                locks.each(function (index, item) {
                    if (res.data[item.id] != null) {
                        if (res.data[item.id]) {
                            $(item).find("i").removeClass();
                            $(item).find("i").addClass("icon-lock");
                            $(item).unbind("click").click(function () {
                                let _obj = this;
                                $('#divLockStatusConfirm').modal('show');
                                $("#btnLockStatusConfirm").one("click", (function () {
                                    _that.updateOcrTemplatelock(rqData.mallId, rqData.shopId, rqData.templateId, $(item).data("locktype"), false, _obj);
                                }));
                            });
                        }
                        else {
                            $(item).find("i").removeClass();
                            $(item).find("i").addClass("icon-unlock");
                            $(item).unbind("click").click(function () {
                                let _obj = this;
                                $('#divLockStatusConfirm').modal('show');
                                $("#btnLockStatusConfirm").one("click", (function () {
                                    _that.updateOcrTemplatelock(rqData.mallId, rqData.shopId, rqData.templateId, $(item).data("locktype"), true, _obj);
                                }));
                            });
                        }
                    }
                });
            },
            error: function (res) {
                App.showTips('数据获取失败，请重试!');
            }
        });
    },
    updateOcrTemplatelock: function (mallId, shopId, templateId, locktype, status, obj) {
        let _that = this;
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        var rqData = {
            mallId: mallId,
            shopId: shopId,
            templateId: templateId,
            locktype: locktype,
            status: status
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/OCRTemplate/UpdateOcrTemplateLock",
            success: function (res) {
                App.unblockUI(pageContent);
                if (status) {
                    $(obj).find("i").removeClass();
                    $(obj).find("i").addClass("icon-lock");
                    $(obj).unbind("click").click(function () {
                        let _obj = this;
                        $('#divLockStatusConfirm').modal('show');
                        $("#btnLockStatusConfirm").one("click", (function () {
                            _that.updateOcrTemplatelock(rqData.mallId, rqData.shopId, rqData.templateId, locktype, false, _obj);
                        }));
                    });
                }
                else {
                    $(obj).find("i").removeClass();
                    $(obj).find("i").addClass("icon-unlock");
                    $(obj).unbind("click").click(function () {
                        let _obj = this;
                        $('#divLockStatusConfirm').modal('show');
                        $("#btnLockStatusConfirm").one("click", (function () {
                            _that.updateOcrTemplatelock(rqData.mallId, rqData.shopId, rqData.templateId, locktype, true, _obj);
                        }));
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    },
    init: function () {
        //let templateID = $('input[name="ID"]').val();
        this.initTradeNoOut();
        this.initForm();
        this.initDefaultVersion();
        this.initSave();
        this.initVersionItem();
        this.initOcrTemplatelock();
        window.updateOcrTemplatelock = this.updateOcrTemplatelock;
    }
}