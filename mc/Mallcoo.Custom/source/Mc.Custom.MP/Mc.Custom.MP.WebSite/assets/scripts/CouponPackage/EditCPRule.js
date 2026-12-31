;
var Edit = function () {
    var selectIndex
    var form = $('#formMedal');

   // 新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var formData = form.serializeObject();
            // 日期
            var TermTimes = formData.TermTime.split("~")
            formData.StartTime = $.trim(TermTimes[0])
            formData.EndTime = $.trim(TermTimes[1])
            formData.CouponPackages = getPackageList()
            formData.CouponPackages.sort(sortRank)
            var countPerTimes = 0
            formData.CouponPackages.forEach(function (PackageItem, PackageIndex) {
                PackageItem.PackageName = PackageItem.PackageName || `套餐${formatNumfoChineseNum(PackageIndex + 1)}`
                PackageItem.PutInCoupons.forEach(function (item, index) {
                    countPerTimes = countPerTimes + parseInt(item.CountPerTimes)
                })
            })
            console.log("countPerTimes:", countPerTimes)
            if (countPerTimes>99) {
                App.showTips("整个礼包的券单次发放数累加不能大于99！！", 3000, function () {
                    App.unblockUI(pageContent);
                });
                return
            } 
            if (!formData.Photo) {
                formData.Photo = "sp_mall/64/m1/m8/ee-bd88-4d70-b827-8d32b06fb951.png"
            }
            $.ajax({
                type: "POST",
                data: { postData: JSON.stringify(formData), mallID: formData.MallID },
                url: "/CouponPackage/AddOrUpdate",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/CouponPackage/List?mallID=" + Menu.mallID + "&groupID=6";
                            }
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }
    //排序
    var sortRank = function (a, b) {
        return a.Rank - b.Rank
    }

    //初始化页面
    var init = function () {
        handleUploadify()
        $('#btnSave').click(function () {
            postData();
        });
        $('#TermTime').daterangepicker({
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });

        $('#TermTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#TermTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        $("#Price").keyup(function () {
            var reg = $(this).val().match(/\d+\.?\d{0,2}/);
            var txt = '';
            if (reg != null) {
                txt = reg[0];
            }
            $(this).val(txt);
        }).change(function () {
            $(this).keypress();
            var v = $(this).val();
            if (/\.$/.test(v)) {
                $(this).val(v.substr(0, v.length - 1));
            }
        });
        handleEdit()
        if ($.validator) {
            $.validator.prototype.elements = function () {
                var validator = this,
                    rulesCache = {};
                return $([]).add(this.currentForm.elements)
                    .filter(":input")
                    .not(":submit, :reset, :image, [disabled]")
                    .not(this.settings.ignore)
                    .filter(function () {
                        var elementIdentification = this.id || this.name;
                        !elementIdentification && validator.settings.debug && window.console && console.error("%o has no id nor name assigned", this);
                        if (elementIdentification in rulesCache || !validator.objectLength($(this).rules()))
                            return false;
                        rulesCache[elementIdentification] = true;
                        return true;
                    });
            };
        }
    }
    //数据验证
    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorPlacement: function (error, element) {
                if ($(element).attr("name") == "CountPerTimes") {
                    $(element).parent().parent().append(error)
                } else {
                    $(element).parent().append(error)
                }
               
            },
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength: 30,
                    minlength: 2

                },
                TermTime: {
                    required: true,
                },
                Price: {
                    required: true
                },
                LimitCount: {
                    digits: true,
                    min: 1,
                },
                Num: {
                    digits: true,
                    Num: true,
                    min: 1,
                    MaxNum: true
                },
                Rank: {
                    required: true,
                    digits: true,
                    min: 0,
                },
                tblCouponlength: {
                    required: true,
                    min:1
                },
                TotalCount: {
                    required: true
                },
                CountPerTimes: {
                    required: true,
                    countPerTimes: true
                }
            },

            messages: {
                Name: {
                    required: "请输入礼包名称"
                },
                TermTime: {
                    required: "请选择有效期"
                },
                Price: {
                    required: "请输入礼包金额"
                },
                LimitCount: {
                    digits: "请输入大于0的整数",
                    min: "请输入大于0的整数"
                },
                Rank: {
                    required: "请输入排序",
                    digits: "请输入大于0的整数",
                    min: "请输入大于0的整数",
                },
                tblCouponlength: {
                    required: "请添加套餐券",
                    min: "请添加套餐券"
                },
                TotalCount: {
                    required:"请输入投放量"
                },
                CountPerTimes: {
                    required: "请输入单次投放量"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
        // 判断数量
        jQuery.validator.addMethod("Num", function (value, element) {
            console.log(element.value)
            var checked = $(element).siblings("input[type='radio']").attr("checked")
            if (checked == "checked" && !element.value) {
                return false
            }
            return true
        }, "请输入可选券的数量");
        // 判断数量
        jQuery.validator.addMethod("MaxNum", function (value, element) {
            var checked = $(element).siblings("input[type='radio']").attr("checked")
            if (checked == "checked" && element.value) {
                var id = element.id;
                var index = id.substring(id.length - 1, id.length);
                var length = $(`#tblCouponlength${index}`).val() || 0;
                return element.value <= length
            } else {
                return true
            }
        }, "超过最大的可选券数量");
        // 判断投放最大值
        jQuery.validator.addMethod("countPerTimes", function (value, element) {
            var $CouponObj = $(element).closest("tr");
            var TotalCount = $CouponObj.find("td:eq(4)").data("totalcount") || 0;
            return parseInt(value) <= parseInt(TotalCount)
        }, "不能大于券投放量");
    }
    //上传图片
    var handleUploadify = function () {
        //var folder = "mc";

        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                //if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                //    window.alert("图片格式不正确！");
                //    return false;
                //}
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 60 || ph != 60) {

                        //    return false;
                        //}
                        $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });

                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemovePhoto').click(function () {
            $("#photoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
            $("#icon").val("");
        });
    }
    //选择券
    var AddCoupon = function (index) {
        selectIndex = index
        var pageContent = $('body');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
            success: function (res) {
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowCoupon").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    //确认选择券
    var doAddCoupon = function () {
        var selectedCoupon = confirmOn(); 
        if (selectedCoupon == "") {
            return false;
        }
        var couponList = getCouponlist()
        if (couponList.length>=99) {
            App.showTips(`所有套餐已累计添加99张券，以达添加上线`)
            return false
        }
        var coupon = {};
        var isSome = couponList.some(function (item) {
            if (item.ID == selectedCoupon.ID) {
                coupon = item
            }
            return item.ID == selectedCoupon.ID
        })
        if (isSome)
        {
            App.showTips(`该券已经使用在【套餐${formatNumfoChineseNum(parseInt(coupon.PackageIndex) + 1)}】中，不能重复选择`)
            return false
        }
        var $couponObj = $(`#CouponPackagesList .form-horizontal:eq(${selectIndex})  #tblCoupon tbody`);
        var { ID, RuleNo: VoucherNo, TypeName: VoucherTypeName, Type: VoucherType, Name: VorcherName, YXQ: EffectiveTips, StoreOverCount: AvailableCount, ShopIDList, ShopNameList, Verification } = selectedCoupon;
        var couponIndex = $couponObj.find("tr").length;
        var data = { ID, VoucherNo, VoucherTypeName, VoucherType, VorcherName, EffectiveTips, AvailableCount, ShopIDList, ShopNameList, Verification, PutInID: 0, UpdatePutInCount: 0, TotalCount: "", StoreCount: "", CouponIndex: couponIndex, PackageIndex: selectIndex, CountPerTimes:1 }
        var doTTemplate = doT.template($("#CouponItem").html());
        $couponObj.append(doTTemplate(data))
        $(`#tblCouponlength${selectIndex}`).val($couponObj.find("tr").length || "")
        $(`#CountPerTimes${selectIndex}${couponIndex}`).TouchSpin({
            min: 1,
            max: 99,
        }).on("change", function (e) {
            $(e.target).closest("td").data("countpertimes", $(e.target).val());
        });
        $("#divShowCoupon").modal("hide");
    }
    //添加套餐
    var addPackage = function () {
        var doTTemplate = doT.template($("#packageItem").html());
        var length = $("#CouponPackagesList .form-horizontal:not(:last)").length;
        $("#CouponPackagesList .form-horizontal:last").before(doTTemplate({ index: length }));
        initPackageList();
    }
    //转化中文数字
    var formatNumfoChineseNum = function (str) {
        str = str + '';
        var len = str.length - 1;
        var idxs = ['', '十', '百', '千', '万', '十', '百', '千', '亿', '十', '百', '千', '万', '十', '百', '千', '亿'];
        var num = ['零','一', '二', '三', '四', '五', '六', '七', '八', '九'];
        return str.replace(/([1-9]|0+)/g, function ($, $1, idx, full) {
            var pos = 0;
            if ($1[0] != '0') {
                pos = len - idx;
                if (idx == 0 && $1[0] == 1 && idxs[len - idx] == '十') {
                    return idxs[len - idx];
                }
                return num[$1[0]] + idxs[len - idx];
            } else {
                var left = len - idx;
                var right = len - idx + $1.length;
                if (Math.floor(right / 4) - Math.floor(left / 4) > 0) {
                    pos = left - left % 4;
                }
                if (pos) {
                    return idxs[pos] + num[$1[0]];
                } else if (idx + $1.length >= len) {
                    return '';
                } else {
                    return num[$1[0]]
                }
            }
        });
    }
    //删除套餐
    var delPackage = function (index) {
        var list = getPackageList()
        var putCoupon = list[index].PutInCoupons;
        var isput = putCoupon.some(function (item) { return item.PutInID  })
        if (isput)
        {
            deletePackage(list[index].PackageID, index, list)
        } else {
            list.splice(index, 1)
            formatPackage(list)
        }

    }
    //删除券
    var delCoupon = function (PackageIndex,CouponIndex) {
        var list = getPackageCouponList(PackageIndex);
        if (list[CouponIndex].PutInID)
        {
            var packageid = $CouponObj = $(`#CouponPackagesList .form-horizontal:eq(${PackageIndex})`).find("input[name='PackageID']").val()
            deleteCoupon(packageid, list[CouponIndex].PutInID, PackageIndex, CouponIndex, list)
        } else
        {
            list.splice(CouponIndex, 1)
            formatPackageCoupon(PackageIndex, list)
        }

    }
    //获取套餐列表
    var getPackageList = function () {
        var list = []
        $("#CouponPackagesList .form-horizontal:not(:last)").each(function (index) {
            list.push(getPackageItem(index))
        })
        return list;
    }
    //获取单个套餐列表
    var getPackageItem = function (PackageIndex) {
        var $packageObj = $(`#CouponPackagesList .form-horizontal:eq(${PackageIndex})`)
        var result = {
            PackageID:$packageObj.find("input[name='PackageID']").val(),
            PackageName: $packageObj.find("input[name='PackageName']").val(),
            NumType: $packageObj.find(`input[name="NumType${PackageIndex}"]:checked`).val(),
            Rank: $packageObj.find(`input[name="Rank"]`).val(),
            Note: $packageObj.find("input[name='Note']").val(),
            Num: $packageObj.find("input[name='Num']").val(),
            PutInCoupons: getPackageCouponList(PackageIndex)
        };

        if (result.NumType == "1") {
            result.Num = 1
        } else if (result.NumType == "2") {
           // result.Num = 1
        } else if (result.NumType == "3") {
            result.Num = result.PutInCoupons.length
        }
        return result

    }
    //获取单个礼包的券列表
    var getPackageCouponList = function (PackageIndex)
    {
        var list=[]
        var $packageObj = $(`#CouponPackagesList .form-horizontal:eq(${PackageIndex}) #tblCoupon tbody tr`)
        $packageObj.each(function (CouponIndex) {
            list.push(getPackageCouponItem(PackageIndex, CouponIndex))
        })
        return list;
    }
    //获取单个礼包的单个券
    var getPackageCouponItem = function (PackageIndex, CouponIndex) {
        var $CouponObj = $(`#CouponPackagesList .form-horizontal:eq(${PackageIndex}) #tblCoupon tbody tr:eq(${CouponIndex})`)
        var reslut = {
            ID: $CouponObj.data('id'),
            VoucherTypeName: $CouponObj.find("td:eq(0)").text(),
            VoucherType: $CouponObj.find("td:eq(0)").data('vouchertype'),
            VoucherNo: $CouponObj.find("td:eq(1)").text(),
            PutInID: $CouponObj.data('putinid'),
            VorcherName: $CouponObj.find("td:eq(2)").text(),
            EffectiveTips: $CouponObj.find("td:eq(8)").text(),
            StoreCount: $CouponObj.find("td:eq(6)").text(),
            UpdatePutInCount: $CouponObj.find("td:eq(4)").data("updatecount"),
            TotalCount: $CouponObj.find("td:eq(4)").data("totalcount"),
            AvailableCount: $CouponObj.find("td:eq(3)").text(),
            CountPerTimes: $CouponObj.find("td:eq(5)").data("countpertimes"),
            Verification: $CouponObj.find("td:eq(7)").data("verification"),
            ShopIDList: $CouponObj.data('shopidlist')||'',
            ShopNameList: $CouponObj.data('shopnamelist'),
            CouponIndex: CouponIndex,
            PackageIndex: PackageIndex
        };
       // reslut.ShopIDList =;
        return reslut
    }
    //重新初始化礼包列表
    var initPackageList = function () {
        var length = $("#CouponPackagesList .form-horizontal:not(:last)").length
        if (length == 1) {
            $("#CouponPackagesList .form-horizontal:first .delbtn").hide()
        } else {
            $("#CouponPackagesList .form-horizontal:first .delbtn").show()
        }
        if (length == 99) {
            $("#CouponPackagesList .form-horizontal:last").hide()
        } else {
            $("#CouponPackagesList .form-horizontal:last").show()
        }
    }
    //变更投放量
    var ChangePutCount = function (obj) {
        console.log(obj.value)
        obj.value = obj.value.replace(/^[0]+[0-9]*$/gi, "")

        $(obj).closest('tr').find("td:eq(6)").text(obj.value)
        $(obj).closest('td').data("totalcount", obj.value)
    }
    //获取所有的券ID
    var getCouponlist = function () {
        var couponList = [];
        $("#CouponPackagesList .form-horizontal:not(:last)").each(function (index) {
           couponList.push(...getPackageCouponList(index))
        })
        return couponList
    }
    //格式化套餐
    var formatPackage = function (list) {
        var $packageObj = $(`#CouponPackagesList`)
        $packageObj.empty();
        var doTTemplate = doT.template($("#packageList").html());
        $packageObj.append(doTTemplate({ data: list }))
        initPackageList()
        $("input[name='CountPerTimes']").TouchSpin({
            min: 1,
            max: 99,
        }).on("change", function (e) {
            $(e.target).closest("td").data("countpertimes", $(e.target).val());
        });
    }
    //格式化券
    var formatPackageCoupon = function (PackageIndex, list)
    {
        var $couponObj = $(`#CouponPackagesList .form-horizontal:eq(${PackageIndex}) #tblCoupon tbody`)
        $couponObj.empty();
        $couponObj.append(getformatCouponStr(list))
        $couponObj.find("input[name='CountPerTimes']").TouchSpin({
            min: 1,
            max: 99,
        }).on("change", function (e) {
            $(e.target).closest("td").data("countpertimes", $(e.target).val());
        });
        $(`#tblCouponlength${PackageIndex}`).val($couponObj.find("tr").length || "")
    }
    //获取券的html
    var getformatCouponStr = function (list) {
        var doTTemplate = doT.template($("#CouponList").html());
        return doTTemplate({ data: list })
    }
    var VoucherCouponObj;
    //更新券投放量
    var UpdatePutInCount = function (obj) {
        VoucherCouponObj = obj;
        $("#UpdatePutInCount").val("");
        $("#UpdatePutInCount").closest('.form-group').removeClass('has-error');
        $("#divShowUpdateCoupon").modal("show");
    }
    //确认更新券投放量
    var doUpdatePutInCount = function () {
        var upCount = parseInt($("#UpdatePutInCount").val()||0);
        var $tdObj = $(VoucherCouponObj).closest("td");
        var $tdStoreObj = $(VoucherCouponObj).closest("tr").find("td:eq(6)");
        var $tdAvailableObj = $(VoucherCouponObj).closest("tr").find("td:eq(3)");
        var totalcount = parseInt($tdObj.data("totalcount")||0);//投放总数量
        var storecount = parseInt($tdStoreObj.text()||0);//剩余量
        var updatecount = parseInt($tdObj.data("updatecount") || 0);//老的变更数量
        var availableCount = parseInt($tdAvailableObj.text() || 0);//券模板的可用库存
        if (storecount + upCount<0) {
            App.showTips(`最多只能减少${storecount}张券`);
            return false
        }
        if (availableCount - upCount < 0) {
            App.showTips(`最多只能增加${availableCount}张券`);
            return false
        }
        $tdObj.data("totalcount", totalcount + upCount);
        $tdStoreObj.text(storecount + upCount);
        $tdObj.data("updatecount", updatecount + upCount);
        $tdObj.find("a span").text(totalcount + upCount);
        $tdAvailableObj.text(availableCount - upCount);
        $("#divShowUpdateCoupon").modal("hide");
    }
    //复制链接
    var copyUrl = function () {
        document.getElementById('Url').select(); // 选择对象
        document.execCommand("Copy"); // 执行浏览器复制命令
        App.showTips("复制成功");
    }
    //删除券
    var deleteCoupon = function (packageid, putinid, packageindex, couponindex,list) {
        var pageContent = $('form');
        
        if (confirm("确定删除此券？删除后不可恢复!!")) {
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: { id: $("#id").val(), mallid: Menu.mallID, packageid: packageid, putinid: putinid },
                url: "/CouponPackage/DeleteCoupon",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                            if (res.success) {
                                list.splice(couponindex, 1)
                                formatPackageCoupon(packageindex, list)
                            }
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }
    //删除套餐
    var deletePackage = function (packageid, packageindex,list) {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        if (confirm("确定删除此套餐？删除后不可恢复!!")) {
            $.ajax({
                type: "POST",
                data: { id: $("#id").val(), mallid: Menu.mallID, packageid: packageid },
                url: "/CouponPackage/DeletePackage",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                            if (res.success) {
                                list.splice(packageindex, 1)
                                formatPackage(list)
                            }
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }
    return {
        init: function () {
            init();
        },
        AddCoupon: AddCoupon,
        doAddCoupon: doAddCoupon,
        addPackage: addPackage,
        formatNumfoChineseNum: formatNumfoChineseNum,
        delPackage: delPackage,
        ChangePutCount: ChangePutCount,
        getPackageCouponList: getPackageCouponList,
        getPackageList: getPackageList,
        getformatCouponStr: getformatCouponStr,
        formatPackage: formatPackage,
        UpdatePutInCount: UpdatePutInCount,
        doUpdatePutInCount: doUpdatePutInCount,
        delCoupon: delCoupon,
        copyUrl: copyUrl
    };
}();