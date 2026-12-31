var vm = new Vue({
    el: '#form1',
    data: {
        formData: {
            id: 0,
            mallId: 0,
            titleConfigID: 0,
            name: "",
            shopName: "",
            tempImg: "",
            initialUsedCount: "",
            sort: "0",
            labelType: 0,
            labelID: "",
            labelBackID: "",
            desc: "",
            labelImg: "",
            labelBackImg: "",
            defaultWish: "",
        },
        selectLabels: [],
        selectLabelBacks: [],
        isPosing: false,
        w: 750,
        h: 750,
        isEdit: true,
        editor: {},
        titleOperateAuth: false,
    },
    mounted() {
        this.formData.mallId = mallId;
        this.formData.id = id;
        this.titleOperateAuth = _titleOperateAuth;

        this.formData.titleConfigID = titleId;
        var that = this;
        if (that.formData.id == 0) {
            this.getLabelConfig();
            this.getLabelBackConfig();
        }


        that.$nextTick(() => {
            this.initUpload("form_label", 1, that.w, that.h, 2, "请上传750px*750px,2M以内的图片", 0, function (obj) {
                that.formData.tempImg = obj.path;
            });
            this.isEdit = isEdit;
            $('.select2label').select2('destroy').empty()
            $('.select2label').select2({
                placeholder: "请选择",
                closeOnSelect: true
            });

            $(".labelId").on("change", function () {
                var data = $(this).val();
                for (var i = 0; i < that.selectLabels.length; i++) {
                    if (that.selectLabels[i].ID == data) {
                        that.formData.labelID = data;
                        that.formData.labelImg = that.selectLabels[i].ImgUrl;
                    }
                }

            });

            $(".labelBackId").on("change", function () {
                var data = $(this).val();
                for (var i = 0; i < that.selectLabelBacks.length; i++) {
                    if (that.selectLabelBacks[i].ID == data) {
                        that.formData.labelBackID = data;
                        that.formData.labelBackImg = that.selectLabelBacks[i].ImgUrl;
                    }
                }
            });
            //that.editor.getSource()  
            that.editor = $('#Desc').xheditor({
                tools: 'skin1',
                loadCSS: "https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/xheditorResetSet.css",
                upImgUrl: "!https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            });

            if (that.formData.id > 0) {
                that.getInfo();
            }
        });

    },
    methods: {
        getLabelConfig() {
            var that = this;
            $.post("/CustomTitleConfig/GetLabelConfigs", { mallId: this.formData.mallId, titleConfigID: this.formData.titleConfigID }, function (res) {
                if (res.Code == 1) {
                    that.selectLabels = res.Data;

                    that.$nextTick(() => {
                        if (that.formData.labelID) {
                            //$(".labelId").val(that.formData.labelID).trigger("change")
                            that.initSelect2Data(that.formData.labelID, "labelId");
                        }
                    });
                } else {
                    App.showTips("获取失败私定商品失败：" + res.Message, 1000);

                }
            })
        },
        getLabelBackConfig() {
            var that = this;
            $.post("/CustomTitleConfig/GetLabelBackConfigs", { mallId: this.formData.mallId, titleConfigID: this.formData.titleConfigID }, function (res) {
                if (res.Code == 1) {
                    that.selectLabelBacks = res.Data;
                    that.$nextTick(() => {
                        if (that.formData.labelBackID) {
                            //$(".labelBackId").val(that.formData.labelBackID).trigger("change")
                            that.initSelect2Data(that.formData.labelBackID, "labelBackId");
                        }
                    });
                } else {
                    App.showTips("获取失败私定商品失败：" + res.Message, 1000);

                }
            })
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
        getImg(val, w = 80, h = 80) {
            return GoodPhoto.getPhotoSrcByVal(val, w, h);
        },
        save() {
            if (this.isPosing) {
                return;
            }
            var that = this;
            this.isPosing = true;
            this.formData.desc = that.editor.getSource();
            $.post("/CustomTitleConfig/TemplateSave", this.formData, function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功")
                    setTimeout(function () {
                        window.location.href = "/CustomTitleConfig/Template?mallID=" + that.formData.mallId + "&titleId=" + that.formData.titleConfigID;
                    }, 800)
                } else {
                    App.showTips("保存失败：" + res.Message, 1000);
                }
                that.isPosing = false;

            })

        },
        getInfo() {
            var that = this;
            $.post("/CustomTitleConfig/GetTemplateInfo", { mallId: this.formData.mallId, TempID: this.formData.id }, function (res) {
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
            this.formData.tempImg = data.TempImg;
            this.formData.initialUsedCount = data.InitialUsedCount;
            this.formData.sort = data.Sort;
            this.formData.labelType = data.LabelType;
            this.formData.labelID = data.LabelID;
            this.formData.desc = data.Desc;
            this.formData.defaultWish = data.DefaultWish;

            if (that.selectLabels.length > 0) {
                that.$nextTick(() => {
                    that.initSelect2Data(data.LabelID, "labelId");
                });
            }

            this.formData.labelBackID = data.LabelBackID;
            if (that.selectLabels.length > 0) {
                that.$nextTick(() => {
                    that.initSelect2Data(data.LabelBackID, "labelBackId");
                });
            }

            that.$nextTick(() => {
                that.editor.setSource(that.formData.desc);
            });


            if (that.formData.tempImg) {
                that.setPhoto("form_label", that.formData.tempImg, this.w, this.h);
            }
            this.getLabelConfig();
            this.getLabelBackConfig();

        },
        initSelect2Data(labelID, cls) {
            //$('.' + cls).select2('destroy').empty()
            //$('.' + cls).select2({
            //    placeholder: "请选择",
            //    closeOnSelect: true
            //});
            $("." + cls).val(labelID).trigger("change")
        }

    }
})