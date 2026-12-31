var vm = new Vue({
    el: '#app',
    data: {
        formData: {
            mallId: 0,
            agentMobile: "",
            productId: "",
            skuId: "",
            quantity: 1,
            receiver: "",
            receiverPhone: "",
            receiveAddress: "",
            actType: 0,
            labelId: "",
            labelImg: "",
            labelBackId: "",
            labelBackImg: "",
            wtFont: "正楷体",
            wcFont: "思源黑体",
            wcFontSize: "22",
            wcTextAlign: "flex-start",
            wcVerticalAlign: "top",
            titleImg: "",
            contentImg: "",
            actId: 0,
            year: "",
            title: "",
            content: "",
        },
        selectProduct: [],
        selectSku: [],
        labelList: [],
        labelBackList: [],
        titleFont: [],
        subtitleFont: [],
        subtitleFontSize: [],
        isProcessing: false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.getActProductList();
        this.getLabelConfigs();
        this.getLabelBackConfigs();
        this.titleFont = _titleFont;
        this.subtitleFont = _subtitleFont;
        this.subtitleFontSize = _subtitleFontSize;
    },
    watch: {
        "formData.title": {
            handler(newval, oldval) {
                this.formData.titleImg = "";
            },
            deep: true,
            immedicate: true
        },
        "formData.wtFont": {
            handler(newval, oldval) {
                this.formData.titleImg = "";
            },
            deep: true,
            immedicate: true
        },
        "formData.content": {
            handler(newval, oldval) {
                this.formData.contentImg = "";
            },
            deep: true,
            immedicate: true
        },
        "formData.wcFont": {
            handler(newval, oldval) {
                this.formData.contentImg = "";
            },
            deep: true,
            immedicate: true
        },
        "formData.wcTextAlign": {
            handler(newval, oldval) {
                this.formData.contentImg = "";
            },
            deep: true,
            immedicate: true
        },
        "formData.wcVerticalAlign": {
            handler(newval, oldval) {
                this.formData.contentImg = "";
            },
            deep: true,
            immedicate: true
        },
        "formData.wcFontSize": {
            handler(newval, oldval) {
                this.formData.contentImg = "";
            },
            deep: true,
            immedicate: true
        },
        "formData.labelId": {
            handler(newval, oldval) {
                for (var i = 0; i < this.labelList.length; i++) {
                    if (this.labelList[i].ID == newval) {
                        this.formData.labelImg = this.labelList[i].ImgUrl;
                        break;
                    }
                }
            },
            deep: true,
            immedicate: true
        },
        "formData.labelBackId": {
            handler(newval, oldval) {
                for (var i = 0; i < this.labelBackList.length; i++) {
                    if (this.labelBackList[i].ID == newval) {
                        this.formData.labelBackImg = this.labelBackList[i].ImgUrl;
                        break;
                    }
                }
            },
            deep: true,
            immedicate: true
        },
    },
    methods: {
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/CustomActivity/GetPageList?mallID=" + this.formData.mallId, this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data.Data;
                    that.productTable.total = res.Data.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
                App.unblockUI(pageContent);
            })
        },
        getActProductList() {
            var that = this;
            $.post("/BatchCustomOrder/GetActList?mallID=" + this.formData.mallId, null, function (res) {
                if (res.Code == 1) {
                    that.selectProduct = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
            })
        },
        changeProduct() {
            if (!this.formData.productId) {
                this.selectSku = [];
                this.formData.actType = 0;
                return;
            }
            this.getProductSku(this.formData.productId);
            for (var i = 0; i < this.selectProduct.length; i++) {
                if (this.selectProduct[i].ProductID == this.formData.productId) {
                    this.formData.actType = this.selectProduct[i].ActType;
                    this.formData.actId = this.selectProduct[i].ActID;
                    break;
                }
            }
        },
        getProductSku(productId) {
            var that = this;
            $.post("/CustomActivity/GetProductSku?mallID=" + this.formData.mallId + "&productId=" + productId, {}, function (res) {
                if (res.Code == 1) {
                    that.selectSku = res.Data.SkuList;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
            })
        },
        getLabelConfigs() {
            var that = this;
            $.post("/CustomActivity/GetLabelConfigs?mallID=" + this.formData.mallId, {}, function (res) {
                if (res.Code == 1) {
                    that.labelList = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
            })
        },
        getLabelBackConfigs() {
            var that = this;
            $.post("/CustomActivity/GetLabelBackConfigs?mallID=" + this.formData.mallId, {}, function (res) {
                if (res.Code == 1) {
                    that.labelBackList = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
            })
        },
        getImg(val, w) {
            return GoodPhoto.getPhotoSrcByVal(val, w, w);
        },
        changeSku() {
            if (!this.formData.skuId || this.formData.actType != 1) {
                return;
            }
            var that = this;
            $.post("/BatchCustomOrder/WineBodyDesc", {
                ActID: this.formData.actId,
                ProductID: this.formData.productId,
                SkuID: this.formData.skuId
            }, function (res) {
                if (res.Code == 1) {
                    that.formData.year = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
            })
        },
        createImeg(type) {
            var that = this;
            if (type == 1) {
                if (!this.formData.title) { return; }
                getImage(CBase_Url, 2, this.formData.title, this.formData.year, this.formData.wtFont, "", "", "", function (res) {
                    that.formData.titleImg = res;
                })
            } else if (type == 2) {
                if (!this.formData.content) { return; }
                getImage(CBase_Url, 3, this.formData.content, "", this.formData.wcFont, _fontSizeObj["S_" + this.formData.wcFontSize], this.formData.wcTextAlign, this.formData.wcVerticalAlign, function (res) {
                    that.formData.contentImg = res;
                })
            }

        },
        reset() {
            this.formData.agentMobile = "";
            this.formData.productId = "";
            this.formData.skuId = "";
            this.formData.quantity = 1;
            this.formData.receiver = "";
            this.formData.receiverPhone = "";
            this.formData.receiveAddress = "";
            this.formData.actType = 0;
            this.formData.labelId = "";
            this.formData.labelImg = "";
            this.formData.labelBackId = "";
            this.formData.labelBackImg = "";
            this.formData.wtFont = "正楷体";
            this.formData.wcFont = "思源黑体";
            this.formData.wcFontSize = "22";
            this.formData.wcTextAlign = "flex-start";
            this.formData.wcVerticalAlign = "top";
            this.formData.titleImg = "";
            this.formData.contentImg = "";
            this.formData.actId = 0;
            this.formData.year = "";
            this.formData.title = "";
            this.formData.content = "";
            this.selectSku = [];
        },
        save() {
            var that = this;
            if (this.isProcessing) {
                App.showTips("正在处理中，请稍后...")
                return;
            }
            App.showConfirm({
                msg: "是否确认代下单？", yesBtnShow: true, yesBtnCallback: function () {
                    that.isProcessing = true;
                    $.post("/BatchCustomOrder/AgentOrderSubmit", that.formData, function (res) {
                        if (res.Code == 1) {
                            App.showTips("提交成功", 10000);
                            that.reset();

                        } else {
                            App.showTips("提交失败：" + res.Message, 10000);
                        }
                        that.isProcessing = false;
                    })
                }, cancelBtnShow: true
            })

        }

    }
})