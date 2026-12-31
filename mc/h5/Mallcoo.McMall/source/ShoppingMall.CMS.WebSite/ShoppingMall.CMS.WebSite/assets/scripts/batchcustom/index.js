var vm = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            mallId: 0,
            bcOrderNo: "",
            productName: "",
            OrderStatus: 0,
            userName: "",
            mobile: "",
            payType: 0,
            pageIndex: 1,
            pageSize: 10,
            BCReturnStatus: 0
        },
        table: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        configData: {
            minAmount: "",
            mallId: 0,
        },
        importForm: {
            MallID: 0,
            OrderNo: "",
            IsReset: false
        },
        invoiceData: {

        },
        handling: false,
        authEidt: false,
        authInvoice: false,
        authCustomOrder: false,
        authOrderConfirm: false,
        authOrderCancel: false,
        authReturnExamine: false,
        remarkReturn: {
            mallID: 0,
            orderNo: "",
            returnNote: "",
            returnReason: ""
        },
        isImport:false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.configData.mallId = mallId;
        this.importForm.MallID = mallId;
        this.authEidt = isEidt;
        this.authInvoice = isInvoice;
        this.authCustomOrder = isCustomOrder;
        this.authOrderConfirm = isOrderConfirm;
        this.authOrderCancel = isOrderCancel;
        this.authReturnExamine = isReturnExamine;
        this.getList(1);
    },
    methods: {
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.table.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.table.pageSize;
            $.ajax({
                type: "POST",
                data: this.formData,
                url: "/BatchCustomOrder/GetPageList?mallID=" + this.formData.mallId,
                success: function (res) {
                    if (res.Code == 1) {
                        that.table.list = res.Data;
                        that.table.total = res.Count;
                    } else {
                        App.showTips("获取失败：" + res.Message, 1000);
                    }
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                }
            });
            //$.post("/BatchCustomOrder/GetPageList?mallID=" + this.formData.mallId, this.formData, function (res) {

            //})
        },
        showConfig_modal() {
            $("#config_modal").modal("show");
            var that = this;
            $("#config_modal").on("shown.bs.modal", function (event) {
                that.getConfig();

            });
        },
        initUpload(id, t, w, h, mb, tip, index, fuc) {
            GoodPhoto.init($("#" + id), id, {
                whType: t,
                width: w,
                height: h,
                mb: mb,
                sugWidth: 0,
                sugHeight: 0,
                fileType: "png,jpeg,jpg"
            }, function (resJSON) {
                fuc({
                    i: index,
                    path: "mc/" + resJSON.filePath
                })
            }, function () {
                fuc({
                    i: index,
                    path: ""
                })
            }, null, tip);
        },
        setPhoto(id, path, w, h) {
            GoodPhoto.setPhotoValue($("#" + id), "");
            GoodPhoto.setPhotoValue($("#" + id), { Photo: path, PhotoWidth: w, PhotoHeight: h });
        },
        getImg(val) {
            return GoodPhoto.getPhotoSrcByVal(val, 80, 80);
        },
        getConfig() {
            var that = this;
            $.post("/BatchCustomOrder/GetConfig?mallID=" + this.formData.mallId, null, function (res) {
                if (res.Code == 1) {
                    that.configData.minAmount = res.Data.MinAmount == 0 ? "" : res.Data.MinAmount;
                    that.configData.weCom = res.Data.WeCom;

                    var w = 360;
                    var h = 360;
                    that.initUpload("we_com", -1, w, h, 2, "请上传" + w + "px*" + h + "px,2M以内的图片", 0, function (obj) {
                        that.configData.weCom = obj.path;
                    });
                    if (that.configData.weCom) {
                        that.setPhoto("we_com", that.configData.weCom, w, h);
                    }

                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
            })
        },
        saveConfig() {
            var that = this;
            $.post("/BatchCustomOrder/SaveConfig", this.configData, function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功");
                    $("#config_modal").modal("hide");
                } else {
                    App.showTips("保存失败：" + res.Message, 1000);
                }
            })
        },
        show_import(item) {
            $("#filed").wrap('<form></form>');
            $("#filed").parent()[0].reset();
            $("#filed").unwrap();
            $("#importForm").modal("show");
            this.importForm.OrderNo = item.OrderNo;
        },
        importExcel() {
            if (this.isImport) {
                App.showTips("正在导入中，请稍后", 5000);
                return;
            }
            this.isImport = true;
            var formData = new FormData();
            formData.append("cusFile", $("#filed")[0].files[0]);
            for (let key in this.importForm) {
                formData.set(key, this.importForm[key]);
            }
            var that = this;
            $.ajax({
                url: '/BCOrderImport/ImportExcel',
                type: 'POST',
                data: formData,
                cache: false, //告诉浏览器不缓存
                contentType: false, //因为data值是FormData对象，不需要对数据做处理。
                processData: false,
                success: function (res) {
                    that.isImport = false;
                    if (res.Code == 1) {
                        App.showTips("批量发货操作成功，稍后可刷新页面查看发货结果")
                        $('#importForm').modal('hide');
                        getList(1);
                        setTimeout(function () {
                            window.open('/BCOrderImport/Index?mallId=' + that.formData.mallId + '&orderNo=' + that.importForm.OrderNo);
                        }, 2000)
                    } else {
                        App.showTips(res.Message);
                    }
                    $("#filed").val("");
                }
            });
        },

        confirmRemit(mallId, orderTradeId) {
            var that = this;
            var isSubmit = false;
            App.showConfirm({
                msg: "确定已收到用户打款？由于线下转账涉及资金金额较大，建议仔细与用户核对打款账户和转账金额后再确认。", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    if (isSubmit) {
                        App.showTips("正在提交中，请勿重复点击");
                        return;
                    }
                    isSubmit = true;
                    App.blockUI(pageContent, false);
                    $.ajax({
                        type: "POST",
                        data: {
                            mallId,
                            orderTradeId
                        },
                        url: "/BatchCustomOrder/ConfirmRemit",
                        success: function (res) {
                            if (res.Code == 1) {
                                App.showTips("确认收款成功",);
                            } else {
                                App.showTips("确认收款失败：" + res.Message, 1000);
                            }
                            isSubmit = false;
                            that.getList(that.formData.pageIndex);
                            App.unblockUI(pageContent);
                        },
                        error: function (res) {
                            isSubmit = false;
                            App.unblockUI(pageContent);
                        }
                    });
                }, cancelBtnShow: true
            })

        },

        formateTime(val) {
            return formatSpecTime(val)
        },
        getInvoice(orderTradeId) {
            var data = {
                orderTradeId,
                mallId: this.formData.mallId
            };
            var that = this;
            $.ajax({
                type: "POST",
                data: data,
                url: "/BatchCustomOrder/GetInvoice",
                success: function (res) {
                    if (res.Code == 1) {
                        $("#div_showInvoice").modal("show");
                        that.invoiceData = res.Data;
                    } else {
                        App.showTips("获取失败：" + res.Message, 1000);
                    }
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                }
            });
        },
        exportExcel() {
            if (this.handling) {
                App.showTips("操作处理中，请稍等！");
                return false;
            }
            var that = this;
            var pageContent = $('#divList');
            this.handling = true;
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                timeout: 2000,
                data: this.formData,
                url: "/BatchCustomOrder/Export",
                success: function (res) {

                },
                error: function (res) {
                    App.showTips("操作失败");
                },
                complete: function (xhr, ts) {
                    that.handling = false;
                    App.unblockUI(pageContent);
                    App.showTips("任务已创建，请稍后前往" + downLoadHtml + "进行下载", 5000);
                }
            });

        },
        getSubTotalPrice(list) {
            var total = 0;
            for (var i = 0; i < list.length; i++) {
                total += list[i].SubTotalPrice2 * 1000
            }
            return total / 1000;
        },
        remarkReturnModal(mallId, orderNo) {
            this.remarkReturn.mallID = mallId;
            this.remarkReturn.orderNo = orderNo;
            this.remarkReturn.returnNote = "";
            this.remarkReturn.returnReason = "";
            $("#remarkReturn_modal").modal("show");
        },
        comfirm_return() {
            var that = this;
            App.showConfirm({
                msg: "确认标记退款么？", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    App.blockUI(pageContent, false);
                    $.ajax({
                        type: "POST",
                        data: that.remarkReturn,
                        url: "/BatchCustomOrder/RemarkReturn",
                        success: function (res) {
                            if (res.Code == 1) {
                                App.showTips("标记退款成功",);
                            } else {
                                App.showTips("标记退款失败：" + res.Message, 1000);
                            }
                            that.getList(that.formData.pageIndex);
                            App.unblockUI(pageContent);
                            $("#remarkReturn_modal").modal("hide");
                        },
                        error: function (res) {
                            App.unblockUI(pageContent);
                        }
                    });
                }, cancelBtnShow: true
            })

        },
        orderCancel(mallId,orderTradeId) {
            var that = this;
            App.showConfirm({
                msg: "确认订单取消？", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    App.blockUI(pageContent, false);
                    $.ajax({
                        type: "POST",
                        data: {
                            mallId,
                            orderTradeId
                        },
                        url: "/BatchCustomOrder/OrderCancel",
                        success: function (res) {
                            if (res.Code == 1) {
                                App.showTips("取消成功",);
                            } else {
                                App.showTips("取消退款失败：" + res.Message, 1000);
                            }
                            that.getList(that.formData.pageIndex);
                            App.unblockUI(pageContent);
                        },
                        error: function (res) {
                            App.unblockUI(pageContent);
                        }
                    });
                }, cancelBtnShow: true
            })
        }
    }
})