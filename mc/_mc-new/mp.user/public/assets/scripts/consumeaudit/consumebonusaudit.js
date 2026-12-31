var Recognition = {
    init: function (res) {
        var _this = this;
        var pos = [];
    },
    //   借助canvas 渲染
    createCanvas: function (src, cb) {
        //   商场没有开启AI功能
        if (!this.open) {
            return cb(src, 0);
        }

        // 面板
        this.panel();

        var _this = this;
        var canvas = document.createElement("canvas");
        var ctx = canvas.getContext("2d");
        var pic = new Image();
        pic.setAttribute("crossOrigin", "anonymous"); // works for me
        var d = this.pos;
        pic.onload = function (e) {
            _this.transform(canvas, ctx, pic, _this.image_angle)
            ctx.drawImage(pic, 0, 0);
            ctx.restore();

            d.forEach(function (item, idx) {
                _this.rect(item, ctx, idx);
            });

            cb(canvas.toDataURL(), _this.image_angle);
        };
        pic.src = src;
    },
    transform: function (canvas, ctx, pic, angel) {
        if (angel === 0) {
            canvas.width = pic.width;
            canvas.height = pic.height;
            ctx.save();
            ctx.rotate(angel * Math.PI / 180)
        } else if (angel === 90) {
            canvas.width = pic.height;
            canvas.height = pic.width;
            ctx.save();
            ctx.rotate(angel * Math.PI / 180)
            ctx.translate(0, -pic.height)
        } else if (angel === 180) {
            canvas.width = pic.width;
            canvas.height = pic.height;
            ctx.save();
            ctx.rotate(angel * Math.PI / 180)
            ctx.translate(-pic.width, -pic.height)
        } else if (angel === 270) {
            canvas.width = pic.height;
            canvas.height = pic.width;
            ctx.save();
            ctx.rotate(angel * Math.PI / 180)
            ctx.translate(-pic.width, 0)
        }
    },
    onclickAct: function (index) {
        var ocr = ocrList[index];
        if (ocr != undefined && ocr != null) {
            window.Recognition.act(ocr.Value, ocr.Key, ocr.Confidence * 100, ocr.Code, ocr.RefID);
        }
    }
};
function map_core(opt) {
    var opts = this.opts = $.extend({}, this.defaults, opt);
    this.$box = opts.box;
    // 放缩初始化
    this.multitouch();
}
map_core.prototype = {
    defaults: {
        scale: 1,
        maxScale: 3,
        mapGap: 0.5 // 地图移动区域边距全屏80%
    },
    init: function (str_svg) {
        // 生成svg及初始化
        this.createSvg(str_svg);
    },
    createSvg: function (str_svg) {
        this.vp = this.$box.find('img');
        // svg体系宽高
        this.vb_w = this.vp.width();
        this.vb_h = this.vp.height();
        this.r_w = 1 / 2;
        this.r_h = 1 / 2;

        this.getLevel();
    },
    // 计算比率
    getLevel: function () {
        var box_w = this.box_w = this.$box.width(),
            box_h = this.box_h = this.$box.height();
        var widthLevel = box_w / this.vb_w;
        var heightLevel = box_h / this.vb_h;
        // ratio初始值是满屏时比例
        this.ratio = this.scale = this.last_scale = Math.min(widthLevel, heightLevel);
        this.ro = this.last_ro = 0;
        // 四周空间
        this.mapGap_w = this.opts.mapGap * this.box_w;
        this.mapGap_h = this.opts.mapGap * this.box_h;
    },
    // 使x,y坐标点 在scale级上居中
    getPointCenter: function (scale, ro, x, y) {
        // 先找到视图中心点,然后比对x|y 差值,再加上svg最后一次定位
        //this.r_w = 1 / 2;
        //this.r_h = 1 / 2;
        var c = this.getViewPortCenter(), scale = scale || this.ratio;
        var ro = ro == undefined ? this.ro : ro

        var disX = c.x - x || 0,
            disY = c.y - y || 0,
            getPos = this.getPosTransform(scale),
            posX = getPos.x + disX * scale,
            posY = getPos.y + disY * scale;
        // 旋转后的 原点坐标
        var res = this.getRoXY(ro, posX, posY);
        this.map_show(scale, res.x, res.y, 'transformend', ro);
    },
    // 视口中心点
    getViewPortCenter: function () {
        // 视口中心点的左侧占比*总长度 等于 视口中心x,y
        return {
            x: this.vb_w * this.r_w,
            y: this.vb_h * this.r_h
        }
    },
    // 获取位移, 以容器为中心点,放大后左半边的位移等于(中心点坐标-放大后左边大小)
    getPosTransform: function (scale) {
        var w = this.vb_w, h = this.vb_h;
        return {
            x: (this.box_w / 2 - w * this.r_w * scale),
            y: (this.box_h / 2 - h * this.r_h * scale)
        }
    },
    // 平移放缩地图展示
    map_show: function (scale, posX, posY, type, ro) {
        var radian = (Math.PI / 180) * ro,
            cos = Math.cos(radian),
            sin = Math.sin(radian),
            r_bound = 0, l_bound = 0,
            t_bound = 0, b_bound = 0,
            box_h = this.box_h,
            box_w = this.box_w,
            box_h1 = this.vb_h,
            box_w1 = this.vb_w,
            mapGap_w = this.mapGap_w,
            mapGap_h = this.mapGap_h,
            _res, _res_l, _res_t,
            diff_x, diff_y;

        if (scale < this.ratio) {
            scale = this.ratio;
        }
        if (scale > this.opts.maxScale) {
            scale = this.opts.maxScale
        }
        this.ro = ro;
        this.scale = scale;
        // 放缩,移动停止时,记录最后一次数据
        if (type == "dragend" || type == "transformend") {
            // 边际值算法,以左上角为原点(0,0)
            // 左上角
            // 地图尽可能往右下角拖拽的极值 xy(正值)
            t_bound = mapGap_h;
            l_bound = mapGap_w;
            //  右下角
            // 地图尽可能往左上角拖拽的极值 xy(负值)
            // 先使svg右侧贴地图左边，然后再往右移动露出gap空间
            b_bound = -box_h1 * scale + (box_h - mapGap_h);
            r_bound = -box_w1 * scale + (box_w - mapGap_w);

            // 变形后的 左上角坐标
            _res = this.vp.position();
            _res_l = _res.left;
            _res_t = _res.top;
            // 原始左上角 与 变形后的左上角之间diff
            diff_x = posX - _res_l;
            diff_y = posY - _res_t;

            // 右边拖动达到最小值, 禁止再往右(posX 控制在极值处，极值减去diff 等于真实的左上角)
            if (_res_l < r_bound) {
                posX = r_bound + diff_x;
            }
            if (_res_t < b_bound) {
                posY = b_bound + diff_y;
            }
            if (_res_l > l_bound) {
                posX = l_bound + diff_x;
            }
            if (_res_t > t_bound) {
                posY = t_bound + diff_y;
            }
            // 最后原点坐标
            this.lastPosX = posX;
            this.lastPosY = posY;
            // r_w,r_h 以视口中心点为基点,计算左侧占比
            var r = this.getPosRatio(scale, posX, posY);
            this.r_w = r.r_w;
            this.r_h = r.r_h;
            //console.log(r)
        }
        if (type == "transformend") {
            this.last_scale = scale;
            this.last_ro = ro;
        }
        // 实时原点坐标
        this.posX = posX;
        this.posY = posY;

        var matrix = 'matrix(' + scale * cos + ',' + scale * sin + ',' + (-scale * sin) + ',' + scale * cos + ',' + posX + ',' + posY + ')'
        this.vp[0].style.webkitTransform = matrix;

        $(window).trigger('transform', [type, this]);
    },
    // 获取位移比率,以容器中心点为基点,放大后左半边的占比(中心点+左位移 除以总大小)
    getPosRatio: function (scale, x, y) {
        // 反转化，获取真实比例
        var res = this.getRoXY(-this.ro, x, y);
        posX = res.x;
        posY = res.y;
        return {
            r_w: (this.box_w / 2 - posX) / (this.vb_w * scale),
            r_h: (this.box_h / 2 - posY) / (this.vb_h * scale)
        }
    },
    // 根据铺位id或x,y,计算基于视口(0,0)的x,y
    id_calcPos: function () {
        var $area, _ref, x, y, scale = this.scale, arg = arguments;
        if (arg.length > 1) {
            x = arg[0] * scale + this.posX;
            y = arg[1] * scale + this.posY;
        } else if (arg.length == 1) {
            $area = $('#' + arg[0]);
            _ref = this.getAreaCenter($area);
            x = _ref.x * scale + this.posX;
            y = _ref.y * scale + this.posY;
        }
        return { x: x, y: y }
    },
    // 放缩svg
    multitouch: function () {
        var _this = this;
        if (this.hammertime) { return }
        var hammertime = this.hammertime = Hammer(this.$box[0], {
            transform_always_block: true,
            transform_min_scale: 1,
            drag_block_horizontal: true,
            drag_block_vertical: true,
            drag_min_distance: 0
        });

        hammertime.on('drag dragstart dragend transformstart transform transformend', function (ev) {
            manageMultitouch(ev);
        })
        function manageMultitouch(ev) {
            var posX = _this.posX, posY = _this.posY, ro = _this.ro;
            switch (ev.type) {
                //缩放中
                case 'transform':
                    _this.scale = Math.max(_this.ratio, Math.min(_this.last_scale * ev.gesture.scale, _this.opts.maxScale));
                    ro = _this.last_ro + ev.gesture.rotation;
                    //以容器为中心点,放大后左半边的位移等于(中心点坐标-放大后左边大小)
                    var getPos = _this.getPosTransform(_this.scale);
                    // 旋转后的原点
                    var res = _this.getRoXY(ro, getPos.x, getPos.y);
                    posX = res.x;
                    posY = res.y;
                    break;
                case 'drag':
                    posX = ev.gesture.deltaX + _this.lastPosX;
                    posY = ev.gesture.deltaY + _this.lastPosY;
                    break;
            }
            // 展示地图
            _this.map_show(_this.scale, posX, posY, ev.type, ro);
        }
    },
    // 旋转
    getRoXY: function (ro, posX, posY) {
        // 根据角度转化弧度来计算 cos sin
        var radian = (Math.PI / 180) * ro;
        var cos = Math.cos(radian);
        var sin = Math.sin(radian);
        var x0 = this.box_w / 2;
        var y0 = this.box_h / 2;
        var x1 = posX;
        var y1 = posY;
        var x2 = (x1 - x0) * cos - (y1 - y0) * sin + x0;
        var y2 = (x1 - x0) * sin + (y1 - y0) * cos + y0;
        return { x: x2, y: y2 }
    }
}
var Edit = function () {
    var form = $('#formInfo');
    var isSubmit = true;
    var indexNum = 100;
    
    // 加载审核数据
    var loadAuditData = function(taskID, taskDetailID) {
        var pageContent = $('#formInfo').closest('.portlet');
        App.blockUI(pageContent, false);
        
        MpService.ConsumeAudit.getAuditPage({ taskID: taskID, mallID: $('#MallID').val() }).then(function(res) {
            App.unblockUI(pageContent);
            if (res.Code === 1 && res.Data) {
                var task = res.Data || {};
                
                // 设置隐藏字段
                $('#TID').val(task.ID || '');
                $('#TaskDetailID').val(taskDetail.ID || '');
                
                // 显示任务信息
                $('#displayTaskID').text(task.ID || '-');
                $('#displayTaskName').text(task.Name || '-');
                
                // 显示消费信息
                $('#displayCardNo').text(taskDetail.CardNo || '-');
                $('#displayAmount').text(taskDetail.Amount || '-');
                $('#displayTradeTime').text(taskDetail.TradeTime || '-');
                $('#displayShopName').text(taskDetail.ShopName || '-');
                
                // 设置审核字段默认值
                $('#AuditAmount').val(taskDetail.AuditAmount || taskDetail.Amount || '');
                $('#AuditTradeTime').val(taskDetail.AuditTradeTime || '');
                $('#AuditRemark').val(taskDetail.AuditRemark || '');
            } else {
                App.showTips('加载数据失败：' + (res.Message || '未知错误'));
            }
        }).catch(function(err) {
            App.unblockUI(pageContent);
            App.showTips('加载数据失败，请重试！');
        });
    };
    
    //新增、编辑
    var postData = function () {
        var pageContent = $('#formInfo');
        App.blockUI(pageContent, false);

        var formData = form.serializeObject();
        formData.AuditTradeTime = inputmaskHMS(formData.AuditTradeTime).trim();
        if (formData.AuditAmount == "") {
            formData.AuditAmount = 0;
        }

        if (formData.AuditErrorTypeNameList != "" && formData.AuditErrorTypeNameList != undefined) {
            formData.AuditErrorTypeNameList = formData.AuditErrorTypeNameList.split(",");
        }

        var consumePayList = [];
        $.each($("#divConsumePayDetail tbody tr[name='yesData']"), function (i, value) {
            var consPayAmount = parseInt($(value).find("td:eq(2)").text());
            if (!isNaN(consPayAmount)) {
                consumePayList.push({
                    PayType: $(value).find("td:eq(0)").attr("data-PayType"),
                    //PayType: $(value).find("td:eq(0)").text(),
                    PayNo: $(value).find("td:eq(1)").text(),
                    Amount: consPayAmount,
                });
            }
        });

        var promotionAmountSum = 0;
        var consumePromotionList = [];
        $.each($("#divConsumePromotionDetail tbody tr[name='yesData']"), function (i, value) {
            var consProAmount = parseInt($(value).find("td:eq(2)").text());
            if (!isNaN(consProAmount)) {
                promotionAmountSum += consProAmount;
                consumePromotionList.push({
                    //PromotionType: $(value).find("td:eq(0)").text(),
                    PromotionType: $(value).find("td:eq(0)").attr("data-PromotionType"),
                    Desc: $(value).find("td:eq(1)").text(),
                    Amount: consProAmount,
                });
            }
        });
        
        if (isNullOrEmpty(formData.OrderTotalAmount) || formData.OrderTotalAmount == "0" || formData.OrderTotalAmount == undefined) {
            formData.OrderTotalAmount = formData.Amount;
        }
        if (isNullOrEmpty(formData.PromotionTotalAmount) || formData.PromotionTotalAmount == "0" || formData.PromotionTotalAmount == undefined) {
            formData.PromotionTotalAmount = promotionAmountSum;
        }

        formData.ConsumePayList = consumePayList;
        formData.ConsumePromotionList = consumePromotionList;
        formData.ConsumePhotoList = consumePhotoList;
        
        MpService.ConsumeAudit.doAudit(encodeURIComponent(JSON.stringify(formData)))
            .then(function(res) {
                if (res.Code === 1) {
                    App.showTips("提交成功！", 2000, function () {
                        // 审核完成跳转到完成页面
                        var url = Menu.siteUrl + 'ConsumeAudit/ConsumeBonusAuditComplete?mallID=' + $('#MallID').val() + '&taskID=' + $('#TID').val();
                        window.location.href = url;
                    });
                } else {
                    App.unblockUI(pageContent);
                    App.showTips(res.Message || '提交失败');
                    if (res.Data && res.Data.isGotoComplate) {
                        var url = Menu.siteUrl + 'ConsumeAudit/ConsumeBonusAuditComplete?mallID=' + $('#MallID').val() + '&taskID=' + $('#TID').val();
                        window.location.href = url;
                    }
                }
            })
            .catch(function(error) {
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            });
    }
    var inputmaskHMS = function (str) {
        return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0')
    };
    var reviewSave = function () {
        $('#btnSave').attr("disabled", "disabled");
        if (form.validate().form()) {
            postData();
        }
        $('#btnSave').removeAttr("disabled");
    };

    // 判断浮点数value是否大于0
    jQuery.validator.addMethod("isFloatGteZero", function (value, element) {
        if (!opx) {
            return true;
        }
        value = parseFloat(value);
        return this.optional(element) || value > 0;
    }, "请输入大于0的值");
    // 判断浮点数value是否大于等于0
    jQuery.validator.addMethod("isFloatAndZero", function (value, element) {
        value = parseFloat(value);
        return this.optional(element) || value >= 0;
    }, "请输入大于等于0的值");
    jQuery.validator.addMethod("MaskDate", function (value, element) {
        return value.indexOf("_") <= 0;
    }, "格式不正确");
    var handleEdit = function () {
        //商家列表
        $("#AuditShopID").select2({
            //placeholder: "商户名/快速查询号",
            placeholder: {
                id: '-1', // the value of the option
                text: '商户名/快速查询号'
            },

            minimumInputLength: 1,
            multiple: false,
            ajax: {
                type: "POST",
                url: "/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallId: $("#MallID").val(),
                        name: term, // search term
                        limit: 10
                    };
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter remote JSON data
                    return {
                        results: data.shops
                    };
                }
            },
            id: function (obj) {
                return obj.ID;
            },
            initSelection: function (element, callback) {
                var data = [];
                var vals = element.val().split(",");
                var texts = $('#AuditShopName').val().split(",");
                if (vals != null) {
                    $.each(vals, function (i, v) {
                        data.push({ ID: v, Name: texts[i] });
                    });
                }

                callback(data);
            },
            formatResult: function (shop) {
                var block = "";
                //var folder = "mc";
                var markup = "<table class='movie-result'><tr>";

                if (shop.Logo !== "" && shop.Logo !== null && shop.Logo !== undefined) {
                    markup += "<td valign='top'><img src='" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(shop.Logo, 50, 50) + "'/></td>";
                } else {
                    markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>";
                }

                if (shop.Block != null && shop.Block != "") {
                    block = shop.Block + "/";
                }
                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + shop.Name + "</h5>";
                //markup += "<td valign='top'><h5 style='margin-left:5px;'>" + '[' + block + shop.Floor + '层] ' + shop.Name + "</h5>";
                markup += "</td></tr></table>"

                return markup;
            }, // omitted for brevity, see the source of this page
            formatSelection: function (shop) {
                $("#ContShopName").val(shop.Name);
                $("#AuditShopID").val(shop.ID);
                $("#AuditShopName").val(shop.Name);

                //审计商户判断是否相等
                $("#lbShopID").removeClass("noEqual");
                var shopID = $("#ShopID").val();
                var auditShopID = $("#AuditShopID").val();
                if (shopID != auditShopID) {
                    $("#lbShopID").addClass("noEqual");
                } else {
                    $("#lbShopID").removeClass("noEqual");
                }
                /////////////////////

                return shop.Name;
            }, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });
        //通过
        $('#btnSave').click(function () {
            $("#divConfirmSave").modal('show');
        });
        //二次提交确认
        $("#btnConfirmSave").click(function () {
            reviewSave();
        });
        //退出审计
        $("#btnReturnAudit").click(function () {
            var pageContent = $('#formInfo').closest('.portlet');
            App.blockUI(pageContent, false);
            var rqData = {
                id: $("#ID").val(),
                mallID: $("#MallID").val()
            };
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/ConsumeAudit/ReturnConsumeBonusAudit",
                success: function (res) {
                    if (res.success == true) {
                        window.opener = null;
                        window.open('', '_self');
                        window.close();
                    }
                    else {
                        App.unblockUI(pageContent);
                        App.showTips(res.err);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        });
        Inputmask("y-m-d h:s:s", { placeholder: '____-__-__ __:__:00' }).mask($("#AuditTradeTime"));
        $("#AuditAmount").inputmask("decimal", { digits: 2, allowMinus: false });

        //消费时间文本框变化事件(onblur oninput onpropertychange多事件)
        $("#AuditTradeTime").bind('blur input propertychange', function () {
            $("#lbTradeTime").removeClass("noEqual");
            if ($(this).valid() && !isNullOrEmpty($(this).val())) {
                var tradeTime = moment($("#TradeTime").val()).valueOf();
                var auditTradeTime = moment($(this).val()).valueOf();
                if (tradeTime != auditTradeTime) {
                    $("#lbTradeTime").addClass("noEqual");
                } else {
                    $("#lbTradeTime").removeClass("noEqual");
                }
            }
        });
        //消费金额文本框变化事件(onblur oninput onpropertychange多事件)
        $("#AuditAmount").bind('blur input propertychange', function () {
            $("#lbAmount").removeClass("noEqual");
            if ($(this).valid() && !isNullOrEmpty($(this).val())) {
                var amount = $("#Amount").val();
                var auditAmount = $(this).val();
                if (amount != auditAmount) {
                    $("#lbAmount").addClass("noEqual");
                } else {
                    $("#lbAmount").removeClass("noEqual");
                }
            }
        });
        //交易流水号文本框变化事件(onblur oninput onpropertychange多事件)
        $("#AuditTradeSerialNo").bind('blur input propertychange', function () {
            $("#lbTradeSerialNo").removeClass("noEqual");
            if ($(this).valid() && !isNullOrEmpty($(this).val())) {
                var tradeSerialNo = $("#TradeSerialNo").val();
                var auditTradeSerialNo = $(this).val();
                if (tradeSerialNo != auditTradeSerialNo) {
                    $("#lbTradeSerialNo").addClass("noEqual");
                } else {
                    $("#lbTradeSerialNo").removeClass("noEqual");
                }
            }
        });
    }

    var validate = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                AuditTradeTime: {
                    MaskDate: true
                },
                AuditAmount: {
                    isFloatAndZero: true,
                    maxlength: 9,
                    max: 99999999
                }
            },

            messages: {
                AuditTradeTime: {
                    MaskDate: "时间格式不正确"
                },
                AuditAmount: {
                    isFloatAndZero: "请输入大于0等于的值",
                    maxlength: "最多输入9位",
                    max: "最大输入99999999"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
    }

    return {
        init: function (taskID, taskDetailID) {
            // 加载审核数据
            if (taskID && taskDetailID) {
                loadAuditData(taskID, taskDetailID);
            } else if (taskID) {
                loadAuditData(taskID);
            }
            
            handleEdit();
            validate();
            $('#svgFrame,#divBodyContent').css({
                height: $(window).height() - 160 //45
            })
            // 切换照片
            var curImgIdx = 0;
            var imgLen = $("#temp_imgs img").length;
            if (imgLen > 0) {
                // 初始化地图底层
                var MCore = new map_core({ box: $('#svgFrame') });
                function loadImage(url, callback) {
                    var img = new Image(); //创建一个Image对象，实现图片的预下载
                    img.onload = function () {
                        img.onload = null;
                        callback(img);
                    }
                    img.src = url;
                }

                function changeImg(idx) {
                    var src = $("#temp_imgs img")
                        .eq(idx)
                        .attr("src");

                    Recognition.createCanvas(src, function (base64) {
                        $("#svgBox").empty();
                        $("#svgBox").append('<img ondragstart="return false">');
                        $("#svgBox img").attr("src", base64);
                        loadImage(base64, function () {
                            // 定义响应
                            MCore.init();
                            // 全屏居中
                            MCore.getPointCenter();
                        });
                        // 切换按钮状态管理
                        if (idx == 0) {
                            $(".fa-chevron-left").addClass("disabled");
                            $(".fa-chevron-right").removeClass("disabled");
                        } else if (idx == imgLen - 1) {
                            $(".fa-chevron-right").addClass("disabled");
                            $(".fa-chevron-left").removeClass("disabled");
                        } else {
                            $(".fa-chevron-right,.fa-chevron-left").removeClass(
                                "disabled"
                            );
                        }
                    });
                }
                changeImg(curImgIdx);
            }

            $('#svgFrame').bind('mousewheel', function (event, delta) {
                var dir = delta > 0 ? 'Up' : 'Down';
                if (dir == 'Up') {
                    var scale = MCore.scale * 1.1;
                    if (scale > MCore.defaults.maxScale) {
                        return
                    }
                } else {
                    var scale = MCore.scale * 0.9;
                    if (scale < MCore.ratio) {
                        return
                    }
                }
                MCore.getPointCenter(scale);
                return false;
            });

            // 缩小
            $('.fa-minus').click(function () {
                var scale = MCore.scale * 0.8;
                if (scale < MCore.ratio) {
                    return
                }
                MCore.getPointCenter(scale);
            });
            //放大
            $('.fa-plus').click(function () {
                var scale = MCore.scale * 1.2;
                if (scale > MCore.defaults.maxScale) {
                    return
                }
                MCore.getPointCenter(scale);
            });
            // 顺时针
            var xzNum = 0;
            $('.fa-repeat').click(function () {
                var scale = MCore.scale;
                xzNum = xzNum + 90;
                MCore.getPointCenter(scale, xzNum);
            });
            // 逆时针
            $('.fa-rotate-left').click(function () {
                var scale = MCore.scale;
                xzNum = xzNum - 90;
                MCore.getPointCenter(scale, xzNum);
            });


            // 单张时 隐藏切换按钮
            if (imgLen == 1) {
                $('.fa-chevron-right,.fa-chevron-left').hide();
            }
            // 上一张
            $('.fa-chevron-left').click(function () {
                if ($(this).hasClass("disabled")) { return }
                curImgIdx--;
                changeImg(curImgIdx);
            })
            // 下一张
            $('.fa-chevron-right').click(function () {
                if ($(this).hasClass("disabled")) { return }
                curImgIdx++;
                changeImg(curImgIdx);
            })

        }
    };
}();