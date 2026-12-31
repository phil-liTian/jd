//商户数据
var busines_shopList = [];

//根据商场获取商家数据
var GetShopList = function () {
    var mallId = $("#hidSellerMallID").val();
    if (mallId != null && Number(mallId) > 0) {
        var pageContent = $("#hidSellerMallID");
        var postData = {
            mallId: mallId
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/OpenAccount/GetShopItem",
            success: function (res) {
                //加载数据
                busines_shopList = res.data;
                initTemplate();
                active();
            },
            error: function (res) {
            }
        });
    }
};
//底部选区数据
var initTemplate = function () {
    if (!$.isEmptyObject(busines_shopList)) {
        var html = "",
            isCheck = false;
        $(busines_shopList.data2).each(function (index, item) {
            html += "<div class='select-item'><div class='select-title'><span class='all-check-btn check-btn' data-type='" + item.ID + "'></span><span>" + item.Name + "</span></div><div class='select-inner clearfix'>";
            $(busines_shopList.data).each(function (index2, item2) {
                if (item2.TypeID == item.ID) {
                    if ($.isEmptyObject(AccountEdit.has_Business_SelectList)) {
                        html += "<span class='s-check-btn' data-shopId='" + item2.ID + "' data-type='" + item.ID + "'>" + item2.Name + "</span>";
                    } else {
                        $(AccountEdit.has_Business_SelectList).each(function (index3, item3) {
                            if (item3.ID == item2.ID) {
                                isCheck = true;
                            }
                        });
                        html += "<span class='s-check-btn" + (isCheck ? " active" : "") + " 'data-type='" + item.ID + "' data-shopId='" + item2.ID + "'>" + item2.Name + "</span>";
                        isCheck = false;
                    }
                }
            });
            html += "</div></div>";
        });
        $("#shopSelList").html(html);
        updateSelectData();
        AccountEdit.busine_lastEditData = AccountEdit.shopIdList;
    }
};
//关键字查询
var searchData = function () {
    if (!$.isEmptyObject(busines_shopList)) {
        var html = "",
            val = $("#searchKey").val(),
            isCheck = false,
            i = 0,
            filterData = [];
        if (!val) {
            $("#searchKey").siblings('.result-inner').hide().find('.result-list').html('');
        } else {
            $(busines_shopList.data).each(function (index2, item2) {
                if (item2.Name.indexOf(val) != -1) {
                    filterData.push(item2); //过滤搜索数据
                }
            });
            if (filterData.length > 0) {
                $(busines_shopList.data2).each(function (index, item) {
                    $(filterData).each(function (index2, item2) {
                        if (item2.TypeID == item.ID) {
                            isCheck = AccountEdit.getStatus(item.ID + "", item2.ID + "");
                            if (i < 10) { //最多显示10条
                                html += "<div class='check-item clearfix'><span>" + item2.Name + "</span><span class='i-check-btn" + (isCheck ? " active" : "") + "' data-type='" + item.ID + "' data-shopId='" + item2.ID + "'></span></div>";
                            } else {
                                html += "";
                            }
                            i++;
                        }
                    })
                });
                $("#searchKey").siblings('.result-inner').show().find('.result-list').html(html);
            } else {
                $("#searchKey").siblings('.result-inner').show().find('.result-list').html('<p class="nodata-tips">暂无数据</p>');
            }
        }
    }
};
//更新全选按钮状态
var checkSelectAll = function () {
    //一级全选框
    $('#selectAllBtn').addClass('active');
    $('.s-check-btn').each(function () {
        if (!$(this).hasClass('active')) {
            $('#selectAllBtn').removeClass('active');
        }
    })
    //二级全选框
    $('.select-item').each(function () {
        if ($(this).find('.s-check-btn').length == $(this).find('.s-check-btn.active').length) {
            $(this).find('.all-check-btn').addClass('active');
        } else {
            $(this).find('.all-check-btn').removeClass('active');
        }
    });
};
//底部选区选中状态
var getStatus = function (type, Id) {
    var status;
    $('.s-check-btn').each(function () {
        if ($(this).attr('data-type') == type && $(this).attr('data-shopId') == Id) {
            if ($(this).hasClass('active')) {
                status = true;
            } else {
                status = false;
            }
        }
    });
    return status;
};
//更新选取信息
var updateSelectData = function () {
    AccountEdit.shopIdList = [];
    checkSelectAll();
    $('.s-check-btn').each(function () {
        if ($(this).hasClass('active')) {
            AccountEdit.shopIdList.push($(this).attr('data-shopId'));
        }
    });
    $(".has-select-num").html(AccountEdit.shopIdList.length);
};
//返回数据处理
var refreshLastEditData = function () {
    AccountEdit.busine_lastEditData = AccountEdit.shopIdList;
};
//事件
var active = function () {
    //单选
    $('body').on('click', '.s-check-btn', function () {
        $("#searchKey").siblings('.result-inner').hide();
        $(this).toggleClass('active');
        updateSelectData();
    });
    //一级全选
    $("#selectAllBtn").click(function () {
        $("#searchKey").siblings('.result-inner').hide();
        $(this).toggleClass('active');
        if ($(this).hasClass('active')) {
            $('.s-check-btn').each(function () {
                if (!$(this).hasClass('active')) {
                    $(this).addClass('active');
                }
            });
        } else {
            $('.s-check-btn').each(function () {
                if ($(this).hasClass('active')) {
                    $(this).removeClass('active');
                }
            });
        }
        updateSelectData();
    });
    //二级全选
    $('body').on('click', '.all-check-btn', function () {
        var $this = $(this).parents('.select-item').find('.s-check-btn');
        $("#searchKey").siblings('.result-inner').hide();
        $(this).toggleClass('active');
        if ($(this).hasClass('active')) {
            $this.addClass('active');
        } else {
            $this.removeClass('active');
        }
        updateSelectData();
    });
    //下拉框单选
    $('body').on('click', '.i-check-btn', function () {
        var type = $(this).attr('data-type');
        var Id = $(this).attr('data-shopId');
        $(this).toggleClass('active');
        $('.s-check-btn').each(function () {
            if ($(this).attr('data-type') == type && $(this).attr('data-shopId') == Id) {
                $(this).toggleClass('active');
                updateSelectData();
            }
        });
    });
    //关闭按钮
    $(".close-btn").click(function () {
        $(this).parents(".result-inner").hide();
    });
    //输入框
    $("#searchKey").bind('input propertychange focus', function () {
        AccountEdit.searchData();
    });
    //弹窗关闭，输入框内容重置
    $('#myModal').on('hide.bs.modal', function (e) {
        $("#searchKey").val("");
        $("#searchKey").siblings('.result-inner').hide().find('.result-list').html('');
        $('.s-check-btn').each(function () {
            $(this).removeClass('active');
            for (i in AccountEdit.busine_lastEditData) {
                if ($(this).attr('data-shopId') == AccountEdit.busine_lastEditData[i]) {
                    $(this).addClass('active');
                }
            }
        });
        updateSelectData();
    });
};