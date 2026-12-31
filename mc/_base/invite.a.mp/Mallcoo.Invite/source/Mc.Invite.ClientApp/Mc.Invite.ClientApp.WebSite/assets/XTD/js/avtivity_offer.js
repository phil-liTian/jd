var listRequestData = {
    MallID: $mid,
    CategoryID: 0,
    Type: 1,
    orderField: 6,
    timeType: 0,
    dataType: 0,
    pageSize: 100
};
var categoryTypeRequestData = {
    MallID: $mid,
    CategoryID: -1
};
var categoryTypeList = [];
var selectCategoryTypeList = [];
var activityList = [];
var enabledarr = [];//可选日期 yyyy-MM-dd
var daynow = (new Date()).format('yyyy-MM-dd');
var selectCalender = [daynow];
var detailPath = '';
var detailPage = 'detail';
var switchVer = false;
var activityEndTime = new Date();
var isUseCalender = false;
var isOldActivity = false;

function loadCategoryType() {
    invokeAPI($SiteDomain_Hui_API + "Promotion/GetActivityCategoryList", categoryTypeRequestData, {
        successCallback: function (res) {

            var data = res.d.CategoryList;////GetActivityCategoryList
            categoryTypeList = data;
            if (!res.d.IsLookBackShow) { 
                $('#activitylist_old').hide();
                isOldActivity = false;
            } else {
                $('#activitylist_old').show();
            }
            var html = doT.template($('#gategory_html').html())(data);
            $("#gategory").html(html);


            //var data = res.d; //GetCategoryTypeList
            //categoryTypeList = data;
            //var html = doT.template($('#gategory_html').html())(data);
            //$("#gategory").html(html);
        },
        errorCallback: function (res) {
        },
        showLoadingFun: function () {
            lib.showLoading();
        },
        hideLoadingFun: function () {
            lib.hideLoading();
        }
    });
}

//载入列表数据
function getListData(callback, isAppend, categoryID) {
    var data = {};
    $.extend(data, listRequestData);
    isAppend = typeof isAppend !== 'undefined' ? isAppend : false;
    if (typeof categoryID !== 'undefined') {
        data.CategoryID = categoryID;
    }
    invokeAPI($SiteDomain_Hui_API + "Promotion/GetList", data, {
        successCallback: function (res) {
            var data = res.d.PromotionModelList;
            if (!isAppend) {
                activityList = [];
                flushEnabledArr();
            }
            $.each(data, function () {
                var _temp = this;
                _temp.StartTime = new Date(_temp.StartTime);
                _temp.EndTime = new Date(_temp.EndTime);
                _temp.DateTime = new Date(_temp.StartTime).format('yyyy-MM-dd');
                //_temp.StartTime = new Date(_temp.StartTime).format('yyyy-MM-dd Week hh:mm');
                //_temp.EndTime = new Date(_temp.EndTime).format('yyyy-MM-dd Week hh:mm');
                //enabledarr.push(_temp.DateTime);
                //_temp.Photo = $DynamicImagePath + _temp.Photo;
                _temp.Photo = util.formatImgUrl(_temp.Photo, 576, 324, 2);
                var _detailPage = detailPage;
                if (switchVer) {
                    switch (_temp.Version) {
                        case 1: break;
                        case 2:
                            _detailPage += "V2";
                            break;
                    }
                }
                _temp.Detail = $SiteDomain_Hui_WebSite + $mid + '/' + detailPath + '/' + _detailPage + '?id=' + _temp.ID;
                if (_temp.EndTime > activityEndTime) {
                    activityEndTime = _temp.EndTime;
                }
                activityList.push(_temp);
            });
            callback();
        },
        errorCallback: function (res) { },
        showLoadingFun: function () {
            lib.showLoading();
        },
        hideLoadingFun: function () {
            lib.hideLoading();
        }

    });
}

function loadData(data) {
    data = typeof data !== 'undefined' ? data : activityList;
    var html = doT.template($('#activitylist_html').html())(data);
    if (html.trim() == "") {
        html = '<div class="nodata">暂无数据</div>';
    }
    $("#activitylist").html(html);
    if (isUseCalender) {
        loadCalender();
        flushCalender();
    }

    if (isOldActivity) {
        isOldActivity = false;
        //加载历史数据
        getOldListData();
    }
}

//加载往期数据
function getOldListData(callback) {
    var request = {};
    $.extend(request, listRequestData);
    request.orderField = 0;
    request.dataType = 1;
    request.pageSize = 50;
    invokeAPI($SiteDomain_Hui_API + "Promotion/GetList", request, {
        successCallback: function (res) {
            isOldActivity = false;
            var data = [];
            $.each(res.d.PromotionModelList, function () {
                var _temp = this;
                _temp.StartTime = new Date(_temp.StartTime);
                _temp.EndTime = new Date(_temp.EndTime);
                _temp.DateTime = new Date(_temp.StartTime).format('yyyy-MM-dd');
                //_temp.StartTime = new Date(_temp.StartTime).format('yyyy-MM-dd Week hh:mm');
                //_temp.EndTime = new Date(_temp.EndTime).format('yyyy-MM-dd Week hh:mm');
                //enabledarr.push(_temp.DateTime);
                //_temp.Photo = $DynamicImagePath + _temp.Photo;
                _temp.Photo = util.formatImgUrl(_temp.Photo, 576, 324, 2);
                var _detailPage = detailPage;
                if (switchVer) {
                    switch (_temp.Version) {
                        case 1: break;
                        case 2:
                            _detailPage += "V2";
                            break;
                    }
                }
                _temp.Detail = $SiteDomain_Hui_WebSite + $mid + '/' + detailPath + '/' + _detailPage + '?id=' + _temp.ID;
                data.push(_temp);
            });
            //加载列表
            //往期数据绑定规则
            data = typeof data !== 'undefined' ? data : null;
            var html = doT.template($('#activitylist_html').html())(data);
            $("#activitylist_old").append(html);
            isOldActivity = false;
            if (typeof (callback) == "function") {
                callback();
            }
        },
        errorCallback: function (res) { },
        showLoadingFun: function () {
            lib.showLoading();
        },
        hideLoadingFun: function () {
            lib.hideLoading();
        }

    });
}

//加载日期控件数据
function loadCalender() {
    var monthDays = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
    var now = new Date();
    var day = now.getDate();
    var year = now.getFullYear();
    var month = now.getMonth();
    if (year % 4 === 0) {
        monthDays[1] = 29;
    }
    //for (var i = day; i <= monthDays[month]; i++) {
    //    var _tempNow = new Date(daynow).setDate(i);
    //    for (var j = 0; j < activityList.length; j++) {
    //        if (_tempNow > activityList[j].StartTime && _tempNow < activityList[j].EndTime) {
    //            enabledarr.push(new Date(_tempNow).format('yyyy-MM-dd'));
    //            break;
    //        }
    //    }
    //}

    for (var i = 0; i < activityList.length; i++) {
        enabledarr.push(activityList[i].DateTime);
    }

    for (var i = new Date(); i <= activityEndTime; new Date(i.setDate(i.getDate() + 1))) {
        for (var j = 0; j < activityList.length; j++) {
            if (i > activityList[j].StartTime && i < activityList[j].EndTime) {
                enabledarr.push(new Date(i).format('yyyy-MM-dd'));
                break;
            }
        }
    }
}

//切换排序模式
function switchOrder() {
    listRequestData.orderField = $('#switch_order>.cur-dot').data('id');
    selectCategoryTypeList = [];
    getListData(loadData, false, 0);
}

//筛选
function filterDataList() {
    if (selectCategoryTypeList.length > 0) {
        flushEnabledArr();
        var successNum = 0;

        //所选分类数据加载完成
        var comboFunc = function () {
            successNum++;
            if (successNum === selectCategoryTypeList.length) {
                //数据排序
                //orderField
                //权重
                var sortFuncA = function (b, a) {
                    return a.Rank - b.Rank;
                };
                //时间
                var sortFuncB = function (b, a) {
                    var ta = new Date(a.PublishTime);
                    var tb = new Date(b.PublishTime);
                    if (ta.toString() === tb.toString()) {
                        return 0;
                    }
                    if (ta.toString() === "Invalid Date" || ta.toString() === "Invalid Date") {
                        return ta.toString() === "Invalid Date" ? -1 : 1;
                    } else {
                        return ta - tb;
                    }
                };

                switch (listRequestData.orderField) {
                    case 6:
                        activityList.sort(sortFuncA);
                        break;
                    case 7:
                        activityList.sort(sortFuncB);
                        break;
                }

                loadData();
            }
        };
        activityList = [];
        $.each(selectCategoryTypeList, function () {
            getListData(comboFunc, true, this);
        });
    } else {
        getListData(loadData);
    }
}

function filterDayDataList() {
    var arr = [];
    var _tagDay = new Date(selectCalender[0]);
    $.each(activityList, function () {
        if ((this.StartTime < _tagDay && this.EndTime > _tagDay) || this.DateTime == selectCalender[0]) {
            arr.push(this);
        }
    });
    loadData(arr);
}

function flushEnabledArr() {
    enabledarr = [];
    selectCalender = [daynow];
    //enabledarr.push(new Date().format('yyyy-MM-dd'));
}

function flushCalender() {
    //$("#date-multiple").calendar("setValue", [daynow]);
    $("#date-multiple").calendar("destroy");
    initCalendar(enabledarr);
}

function flushSelectCategoryType() {
    selectCategoryTypeList = [];
    $('.filter-item span').removeClass('cur');
}

//筛选按钮
$('.type-filter').click(function () {
    $(this).toggleClass('cur');
    $('.filter-content,.dropdown-nav-inner').toggleClass('cur');
    $('.filter-mask').toggle();
    if ($(this).hasClass('cur')) {
        $('body,html').addClass('page-clip');
    } else {
        $('body,html').removeClass('page-clip');
    }
});

//内部筛选条件按钮
$('.filter-item').on('click', "span", function () {
    $(this).toggleClass('cur');
    var _tempSelectCategoryTypeList = [];
    $('#gategory>span.cur').each(function () {
        _tempSelectCategoryTypeList.push($(this).data('id'));
    })
    $('#gategory').data('select', _tempSelectCategoryTypeList);
});

//重置按钮
$('.reset-btn').click(function () {
    $('.filter-item span').removeClass('cur');
    getListData(loadData);
});

//确定按钮
$('.confirm-btn').click(function () {
    $('#gategory').data('select', []);
    selectCategoryTypeList = [];
    $('#gategory>span.cur').each(function () {
        selectCategoryTypeList.push($(this).data('id'));
    });
    $('.filter-mask').hide();
    $('.filter-content,.type-filter,.dropdown-nav-inner').removeClass('cur');
    $('body,html').removeClass('page-clip');
    filterDataList();
});

//蒙层点击
$('.filter-mask').click(function () {
    var arr = $('#gategory').data('select');
    $.each(arr, function () {
        $('#gategory>span[data-id="' + this + '"]').removeClass('cur');
    });
    $.each(selectCategoryTypeList, function () {
        $('#gategory>span[data-id="' + this + '"]').addClass('cur');
    });
    $('#gategory').data('select', []);
    $(this).hide();
    $('.filter-content,.type-filter,.dropdown-nav-inner').removeClass('cur');
    $('body,html').removeClass('page-clip');
});

// 顶部切换
$('.switch-bar li').click(function () {
    if ($('.type-filter').hasClass('cur')) {
        $('.filter-mask').hide();
        $('.filter-content,.type-filter,.dropdown-nav-inner').removeClass('cur');
        $('body,html').removeClass('page-clip');
    }
    if ($(this).hasClass('cur-dot')) return;
    $(this).addClass('cur-dot').siblings().removeClass('cur-dot');
    switchOrder();
    flushSelectCategoryType();
});

// 点击日历图标
$('.js-date-btn').click(function () {
    $(this).find('i').addClass('cur');
    if ($('.type-filter').hasClass('cur')) {
        $('.filter-content,.type-filter,.dropdown-nav-inner').removeClass('cur');
        $('body,html').removeClass('page-clip');
        $('.filter-mask').hide();
    }
});

function initCalendar(data) {
    var isChange = false;
    //点击更多触发日历控件
    $("#date-multiple").calendar({
        multiple: false,
        minDate: new Date(new Date().setDate(new Date().getDate() - 1)).format('yyyy-MM-dd'),
        value: selectCalender,
        enabledarr: data, //需要传入的数组
        onChange: function (p, values, displayValues) {
            //屏蔽初始化时触发的onChange事件
            if (!isChange) {
                isChange = true;
                return;
            }
            selectCalender = values; //当前选择的日期
            filterDayDataList();
        },
        onClose: function (p) {
            p.destroy();
            $('.js-date-btn').find('i').removeClass('cur');
            initCalendar(enabledarr);
        }
    });
}
initCalendar(enabledarr);