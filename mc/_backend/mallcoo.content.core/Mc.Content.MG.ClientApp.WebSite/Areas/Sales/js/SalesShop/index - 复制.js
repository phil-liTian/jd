var sales = function () {
    this.selectDay= new Date(),
    this.today = new Date();
    this.selectYear = today.getFullYear();
    this.selectMonth = today.getMonth() + 1;
    this.statusList={};
    this.dateFormat= function (date, split) {
        if (!split)
            split = '-';
        var y, m, d, t;
        y = date.getFullYear();
        m = date.getMonth() + 1;
        d = date.getDate();
        t = y + split + (m < 10 ? '0' + Number(m) : m) + split + (d < 10 ? '0' + Number(d) : d);
        return t;
    };
    this.statusStr = ['未上报', '已上报'],
    this.cashType = [],
    this.isInitEvent=false,
    this.selectDayDataCount=0,
    // 获取前一天
    this.getPreDay=function (t, x) {
        var preDate = new Date(t.getTime() - x * 24 * 60 * 60 * 1000);
        return dateFormat(preDate);
    };
    //获取后一天
    this.getNextDay = function (t, x) {
        var nextDate = new Date(t.getTime() + x * 24 * 60 * 60 * 1000);
        return dateFormat(nextDate);
    };
    this.message="";

    var initial = function () {
        initInfor();
      //  getStatusList('init');

      // getCashType();
       uploadImag();

       $(document).delegate('.result_del', 'click', function () {
           var lgh = $(".filephoto").length;
           // 不等于总数时,显示上传按钮
           if (maxnum == 1 || lgh == maxnum + 1) {
               $("#divUploadImg").show();
           }
           $(this).parents(".filephoto").remove();
           $("#divUploadImg .num").text(lgh - 1);
       })



    }

    var zloading;
    var maxnum = 5;//初始化 图片上传几张
    //数据上传
    var uploadImag = function () {
        //初始化图片上传

        $("#divUploadImg .max").text(maxnum);
        File.UploadBaseURL = $UploadBasePath
        File.DynamicImagePath = $DynamicImagePath;
        File.Img_folder = $Site_UploadFolder;

        var _type = util.getQueryString('_type');
        var _html = '<div class="appCre"><div class="mask"style="display: block"></div><div class="appCre-pop"><div class="appCre-chose"><ul><li class="Cre">拍照</li><li class="Album">相册</li></ul></div><button class="appCre-exit">取消</button></div></div>';
        if (_type == 1 || _type == 2) {
            $('html').on('click', '.appCre .Cre', function () {
                $('.appCre').remove();
                MallcooJavaScriptInterface.opendCamera('opendCamera', '0');
                zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
            });
            $('html').on('click', '.appCre .Album', function () {
                $('.appCre').remove();
                MallcooJavaScriptInterface.openAlbum('openAlbum', '0');
                zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
            });
            $('html').on('click', '.appCre .appCre-exit', function () {
                $('.appCre').remove();
            });
            $($obj).bind('click', function (e) {
                var _this = this;
                $('body').append(_html);
                window.openAlbum = function (dataURL) {
                    if (!dataURL) { zloading.close(); return }
                    var params = {
                        dataURL: dataURL,
                        el: _this
                    }
                    obj_img(params)
                }
                window.opendCamera = function (dataURL) {
                    if (!dataURL) { zloading.close(); return }
                    var params = {
                        dataURL: dataURL,
                        el: _this
                    }
                    obj_img(params)
                }
                return false;
            });
        } else {
            $("#uploadFile").makeThumb({
                width: 1920,
                height: 1080,
                success: function (dataURL, tSize, file, sSize, fEvt) {
                    obj_img(dataURL);
                }
            });
        }

    }

   
    var obj_img = function (dataURL) {
        File.UploadBase64("1.jpg", File.Img_folder, dataURL, {
            successCallback: function (res) {
                ShowImg($Site_UploadFolder + "/" + res.filePath);
                var lgh = $(".filephoto").length;
                if (maxnum == lgh - 1) {
                    $('#divUploadImg').hide();
                }
                $('#divUploadImg .num').text(lgh)
            },
            errorCallback: function (res) {
            }
        });
    }


    var ShowImg = function (src, notShowDelete) {
        var all_src = mall.formatImgUrl($DynamicImagePath,src, 750, 750, 0);
        var s = '<div class="filephoto bar rechose" data-url="' + src + '">' +
            '<div class="photobox"></div>' +
            '<div class="imgbox">' +
                '<div class="item">' +
                    '<div class="img">' +
                        '<img src="' + all_src + '"/>' + (notShowDelete ? "" : '<i class="result_del"></i>') +
                    '</div>' +
                '</div>' +
            '</div>' +
        '</div>';
        $('#divUploadImg').before(s);
    };



    //获取收银类别
    var getCashType = function () {
        var that = this;
        ui_ctrl.showLoading();
        $.ajax({
            url: "/a/sale/Sales/SalesShop/GetSalesCashType",
            type: "Post",
            data: { mallId: _mid },
            success: function (res) {
                console.log("收银类别" + JSON.stringify(res));
                if (res.m == -199) {
                    $("#" + module.name.replace('/', '-') + " #divSaleContent").hide();
                    $("#" + module.name.replace('/', '-') + " #divSaleNoPermission").show();
                    return false;
                }
                that.cashType = res.d;
                getStatusList('init');



               ui_ctrl.hideLoading();
            }

        })
    };

      //请求状态
    var getStatusList = function (type, cb) {
        var that = this;
        //如果查看月份大于当月则不请求数据
        if ((this.selectYear + '-' + ('0' + this.selectMonth).slice(-2)) >= that.dateFormat(that.today)) {
            if (typeof cb == "function") {
                cb.call(that);
            }
            return;
        }
        var startDate = '';
        var endDate = '';

        //如果查看1月份
        if (this.selectMonth == 1) {
            startDate = (parseInt(this.selectYear) - 1) + '-12';
        }
        else {
            startDate = this.selectYear + '-' + ('0' + (this.selectMonth - 1)).slice(-2);
        }

        //如果查看当前月，则不请求后面一个月的数据
        if ((this.selectYear + '-' + ('0' + this.selectMonth).slice(-2)) == that.dateFormat(that.today)) {
            endDate = this.selectYear + '-' + ('0' + this.selectMonth).slice(-2);
        }
        else {
            if (this.selectMonth != 12)
                endDate = this.selectYear + '-' + ('0' + (this.selectMonth + 1)).slice(-2);
            else
                endDate = (this.selectYear + 1) + '-01';
        }
        var url = " /a/sale/Sales/SalesShop/GetReportedStatus";//domain +
        var postData = { startDate: startDate, endDate: endDate, mallid: _mid, shopid:_sid };

        $.ajax({
            url: "/a/sale/Sales/SalesShop/GetReportedStatus",
            type: "Post",
            data: postData,
            success: function (res) {
                $.extend(that.statusList, res.d);
                if (type == 'init') {
                    update();
                }
            }
        })

    };

    // 更新数据
    var update = function (updateCalender) {
       // $('#divUploadImg').show();
      //  $("#divUploadImg input").attr("disabled", true);
        initTap(updateCalender);
        initInfor();
        getMonthCount();
    };
  

    var  initTap=function (updateCalender) {
        var that = this;
        var strList = "";
        var a = [];
        //获取显示日期
        var preDay = getPreDay(this.today, 1);
        var preDay2 = getPreDay(this.today, 2);
        var nextDay = getNextDay(this.today, 1);
        var nextDay2 = getNextDay(this.today, 2);
        var dateArry = [preDay2, preDay, dateFormat(this.today), nextDay, nextDay2];
            for (var i = 0; i < dateArry.length; i++) {
                var monthStatus = that.statusList[dateArry[i].match(/\d{4}-\d{2}/)[0]];
                a[i] = monthStatus[dateArry[i].match(/\d{2}$/)[0] - 1];
                strList += '<li class="time-item' + (i == 2 ? ' active' : '') + ((isTime(dateArry[i]) ? '' : ' disabled')) + '" date-time="' + dateArry[i] + '">' +
                                '<p class="date">' + dateArry[i].match(/\d{2}-\d{2}$/)[0] + '</p>' +
                                '<p class="status' + (a[i] == 1 ? ' active' : '') + '">' + that.statusStr[a[i]] + '</p>' + '</li>'
            }
            $(".upload-time-list").html(strList);
            //同步设置日历选中的日期
            if (updateCalender)
                $('#calendar').mobiscroll('setVal', that.today);
        
    }
    //上报详情
    var initInfor = function () {
        var that = this;
        $("#salesDataTmp").html('');
        var postData = { selectDay:null};
       // if (this.statusList[this.dateFormat(this.selectDay).match(/\d{4}-\d{2}/)[0]][this.dateFormat(this.selectDay).match(/\d{2}$/)[0] - 1] == 0) {
        if(true) {
          postData.selectDay=that.dateFormat(that.selectDay, '/') + " 00:00:00" ;
        }
        $.ajax({
            url: "/a/sale/Sales/salesShop/UploadListTmpl",
            type: "Post",
            data: postData,
            success: function (res) {
                if (res != null && res != "") {
                    $("#salesDataTmp").html('');
                    $("#salesDataTmp").html(res);

                    GetTimeTmp(new Date());
                }
            }
        })



        //var that = this;
        //$("#salesData").html('');
        //if (this.statusList[this.dateFormat(this.selectDay).match(/\d{4}-\d{2}/)[0]][this.dateFormat(this.selectDay).match(/\d{2}$/)[0] - 1] == 0) {
        //    setListTemp(this.setListItem, true);
        //} else {
        //    var postData = { mallid:_mid, shopid: _sid, incomedate: that.dateFormat(that.selectDay, '/') + " 00:00:00" };
        //    $.ajax({
        //        url: "/Sales/salesShop/GetSalesData",
        //        type: "Post",
        //        data: postData,
        //        success: function (res) {
        //            setListTemp(res.d, false);
        //        }

        //    })
        //}
    };

    var GetTimeTmp = function (thisTime)
    {
        $.ajax({
            url: "/a/sale/Sales/salesShop/TimeTmp",
            type: "Post",
            data: {t:thisTime},
            success: function (res) {
                if (res != null && res != "") {
                    $("#timeTmp").html("");
                    $("#timeTmp").html(res);
                }
            }
        })


    }




    //统计当月未上报数
    var getMonthCount = function () {
        var count = 0;
        var d = this.dateFormat(this.selectDay).split('-');
        var o = this.statusList[d[0] + '-' + d[1]];
        for (var key in o) {
            if (o[key] == 0) {
                count++;
            }
        }
        $('.missday').text(count);
    };

    //输出上报列表
    var setListTemp = function (o, t) {
        var str = '';
        for (var key in o) {
            // str += '<div class="upload-data_item ' + (t ? '' : 'active') + '">'
            if (key == 0) {
                var count = 0;
                if (o[key].Photos != null && !t) {
                    $.each(o[key].Photos, function (index, item) {
                        debugger;
                        ShowImg(item, true);
                        count = index + 1;
                    });
                    if (count == 5) {
                        $("#divUploadImg").hide();
                    }
                    else {
                        $("#divUploadImg").show();
                    }
                    $("#divUploadImg .num").text($(".filephoto:not(#divUploadImg)").length + 1);
                    $("#divUploadImg input").attr("disabled", true);
                }
                else {
                    $("#divUploadImg input").removeAttr("disabled");
                }
            }
            str += '<div class="upload-data_item' + (t ? '' : ' active') + '">'
                                    + '<div class="upload-data_tit wkit_box">'
                                    + ' <div class="wkit_box">'
                                            + '<i class="upload-icon icon2"></i>'
                                        + '</div>'
                                        + '<div class="wkit_flex">'
                                            + '<input type="text" value="' + "销售数据" + (++this.selectDayDataCount) + '" class="data-name" readonly="readonly">'
                                        + '</div>';
            if (t) {
                str += '<span class="close-btn add-icon"></span>'
            }
            str += '</div>'
            + '<div class="upload-data_detail">'
                + '<div class="upload-data_line wkit_box">'
                + ' <div class="type">'
                        + '<p>收银类别</p>'
                    + '</div>'
                + '<div class="wkit_flex">'
                        + '<select class="pay-type" name="CashTypeID" id="select' + this.selectIncID++ + '">';
            if (t) {
                var hasSelected = false;
                for (var key in this.cashType) {
                    var nextWillBeSelect = false;
                    if (this.cashType[key].IsAvailable && !hasSelected) {
                        nextWillBeSelect = true;
                        hasSelected = true;
                    }

                    str += '<option ' + (nextWillBeSelect ? 'selected' : '') + ' value ="' + this.cashType[key].ID + '" name="CashType">' + this.cashType[key].Name + '</option>';
                }
            } else {
                for (var i = 0; i < this.cashType.length; i++) {
                    str += '<option ' + ((this.cashType[i].Name == o[key].CashType) ? ' selected' : '') + '>' + o[key].CashType + '</option>'
                }
            }
            str += '</select>'
            + '</div>'
            + '<span class="menu_btn"></span>'
        + '</div>'
        + '<div class="upload-data_line wkit_box">'
            + '<div class="type">'
            + ' <p>销售金额</p>'
            + '</div>'
            + '<div class="wkit_flex">'
            + '<input type="text" id="sale-money" name="IncomeAmount" value="' + (t ? (this.setListItem[0].IncomeAmount) : (o[key].IncomeAmount)) + '" class="" >'
            + '</div>'
            + '<span>元</span>'
        + '</div>'
        + '<div class="upload-data_line wkit_box">'
            + '<div class="type">'
                + '<p>销售单数</p>'
            + '</div>'
            + '<div class="wkit_flex">'
                + '<input type="text" id="sale-num" name="IncomeCount" value="' + (t ? (this.setListItem[0].IncomeCount) : (o[key].IncomeCount)) + '" class="" >'
            + '</div>'
            + '<span>单</span>'
        + '</div>'
    + '</div>'
+ '</div>'
+ '</div>';
        }
        $("#salesData").append(str);
        if (!t) {
            $(".add-item_btn").hide();
            $(".all-bttom-btn").show().text("已上报").addClass("active").prop("disabled", true);
        } else {
            $(".add-item_btn").show();
            $(".all-bttom-btn").hide().text("提交").removeClass("active").prop("disabled", false);
        }

        //$(".upload-data_item.active input").attr("disabled", !t);
        //$(".upload-data_item.active select").attr("disabled", !t);
        //控制删除按钮
        setDeleteButton(0);

        //控制添加按钮
        setAddButton(t);

        $(".all-bttom-btn").show();
        initTopRight();// 初始化右上方的时间控件
    };
    //控制添加按钮
    var setAddButton=function (t) {
        if ($(".upload-data_item").length == this.cashType.length || !t) {
            $(".add-item_btn").hide();
        }
        else {
            $(".add-item_btn").show();
        }
    };
    //控制右上角删除按钮
    var setDeleteButton = function () {
        if ($(".upload-data_item").length == 1) {
            $(".upload-data_list .close-btn").hide();
        }
        else {
            $(".upload-data_list .close-btn").show();
        }
    };

    var initTopRight = function () {
        var that = this;
        // 日历控件
        $('#calendar').mobiscroll().calendar({
            theme: 'ios',
            lang: 'zh',
            display: 'bottom',
            layout: 'liquid',
            showOuterDays: false,
            showEventCount: true,
            //月份加载
            onMonthLoading: function (event, inst) {
            },
            //月份
            onMonthChange: function (event, inst) {
                that.selectYear = event.year
                that.selectMonth = event.month + 1;

                getStatusList("", renderCalendar);
            },
            // 加载后回调
            onShow: function (event, inst) {
                renderCalendar();
            },
            //获取当前点击日期
            onSet: function (event, inst) {
                var selDate = inst.getVal();
                that.today = selDate;
                resetAvailableCashType();
                that.selectDayDataCount = 0;
                //重置单据图片
                $(".filephoto:not(#divUploadImg)").remove();
                $("#divUploadImg .num").text(1);
                update();
                $(".upload-time-list").css({ "transform": "translate3d(0,0,0)" });
            }
        });
        if (!this.isInitEvent) {
            this.isInitEvent = true;
            event();
        }
    }

    var  event= function () {
        var that = this;
        var t1;
      
        showPic('.perphoto');
        $(".upload-data_item.active").find(".close-btn").hide();
        $('#show-calendar').click(function () {
            $('#calendar').mobiscroll('show');
            return false;
        });

        //切换顶部核销日期
        $(".upload-nav").delegate('.time-item:not(.active)', 'click', function () {
            //重置选中日期的销售计数
            that.selectDayDataCount = 0;
            //重置所有类别为可用
            resetAvailableCashType();
            if ($(this).hasClass('disabled')) { return false; }
            t1 = that.selectDay.getTime();
            var t = ($(this).attr('date-time')).split('-');
            that.selectDay = new Date(t[0] + '/' + t[1] + '/' + t[2]);
            $(".filephoto:not(#divUploadImg)").remove();
            $("#divUploadImg .num").text(1);
            update(true);
        });

        $(".upload-nav").delegate(".time-item:not(.active):not(.disabled)", "click", function () {
            if (that.selectDay.getTime() < t1) {
                $(".upload-time-list").css({ "transform": "translate3d(-" + $(".upload-time-list").width() / 3 + "px,0,0)" });
                $(".time-item").css({ "transform": "translate3d(" + $(".upload-time-list").width() / 3 + "px,0,0)", "transition-duration": "500ms" });
            } else {
                $(".upload-time-list").css({ "transform": "translate3d(" + $(".upload-time-list").width() / 3 + "px,0,0)" });
                $(".time-item").css({ "transform": "translate3d(-" + $(".upload-time-list").width() / 3 + "px,0,0)", "transition-duration": "500ms" });
            }
        });
        $(".all-bttom-btn").click(function () {
            if (that.message != "") {
                that.showTips(that.message);
                return;
            }

            var d = that.getFormData("#uploadform");
            for (var key in d) {
                d[key].CashType = that.getCashTypeByID(d[key].CashTypeID);
                d[key].IncomeDate = that.dateFormat(that.selectDay, '/') + " 00:00:00";
                d[key].IncomeAmount = that.replaceAll(d[key].IncomeAmount, ",", "");
                d[key] = $.extend(d[key], { ShopID: _sid, MallID: _mid, ShopName: _shopName, MallName: _mallName });
            }

            if (!that.checkData(d))
                return;

            var totalAmount = 0;
            var totalCount = 0;
            for (var i = 0; i < d.length; i++) {
                totalAmount += d[i].IncomeAmount * 100;
                totalCount += d[i].IncomeCount * 1;
            }

            totalAmount = (totalAmount / 100).toFixed(2);
            var value = that.removeDecimal(totalAmount);
            totalAmount = that.toThousands(value) + that.getDecimal(totalAmount);

            var photos = [];
            $(".filephoto:not(#divUploadImg)").each(function (index, item) {
                photos.push($(item).data("url"));
            })
            $.each(d, function (index, item) {
                item.Photos = photos;
            })
            var tip = '<div class="conbox taC"><div class="con f_color666">共' + totalAmount + "元，" + totalCount + "笔交易订单" + "<br/>点击确定提交</div></div>";
            $.Zebra_Dialog(tip, {
                'type': 'question',
                'title': '确认提交',
                'buttons': [
                                {
                                    caption: '确定', callback: function () {
                                        submit(d, photos);
                                    }
                                },
                                { caption: '取消', callback: function () { } }
                ],
                'custom_class': 'customer_prompt',//自定义样式
                'show_close_button': false,//是否显示关闭按钮
            });

          
        })


        $('#uploadform').delegate('input[name="IncomeAmount"]', 'blur', function () {
            var real = replaceAll($.trim($(this).val()), ",", "");
            if (real == "")
                return;
            if (isNaN(real)) {
                that.showTips("销售金额不是合法的输入", true);
                //$(this).focus();
                return;
            }

            if (!(real <= 9999999 && real >= 0)) {
                that.showTips("销售金额必须为不大于9,999,999的正数", true);
                //$(this).focus();
                return;
            }

            real = parseFloat(real).toFixed(2);
            value = removeDecimal(real);
            var display = toThousands(value) + that.getDecimal(real);
            $(this).val(display);
            that.message = "";
        })

        $('#uploadform').delegate('input[name="IncomeAmount"]', 'click', function () {
            var real = that.replaceAll($.trim($(this).val()), ",", "");
            $(this).val(real);
        })

        $('#uploadform').delegate('input[name="IncomeCount"]', 'input blur', function () {
            $(".errortip").hide();
            var value = $(this).val();
            value = $.trim(value);
            if (value != "" && (!(/^[1-9]*[1-9][0-9]*$/.test(value)) && value != 0)) {
                that.showTips("销售单数必须为非负整数", true);
                //$(this).focus();
                return;
            }
            that.message = "";
        })
    };

    //渲染日历
    var renderCalendar = function () {
        var that = this;
        $('.mbsc-cal-day').each(function () {
            var str1 = "";
            var str = $(this).attr('data-full'), arr = [];
            arr = str.split('-');
            str = arr[0] + '-' + (Number(arr[1]) + 1 < 10 ? '0' + (Number(arr[1]) + 1) : Number(arr[1]) + 1);
            str1 = arr[0] + '-' + (Number(arr[1]) + 1 < 10 ? '0' + (Number(arr[1]) + 1) : Number(arr[1]) + 1) + '-' + (arr[2] < 10 ? '0' + Number(arr[2]) : arr[2])
            if (isTime(str1)) {
                if (that.statusList[str]) {
                    var thisStatus = that.statusList[str][arr[2] - 1];
                    if (thisStatus !== undefined && thisStatus == 1) {
                        $(this).addClass("active");
                    } else if (thisStatus !== undefined && thisStatus == 0) {
                        $(this).addClass("unactive");
                    }
                }
            } else {
                $(this).addClass("disabled");
            }
        });
    };

    //重置所有类别为可用
    var resetAvailableCashType=function () {
        for (var i = 0; i < this.cashType.length; i++) {
            this.cashType[i].IsAvailable = true;
        }

        return this.cashType;
    };
    var getSelectedCashType = function (id) {
        var selected = [];

        $(".upload-data_list option:selected").each(function (item, index) {
            if (id != $(this).closest("select").attr("id"))
                selected.push(parseInt($(this).val()));
        })
        this.selectedCashType = selected;
        return this.selectedCashType;
    };

    var showPic=function(elm, type) {
        type = type == undefined ? true : type;
        $(elm).on('click', 'img', function () {
            $('body').css('overflow', 'hidden');
            var img = type ? $(this).closest(elm).find('img') : $(this);
            var idx = img.index(this);
            var html = '<div class="swiper-container mcPicShow" style="position:fixed;left:0;top:0;z-index:999;height:100%;width:100%;background:#000;"><div class="swiper-wrapper">';
            img.each(function () {
                html += '<div class="swiper-slide"><div class="swiper-zoom-container"><img data-src="' + this.getAttribute('src') + '" class="swiper-lazy"><div class="swiper-lazy-preloader"></div></div></div>';
            })
            if (type && img.length > 1) { html += '</div><div class="swiper-pagination swiper-pagination-white" style="text-align:center !important;"></div></div>'; }
            $('body').append(html);
            var swiper = new Swiper('.mcPicShow', {
                zoom: true,
                lazyLoading: true,
                pagination: '.swiper-pagination',
                initialSlide: idx   // 初始化高亮索引
            });
        });
        $(document).on('click', '.mcPicShow', function () {
            $('body').css('overflow', 'auto');
            $('.mcPicShow').remove();
        });
    }

    var checkData=function (obj) {
        var cashType = [];
        for (var i = 0; i < obj.length; i++) {
            if (cashType.indexOf(obj[i].CashTypeID) > -1) {
                this.showTips("收银类别重复");
                return false;
            }
            else
                cashType.push(obj[i].CashTypeID);

            if (obj[i].IncomeAmount == "" || isNaN(obj[i].IncomeAmount) || obj[i].IncomeAmount < 0 || obj[i].IncomeAmount > 9999999) {
                this.showTips("销售金额格式存在错误");
                return false;
            }
            if (obj[i].IncomeCount == "" || isNaN(obj[i].IncomeCount) || obj[i].IncomeCount < 0 || (!(/^[1-9]*[1-9][0-9]*$/.test(obj[i].IncomeCount)) && obj[i].IncomeCount != 0)) {
                this.showTips("销售单数格式存在错误");
                return false;
            }

            if (obj[i].IncomeAmount == 0 && obj[i].IncomeCount != 0) {
                this.showTips("销售金额存在错误");
                return false;
            }

            if (obj[i].IncomeAmount != 0 && obj[i].IncomeCount == 0) {
                this.showTips("销售单数存在错误");
                return false;
            }
        }
        return true;
    };

    var submit = function (d) {
        if (module.uploading) {
            return;
        }
        module.uploading = true;
        commonapi.invoke("/a/sale/Sales/SalesShop/AddSalesData", { list: d }, {
            isShowLoading: true,
            successCallback: function (res) {
                that.updateStatus();
                $(".upload-data_item").addClass("active");
                $(".all-bttom-btn").text("已上报").addClass("active").prop("disabled", true)
                $(".add-item_btn").hide();
                $(".upload-time-list li.active p.status").text("已上报").addClass("active");
                $(".result_del").remove();
                that.showTips("上报成功");
                module.uploading = false;
            }, errorCallback: function (res) {
                that.showTips(res.e);
                module.uploading = false;
            }
        });

    }

    var updateStatus = function () {
        var day = this.today.getDate() - 1;
        var key = this.dateFormat(this.today).match(/\d{4}-\d{2}/)[0];
        if (this.statusList[key] != undefined)
            this.statusList[key][day] = 1;
        //修改未报天赋
        $('.missday').text(parseInt($('.missday').text() - 1));
    };
 
    var toThousands = function (num) {
        return num.toString().replace(/(\d)(?=(?:\d{3})+$)/g, '$1,');
    };

    //判断当前日期是否小于等于今天，默认返回true
    var isTime = function (t) {
        return Date.parse(new Date(this.dateFormat(this.today).replace(/-/g, "/"))) >= Date.parse(new Date(t.replace(/-/g, "/")));
    };

    //重置所有类别为可用
    var  resetAvailableCashType= function () {
        for (var i = 0; i < this.cashType.length; i++) {
            this.cashType[i].IsAvailable = true;
        }
        return this.cashType;
    };

    var showTips= function (message, isError) {
        if (isError)
            this.message = message;
        lib.showTip(message);
        setTimeout(function () {
            $(".errortip").hide();
        }, 2200);
    };

    var removeDecimal=function (num) {
        var num = (num + "")
        var index = num.indexOf(".");
        if (index > 0)
            return num.substring(0, index);
        else
            return num;
    };

    var getDecimal = function (num) {
        var num = (num + "")
        var index = num.indexOf(".");
        if (index > 0)
            return num.substring(index);
        else
            return "";
    };

    var replaceAll = function (input, before, after) {
        var reg = new RegExp(before, "g");
        return input.replace(reg, after);
    };

    return {
        init: initial
    };
}();