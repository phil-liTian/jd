const defaultFormConfigData = {
    ID: 0,
    MallID: 0,
    Type: 1,
    LabelBackID: 0,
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
            labelBackId: 0,
            titleId: 0,
            templateId:0,
            pageIndex: 1,
            pageSize: 10,
        },

        formConfigType: 0, //0：新增，1：编辑
        formConfigData: { ...defaultFormConfigData },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        handling: false,
    },
    watch: {
        "formConfigData.Content": {
            handler(newval, oldval) {
                this.formConfigData.Content = this.filteremoji(newval)
            },
            deep: true
        }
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
            this.formData.labelBackId = labelBackId;
            this.formData.titleId = titleId;
            this.formData.templateId = tempId;
            this.formData.pageIndex = index;
            this.formData.pageSize = this.productTable.pageSize;
            $.post("/MaterialPubWish/GetPageList?mallID=" + this.formData.mallId, this.formData, function (res) {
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
            that.formConfigData = { ...defaultFormConfigData };
            that.formConfigData.Type = 1;
            that.formConfigData.LabelBackID = labelBackId;
            //编辑
            if (type == 1) {
                var data = {
                    MallID: mallId,
                    ID: id,
                };
                $.post("/MaterialPubWish/GetOne?mallID=" + mallId, data, function (res) {
                    if (res.Code == 1) {
                        that.formConfigData.ID = res.Data.ID;
                        that.formConfigData.Content = res.Data.Content;
                        that.formConfigData.Type = res.Data.Type;
                        that.formConfigData.LabelBackID = res.Data.LabelBackID;
                        that.formConfigData.Sort = res.Data.Sort;

                        $("#showConfig_Modal").modal("show");
                    } else {
                        App.showTips("获取失败：" + res.Message, 3000);
                    }
                })
            }
            else {

                $("#showConfig_Modal").modal("show");
            }

        },


        //保存配置信息
        saveOne() {
            if (!this.formConfigData.Content || this.formConfigData.Content == "") {
                App.showTips("寄语内容不能为空", 3000);
                return;
            }

            var pageContent = $('#btn_showConfig_ok');

            var that = this;
            that.formConfigData.Type = 1;
            if (labelBackId > 0) {
                that.formConfigData.Type = 4;
            } else if (titleId > 0) {
                that.formConfigData.Type = 2;
                that.formConfigData.LabelBackID = titleId;
            } else if (tempId > 0) {
                that.formConfigData.Type = 5;
                that.formConfigData.LabelBackID = tempId;
            }
            if (that.formConfigType == 0) {
                $.post("/MaterialPubWish/DoEdit?mallID=" + mallId, that.formConfigData, function (res) {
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
                        $.post("/MaterialPubWish/DoEdit?mallID=" + mallId, that.formConfigData, function (res) {
                            App.unblockUI(pageContent);
                            if (res.Code == 1) {
                                App.showTips("操作成功！", 3000);
                                that.getList(0);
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

                    $.post("/MaterialPubWish/DoDelete?mallID=" + mallId + "&id=" + id, null, function (res) {

                        if (res.Code == 1) {
                            App.showTips("操作成功！", 3000);
                            that.getList(0);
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
        filteremoji(emojireg) {
            if (!emojireg) {
                return emojireg;
            }
            var ranges = [
                '\ud83c[\udf00-\udfff]',
                '\ud83d[\udc00-\ude4f]',
                '\ud83d[\ude80-\udeff]'
            ];
            return emojireg.replace(new RegExp(ranges.join('|'), 'g'), '');
        }
    }
})