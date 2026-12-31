var app = new Vue({
    el: '#app',
    data: {
        formDate: [],
        searchForm: {
            searchWord: "",
            pageIndex: 1,
            pageSize: 10
        },
        tableData: {
            total: 0,
            data: [],
            isLoad: false
        },
        dialogLogVisible: false,
        row: {},
        AllDataList: [],
        wxLogisticsList: [],
        configForm: {
            id: "",
            companyName: "",
            companyCode: "",
            wxDeliveryID: "",
            wxDeliveryName: "",
            isDisabled: false,
            isAdd: true,
        },
    },
    mounted() {
        //const now = new Date();
        //var _now = new Date(now - 3 * 24 * 60 * 60 * 1000)
        //this.formDate = [this.formatTime1(_now, "yyyy-MM-dd") + " 00:00:00", this.formatTime1(now, "yyyy-MM-dd") + " 23:59:59"]
        this.$nextTick(() => {
            this.getAllList(1);
        });
        this.getWxCapacityData();
    },
    methods: {
        getAllList: function (index) {
            var that = this;
            this.tableData.isLoad = true;
            $.ajax({
                type: "GET",
                data: this.searchForm,
                url: "/LogisticsConfig/GetCompany",
                success: function (res) {
                    that.AllDataList = res.Data.sort(function (a, b) {
                        return b.ID - a.ID;
                    });
                    that.tableData.total = res.Data.length;
                    that.tableData.isLoad = false;
                    that.getList(index);
                },
                error: function (res) {

                }
            });
        },
        getList: function (index) {
            var that = this;
            this.searchForm.pageIndex = index;
            var startIndex = (index - 1) * this.searchForm.pageSize;
            var endIndex = startIndex + this.searchForm.pageSize;
            if (this.searchForm.searchWord) {
                var tempList = this.AllDataList.filter(function (item) {
                    return String(item["CompanyName"]).toLowerCase().includes(that.searchForm.searchWord) || String(item["CompanyCode"]).toLowerCase().includes(that.searchForm.searchWord);
                });
                this.tableData.data = tempList.slice(startIndex, endIndex);
                that.tableData.total = tempList.length;
                return;
            }

            this.tableData.data = this.AllDataList.slice(startIndex, endIndex);
            that.tableData.total = this.AllDataList.length;
        },
        editLogistics: function (row) {
            this.row = row;
            this.configForm.id = row.ID;
            this.configForm.isAdd = false;
            this.configForm.companyName = row.CompanyName;
            this.configForm.companyCode = row.CompanyCode;
            this.configForm.wxDeliveryID = row.WxDeliveryID;
            this.configForm.wxDeliveryName = row.WxDeliveryName;
            this.configForm.isDisabled = true;
            this.dialogLogVisible = true;
        },
        addLogistics: function () {
            this.configForm.id = "";
            this.configForm.isAdd = true;
            this.configForm.companyName = "";
            this.configForm.companyCode = "";
            this.configForm.wxDeliveryID = "";
            this.configForm.wxDeliveryName = "";
            this.configForm.isDisabled = false;
            this.dialogLogVisible = true;
        },
        saveConfig: function () {
            var that = this;
            if (this.configForm.wxDeliveryID) {
                for (var i = 0; i < this.wxLogisticsList.length; i++) {
                    if (this.wxLogisticsList[i].delivery_id == this.configForm.wxDeliveryID) {
                        this.configForm.wxDeliveryName = this.wxLogisticsList[i].delivery_name;
                    }
                }
            }
            $.ajax({
                type: "Post",
                data: this.configForm,
                url: "/LogisticsConfig/SaveCompany",
                success: function (res) {
                    if (res.Code == 1) {
                        if (that.configForm.isDisabled) {
                            that.getAllList(that.searchForm.pageIndex);
                        } else {
                            that.getAllList(1);
                        }
                        that.dialogLogVisible = false;
                    } else {
                        that.$message.error(res.Message);
                    }
                },
                error: function (res) {

                }
            });
        },
        formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
            return formatTime(time, format);
        },
        formatTime1(time, format = "yyyy-MM-dd HH:mm:ss") {
            return formatTime(time, format);
        },
        getWxCapacityData: function () {
            var that = this;
            $.ajax({
                url: "/Template/wxCapacityData.json",  // JSON文件路径
                dataType: "json",  // 预期返回的数据类型
                success: function (data) {
                    that.wxLogisticsList = data.delivery_list;

                },
                error: function (xhr, status, error) {
                    // 错误处理
                    console.error("获取JSON失败: " + status + ", " + error);
                }
            });
        }
    }
})