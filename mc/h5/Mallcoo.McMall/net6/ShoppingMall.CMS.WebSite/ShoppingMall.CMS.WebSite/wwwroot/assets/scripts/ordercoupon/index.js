var app = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        searchForm: {
            mallId: "",
            shopId:"",
            OrderNo: "",
            VCode: "",
            Status: "",
            StartTime: "",
            EndTime: "",
            VerifyShopID: "",
            VerifyStartTime: "",
            VerifyEndTime: "",
            pageIndex: 1,
            pageSize: 10
        },
        tableData: {
            total: 0,
            data: [],
        },
        mallId: "",
        isExport: false,
        tabType: 2,
    },
    mounted() {
        $('#StartTime').datetimepicker({
            language: 'zh-CN',
            format: "yyyy-mm-dd 00:00:00",
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
        $('#EndTime').datetimepicker({
            language: 'zh-CN',
            format: "yyyy-mm-dd 23:59:59",
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
        $('#VerifyStartTime').datetimepicker({
            language: 'zh-CN',
            format: "yyyy-mm-dd 00:00:00",
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
        $('#VerifyEndTime').datetimepicker({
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
        this.searchForm.mallId = $("#MallID").val();
        this.searchForm.shopId = $("#shopId").val();
  
        this.getList(1);
    },
    methods: {
        clearDate(id) {
            $("#" + id).val("");
        },
        getList: function (index) {
            var that = this;
            this.searchForm.StartTime = $("#StartTime").val();
            this.searchForm.EndTime = $("#EndTime").val();
            this.searchForm.VerifyStartTime = $("#VerifyStartTime").val();
            this.searchForm.VerifyEndTime = $("#VerifyEndTime").val();
            this.searchForm.pageIndex = index;
            var url = "/OrderCoupon/QueryList";
            //var pageContent = $('#divList');
            //App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: this.searchForm,
                url: url,
                success: function (res) {
                    //App.unblockUI(pageContent);
                    that.tableData.data = res.Data;
                    that.tableData.total = res.Count;
                },
                error: function (res) {
                    //App.unblockUI(pageContent);
                },
                complete: function (xhr, ts) {
                    //App.unblockUI(pageContent);
                }
            });
        },
        formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
            return formatTime(time, format);
        },
        formatTime1(time, format = "yyyy-MM-dd HH:mm:ss") {
            return formatTime(time, format);
        },
      
        excelData() {
            if (this.isExport) {
                App.showTips("操作处理中，请稍等！");
                return false;
            }
            var that = this;
            this.searchForm.StartTime = $("#StartTime").val();
            this.searchForm.EndTime = $("#EndTime").val();
            this.searchForm.VerifyStartTime = $("#VerifyStartTime").val();
            this.searchForm.VerifyEndTime = $("#VerifyEndTime").val();
            this.searchForm.pageIndex = 1;
            this.isExport = true;
            var url = "/OrderCoupon/Export" ;
            $.ajax({
                type: "POST",
                data: this.searchForm,
                timeout: 2000,
                url: url,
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