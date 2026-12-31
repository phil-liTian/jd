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
            afterSalePolicy: "",
            isDeposit: false,
            isGift: false,
            winebody: [],//酒体
            winelabel: [],
            winelabelback: [],
            winewish: [],
            actType: 2,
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
        winelabel: [],//酒标
        winewishList: [],
        winelabelForm: {
            code: "",
            name: "",
            photo: "",
            sort: 1,
            skuId: ""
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
        titleFont: [],
        subtitleFont: [],
        subtitleFontSize: [],
        fontSizeObj: {},
       
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.id = id;
        this.titleFont = _titleFont;
        this.subtitleFont = _subtitleFont;
        this.subtitleFontSize = _subtitleFontSize;
        this.fontSizeObj = _fontSizeObj;
        var that = this;
        that.EditBtn = isEdit;
        that.formData.actType = parseInt(_actType);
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
        },
        addLabel(type, skuid, index) {
            this.formIndex = index;
            this.editFormLabel = false;
            this.formType = type;
            this.winelabelForm.code = "";
            this.winelabelForm.name = "";
            this.winelabelForm.photo = "";
            this.winelabelForm.skuId = skuid;
            this.winelabelForm.sort = 0;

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
                skuId: this.winelabelForm.skuId
            };
            if (this.formType == 1) {
                if (this.editFormLabel || this.winelabel[this.formIndex].label.length > 0) {

                    this.$set(this.winelabel[this.formIndex].label, 0, item)
                    return;
                }
                this.winelabel[this.formIndex].label.push(item);

            } else {
                if (this.editFormLabel || this.winelabel[this.formIndex].labelBack.length > 0) {
                    this.$set(this.winelabel[this.formIndex].labelBack, 0, item)
                    return;
                }
                this.winelabel[this.formIndex].labelBack.push(item);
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
            this.winelabelForm.code = type == 1 ? this.winelabel[index].label[0].property1 : this.winelabel[index].labelBack[0].property1;
            this.winelabelForm.name = type == 1 ? this.winelabel[index].label[0].property2 : this.winelabel[index].labelBack[0].property2;
            this.winelabelForm.photo = type == 1 ? this.winelabel[index].label[0].photo1 : this.winelabel[index].labelBack[0].photo1;
            this.winelabelForm.sort = type == 1 ? this.winelabel[index].label[0].sort : this.winelabel[index].labelBack[0].sort;
            this.winelabelForm.skuId = type == 1 ? this.winelabel[index].label[0].skuId : this.winelabel[index].labelBack[0].skuId;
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
        getImg(val) {
            return GoodPhoto.getPhotoSrcByVal(val, 80, 80);
        },
        save() {
            this.formData.winelabel = [];
            this.formData.winelabelback = [];
            this.formData.winewish = [];
            this.formData.winebody = this.winebody;
            for (var i = 0; i < this.winelabel.length; i++) {
                for (var j = 0; j < this.winelabel[i].label.length; j++) {
                    this.formData.winelabel.push(this.winelabel[i].label[j]);
                }
                for (var j = 0; j < this.winelabel[i].labelBack.length; j++) {
                    this.formData.winelabelback.push(this.winelabel[i].labelBack[j]);
                }
            }
            for (var e = 0; e < this.winewishList.length; e++) {
                this.formData.winewish.push({
                    id: this.winewishList[e].id,
                    skuId: this.winewishList[e].skuId,
                    title: this.winewishList[e].title.content,
                    TitleFont: this.winewishList[e].title.font,
                    subtitle: this.winewishList[e].subtitle.content,
                    SubTitleFont: this.winewishList[e].subtitle.font,
                    fontSize: this.winewishList[e].subtitle.fontSize,
                    photo1: this.winewishList[e].photo1,
                    photo2: this.winewishList[e].photo2,
                })
            }
            var that = this;
            $.post("/CustomActivity/SaveCreationAct?mallID=" + this.formData.mallId, this.formData, function (res) {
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
            $("#giftSwitch").bootstrapSwitch('state', data.IsGift)
            $("#depositSwitch").bootstrapSwitch('state', data.IsDeposit)

            for (var i = 0; i < data.ConfigList.length; i++) {
                var item = data.ConfigList[i];
                var wineLabel = this.getWineLabel(item.SkuID);
                if (!wineLabel && (item.Type == 3 || item.Type == 4)) {
                    wineLabel = {
                        skuId: item.SkuID,
                        skuName: "",
                        label: [],
                        labelBack: [],
                    };
                    this.winelabel.push(wineLabel);
                }

                //var winebody = this.getWineBody(item.PropertyValueID);
                //if (!winebody) {
                //    winebody = {
                //        id: 0,
                //        propertyValueID: item.PropertyValueID,
                //        propertyValueName: "",
                //        property1: "",
                //        property2: "",
                //        property3: 1,
                //        photo1: ""
                //    }
                //    this.winebody.push(winebody)
                //}

                if (item.Type == 1) {
                    that.winebody.push({
                        id: item.ID,
                        propertyValueID: item.PropertyValueID,
                        propertyValueName: "",
                        property1: item.Property1,
                        property2: item.Property2,
                        property3: item.Property3,
                        photo1: item.Photo1,
                    });
                } else
                    if (item.Type == 3) {

                        wineLabel.label.push({
                            id: item.ID,
                            skuId: item.SkuID,
                            property1: item.Property1,
                            property2: item.Property2,
                            propertyValueID: item.PropertyValueID,
                            sort: item.Sort,
                            photo1: item.Photo1,
                        });
                    }
                    else if (item.Type == 4) {
                        wineLabel.labelBack.push({
                            id: item.ID,
                            skuId: item.SkuID,
                            property1: item.Property1,
                            property2: item.Property2,
                            sort: item.Sort,
                            photo1: item.Photo1,
                        });
                    }
                    else if (item.Type == 5) {
                        var wish = {
                            id: item.ID,
                            skuId: item.SkuID,
                            skuName: "",
                            title: { content: item.Property1, font: "", },
                            subtitle: { content: item.Property2, font: "", fontSize: "" },
                            photo1: item.Photo1,
                            photo2: item.Photo2
                        };

                        for (var j = 0; j < item.ColorAttr.length; j++) {
                            if (item.ColorAttr[j].Type == 1) {
                                wish.title.font = item.ColorAttr[j].Font;

                            } else if (item.ColorAttr[j].Type == 2) {
                                wish.subtitle.font = item.ColorAttr[j].Font;
                                wish.subtitle.fontSize = item.ColorAttr[j].Size;
                            }
                        }

                        this.winewishList.push(wish);
                    }
            }
            this.changeRuleType(1);
        },
        getWineBody(propertyValueID) {
            for (var i = 0; i < this.winebody.length; i++) {
                if (this.winebody[i].propertyValueID == propertyValueID) {
                    return this.winebody[i];
                }
            }
            return null;
        },
        getWineLabel(skuID) {
            for (var i = 0; i < this.winelabel.length; i++) {
                if (this.winelabel[i].skuId == skuID) {
                    return this.winelabel[i];
                }
            }
            return null;
        },
        initSkuData(data) {
            var that = this;
            that.changeRuleType(1);

            if (!this.isEdit) {
                this.winebody = [];
                this.winelabel = [];
                this.winewishList = [];
            }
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
                        photo1: ""
                    });
                }

            }
            for (var i = 0; i < data.SkuList.length; i++) {
                if (this.isEdit) {
                    //for (var j = 0; j < this.winebody.length; j++) {
                    //    if (data.ProductProperty1[i].ID == that.winebody[j].propertyValueID) {
                    //        that.winebody[j].propertyValueName = data.ProductProperty1[i].Name;
                    //        break;
                    //    }
                    //}
                    for (var j = 0; j < this.winelabel.length; j++) {
                        if (this.winelabel[j].skuId == data.SkuList[i].PropertyValueIds) {
                            this.winelabel[j].skuName = data.SkuList[i].PropertyValueNames;
                            break;
                        }
                    }
                    for (var j = 0; j < this.winewishList.length; j++) {
                        if (this.winewishList[j].skuId == data.SkuList[i].PropertyValueIds) {
                            this.winewishList[j].skuName = data.SkuList[i].PropertyValueNames;
                            break;
                        }
                    }
                } else {
                    //this.winebody.push({
                    //    id: 0,
                    //    propertyValueID: data.ProductProperty1[i].ID,
                    //    propertyValueName: data.ProductProperty1[i].Name,
                    //    property1: "",
                    //    property2: "",
                    //    property3: 1,
                    //    photo1: ""
                    //});
                    this.winelabel.push({
                        skuId: data.SkuList[i].PropertyValueIds,
                        skuName: data.SkuList[i].PropertyValueNames,
                        label: [],
                        labelBack: []
                    });
                    this.winewishList.push({
                        skuId: data.SkuList[i].PropertyValueIds,
                        skuName: data.SkuList[i].PropertyValueNames,
                        title: { content: "", font: this.titleFont[0], },
                        subtitle: { content: "", font: this.subtitleFont[0], fontSize: this.subtitleFontSize[0].value },
                        photo1: "",
                        photo2: "",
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
        selectFont(font, index, type) {
            if (type == 1) {
                this.winewishList[index].title.font = font;
                this.winewishList[index].photo1 = "";
            } else if (type == 2) {
                this.winewishList[index].subtitle.font = font;
                this.winewishList[index].photo2 = "";
            }
        },
        selectFontSize(fs, index) {
            this.winewishList[index].subtitle.fontSize = fs;
            this.winewishList[index].photo2 = "";
        },
        titleChange(index, type) {
            if (type == 1) {
                this.winewishList[index].photo1 = "";
            } else if (type == 2) {
                this.winewishList[index].photo2 = "";
            }
        },
        //type == 2 是主标题 type ==3 是寄语
        getImage(type, text, year, fontType, fontSize, func) {
            text = text.replace(/\r/g, '').replace(/\n/g, '<br/>');
            var data = {
                type: type,
                text: encodeURIComponent(text),
                year: year,
                fontType: fontType,
                fontSize: fontSize
            }
            $.ajax({
                type: "POST",
                url: CBase_Url + "api/dawn/puppeteer/h5screenshot",
                data: {
                    url: CBase_Url + "a/view/shopping/showImg?data=" + encodeURIComponent(JSON.stringify(data)),
                    className: "part" + type
                },
                success: function (res) {

                    if (res.m != 1) {
                        App.showTips("生成失败");
                        return;
                    }
                    func(res.d)

                }, error: function () {
                    App.showTips("获取图片错误");
                }

            })
        },
        initImage(index, type) {
            var that = this;

            //寄语主题
            if (type == 1) {
                var wish = this.winewishList[index];
                var year = "";
                for (var i = 0; i < this.winebody.length; i++) {
                    var propertyValueId = wish.skuId.split(",")[0];
                    if (this.winebody[i].propertyValueID == propertyValueId) {
                        year = this.winebody[i].property2;
                        break;
                    }
                }
                if (!year) {
                    App.showTips("请先输入酒体");
                    return;
                }
                this.getImage(2, wish.title.content, year, wish.title.font, "", function (url) {
                    that.winewishList[index].photo1 = url;
                });
            } else {
                var wish = this.winewishList[index];
                this.getImage(3, wish.subtitle.content, "", wish.subtitle.font, this.fontSizeObj["S_" + wish.subtitle.fontSize], function (url) {
                    that.winewishList[index].photo2 = url;
                });
            }
        }
    }
})