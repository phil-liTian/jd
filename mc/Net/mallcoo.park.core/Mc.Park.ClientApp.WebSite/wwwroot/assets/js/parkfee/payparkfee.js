
var parkid = util.getQueryString('pid');
var plate = util.getQueryString("plate") || '';
var barcode = decodeURIComponent(util.getQueryString("barcode") || '');
var isVerifyWaitPay = true; // 是否检测待支付订单
var canPayAgain = true;
var needRefresh = false, multiRefesh = false;
var topScroll = 0;//滚动位置存储
var parkName = "";
var discountClick = false;
var _discountModel = {
    curBindKey: '',
    _mappingData: {},
    data: {},
    RightsRuleModelList: [],
    discountLimitModel: { MutexList: [], UpperList: [] },
    IntelligentChoice: [],
    ZeroLimit: [],
    _isFinished_ic: true,
    NeedPayAmount: 0,
    _isHasZero: false
}
var disabled_zero = "disabled_zero"
var _isDebug = false

//打开弹框，传入最外层的data-name
function OpenPop(className) {
    var $this = $("[data-name='" + className + "']");
    //$("body").css({
    //    position: 'fixed',
    //    overflowY: 'hidden',
    //    width: '100%'
    //});
    $this.find(".mask").fadeIn().end().show();
    topScroll = $(document).scrollTop();
    setTimeout(function () {
        $this.find(".pinner").css({ bottom: 0 });
    }, 200);
}

function DisGetRightsValue(OrderRecord, needCheckT, needST) {
    // needCheck区分是否只返回选中项的值，未选中直接返回0
    var needCheck = needCheckT
    var needS = false || needST

    var bindKey = _discountModel._mappingData["OrderRecord" + OrderRecord]
    var curItem = _discountModel.data[bindKey]
    if (curItem == undefined) {
        return 0
    }
    var type = curItem.ShowType
    if (type == 0) {
        if (!needCheck || needCheck && curItem.Checked) {
            return curItem.RightsList[0].Amount
        } else {
            return 0
        }
    } else {
        var res = 0
        curItem.RightsList.forEach(function (item) {
            // 当前选择单选项是本身的时候，区分，只看CheckedM。
            if ((!needS && item.CheckedM) || (needS && (item.CheckedM || item.Checked))) {
                res += item.Amount
            }
        })
        return res
    }
}

// 0元限制
function ZeroHandle() {
    var disData = _discountModel.data
    var that = this
    for (var key in disData) {
        var curItem = disData[key]
        var $curItem = $(".js_listItem[data-bindid='" + key + "']");
        //处理0元限制前，先判断该项是否可选，是否被选中过，再看是否支持0元限制
        if (!$curItem.hasClass("disabled") && curItem.Status && !curItem.Checked && curItem.IsZeroLimit) {
            if (curItem.ShowType == 0 && !curItem.Checked) {
                if (_discountModel.NeedPayAmount > 0) {
                    $curItem.removeClass(disabled_zero)
                } else {
                    $curItem.addClass(disabled_zero)
                }
            } else {
                if (_discountModel.NeedPayAmount <= 0) {
                    $curItem.addClass(disabled_zero)
                    var count = 0, len = curItem.RightsList.length
                    for (var j = 0; j < len; j++) {
                        var $temp = $("[data-bindkey='" + key + "'][data-index='" + j + "']");
                        $temp.addClass("dis_none")
                    }
                    if ((curItem.ShowType == 1 || curItem.ShowType == 2)) {
                        $curItem.find(".js_itemlist_check").addClass("dis_none");
                        $curItem.find(".js_itemlist_nocheck").removeClass("dis_none");
                    }
                } else {
                    var count = 0, len = curItem.RightsList.length, curRightIndex = 0, curRightAmount = Number.MAX_VALUE
                    for (var j = 0; j < len; j++) {
                        if (curItem.RightsList[j].Amount > 0) {
                            var isTrue = (_discountModel.NeedPayAmount - curItem.RightsList[j].Amount <= 0)

                            var $temp = $("[data-bindkey='" + key + "'][data-index='" + j + "']");
                            if (isTrue) {
                                $temp.addClass("dis_none")
                                count += 1
                                if (curRightAmount >= curItem.RightsList[j].Amount) {
                                    curRightAmount = curItem.RightsList[j].Amount
                                    curRightIndex = j
                                }
                            } else {
                                $temp.removeClass("dis_none")
                            }
                            curItem.RightsList[j].IsZero = isTrue
                        } else {
                            var $temp = $("[data-bindkey='" + key + "'][data-index='" + j + "']");
                            $temp.removeClass("dis_none")
                            curItem.RightsList[j].IsZero = false
                        }
                    }
                    if (count == len) {
                        var $temp = $("[data-bindkey='" + key + "'][data-index='" + (len - 1) + "']");
                        $temp.removeClass("dis_none")
                        curItem.RightsList[len - 1].IsZero = false
                    } else {
                        var $temp = $("[data-bindkey='" + key + "'][data-index='" + (curRightIndex) + "']");
                        $temp.removeClass("dis_none")
                        curItem.RightsList[curRightIndex].IsZero = false
                    }
                    if ((curItem.ShowType == 1 || curItem.ShowType == 2)) {
                        $curItem.find(".js_itemlist_check").removeClass("dis_none");
                        $curItem.find(".js_itemlist_nocheck").addClass("dis_none");
                    }
                    $curItem.removeClass(disabled_zero)
                }
            }
        } else if (!$curItem.hasClass("disabled") && curItem.Status && curItem.Checked && curItem.IsZeroLimit) {
            if ((curItem.ShowType == 1 || curItem.ShowType == 2) && that._discountModel.curBindKey != curItem.BindID) {
                var AmountSelectedItem = curItem.RightsList.filter(function (x) { return x.Checked })
                var AmountSelected = 0
                if (AmountSelectedItem.length > 0) {
                    for (var m = 0; m < AmountSelectedItem.length; m++) {
                        AmountSelected = AmountSelectedItem[m].Amount
                    }
                }
                var count = 0, len = curItem.RightsList.length, curRightIndex = 0
                for (var j = 0; j < len; j++) {
                    if (curItem.RightsList[j].Amount > 0) {
                        var isTrue = (_discountModel.NeedPayAmount + AmountSelected - curItem.RightsList[j].Amount <= 0)

                        var $temp = $("[data-bindkey='" + key + "'][data-index='" + j + "']");
                        if (isTrue) {
                            $temp.addClass("dis_none")
                            count += 1
                            curRightIndex = j
                        } else {
                            $temp.removeClass("dis_none")
                        }
                        curItem.RightsList[j].IsZero = isTrue
                    } else {
                        var $temp = $("[data-bindkey='" + key + "'][data-index='" + j + "']");
                        $temp.removeClass("dis_none")
                        curItem.RightsList[j].IsZero = false
                    }
                }
                if (count == len) {
                    var $temp = $("[data-bindkey='" + key + "'][data-index='" + (len - 1) + "']");
                    $temp.removeClass("dis_none")
                    curItem.RightsList[len - 1].IsZero = false
                } else {
                    var $temp = $("[data-bindkey='" + key + "'][data-index='" + (curRightIndex) + "']");
                    $temp.removeClass("dis_none")
                    curItem.RightsList[curRightIndex].IsZero = false
                }
            }
        }
    }
}

// 获取选中数组
function getGreedyArr(origin, needPay, weightListParam, canExceedParam, SelectedMaxCountParam, isUserUpper, UpperAmount) {
    console.log('origin', origin)
    var n = origin.length
    var canExceed = canExceedParam || false
    var weightList = weightListParam || []
    var SelectedMaxCount = SelectedMaxCountParam || 0
    if (weightList.length == 0) {
        for (var i = 0; i < n; i++) {
            weightList.push(i)
        }
    }
    var totalTemp = 0, resArr = []
    for (var i = 0; i < n && totalTemp < needPay; i++) {
        if (origin[weightList[i]].Amount > 0) {
            if (totalTemp + origin[weightList[i]].Amount <= needPay && (resArr.length < SelectedMaxCount || SelectedMaxCount == 0)) {
                totalTemp += origin[weightList[i]].Amount
                resArr.push(weightList[i])
            }
        }
        if (resArr.length == SelectedMaxCount && SelectedMaxCount != 0) {
            break
        }
        console.log('resArr 1111', resArr)
    }
    var length = resArr.length
    if (length > 0 && length != n && totalTemp < needPay && canExceed) {
        var lastIndex = resArr[length - 1]
        var tempItem = origin[lastIndex]
        var waitSelect = []
        for (var i = 0; i < n; i++) {
            if (resArr.indexOf(weightList[i]) == -1 && totalTemp + origin[weightList[i]].Amount >= needPay) {
                if (!isUserUpper || (isUserUpper && totalTemp + origin[weightList[i]].Amount <= UpperAmount)) {
                    waitSelect.push({
                        index: weightList[i],
                        Amount: origin[weightList[i]].Amount
                    })
                }
            }
        }
        var waitSelectLen = waitSelect.length
        if (waitSelectLen > 0) {
            waitSelect.sort(AmountSortAscending)
            for (var j = 0; j < waitSelectLen; j++) {
                var tempT = waitSelect[j].Amount + totalTemp
                if (tempT >= needPay) {
                    for (var k = length - 1; k >= 0; k--) {
                        if (tempT - origin[weightList[resArr[k]]].Amount >= needPay) {
                            resArr.splice(k, 1)
                        }
                    }
                    if ((SelectedMaxCount != 0 && resArr.length < SelectedMaxCount) || SelectedMaxCount == 0) {
                        resArr.push(waitSelect[j].index)
                        break
                    } else {
                        tempT = tempT - waitSelect[j].Amount
                    }
                }
            }

            //if (SelectedMaxCount != 0) {
            //    if (SelectedMaxCount <= length) {
            //        for (var j = 0; j < waitSelectLen; j++) {
            //            if (waitSelect[j].Amount > origin[weightList[resArr[length - 1]]].Amount && totalTemp + waitSelect[j].Amount - origin[weightList[resArr[length - 1]]].Amount >= needPay) {
            //                resArr[length - 1] = waitSelect[j].index
            //                break
            //            }
            //        }
            //    } else {
            //        for (var j = 0; j < waitSelectLen; j++) {
            //            resArr.push(waitSelect[j].index)
            //            totalTemp += waitSelect[j].Amount
            //            if (totalTemp >= needPay) {
            //                break
            //            }
            //        }
            //    }
            //} else {
            //    for (var j = 0; j < waitSelectLen; j++) {
            //        var tempT = waitSelect[j].Amount + totalTemp
            //        if (tempT >= needPay) {
            //            for (var k = length - 1; k >= 0; k--) {
            //                if (tempT - origin[weightList[resArr[k]]].Amount >= needPay) {
            //                    resArr.splice(k, 1)
            //                }
            //            }
            //            resArr.push(waitSelect[j].index)
            //            break
            //        }
            //    }
            //}
        }
        console.log(waitSelect)
    } else if (length == 0 && canExceed) {
        var waitSelect = []
        var tempNeedPay = Number.MAX_VALUE, tempIndex = -1, tempAmount = 0
        for (var i = 0; i < n; i++) {
            if (resArr.indexOf(weightList[i]) == -1 && origin[weightList[i]].Amount > 0 && origin[weightList[i]].Amount < tempNeedPay) {
                tempIndex = weightList[i]
                tempAmount = origin[weightList[i]].Amount
                tempNeedPay = tempAmount
            }
        }
        if (tempIndex > -1) {
            waitSelect.push({
                index: tempIndex,
                Amount: tempAmount
            })
            resArr.push(tempIndex)
        }
    }
    console.log('resArr 333', resArr)
    return resArr
}

function AmountSortAscending(a, b) {
    return a.Amount - b.Amount
}

function AmountSort(a, b) {
    return b.Amount - a.Amount
}

//获取上限值
function GetHandleSelect(bindKey) {
    //debugger
    var UpperList = _discountModel.discountLimitModel.UpperList || []
    var UpperAmount = Number.MAX_VALUE
    var itemTap = _discountModel.data[bindKey]
    var _curItem = itemTap.RightsList[0].OrderRecord
    if (UpperList.length > 0) {
        UpperList.forEach(function (item, index) {
            if (item.OrderRecordList.indexOf(_curItem) > -1) {
                // 获取除自身以为的已选值
                var val = 0
                item.OrderRecordList.forEach(function (itemL) {
                    if (_curItem != itemL) {
                        val += DisGetRightsValue(itemL, true, false)
                    }
                })
                var tempU = item.UpperAmount - val
                if (tempU < UpperAmount) {
                    UpperAmount = tempU
                }
            }
        })
    }
    return UpperAmount
}

// 智选
function Intelligent() {
    var len = _discountModel.IntelligentChoice.length
    var needPay = _discountModel.NeedPayAmount
    if (len == 0 || needPay == 0) {
        _discountModel._isFinished_ic = true
        return
    }
    var bindKey = _discountModel.IntelligentChoice.shift()
    var item = _discountModel.data[bindKey]
    var $item = $(".js_listItem[data-bindid='" + bindKey + "']");
    //可使用状态，没有被选中，没有被禁用，没有被零元限制
    if (item.Status && !item.Checked && !item.disabled && (!($item.hasClass(disabled_zero) && item.ShowType == 0))) {
        var _curItem = item.RightsList[0].OrderRecord
        if (item.ShowType == 0) {
            if (item.RightsList[0].Amount > 0) {
                //获取上限值
                var tempNeedPay = GetHandleSelect(bindKey)
                if (item.RightsList[0].Amount <= tempNeedPay) {
                    DisPreHandle(bindKey)
                } else {
                    _discountModel._isFinished_ic = (_discountModel.IntelligentChoice.length == 0)
                    if (_discountModel.IntelligentChoice.length > 0) {
                        Intelligent()
                    }
                }
            } else {
                DisPreHandle(bindKey)
            }
            //RefreshPrice()
        } else if (item.ShowType == 1) {
            //单选，暂时选中可选的第一个
            var lenTemp = item.RightsList.length
            var IntellegentType = item.IntellegentType || 1
            if (IntellegentType == 1) {
                var needCheck = true
                //获取上限值
                var tempNeedPay = GetHandleSelect(bindKey)
                for (var i = 0; i < lenTemp; i++) {
                    var itemTemp = item.RightsList[i]
                    if (!itemTemp.IsZero && itemTemp.Amount > 0 && itemTemp.Amount < tempNeedPay) {
                        itemTemp.CheckedM = true
                        needCheck = false
                        DisPreHandle(bindKey, i);
                        break
                    }
                }
                if (needCheck) {
                    _discountModel._isFinished_ic = (_discountModel.IntelligentChoice.length == 0)
                    if (_discountModel.IntelligentChoice.length > 0) {
                        Intelligent()
                    }
                }
            } else if (IntellegentType == 2) {
                var needCheck = true
                var temoRightList = [].concat(item.RightsList)
                temoRightList.filter(function (model, index) {
                    model.index = index
                })
                var defaultI = 0, defaultTag = false, defaultAmount = Number.MAX_VALUE, defaultAmountMin = Number.MIN_VALUE
                temoRightList.sort(AmountSort)
                //获取上限值
                var tempNeedPay = GetHandleSelect(bindKey)
                var _getUpAmount = tempNeedPay < needPay
                var needPayTemp = tempNeedPay < needPay ? tempNeedPay : needPay
                for (var i = 0; i < temoRightList.length; i++) {
                    var itemTemp = temoRightList[i]
                    if (!itemTemp.IsZero && itemTemp.Amount > 0) {
                        if (itemTemp.Amount == needPayTemp) {
                            defaultTag = false
                            itemTemp.CheckedM = true
                            defaultAmount = itemTemp.Amount
                            needCheck = false
                            DisPreHandle(bindKey, itemTemp.index);
                            break
                        } else if (!_getUpAmount && itemTemp.Amount > needPayTemp && itemTemp.Amount < defaultAmount) {
                            defaultTag = true
                            defaultAmount = itemTemp.Amount
                            defaultI = i
                        } else if (_getUpAmount && itemTemp.Amount < needPayTemp && itemTemp.Amount > defaultAmountMin) {
                            defaultTag = true
                            defaultAmountMin = itemTemp.Amount
                            defaultI = i
                        }
                    }
                }
                if (needCheck && (defaultTag || (!_getUpAmount && defaultAmount == Number.MAX_VALUE) || (_getUpAmount && defaultAmountMin == Number.MIN_VALUE))) {
                    var itemTemp = temoRightList[defaultI]
                    if (itemTemp.Amount > 0) {
                        itemTemp.CheckedM = true
                        needCheck = false
                        DisPreHandle(bindKey, itemTemp.index);
                    }
                }
                if (needCheck) {
                    _discountModel._isFinished_ic = (_discountModel.IntelligentChoice.length == 0)
                    if (_discountModel.IntelligentChoice.length > 0) {
                        Intelligent()
                    }
                }
            }
        } else if (item.ShowType == 2) {
            var len = item.RightsList.length
            var $wrap = $('[data-bindKey="' + bindKey + '"]').closest('[data-name="' + item.wrapName + '"]')
            // 1=选择第一个优惠项 2=倒序单选列表优选 3=列表多选贪婪算法优选
            var IntellegentType = item.IntellegentType || 1
            if (item.SelectedMaxCount > 0) {
                var filterRes = item.RightsList.filter(function (i) { return i.CheckedM })
                item.SelectedMaxCountShow = item.SelectedMaxCount - filterRes.length
            }
            if (IntellegentType == 1) {
                var itemindex = 0
                if (!(!item.RightsList[itemindex].CheckedM && item.SelectedMaxCount > 0 && item.SelectedMaxCountShow == 0)) {
                    item.RightsList[itemindex].CheckedM = !item.RightsList[itemindex].CheckedM
                    $('[data-bindKey="' + bindKey + '"][data-index="' + itemindex + '"]').toggleClass("cur");
                    var filterRes = item.RightsList.filter(function (i) { return i.CheckedM })
                    if (item.SelectedMaxCount > 0) {//设置限制时，进行选项更新
                        item.SelectedMaxCountShow = item.SelectedMaxCount - filterRes.length;
                        if (item.SelectedMaxCountShow == 0) {
                            var nowLen = $wrap.find(".cur.bar").length || 0, $limitItem = $wrap.find(".js_limit");
                            $limitItem.html(item.SelectedMaxCountShow);
                            if (item.SelectedMaxCount <= nowLen) {
                                $wrap.find(".bar:not(.cur)").addClass("disabled");
                            } else {
                                $wrap.find(".bar").removeClass("disabled");
                            }
                        } else if (item.SelectedMaxCountShow == 1) {
                            $wrap.find(".bar:not(.cur)").addClass("disabled");
                        }
                    }
                    DisPreHandle(bindKey);
                } else {
                    //智选检查
                    _discountModel._isFinished_ic = (_discountModel.IntelligentChoice.length == 0)
                    if (_discountModel.IntelligentChoice.length > 0) {
                        Intelligent()
                    }
                }
            } else if (IntellegentType == 2) {
                //根据选项逐步处理，需要已优惠后应付金额
                var needPay = _discountModel.NeedPayAmount
                //获取上限值
                var tempNeedPay = GetHandleSelect(bindKey)
                var needPayTemp = tempNeedPay < needPay ? tempNeedPay : needPay
                var tempTotal = 0, needR = false, $limitItem = $wrap.find(".js_limit");
                for (var itemindex = 0; itemindex < len; itemindex++) {
                    if (!(!item.RightsList[itemindex].CheckedM && item.SelectedMaxCount > 0 && item.SelectedMaxCountShow == 0 && tempTotal < needPayTemp)) {
                        tempTotal += item.RightsList[itemindex].Amount
                        item.RightsList[itemindex].CheckedM = !item.RightsList[itemindex].CheckedM
                        $('[data-bindKey="' + bindKey + '"][data-index="' + itemindex + '"]').toggleClass("cur");
                        needR = true
                        var filterRes = item.RightsList.filter(function (i) { return i.CheckedM })
                        if (item.SelectedMaxCount > 0) {
                            item.SelectedMaxCountShow = item.SelectedMaxCount - filterRes.length
                            $limitItem.html(item.SelectedMaxCountShow);
                            if (item.SelectedMaxCountShow == 0) {
                                $wrap.find(".bar:not(.cur)").addClass("disabled");
                            }
                        }
                    }
                    if (tempTotal >= needPayTemp || (item.SelectedMaxCount > 0 && item.SelectedMaxCountShow == 0)) {
                        break
                    }
                }
                if (needR) {
                    DisPreHandle(bindKey);
                } else {
                    _discountModel._isFinished_ic = (_discountModel.IntelligentChoice.length == 0)
                    if (_discountModel.IntelligentChoice.length > 0) {
                        Intelligent()
                    }
                }
            } else if (IntellegentType == 3) {
                // 策略3，券支持
                var needPay = _discountModel.NeedPayAmount
                //获取上限值
                var tempNeedPay = GetHandleSelect(bindKey)
                var _getUpAmount = tempNeedPay <= needPay
                var needPayTemp = tempNeedPay < needPay ? tempNeedPay : needPay
                var resRightsList = item.RightsList
                var IntellegentParams = JSON.parse(item.IntellegentParams || '{}')
                var canExceed = IntellegentParams.canExceed || false
                var weightList = IntellegentParams.weightList || []
                console.log('weigthList', weightList, canExceed)
                console.log('RightsList', resRightsList)
                if (_getUpAmount) {
                    canExceed = false
                }
                var tempRes = getGreedyArr(item.RightsList, needPayTemp, weightList, canExceed, item.SelectedMaxCount, tempNeedPay != Number.MAX_VALUE, tempNeedPay)
                console.log('resArr 222', tempRes)
                var tempTotal = 0, needR = false
                for (var i = 0, len = tempRes.length; i < len; i++) {
                    var itemindex = tempRes[i], $limitItem = $wrap.find(".js_limit");
                    if (!(!item.RightsList[itemindex].CheckedM && item.SelectedMaxCount > 0 && item.SelectedMaxCountShow == 0 && tempTotal < needPayTemp)) {
                        tempTotal += item.RightsList[itemindex].Amount
                        item.RightsList[itemindex].CheckedM = !item.RightsList[itemindex].CheckedM
                        $('[data-bindKey="' + bindKey + '"][data-index="' + itemindex + '"]').toggleClass("cur");
                        needR = true
                        var filterRes = item.RightsList.filter(function (i) { return i.CheckedM })
                        if (item.SelectedMaxCount > 0) {
                            item.SelectedMaxCountShow = item.SelectedMaxCount - filterRes.length
                            $limitItem.html(item.SelectedMaxCountShow);
                            if (item.SelectedMaxCountShow == 0) {
                                $wrap.find(".bar:not(.cur)").addClass("disabled");
                            }
                        }
                    }
                }
                if (needR) {
                    DisPreHandle(bindKey);
                } else {
                    _discountModel._isFinished_ic = (_discountModel.IntelligentChoice.length == 0)
                    if (_discountModel.IntelligentChoice.length > 0) {
                        Intelligent()
                    }
                }
            }
        }
    } else {
        _discountModel._isFinished_ic = (_discountModel.IntelligentChoice.length == 0)
        if (_discountModel.IntelligentChoice.length > 0) {
            Intelligent()
        }
    }
}

// 判断是否有新选项
function ItemStatus(bindKey, dataIndex) {
    var res = false
    var curItem = _discountModel.data[bindKey]
    if (curItem.ShowType == 0) {
        res = !curItem.Checked
    } else if (curItem.ShowType == 1) {
        if (dataIndex != -1) {
            var filterRes = curItem.RightsList.filter(function (i) { return i.CheckedM })
            res = filterRes.length > 0
        }
    } else if (curItem.ShowType == 2) {
        var filterRes = curItem.RightsList.filter(function (i) { return i.CheckedM })
        res = filterRes.length > 0
    }
    return res
}

//处理达到上限清理
function HandleSelect(bindKey) {
    var curItem = _discountModel.data[bindKey]
    if (curItem == undefined || curItem.ShowType == 0) {
        return
    }
    if (curItem.ShowType == 1) {
        curItem.RightsList.forEach(function (item, index) {
            item.CheckedM = false
        })
    } else if (curItem.ShowType == 2) {
        var $wrap = null;
        var hasSelected = 0;
        curItem.RightsList.forEach(function (item, index) {
            if ($wrap == null) {
                $wrap = $('[data-bindKey="' + bindKey + '"][data-index="' + index + '"]').closest(".pointpop")
            }
            if (item.CheckedM && !item.Checked) {
                $('[data-bindKey="' + bindKey + '"][data-index="' + index + '"]').removeClass("cur");
            }
            if (item.Checked) {
                hasSelected += 1
            }
            $('[data-bindKey="' + bindKey + '"][data-index="' + index + '"]').removeClass("disabled");
            item.CheckedM = item.Checked
        })
        $wrap.find(".js_limit").html(curItem.SelectedMaxCount - hasSelected)
    }
}

// 提示文案
function ShowTips(item) {
    var txtArr = []
    item.OrderRecordList.forEach(function (itemT, i) {
        var tempItem = _discountModel.data[_discountModel._mappingData["OrderRecord" + itemT]];
        if (tempItem) {
            txtArr.push(tempItem.RuleName)
        }
    })
    var txt = txtArr.join(',') + '使用上限为' + Math.signFigures(item.UpperAmount / 100.0) + '元';
    ui_ctrl.mcAlert(txt, "上限限制", function () {
        return;
    }, "确认");
    $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
}

//规则过滤
function DisPreHandle(bindKey, dataIndex) {
    var itemTap = _discountModel.data[bindKey]
    var _curItem = itemTap.RightsList[0].OrderRecord
    var canHandleTap = true
    // 上限处理
    if (ItemStatus(bindKey, dataIndex)) {
        if (_discountModel.discountLimitModel.UpperList.length > 0) {
            _discountModel.discountLimitModel.UpperList.forEach(function (item, index) {
                if (item.OrderRecordList.indexOf(_curItem) > -1) {
                    var val = DisGetRightsValue(_curItem, false, false)
                    item.OrderRecordList.forEach(function (itemL) {
                        if (_curItem != itemL) {
                            val += DisGetRightsValue(itemL, true, true)
                        }
                    })
                    if (val > item.UpperAmount) {
                        if (_discountModel._isFinished_ic) {
                            //弹框提示
                            ShowTips(item)
                        }
                        HandleSelect(bindKey)
                        canHandleTap = false
                    }
                }
            })
        }
    }

    if (!canHandleTap) {
        if (!_discountModel._isFinished_ic) {
            Intelligent()
        }
        return
    }

    // 选择处理
    if (itemTap.ShowType == 0) {
        itemTap.Checked = !itemTap.Checked
        $('[data-bindid="' + bindKey + '"]').toggleClass("cur");
    } else if (itemTap.ShowType == 1) {
        if (dataIndex == -1) {
            var tempItem_C = _discountModel.data[bindKey]
            var tempItem = tempItem_C.RightsList[0]
            var OrderRecord = tempItem.OrderRecord, BindID = bindKey, data = [], opre = tempItem_C.wrapName;
            data.push({ RightsName: "不使用", RightsID: "", OrderRecord: OrderRecord, BindID: BindID });
            GenrateCheckInfo({ opre: opre, dataArray: data });
            _discountModel.data[bindKey].Checked = false
            var $oldItem = $('[data-bindKey="' + bindKey + '"]').closest('[data-name="' + opre + '"]').find(".bar span.cur");
            if ($oldItem.length > 0) {
                var $oldItemWap = $oldItem.closest(".bar")
                var tempBindKey = $oldItemWap.attr("data-bindkey"), tempIndex = $oldItemWap.attr("data-index")
                _discountModel.data[tempBindKey].RightsList[tempIndex].CheckedM = false
                _discountModel.data[tempBindKey].RightsList[tempIndex].Checked = false
            }
            $('[data-bindKey="' + bindKey + '"]').closest('[data-name="' + opre + '"]').find(".bar span").removeClass("cur");
            $('[data-bindKey="' + bindKey + '"]').closest('[data-name="' + opre + '"]').find(".bar span").first().addClass("cur");
        } else {
            var tempItem_C = _discountModel.data[bindKey]
            var tempItem = tempItem_C.RightsList[dataIndex]
            var dataValue = tempItem.RightsID, dataKey = tempItem.RightsName, OrderRecord = tempItem.OrderRecord
                , BindID = bindKey, data = [], opre = tempItem_C.wrapName;
            data.push({ RightsName: dataKey, RightsID: dataValue, OrderRecord: OrderRecord, BindID: BindID });
            GenrateCheckInfo({ opre: opre, dataArray: data });
            _discountModel.data[BindID].Checked = true
            _discountModel.data[BindID].RightsList[dataIndex].Checked = true
            _discountModel.data[BindID].RightsList[dataIndex].CheckedM = false
            var $oldItem = $('[data-bindKey="' + bindKey + '"]').closest('[data-name="' + opre + '"]').find(".bar span.cur");
            if ($oldItem.length > 0) {
                var $oldItemWap = $oldItem.closest(".bar")
                var tempBindKey = $oldItemWap.attr("data-bindkey") || '', tempIndex = $oldItemWap.attr("data-index")
                if (tempBindKey != '') {
                    _discountModel.data[tempBindKey].RightsList[tempIndex].Checked = false
                }
            }
            $('[data-bindKey="' + bindKey + '"]').closest('[data-name="' + opre + '"]').find(".bar span").removeClass("cur");
            $('[data-bindKey="' + bindKey + '"][data-index="' + dataIndex + '"]').find("span").addClass("cur");
        }
    } else if (itemTap.ShowType == 2) {
        var filterRes = itemTap.RightsList.filter(function (i) { return i.CheckedM })
        itemTap.Checked = filterRes.length > 0
        itemTap.RightsList.forEach(function (i) {
            i.Checked = i.CheckedM
        })
        var tempItem_C = _discountModel.data[bindKey]
        var data = [], opre = tempItem_C.wrapName;
        var $wrap = $('[data-bindKey="' + bindKey + '"]').closest('[data-name="' + opre + '"]'), data = [], $itemList = $wrap.find(".bar.cur");
        $itemList.each(function () {
            var $that = $(this), dataValue = $that.attr('data-value'), dataKey = $that.find("em").html(), OrderRecord = $that.attr('data-orderrecord'), BindID = $that.attr("data-bindid");
            data.push({ RightsName: dataKey, RightsID: dataValue, OrderRecord: OrderRecord, BindID: BindID });
        });
        GenrateCheckInfo({ opre: opre, dataArray: data, isSingle: false });
    }

    // 互斥处理
    MutexHandle(bindKey)

    // 优惠结束与业务关联
    RefreshPrice()
}

//互斥处理
function MutexHandle(bindKey) {
    var curItem = _discountModel.data[bindKey]
    var _curItem = curItem.RightsList[0].OrderRecord
    if (_discountModel.discountLimitModel.MutexList && _discountModel.discountLimitModel.MutexList.length > 0) {
        _discountModel.discountLimitModel.MutexList.forEach(function (item, index) {
            if (item.OrderRecordList.indexOf(_curItem) > -1) {
                var needRecover = item.OrderRecordList.slice(0)
                item.OrderRecordList.forEach(function (itemL) {
                    if (_curItem != itemL) {
                        if (curItem.Checked) {
                            var bindid = _discountModel._mappingData["OrderRecord" + itemL]
                            var $tempItem = $('[data-bindid="' + bindid + '"]')
                            var tempItem = _discountModel.data[bindid]
                            if (tempItem != undefined) {
                                if ((tempItem.ShowType == 1 || tempItem.ShowType == 2)) {
                                    $tempItem.find(".js_itemlist_check").addClass("dis_none");
                                    $tempItem.find(".js_itemlist_nocheck").removeClass("dis_none");
                                }
                                $tempItem.addClass("disabled");
                                tempItem['disabled'] = true
                            }
                        } else {
                            // 当前项清除选中
                            for (var i = 0; i < _discountModel.discountLimitModel.MutexList.length; i++) {
                                var oldItemList = _discountModel.discountLimitModel.MutexList[i]
                                if (oldItemList.OrderRecordList.indexOf(_curItem) == -1 && oldItemList.OrderRecordList.indexOf(itemL) > -1) {
                                    for (var j = 0; j < oldItemList.OrderRecordList.length; j++) {
                                        if (oldItemList.OrderRecordList[j] != itemL) {
                                            var bindid = _discountModel._mappingData["OrderRecord" + oldItemList.OrderRecordList[j]]
                                            var tempItem = _discountModel.data[bindid]
                                            if (tempItem != undefined && tempItem.Checked) {
                                                needRecover.splice(needRecover.indexOf(itemL), 1)
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                })
                if (!curItem.Checked) {
                    needRecover.forEach(function (item) {
                        var bindid = _discountModel._mappingData["OrderRecord" + item]
                        var $tempItem = $('[data-bindid="' + bindid + '"]')
                        var tempItem = _discountModel.data[bindid]
                        if (tempItem != undefined) {
                            if (tempItem.ShowType == 1 || tempItem.ShowType == 2) {
                                $tempItem.find(".js_itemlist_check").removeClass("dis_none");
                                $tempItem.find(".js_itemlist_nocheck").addClass("dis_none");
                            }
                            $tempItem.removeClass("disabled");
                            tempItem['disabled'] = false
                        }
                    })
                }
            }
        })
    }
}

// 列表点击
function ListItemTap(obj) {
    var $this = $(obj)
    if ($this.hasClass("disabled") || $this.hasClass("disabled_zero")) {
        return;
    }
    var bindKey = $this.attr("data-bindid")

    //当前应支付金额
    var needPay = $(".needPay").text();
    if ($this.hasClass("js_itemcheck")) {
        if (!$this.hasClass("cur") && needPay == 0 && !discountClick) {
            parkfee.showDiscount();
            return;
        }
        this._discountModel.curBindKey = bindKey
        DisPreHandle(bindKey)
    } else if ($this.hasClass("js_itemlist")) {
        var $Select = $this.find(".js_itemSelect");
        if ($Select.length == 0 && needPay == 0 && !discountClick) {
            parkfee.showDiscount();
            return;
        }
        this._discountModel.curBindKey = bindKey
        var dataName = $this.attr("data-name");

        var $popWrap = $(".pointpop[data-name='" + dataName + "']");
        if ($popWrap.hasClass("js_multi")) {
            $popWrap.find(".bar").removeClass("cur");

            $Select.each(function (index, item) {
                var $nowItem = $(this), val = $nowItem.attr("data-value");
                $popWrap.find("[data-value='" + val + "']").addClass("cur");
            });
            var limitCount = parseInt($popWrap.attr("data-limit") || 0);
            if (limitCount > 0) {
                var nowLen = $Select.length || 0, $limitItem = $popWrap.find(".js_limit");
                $limitItem.html(limitCount - nowLen);
                if (limitCount <= nowLen) {
                    $popWrap.find(".bar:not(.cur)").addClass("disabled");
                } else {
                    $popWrap.find(".bar").removeClass("disabled");
                }
            }
        }
        OpenPop(dataName);
    }
}

// 弹框列表点击
function PopListItemTap(obj) {
    var $this = $(obj)
    var $wrap = $this.closest(".pointpop");
    if ($wrap.hasClass("js_single")) {
        var dataValue = $this.attr('data-value'), dataIndex = $this.attr('data-index'), dataKey = $this.find("em").html(), OrderRecord = $this.attr('data-orderrecord')
            , BindID = $this.attr("data-bindid"), data = [], opre = $wrap.attr("data-name");
        data.push({ RightsName: dataKey, RightsID: dataValue, OrderRecord: OrderRecord, BindID: BindID });
        if ($this.find(".cur").length > 0) {
            closePop();
            return
        }
        if (dataKey == '不使用') {
            var BindKey = $wrap.find(".bar").eq(1).attr("data-bindid") || ''
            DisPreHandle(BindKey, -1)
        } else {
            _discountModel.data[BindID].RightsList[dataIndex].CheckedM = true
            DisPreHandle(BindID, dataIndex)
        }
    } else if ($wrap.hasClass("js_multi")) {
        var limitCount = parseInt($wrap.attr("data-limit") || 0);
        if ($this.hasClass("disabled")) {
            return;
        }
        var BindID = $this.attr("data-bindid"), dataIndex = $this.attr('data-index');
        _discountModel.data[BindID].RightsList[dataIndex].CheckedM = !_discountModel.data[BindID].RightsList[dataIndex].CheckedM
        $this.toggleClass("cur");
        if (limitCount > 0) {
            var nowLen = $wrap.find(".cur.bar").length || 0, $limitItem = $wrap.find(".js_limit");
            $limitItem.html(limitCount - nowLen);
            if (limitCount <= nowLen) {
                $wrap.find(".bar:not(.cur)").addClass("disabled");
            } else {
                $wrap.find(".bar").removeClass("disabled");
            }
        }
    }
}

// 多选确定按钮事件
function MultiConfirm(obj) {
    var $this = $(obj)
    var $wrap = $this.closest(".pointpop"), $item = $wrap.find(".js_pop_listItem");
    var BindKey = $item.attr("data-bindkey")
    DisPreHandle(BindKey)
}

//关闭弹框
function closePop() {
    setTimeout(function () {
        $(".pinner").css({ bottom: "-432px" });;
    }, 200);
    setTimeout(function () {
        $(".mask").fadeOut();
        $(".pointpop").hide();
    }, 500);

    //$("body").css({
    //    position: 'static',
    //    overflowY: 'auto',
    //    width: '100%'
    //});
}

function calculateAM(listArray, res) {
    var list = listArray || [], result = res || { Amount: 0, Minutes: 0 };
    list.each(function () {
        var $this = $(this), RightsID = $this.attr("data-value") || "", bindID = $this.attr("data-bindid") || "";
        if (Object.keys(parkfee.data).length > 0 && parkfee.data.hasOwnProperty(bindID)) {
            var tempObj = parkfee.data[bindID], obj = RetrunItem(RightsID, tempObj.RightsList);
            if (obj != null) {
                if (obj.RightsType == 0) {
                    result.Amount += parseFloat(obj.Amount);
                } else if (obj.RightsType == 1) {
                    result.Minutes += parseFloat(obj.Minutes);
                }
            }
        }
    });
    return result;
}

//刷新计价(如果有时长优惠，调用后台查费抵扣金额，如果只有金额，前端进行计算)
function RefreshPrice(callback) {
    var res = GetDiscountResult();
    GetParkFee(res, callback);
    //if (parseFloat(res.Minutes) > 0) {
    //    GetParkFee(res, callback);
    //} else {
    //    RefreshPriceDom(null, null, res);
    //}
}

function GetDiscountResult() {
    var $List_check = $(".js_itemcheck.cur"), $List_select = $(".js_itemSelect");
    var res = calculateAM($List_check);
    res = calculateAM($List_select, res);
    return res;
}

//生成默认弹框第一选项的结果html
function GenrateCheckInfo_Default(option) {
    var opt = $.extend({}, { isSingle: true, dataArray: [], opre: "" }, option);
    var $wrap = $(".js_item"), $item = $wrap.find("[data-name='" + opt.opre + "']");
    console.log(opt);
    if (opt.dataArray.length > 0) {
        var html = new EJS({ text: $("#itemSelectHtml").html() }).render({
            data: {
                list: opt.dataArray
            }
        });
        if (opt.isSingle && opt.dataArray[0].RightsName == "不使用") {
            $item.find(".js_itemlist_check label").css({ "display": "inline" });
        } else {
            $item.append(html);
            $item.find(".js_itemlist_check label").css({ "display": "none" });
        }
    } else {
        $item.find(".js_itemlist_check label").css({ "display": "inline" });
    }
}

//生成弹框选项的结果html
function GenrateCheckInfo(option) {
    var opt = $.extend({}, { isSingle: true, dataArray: [], opre: "" }, option);
    if (opt.opre == "") { return; }
    var $wrap = $(".js_item"), $item = $wrap.find("[data-name='" + opt.opre + "']");
    $item.find(".js_itemSelect").remove();
    //console.log(opt);
    if (opt.dataArray.length > 0) {
        var html = new EJS({ text: $("#itemSelectHtml").html() }).render({
            data: {
                list: opt.dataArray
            }
        });
        if (opt.isSingle && opt.dataArray[0].RightsName == "不使用") {
            $item.find(".js_itemlist_check label").css({ "display": "inline" });
        } else {
            $item.append(html);
            $item.find(".js_itemlist_check label").css({ "display": "none" });
        }
    } else {
        $item.find(".js_itemlist_check label").css({ "display": "inline" });
    }
    closePop();
    //RefreshPrice();
}

//获取当前生成的弹框data-name的值
function GetOpreClass(className) {
    var name = className || "pointpop";
    var indexNum = $("." + name).length || 0;
    return name + "_" + indexNum;
}

//生成勾选，单选，多选
function GenrateHtml(option) {
    var opt = $.extend({}, { js_item: ".js_item", js_item_list: ".wrap", ShowType: 0, RuleName: "优惠规则名称", Status: true, RightsList: [{ RightsName: "优惠项名称", RightsID: 10, RightsType: 0, Minutes: 0, Amount: 0 }] }, option);
    // js_item 为优惠列表的父层，js_item_list为弹出层的兄弟节点
    //console.log(opt);
    var HtmlContain = ["CheckHtml", "SingleHtml", "MultiHtml", "SingleCheckHtml"];//对应section的ID
    opt.opra = GetOpreClass();
    var html = new EJS({ text: $("#" + HtmlContain[opt.ShowType]).html() }).render({ data: opt });
    switch (opt.ShowType) {
        case 0:
            $("" + opt.js_item).append(html);
            break;
        case 1:
        case 2:
            var tempHtml = new EJS({ text: $("#" + HtmlContain[3]).html() }).render({ data: opt });
            $("" + opt.js_item).append(tempHtml);
            $("" + opt.js_item_list).after(html);
            break;
    }
    return opt.opra;
}

//根据优惠金额查询费用
function GetParkFee(data, callback) {
    var postData = {
        MallID: $mid,
        ParkID: parkid,
        UID: uid,
        PlateNo: plate != null ? decodeURIComponent(plate) : "",
        Barcode: barcode != null ? barcode : "",
        FreeMinutes: data.Minutes,
        FreeAmount: data.Amount
    };

    invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeV3", postData, {
        successCallback: function (res) {
            RefreshPriceDom(res, callback);
        },
        errorCallback: function (res) {
            var msg = "";
            if (res.e != null) {
                msg = res.e;
            }
            else {
                msg = "请求失败";
            }
            //车场特殊错误弹窗处理
            if (res.m == 1157) {
                ui_ctrl.mcDialog(msg, "确认", function () {
                    window.location.reload();
                });
                return false;
            }

            if (res.m == 1129) {
                newGoToPage(CreateWholeUrl("/ParkFee/FeeSnapShot?orderid=" + res.d.WaitPayOrderId + "&pid=" + parkid));
            } else {
                newGoToPage(CreateWholeUrl("/Message/Message?msg=" + msg + "&pid=" + parkid));
            }

        },
        showLoadingFun: function () {
            lib.showLoading();
        },
        hideLoadingFun: function () {
            lib.hideLoading();
        }
    }, 1);
}

//更新费用信息
function RefreshPriceDom(res, callback, data) {
    //console.log(res);
    if (res != null && res.d != null) {
        $("#entrytime").text(res.d.EntryTime);
        $("#parkingminutes").text(revert_00(res.d.ParkingMinutes));

        var parkingTotalFee = parseFloat(res.d.ParkingTotalFee / 100.0).toFixedNew(2);
        var parkingFee = parseFloat(res.d.ParkingFee / 100.0).toFixedNew(2);
        var needPayAmount = parseFloat(res.d.NeedPayAmount / 100.0).toFixedNew(2);
        var paidAmount = parseFloat(res.d.PaidAmount / 100.0).toFixedNew(2);
        var deduction = parkingFee - needPayAmount;

        $(".needPay").text(needPayAmount > 0 ? needPayAmount : 0);
        $(".needPayAmount span").text(needPayAmount > 0 ? needPayAmount : 0);
        //$(".needPayAmount span").text(parkingFee);
        $("#parkingfee").text((parkingTotalFee > 0 ? parkingTotalFee : 0) + "元");
        $("#paidamount").text("-" + paidAmount + "元");

        $("#deduAmount").text();

        if (needPayAmount == 0) {
            $(".btnPay .btn_text").text("确定");
        }
        else {
            $(".btnPay .btn_text").text("立即付款");
        }


        if (needPayAmount != parkingTotalFee) {
            $(".apay-amount .js_zje").show();
        } else {
            $(".apay-amount .js_zje").hide();
        }

        if (paidAmount > 0) {
            $(".apay-amount .js_yfje").show();
        } else {
            $(".apay-amount .js_yfje").hide();
        }

        if (deduction > 0) {
            $("#deduAmount").text('-' + deduction.toFixedNew(2) + "元");
            $(".deduction").show();
        } else {
            $(".deduction").hide();
        }

        _discountModel.NeedPayAmount = res.d.NeedPayAmount

        // 0元限制接入
        if (_discountModel._isHasZero) {
            for (var i = 0; i < _discountModel.ZeroLimit.length; i++) {
                var curZeroItem = _discountModel.ZeroLimit[i]
                if (_discountModel.curBindKey == curZeroItem.BindKey && i < _discountModel.ZeroLimit.length - 1) {
                    _discountModel.curBindKey = _discountModel.ZeroLimit[i + 1]
                }
            }
            ZeroHandle()
        }

        // 智选接入
        if (!_discountModel._isFinished_ic) {
            Intelligent()
        }

        //0元进入
        if (parkingFee == 0) {
            location.reload();
            return;
        }

        if (typeof (callback) == "function") {
            callback();
        }
    } else {
        var parkingFee = parseFloat($(".needPayAmount span").text());
        var needPayAmount = (parkingFee - parseFloat(data.Amount / 100.0)).toFixedNew(2);
        var deduction = parkingFee - needPayAmount;
        if (needPayAmount < 0) {
            deduction = parkingFee;
            needPayAmount = 0;
        }
        $(".needPay").text(needPayAmount);
        if (deduction > 0) {
            $("#deduAmount").text('-' + deduction.toFixedNew(2) + "元");
            $(".deduction").show();
        } else {
            $(".deduction").hide();
        }


        if (parkingFee == 0) {
            location.reload();
            return;
        }
    }
}

function RetrunItem(rightID, arr) {
    var ID = rightID || "", arrItem = arr || [], length = arrItem.length;
    if (ID == "" || length == 0) {
        return null;
    }
    for (var i = 0; i < length; i++) {
        if (rightID == arrItem[i].RightsID) {
            return arrItem[i];
        }
    }
}

function GetRightsModelListV3() {
    var $List_check = $(".js_itemcheck.cur"), $List_select = $(".js_itemSelect"), result = { Amount: 0, Minutes: 0, RightsModelList: [] };
    $List_check.each(function () {
        var $this = $(this), RightsID = $this.attr("data-value") || "", bindID = $this.attr("data-bindid") || "", RuleName = $this.attr("data-rulename") || "";
        if (Object.keys(parkfee.data).length > 0 && parkfee.data.hasOwnProperty(bindID)) {
            var tempObj = parkfee.data[bindID], obj = RetrunItem(RightsID, tempObj.RightsList);
            if (obj != null) {
                if (obj.RightsType == 0) {
                    result.Amount += parseFloat(obj.Amount);
                } else if (obj.RightsType == 1) {
                    result.Minutes += parseFloat(obj.Minutes);
                }
                var temp = { RuleShowType: (tempObj.RuleShowType || 0), RightsID: RightsID, RightsType: obj.RightsType, Amount: obj.Amount, Minutes: obj.Minutes, RightsName: tempObj.RuleName, OrderRecord: obj.OrderRecord };
                result.RightsModelList.push(temp);
            }
        }
    });
    var RightsModelList_Mutil = []
    $List_select.each(function () {
        var temp = {}
        var $this = $(this), RightsID = $this.attr("data-value") || "", bindID = $this.attr("data-bindid") || "", RuleName = $this.attr("data-rulename") || "";
        if (Object.keys(parkfee.data).length > 0 && parkfee.data.hasOwnProperty(bindID)) {
            var tempObj = parkfee.data[bindID], obj = RetrunItem(RightsID, tempObj.RightsList);
            if (obj != null) {
                if (obj.RightsType == 0) {
                    result.Amount += parseFloat(obj.Amount);
                } else if (obj.RightsType == 1) {
                    result.Minutes += parseFloat(obj.Minutes);
                }
                var temp = { RightsID: RightsID, RightsType: obj.RightsType, Amount: obj.Amount, Minutes: obj.Minutes, RightsName: tempObj.RuleName, OrderRecord: obj.OrderRecord };
                RightsModelList_Mutil.push(temp)
                //result.RightsModelList.push(temp);
            }
        }
    });
    var OrderRecordArr = []
    //RightsModelList_Mutil.push({ RightsID: 'RightsID', OrderRecord: 'obj.OrderRecord', RightsType: 'obj.RightsType', Amount: 'obj.Amount', Minutes: 'obj.Minutes', RightsName: 'tempObj.RuleName' });
    RightsModelList_Mutil.forEach(function (item) {
        if (OrderRecordArr.indexOf(item.OrderRecord) > -1) {
            return false
        }
        OrderRecordArr.push(item.OrderRecord);
        var tempArr = RightsModelList_Mutil.filter(function (itemT) { return itemT.OrderRecord == item.OrderRecord })
        var AmountTotal = 0, MuniteTotal = 0, RightsIDstr = '';
        for (var i = 0, len = tempArr.length; i < len; i++) {
            AmountTotal += tempArr[i].Amount;
            MuniteTotal += tempArr[i].Minutes;
            RightsIDstr += tempArr[i].RightsID + (i == len - 1 ? '' : ',');
        }
        var temp = { RightsID: RightsIDstr, RightsType: item.RightsType, Amount: AmountTotal, Minutes: MuniteTotal, RightsName: item.RightsName, OrderRecord: item.OrderRecord };
        result.RightsModelList.push(temp);
    })
    return result;
}

function GetRightsModelList() {
    var $List_check = $(".js_itemcheck.cur"), $List_select = $(".js_itemSelect"), result = { Amount: 0, Minutes: 0, RightsModelList: [] };
    $List_check.each(function () {
        var $this = $(this), RightsID = $this.attr("data-value") || "", bindID = $this.attr("data-bindid") || "", RuleName = $this.attr("data-rulename") || "";
        if (Object.keys(parkfee.data).length > 0 && parkfee.data.hasOwnProperty(bindID)) {
            var tempObj = parkfee.data[bindID], obj = RetrunItem(RightsID, tempObj.RightsList);
            if (obj != null) {
                if (obj.RightsType == 0) {
                    result.Amount += parseFloat(obj.Amount);
                } else if (obj.RightsType == 1) {
                    result.Minutes += parseFloat(obj.Minutes);
                }
                var temp = { RightsID: RightsID, RightsType: obj.RightsType, Amount: obj.Amount, Minutes: obj.Minutes, RightsName: tempObj.RuleName, OrderRecord: obj.OrderRecord };
                result.RightsModelList.push(temp);
            }
        }
    });
    $List_select.each(function () {
        var $this = $(this), RightsID = $this.attr("data-value") || "", bindID = $this.attr("data-bindid") || "", RuleName = $this.attr("data-rulename") || "";
        if (Object.keys(parkfee.data).length > 0 && parkfee.data.hasOwnProperty(bindID)) {
            var tempObj = parkfee.data[bindID], obj = RetrunItem(RightsID, tempObj.RightsList);
            if (obj != null) {
                if (obj.RightsType == 0) {
                    result.Amount += parseFloat(obj.Amount);
                } else if (obj.RightsType == 1) {
                    result.Minutes += parseFloat(obj.Minutes);
                }
                var temp = { RightsID: RightsID, RightsType: obj.RightsType, Amount: obj.Amount, Minutes: obj.Minutes, RightsName: tempObj.RuleName, OrderRecord: obj.OrderRecord };
                result.RightsModelList.push(temp);
            }
        }
    });
    return result;
}

function DisabledItem() {
    $(".js_item .js_itemcheck").removeClass("cur").addClass('disabled');
    $(".js_item .js_itemlist").removeClass("cur").addClass('disabled');
    $(".js_item .js_itemlist .js_itemlist_check").addClass('dis_none');
    $(".js_item .js_itemlist .js_itemlist_nocheck").removeClass("dis_none");
    $(".js_item .itemcheck").removeClass("cur").addClass('disabled');
}

var parkfee = {
    isFirst: false,
    hasDiscount: false,
    data: {},
    initFirst: function () {
        //初始化事件

        //支付
        $(document).on("click", ".btnPay", function () {
            if ($(".btnPay").hasClass("disabled"))
                return false;
            parkfee.payparkfeeV3();
            //parkfee.payparkfeenoGet();
        });

        //点击.bar选项响应
        $(document).on('click', '.bar_Old', function () {
            var $this = $(this);
            if ($this.hasClass("disabled")) {
                return;
            }
            //当前应支付金额
            var needPay = $(".needPay").text();

            if ($this.hasClass("js_itemcheck")) {
                if (!$this.hasClass("cur") && needPay == 0 && !discountClick) {
                    parkfee.showDiscount();
                    return;
                }
                $this.toggleClass("cur");
                RefreshPrice();
            } else if ($this.hasClass("js_itemlist")) {
                var $Select = $this.find(".js_itemSelect");
                if ($Select.length == 0 && needPay == 0 && !discountClick) {
                    parkfee.showDiscount();
                    return;
                }
                var dataName = $this.attr("data-name");
                //closePop();

                var $popWrap = $("[data-name='" + dataName + "']");
                if ($popWrap.hasClass("js_multi")) {
                    $popWrap.find(".bar").removeClass("cur");

                    $Select.each(function (index, item) {
                        var $nowItem = $(this), val = $nowItem.attr("data-value");
                        $popWrap.find("[data-value='" + val + "']").addClass("cur");
                    });
                }
                OpenPop(dataName);
            } else {
                var $wrap = $this.closest(".pointpop");
                if ($wrap.hasClass("js_single")) {
                    $wrap.find(".bar span").removeClass("cur");
                    $this.find("span").addClass("cur");
                    var dataValue = $this.attr('data-value'), dataKey = $this.find("em").html(), OrderRecord = $this.attr('data-orderrecord')
                        , BindID = $this.attr("data-bindid"), data = [], opre = $wrap.attr("data-name");
                    data.push({ RightsName: dataKey, RightsID: dataValue, OrderRecord: OrderRecord, BindID: BindID });
                    //var dataValue = $this.attr('data-value'), dataKey = $this.find("em").html(), RightsType = $this.attr('data-type'), OrderRecord = $this.attr('data-orderrecord')
                    //    , BindID = $this.attr("data-bindid"), Minutes = $this.attr('data-munite'), Amount = $this.attr('data-amount'), data = [], opre = $wrap.attr("data-name"), BindID = $this.attr("data-bindid");
                    //data.push({ RightsName: dataKey, RightsID: dataValue, RightsType: RightsType, Minutes: Minutes, Amount: Amount, OrderRecord: OrderRecord, BindID: BindID });
                    GenrateCheckInfo({ opre: opre, dataArray: data });
                } else if ($wrap.hasClass("js_multi")) {
                    var limitCount = parseInt($wrap.attr("data-limit") || 0);
                    if ($this.hasClass("disabled")) {
                        return;
                    }
                    $this.toggleClass("cur");
                    if (limitCount > 0) {
                        var nowLen = $wrap.find(".cur.bar").length || 0, $limitItem = $wrap.find(".js_limit");
                        $limitItem.html(limitCount - nowLen);
                        if (limitCount <= nowLen) {
                            $wrap.find(".bar:not(.cur)").addClass("disabled");
                        } else {
                            $wrap.find(".bar").removeClass("disabled");
                        }
                    }
                }
            }
        });

        //多选项“确定”按钮点击
        $(document).on("click", ".js_multi_btn_Old", function () {
            var $this = $(this), $wrap = $this.closest(".pointpop"), data = [], $itemList = $wrap.find(".bar.cur"), opre = $wrap.attr("data-name");;
            $itemList.each(function () {
                //var $that = $(this), dataValue = $that.attr('data-value'), dataKey = $that.find("em").html(), RightsType = $that.attr('data-type')
                //    , Minutes = $that.attr('data-munite'), Amount = $that.attr('data-amount'), OrderRecord = $that.attr('data-orderrecord'), BindID = $that.attr("data-bindid");
                //data.push({ RightsName: dataKey, RightsID: dataValue, RightsType: RightsType, Minutes: Minutes, Amount: Amount, OrderRecord: OrderRecord, BindID: BindID});
                var $that = $(this), dataValue = $that.attr('data-value'), dataKey = $that.find("em").html(), OrderRecord = $that.attr('data-orderrecord'), BindID = $that.attr("data-bindid");
                data.push({ RightsName: dataKey, RightsID: dataValue, OrderRecord: OrderRecord, BindID: BindID });
            });
            GenrateCheckInfo({ opre: opre, dataArray: data, isSingle: false });
        });


        //点击遮盖层
        $(document).on("click", ".mask", function () {
            if ($(this).closest(".js_multi").length > 0) {
                //return;
            }
            closePop();
        });

        //点击优惠列表
        $(document).on('click', '.js_listItem', function () {
            ListItemTap(this);
        });

        //点击弹框列表
        $(document).on('click', '.js_pop_listItem', function () {
            PopListItemTap(this);
        });

        //多选项“确定”按钮点击
        $(document).on('click', '.js_multi_btn', function () {
            MultiConfirm(this);
        });
    },
    first: function () {

        //初始判断，如果没有车牌也没有小票号，直接进入报错页
        if ($.trim(plate) == "" && $.trim(barcode) == "") {
            var url = CreateWholeUrl("/Error/Error?pid=" + parkid + "&msg=") + ("请输入车牌或者小票号");
            newGoToPage(url);
            return;
        }

        //处理滚动条固定，需要之前记录滚动位置
        $(document).scroll(function () {
            if ($(".mask").is(":visible")) {
                $(document).scrollTop(topScroll);
            }
        });
        //初始化下单按钮
        load_mask.hideMask();
        canPayAgain = true;
        var $btnPay = $("#btnPay");
        $btnPay.removeClass(btn_disClass).find(".btn_text").html("立即付款");

        //lib.showLoading();

        var postData = {
            MallID: $mid,
            ParkID: parkid,
            PlateNo: plate != null ? decodeURIComponent(plate) : "",
            Barcode: barcode != null ? barcode : "",
            IsVerifyWaitPay: true,
            UUID: getLightUID()
        };
        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeInit", postData, {
            successCallback: function (res) {
                // 初始化信息
                parkfee.init(res);

                //if (!(!res.d.IsShowParkZeroPay && res.d.ParkingFee == 0)) {
                //    //获取优惠信息
                //    parkfee.getDiscount(res.d.NeedPayAmount);
                //}

                //历史车牌添加
                parkfee.addHistorty();
            },
            errorCallback: function (res) {
                if (res != undefined && res.m != undefined) {
                    if (res.m == 1129) {//有一笔待支付缴费订单
                        var barcodeT = res.d.Barcode
                        var objTemp = {
                            FreeAmount: Math.signFigures(res.d.FreeAmount / 100.0),
                            PlateNo: res.d.PlateNo,
                            ParkingFee: Math.signFigures(res.d.ParkingFee / 100.0),
                            Barcode: barcodeT.length > 12 ? barcodeT.substring(0, 4) + '......' + barcodeT.substring(barcodeT.length - 4) : barcodeT,
                        };
                        var str = new EJS({ text: $("#waitPayHtml").html() }).render({ data: objTemp });
                        ui_ctrl.mcConfirm(str, "您有一笔待支付缴费订单", function () {
                            var url = CreateWholeUrl("/ParkFee/FeeSnapShot?pid=" + parkid + "&orderid=" + res.d.WaitPayOrderId);
                            location.replace(url);
                        }, "查看订单", function () {
                            parkfee.cancelOrder(res.d.WaitPayOrderId);
                        }, "取消订单");
                        return;
                    } else {
                        var msg = (res.e || "查询结果：向停车场查询到该车牌的停车信息无响应");
                        if (msg.indexOf("查询结果：") == -1) {
                            msg = "查询结果：" + msg;
                        }
                        var url = CreateWholeUrl("/Error/Error?pid=" + parkid + "&msg=") + encodeURIComponent(msg);
                        newGoToPage(url);
                        return;
                    }
                } else {
                    var url = CreateWholeUrl("/Error/Error?pid=" + parkid + "&msg=") + encodeURIComponent("查询结果：" + ("向停车场查询到该车牌的停车信息无响应"));
                    newGoToPage(url);
                    return;
                }
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);




        return false

        var postData = {
            pid: parkid,
            plate: plate != null ? decodeURIComponent(plate) : "",
            barcode: barcode != null ? barcode : ""
        };
        $.ajax({
            type: "POST",
            url: CreateWholeUrl("/ParkFee/GetParkFeeInit?_token=" + (util.getQueryString($TokenName) || "")),
            data: postData,
            dataType: "json",
            success: function (res) {
                console.log(res);
                lib.hideLoading();
                if (res.success) {
                    var ParkFeeData = JSON.parse(res.ParkFee);
                    parkfee.init(ParkFeeData);
                    //历史车牌添加
                    parkfee.addHistorty();
                    if (ParkFeeData.m == -1) {
                        //用户中心无法访问，此处处理
                    }
                }
                else {
                    if (res.code == 1129) {
                        var str = new EJS({ text: $("#waitPayHtml").html() }).render({ data: JSON.parse(res.resObj) });
                        ui_ctrl.mcConfirm(str, "您有一笔待支付缴费订单", function () {
                            var url = res.url;
                            location.replace(url);
                        }, "查看订单", function () {
                            parkfee.cancelOrder(res.orderid);
                        }, "取消订单");
                        return;
                    }
                    if (res.timeout == 1) {
                        var url = CreateWholeUrl("/Error/Error?pid=" + parkid + "&msg=") + "查询结果：" + ("向停车场查询到该车牌的停车信息无响应");
                        newGoToPage(url);
                        return;
                    }
                    var url = res.url;
                    location.replace(url);
                    return;
                    //newGoToPage(url);
                }
            }
        });

    },
    getDiscount: function (NeedPayAmount, ParkingMinutes, ExtendFields, canUse) { // 获取优惠核心的优惠列表
        var postData = {
            MallID: $mid,
            BusiType: 0,
            BusiID: parkid,
            NeedPayAmount: NeedPayAmount,
            ParkingMinutes: ParkingMinutes,
            ExtendFields: ExtendFields
        };
        _discountModel.NeedPayAmount_Origin = NeedPayAmount
        _discountModel.NeedPayAmount = NeedPayAmount
        invokeAPI($SiteDomain_Discount_API + "DiscountCore/QueryEn", {
            Data: JsonHandle(postData)
        }, {
            successCallback: function (res) {
                parkfee.discountInit(res.d, canUse);
            },
            errorCallback: function (res) {
                debugger


            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    discountInit: function (res, canUse) {
        var needUse = canUse || false
        var dataArray = res.RightsRuleModelList || [], len = dataArray.length, isShow = false, intelligentChoice = [], zeroLimit = [], _mappingData = {};
        // 标准优惠规则，去除原有Check
        var StandOrderRecordList = ['1', '2', '3', '4', '5']
        parkfee.data = {};
        // 清空原有的优惠项
        $(".js_item").html("");
        for (var i = 0; i < len; i++) {
            //debugger
            if (dataArray[i] != null && dataArray[i].IsShow) {
                var count = Object.keys(parkfee.data).length + 1, key = "key_" + count;
                dataArray[i].BindID = key;
                parkfee.data[key] = dataArray[i];

                _discountModel.data[key] = dataArray[i];

                //将以前标准优惠默认选中更新到智选中
                if (dataArray[i].RightsList.length > 0 && dataArray[i].Checked && dataArray[i].Status && StandOrderRecordList.indexOf(dataArray[i].RightsList[0].OrderRecord) == -1) {
                    dataArray[i].IsIntellegent = true
                    dataArray[i].IntellegentType = 1
                }
                dataArray[i].Checked = false

                var opre = GenrateHtml(dataArray[i]);
                dataArray[i].wrapName = opre;

                //仅支持”勾选“默认
                //if (dataArray[i].ShowType == 0 && dataArray[i].Checked) {
                //    needRefresh = true;
                //}

                if (dataArray[i].RightsList.length > 0) {
                    _mappingData["OrderRecord" + dataArray[i].RightsList[0].OrderRecord] = key;
                }

                if (dataArray[i].IsIntellegent) {
                    intelligentChoice.push(key)
                }

                if (_isDebug && (i == 3 || i == 4)) {
                    dataArray[i].IsIntellegent = true
                    intelligentChoice.push(key)
                    dataArray[i].IsZeroLimit = true
                    zeroLimit.push(key)
                    _discountModel._isHasZero = true
                }

                if (dataArray[i].IsZeroLimit) {
                    zeroLimit.push(key)
                    _discountModel._isHasZero = true
                }

                isShow = true;
                if (dataArray[i].Status) {
                    parkfee.hasDiscount = true
                }
            }
        }
        _discountModel.RightsRuleModelList = dataArray
        var discountLimitModel = {
            MutexList: res.DiscountLimit.MutexList || [],
            UpperList: res.DiscountLimit.UpperList || []
        };
        if (_isDebug) {
            //discountLimitModel.MutexList = [{ OrderRecordList: ["2", "3", "4"] }]
            //discountLimitModel.UpperList = [{ OrderRecordList: [ "2", "3", "4"], UpperAmount: 600 }]

        }
        _discountModel.discountLimitModel = discountLimitModel;
        _discountModel._mappingData = _mappingData;
        _discountModel.IntelligentChoice = intelligentChoice;
        _discountModel.ZeroLimit = zeroLimit;
        if (needUse) {
            if (isShow) {
                $('.deductype').show();
                DisabledItem()
            } else {
                $('.deductype').hide();
            }
            return
        }
        if (isShow) {
            $('.deductype').show();
            if (_discountModel._isHasZero) {
                // 首次加载0元限制
                if (_discountModel.ZeroLimit && _discountModel.ZeroLimit.length > 0) {
                    _discountModel.curBindKey = _discountModel.ZeroLimit[0]
                }
                ZeroHandle()
            }
            if (intelligentChoice.length > 0) {
                _discountModel._isFinished_ic = false
                Intelligent()
            }
        } else {
            $('.deductype').hide();
        }

    },
    cancelOrder: function (waitId) {
        var postData = {
            MallID: $mid,
            OrderID: waitId
        };
        invokeAPI($SiteDomain_API + "ParkFee/CancelOrderV3", postData, {
            successCallback: function (res) {
                ui_ctrl.mcDialog("订单取消成功，请重新下单", "确认", function () {
                    var url = CreateWholeUrl("/ParkFee/FeeDetails?pid=" + parkid + "&plate=" + plate + "&barcode=" + barcode);
                    location.replace(url);
                });
            },
            errorCallback: function (res) {
                var msg = "";
                if (res.e != null) {
                    msg = res.e;
                }
                else {
                    msg = "请求失败";
                }
                ui_ctrl.mcDialog(msg + "，请重新下单", "确认", function () {
                    newGoToPage(CreateWholeUrl("/Home/Index?pid=" + parkid));
                });
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    addHistorty: function () {
        var postData = {
            MallID: $mid,
            ParkID: parkid,
            PlateNo: plate != null ? decodeURIComponent(plate) : "",
            OpenId: util.getCookie("_wx_authid")
        };

        invokeAPI($SiteDomain_API + "ParkFee/AddCommonPlate", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null && res.d.length > 0) {

                }
            },
            errorCallback: function (res) {
            }
        }, 1);
    },
    showDiscount: function () {
        discountClick = true;
        //return;
        ui_ctrl.mcAlert("当前选择的优惠内容已足够抵扣停车费，不必再选择额外的优惠", "提示", function () {
            return;
        }, "确认");
        $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
    },
    payparkfeeV3: function () {
        try {
            var $btnPay = $("#btnPay");
            if ($btnPay.hasClass(btn_disClass)) {
                return;
            }
            var parkid = util.getQueryString("pid");//停车场ID
            if (parkid == "") {
                parkid = 1;
            }
            var result = GetRightsModelListV3();
            console.log(result);
            var OrderPrice = Math.signFigures(parseFloat($(".needPay").text()) * 100.0);
            if (OrderPrice >= 100 && result.Amount == 0 && result.Minutes == 0 && parkfee.hasDiscount) {
                ui_ctrl.mcConfirm("建议您选择使用优惠以抵扣停车费", "尚有优惠未使用", function () {

                }, "去选优惠", function () {
                    parkfee.confirmPay()
                }, "继续付款");
            } else {
                parkfee.confirmPay()
            }
        } catch (e) {
            var postData1 = {
                MallID: $mid,
                ParkID: 1,
                PlateNo: decodeURIComponent(e.stack || '错误信息'),
                Barcode: e.message || '错误信息',
                IsVerifyWaitPay: false
            };
            invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeInit", postData1, {
                successCallback: function (res) {
                },
                errorCallback: function (res) {
                }
            }, 1);
        }
    },
    confirmPay: function () {
        try {
            var $btnPay = $("#btnPay");
            var result = GetRightsModelListV3();
            console.log(result);
            if (canPayAgain) {
                canPayAgain = false;
                var textContent = $btnPay.find(".btn_text").html();
                load_mask.showMask();
                $btnPay.addClass(btn_disClass).find(".btn_text").html("下单中");
                var OrderPrice = Math.signFigures(parseFloat($(".needPay").text()) * 100.0);
                var DataObj = {
                    MallID: $mid,
                    ParkID: parkid,
                    UID: uid,
                    UUID: getLightUID(),
                    OpenId: util.getCookie("_wx_authid"),
                    MCOpenId: util.getCookie("MCOpendID"),
                    PlateNo: plate != null ? decodeURIComponent(plate) : "",
                    Barcode: barcode != null ? barcode : "",
                    OrderID: 0,
                    FreeMinutes: result.Minutes,
                    FreeAmount: result.Amount,
                    OrderPrice: OrderPrice,
                    RightsModelList: result.RightsModelList,
                    ReturnUrl: (($SiteDomain.indexOf('https://') > -1 || $SiteDomain.indexOf('http://') > -1) ? $SiteDomain : "https://") + $SiteDomain + $mid + "/Order/PayResult?orderid="
                };
                invokeAPI($SiteDomain_API + "ParkFee/PayFeeV31En", {
                    Data: JsonHandle(DataObj)
                }, {
                    timeout: 60000,//60秒超时
                    successCallback: function (res) {
                        if (util.isNullOrEmpty(res.d.PayOrderId)) {
                            var url = CreateWholeUrl("/Order/PayResult?orderid=" + res.d.OrderID + "&pid=" + parkid);
                            newGoToPage(url);
                            return;
                        }
                        else {
                            var route = uid > 0 ? "/Pay/PayOrder?id=" : "/Pay/PayOrderNoLogin?id=";
                            var payUrl = $PayCenter + $mid + route + res.d.PayOrderId;
                            var url = CreateWholeUrl("/ParkFee/FeeTemp?url=" + encodeURIComponent(payUrl));
                            newGoToPage(url);
                            return;
                        }
                    },
                    errorCallback: function (res) {
                        if (res.statusText == 'timeout') {
                            ui_ctrl.mcAlert("向停车场核对停车费用无响应，请重试", "核对停车费用失败", function () {
                                location.reload();
                                return;
                            }, "确认");
                            $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
                        } else {
                            if (res.m == 1125) {//价格有误
                                ui_ctrl.mcAlert("抱歉，停车费已变动，请重新确认订单后尽快付款", "停车费已变动", function () {
                                    canPayAgain = true;
                                    $btnPay.removeClass(btn_disClass).find(".btn_text").html(textContent);
                                    parkfee.first();
                                    return;
                                }, "确认");
                                $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
                            } else if (res.m == 1134) {//支付预下单失败
                                var url = CreateWholeUrl("/Order/PayResult?orderid=" + res.d.OrderID + "&pid=" + parkid);
                                newGoToPage(url);
                                return;
                            }
                            else if (res.m == 1166) {//0元停车费
                                location.reload();
                                return;
                            }
                            else {
                                var content = decodeURIComponent(res.e || "");
                                var temp = content.replace(/<\/?.+?>/g, "");
                                var message = temp.replace(/ /g, "");
                                var url = CreateWholeUrl("/Error/Error?msg=" + message + "&pid=" + parkid);
                                newGoToPage(url);
                                return;
                            }
                            canPayAgain = false;
                        }
                    },
                    showLoadingFun: function () {
                        lib.showLoading();
                    },
                    hideLoadingFun: function () {
                        lib.hideLoading();
                    }
                });
            }
        } catch (e) {
            canPayAgain = false;
            var postData1 = {
                MallID: $mid,
                ParkID: 0,
                PlateNo: decodeURIComponent(e.stack || '错误信息'),
                Barcode: e.message || '错误信息',
                IsVerifyWaitPay: false
            };
            invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeInit", postData1, {
                successCallback: function (res) {
                },
                errorCallback: function (res) {
                }
            }, 1);
        }
    },
    init: function (res) {
        try {
            getLightUID(addUuidInfo);
        } catch (e) {
        }
        //初始判断，如果没有车牌也没有小票号，直接进入报错页
        if ($.trim(plate) == "" && $.trim(barcode) == "") {
            var url = CreateWholeUrl("/Error/Error?pid=" + parkid + "&msg=") + ("请输入车牌或者小票号");
            newGoToPage(url);
            return;
        }

        // 初始化基本数据
        parkfee.initdata(res, function () {
            //if (isVerifyWaitPay && (res.d.WaitPayOrderId != 0)) {
            //    ui_ctrl.mcConfirm("您有待支付的订单", "", function () {
            //        newGoToPage(CreateWholeUrl("/ParkFee/FeeSnapShot?orderid=" + res.d.WaitPayOrderId + "&pid=" + parkid));
            //    }, "去支付", function () { isVerifyWaitPay = false;}, "取消");
            //}
        });

        //GenrateHtml();

        //GenrateHtml({ RuleName: "会员权益", Status: false, RightsList: [{ RightsName: "消费200元抵扣10元", RightsID: 10, RightsType: 1, Minutes: 45 }] });

        //GenrateHtml({ RuleName: "积分抵扣", ShowType: 1, Status: false, ListTips: "积分可用", RightsList: [{ RightsName: "600积分抵扣45分钟", RightsID: 10, RightsType: 1, Minutes: 45 }, { RightsName: "500积分抵扣40分钟", RightsID: 9, RightsType: 1, Minutes: 40 }, { RightsName: "400积分抵扣35分钟", RightsID: 8, RightsType: 1, Minutes: 35 }] });

        //GenrateHtml({ RuleName: "商场停车券", ShowType: 2, Status: true, ListTips: "券可用", PanelTips: "最多使用2张", SelectedMaxCount: 2, RightsList: [{ RightsName: "1小时停车券", RightsID: 1, RightsType: 1, Minutes: 60 }, { RightsName: "2小时停车券", RightsID: 2, RightsType: 1, Minutes: 120 }, { RightsName: "3元停车券", RightsID: 3, RightsType: 0, Amount: 3 }] });
    },
    initDiscount: function (datalist) {
        var dataArray = datalist || [], len = dataArray.length, isShow = false;
        parkfee.data = {};
        for (var i = 0; i < len; i++) {
            //console.log(dataArray[i]);
            if (dataArray[i] != null && dataArray[i].IsShow) {
                var count = Object.keys(parkfee.data).length + 1, key = "key_" + count;
                dataArray[i].BindID = key;
                parkfee.data[key] = dataArray[i];
                var opre = GenrateHtml(dataArray[i]);
                if (dataArray[i].ShowType == 0 && dataArray[i].Checked) {//仅支持”勾选“默认
                    needRefresh = true;
                }
                //if (dataArray[i].ShowType != 0 && dataArray[i].Checked) {//多选，”勾选“，需要产生选项（默认一个）
                //    multiRefesh = true;
                //    if (dataArray[i].RightsList != null && dataArray[i].RightsList.length > 0) {
                //        var arrayTemp = [];
                //        dataArray[i].RightsList[0].BindID = key;
                //        arrayTemp.push(dataArray[i].RightsList[0]);
                //        GenrateCheckInfo_Default({ opre: opre, dataArray: arrayTemp });
                //    }
                //}
                isShow = true;
            }
        }
        //console.log(parkfee.data);
        !isShow && $('.deductype').hide();
    },
    initdata: function (res, callback) {
        if (res != null && res.d != null) {
            console.log(res);
            $("#plate").text(res.d.PlateNo);
            if (res.d.PlateNo == '') {
                $('#plate').parent().find('label').text('小票号');
                $("#plate").text(res.d.Barcode);
            }
            $("#entrytime").text(res.d.EntryTime);
            $("#parkingminutes").text(revert_00(res.d.ParkingMinutes));
            //$(".mallname:first").html("<span class='park' >P</span>" + res.d.MallName + "" + "停车场");
            $(".mallname:first").html("<span class='park' >P</span>" + res.d.ParkName);
            $(".mallname:last").text(res.d.MallName);
            parkName = res.d.MallName;
            $(".delaytime").text(res.d.DelayTime);
            $(".tel").text(res.d.ParkTel).attr("data-tel", res.d.ParkTel).attr("data-telList", res.d.ParkTel);

            var parkingTotalFee = parseFloat(res.d.ParkingTotalFee / 100.0).toFixedNew(2);
            var parkingFee = parseFloat(res.d.ParkingFee / 100.0).toFixedNew(2);
            var needPayAmount = parseFloat(res.d.NeedPayAmount / 100.0).toFixedNew(2);
            var paidAmount = parseFloat(res.d.PaidAmount / 100.0).toFixedNew(2);
            var deduction = parkingFee - needPayAmount;

            //初始化优惠规则
            //$('.deductype').show();
            //parkfee.initDiscount(res.d.RightsRuleModelList);


            //开启权益开关：是否绑定当前车辆
            if (!res.d.IsUseRights) {
                $(".unBindDesc").show();
                $(".unBindDesc").find("a").attr("href", CreateWholeUrl("/BindCar/AddBindCar?pid=" + parkid + "&plate=" + plate));
                //$(".js_item .js_itemcheck").removeClass("cur").addClass('disabled');
                //$(".js_item .js_itemlist").removeClass("cur").addClass('disabled');
                //$(".js_item .js_itemlist .js_itemlist_check").addClass('dis_none');
                //$(".js_item .js_itemlist .js_itemlist_nocheck").removeClass("dis_none");
                //$(".js_item .itemcheck").removeClass("cur").addClass('disabled');
            }

            //有默认选中，需要重新查费
            if (needRefresh || multiRefesh) {
                RefreshPrice();
            }

            $(".needPay").text(needPayAmount > 0 ? needPayAmount : 0);
            $(".needPayAmount span").text(needPayAmount > 0 ? needPayAmount : 0);
            //$(".needPayAmount span").text(parkingFee);
            $("#parkingfee").text((parkingTotalFee > 0 ? parkingTotalFee : 0) + "元");
            $("#paidamount").text("-" + paidAmount + "元");

            $("#deduAmount").text();

            if (needPayAmount == 0) {
                $(".btnPay .btn_text").text("确定");
            }
            else {
                $(".btnPay .btn_text").text("立即付款");
            }

            if (needPayAmount != parkingTotalFee) {
                $(".apay-amount .js_zje").show();
            } else {
                $(".apay-amount .js_zje").hide();
            }

            if (paidAmount > 0) {
                $(".apay-amount .js_yfje").show();
            } else {
                $(".apay-amount .js_yfje").hide();
            }

            if (deduction > 0) {
                $("#deduAmount").text('-' + deduction.toFixedNew(2) + "元");
                $(".deduction").show();
            } else {
                $(".deduction").hide();
            }

            //线下优惠文案
            if (res.d.OfflineDeduction != "" && res.d.OfflineDeduction != null) {
                $('#offlineDedection').children().first().text(res.d.OfflineDeduction);
                $('#offlineDedection').show();
            }
            else {
                $('#offlineDedection').hide();
            }

            if (!res.d.IsShowParkZeroPay && parkingFee == 0) {
                $('.deductype').hide();
                $('.atipheader').html('<i class="Sicon-time"></i>尚未进入计费时间范畴，请直接开车离开场').show();
                $('.atipfixed').hide();
                $(".btnPayDiv").addClass("dis_none");

                GaPageInit("Zero order", "零元订单");//ga插码
            } else {
                //获取优惠信息
                var ExtendFields = {
                    PlateNo: res.d.PlateNo,
                    FeeId: res.d.FeeId || '',
                    Barcode: res.d.Barcode,
                    UUID: getLightUID(),
                    HasFirstDis: res.d.FreeAmount > 0,
                    Ext: res.d.Ext || ''
                }
                parkfee.getDiscount(res.d.NeedPayAmount, res.d.ParkingMinutes, JSON.stringify(ExtendFields), !res.d.IsUseRights);
            }

            $(".apaypg").show();

            if (callback) {
                callback();
            }
        }
    },
    payparkfeenoGet: function () {
        var $btnPay = $("#btnPay");
        if ($btnPay.hasClass(btn_disClass)) {
            return;
        }
        var parkid = util.getQueryString("pid");//停车场ID
        if (parkid == "") {
            parkid = 1;
        }
        //var res = GetDiscountResult();
        var result = GetRightsModelList(); console.log(result);
        //var RightsModelList = null;{"OrderRecord":"2","RightsName":"name","RightsID":"5b62b55f269819559cbdf52a","Amount":0,"Minutes":240}
        var OrderPrice = Math.signFigures(parseFloat($(".needPay").text()) * 100.0);
        var postData = {
            MallID: $mid,
            ParkID: parkid,
            UID: uid,
            PlateNo: plate != null ? decodeURIComponent(plate) : "",
            Barcode: barcode != null ? barcode : "",
            FreeMinutes: result.Minutes,
            FreeAmount: result.Amount,
            OrderPrice: OrderPrice,
            RightsModelList: result.RightsModelList,
            ParkName: parkName
        };
        //return;

        //lib.showLoading();
        if (canPayAgain) {
            canPayAgain = false;
            var textContent = $btnPay.find(".btn_text").html();
            load_mask.showMask();
            $btnPay.addClass(btn_disClass).find(".btn_text").html("下单中");
            $.ajax({
                type: "POST",
                url: CreateWholeUrl("/ParkFee/PayParkFeeV3?_token=" + (util.getQueryString($TokenName) || "")),
                data: postData,
                dataType: "json",
                timeout: 60000,//60秒超时
                success: function (res) {
                    //lib.hideLoading();
                    load_mask.hideMask();
                    if (res.success == true) {
                        if (res.pf == "1") {
                            var url = CreateWholeUrl("/Order/PayResult?orderid=" + res.oid + "&pid=" + parkid);
                            newGoToPage(url);
                            //canPayAgain = true;
                            //$btnPay.removeClass(btn_disClass).find(".btn_text").html(textContent);
                            return;
                        }
                        else {
                            var url = CreateWholeUrl("/ParkFee/FeeTemp?url=" + encodeURIComponent(res.url));
                            newGoToPage(url);
                            //newGoToPage(res.url);
                            //canPayAgain = true;
                            //$btnPay.removeClass(btn_disClass).find(".btn_text").html(textContent);
                            return;
                        }
                    }
                    else {
                        if (res.Code == 1125) {//价格有误
                            ui_ctrl.mcAlert("抱歉，停车费已变动，请重新确认订单后尽快付款", "停车费已变动", function () {
                                canPayAgain = true;
                                $btnPay.removeClass(btn_disClass).find(".btn_text").html(textContent);
                                parkfee.first();
                                return;
                            }, "确认");
                            $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
                        } else if (res.Code == 1134) {//支付预下单失败
                            var url = CreateWholeUrl("/Order/PayResult?orderid=" + res.oid + "&pid=" + parkid);
                            newGoToPage(url);
                            return;
                        }
                        else if (res.Code == 1166) {//0元停车费
                            location.reload();
                            return;
                        }
                        else {
                            var content = decodeURIComponent(res.message || "");
                            var temp = content.replace(/<\/?.+?>/g, "");
                            var message = temp.replace(/ /g, "");
                            var url = CreateWholeUrl("/Error/Error?msg=" + message + "&pid=" + parkid);
                            newGoToPage(url);
                            return;
                        }
                        //canPayAgain = true;
                        //$btnPay.removeClass(btn_disClass).find(".btn_text").html(textContent);
                        return;
                    }
                },
                error: function (res) {
                    console.log(res);
                    if (res.statusText == 'timeout') {
                        ui_ctrl.mcAlert("向停车场核对停车费用无响应，请重试", "核对停车费用失败", function () {
                            location.reload();
                            //var url = CreateWholeUrl("/Home/Index?pid=" + parkid);
                            //newGoToPage(url);
                            //load_mask.hideMask();
                            //canPayAgain = true;
                            //$btnPay.removeClass(btn_disClass).find(".btn_text").html(textContent);
                            return;
                        }, "确认");
                        $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
                        //load_mask.hideMask();
                        //canPayAgain = true;
                        //$btnPay.removeClass(btn_disClass).find(".btn_text").html(textContent);
                    }
                }
            });
        }
    }
}