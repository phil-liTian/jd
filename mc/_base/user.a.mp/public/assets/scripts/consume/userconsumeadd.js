var Edit = function () {
    var form = $('#formConsumeRule');
    var temporaryCardno = 0;

    // ── 枚举映射 ──────────────────────────────────────────────
    // ConsBonusOrigin
    var CONS_BONUS_ORIGIN = {
        1:'posbox', 2:'扫码积分', 3:'客服台积分', 4:'拍照积分', 5:'pos机',
        6:'线下CRM', 7:'口碑', 8:'平安付', 9:'点评', 10:'天猫云Mall',
        11:'微信商圈', 12:'积分商城', 13:'买单', 14:'云闪付商圈',
        15:'AI识别拍照积分', 16:'美团支付即积分', 17:'点评支付即积分',
        18:'美团支付即积分(团单)', 19:'点评支付即积分(团单)', 20:'抖音团单'
    };
    // PayType
    var PAY_TYPE = {
        1:'现金', 2:'支付宝', 3:'微信', 4:'银行卡', 5:'平安付',
        6:'点评', 7:'其他', 8:'QQ钱包', 9:'银联云支付', 10:'支票',
        11:'储值卡', 12:'优惠券', 13:'白条', 14:'云闪付支付',
        15:'数字人民币', 16:'Visa卡', 17:'万事达卡', 18:'运通卡', 20:'抖音'
    };
    // BonusVerifyStatus: Normal=0, Closed=-1, Verified=1, WaitVerify=2
    function getAuditStatusDesc(auditStatus, dataStatus) {
        // dataStatus: Normal=1, Invalid=2
        if ((auditStatus === 0 || auditStatus === 1) && dataStatus === 2) {
            return '已作废';
        }
        if (auditStatus === null || auditStatus === undefined) {
            return '正常积分';
        }
        var map = { 0: '正常积分', '-1': '已关闭', 1: '已通过', 2: '待审核' };
        return map[auditStatus] !== undefined ? map[auditStatus] : String(auditStatus);
    }
    // BonusAsyncStatus: None=0, Sucess=1, Wait=2, Processing=3, Fail=4
    function getBonusAsyncStatusDesc(val) {
        if (val === null || val === undefined) return '未设置';
        var map = { 0: '未设置', 1: '成功', 2: '待处理', 3: '处理中', 4: '失败' };
        return map[val] !== undefined ? map[val] : String(val);
    }
    // 金额格式化
    function fmtMoney(val) {
        return val != null ? Number(val).toFixed(2) : '0.00';
    }
    // 日期格式化
    function fmtDateTime(val) {
        if (!val) return '-';
        var d = new Date(val);
        if (isNaN(d.getTime())) return val;
        var pad = function(n){ return ('0'+n).slice(-2); };
        return d.getFullYear()+'-'+pad(d.getMonth()+1)+'-'+pad(d.getDate())
            +' '+pad(d.getHours())+':'+pad(d.getMinutes())+':'+pad(d.getSeconds());
    }
    // 预处理单条数据
    function processItem(item, mccList, consumeMap) {
        // 会员等级名称
        var cardTypeName = '-';
        if (mccList && mccList.length > 0) {
            for (var i = 0; i < mccList.length; i++) {
                if (mccList[i].ID == item.CardTypeID) {
                    cardTypeName = mccList[i].Title;
                    break;
                }
            }
        }
        // 订单总金额：从 ConsumeList 关联查 TotalAmount
        var totalAmount = consumeMap && consumeMap[item.TradeID] != null
            ? consumeMap[item.TradeID] : null;

        // canReturn: (AuditStatus == null || 0 || 1) && DataStatus != 2
        var auditStatus = item.AuditStatus;
        var dataStatus  = item.DataStatus;
        var canReturn = (auditStatus === null || auditStatus === undefined
                         || auditStatus === 0 || auditStatus === 1)
                        && dataStatus !== 2;

        return {
            ID:                   item.ID || item.Id,
            TradeSerialNo:        item.TradeSerialNo || '-',
            CardNo:               item.CardNo || '-',
            Mobile:               item.Mobile || '-',
            CardTypeName:         cardTypeName,
            CreateTime:           fmtDateTime(item.CreateTime),
            CommercialTypeName:   item.CommercialTypeName || '-',
            ShopName:             item.ShopName || '-',
            DeviceID:             item.DeviceID || '-',
            TradeTime:            fmtDateTime(item.TradeTime),
            ConsBonusOriginDesc:  CONS_BONUS_ORIGIN[item.ConsBonusOrigin] || '-',
            AmountFmt:            fmtMoney(item.Amount),
            TotalAmountFmt:       totalAmount != null ? fmtMoney(totalAmount) : '0.00',
            PayTypeDesc:          PAY_TYPE[item.PayType] || '-',
            Bonus:                item.Bonus != null ? item.Bonus : 0,
            RealAmountFmt:        fmtMoney(item.RealAmount),
            RealBonus:            item.RealBonus != null ? item.RealBonus : 0,
            Desc:                 item.Desc || '-',
            AuditStatusDesc:      getAuditStatusDesc(auditStatus, dataStatus),
            BonusAsyncStatusDesc: getBonusAsyncStatusDesc(item.BonusAsyncStatus),
            Updator:              item.Updator || '-',
            MallID:               item.MallID || '',
            canReturn:            canReturn
        };
    }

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
            cardNo: $('#CardNo').val().trim(),
            mobile: $('#Mobile').val().trim(),
            applytimestart: $('#ApplyTimeStart').val(),
            applytimeend: $('#ApplyTimeEnd').val(),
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
                var rawList = res.Data.ConsBonusHistoryList || [];
                var mccList = res.Data.MemberCardConfigList || [];
                var consumeList = res.Data.ConsumeList || [];

                // 构建 TradeId → TotalAmount 快查 map
                var consumeMap = {};
                for (var ci = 0; ci < consumeList.length; ci++) {
                    var c = consumeList[ci];
                    consumeMap[c.TradeId] = c.TotalAmount;
                }

                var isThirdCRM = res.Data.IsThirdCRMType || false;
                var isOpenThirdCRMReturn = res.Data.IsOpenThirdCRMReturn || false;
                var showOperation = checkPermission(['ReturnCommodityBonus'])
                    && (!isThirdCRM || (isThirdCRM && isOpenThirdCRMReturn));
                var returnUrl = '/Bonus/ReturnCommodityBonus';
                var groupID = window.groupID || Tools.GetParam('groupID') || '';

                var items = rawList.map(function(item) {
                    return processItem(item, mccList, consumeMap);
                });

                if (typeof nunjucks !== 'undefined') {
                    var template = $('#user-history-list-template').html();
                    var html = nunjucks.renderString(template, {
                        items: items,
                        showOperation: showOperation,
                        returnUrl: returnUrl,
                        groupID: groupID
                    });
                    $('#list').html(html);

                    if (res.Data.TotalCount > res.Data.PageSize) {
                        if ($('#pager').length === 0) {
                            $('#list').append('<div class="paging_bootstrap"><div id="pager" class="pager"></div></div>');
                        }
                        $('#pager').mcPager({
                            pageIndex: res.Data.CurrentPage || 1,
                            pageSize: res.Data.PageSize,
                            total: res.Data.TotalCount,
                            className: 'pagination',
                            ajaxProviderFormat: 'Edit.searchData({0})'
                        });
                    }
                } else {
                    $('#list').html('<div style="text-align: center; padding: 20px;">模板渲染失败，请刷新页面重试</div>');
                }
            } else {
                App.showTips(res.Message || '查询失败');
            }
            setTimeout(() => {
                fixedTableColumn();
            }, 500);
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
                url: mpGlobalUtils.createRequestPath("/Service/GetShopList"),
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
                    markup += "<td valign='top'><img src='/a/user/assets/img/avatar.png'/></td>";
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
            $.ajax({        
                type: "POST",
                data:params,
                url: "/api/user/consume/userHistoryListExpor",
                async: false,
                success: function (res) {
                    if (res.success ) {
                        App.unblockUI(pageContent);
                        $("#divMsg2").html(res.Message || "导出成功，请查看下载文件");
                        $("#divexporExcel").modal('show');
                    }
                },
                error: function (res) {
                     App.unblockUI(pageContent);
                     $("#divMsg2").html("导出失败，请稍后去下载中心查看");
                     $("#divexporExcel").modal('show'); 
                }
            });


            // MpService.Consume.exportUserHistoryList(params)
            //     .then(function() {
            //         App.unblockUI(pageContent);
            //         $("#divMsg2").html("导出成功，请查看下载文件");
            //         $("#divexporExcel").modal('show');
            //     })
            //     .catch(function(error) {
            //         App.unblockUI(pageContent);
            //         $("#divMsg2").html("导出失败，请稍后去下载中心查看");
            //         $("#divexporExcel").modal('show');
            //     });
        }
    }
    

    return {
        init: function () {
            ExporExcel.init();
            handleEdit();
            searchData();
            window.searchData = searchData;
        },
        searchData:searchData
    };

}();