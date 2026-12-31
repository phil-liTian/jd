var app = new Vue({
    el: '#app',
    components: {
        pager: {
            data() {
                return {
                    pageIndex: 1,
                    pageSize: 10,
                    pageCount: 0,
                    total: 0,
                    lastIndex: 0,
                    firstIndex: 0,
                }
            },
            template: "#pager",
            props: ['pindex', 'psize', 'ptotal'],
            created() {
                this.calculate();
            },
            watch: {
                "ptotal": {
                    deep: true, //深度监听设置为 true
                    handler: function (newV, oldV) {
                        this.calculate();
                    }
                },
                'pindex': function (oldVal, newVal) {
                    if (oldVal != newVal) {
                        this.calculate();
                    }
                }


            },
            methods: {
                getPageList(index) {
                    this.pageIndex = index;
                    this.pageCount = 1;
                    this.$parent.getList(index)
                },
                calculate() {
                    this.pageIndex = this.pindex;
                    this.pageSize = this.psize;
                    this.total = this.ptotal;
                    this.pageCount = parseInt(this.ptotal / this.pageSize);
                    if (this.pageCount ==0) {
                        this.pageCount = 1;
                    }
                    if (this.pageCount * this.pageSize < this.ptotal) this.pageCount++;
                    if (this.pageIndex < 1) { this.pageIndex = 1; }
                    else if (this.pageIndex > this.pageCount) { this.pageIndex = this.pageCount; }
                    this.firstIndex = this.pageIndex - 5;
                    this.lastIndex = this.pageIndex + 5;
                    if (this.firstIndex < 1) { this.firstIndex = 1; }
                    if (this.pageIndex < 7) { this.lastIndex = 10; }
                    if (this.lastIndex > this.pageCount) { this.lastIndex = this.pageCount; }
                }
            }
        }
    },
    data: {
        searchForm: {
            name: "",
            beginTime: "",
            endTime: "",
            isOnLine: "",
            pageIndex: 1,
            pageSize: 10
        },
        tableData: {
            total: 0,
            data: [],
        },
        mallId: "",
        isExport:false
    },
    mounted() {
        $('#StartDate').datetimepicker({
            language: 'zh-CN',
            format: "yyyy-mm-dd 00:00:00",
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
        $('#EndDate').datetimepicker({
            language: 'zh-CN',
            format: "yyyy-mm-dd 23:59:59",
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
    },
    created() {
        this.mallId = $("#MallID").val();
        this.getList(1);
    },
    methods: {
        clearDate(id) {
            $("#" + id).val("");
        },
        getList: function (index) {
            var that = this;
            //var pageContent = $('#divList');
            //App.blockUI(pageContent, false);
            this.searchForm.beginTime = $("#StartDate").val();
            this.searchForm.endTime = $("#EndDate").val();
            this.searchForm.pageIndex = index;
            $.ajax({
                type: "POST",
                data: this.searchForm,
                url: "/MemberActivity/GetList?mallId=" + that.mallId,
                success: function (res) {
                    //App.unblockUI(pageContent);
                    that.tableData.data = res.Data;
                    that.tableData.total = res.Count;
                },
                error: function (res) {

                }
            });
        },
        formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
            let data = new Date(parseInt(time.replace(/.*Date\([^\d]*(\d+)[^\d]*\).*/, '$1')))
            if (data == null) {
                return null
            }
            let dt = new Date(data)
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
        formatTime1(time, format = "yyyy-MM-dd HH:mm:ss") {
            let data = new Date(time)
            if (data == null) {
                return null
            }
            let dt = new Date(data)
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
        online(id, isOnline) {
            var str = "是否确认上线？"
            if (!isOnline) {
                str = "是否确认下线？"
            }
            if (!confirm(str)) {
                return;
            }
            var that = this;
            $.ajax({
                type: "POST",
                data: { ActivityId: id, isOnline: isOnline },
                url: "/MemberActivity/Online?mallId=" + that.mallId,
                success: function (res) {
                    if (res.Code != 1) {
                        App.showTips("操作失败：" + res.Message);
                        return;
                    }
                    App.showTips("操作成功");
                    that.getList(that.searchForm.pageIndex);
                },
                error: function (res) {

                }
            });
        },
        del(id) {
            if (!confirm("是否确认删除？")) {
                return;
            }
            var that = this;
            $.ajax({
                type: "POST",
                data: { ActivityId: id },
                url: "/MemberActivity/Delete?mallId=" + that.mallId,
                success: function (res) {
                    if (res.Code != 1) {
                        App.showTips("删除失败：" + res.Message);
                        return;
                    }
                    App.showTips("删除成功");
                    that.getList(that.searchForm.pageIndex);
                },
                error: function (res) {

                }
            });
        },
        excelData() {
            if (this.isExport) {
                App.showTips("操作处理中，请稍等！");
                return false;
            }
            var that = this;
            this.searchForm.beginTime = $("#StartDate").val();
            this.searchForm.endTime = $("#EndDate").val();
            this.searchForm.pageIndex = 1;
            this.isExport = true;
            $.ajax({
                type: "POST",
                data: this.searchForm,
                timeout: 2000,
                url: "/MemberActivity/Export?mallId=" + that.mallId,
                success: function (res) {
                   
                },
                error: function (res) {
                    App.showTips("操作失败");
                },
                complete: function (xhr, ts) {
                    that.isExport = false;
                    App.showTips("任务已创建，请稍后前往" + downLoadHtml + "进行下载", 5000);
                }
            });
        }

    }
})