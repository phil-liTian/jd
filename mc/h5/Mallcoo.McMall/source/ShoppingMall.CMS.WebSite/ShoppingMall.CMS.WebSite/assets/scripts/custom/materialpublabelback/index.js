const defaultData = {
    ID: 0,
    MallID:0,
    Content: "",
    Sort: ""
};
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
            pageIndex: 1,
            pageSize: 10,
        },
      
        formConfigType: 0, //0：新增，1：编辑
        formConfigData: { ...defaultData },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        handling: false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.handle();
        this.getList(1);
    },
    methods: {
        //获取列表
        getList(index) {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            this.productTable.pageIndex = index;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/MaterialPubLabelBack/GetPageList?mallID=" + this.formData.mallId, this.formData, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data;
                    that.productTable.total = res.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 3000);
                }
                App.unblockUI(pageContent);
            })
        },
        //编辑或新增，获取数据
        getDatail(type, id) {
            
            var that = this;
            that.formConfigType = type;
            that.formConfigData = { ...defaultData };

            //编辑
            if (type == 1) {
                var data = {
                    MallID: mallId,
                    ID: id,
                };
                $.post("/MaterialPubLabelBack/GetOne?mallID=" + mallId, data, function (res) {
                    if (res.Code == 1) {
                        that.formConfigData.ID = res.Data.ID;
                        that.formConfigData.Property2 = res.Data.Property2;
                        that.formConfigData.Photo1 = res.Data.Photo1;

                        that.$nextTick(() => {
                            var w = 300;
                            var h = 600;
                            that.initUpload("form_label", -1, w, h, 2, "请上传" + w + "px*" + h + "px,2M以内的图片", 0, function (obj) {
                                that.formConfigData.Photo1 = obj.path;
                            });
                            if (that.formConfigData.Photo1) {
                                that.setPhoto("form_label", that.formConfigData.Photo1, w, h);
                            }
                        });

                        $("#showConfig_Modal").modal("show");
                    } else {
                        App.showTips("获取失败：" + res.Message, 3000);
                    }
                })
            }
            else {

                that.$nextTick(() => {
                    var w = 300;
                    var h = 600;
                    that.initUpload("form_label", -1, w, h, 2, "请上传" + w + "px*" + h + "px,2M以内的图片", 0, function (obj) {
                        that.formConfigData.Photo1 = obj.path;
                    });
                });

                $("#showConfig_Modal").modal("show");
            }

            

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
                    path: "mc/" + resJSON.filePath
                })
            }, function () {
                fuc({
                    i: index,
                    path: ""
                })
            }, null, tip);
        },
        setPhoto(id, path, w, h) {
            GoodPhoto.setPhotoValue($("#" + id), "");
            GoodPhoto.setPhotoValue($("#" + id), { Photo: path, PhotoWidth: w, PhotoHeight: h });
        },
        getImg(val) {
            return GoodPhoto.getPhotoSrcByVal(val, 80, 80);
        },

        //保存配置信息
        saveOne() {
            if (!this.formConfigData.Property2 || this.formConfigData.Property2 == "") {
                App.showTips("酒标名称不能为空", 3000);
                return;
            }
            if (!this.formConfigData.Photo1 || this.formConfigData.Photo1 == "") {
                App.showTips("酒标图片不能为空", 3000);
                return;
            }

            var pageContent = $('#btn_showConfig_ok');

            var that = this;
            if (that.formConfigType == 0) {
                $.post("/MaterialPubLabelBack/DoEdit?mallID=" + mallId, that.formConfigData, function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code == 1) {
                        App.showTips("操作成功！", 3000);
                        that.getList(0);
                    } else {
                        App.showTips("操作失败：" + res.Message, 3000);
                    }
                    $("#showConfig_Modal").modal("hide");
                })
            } else {
                App.showConfirm({
                    msg: "请谨慎编辑！", yesBtnShow: true, yesBtnCallback: function () {
                        App.blockUI(pageContent, false);
                        $.post("/MaterialPubLabelBack/DoEdit?mallID=" + mallId, that.formConfigData, function (res) {
                            App.unblockUI(pageContent);
                            if (res.Code == 1) {
                                App.showTips("操作成功！", 3000);
                                that.getList(that.formData.pageIndex);
                            } else {
                                App.showTips("操作失败：" + res.Message, 3000);
                            }
                            $("#showConfig_Modal").modal("hide");
                        })
                    }, cancelBtnShow: true
                });
            }
        },
        //删除配置信息
        deleteOne(id) {
            var that = this;
            App.showConfirm({
                msg: "是否确认删除？", yesBtnShow: true, yesBtnCallback: function () {
                   
                    $.post("/MaterialPubLabelBack/DoDelete?mallID=" + mallId+"&id="+id, null, function (res) {
                       
                        if (res.Code == 1) {
                            App.showTips("操作成功！", 3000);
                            that.getList(that.formData.pageIndex);
                        } else {
                            App.showTips("操作失败：" + res.Message, 3000);
                        }
                    })
                }, cancelBtnShow: true
            });
        },
        //记载初始化处理
        handle() {
            
        },
    }
})