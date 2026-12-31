//(function($){
/*
@ paper : 纸模型
@ scale : 盒子比例
@ setText : 是否输入文字
@ setLogo : 是否上传logo
@ setBg : 是否上传背景
*/
var config = {
    paper: [
        {
            name: 'A4',
            unit: 'mm',
            scale: { w: 210, h: 297 },
            QRscale: { w: 28, h: 28 },
            LOGOscale: { w: 28, h: 10 },
            TEXTscale: { w: 35, h: 15 },
            times: 1.3,
            templateTimes: 5,
            bl: 11.8,
            template: [
                {
                    name: '模板一', scale: { w: 50, h: 70, s: 3 },
                    QRtop: 14,
                    TEXTtop: 47,
                    type: [
                        { setText: true, setLogo: false, setBg: false }
                    ],
                },
                {
                    name: '模板二', scale: { w: 50, h: 90, s: 3 },
                    LOGOtop: 10,
                    QRtop: 30,
                    TEXTtop: 67,
                    BGurl: 'tem3.png',
                    DGurl: 'tem3_demo.png',
                    type: [
                        { setText: true, setLogo: true, setBg: false },
                        { setText: false, setLogo: false, setBg: true }
                    ],
                },
                {
                    name: '模板三', scale: { w: 68, h: 140, s: 3 },
                    QRtop: 36.6,
                    BGurl: 'tem4.png',
                    DGurl: 'tem4_demo.png',
                    type: [
                        { setText: false, setLogo: false, setBg: true }
                    ],
                }
            ]
        }
    ],
    // path: '../../../assets/img/owner/',
    path: '/a/mp/assets/img/owner/',
    selected: null,
    setTextTip: '不超过30字，居中显示',
    option: null,
    json: {
        setText: null,
        setLogo: null,
        setBg: null
    }
};

var tools = {
    paper: config.paper[0], //暂时不考虑不同类型的纸
    init: function () {//初始化
        this.getTemplate();
        var stage1After = $('#print-stage1After'),
            stage2After = $('#print-stage2After'),
            stage3After = $('#print-stage3After'),
            tab = $('.print-tab'),
            content = $('.print-content'),
            className = 'active',
            that = this;

        $('.print-stage1').on('click', ' .print-templateContent', function () {
            $('.print-stage1 .print-templateContent').removeClass(className);
            $(this).addClass(className);
            config.selected = $(this).attr('data-count');
            stage1After.addClass(className);
        });

        $('.print-stage2').on('click', ' .print-templateContent', function () {
            $('.print-stage2 .print-templateContent').removeClass(className);
            $(this).addClass(className);
            config.option = $(this).attr('data-count');
            stage2After.addClass(className);
        });

        stage1After.click(function () {//选择纸张样式 下一步
            if ($(this).hasClass('active')) {
                tab.removeClass(className).eq(1).addClass(className);
                content.hide().eq(1).show();
                that.getTemplateDetail('.print-stage2');
            }
        });

        $('#print-stage2Before').click(function () {//选择模版 上一步
            tab.removeClass(className).eq(0).addClass(className);
            content.hide().eq(0).show();
        });

        stage2After.click(function () {//选择模版 下一步
            if ($(this).hasClass('active')) {
                tab.removeClass(className).eq(2).addClass(className);
                content.hide().eq(2).show();
                that.getTemplateDetail('.print-stage3', config.option);
                //that.imageInit();
            }
        });

        $('#print-stage3Before').click(function () {//设置模板内容 上一步
            tab.removeClass(className).eq(1).addClass(className);
            content.hide().eq(1).show();
            config.json = { setText: null, setLogo: null, setBg: null };
            that.submitCheck();
        });

        $('.print-stage3').on('focus', ' .setText textarea', function () {
            $(this).css('display', 'block');
        }).on('blur', ' .setText textarea', function () {
            var val = $.trim($(this).val());
            $(this).next().text(val || config.setTextTip);
            $(this).val(val);
            $(this).css('display', '');
            config.json.setText = val || null;
            that.submitCheck();
        });

        $('#print-template').click(function () {//预览

            if (config.paper[0].template[config.selected].type[config.option].setText && config.json.setText == null) { alert("请输入文本内容"); return false; }
            if (config.paper[0].template[config.selected].type[config.option].setLogo && config.json.setLogo == null) { alert("请选择Logo"); return false; }
            if (config.paper[0].template[config.selected].type[config.option].setBg && config.json.setBg == null) { alert("请选择背景图片"); return false; }

            $('body').addClass('showTemplate');
            that.setTemplate();
        });

        $('#template').on('click', ' #template_close,#template_mask', function () {//关闭预览
            $('body').removeClass('showTemplate');
        });

        $('#print-submit').click(function () {//提交
            if ($(this).hasClass('active')) {
                if (config.paper[0].template[config.selected].type[config.option].setText && config.json.setText == null) { alert("请输入文本内容"); return false; }
                if (config.paper[0].template[config.selected].type[config.option].setLogo && config.json.setLogo == null) { alert("请选择Logo"); return false; }
                if (config.paper[0].template[config.selected].type[config.option].setBg && config.json.setBg == null) { alert("请选择背景图片"); return false; }

                that.btnSubmit();
            }
        });

        $('#print-modify').click(function () {
            if ($(this).hasClass('active')) {
                if (config.paper[0].template[config.selected].type[config.option].setText && config.json.setText == null) { alert("请输入文本内容"); return false; }
                if (config.paper[0].template[config.selected].type[config.option].setLogo && config.json.setLogo == null) { alert("请选择Logo"); return false; }
                if (config.paper[0].template[config.selected].type[config.option].setBg && config.json.setBg == null) { alert("请选择背景图片"); return false; }
                that.btnSubmit();
            }
        });
    },
    getTemplate: function () {//获取纸张模板
        for (var key in this.paper.template) {
            var boxW = this.paper.scale.w,
                boxH = this.paper.scale.h,
                unit = this.paper.unit,
                times = this.paper.times,
                inBoxW = this.paper.template[key].scale.w,
                inBoxH = this.paper.template[key].scale.h,
                inBoxS = this.paper.template[key].scale.s,
                width = inBoxW / boxW * 100,
                height = inBoxH / boxH * 100,
                mr = inBoxS / boxW * 100,
                mb = inBoxS / boxH * 100,
                xLen = parseInt((boxW + 3) / inBoxW, 10),
                yLen = parseInt((boxH + 3) / inBoxH, 10),
                str = '<div class="print-template">' +
                    '<div class="print-templateTitle">' + inBoxW + '*' + inBoxH + unit + '</div>' +
                    '<div class="print-templateContent" data-count="' + key + '">' +
                    '<div style="display:inline-block;width:' + boxW * times + 'px;height:' + boxH * times + 'px;">';
            for (var i = 0, len = xLen * yLen; i < len; i++) {
                str += '<div style="width:' + width + '%;height:' + height + '%;' + ((i + 1) % xLen == 0 ? 'margin:0 0 ' + mb + '% 0;' : 'margin:0 ' + mr + '% ' + mb + '% 0;') + '"></div>';
            }
            str += '</div></div></div>';
            $('.print-stage1').append(str)
        }
    },
    getTemplateDetail: function (stageName, option) {
        console.log('getTemplateDetail===');
        
        $(stageName).html('')
        var QRscale = this.paper.QRscale,
            LOGOscale = this.paper.LOGOscale,
            TEXTscale = this.paper.TEXTscale,
            templateTimes = this.paper.templateTimes,
            unit = this.paper.unit,
            template = this.paper.template[config.selected],
            type = template.type,
            inBoxW = template.scale.w,
            inBoxH = template.scale.h,
            QRtop = template.QRtop,
            QRwidth = QRscale.w / inBoxW * 100,
            QRheight = QRscale.h / inBoxH * 100,
            LOGOtop = template.LOGOtop,
            LOGOwidth = LOGOscale.w / inBoxW * 100,
            LOGOheight = LOGOscale.h / inBoxH * 100,
            TEXTtop = template.TEXTtop,
            TEXTwidth = TEXTscale.w / inBoxW * 100,
            TEXTheight = TEXTscale.h / inBoxH * 100,
            str = '';
        if (option) { type = [type[option]]; }
        //#uploadifive-setBg,#uploadifive-setLogo
        for (var key in type) {
            str += '<div class="print-template">' +
                '<div class="print-templateTitle">' + inBoxW + '*' + inBoxH + unit + '</div>' +
                '<div class="print-templateContent ' + (!option && type.length == 1 ? 'active' : '') + ' ' + (option ? 'setObject' : '') + '" data-count="' + key + '">' +
                '<div class="setBg" style="display:inline-block;width:' + inBoxW * templateTimes + 'px;height:' + inBoxH * templateTimes + 'px;' + (type[key].setBg ? ('background:url(' + ((config.json.setBg == null ? '' : App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(config.json.setBg, 850, 1)) || config.path + template.BGurl) + ');background-size: 100% 100%;') : '') + '">' +
                '<div style="position:absolute;top:' + QRtop / inBoxH * 100 + '%;left:50%;width:' + QRwidth + '%;height:' + QRheight + '%;margin-left:-' + QRwidth / 2 + '%;"><img src="' + config.path + 'qr.png" width="100%" alt="" /></div>';
            if (type[key].setText) {
                str += '<div class="setText" style="position:absolute;top:' + TEXTtop / inBoxH * 100 + '%;left:50%;width:' + TEXTwidth + '%;height:' + TEXTheight + '%;margin-left:-' + TEXTwidth / 2 + '%">' +
                    '<textarea name="" id="" cols="3" rows="10" maxlength="30" placeholder="点击录入文本">' + (config.json.setText ? config.json.setText : '') + '</textarea>' +
                    '<span>' + (config.json.setText ? config.json.setText : config.setTextTip) + '</span></div>';
            }
            if (type[key].setLogo) {
                console.log('config.path', config.path);
                
                str += '<div class="setLogo" style="position:absolute;top:' + LOGOtop / inBoxH * 100 + '%;left:50%;width:' + LOGOwidth + '%;height:' + LOGOheight + '%;margin-left:-' + LOGOwidth / 2 + '%;">' +
                    (option ? '<input type="file" id="setLogo" name="setLogo" class="" accept="image/*">' : '') +
                    '<img src="' + (config.json.setLogo ? App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(config.json.setLogo, 850, 1) : config.path + 'logo.png') + '" width="100%" height="100%" alt="" />' +
                    '</div>';
            }
            if (option && type[key].setBg) { str += '<input type="file" id="setBg" name="setBg" class="" accept="image/*">'; }
            str += '</div></div></div>';
        }

        if (option) {
            str += '<div class="templateTimes-tip">' +
                '<h3>设置模板内容规则</h3>' +
                '<h4>二维码</h4>' +
                '<p>二维码系统自动生成，无需上传</p>' +
                '<p>二维码比例：<span class="theme">' + this.changePx(QRscale.w) + 'px * ' + this.changePx(QRscale.h) + 'px</span>，二维码坐标：<span class="theme"> X ：居中 , Y ：' + this.changePx(template.QRtop) + 'px</span></p>';
            if (type[key].setText) {
                str += '<h4>输入文本内容</h4>' +
                    '<p>在左侧文本框区域，输入文字</p>' +
                    '<p>文本内容：<span class="theme">不超过30字，居中显示</span>，文本区域：<span class="theme">' + this.changePx(TEXTscale.w) + 'px * ' + this.changePx(TEXTscale.h) + 'px</span>，文本坐标：<span class="theme"> X ：居中 , Y ：' + this.changePx(template.TEXTtop) + 'px</span></p>';
            }
            if (type[key].setLogo) {
                str += '<h4>上传图片</h4>' +
                    '<p>在左侧灰色区域，点击上传图片</p>' +
                    '<p>图片比例：<span class="theme">' + this.changePx(LOGOscale.w) + 'px * ' + this.changePx(LOGOscale.h) + 'px</span>，图片坐标：<span class="theme"> X ：居中 , Y ：' + this.changePx(template.LOGOtop) + 'px</span></p>' +
                    '<p><a href="' + config.path + 'logo.png" target="_blank">点击下载模板</a></p>';
            }
            if (type[key].setBg) {
                str += '<h4>上传图片</h4>' +
                    '<p>在左侧除二维码以外的区域，可点击上传图片</p>' +
                    '<p>图片比例：<span class="theme">' + this.changePx(inBoxW) + 'px * ' + this.changePx(inBoxH) + 'px</span></p>' +
                    '<p><a href="' + config.path + template.DGurl + '" target="_blank">点击下载模板</a></p>';
            }
            str += '</div>';
        }

        $(stageName).append(str);
        if (!option && type.length == 1) {
            $('#print-stage2After').addClass('active');
            config.option = '0';
        }
        if (option) { this.imageInit(); }
    },
    setTemplate: function () {//添加预览效果
        var selected = config.selected,
            option = config.option,
            json = config.json,
            boxW = this.paper.scale.w,
            boxH = this.paper.scale.h,
            unit = this.paper.unit,
            times = this.paper.times,
            inBoxW = this.paper.template[selected].scale.w,
            inBoxH = this.paper.template[selected].scale.h,
            inBoxS = this.paper.template[selected].scale.s,
            width = inBoxW / boxW * 100,
            height = inBoxH / boxH * 100,
            mr = inBoxS / boxW * 100,
            mb = inBoxS / boxH * 100,
            xLen = parseInt((boxW + 3) / inBoxW, 10),
            yLen = parseInt((boxH + 3) / inBoxH, 10),

            QRscale = this.paper.QRscale,
            LOGOscale = this.paper.LOGOscale,
            TEXTscale = this.paper.TEXTscale,
            template = this.paper.template[selected],
            type = template.type[option],
            QRtop = template.QRtop,
            LOGOtop = template.LOGOtop,
            TEXTtop = template.TEXTtop,
            str = '<div style="position:relative;z-index:2;width:' + (boxW + inBoxS) + unit + ';height:' + (boxH + inBoxS) + unit + ';font-family:\'Microsoft Yahei\',Arial,sans-serif;font-size:12px;text-align:center;margin: 0 auto;background: #fff;">';

        for (var i = 0, len = xLen * yLen; i < len; i++) {
            str += '<div style="float:left;position:relative;width:' + inBoxW + unit + ';height:' + inBoxH + unit + ';' + (type.setBg ? 'background:url(' + (App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(config.json.setBg, 850, 1)) + ');background-size:100% 100%;' : '') + '">' +
                (type.setLogo ? '<div style="position:absolute;top:' + LOGOtop + unit + ';left:50%;width:' + LOGOscale.w + unit + ';height:' + LOGOscale.h + unit + ';margin-left:-' + LOGOscale.w / 2 + unit + ';"><img src="' + (App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(config.json.setLogo, 850, 1)) + '" width="100%" height="100%" alt="" /></div>' : '') +
                '<div style="position:absolute;top:' + QRtop + unit + ';left:50%;width:' + QRscale.w + unit + ';height:' + QRscale.h + unit + ';margin-left:-' + QRscale.w / 2 + unit + ';"><img src="' + config.path + 'qr.png" width="100%" alt="" /></div>' +
                (type.setText ? '<div style="position:absolute;top:' + TEXTtop + unit + ';left:50%;width:' + TEXTscale.w + unit + ';height:' + TEXTscale.h + unit + ';margin-left:-' + TEXTscale.w / 2 + unit + ';word-break: break-all;">' + config.json.setText + '</div>' : '') +
                '<div style="position:absolute;bottom:1%;left:50%;width: 120%;margin-left: -60%;transform: scale(0.8);">投放名称_12345678901</div>' +
                '</div>' +
                '<div style="float:left;position:relative;width:' + inBoxS + unit + ';height:' + (inBoxH + inBoxS) + unit + ';text-align:center;"><div style="display:inline-block;width:0;height:100%;border-right:1px dashed #f1f1f1;"></div></div>' +
                ((i + 1) % xLen == 0 ? '<div style="float:left;position:relative;width:100%;height:' + inBoxS + unit + ';margin-top:-' + inBoxS + unit + ';font-size:0;line-height:' + inBoxS + unit + ';"><div style="display:inline-block;width:100%;height:0;border-bottom:1px dashed #f1f1f1;"></div></div>' : '');
        }
        str += '<i class="glyphicon glyphicon-remove" id="template_close"></i></div><div id="template_mask"></div>';
        $('#template').html(str);
    },
    changePx: function (n) {
        var str = n * this.paper.bl + ''; if (str.indexOf('.') !== -1) { str = parseInt(str, 10) + 1; } return str;
    },
    submitCheck: function () {//提交数据验证
        var errorCount = 0;
        //if (config.paper[0].template[config.selected].type[config.option].setText && config.json.setText == null) { alert("请输入文本内容"); }
        //if (config.paper[0].template[config.selected].type[config.option].setLogo && config.json.setLogo == null) { alert("请选择Logo"); }
        //if (config.paper[0].template[config.selected].type[config.option].setBg && config.json.setBg == null) { alert("请选择背景图片"); }
        //if (errorCount == 0) {
        //    $('#print-submit,#print-template,#print-modify').addClass('active');
        //} else {
        //    $('#print-submit,#print-template,#print-modify').removeClass('active');
        //}
    },
    btnSubmit: function () {
        var form = $(".print-wrapper");
        App.blockUI(form, false);
        if (form.validate().form) {
            var _LogTop = 0;
            var _TEXTtop = 0;
            if (!config.paper[0].template[config.selected].LOGOtop) { _LogTop = 0; } else { _LogTop = config.paper[0].template[config.selected].LOGOtop; }
            if (!config.paper[0].template[config.selected].TEXTtop) { _TEXTtop = 0; } else { _TEXTtop = config.paper[0].template[config.selected].TEXTtop; }
            var formData = {
                TempWH: { Width: config.paper[0].template[config.selected].scale.w, Height: config.paper[0].template[config.selected].scale.h },
                Background: config.json.setBg,
                PageSelected: config.selected,
                TempSelected: config.option,
                QRTop: config.paper[0].template[config.selected].QRtop,
                LogTop: _LogTop,
                TEXTtop: _TEXTtop,
                ImgList: config.json.setLogo,
                DescList: config.json.setText
            }

            var postData = {
                id: $("#hidID").val(),
                strform: JSON.stringify(formData)
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/api/mp/PQRTCode/PostSetTemp",
                success: function (res) {
                    App.unblockUI(form);
                    if (res.m === 1) {
                        window.location.href = '/a/mp/PQR/PQRTCode/List?groupID=1&mallid=' + $("#hidMallID").val();
                    }
                    //alert(res.success);
                },
                error: function (res) {
                    App.unblockUI(form);
                }
            });
        }
    },
    imageInit: function () {
        var that = this;
        $('.print-stage3 input[type="file"]').each(function () {
            var isId = $(this).attr('id');
            App.uploadifive(isId, "", 56, 25, isId, App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.err == '') {
                        //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            if (config.selected == "1") {
                                if (config.option == "0") {
                                    if (pw != 331 || ph != 118) {
                                        App.showTips("请上传331像素*118像素的logo");
                                        return false;
                                    }
                                } else {
                                    if (pw != 590 || ph != 1062) {
                                        App.showTips("请上传宽为590*1062像素的背景图片");
                                        return false;
                                    }
                                }
                            } else if (config.selected == "2") {
                                if (pw != 803 || ph != 1652) {
                                    App.showTips("请上传宽为803*1652像素的背景图片");
                                    return false;
                                }
                            }
                            var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 850, 1);
                            //$("#imgImg").attr("src", src);
                            //$("#Img").val(App.img_folder + "/" + resJSON.filePath);
                            if (isId == 'setBg') {
                                $('.print-stage3 .' + isId).css({ 'background-image': 'url(' + src + ')', 'background-size': '100% 100%' });
                            } else {
                                $('.print-stage3 .' + isId + ' img').attr('src', src);
                            }

                            config.json[isId] = App.img_folder + "/" + resJSON.filePath;
                            that.submitCheck();
                        });
                    }
                    else {
                        App.showTips(resJSON.e || resJSON.d.msg);
                    }
                }
            });
        });




    }
};


//})(window.jQuery);