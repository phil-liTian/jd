var app = new Vue({
    el: "#app",
    data: {
        formData: {
            mallID: 0,
            validTime: 48,
            accountName: "",
            accountNbr: "",
            bank: "",
            bankAddr:"",
            copyWriter:"",
        },
        saving:false,
    },
    mounted() {
        this.formData.mallID = mallID;
        this.initRichText();
        this.getConfig();
    },
    methods: {
        getConfig() {
            var that = this;
            $.ajax({
                type: "post",
                url: "/CustomOrder/GetPayConfig?mallID=" + mallID,
                traditional: true,
                success: function (res) {
                    if (res.Code == 1 && res.Data != null) {
                        that.formData.accountName = res.Data.AccountName;
                        that.formData.accountNbr = res.Data.AccountNbr;
                        that.formData.bank = res.Data.Bank;
                        that.formData.bankAddr = res.Data.BankAddr;
                        that.formData.validTime = res.Data.ValidTime;
                        that.formData.copyWriter = res.Data.CopyWriter;
                        $("#Desc").val(res.Data.CopyWriter);
                    }
                },
                error: function () {

                }
            })
        },
        initRichText() {
            $('#Desc').xheditor({
                tools: 'skin1',
                loadCSS: "https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/xheditorResetSet.css",
                upImgUrl: "!https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            });
        },
        save() {
            if (this.saving) {
                return;
            }
            this.formData.copyWriter = window.filterXSSVal($("#Desc").val());
            this.saving = true;
            var that = this;
            $.ajax({
                type: "post",
                url: "/CustomOrder/SavePayConfig",
                data: this.formData,
                traditional: true,
                success: function (res) {
                    if (res.Code) {
                        App.showTips("保存成功！");

                    } else {
                        App.showTips(res.Message);
                    }
                    that.saving = false;
                },
                error: function () {

                }
            })
        }
    }


})