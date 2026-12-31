var vm = new Vue({
    el: '#app',
    components: {
        pager: pageUtil,
    },
    data: {
        formData: {
            mallId: 0,
            shopId: 0,
            pageIndex: 1,
            pageSize: 10,
        },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        form: {
            id: 0,
            mallId: 0,
            shopId: 0,
            deliveryID: "",
            deliveryName: "",
            bizID: "",
            bizPwd: "",
        },
        expressComList: [],
        handling: false,
        printerList: [],
        printerForm: {
            name: "",
            mobile: "",
            mallId: 0,
            shopId: 0,
        }
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.shopId = shopId;
        this.printerForm.mallId = mallId;
        this.printerForm.shopId = shopId;
        this.form.mallId = mallId;
        this.form.shopId = shopId;
        this.getList(1);
        this.getExpressCompany();
    },
    methods: {
        //获取分页列表
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            var url = "/WxMiniExpressConfig/GetList";
            if (this.formData.shopId > 0) {
                url = "/WxMiniExpressConfig/GetListForShop";
            }
            $.post(url, this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data;
                    that.productTable.total = res.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
                App.unblockUI(pageContent);
            })
        },
        addConfig() {
            this.form.id = 0;
            this.form.deliveryID = "";
            this.form.deliveryName = "";
            this.form.bizID = "";
            $("#showConfig_Modal").modal("show");
        },
        editConfig(item) {
            this.form.id = item.ID;
            this.form.deliveryID = item.DeliveryID;
            this.form.deliveryName = item.DeliveryName;
            this.form.bizID = item.BizID;
            $("#showConfig_Modal").modal("show");
        },

        getExpressCompany() {
            var that = this;

            $.post("/WxMiniExpressConfig/GetExpressCompany?mallid=" + this.formData.mallId + "&shopId=" + this.form.shopId, this.form, function (res) {
                if (res.Code == 1) {
                    that.expressComList = res.Data;
                } else {
                    App.showTips(res.Message, 5000);
                }
            })
        },
        bindAccount() {
            var that = this;
            for (var i = 0; i < this.expressComList.length; i++) {
                if (this.expressComList[i].DeliveryId == this.form.deliveryID) {
                    this.form.deliveryName = this.expressComList[i].DeliveryName;
                    break;
                }
            }
            var url = "/WxMiniExpressConfig/SaveConfig";
            if (this.formData.shopId > 0) {
                url = "/WxMiniExpressConfig/SaveConfigForShop";
            }
            $.post(url, this.form, function (res) {
                if (res.Code == 1) {
                    App.showTips("操作成功", 2000);
                    that.getList(1);
                    $("#showConfig_Modal").modal("hide");
                } else {
                    App.showTips("操作失败：" + res.Message, 3000);
                }
            })
        },
        updStatus(item, status) {
            var that = this;
            var url = "/WxMiniExpressConfig/UpdConfigStatus";
            if (this.formData.shopId > 0) {
                url = "/WxMiniExpressConfig/UpdConfigStatusForShop";
            }
            $.post(url, {
                mallId: this.form.mallId,
                shopId: this.form.shopId,
                configID: item.ID,
                status: status,
            }, function (res) {
                if (res.Code == 1) {
                    App.showTips("操作成功", 2000);
                    that.getList(1);
                } else {
                    App.showTips("操作失败：" + res.Message, 3000);
                }
            })
        },
        delConfig(item) {
            var that = this;
            App.showConfirm({
                msg: "是否确认删除？", yesBtnShow: true, yesBtnCallback: function () {
                    that.updStatus(item, -1);
                }, cancelBtnShow: true
            })
        },
        formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
            return formatSpecTime(time, format);
        },
        printerConfig() {
            var that = this;
            $.post("/WxMiniExpressConfig/GetPrinterList?mallId=" + this.form.mallId + "&shopId=" + this.form.shopId, {}, function (res) {
                if (res.Code == 1) {
                    that.printerList = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
                $("#shopPrinter_Modal").modal("show");
            })
        },

        bindPrinter() {
            var that = this;
            $.post("/WxMiniExpressConfig/BindPrinter", this.printerForm, function (res) {
                if (res.Code == 1) {
                    App.showTips("绑定成功", 3000);
                    that.printerList.push({
                        MallID: that.printerForm.mallId,
                        ShopID: that.printerForm.shopId,
                        Name: that.printerForm.name,
                        Mobile: that.printerForm.mobile,
                    })
                    that.printerForm.name = "";
                    that.printerForm.mobile = "";
                } else {
                    App.showTips(res.Message, 3000);
                }

            })
        },
        unBindPrinter(obj, index) {
            var that = this;
            App.showConfirm({
                msg: "是否确认删除？", yesBtnShow: true, yesBtnCallback: function () {
                    $.post("/WxMiniExpressConfig/UnBindPrinter", obj, function (res) {
                        if (res.Code == 1) {
                            App.showTips("解绑成功", 3000);
                            that.printerList.splice(index, 1);
                        } else {
                            App.showTips(res.Message, 3000);
                        }

                    })
                }, cancelBtnShow: true
            })

        }
    }
})