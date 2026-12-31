var vm = new Vue({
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
                    if (this.pageCount == 0) {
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
        formData: {
            mallId: 0,
            bcOrderNo: "",
            importStatus: 0,
            pageIndex: 1,
            pageSize: 10,
            startTime: null,
            endTime: null
        },
        table: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        currentPageIndex: 1,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.getList(1);
        var that = this;
        $('#StartTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
        $('#EndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
    },
    methods: {
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.table.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.table.pageSize;
            this.currentPageIndex = index;
            that.formData.endTime = $("#EndTime").val();
            that.formData.startTime = $("#StartTime").val();
            $.ajax({
                type: "POST",
                data: this.formData,
                url: "/BCOrderImport/GetImportHistory",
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
        },
        formateTime(val) {

            return formatSpecTime(val)
        },
        clearTime(id) {
            $("#" + id).val("");
        }
    }
})