var vm = new Vue({
    el: '#app',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            mallId: 0,
            productId: 0,
            brand: "JG",
            batch: "",
            skuId: "",
            skuCode: "",
            count: 0,
            serialNbrRange: "--",
            pageIndex: 1,
            pageSize: 10,
        },
        remainCount: 9999,
        totalCount:0,
        batchList: [],
        maxBatch: 999,
        skuList: [],
        table: {
            total: 0,
            list: [],
        },
        skuBatchList:[]
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.productId = productId;
        this.getBatch();
        this.getSku();
        

        var that = this;
        $('.select2skuId').on("change", function () {
            that.formData.skuId = $(this).val();
            //that.getRecord();
        })

        $('.select2batch').on("change", function () {
            that.formData.batch = $(this).val();
            //that.getRecord();
        })

    },
    watch: {
        'formData.count': {
            handler: function (newVal, oldVal) {
                if (newVal) {
                    this.formData.count = (newVal+"").replace(/\D/g, '');
                } else {
                    this.formData.count = 0;
                }
            },
            deep: true
        },
        'formData.skuId': {
            handler: function (newVal, oldVal) {
                //for (var i = 0; i < this.skuList.length; i++) {
                //    if (this.skuList[i].PropertyValueIds == this.formData.skuId) {
                //        this.formData.skuCode = this.skuList[i].Code;
                //        if (this.skuList[i].Code == "" || this.skuList[i].Code.length <= 3) {
                //            app.showTips("商品编号不正确");
                //            break;
                //        }
                //        this.formData.batch = this.skuList[i].Code.substr(this.skuList[i].Code.length-3);
                //        break;
                //    }
                //}

            },
            deep: true
        },
        formData: {
            handler: function (newVal, oldVal) {
                if (!!this.formData.skuId && !!this.formData.batch) {
                    this.getRecord();
                }
                for (var i = 0; i < this.skuList.length; i++) {
                    if (this.skuList[i].PropertyValueIds == this.formData.skuId) {
                        this.formData.skuCode = this.skuList[i].Code;
                        break;
                    }
                }
                this.getBarCodeList(this.formData.pageIndex);
                this.getSerialNbrRange();
                this.getRecord();
            },
            deep: true
        }
    },
    methods: {
        getBatch() {
            for (var i = 0; i <= this.maxBatch; i++) {
                var batch = (Array(3).join('0') + i).slice(-3)
                this.batchList.push(batch);
            }
        },
        getSku() {
            var that = this;
            $.ajax({
                type: "POST",
                data: { ProductId: this.formData.productId, mallID: this.formData.mallId },
                url: "/CustomActivity/GetProductSku",
                success: function (res) {
                    if (res.Code == 1) {
                        that.skuList = res.Data.SkuList;
                    } else {
                        App.showTips("获取商品sku信息失败：" + res.Message, 1000);
                    }
                },
                error: function (res) {

                }
            });
        },
        getRecord() {
            var that = this;
            $.ajax({
                type: "POST",
                data: { ProductId: this.formData.productId, mallID: this.formData.mallId, SkuID: this.formData.skuId, batch: this.formData.batch },
                url: "/CustomActivity/GetNewestRecord",
                success: function (res) {
                    if (res.Code == 1 && res.Data != null) {
                        that.remainCount = res.Data.RemainCount;
                        that.totalCount = res.Data.TotalCount;
                    } 
                    that.getSerialNbrRange();
                },
                error: function (res) {

                }
            });
        },
        getSerialNbrRange() {
            if (this.remainCount==0||parseInt(this.formData.count) <= 0 || !this.formData.skuId || !this.formData.batch) {
                this.formData.serialNbrRange = "--";
                return;
            }
            var start = 9999 - this.remainCount + 1;
            var end = start + parseInt(this.formData.count) - 1;
            var startCount = (Array(4).join('0') + start).slice(-4);
            var endCount = (Array(4).join('0') + end).slice(-4);
            var prefix = this.formData.skuCode.substr(0, 4) + this.formData.batch;
            this.formData.serialNbrRange = this.formData.brand + prefix  + startCount
                + "-" + this.formData.brand + prefix + endCount;
        },
        createBarCode() {
            var that = this;
            if (!that.formData.batch) {
                App.showTips("请选择批次");
                return;
            }
            if (parseInt(that.formData.count) <= 0) {
                App.showTips("请填写生成商品码数量");
                return;
            }
            if (!that.formData.skuId) {
                App.showTips("请选择商品sku");
                return;
            }
            var pageContent = $('.form');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: that.formData,
                url: "/CustomActivity/CreateBarCode",
                success: function (res) {
                    if (res.Code == 1) {
                        App.showTips("创建成功", 1500);
                        that.getBarCodeList(1);
                        that.getRecord();
                        that.formData.count = 0;
                    } else {
                        App.showTips(res.Message);
                    }
                    App.unblockUI(pageContent);
                },
                error: function (res) {

                }
            });
        },
        getBarCodeList(index) {
            var that = this;
            that.table.pageIndex = index;
            that.formData.pageIndex = index;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: {
                    mallID: this.formData.mallId
                    , SkuID: this.formData.skuId
                    , batch: this.formData.batch
                    , pageIndex: index
                    , pageSize: this.formData.pageSize
                },
                url: "/CustomActivity/GetBarCodeList",
                success: function (res) {
                    if (res.Code == 1) {
                        that.table.list = res.Data;
                        that.table.total = res.Count;
                    } else {
                        App.showTips("获取记录失败");
                    }
                    App.unblockUI(pageContent);
                },
                error: function (res) {

                }
            });
        },
        getList(index) {
            this.getBarCodeList(index);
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
        click_modal() {
            $("#itemSelectModal").modal("show")
            this.$nextTick(() => {
                this.getProductBatch();
            })
           
        },
        getProductBatch() {
            var that = this;
            $.ajax({
                type: "POST",
                data: {
                    mallID: this.formData.mallId
                    , productId: this.formData.productId
                },
                url: "/CustomActivity/GetProductBatch",
                success: function (res) {
                    that.skuBatchList = res.Data;
                   
                },
                error: function (res) {

                }
            });
        }
    },
    
})