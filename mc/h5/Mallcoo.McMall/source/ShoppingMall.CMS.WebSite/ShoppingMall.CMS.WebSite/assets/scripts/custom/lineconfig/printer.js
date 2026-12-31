var vm = new Vue({
    el: '#app',
    data: {
        formData: {
            mallId: 0,
            printProgramID:0,
        },
        tableData: [],
        form: {
            id:0,
            mallId: 0,
            printProgramID:0,
            name: "",
            desc: "",
            printTypeList:[]
        },
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.printProgramID = printProgramID;
        this.form.mallId = mallId;
        this.form.printProgramID = printProgramID;
        this.getList();
    },
    methods: {
        getList() {
            var that = this;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            $.post("/LineConfig/GetPrinters", this.formData, function (res) {
                if (res.Code == 1) {
                    that.tableData = res.Data;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
                App.unblockUI(pageContent);
            })
        },
        addPrinter() {
            this.form.id = 0;
            this.form.name = "";
            this.form.desc = "";
            this.form.printTypeList = [];
            $("#add_printer").modal("show");
            this.$nextTick(() => {
                $.uniform.update($(':checkbox[name="printType"]'));
            });
        },
        editPrinter(obj) {
            this.form.id = obj.ID;
            this.form.name = obj.Name;
            this.form.desc = obj.Desc;
            this.form.printTypeList = obj.printTypeList;
            $("#add_printer").modal("show");
            this.$nextTick(() => {
                $.uniform.update($(':checkbox[name="printType"]'));
            });
        },
        cnfirmSave() {
            var that = this;
            $.post("/LineConfig/SavePrinter", this.form, function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功", 1000);
                    that.getList();
                    $("#add_printer").modal("hide");
                } else {
                    App.showTips("保存失败：" + res.Message, 1000);
                }
            })
        }
    }
})