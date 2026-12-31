var vm = new Vue({
    el: '#app',
    data: {
        form: {

            mallId: 0,
            name: "",
            batchNum: "",
            isOnline: "",
            pageIndex: 1,
            pageSize: 10,
        },
        handling: false,
        tableData: {
            pageIndex: 1,
            pageSize: 10,
            list: [],
            total: 0
        }
    },
    mounted() {
        this.form.mallId = mallId;

        this.getList(1);
    },
    methods: {
        getList(index) {
            var that = this;
            this.form.pageIndex = index;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.tableData.pageIndex = index;

            $.post("/QRCode/GetList?mallID=" + this.form.mallId, this.form, function (res) {
                if (res.Code == 1) {
                    that.tableData.list = res.Data;
                    that.tableData.total = res.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
                App.unblockUI(pageContent);
            })
        },
        formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
            let dt = new Date(parseInt(time.replace(/.*Date\([^\d]*(\d+)[^\d]*\).*/, '$1')))
            if (dt == null) {
                return null
            }
            return this.formateDate(dt, format);
        },
        formateDate(dt, format = "yyyy-MM-dd HH:mm:ss") {
            let yyyy = dt.getFullYear()
            let MM = (dt.getMonth() + 1).toString().padStart(2, '0')
            let dd = dt.getDate().toString().padStart(2, '0')
            let HH = dt.getHours().toString().padStart(2, '0')
            let mm = dt.getMinutes().toString().padStart(2, '0')
            let ss = dt.getSeconds().toString().padStart(2, '0')
            let timeStr = format.replace("yyyy", yyyy).replace("MM", MM).replace("dd", dd)
                .replace("HH", HH).replace("mm", mm).replace("ss", ss)
            return timeStr
        },
        online(id) {
            var that = this;
            App.showConfirm({
                msg: "是否确认上线", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    App.blockUI(pageContent, false);
                    $.post("/QRCode/Online?mallID=" + that.form.mallId, { actId: id }, function (res) {
                        if (res.Code == 1) {
                            App.showTips("上线成功", 500);
                            that.getList(1);
                        } else {
                            App.showTips("上线失败：" + res.Message, 1000);
                        }
                        App.unblockUI(pageContent);
                    })
                }, cancelBtnShow: true
            })
        },
        offline(id) {
            var that = this;
            App.showConfirm({
                msg: "是否确认下线", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    App.blockUI(pageContent, false);
                    $.post("/QRCode/Offline?mallID=" + that.form.mallId, { actId: id }, function (res) {
                        if (res.Code == 1) {
                            App.showTips("下线成功", 500);
                            that.getList(1);
                        } else {
                            App.showTips("下线失败：" + res.Message, 1000);
                        }
                        App.unblockUI(pageContent);
                    })
                }, cancelBtnShow: true
            })
        },

    }
})