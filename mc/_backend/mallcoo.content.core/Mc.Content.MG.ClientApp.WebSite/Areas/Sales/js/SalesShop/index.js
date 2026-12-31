var sales = function () {

    var thisTime, year, month, day;

    var initial = function () {
        thisTime = util.getQueryString('t');
        GetTimeTmp(util.getQueryString('t'));
        initTime();
        $('#calendar').mobiscroll('setVal', thisTime);
    }

    //日历控件初始化
    var initTime = function () {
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
                year = event.year
                month = event.month + 1;
                renderCalendar(year + "-" + month);
            },
            // 加载后回调
            onShow: function (event, inst) {
                //需要渲染时间控件
                renderCalendar(thisTime.Format("yyyy-MM-dd"));
            },
            //获取当前点击日期
            onSet: function (event, inst) {
                thisTime = inst.getVal();
                GetTimeTmp(thisTime.Format("yyyy-MM-dd"));
            }
        });

    }

    //渲染日历
    var renderCalendar = function (_t) {
        $.ajax({
            url: "/a/sale/Sales/salesShop/GetStatus",
            type: "Post",
            data: { t: _t },
            success: function (res) {
                if (res != null && res != "" && res.m == 1) {
                    var statusList = res.d;

                    $('.mbsc-cal-day').each(function () {
                        var str1 = "";
                        var str = $(this).attr('data-full'), arr = [];
                        arr = str.split('-');
                        str = arr[0] + '-' + (Number(arr[1]) + 1 < 10 ? '0' + (Number(arr[1]) + 1) : Number(arr[1]) + 1);
                        str1 = arr[0] + '-' + (Number(arr[1]) + 1 < 10 ? '0' + (Number(arr[1]) + 1) : Number(arr[1]) + 1) + '-' + (arr[2] < 10 ? '0' + Number(arr[2]) : arr[2])
                        if (new Date() >= new Date(str1)) {
                            if (statusList[str]) {
                                var thisStatus = statusList[str][arr[2] - 1];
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

                }
            }
        })
    };

    //加载顶部日历
    var GetTimeTmp = function (_t) {
      
        $.ajax({
            url: "/a/sale/Sales/salesShop/TimeTmp",
            type: "Post",
            data: { t: _t },
            success: function (res) {
                if (res != null && res != "") {
                    $("#timeTmp").html("");
                    $("#timeTmp").html(res);
                    thisTime = new Date($("#tTime").val());
                    eventTopTime();
                    getSalesData(_t)

                }
            }
        })
    }
    //初始化顶部日历事件
    var eventTopTime = function () {
        //切换顶部核销日期
        var t1;
        $(".upload-time-list .time-item").not(".active").not(".disabled").bind("click", function () {
            if ($(this).hasClass('disabled')) { return false; }
            var t = ($(this).attr('date-time'));
            t1 = thisTime;
            thisTime = new Date(t);

            GetTimeTmp(thisTime.Format("yyyy-MM-dd"));
            //同步下底部时间控件
            $('#calendar').mobiscroll('setVal', thisTime);

            if (thisTime > t1) {
                $(".upload-time-list").css({ "transform": "translate3d(" + $(".upload-time-list").width() / 3 + "px,0,0)" });
                $(".time-item").css({ "transform": "translate3d(-" + $(".upload-time-list").width() / 3 + "px,0,0)", "transition-duration": "500ms" });

            }
            else {
                $(".upload-time-list").css({ "transform": "translate3d(-" + $(".upload-time-list").width() / 3 + "px,0,0)" });
                $(".time-item").css({ "transform": "translate3d(" + $(".upload-time-list").width() / 3 + "px,0,0)", "transition-duration": "500ms" });
            }

        })

        $('#show-calendar').click(function () {
            $('#calendar').mobiscroll('show');
            return false;
        });




    }
    //初始化销售数据
    var getSalesData = function (t) {
        var that = this;
        $("#salesDataTmp").html('');
        var postData = { selectDay: t };
        // if (this.statusList[this.dateFormat(this.selectDay).match(/\d{4}-\d{2}/)[0]][this.dateFormat(this.selectDay).match(/\d{2}$/)[0] - 1] == 0) {
        //if(true) {
        //  postData.selectDay=that.dateFormat(that.selectDay, '/') + " 00:00:00" ;
        //}
        $.ajax({
            url: "/a/sale/Sales/salesShop/UploadListTmpl",
            type: "Post",
            data: postData,
            success: function (res) {
                if (res != null && res != "") {
                    $("#salesDataTmp").html('');
                    $("#salesDataTmp").html(res);
                    iniEventfrom();
                }


            }
        })
    };

    //初始化表单事件
    var iniEventfrom = function () {

        var arr = ['00','01','02','03','04','05','06','07','08','09']
        for (i = 10; i < 60; i++) {
            arr.push(i)
        }

        $('.pickertime').picker({
            title: '时间选择',
            value: ['08',':','00'],
            cols: [
                {
                textAlign: 'center',
                    values: ['00','01','02','03','04','05','06','07','08','09','10','11','12','13','14','15','16','17','18','19','20','21','22','23'],
                },
                {
                    textAlign: 'center',
                    values: [':'],
                },

                {
                textAlign: 'center',
                values: arr,
                },
            ],
            onClose: function (data) {
                //console.log(data.value.join(':'))
            },
        })
        $('.pickertime').click(function () {
            $(":input").blur();
        })

        $("#btnSave").unbind("click").click(function () {

            $.ajax({
                url: "/a/sale/Sales/salesShop/CashConfig",
                type: "Post",
                data: { },
                success: function (res) {
                    if (res.m == 1 && res.d != null)
                    {
                        if (res.d.IsSaleDataNeedPhoto)
                        {
                            var photos = [];
                            $(".perphoto  .filephoto:not(#divUploadImg)").each(function (index, item) {
                                photos.push($(item).find("img").attr("alt"));
                            });

                            if ( photos.length <= 0) {
                                lib.showError("单据不能为空！");
                                return;
                            }
                        }
                        submitSave();
                   }
                },
                error: function () {
                    lib.showError("上报失败");
                }
            })


           
        });
        loadImg();

        //showPic('.perphoto');
        mall.showPic('.perphoto');

        if ($("#isBtnSum").val() == "-1") {
            $("#btnSave").show().text("提交");
        }

        if ($("#isBtnSum").val() == "0") {

            $("#btnSave").show().text("修改销售数据");
        }
        if ($("#isBtnSum").val() == "1") {
            $("#btnSave").hide();
        }
        if ($("#isBtnSum").val() == "2") {
            $("#btnSave").show();
        }

    }

    //提交数据  //lib.showTip(message);
    var submitSave = function () {
        if (thisTime == "" || thisTime == undefined) {
            lib.showError("时间不能为空！");
            return;
        }

        var d = $("#UploadData .u-sales-item");
        var photos = [];
        $(".perphoto  .filephoto:not(#divUploadImg)").each(function (index, item) {
            photos.push($(item).find("img").attr("alt"));
        });


        if (_addconfig.IsSaleDataNeedPhoto && photos.length <= 0) {
            lib.showError("单据不能为空！");
            return;
        }
        if (_addconfig.IsBusinessHours && (!$("#BusinessStartTime").val() || !$("#BusinessEndTime").val())) {
            lib.showError("营业时间不能为空！");
            return;
        }


        var da = [];

        for (var i = 0; i < d.length; i++) {
            var salesCashName = $(d[i]).find("[name='salesCashName']").val();
            var salesCashId = $(d[i]).find("[name='salesCashId']").val();
            var IsRequire = $(d[i]).find("[name='IsRequire']").val();
            var IncomeAmount = $(d[i]).find("[name='IncomeAmount']").val().split(',').join("");
            var IncomeCount = $(d[i]).find("[name='IncomeCount']").val();
            var salesID = $(d[i]).find("[name='SalesID']").val();
            if (IncomeAmount >= 0 && IncomeCount < 0) {
                lib.showError("数量必须大于等于0");
                return;
            }

            //if (IncomeAmount < 0 && IncomeCount >= 0) {
            //    lib.showError("销售金额必须大于等于0");
            //    return;
            //}

            if ((IncomeCount == 0 && IncomeAmount != 0) || (IncomeAmount == 0 && IncomeCount != 0) || (IncomeAmount == "" && IncomeCount != "") || (IncomeCount == "" && IncomeAmount != ""))
            {
                lib.showError("上传数据有误");
                return;
            }
           

            if ((IncomeAmount == "" && IncomeCount == "")) {
                if (IsRequire == "1") {
                    lib.showError(salesCashName + "为必填项");
                    return;
                }
                continue;
            }



            if (isNaN(IncomeAmount) || !isPrice(IncomeAmount)) {
                lib.showError("销售金额不是合法的输入");
                return;
            }
            if (!(IncomeAmount <= 9999999 && IncomeAmount >= -9999999)) {
                lib.showError("销售金额必须为-9999999到9,999,999的数字");
                return;
            }

            if (IncomeCount != "" && (!(/^[0-9]*[0-9][0-9]*$/.test(IncomeCount)))) {
                lib.showError("销售单数必须为非负整数", true);
                return;
            }

            da.push({
                IncomeDate: thisTime.Format("yyyy-MM-dd"),
                ID: salesID,
                IncomeAmount: IncomeAmount,
                IncomeCount: IncomeCount,
                CashTypeID: salesCashId,
                CashType: salesCashName,
                Photos: photos,
                Remark: $("#Remark").val(),
                BusinessStartTime: !!$("#BusinessStartTime").val()?$("#BusinessStartTime").val().replace(/\s+/g, ""):"",
                BusinessEndTime: !!$("#BusinessEndTime").val()?$("#BusinessEndTime").val().replace(/\s+/g, ""):""
            });
        }
        if ($("#Remark").val().length > 50) {
            lib.showError("备注说明 请填50个字符以内");
            return;
        }

        if (da == null || da.length <= 0) {
            lib.showError("上报数据不能为空");
            return;
        }
      
        subShowDialog(da);

    };

    var subShowDialog = function (datas)
    {
        var totalAmount = 0;
        var totalCount = 0;
        for (var i = 0; i < datas.length; i++) {
            totalAmount += datas[i].IncomeAmount * 1;
            totalCount += datas[i].IncomeCount * 1;
        }

        var tip = '<div class="conbox taC"><div class="con f_color666">共' + util.milliFormat(util.numFormat(totalAmount, 2)) + "元，" + totalCount + "笔交易订单" + "<br/>点击确定提交</div></div>";
        $.Zebra_Dialog(tip, {
            'type': 'question',
            'title': '确认提交',
            'buttons': [
                            {
                                caption: '确定', callback: function () {
                                    lib.showLoading("正在提交中");
                                    $.ajax({
                                        url: "/a/sale/Sales/salesShop/AddSalesData",
                                        type: "Post",
                                        data: { list: datas },
                                        success: function (res) {
                                            lib.hideLoading();
                                            if (res != null && res != "" && res.m == 1) {
                                                lib.showError("上报成功");
                                                var _time = $("#txtTime").val();

                                                window.location.href = "/a/sale/Sales/salesShop/index?t=" + thisTime.Format("yyyy-MM-dd") + "&time="+((new Date()).getTime()) + '&_platform=' + util.getQueryString('_platform');
                                            }
                                            else {
                                                lib.showError(res.e);
                                            }

                                        },
                                        error: function () {
                                            lib.showError("上报失败");
                                        }
                                    })
                                }
                            },
                           // '取消'
                            {
                                caption: '取消', callback: function () {

                                    //$(this).remove();
                                }
                            }
            ],
            'custom_class': 'customer_prompt',//自定义样式
            'show_close_button': false,//是否显示关闭按钮
        });

    }


    var loadImg = function () {

        //   var envertImg = '#divUploadImg [name="filePhotoBox"]';
        //if ($("#NoImg").val() != undefined && $("#NoImg").val() != 1) {
        //    envertImg = '#NoImg [name="filePhotoBox"]';
        //}

        var maxnum = 5;
        mall.uploadImg($('#divUploadImg [name="filePhotoBox"]'), function (base64data) {
            File.UploadBaseURL = $UploadBasePath
            File.DynamicImagePath = $DynamicImagePath;
            File.Img_folder = $Site_UploadFolder;
            File.UploadBase64("1.jpg", File.Img_folder, base64data, {
                successCallback: function (res) {
                    showImg(res.filePath);
                    var lgh = $(".filephoto").length;
                    if (5 == lgh - 1) {
                        $('#divUploadImg').hide();
                    }
                    $('#divUploadImg .num').text(lgh)
                },

            });
        });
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

    var showImg = function (src, notShowDelete) {
        var all_src = util.formatImgUrl($Site_UploadFolder + "/" + src, 750, 750, 0);      //  mall.formatImgUrl(src, 750, 750, 0);
        var s = '<div class="filephoto marr10" data-url="' + src + '">' +
                    '<div class="img">' +
                        '<img style="width:70px; height:70px;" src="' + all_src + '" alt="' + $Site_UploadFolder + "/" + src + '">' + (notShowDelete ? "" : '<i class="result_del"></i>') +
                    '</div>' +
                '</div>';
        $('#divUploadImg').before(s);
    }

    var inputblur = function (t) {
        var name = $(t).attr("name");
        var val = $(t).val();
        if (name == "IncomeAmount") {

            if (util.numFormat(val) == "NaN") {
                $(t).val("");
                return;
            } else {
                var pic = util.numFormat(val);
                $(t).val(util.milliFormat(pic));
            }

        }

        if (name == "IncomeCount") {
            var v = $(t).parent().parent().find("[name='IncomeAmount']").val();
            if (v == "" && val!="" ) {
                lib.showError("请填写金额！");
                $(t).val("");
                return;
            }
            if (v == "0" || v == "0.00") {
                $(t).val("0");
                return;
            }


            if (!util.isNum(val) && v != "" ) {
                if(val.match(/\d+/g)!=null)
                {
                    $(t).val(val.match(/\d+/g)[0]);
                }
                else
                {
                    $(t).val("");
                }
                return;
            }
            else {
                $(t).val(val * 1);
                //金额可以为负数，代码暂时注释
                //if ((v*1) < 0) {
                //    $(t).val("");
                //}
                if (!(v.split(',').join("") <= 9999999 && v.split(',').join("") >= -9999999) && v.split(',').join("") != "0.00") {
                    lib.showError("销售金额必须为-9999999到9,999,999的数字");
                    $(t).val("0");
                    return;
                }
                //if($(v).val()<=9999999 && $(v).val()>0)
            }


            if (val != "" && (!(/^[0-9]*[0-9][0-9]*$/.test(val)))) {
                lib.showError("销售单数必须大于等于0", true);
                $(t).val(0);
                return;
            }


            //四舍五入 numFormat()

            //千分位  milliFormat
        }

    }


    var setFocus = function (e) {
        var val = e.val();
        e.val('').focus().val(val);
    }

    var isPrice = function (value) {
        var tPrice = /^-?\d+(.\d{1,2})?$/;
        if (value != undefined && tPrice.test(value)) {
            return true;
        }
        else return false;
    }
    return {
        init: initial,
        inputblur: inputblur
    };
}();