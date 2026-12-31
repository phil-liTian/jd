var DisCountManage = function () {
    var selectCollect = {}
    var ruleDic = {}
    var timout_err = 3000;//出错弹框保留时间 [] //
    var selectCollectZG = {}

    //获取车场优惠配置dom，parent为添加按钮对象，dataArray为数据，ParkName为车场名称,isFirst第一次载入非空字符串
    var getHtml = function (parent, dataArray, Name, isFirst, ID) {
        var data = dataArray || [{ IsStandard: false }];
        var name = Name || "";
        var $par = parent || "";
        var firstItem = isFirst || "";
        var mutexItem = [] //[{ list: [1, 2, 3, 4], id: 1 }, {list: [1, 2], id: 21}]
        var upperItem = [] //[{ list: [1, 2],upper: 100 , id: 1}]
        var temp = DisCountManage.ruleDic[ID];
        if (temp != undefined) {
            mutexItem = temp.MutexList || []
            mutexItem.forEach(function(item) {
                item.ID = temp.ID
            })
            upperItem = temp.UpperList || []
            upperItem.forEach(function(item) {
                item.ID = temp.ID
            })
        }
        
        var obj = DisCountManage.selectCollect[ID] || []
        var html = new EJS({ text: $("#template").html() }).render({
            list: data, Name: name, firstItem: firstItem
            , mutexItem: mutexItem, upperItem: upperItem, selectList: obj, BusiID: ID
        });
        if (firstItem != "") {
            //$(".form-body").append(html);
            $("#body_tab1").append(html);
        } else {
            if ($par == "") {
                $(".fieldContent_wrap").append(html);
            } else {
                $par.closest(".fieldItem").find(".fieldContent_wrap").append(html);
            }
        }
        $('.make-switch').not(".has-switch")['bootstrapSwitch']();
    }
    //获取配置信息
    var getDiscountInfo = function (mallIDValue, id) {
        var mallID = mallIDValue || 0;
        if (mallID == 0) { return; }
        var busiType = id || $(".nav.js-nav-tabs-discount .active").attr("data-id") || 0
        var postdata = {
            mallID: mallIDValue,
            busiType: busiType
        };
        App.blockUI($(".form-body"), false);
        $("#body_tab1").html("");
        $.ajax({
            type: "POST",
            data: postdata,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/GetDiscount"),
            success: function (res) {
                if (res.e == 'success') {
                    if (Object.keys(JSON.parse(res.d.Data)).length === 0) {
                        handInfo(res.d.Data, res.d.DataR, res.d.Drs, busiType);
                    } else {
                        handInfo(res.d.Data, res.d.DataR, res.d.Drs, busiType);
                    }
                } else {
                    App.showTips('获取优惠规则配置出错，请重试!');
                }
                App.unblockUI($(".form-body"), false);
            },
            error: function (res) {
            }
        });
    }
    //配置信息处理
    var handInfo = function (jsonObj, selectR, drs, busiType) {
        var obj = JSON.parse(jsonObj || {});
        var objR = JSON.parse(selectR || {});
        var objD = JSON.parse(drs || {});
        DisCountManage.selectCollect = objR
        DisCountManage.ruleDic = objD
        for (var item in obj) {
            if (busiType == 0) {
                getHtml(null, obj[item], item.split("&&&&")[0], "yes", item.split("&&&&")[1]);
            } else {
                getHtml(null, obj[item], item.split("&&&&")[0], "yes", item.split("&&&&")[1]);
            }
        }
    }

    // 获取优惠类型
    var GetDiscountType = function (name) {
        var typeNum = 0;
        if (name == null || name == "") {
            typeNum = 0;
        } else if (name.indexOf("积分") > -1) {
            typeNum = 1;
        } else if (name.indexOf("券") > -1) {
            typeNum = 2;
        } else if (name.indexOf("权益") > -1) {
            typeNum = 3;
        } else if (name.indexOf("消费") > -1) {
            typeNum = 4;
        } else {
            typeNum = 5;
        }
        return typeNum;
    }

    //保存数据处理
    var GetData = function () {
        
        var result = [], resultRule = [], isFalse = false;
        var type = $('.nav.js-nav-tabs-discount .active').attr('data-id')
        var $wrap = $("#body_tab1");
        var mallID = $("#mallID").val();
        var OrderRecordArray = [];
        var OrderRecordArray_Tips = [];
        var DiscountName = [];
        var isBreak = false;
        if (type == 0) {
            var $parkList = $wrap.find(".fieldItem");
            $parkList.each(function () {
                var $this = $(this), $discountList = $this.find(".fieldContent"), $mutex = $this.find('.js-mutex-wrap').find(".m-item"), $upper = $this.find('.js-upper-wrap').find(".m-item-u");
                DiscountName = [];//每个车场的优惠名称不重复
                OrderRecordArray = [];
                OrderRecordArray_Tips = [];
                $discountList.each(function () {
                    var $thisD = $(this), item = {};
                    item.ID = $thisD.find("[data-name='ID']").val();
                    item.MallID = mallID;
                    item.BusiType = type;
                    item.Name = $thisD.find("[data-name='Name']").val();
                    item.BusiID = $thisD.find("[data-name='BusiID']").val();
                    item.IsStandard = $thisD.find("[data-name='IsStandard']").val();
                    item.DiscountName = $thisD.find("[data-name='DiscountName']").val();
                    item.QueryUrl = $thisD.find("[data-name='QueryUrl']").val();
                    item.DeductUrl = $thisD.find("[data-name='DeductUrl']").val();
                    item.RollbackUrl = $thisD.find("[data-name='RollbackUrl']").val();
                    item.IsOpen = ($thisD.find("[data-name='IsOpen']").closest(".switch-animate").hasClass("switch-on"));
                    item.OrderRecord = $thisD.find("[data-name='OrderRecord']").val();
                    item.SortWeight = $thisD.find("[data-name='SortWeight']").val();
                    item.BackUrl = $thisD.find("[data-name='BackUrl']").val();
                    item.DefaultCheck = $thisD.find("[data-name='DefaultCheck']").val();
                    item.DiscountType = $thisD.find("[data-name='DiscountType']").val();
                    
                    //名称，查询，核销不能为空，订单记录字段不能重复（同一车场？同一项目？订单按项目展示）
                    if (item.DiscountName == "" || item.QueryUrl == "" || item.DeductUrl == "") {
                        var tipString = item.Name + " ";
                        if (item.DiscountName == "") {
                            tipString += "【优惠规则名称不能为空】";
                        }
                        if (item.QueryUrl == "") {
                            tipString += "【查询地址不能为空】";
                        }
                        if (item.DeductUrl == "") {
                            tipString += "【核销地址不能为空】";
                        }
                        App.showTips(tipString, timout_err);
                        isBreak = true;
                        return true;
                    } else if (item.DiscountName != "") {
                        var index = $.inArray(item.Name + "-" + item.DiscountName, DiscountName);
                        if (index > -1) {
                            var nowItem = item.Name + "-" + item.DiscountName;
                            App.showTips(nowItem + "与" + DiscountName[index] + "【优惠规则名称重复】", timout_err);
                            isBreak = true;
                            return true;
                        } else {
                            DiscountName.push(item.Name + "-" + item.DiscountName);
                        }
                    }

                    if (item.IsStandard == "false") {
                        var index = $.inArray(item.OrderRecord, OrderRecordArray);
                        if (index > -1) {
                            var nowItem = item.Name + "-" + item.DiscountName;
                            App.showTips(nowItem + "与" + OrderRecordArray_Tips[index] + "【订单表字段重复】", timout_err);
                            isBreak = true;
                            return true;
                        } else {
                            OrderRecordArray.push(item.OrderRecord);
                            OrderRecordArray_Tips.push(item.Name + "-" + item.DiscountName);
                        }
                        // 默认生成对应的
                        //if (item.DiscountType == null || item.DiscountType == "" || item.DiscountType == 0) {
                        //    item.DiscountType = GetDiscountType(item.Name);
                        //}
                    }
                    result.push(item);
                });

                var BusiID = $this.find("[data-name='BusiID']").eq(0).val()
                var mutexList = []
                $mutex.each(function (indexJ) {
                    var $thisD = $(this)
                    var mutexItem = []
                    $thisD.find('[data-name="select"]').each(function (index) {
                        var $thisS = $(this)
                        var val = $thisS.val();
                        if (val != '请选择' && val != '') {
                            if ($.inArray(val, mutexItem) > -1) {
                                isFalse = true
                                App.showTips('互斥规则' + (indexJ + 1) + '中互斥项' + (index + 1) + '重复，请修改!', timout_err);
                                return true
                            } else {
                                mutexItem.push(val)
                            }
                        }
                    })
                    if (mutexItem.length > 0) {
                        mutexList.push({
                            OrderRecordList: mutexItem
                        })
                    }
                })

                var upperList = []
                $upper.each(function (indexJ) {
                    var $thisD = $(this)
                    var upperItem = []
                    $thisD.find('[data-name="select"]').each(function (index) {
                        var $thisS = $(this)
                        var val = $thisS.val();
                        if (val != '请选择' && val != '') {
                            if ($.inArray(val, upperItem) > -1) {
                                isFalse = true
                                App.showTips('上限规则' + (indexJ + 1) + '中上限项' + (index + 1) + '重复，请修改!', timout_err);
                                return true
                            } else {
                                upperItem.push(val)
                            }
                        }
                    })
                    if (upperItem.length > 0) {
                        if ($thisD.find(".m-item-input").val() == '') {
                            isFalse = true
                            App.showTips('请填写上限金额!', timout_err);
                            return true
                        }
                        //var reg = /^[1-9]+[0-9]*$/;
                        var reg = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/
                        if (!reg.test($thisD.find(".m-item-input").val())) {
                            isFalse = true
                            App.showTips('请正确填写上限金额!', timout_err);
                            return true
                        }
                        upperList.push({
                            OrderRecordList: upperItem,
                            UpperAmount: $thisD.find(".m-item-input").val() * 100
                        })
                    }
                })

                if (mutexList.length > 0 || upperList.length > 0) {
                    resultRule.push({
                        MallID: mallID,
                        BusiType: type,
                        BusiID: BusiID,
                        MutexList: mutexList,
                        UpperList: upperList
                    })
                }

                if (isBreak) {
                    result = [];
                    return true;
                }
            });
        } else {
            var $parkList = $wrap.find(".fieldItem");
            $parkList.each(function () {
                var $this = $(this), $discountList = $this.find(".fieldContent"), $mutex = $this.find('.js-mutex-wrap').find(".m-item"), $upper = $this.find('.js-upper-wrap').find(".m-item-u");
                DiscountName = [];//每个车场的优惠名称不重复
                OrderRecordArray = [];
                OrderRecordArray_Tips = [];
                $discountList.each(function () {
                    var $thisD = $(this), item = {};
                    item.ID = $thisD.find("[data-name='ID']").val();
                    item.MallID = mallID;
                    item.BusiType = type;
                    item.Name = $thisD.find("[data-name='Name']").val();
                    item.BusiID = $thisD.find("[data-name='BusiID']").val() == "defaultID_" + type ? "" : $thisD.find("[data-name='BusiID']").val();
                    item.IsStandard = $thisD.find("[data-name='IsStandard']").val();
                    item.DiscountName = $thisD.find("[data-name='DiscountName']").val();
                    item.QueryUrl = $thisD.find("[data-name='QueryUrl']").val();
                    item.DeductUrl = $thisD.find("[data-name='DeductUrl']").val();
                    item.RollbackUrl = $thisD.find("[data-name='RollbackUrl']").val();
                    item.IsOpen = ($thisD.find("[data-name='IsOpen']").closest(".switch-animate").hasClass("switch-on"));
                    item.OrderRecord = $thisD.find("[data-name='OrderRecord']").val();
                    item.SortWeight = $thisD.find("[data-name='SortWeight']").val();
                    item.BackUrl = $thisD.find("[data-name='BackUrl']").val();
                    item.DefaultCheck = $thisD.find("[data-name='DefaultCheck']").val();
                    //名称，查询，核销不能为空，订单记录字段不能重复（同一车场？同一项目？订单按项目展示）
                    if (item.DiscountName == "" || item.QueryUrl == "" || item.DeductUrl == "") {
                        var tipString = item.Name + " ";
                        if (item.DiscountName == "") {
                            tipString += "【优惠规则名称不能为空】";
                        }
                        if (item.QueryUrl == "") {
                            tipString += "【查询地址不能为空】";
                        }
                        if (item.DeductUrl == "") {
                            tipString += "【核销地址不能为空】";
                        }
                        App.showTips(tipString, timout_err);
                        isBreak = true;
                        return true;
                    } else if (item.DiscountName != "") {
                        var index = $.inArray(item.Name + "-" + item.DiscountName, DiscountName);
                        if (index > -1) {
                            var nowItem = item.Name + "-" + item.DiscountName;
                            App.showTips(nowItem + "与" + DiscountName[index] + "【优惠规则名称重复】", timout_err);
                            isBreak = true;
                            return true;
                        } else {
                            DiscountName.push(item.Name + "-" + item.DiscountName);
                        }
                    }

                    if (item.IsStandard == "false") {
                        var index = $.inArray(item.OrderRecord, OrderRecordArray);
                        if (index > -1) {
                            var nowItem = item.Name + "-" + item.DiscountName;
                            App.showTips(nowItem + "与" + OrderRecordArray_Tips[index] + "【订单表字段重复】", timout_err);
                            isBreak = true;
                            return true;
                        } else {
                            OrderRecordArray.push(item.OrderRecord);
                            OrderRecordArray_Tips.push(item.Name + "-" + item.DiscountName);
                        }
                    }
                    result.push(item);
                });

                var BusiID = $this.find("[data-name='BusiID']").eq(0).val() == "defaultID_" + type ? "" : $this.find("[data-name='BusiID']").eq(0).val()
                var mutexList = []
                $mutex.each(function (indexJ) {
                    var $thisD = $(this)
                    var mutexItem = []
                    $thisD.find('[data-name="select"]').each(function (index) {
                        var $thisS = $(this)
                        var val = $thisS.val();
                        if (val != '请选择' && val != '') {
                            if ($.inArray(val, mutexItem) > -1) {
                                isFalse = true
                                App.showTips('互斥规则' + (indexJ + 1) + '中互斥项' + (index + 1) + '重复，请修改!', timout_err);
                                return true
                            } else {
                                mutexItem.push(val)
                            }
                        }
                    })
                    if (mutexItem.length > 0) {
                        mutexList.push({
                            OrderRecordList: mutexItem
                        })
                    }
                })

                var upperList = []
                $upper.each(function (indexJ) {
                    var $thisD = $(this)
                    var upperItem = []
                    $thisD.find('[data-name="select"]').each(function (index) {
                        var $thisS = $(this)
                        var val = $thisS.val();
                        if (val != '请选择' && val != '') {
                            if ($.inArray(val, upperItem) > -1) {
                                isFalse = true
                                App.showTips('上限规则' + (indexJ + 1) + '中上限项' + (index + 1) + '重复，请修改!', timout_err);
                                return true
                            } else {
                                upperItem.push(val)
                            }
                        }
                    })
                    if (upperItem.length > 0) {
                        if ($thisD.find(".m-item-input").val() == '') {
                            isFalse = true
                            App.showTips('请填写上限金额!', timout_err);
                            return true
                        }
                        //var reg = /^[1-9]+[0-9]*$/;
                        var reg = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/
                        if (!reg.test($thisD.find(".m-item-input").val())) {
                            isFalse = true
                            App.showTips('请正确填写上限金额!', timout_err);
                            return true
                        }
                        upperList.push({
                            OrderRecordList: upperItem,
                            UpperAmount: $thisD.find(".m-item-input").val() * 100
                        })
                    }
                })

                if (mutexList.length > 0 || upperList.length > 0) {
                    resultRule.push({
                        MallID: mallID,
                        BusiType: type,
                        BusiID: BusiID,
                        MutexList: mutexList,
                        UpperList: upperList
                    })
                }

                if (isBreak) {
                    result = [];
                    return true;
                }
            });
        }
        if (isFalse) {
            return { result: [], resultRule: {} };
        }
        return { result: result, resultRule: resultRule };
    }
    //保存
    var saveInfo = function ($obj) {
        var data = GetData();
        //$obj.data("click", "");
        //return
        if (!data.result.length) {
            $obj.data("click", "");
            return;
        }
        var postdata = {
            busiType: $('.nav.js-nav-tabs-discount .active').attr('data-id'),
            list: JSON.stringify(data.result),
            listR: JSON.stringify(data.resultRule),
        };
        App.blockUI($(".form-body"), false);
        $.ajax({
            type: "POST",
            data:  postdata,
            ContentType: "application/x-www-form-urlencoded; charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/DiscountCore/SaveDiscount"),
            success: function (res) {
                if (res.e == 'success') {
                    App.showTips("保存成功！", 1500, function () {
                        //获取配置信息
                        getDiscountInfo($("#mallID").val());
                        //location.reload();
                    });
                } else {
                    App.showTips(res.err + '，请重试!', timout_err);
                }
                App.unblockUI($(".form-body"), false);
                $obj.data("click", "");
            },
            error: function (res) {
            }
        });

    }
    //拷贝
    var copyContent = function (option) {
        var opt = $.extend({ opreItem: null }, option);
        if (!Tools.CheckInt(opt.value)) {
            opt.opreItem.data("click", "");
            return;
        }
        var postdata = {
            ID: opt.value
        };
        App.blockUI($(".form-body"), false);
        $.ajax({
            type: "POST",
            data: postdata,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/GetClone"),
            success: function (res) {
                if (res.e == 'success') {
                    var $contentItem = opt.opreItem.closest(".fieldContent");
                    var content = JSON.parse(res.data);
                    $contentItem.find("[data-name='DiscountName']").val(content.DiscountName);
                    $contentItem.find("[data-name='QueryUrl']").val(content.QueryUrl);
                    $contentItem.find("[data-name='DeductUrl']").val(content.DeductUrl);
                    $contentItem.find("[data-name='RollbackUrl']").val(content.RollbackUrl);
                    $contentItem.find("[data-name='DiscountType']").val(content.DiscountType);
                    App.showTips("拷贝成功！点【保存】后有效！");
                } else {
                    App.showTips(res.err, timout_err);
                }
                App.unblockUI($(".form-body"), false);
                opt.opreItem.data("click", "");
            },
            error: function (res) {
            }
        });
    }

    var mutexHandle = function (obj) {
        var $obj = $(obj), $wrap = $obj.siblings(".js-mutex-wrap"), $item_One = $obj.closest(".fieldItem"),
            $item = $obj.closest(".fieldItem").find(".fieldContent"), BusiID = $item_One.find("[data-name='BusiID']").val() || $item.find("[data-name='BusiID']").val();
        var obj = DisCountManage.selectCollect[BusiID]
        var index = $wrap.find(".m-item").length + 1
        var html = new EJS({ text: $("#template-rule-mutex").html() }).render({ data: obj, index: index });
        $wrap.append(html);
    }

    var handleDelHtml = function (obj) {
        var $obj = $(obj), $item = $obj.closest(".m-item"), $wrap = $obj.closest(".js-mutex-wrap");
        $item.remove()
        $wrap.find(".m-item").each(function (index, item) {
            var $this = $(this);
            $this.find(".m-item-tit").html("互斥规则" + (index + 1) + "：");
        })
    }

    var delHandle = function (id, obj, type) {
        var $obj = $(obj), $wrap = $obj.closest(".main-b")
        var resultRule = {}
        var mutexList = []
        if (type == 0) {
            handleDelHtml(obj)
        } else if (type == 1) {
            upperHandleDelHtml(obj)
        }
        var $mutex = $wrap.find('.js-mutex-wrap').find(".m-item"), $upper = $wrap.find('.js-upper-wrap').find(".m-item-u")
        $mutex.each(function () {
            var $thisD = $(this)
            var mutexItem = []
            $thisD.find('[data-name="select"]').each(function () {
                var $thisS = $(this)
                var val = $thisS.val();
                if (val != '请选择' && val != '') {
                    mutexItem.push(val)
                }
            })
            if (mutexItem.length > 0) {
                mutexList.push({
                    OrderRecordList: mutexItem
                })
            }
        })

        var upperList = []
        $upper.each(function () {
            var $thisD = $(this)
            var upperItem = []
            $thisD.find('[data-name="select"]').each(function () {
                var $thisS = $(this)
                var val = $thisS.val();
                if (val != '请选择' && val != '') {
                    upperItem.push(val)
                }
            })
            if (upperItem.length > 0) {
                upperList.push({
                    OrderRecordList: upperItem,
                    UpperAmount: $thisD.find(".m-item-input").val() * 100
                })
            }
        })
        resultRule = {
            ID: id,
            MutexList: mutexList,
            UpperList: upperList
        }
        var postdata = {
            ID: id,
            resultRule: resultRule
        };
        App.blockUI($(".form-body"), false);
        $.ajax({
            type: "POST",
            data: postdata,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/DelMutex"),
            success: function (res) {
                App.unblockUI($(".form-body"), false);
                if (res.e == 'success') {
                    App.showTips("删除成功！", timout_err, function () {
                        location.reload()
                    });
                } else {
                  App.showTips(res.err, timout_err);
                }
            },
            error: function (res) {

            }
        });
    }

    var mutexDelHandle = function (obj) {
        var $obj = $(obj), id = $obj.attr("data-id");
        if (id != 0) {
            delHandle(id, obj, 0)
        } else {
            handleDelHtml(obj)
        }
    }

    var upperHandle = function (obj) {
        var $obj = $(obj), $wrap = $obj.siblings(".js-upper-wrap"), $item_One = $obj.closest(".fieldItem"),
            $item = $obj.closest(".fieldItem").find(".fieldContent"), BusiID = $item_One.find("[data-name='BusiID']").val() || $item.find("[data-name='BusiID']").val();
        var obj = DisCountManage.selectCollect[BusiID]
        var index = $wrap.find(".m-item-u").length + 1
        var html = new EJS({ text: $("#template-rule-upper").html() }).render({ data: obj, index: index });
        $wrap.append(html);
    }

    var AddHandle = function (obj) {
        var $obj = $(obj), $item = $obj.closest(".fieldItem").find(".fieldContent"), BusiID = $item.find("[data-name='BusiID']").val() || $obj.closest(".fieldItem").find("[data-name='BusiID']").val();
        var obj = DisCountManage.selectCollect[BusiID]
        var html = new EJS({ text: $("#template-select").html() }).render({ data: obj });
        $obj.before(html)
    }

    var upperDelHandle = function (obj) {
        var $obj = $(obj), id = $obj.attr("data-id");
        if (id != 0) {
            delHandle(id, obj, 1)
        } else {
            upperHandleDelHtml(obj)
        }
    }

    var upperHandleDelHtml = function (obj) {
        var $obj = $(obj), $item = $obj.closest(".m-item-u"), $wrap = $obj.closest(".js-upper-wrap");
        $item.remove()
        $wrap.find(".m-item-u").each(function (index, item) {
            var $this = $(this);
            $this.find(".m-item-tit").eq(0).html("上限规则" + (index + 1) + "：");
            $this.find(".m-item-tit").eq(1).html("规则" + (index + 1) + "上限：");
        })
    }

    //初始化数据
    var handle = function () {
        // 默认优惠类型生成
        $(document).on("blur", '[data-name="DiscountName"]', function () {
            var $this = $(this), name = $this.val(), $typeItem = $this.closest('.fieldContent').find('[data-name="DiscountType"]');
            $typeItem.val(GetDiscountType(name))
        });
        //获取配置信息
        getDiscountInfo($("#mallID").val());
        //保存数据
        $(document).on("click", "#btnSave", function () {
            var $this = $(this), isClick = ($this.data("click") || "");
            isClick == "" && $this.data("click", "click") && saveInfo($this);
        });
        //添加该车场优惠规则
        $(document).on("click", ".js_btn_addDiscount", function () {
            var $this = $(this), Name = $this.closest(".fieldItem").find(".fieldName").html(), BusiID = $this.closest(".fieldItem").find("[data-name='BusiID']").val();
            var busiType = $(".nav .active").attr("data-id") || 0
            if (busiType == 0) {
                getHtml($this, [{ IsStandard: false, BusiID: BusiID, ID: '' }], Name);
            } else {
                getHtml($this, [{ IsStandard: false, BusiID: BusiID, ID: '' }], Name);
            }
            
        });
        //拷贝
        $(document).on("click", ".js_copy", function () {
            var $this = $(this), isClick = ($this.data("click") || ""), value = $this.closest(".fieldContent").find("[data-name='DiscountIDConle']").val();
            value != "" && isClick == "" && $this.data("click", "click") && copyContent({ opreItem: $this, value: value });
        });

        //互斥添加
        $(document).on('click', '.js-btn-multex', function () {
            mutexHandle(this);
        })

        $(document).on('click', '.js-btn-upper', function () {
            var $this = $(this)
            upperHandle(this)
        })

        $(document).on('click', '.js-add-multex', function () {
            var $this = $(this)
            AddHandle(this);
        })

        $(document).on('click', '.js-del-multex', function () {
            var $this = $(this)
            if (confirm("确认要删除该条数据？")) {
                mutexDelHandle(this)
            }
        })

        $(document).on('click', '.js-add-upper', function () {
            var $this = $(this)
            AddHandle(this);
        })
        $(document).on('click', '.js-del-upper', function () {
            var $this = $(this)
            if (confirm("确认要删除该条数据？")) {
                upperDelHandle(this)
            }
        })

        $(".nav-tabs.js-nav-tabs-discount li").click(function () {
            var $this = $(this), id = $this.attr("data-id")
            getDiscountInfo($("#mallID").val(), id);
        })

        $(".nav-tabs.js-nav-tabs li").click(function () {
            var $this = $(this), id = $this.attr("data-id")
            if ($this.hasClass("active")) {
                return
            }
            if (id == 0) {
                $("#DiscountGroup").show();
                $("#DiscountGroup_1").hide();
            } else if (id == 1) {
                $("#DiscountGroup").hide();
                $("#DiscountGroup_1").show();
                if (!DisCountManage.isClick) {
                    DisCountManage.isClick = true
                    getDiscountInfoZG();
                }
            }
        })

        $(".nav-tabs.js-nav-tabs-zg li").click(function () {
            var $this = $(this), id = $this.attr("data-id")
            getDiscountInfoZG(id);
        })

        //保存数据
        $(document).on("click", "#btnSaveZG", function () {
            var $this = $(this), isClick = ($this.data("click") || "");
            isClick == "" && $this.data("click", "click") && saveInfoZG($this);
        });
    }

    var getDiscountInfoZG = function (id) {
        var mallID = $("#mallID").val() || 0;
        if (mallID == 0) { return; }
        var busiType = id || $(".nav.js-nav-tabs-zg .active").attr("data-id") || 0
        var postdata = {
            mallID: mallID,
            busiType: busiType
        };
        App.blockUI($(".form-body"), false);
        $("#body_tabzg1").html("");
        $.ajax({
            type: "POST",
            data: postdata,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/GetDiscountZG"),
            success: function (res) {
                if (res.e == 'success') {
                    if (Object.keys(JSON.parse(res.d.Data)).length === 0) {
                        handInfoZG(res.d.Data, res.d.DataR, busiType);
                    } else {
                        handInfoZG(res.d.Data, res.d.DataR, busiType);
                    }
                } else {
                    App.showTips('获取优惠规则配置出错，请重试!');
                }
                App.unblockUI($(".form-body"), false);
            },
            error: function (res) {
            }
        });
    }

    //配置信息处理
    var handInfoZG = function (jsonObj, selectR, busiType) {
        var obj = JSON.parse(jsonObj || {});
        var objR = JSON.parse(selectR || {});
        DisCountManage.selectCollectZG = objR
        for (var item in obj) {
            if (busiType == 0) {
                getHtmlZG(null, obj[item], item.split("&&&&")[0], "yes", item.split("&&&&")[1]);
            } else {
                getHtmlZG(null, obj[item], item.split("&&&&")[0], "yes", item.split("&&&&")[1]);
            }
        }
    }

    var getHtmlZG = function (parent, dataArray, Name, isFirst, ID) {
        var data = dataArray || [{ IsStandard: false }];
        var name = Name || "";
        var $par = parent || "";
        var firstItem = isFirst || "";
        
        var obj = DisCountManage.selectCollectZG[ID] || []
        var html = new EJS({ text: $("#template-zg").html() }).render({
            list: data, Name: name, firstItem: firstItem, selectList: obj, BusiID: ID
        });
        if (firstItem != "") {
            $("#body_tabzg1").append(html);
        } else {
            if ($par == "") {
                $(".fieldContent_wrap").append(html);
            } else {
                $par.closest(".fieldItem").find(".fieldContent_wrap").append(html);
            }
        }
        $('.make-switch').not(".has-switch")['bootstrapSwitch']();
    }

    //保存数据处理
    var GetDataZG = function () {

        var result = [], isFalse = false;
        var type = $('.nav.js-nav-tabs-zg .active').attr('data-id')
        var $wrap = $("#body_tabzg1");
        var mallID = $("#mallID").val();
        var OrderRecordArray = [];
        var OrderRecordArray_Tips = [];
        var DiscountName = [];
        var isBreak = false;
        var $parkList = $wrap.find(".fieldItem");
        $parkList.each(function () {
            var $this = $(this), $discountList = $this.find(".fieldContent");
            DiscountName = [];//优惠名称不重复
            OrderRecordArray = [];
            OrderRecordArray_Tips = [];
            $discountList.each(function () {
                var $thisD = $(this), item = {};
                item.ID = $thisD.find("[data-name='ID']").val();
                item.MallID = mallID;
                item.BusiType = type;
                item.Name = $thisD.find("[data-name='Name']").val();
                item.BusiID = $thisD.find("[data-name='BusiID']").val() == "defaultID_" + type ? "" : $thisD.find("[data-name='BusiID']").val();
                item.IsStandard = $thisD.find("[data-name='IsStandard']").val();
                item.SceneType = $thisD.find("[data-name='SceneType']").val();
                item.DiscountName = $thisD.find("[data-name='DiscountName']").val();
                item.QueryUrl = $thisD.find("[data-name='QueryUrl']").val();
                item.DeductUrl = $thisD.find("[data-name='DeductUrl']").val();
                item.RollbackUrl = $thisD.find("[data-name='RollbackUrl']").val();
                item.IsOpen = ($thisD.find("[data-name='IsOpen']").closest(".switch-animate").hasClass("switch-on"));
                item.OrderRecord = $thisD.find("[data-name='OrderRecord']").val();
                item.SortWeight = $thisD.find("[data-name='SortWeight']").val();
                item.BackUrl = $thisD.find("[data-name='BackUrl']").val();
                item.DefaultCheck = $thisD.find("[data-name='DefaultCheck']").val();
                //名称，查询，核销不能为空，订单记录字段不能重复（同一车场？同一项目？订单按项目展示）
                if (item.DiscountName == "" || item.QueryUrl == "" || item.DeductUrl == "") {
                    var tipString = item.Name + " ";
                    if (item.DiscountName == "") {
                        tipString += "【优惠规则名称不能为空】";
                    }
                    if (item.QueryUrl == "") {
                        tipString += "【查询地址不能为空】";
                    }
                    if (item.DeductUrl == "") {
                        tipString += "【核销地址不能为空】";
                    }
                    App.showTips(tipString, timout_err);
                    isBreak = true;
                    return true;
                } else if (item.DiscountName != "") {
                    var index = $.inArray(item.Name + "-" + item.DiscountName, DiscountName);
                    if (index > -1) {
                        var nowItem = item.Name + "-" + item.DiscountName;
                        App.showTips(nowItem + "与" + DiscountName[index] + "【优惠规则名称重复】", timout_err);
                        isBreak = true;
                        return true;
                    } else {
                        DiscountName.push(item.Name + "-" + item.DiscountName);
                    }
                }

                if (item.IsStandard == "false") {
                    var index = $.inArray(item.OrderRecord, OrderRecordArray);
                    if (index > -1) {
                        var nowItem = item.Name + "-" + item.DiscountName;
                        App.showTips(nowItem + "与" + OrderRecordArray_Tips[index] + "【订单表字段重复】", timout_err);
                        isBreak = true;
                        return true;
                    } else {
                        OrderRecordArray.push(item.OrderRecord);
                        OrderRecordArray_Tips.push(item.Name + "-" + item.DiscountName);
                    }
                }
                result.push(item);
            });

            var BusiID = $this.find("[data-name='BusiID']").eq(0).val() == "defaultID_" + type ? "" : $this.find("[data-name='BusiID']").eq(0).val()
           
            if (isBreak) {
                result = [];
                return true;
            }
        });
        if (isFalse) {
            return { result: [] };
        }
        return { result: result };
    }

    //保存
    var saveInfoZG = function ($obj) {
        var data = GetDataZG();
        //$obj.data("click", "");
        //return
        if (!data.result.length) {
            $obj.data("click", "");
            return;
        }
        var postdata = {
            busiType: $('.nav.js-nav-tabs-zg .active').attr('data-id'),
            list:  JSON.stringify(data.result)
        };
        App.blockUI($(".form-body"), false);
        $.ajax({
            type: "POST",
            data: postdata,
            ContentType: "application/x-www-form-urlencoded; charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/DiscountCore/SaveDiscountZG"),
            success: function (res) {
                if (res.e == 'success') {
                    App.showTips("保存成功！", 1500, function () {
                        //获取配置信息
                        getDiscountInfoZG();
                        //location.reload();
                    });
                } else {
                    App.showTips(res.err + '，请重试!', timout_err);
                }
                App.unblockUI($(".form-body"), false);
                $obj.data("click", "");
            },
            error: function (res) {
            }
        });

    }

    return {
        isClick: false,
        init: function () {
            handle();
        }
    };
}();