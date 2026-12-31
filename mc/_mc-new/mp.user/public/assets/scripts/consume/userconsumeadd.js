var Edit = function () {
    var form = $('#formConsumeRule');
    var temporaryCardno = 0;

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {
            if (isCurrentDate()) {
                var pageContent = $('form');
                App.blockUI(pageContent, false);

                var formData = form.serializeObject();
                var mallcardid = formData.MallCardID;
                delete formData.CardNoMobile;
                delete formData.MallCardID;
                var btime = formData.TradeTime + " " + formData.TradeTime_HH;
                delete formData.TradeTime_HH;
                formData.TradeTime = btime;
                $("#btnSave").attr("disabled", true);
                
                MpService.Consume.checkUserConsumeAdd({
                    mallcardid: mallcardid,
                    postData: JSON.stringify(formData)
                }).then(function (res) {
                    if (res.Code === 1) {
                        window.location.reload();
                    } else {
                        $("#btnSave").attr("disabled", false);
                        App.unblockUI(pageContent);
                        App.showTips(res.Message || '保存失败');
                    }
                }).catch(function (error) {
                    $("#btnSave").attr("disabled", false);
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                });
            }
        }
    }


    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNo").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
        }

        var params = {
            cardno: $('#CardNo').val().trim(),
            mobile: $('#Mobile').val().trim(),
            applyTimeStart: $('#ApplyTimeStart').val(),
            applyTimeEnd: $('#ApplyTimeEnd').val(),
            createTimeStart: $('#CreateTimeStart').val(),
            createTimeEnd: $('#CreateTimeEnd').val(),
            mallId: $('#MallID').val(),
            tradeSerialNo: $("#SearchTradeSerialNo").val().trim(),
            shopName: $("#SearchShopName").val().trim(),
            payType: $("#PayType").val(),
            bonusVerifyStatus: $("#BonusVerifyStatus").val(),
            pageIndex: pageIndex,
            pageSize: 20,
            consBonusOrigin: $("#ConsBonusOrigin").val(),
            amountStart: $("#AmountStart").val(),
            amountEnd: $("#AmountEnd").val(),
            cardtypeid: $('#cardTypeID').val()
        };

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        MpService.Consume.getUserHistoryListView(params).then(function (res) {
            App.unblockUI(pageContent);
            
            if (res.Code === 1 && res.Data) {
                // 使用Nunjucks模板渲染
                if (typeof nunjucks !== 'undefined' ) {
                    var template = $('#user-history-list-template').html();
                    var html = nunjucks.renderString(template, {
                        items: res.Data.Data || [],
                        showOperation: false
                    });
                    
                    $('#list').html(html);
                    
                    // 渲染分页组件
                    if (res.Data.TotalCount > res.Data.PageSize) {
                        if ($('#pager').length === 0) {
                            $('#list').append('<div class="dataTables_paginate paging_bootstrap"><div id="pager" class="pager"></div></div>');
                        }
                        
                        $('#pager').mcPager({
                            pageIndex: res.Data.PageIndex || 1,
                            pageSize: res.Data.PageSize,
                            total: res.Data.TotalCount,
                            onPageChange: function(pageIndex) {
                                searchData(pageIndex);
                            }
                        });
                    }
                } else {
                    // 如果Nunjucks不可用，显示提示
                    $('#list').html('<div style="text-align: center; padding: 20px;">模板渲染失败，请刷新页面重试</div>');
                }
            } else {
                App.showTips(res.Message || '查询失败');
            }
            fixedTableColumn();
        }).catch(function (error) {
            App.unblockUI(pageContent);
            App.showTips('操作失败，请重试!');
        });

        return false;
    }

    // 判断浮点数value是否大于0
    jQuery.validator.addMethod("isFloatGteZero", function (value, element) {
        value = parseFloat(value);
        return this.optional(element) || value > 0;
    }, "请输入大于0的值");

    var isCurrentDate = function () {
        var tradeTime = $("#TradeTime").val() + " " + $("#TradeTime_HH").val();
        var tradeDate = new Date(tradeTime);
        var currentDate = new Date();
        if (tradeDate > currentDate) {
            $("#TradeTime").closest('.form-group').addClass('has-error');
            $("#TradeTime").closest('.form-group').find('.help-block').text("消费时间必须小于等于当前时间");
            return false;
        }

        return true;
    }

    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                ShopName: {
                    required: true
                },
                CardNoMobile: {
                    required: true
                },
                Amount: {
                    required: true,
                    isFloatGteZero: true,
                    maxlength: 9,
                    max: 99999999
                },
                Desc: {
                    maxlength: 30
                },
                //TradeTime: {
                //    required: true
                //},
                TradeTime_HH: {
                    required: true
                },
                //TradeSerialNo: {
                //    required: true
                //}
            },

            messages: {
                ShopName: {
                    required: "请输入商户名称"
                },
                CardNoMobile: {
                    required: "请输入会员卡号或手机号",
                },
                Amount: {
                    required: "请输入消费金额",
                    isFloatGteZero: "请输入大于0的值",
                    maxlength: "最多输入9个字符",
                    max: "最大输入99999999"
                },
                Desc: {
                    maxlength: "三十个汉字以内",
                },
                //TradeTime: {
                //    required: "请输入消费时间"
                //},
                TradeTime_HH: {
                    required: "请输入消费时间"
                },
                //TradeSerialNo: {
                //    required: "请输入交易流水号"
                //}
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

        //$(".form_datetime").datepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    //startDate: moment().subtract('days', 29),
        //    //endDate: moment(),
        //    //minDate: '01/01/2012',
        //    language: 'cn',
        //});
        Inputmask("hh:mm:ss").mask($("#TradeTime_HH"));
        //$(".date-picker").datepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    //todayBtn: true,
        //    //minuteStep: 1,
        //    clearBtn: true,
        //    language: 'cn'
        //});
        //$(".form_datetime").datetimepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd hh:ii:ss',
        //    pickerPosition: 'bottom-left',
        //    //todayBtn: true,
        //    minuteStep: 1,
        //    minView: 0,
        //    clearBtn: true,
        //    language: 'cn'
        //});

        $("#AmountStart").inputmask("decimal", { digits: 2, allowMinus: false });
        $("#AmountEnd").inputmask("decimal", { digits: 2, allowMinus: false });

        //商家列表
        $("#ShopID").select2({
            placeholder: "商户名/快速查询号",
            minimumInputLength: 1,
            multiple: false,
            ajax: {
                type: "POST",
                url: "/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallId: $("#MallID").val(),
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
                var texts = $('#ShopName').val().split(",");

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

                if (shop.Logo !== "" && shop.Logo !== null && shop.Logo !== undefined) {
                    markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
                } else {
                    markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                }

                if (shop.Block != null && shop.Block != "") {
                    block = shop.Block + "/";
                }
                //markup += "<td valign='top'><h5 style='margin-left:5px;'>" + '[' + block + shop.Floor + '层] ' + shop.Name + "</h5>";
                markup += "<td valign='top'><h5 style='margin-left:5px;'>"  + shop.Name + "</h5>";
                markup += "</td></tr></table>"

                return markup;
            }, // omitted for brevity, see the source of this page
            formatSelection: function (shop) {
                $("#ContShopName").val(shop.Name);
                $("#ShopID").val(shop.ID);
                $("#ShopName").val(shop.Name);
                return shop.Name;
            }, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });

        $('#btnSave').click(function () {
           
            postData();
        });

        $("#btnSearch").click(function () {
            searchData();
        });
        $('#exporExcel').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });

        $("#CardNoMobile").blur(function () {
            if ($(this).valid() == false)
            {
                return;
            }
            MpService.Bonus.checkUserBonusAdd($(this).val(), $("#MallID").val())
                .then(function (res) {
                    if (res.Code === 1 && res.Data) {
                        $("#MallCardID").val(res.Data.cardID || 0);
                    } else {
                        $("#MallCardID").closest('.form-group').addClass('has-error');
                        $("#MallCardID").closest('.form-group').find('.help-block').text(res.Message || '查询失败');
                    }
                })
                .catch(function (error) {
                    $("#MallCardID").closest('.form-group').addClass('has-error');
                    $("#MallCardID").closest('.form-group').find('.help-block').text('查询失败，请重试');
                });
        });

        $("#Amount").inputmask("decimal", { digits: 2, allowMinus: false });
    }

    var ExporExcel = {
        init: function () {
            $('#btnExportOK').click(function () {
                ExporExcel.Expor();
            });
        },
        Expor: function () {
            var params = {
                cardno: $('#CardNo').val().trim(),
                mobile: $('#Mobile').val().trim(),
                applyTimeStart: $('#ApplyTimeStart').val(),
                applyTimeEnd: $('#ApplyTimeEnd').val(),
                createTimeStart: $('#CreateTimeStart').val(),
                createTimeEnd: $('#CreateTimeEnd').val(),
                tradeSerialNo: $("#SearchTradeSerialNo").val().trim(),
                shopName: $("#SearchShopName").val().trim(),
                payType: $("#PayType").val(),
                mallId: $('#MallID').val(),
                bonusVerifyStatus: $("#BonusVerifyStatus").val(),
                consBonusOrigin: $("#ConsBonusOrigin").val(),
                amountStart: $("#AmountStart").val(),
                amountEnd: $("#AmountEnd").val(),
                cardtypeid: $('#cardTypeID').val(),
                exportCount: $(":radio[name='exportCount']:checked").val()
            };

            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);

            MpService.Consume.exportUserHistoryList(params)
                .then(function() {
                    App.unblockUI(pageContent);
                    $("#divMsg2").html("导出成功，请查看下载文件");
                    $("#divexporExcel").modal('show');
                })
                .catch(function(error) {
                    App.unblockUI(pageContent);
                    $("#divMsg2").html("导出失败，请稍后去下载中心查看");
                    $("#divexporExcel").modal('show');
                });
        }
    }
    

    return {
        init: function () {
            ExporExcel.init();
            handleEdit();
            searchData();
            window.searchData = searchData;
        }
    };

}();