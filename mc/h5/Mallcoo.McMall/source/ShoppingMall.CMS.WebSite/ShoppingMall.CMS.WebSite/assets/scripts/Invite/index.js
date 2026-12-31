var vm = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            mallId: 0,
            inviterMoblie: "",
            inviterID:"",
            inviteeMoblie:"",
            inviteeID:"",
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
            mallId: "",
            title: "",
            content: "",
            photo:"",
        },
        detail: {
            info: {},
            list:[],
        },
        handling: false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.getList(1);
    },
    methods: {
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/InviteRecord/GetList?mallID=" + this.formData.mallId, this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data.Data;
                    that.productTable.total = res.Data.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
                App.unblockUI(pageContent);
            })
        },
      
        saveCofigModal() {
            this.getShareConfig();
            $("#shardConfig_modal").modal("show");
            var that = this;
            that.$nextTick(() => {
                GoodPhoto.init($("#form_label"), "form_label", {
                    whType: 1,
                    width: 670,
                    height: 670,
                    mb: 2,
                    sugWidth: 0,
                    sugHeight: 0,
                    fileType: "png,jpeg,jpg"
                }, function (resJSON) {
                    if (resJSON.filePath.indexOf('/') != 0) {
                        that.form.photo = "/";
                    }
                    that.form.photo += resJSON.filePath;
                }, function () {
                   
                }, null, "请上传670px*670px,2M以内的图片");
            });
           
        },
        saveForm() {
            $.post("/InviteRecord/SaveShareConfig?mallID=" + this.form.mallId, this.form, function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功", 1000);
                    $("#shardConfig_modal").modal("hide");
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
            })
        },
        getShareConfig() {
            var that = this;
            $.post("/InviteRecord/GetShareConfig?mallID=" + mallId, null, function (res) {
                if (res.Code == 1) {
                    that.form.title = res.Data.Title;
                    that.form.content = res.Data.Content;
                    that.form.mallId = mallId;
                    that.form.photo = res.Data.Photo;
                    GoodPhoto.setPhotoValue($("#form_label"), { Photo: res.Data.Photo, PhotoWidth: 670, PhotoHeight: 670 });
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
            })
        },
        getDatail(item) {
            this.detail.info = item;
            $("#shardDetail_modal").modal("show");
            var that = this;
            $.post("/InviteRecord/GetDetail?mallID=" + mallId, { MallID:mallId,ID:item.ID }, function (res) {
                if (res.Code == 1) {
                    that.detail.list = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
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
        exportExcel() {
            if (this.handling) {
                App.showTips("操作处理中，请稍等！");
                return false;
            }
            var pageContent = $('#divList');
            this.handling = true;
            var that = this;
            $.ajax({
                type: "POST",
                timeout: 2000,
                data: this.formData,
                url: "/InviteRecord/Export",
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

        }


    }
})