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
            orderNo: "",
            importStatus: 0,
            batchNo: "",
            createBatchNo: "",
            pageIndex: 1,
            pageSize: 10,
        },
        table: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        regionList: [],
        wineLabel: [],
        wineLabelBack: [],
        currentPageIndex: 1,
        titleFont: [],
        subtitleFont: [],
        subtitleFontSize: [],
        fontList: [],
        wishForm: {
            MallID: 0,
            IdList: [],
            Type: 1,
            Font: "",
            Content: "",
            FontSize: "",
            TextAlign: "flex-start",
            VerticalAlign: "top",
        },
        wishType: 1,
        importForm: {
            MallID: 0,
            OrderNo: "",
            IsReset: true
        },
        cbase_Url: "",
        handling: false,
        addrForm: {
            id: 0,
            province: "",
            city: "",
            district: "",
            address: "",
            receiver: "",
            receiverPhone: "",
        },
        proviceList: [],
        cityList: [],
        districtList: [],
        isImport: false,
    },
    mounted() {
        this.titleFont = _titleFont;
        this.subtitleFont = _subtitleFont;
        this.subtitleFontSize = _subtitleFontSize;

        this.formData.mallId = mallId;
        this.wishForm.MallID = mallId;
        this.importForm.MallID = mallId;
        this.importForm.orderNo = orderNo;
        this.formData.orderNo = orderNo;
        this.cbase_Url = CBase_Url;
        this.getWineLabel();
        this.getList(1);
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
            $.ajax({
                type: "POST",
                data: this.formData,
                url: "/BCOrderImport/GetPageList",
                success: function (res) {
                    if (res.Code == 1) {
                        that.table.list = res.Data;
                        that.table.total = res.Count;
                        $('#table_items input[type="checkbox"]').prop("checked", false);
                    } else {
                        App.showTips("获取失败：" + res.Message, 1000);
                    }
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                }
            });
        },
        changeQty(item, index) {
            var that = this;
            var data = {
                mallId: mallId,
                BCOrderNo: orderNo,
                ID: item.ID,
                Quantity: item.Quantity
            };
            $.ajax({
                type: "POST",
                data: data,
                url: "/BCOrderImport/UpdBCImportDetailQty",
                success: function (res) {
                    if (res.Code == 9000) {
                        return;
                    }
                    if (res.Code == 1) {
                        App.showTips("更新成功")

                    } else {
                        that.getList(that.currentPageIndex)
                        App.showTips("更新失败：" + res.Message);
                    }
                },
                error: function (res) {
                }
            });
        },
        changeWishTitle(item, index) {

        },
        changeWishContent(item, index) {
            this.changeWishTitle(item, index);
        },
        chanegWineLabel(item, index) {
            var that = this;
            var data = {
                mallId: mallId,
                BCOrderNo: orderNo,
                ID: item.ID,
                WineLabelID: item.WineLabelID,
                WineLabelBackID: item.WineLabelBackID
            };
            $.ajax({
                type: "POST",
                data: data,
                url: "/BCOrderImport/UpdBCImportDetailLabel",
                success: function (res) {
                    if (res.Code == 1) {
                        App.showTips("更新成功")

                    } else {
                        App.showTips("更新失败：" + res.Message);
                    }
                },
                error: function (res) {
                }
            });
        },
        changeAddress(item) {
            var that = this;
            var data = {
                mallId: mallId,
                BCOrderNo: orderNo,
                ID: item.ID,
                Receiver: item.Receiver,
                ReceiverPhone: item.ReceiverPhone,
                Province: item.Province,
                City: item.City,
                District: item.District,
                ReceiveAddress: item.ReceiveAddress,
            };
            $.ajax({
                type: "POST",
                data: data,
                url: "/BCOrderImport/UpdBCImportDetailAddr",
                success: function (res) {

                    if (res.Code == 9000) {
                        $("#address_modal").modal("hide");
                        return;
                    }
                    if (res.Code == 1) {
                        App.showTips("更新成功")
                        $("#address_modal").modal("hide");
                        that.getList(that.currentPageIndex);
                    } else {
                        App.showTips("更新失败：" + res.Message);
                    }
                },
                error: function (res) {
                }
            });
        },
        chanegArea(item, index) {
            this.changeAddress(item);
        },
        getWineLabel() {
            var that = this;
            $.ajax({
                type: "POST",
                data: this.formData,
                url: "/BCOrderImport/GetWineLabel?mallID=" + mallId,
                success: function (res) {
                    if (res.Code == 1) {
                        that.wineLabel = res.Data.WineLabelList;
                        that.wineLabelBack = res.Data.WineLabelBackList;
                    }
                },
                error: function (res) {
                }
            });
        },
        formateTime(val) {

            return formatSpecTime(val)
        },
        preImg(img) {
            $("#myImg img").attr("src", img)
            $("#myModal").modal("show");
        },
        select_type(type) {//1 私定名称 2寄语内容
            var ids = new Array();
            $('#table_items input[type="checkbox"]:checked').each(function () {
                ids.push($(this).val());
            });
            if (ids.length == 0) {
                App.showTips("请选择需要修改的数据");
                return;
            }
            this.wishForm.IdList = ids;
            if (type == 1) {
                this.fontList = this.titleFont;
            } else {
                this.fontList = this.subtitleFont;
            }
            this.wishForm.Type = type;
            this.wishForm.TextAlign = "flex-start";
            this.wishForm.VerticalAlign = "top";
            $("#select_type").modal("show");
        },
        wish_modal(type) {//1 文字  2 图片
            this.wishType = type;
            $("#select_type").modal("hide");
            $("#wish_modal").modal("show");
            this.wishForm.Content = "";
            this.wishForm.Font = this.fontList[0];
            this.wishForm.FontSize = this.subtitleFontSize[0].value;
            if (type == 2) {
                this.initUpd(100, 200);
            }
        },
        selectFont(f) {
            this.wishForm.Font = f;
        },
        selectFontSize(f) {
            this.wishForm.FontSize = f;
        },
        initUpd(w, h) {
            var that = this;
            this.$nextTick(() => {
                that.initUpload("uploadImg", -1, w, h, 2, "请上传240px*240px,2M以内的图片", 0, function (obj) {
                    that.wishForm.Content = obj.path;
                });
            });
        },
        initUpload(id, t, w, h, mb, tip, index, fuc) {
            GoodPhoto.init($("#" + id), id, {
                whType: t,
                width: w,
                height: h,
                mb: mb,
                sugWidth: 0,
                sugHeight: 0,
                fileType: "png,jpeg,jpg"
            }, function (resJSON) {
                fuc({
                    i: index,
                    path: resJSON.fullPath
                })
            }, function () {
                fuc({
                    i: index,
                    path: ""
                })
            }, null, tip);
        },
        updWish() {
            var that = this;
            $.ajax({
                type: "POST",
                data: this.wishForm,
                url: "/BCOrderImport/UpdateBCWish",
                success: function (res) {
                    if (res.Code == 9000) {
                        return;
                    }
                    if (res.Code == 1) {
                        App.showTips("更新成功");
                        $("#wish_modal").modal("hide");
                        that.getList(that.currentPageIndex)

                    } else {

                        App.showTips("更新失败：" + res.Message);
                    }
                },
                error: function (res) {
                }
            });
        },
        checkboxAll(obj) {
            var isChecked = $("#chk_allCheck").prop("checked")
            $('#table_items input[type="checkbox"]').prop("checked", isChecked);
        },
        show_import() {
            $("#filed").wrap('<form></form>');
            $("#filed").parent()[0].reset();
            $("#filed").unwrap();
            $("#importForm").modal("show");
            this.importForm.OrderNo = orderNo;
        },
        importExcel() {
            if (this.isImport) {
                App.showTips("正在导入中，请稍后", 5000);
                return;
            }
            var that = this;
            var formData = new FormData();
            formData.append("cusFile", $("#filed")[0].files[0]);
            for (let key in this.importForm) {
                formData.set(key, this.importForm[key]);
            }
            this.isImport = true;
            $.ajax({
                url: '/BCOrderImport/ImportExcel',
                type: 'POST',
                data: formData,
                //async: false,
                cache: false, //告诉浏览器不缓存
                contentType: false, //因为data值是FormData对象，不需要对数据做处理。
                processData: false,
                success: function (res) {
                    that.isImport = false;
                    if (res.Code == 1) {
                        App.showTips("导入成功，稍后可刷新页面查看发货结果", 2000)
                        $('#importForm').modal('hide');
                        that.getList(1);
                    } else {
                        App.showTips(res.Message);
                    }
                    $("#filed").val("");
                }
            });
        },
        createCustomOrder() {
            var data = {
                MallID: mallId,
                OrderNo: orderNo
            }
            var that = this;
            App.showConfirm({
                msg: "确认生成定制单？", yesBtnShow: true, yesBtnCallback: function () {
                    var pageContent = $('#divList');
                    App.blockUI(pageContent, false);
                    $.ajax({
                        type: "POST",
                        data: data,
                        url: "/BatchCustomOrder/CreateCustomOrderTask",
                        success: function (res) {
                            if (res.Code == 1) {
                                App.showTips("创建成功：请稍后查看",);
                                that.getList(that.currentPageIndex);
                            } else {
                                App.showTips("获取失败：" + res.Message, 2000);
                            }
                            App.unblockUI(pageContent);
                        },
                        error: function (res) {
                        }
                    });
                }, cancelBtnShow: true
            })

        },
        exportExcel() {
            if (this.handling) {
                App.showTips("操作处理中，请稍等！");
                return false;
            }
            var that = this;
            var pageContent = $('#divList');
            this.handling = true;
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                timeout: 2000,
                data: this.formData,
                url: "/BCOrderImport/Export",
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

        },
        updAddr(obj) {
            this.addrForm.id = obj.ID;
            this.addrForm.province = obj.Province
            this.addrForm.city = obj.City
            this.addrForm.district = obj.District
            this.addrForm.address = obj.ReceiveAddress
            this.addrForm.receiver = obj.Receiver
            this.addrForm.receiverPhone = obj.ReceiverPhone
            $("#address_modal").modal("show");
        },
        confirmUpdAddr() {
            this.changeAddress({
                ID: this.addrForm.id,
                Receiver: this.addrForm.receiver,
                ReceiverPhone: this.addrForm.receiverPhone,
                Province: this.addrForm.province,
                City: this.addrForm.city,
                District: this.addrForm.district,
                ReceiveAddress: this.addrForm.address,
            })
        }
    }
})