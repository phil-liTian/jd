var vm = new Vue({
    el: '#form1',
    components: {
        pager: pageUtil
    },
    data: {
        formData: {
            id: 0,
            mallId: 0,
            shopId: 0,
            productId: 0,
            estimateTime: 0,
            tips: "",
            wineBodyDesc: "",
            batchDesc: "由于生产排期和客户下单时滞等原因，您购酒的批次号以实际生产为准。",
            afterSalePolicy: "",
            isDeposit: false,
            isGift: false,
            wineBodyImg: "",
            relishImg: "",
            winebody: [],
            winerelish: [],
            winelabel: [],
            winelabelback: [],
            winewish: {},
            wishSize: [],
            wishcolor: [],
        },
        ruleType: 1,
        tableData: {
            total: 0,
            data: [],
            isLoad: false
        },
        productTable: {
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            list: [],
        },
        skuDto: {},
        winebody: [],//酒体
        winerelish: [],//风味
        winelabel: [],//酒标
        winelabelback: [],//酒标背景
        winewish: {//定制文案
            id: 0,
            property1: "",
            property2: "",
            photo1: "",
            photo2: ""
        },
        winewishcase: [],
        winewish_size: [
            { type: 1, height: "", width: "", top: "", left: "" },
            { type: 2, height: "", width: "", top: "", left: "" },
            { type: 3, height: "", width: "", top: "", left: "" },
            { type: 4, height: "", width: "", top: "", left: "" },
        ],
        winewish_color: [
            { type: 1, size: "", limit: "", color: "", },
            { type: 2, size: "", limit: "", color: "", },
        ],
        cur_winewish_size: 2,
        winelabelForm: {
            code: "",
            name: "",
            photo: "",
            sort: 1,
        },
        formType: 1,//1 酒标 2 酒标背景
        formIndex: 0,
        editFormLabel: false,
        isEdit: false,
        sortForm: {
            index: 0,
            type: 1,
            sort: 0
        },
        EditBtn: false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.id = id;
        var that = this;
        that.EditBtn = isEdit;
        $("#giftSwitch").bootstrapSwitch({
            onSwitchChange: function () {
                that.formData.isGift = $("#giftSwitch").is(":checked");

            }
        })
        $("#depositSwitch").bootstrapSwitch({
            onSwitchChange: function () {
                that.formData.isDeposit = $("#depositSwitch").is(":checked");
                that.formData.isGift = that.formData.isDeposit;
                $("#giftSwitch").bootstrapSwitch('state', that.formData.isGift)
            }
        })
        if (this.formData.id > 0) {
            this.getInfo();
        }
    },
    methods: {
        selectProduct() {

            this.getList(1);
            $("#select_product").modal("show");
        },
        getList(index) {
            var that = this;
            this.productTable.pageIndex = index;
            $.post("/CustomActivity/GetProductList?mallID=" + this.formData.mallId, { keyword: $("#keyword").val(), pageIndex: index, pageSize: this.productTable.pageSize }, function (res) {
                if (res.Code == 1) {
                    that.productTable.list = res.Data.Data;
                    that.productTable.total = res.Data.Count;
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);

                }
            })
        },
        selectItem(product) {
            if (this.formData.productId == product.Id) {
                return;
            }
            this.formData.shopId = product.ShopID;
            this.formData.productId = product.Id;
            this.getProductSku();
            $("#select_product").modal("hide");
        },
        getProductSku() {
            var that = this;
            $.post("/CustomActivity/GetProductSku?mallID=" + this.formData.mallId + "&productId=" + that.formData.productId, {}, function (res) {
                if (res.Code == 1) {
                    that.skuDto = res.Data;
                    that.initSkuData(res.Data)
                } else {
                    App.showTips("获取失败：" + res.Message, 1000);
                }
            })
        },
        changeRuleType(type) {
            this.ruleType = type;
            if (type == 1) {
                this.initWineBodyUpload();
            } else if (type == 2) {
                this.initWineRelishUpload();
            } else if (type == 4) {
                this.initWineWishUpload();
                this.initColorPicker("title_color", 0);
                this.initColorPicker("word_color", 1)
            }
        },
        addLabel(type) {
            this.formIndex = 0;
            this.editFormLabel = false;
            this.formType = type;
            this.winelabelForm.code = "";
            this.winelabelForm.name = "";
            this.winelabelForm.photo = "";
            this.winelabelForm.sort = type == 1 ? this.winelabel.length + 1 : this.winelabelback.length + 1;

            $("#add_wineLabel").modal("show");
            var that = this;
            that.$nextTick(() => {
                var w = type == 1 ? 240 : 300;
                var h = type == 1 ? 240 : 600;
                that.initUpload("form_label", -1, w, h, 2, "请上传240px*240px,2M以内的图片", 0, function (obj) {
                    that.winelabelForm.photo = obj.path;
                });
            });
        },
        saveLabelForm() {
            //数据校验 todo
            if (this.winelabelForm.code.length == 0 || this.winelabelForm.code.length > 20) {
                App.showTips("酒标编号限20个字符");
                return;
            }
            if (this.winelabelForm.name.length == 0 || this.winelabelForm.name.length > 8) {
                App.showTips("酒标编号限8个字符");
                return;
            }
            if (!this.winelabelForm.photo) {
                App.showTips("请上传图片");
                return;
            }
            var item = {
                id: 0,
                property1: this.winelabelForm.code,
                property2: this.winelabelForm.name,
                sort: this.winelabelForm.sort,
                photo1: this.winelabelForm.photo,
            };
            if (this.formType == 1) {
                if (this.editFormLabel) {
                    this.$set(this.winelabel, this.formIndex, item)
                    return;
                }
                this.winelabel.push(item);
            } else {
                if (this.editFormLabel) {
                    this.$set(this.winelabelback, this.formIndex, item)
                    return;
                }
                this.winelabelback.push(item);
            }
        },
        dellabel(type, index) {
            if (type == 1) {
                this.winelabel.splice(index, 1);
            } else {
                this.winelabelback.splice(index, 1);
            }
        },
        editLabe(type, index) {
            this.formType = type;
            this.editFormLabel = true;
            this.formIndex = index;
            this.winelabelForm.code = type == 1 ? this.winelabel[index].property1 : this.winelabelback[index].property1;
            this.winelabelForm.name = type == 1 ? this.winelabel[index].property2 : this.winelabelback[index].property2;
            this.winelabelForm.photo = type == 1 ? this.winelabel[index].photo1 : this.winelabelback[index].photo1;
            this.winelabelForm.sort = type == 1 ? this.winelabel[index].sort : this.winelabelback[index].sort;
            $("#add_wineLabel").modal("show");
            var that = this;
            that.$nextTick(() => {
                var w = type == 1 ? 240 : 300;
                var h = type == 1 ? 240 : 600;
                that.initUpload("form_label", -1, w, h, 2, "请上传" + w + "px*" + h + "px,2M以内的图片", 0, function (obj) {
                    that.winelabelForm.photo = obj.path;
                });
                if (that.winelabelForm.photo) {
                    that.setPhoto("form_label", that.winelabelForm.photo, w, h);
                }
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
        initWineBodyUpload() {
            var that = this;
            that.$nextTick(() => {
                that.initUpload("wine_body_head", -1, 200, 200, 2, "请上传200px*200px,2M以内的图片", i, function (obj) {
                    that.formData.wineBodyImg = obj.path;
                });
                that.setPhoto("wine_body_head", that.formData.wineBodyImg, 200, 200);
                for (var i = 0; i < that.winebody.length; i++) {
                    that.initUpload("wine_body" + i, -1, 200, 200, 2, "请上传200px*200px,2M以内的图片", i, function (obj) {
                        that.winebody[obj.i].photo1 = obj.path;
                    });
                    that.setPhoto("wine_body" + i, that.winebody[i].photo1, 200, 200);
                }
            });
        },
        initWineRelishUpload() {
            var that = this;
            that.$nextTick(() => {
                that.initUpload("wine_relishy_head", -1, 200, 200, 2, "请上传200px*200px,2M以内的图片", i, function (obj) {
                    that.formData.relishImg = obj.path;
                });
                that.setPhoto("wine_relishy_head", that.formData.relishImg, 200, 200);
                for (var i = 0; i < that.winerelish.length; i++) {
                    that.initUpload("wine_relish" + i, -1, 200, 200, 2, "请上传200px*200px,2M以内的图片", i, function (obj) {
                        that.winerelish[obj.i].photo1 = obj.path;
                    });
                    that.setPhoto("wine_relish" + i, that.winerelish[i].photo1, 200, 200);
                }
            });
        },
        initWineWishUpload() {
            var that = this;
            that.$nextTick(() => {
                for (var i = 0; i < 2; i++) {
                    that.initUpload("winewish" + i, -1, 600, 600, 2, "请上传600px*600px,2M以内的图片", i, function (obj) {
                        if (obj.i == 0) {
                            that.winewish.photo1 = obj.path;
                        } else {
                            that.winewish.photo2 = obj.path;
                        }
                    });
                    if (i == 0) {
                        that.setPhoto("winewish" + i, that.winewish.photo1, 600, 600);
                    }
                    if (i == 1) {
                        that.setPhoto("winewish" + i, that.winewish.photo2, 600, 600);
                    }
                }
            });
        },
        initColorPicker(id, index) {
            var that = this;
            that.$nextTick(() => {
                $('#' + id).colorpicker({
                    format: 'rgba'
                });
                $(that.$el).find('#' + id + ' .tmpl-background-color').on('change', function () {
                    that.winewish_color[index].color = $(that.$el).find('#' + id + " .tmpl-background-color").val()
                });
            });

        },
        getImg(val) {
            return GoodPhoto.getPhotoSrcByVal(val, 80, 80);
        },
        save() {
            this.formData.winebody = this.winebody;
            this.formData.winerelish = this.winerelish;
            this.formData.winelabel = this.winelabel;
            this.formData.winelabelback = this.winelabelback;
            this.formData.winewish = this.winewish;
            this.formData.wishcolor = this.winewish_color;
            this.formData.wishSize = this.winewish_size;
            this.formData.wishConfig = this.winewishcase;
            var that = this;
            $.post("/CustomActivity/SaveActivity?mallID=" + this.formData.mallId, this.formData, function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功")
                    setTimeout(function () {
                        window.location.href = "/CustomActivity/Index?mallID=" + that.formData.mallId;
                    }, 800)
                } else {
                    App.showTips("保存失败：" + res.Message, 1000);
                }
            })

        },
        getInfo() {
            var that = this;
            this.isEdit = true;
            $.post("/CustomActivity/GetInfo?mallID=" + this.formData.mallId, { mallId: this.formData.mallId, id: this.formData.id }, function (res) {
                if (res.Code == 1) {
                    that.initData(res.Data);
                    that.getProductSku();
                } else {
                    App.showTips("保存失败：" + res.Message, 1000);

                }
            })
        },
        initData(data) {
            var that = this;
            this.formData.shopId = data.ShopID;
            this.formData.productId = data.ProductID;
            this.formData.estimateTime = data.EstimateTime;
            this.formData.tips = data.Tips;
            this.formData.wineBodyDesc = data.WineBodyDesc;
            this.formData.afterSalePolicy = data.AfterSalePolicy;
            this.formData.isDeposit = data.IsDeposit;
            this.formData.isGift = data.IsGift;
            this.formData.wineBodyImg = data.WineBodyImg;
            this.formData.relishImg = data.RelishImg;
            this.formData.batchDesc = data.BatchDesc;
            $("#giftSwitch").bootstrapSwitch('state', data.IsGift)
            $("#depositSwitch").bootstrapSwitch('state', data.IsDeposit)
            for (var i = 0; i < data.ConfigList.length; i++) {
                var item = data.ConfigList[i];
                if (item.Type == 1) {
                    that.winebody.push({
                        id: item.ID,
                        propertyValueID: item.PropertyValueID,
                        propertyValueName: "",
                        property1: item.Property1,
                        property2: item.Property2,
                        property3: item.Property3,
                        property4: item.Property4 ||"liquor",
                        photo1: item.Photo1,
                    });
                } else if (item.Type == 2) {
                    that.winerelish.push({
                        id: item.ID,
                        propertyValueID: item.PropertyValueID,
                        propertyValueName: "",
                        property1: item.Property1,
                        property2: item.Property2,
                        photo1: item.Photo1,
                    });
                }
                else if (item.Type == 3) {

                    this.winelabel.push({
                        id: item.ID,
                        property1: item.Property1,
                        property2: item.Property2,
                        sort: item.Sort,
                        photo1: item.Photo1,
                    });
                }
                else if (item.Type == 4) {
                    this.winelabelback.push({
                        id: item.ID,
                        property1: item.Property1,
                        property2: item.Property2,
                        sort: item.Sort,
                        photo1: item.Photo1,
                    });
                }
                else if (item.Type == 5) {
                    this.winewish.id = item.ID;
                    this.winewish.property1 = item.Property1;
                    this.winewish.property2 = item.Property2;
                    this.winewish.photo1 = item.Photo1;
                    this.winewish.photo2 = item.Photo2;

                    for (var j = 0; j < item.ColorAttr.length; j++) {
                        for (var e = 0; e < this.winewish_color.length; e++) {
                            if (item.ColorAttr[j].Type == this.winewish_color[e].type) {
                                this.winewish_color[e].size = item.ColorAttr[j].Size;
                                this.winewish_color[e].limit = item.ColorAttr[j].Limit;
                                this.winewish_color[e].color = item.ColorAttr[j].Color;
                                break;
                            }
                        }
                    }
                    for (var j = 0; j < item.SizeAttr.length; j++) {
                        for (var e = 0; e < this.winewish_size.length; e++) {
                            if (item.SizeAttr[j].Type == this.winewish_size[e].type) {
                                this.winewish_size[e].height = item.SizeAttr[j].Height;
                                this.winewish_size[e].width = item.SizeAttr[j].Width;
                                this.winewish_size[e].top = item.SizeAttr[j].Top;
                                this.winewish_size[e].left = item.SizeAttr[j].Left;
                                break;
                            }
                        }
                    }
                }
            }
            if (!!data.CustomWishConfigList) {
                for (var i = 0; i < data.CustomWishConfigList.length; i++) {
                    var item = data.CustomWishConfigList[i];
                    this.winewishcase.push({ content: item.Content, id: item.ID });
                }
            }
        },
        initSkuData(data) {
            var that = this;
            that.changeRuleType(1);
            for (var i = 0; i < data.ProductProperty1.length; i++) {
                if (this.isEdit) {
                    for (var j = 0; j < that.winebody.length; j++) {
                        if (data.ProductProperty1[i].ID == that.winebody[j].propertyValueID) {
                            that.winebody[j].propertyValueName = data.ProductProperty1[i].Name;
                            break;
                        }
                    }
                } else {
                    that.winebody.push({
                        id: 0,
                        propertyValueID: data.ProductProperty1[i].ID,
                        propertyValueName: data.ProductProperty1[i].Name,
                        property1: "",
                        property2: "",
                        property3: 1,
                        property4: "liquor",
                        photo1: ""
                    });
                }

            }
            that.initWineBodyUpload();
            for (var i = 0; i < data.ProductProperty2.length; i++) {
                if (this.isEdit) {
                    for (var j = 0; j < that.winerelish.length; j++) {
                        if (data.ProductProperty2[i].ID == that.winerelish[j].propertyValueID) {
                            that.winerelish[j].propertyValueName = data.ProductProperty2[i].Name;
                            break;
                        }
                    }
                } else {
                    that.winerelish.push({
                        id: 0,
                        propertyValueID: data.ProductProperty2[i].ID,
                        propertyValueName: data.ProductProperty2[i].Name,
                        property1: "",
                        property2: "",
                        photo1: ""
                    })
                }
            }

        },
        saveSort() {
            if (this.sortForm.type == 1) {
                this.winelabel[this.sortForm.index].sort = this.sortForm.sort;
            } else {
                this.winelabelback[this.sortForm.index].sort = this.sortForm.sort;
            }
        },
        updSort(type, index, sort) {
            this.sortForm.index = index;
            this.sortForm.type = type;
            this.sortForm.sort = sort;
            $("#upd_sort").modal("show");
        },
        addWishCase() {
            this.winewishcase.push({ content: "" ,id:0});
        },
        delWishCase(index) {
            this.winewishcase.splice(index, 1);
        }


    }
})