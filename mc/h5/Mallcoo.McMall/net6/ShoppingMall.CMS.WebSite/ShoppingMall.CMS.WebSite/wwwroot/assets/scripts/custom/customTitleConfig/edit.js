var vm = new Vue({
    el: '#form1',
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
            id: 0,
            mallId: 0,
            name: "",
            productId: "",
            shopName: "",
            thumbImg: 0,
            initialUsedCount: "",
            sort: "0",
            labelType: 0,
            labels: [],
            labelbacks: [],
        },
        step: 1,
        selectProducts: [],
        selectLabels: [],
        selectLabelBacks: [],
        isPosing: false,
        w: 750,
        h: 750,
        isEdit: true,
        labelPageStr: "",
        labelBackPageStr: "",
        labelPageList: [],
        labelBackPageList: [],
        labelPageIndex: 1,
        labelBackPageIndex: 1,
        titleOperateAuth: false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.id = id;

        var that = this;
        that.getProductList();
        this.titleOperateAuth = _titleOperateAuth;
        if (this.formData.id > 0) {
            this.getInfo();
        }
        that.$nextTick(() => {
            this.initUpload("form_label", 1, that.w, that.h, 2, "请上传750px*750px,2M以内的图片", 0, function (obj) {
                that.formData.thumbImg = obj.path;
            });
            this.isEdit = isEdit;
        });

    },
    watch: {
        "formData.productId": {
            deep: true, //深度监听设置为 true
            handler: function (newV, oldV) {
                if (this.selectProducts.length == 0) { return; }
                this.formData.shopName = "";
                for (var i = 0; i < this.selectProducts.length; i++) {
                    if (this.selectProducts[i].ProductID == newV) {
                        this.formData.shopName = this.selectProducts[i].ShopName;
                        break;
                    }
                }
            }
        },
    },
    methods: {
        getProductList() {
            var that = this;
            $.post("/CustomActivity/GetCustomProducts?mallID=" + this.formData.mallId, function (res) {
                if (res.Code == 1) {
                    that.selectProducts = res.Data;
                } else {
                    App.showTips("获取失败私定商品失败：" + res.Message, 1000);

                }
            })
        },
        getLabelConfig() {
            var that = this;
            $.post("/CustomActivity/GetLabelConfigs?mallID=" + this.formData.mallId, function (res) {
                if (res.Code == 1) {
                    that.selectLabels = res.Data;
                    that.initSelect2Data();
                } else {
                    App.showTips("获取失败私定商品失败：" + res.Message, 1000);

                }
            })
        },
        getLabelBackConfig() {
            var that = this;
            $.post("/CustomActivity/GetLabelBackConfigs?mallID=" + this.formData.mallId, function (res) {
                if (res.Code == 1) {
                    that.selectLabelBacks = res.Data;
                    that.initSelect2Data();
                } else {
                    App.showTips("获取失败私定商品失败：" + res.Message, 1000);

                }
            })
        },
        addLabel(type) {
            if (type == 1) {
                var list = $("#label").val();
                if (list == null || list.length == 0) {
                    App.showTips("请选择徽标");
                    return;
                }
                for (var j = 0; j < list.length; j++) {
                    var isHad = false;
                    for (var i = 0; i < this.formData.labels.length; i++) {
                        var lable = this.formData.labels[i];
                        if (lable.labelConfigID == list[j]) {
                            isHad = true;
                            break;
                        }
                    }
                    if (isHad) { continue; }
                    var config = this.getLabel(list[j], this.selectLabels);
                    var info = {
                        labelConfigID: list[j],
                        name: config.Name,
                        imgUrl: config.ImgUrl,
                        sort: 0,
                    }
                    this.formData.labels.push(info);

                }
                this.getLabelList(this.labelPageIndex);
            }

            if (type == 2) {
                var list = $("#labelback").val();
                if (list == null || list.length == 0) {
                    App.showTips("请选择徽标");
                    return;
                }
                for (var j = 0; j < list.length; j++) {
                    var isHad = false;
                    for (var i = 0; i < this.formData.labelbacks.length; i++) {
                        var lable = this.formData.labelbacks[i];
                        if (lable.labelConfigID == list[j]) {
                            isHad = true;
                            break;
                        }
                    }
                    if (isHad) { continue; }
                    var config = this.getLabel(list[j], this.selectLabelBacks);
                    var info = {
                        labelConfigID: list[j],
                        name: config.Name,
                        imgUrl: config.ImgUrl,
                        sort: 0,
                    }
                    this.formData.labelbacks.push(info);
                }
                this.getLabelBackList(this.labelBackPageIndex);
            }
        },
        getLabel(id, list) {
            for (var i = 0; i < list.length; i++) {
                if (list[i].ID == id) {
                    return list[i];
                }
            }
        },
        delLabel(type, index) {
            if (type == 1) {
                var selectList = $("#label").val();
                index = (this.labelPageIndex - 1) * 5 + index;
                for (var i = 0; i < selectList.length; i++) {
                    if (this.formData.labels[index].labelConfigID == selectList[i]) {
                        selectList.splice(i, 1)
                        $("#label").val(selectList).trigger("change");
                        break;
                    }
                }
                this.formData.labels.splice(index, 1);
                this.getLabelList(this.labelPageIndex);
            } else if (type == 2) {
                index = (this.labelBackPageIndex - 1) * 5 + index;
                var selectList = $("#labelback").val();
                for (var i = 0; i < selectList.length; i++) {
                    if (this.formData.labelbacks[index].labelConfigID == selectList[i]) {
                        selectList.splice(i, 1)
                        $("#labelback").val(selectList).trigger("change");
                        break;
                    }
                }
                this.formData.labelbacks.splice(index, 1);
                this.getLabelBackList(this.labelBackPageIndex);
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
                fileType: "png,jpeg,jpg,bmp"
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
        save() {
            if (this.isPosing) {
                return;
            }
            var that = this;
            this.isPosing = true;
            $.post("/CustomTitleConfig/Save", this.formData, function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功")
                    setTimeout(function () {
                        window.location.href = "/CustomTitleConfig/Index?mallID=" + that.formData.mallId;
                    }, 800)
                } else {
                    App.showTips("保存失败：" + res.Message, 1000);
                }
                that.isPosing = false;
            })

        },
        getInfo() {
            var that = this;
            this.isEdit = true;
            $.post("/CustomTitleConfig/GetInfo", { mallId: this.formData.mallId, TitleID: this.formData.id }, function (res) {
                if (res.Code == 1) {
                    that.initData(res.Data);
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);

                }
            })
        },
        initData(data) {
            var that = this;
            this.formData.name = data.Name;
            this.formData.shopName = data.ShopName;
            this.formData.productId = data.ProductID;
            this.formData.thumbImg = data.ThumbImg;
            this.formData.initialUsedCount = data.InitialUsedCount;
            this.formData.sort = data.Sort;
            this.formData.labelType = data.LabelType;
            this.formData.labels = [];
            this.formData.labelbacks = [];
            if (that.formData.thumbImg) {
                that.setPhoto("form_label", that.formData.thumbImg, this.w, this.h);
            }
            for (var i = 0; i < data.Labels.length; i++) {
                this.formData.labels.push({
                    labelConfigID: data.Labels[i].LabelConfigID,
                    name: data.Labels[i].Name,
                    imgUrl: data.Labels[i].ImgUrl,
                    sort: data.Labels[i].Sort,
                })
            }
            this.getLabelList(this.labelPageIndex)
            for (var i = 0; i < data.LabelBacks.length; i++) {
                this.formData.labelbacks.push({
                    labelConfigID: data.LabelBacks[i].LabelConfigID,
                    name: data.LabelBacks[i].Name,
                    imgUrl: data.LabelBacks[i].ImgUrl,
                    sort: data.LabelBacks[i].Sort,
                })
            }
            this.getLabelBackList(this.labelBackPageIndex);
        },
        saveSort() {
            if (this.sortForm.type == 1) {
                this.winelabel[this.sortForm.index].sort = this.sortForm.sort;
            } else {
                this.winelabelback[this.sortForm.index].sort = this.sortForm.sort;
            }
        },
        //下一步
        next: function () {
            if (!this.checkData()) {
                return;
            }
            this.getLabelConfig();
            this.getLabelBackConfig();
            $("#div_TitleRule").addClass('active');
            $("#div_Info").addClass('Hide');
            $("#div_Rule").removeClass('Hide');
            this.step = 2;
            this.initSelect2();

        },
        //上一步
        previous: function () {
            this.getProductList();
            $('.select2me').select2('destroy')
            $("#div_TitleInfo").addClass('active');
            $("#div_TitleRule").removeClass('active');
            $("#div_Info").removeClass('Hide');
            $("#div_Rule").addClass('Hide');
            this.step = 1;
            var that = this;
            that.$nextTick(() => {
                this.initUpload("form_label", 1, that.w, that.h, 2, "请上传750px*750px,2M以内的图片", 0, function (obj) {
                    that.formData.thumbImg = obj.path;
                });
                if (that.formData.thumbImg) {
                    that.setPhoto("form_label", that.formData.thumbImg, that.w, that.h);
                }
            });
        },
        initSelect2: function () {
            var that = this;
            this.$nextTick(() => {
                $('.select2me').select2({
                    placeholder: "请选择",
                    closeOnSelect: true
                });


                $('#label').on("select2-removing", function (e) {
                    for (var i = 0; i < that.formData.labels.length; i++) {
                        var lable = that.formData.labels[i];
                        if (lable.labelConfigID == e.val) {
                            that.formData.labels.splice(i, 1)
                            break;
                        }
                    }
                    that.getLabelList(that.labelPageIndex)
                })
                $('#labelback').on("select2-removing", function (e) {
                    for (var i = 0; i < that.formData.labelbacks.length; i++) {
                        var lable = that.formData.labelbacks[i];
                        if (lable.labelConfigID == e.val) {
                            that.formData.labelbacks.splice(i, 1)
                            break;
                        }
                    }
                    that.getLabelBackList(that.labelBackPageIndex)
                })
            });
        },
        initSelect2Data: function () {
            var that = this;
            this.$nextTick(() => {
                var labels = [];
                for (var i = 0; i < that.formData.labels.length; i++) {
                    labels.push(that.formData.labels[i].labelConfigID);
                }
                $("#label").val(labels).trigger("change");

                labels = [];
                for (var i = 0; i < that.formData.labelbacks.length; i++) {
                    labels.push(that.formData.labelbacks[i].labelConfigID);
                }
                $("#labelback").val(labels).trigger("change");
            });

        },
        checkData() {
            if (!this.formData.name) {
                App.showTips("请填写主题名称")
                return false;
            }
            if (!this.formData.productId) {
                App.showTips("请选择私定商品")
                return false;
            }
            if (!this.formData.thumbImg) {
                App.showTips("请选择主图列表图片")
                return false;
            }
            this.formData.sort = this.formData.sort + "";
            if (this.formData.sort == "" || this.formData.sort == null || this.formData.sort == undefined) {
                App.showTips("请输入展示权重")
                return false;
            }

            return true;
        },
        getLabelList(pageIndex, pageSize = 5) {
            if (pageIndex <= 0) { pageIndex = 1; }
            this.labelPageList = [];
            this.labelPageIndex = pageIndex;
            for (var i = (pageIndex - 1) * pageSize; i < pageIndex * pageSize; i++) {
                if (!this.formData.labels[i]) {
                    break;
                }
                this.labelPageList.push(this.formData.labels[i])
            }
            this.labelPageStr = this.getPageHtml("getLabelList", pageIndex, pageSize, this.formData.labels.length);
            if (this.labelPageList.length == 0 && pageIndex > 0 && this.formData.labels.length > 0) {
                this.getLabelList(--pageIndex, pageSize);
            }
        },
        getLabelBackList(pageIndex, pageSize = 5) {
            if (pageIndex <= 0) { pageIndex = 1; }
            this.labelBackPageList = [];
            this.labelBackPageIndex = pageIndex;
            for (var i = (pageIndex - 1) * pageSize; i < pageIndex * pageSize; i++) {
                if (!this.formData.labelbacks[i]) {
                    break;
                }
                this.labelBackPageList.push(this.formData.labelbacks[i])
            }
            this.labelBackPageStr = this.getPageHtml("getLabelBackList", pageIndex, pageSize, this.formData.labelbacks.length);
            if (this.labelBackPageList.length == 0 && pageIndex > 0 && this.formData.labelbacks.length > 0) {
                this.getLabelBackList(--pageIndex, pageSize);
            }
        },
        //获取分页html
        getPageHtml: function (clickBtn, pageindex = 1, pagesize = 10, total = 0) {
            if (total === 0) {
                return "";
            }
            var pageCount = Math.floor(total / pagesize);
            if (total % pagesize > 0) {
                pageCount += 1;
            }
            pageindex = pageindex < 1 ? 1 : pageindex;
            pageindex = pageindex > pageCount ? pageCount : pageindex;
            var iFirst = pageindex - 2;
            var iLast = pageindex + 3;
            if (iFirst < 1) { iFirst = 1; }
            if (pageindex < 3) { iLast = 5; }
            if (iLast > pageCount) { iLast = pageCount; }
            var pageHtml = "<div style=\"display: flex;\"><ul class=\"pagination pagination-sm fl\">";
            var isFirst = pageindex <= 1;
            var isLast = pageindex >= pageCount;
            pageHtml += "<li " + (isFirst ? "class=\"disabled\" " : "") + "><a " + (isFirst ? "" : "title=\"转到首页\" href=\"javascript:void(0);\" onclick=\"" + (isFirst ? "" : clickBtn + "(" + "1," + pagesize + ")") + "\"") + ">首页</a></li>";
            pageHtml += "<li " + (isFirst ? "class=\"disabled\" " : "") + "><a " + (isFirst ? "" : "title=\"转到上一页\" href=\"javascript:void(0);\" onclick=\"" + (isFirst ? "" : clickBtn + "(" + (pageindex - 1) + "," + pagesize + ")") + "\"") + ">« </a></li>";
            for (var i = iFirst; i <= iLast; i++) {
                if (i === pageindex) {
                    pageHtml += "<li class=\"active\" title=\"第" + i + "页\"><a href=\"####\">" + i + "</a></li>";
                } else {
                    pageHtml += "<li><a title=\"转到第" + i + "页\" href=\"javascript:void(0);\" onclick=" + clickBtn + "(" + i + "," + pagesize + ") >" + i + "</a></li>";
                }
            }
            pageHtml += "<li " + (isLast ? "class=\"disabled\" " : "") + "><a " + (isLast ? "" : "title=\"转到下一页\" href=\"javascript:void(0);\" onclick=\"" + (isLast ? "" : clickBtn + "(" + (pageindex + 1) + "," + pagesize + ")") + "\"") + ">»</a></li>";
            pageHtml += "<li " + (isLast ? "class=\"disabled\" " : "") + "><a " + (isLast ? "" : "title=\"转到尾页\" href=\"javascript:void(0);\" onclick=\"" + (isLast ? "" : clickBtn + "(" + pageCount + "," + pagesize + ")") + "\"") + ">尾页</a></li>";
            pageHtml += "</ul>";
            pageHtml += "<div style=\"padding:15px; \" class=\"record-count\">共" + total + "条数据, 共" + pageCount + "页</div>";
            pageHtml += "</div>";
            return pageHtml;
        }


    }

})

function getLabelList(pageIndex, pageSize = 5) {
    vm.getLabelList(pageIndex, pageSize);
}

function getLabelBackList(pageIndex, pageSize = 5) {
    vm.getLabelBackList(pageIndex, pageSize);
}