var seller_MallIdList = $("#mallIDList2").val().split(',');
var seller_MallNameList = $("#mallName2").val().split(',');
//商场数据
var busines_mallList = [];
//子集团数据
var business_subGroupList = [];
//上次选择的数据
var busine_lastSelData = [];
//获取商场列表
var getMallList = function () {
    var groupid = $("#hidGroupId").val();
    var subGroupId = $("#hidSubGroupId").val();
    var pageContent = $("#hidGroupId");
    var postData = {
        groupId: groupid,
        subGroupId: subGroupId
    }
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/Widget/GetMallItem",
        success: function (res) {
            //加载数据
            busines_mallList = res.mallList;
            business_subGroupList = res.subGroupList;
            initSellerTemplate();
            Busines_Active();
            App.unblockUI(pageContent);
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
};


//底部选区数据
var initSellerTemplate = function () {
    if (!$.isEmptyObject(busines_mallList)) {
        var html = "",
            isCheck = false;
        $(business_subGroupList).each(function (index, item) {
            html += "<div class='select-item'><div class='select-title'><span class='all-check-Business-btn check-business-btn'></span><span>" + item.Name + "</span></div><div class='select-business-inner clearfix'>";
            $(busines_mallList).each(function (index2, item2) {
                if (item2.SubGroupID == item.ID) {
                    if ($.isEmptyObject(seller_MallIdList)) {
                        html += "<span class='s-check-busines-btn' data-mallId='" + item2.ID + "' data-subId='" + item.ID + "' data-mallName='" + item2.Name + "'>" + item2.Name + "</span>";
                    } else {
                        $(seller_MallIdList).each(function (index3, item3) {
                            if (item3 == item2.ID) {
                                isCheck = true;
                            }
                        });
                        html += "<span class='s-check-busines-btn" + (isCheck ? " active" : "") + " ' data-subId='" + item.ID + "' data-mallId='" + item2.ID + "' data-mallName='" + item2.Name + "'>" + item2.Name + "</span>";
                        isCheck = false;
                    }
                }
            });
            html += "</div></div > ";
        });
        $("#mallList").html(html);
        Busines_Check_SelectAll();
        busine_lastSelData = seller_MallIdList;
    }
};
//关键字查询
var Busines_SearchData = function () {
    if (!$.isEmptyObject(busines_mallList)) {
        var html = "",
            val = $("#search_busines_Key").val(),
            isCheck = false,
            i = 0,
            filterData = [];
        if (!val) {
            $("#search_busines_Key").siblings('.result-inner').hide().find('.result-list').html('');
        } else {
            $(busines_mallList).each(function (index2, item2) {
                if (item2.Name != null && item2.Name != "") {
                    if (item2.Name.match(new RegExp(val, 'i'))) {
                        filterData.push(item2);
                    }
                }
            });
            if (filterData.length > 0) {
                $(business_subGroupList).each(function (index, item) {
                    $(filterData).each(function (index2, item2) {
                        if (item2.SubGroupID == item.ID) {
                            isCheck = Get_Busines_Status(item.ID + "", item2.ID + "");
                            if (i < 10) { //最多显示10条
                                html += "<div class='check-business-item clearfix'><span>" + item2.Name + "</span><span class='i-check-busines-btn" + (isCheck ? " active" : "") + "' data-subId='" + item.ID + "' data-mallId='" + item2.ID + "'></span></div>";
                            } else {
                                html += "";
                            }
                            i++;
                        }
                    })
                });
                $("#search_busines_Key").siblings('.result-inner').show().find('.result-list').html(html);
            } else {
                $("#search_busines_Key").siblings('.result-inner').show().find('.result-list').html('<p class="nodata-tips">暂无数据</p>');
            }
        }

        //下拉框单选
        $('.i-check-busines-btn').unbind('click').click(function () {
            var type = $(this).attr('data-subId');
            var Id = $(this).attr('data-mallId');
            $(this).toggleClass('active');
            $('.s-check-busines-btn').each(function () {
                if ($(this).attr('data-subId') == type && $(this).attr('data-mallId') == Id) {
                    $(this).toggleClass('active');
                    Busines_Check_SelectAll();
                }
            });
        });

    }
};
//更新全选按钮状态
var Busines_Check_SelectAll = function () {
    //一级全选框
    $('#selectAllBtn').addClass('active');
    $('.s-check-busines-btn').each(function () {
        if (!$(this).hasClass('active')) {
            $('#selectAllBtn').removeClass('active');
        }
    })
    //二级全选框
    $('.select-item').each(function () {
        if ($(this).find('.s-check-busines-btn').length == $(this).find('.s-check-busines-btn.active').length) {
            $(this).find('.all-check-Business-btn').addClass('active');
        } else {
            $(this).find('.all-check-Business-btn').removeClass('active');
        }
    });
    $(".has-Business-Select-Num").html($('.s-check-busines-btn').filter(".active").length);
};
//底部选区选中状态
var Get_Busines_Status = function (type, Id) {
    var status;
    $('.s-check-busines-btn').each(function () {
        if ($(this).attr('data-subId') == type && $(this).attr('data-mallId') == Id) {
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
var Update_Busines_SelectData = function () {
    seller_MallIdList = [];
    seller_MallNameList = [];
    var seller_SubGroupIdList = [];
    Busines_Check_SelectAll();
    $('.s-check-busines-btn').each(function () {
        if ($(this).hasClass('active')) {
            seller_MallIdList.push($(this).attr('data-mallId'));
            seller_MallNameList.push($(this).attr('data-mallName'));
            var subId = $(this).attr('data-subId');
            if (seller_SubGroupIdList.indexOf(subId) == -1) {
                seller_SubGroupIdList.push(subId);
            }
        }
    });
    $(".has-Business-Select-Num").html(seller_MallIdList.length);
    $("#mallIDList2").val(seller_MallIdList.join(','));
    $("#mallName2").val(seller_MallNameList.join(','));
    $("#subGroupIDList").val(seller_SubGroupIdList);
    selMallIDListChanged();
};

//事件
var Busines_Active = function () {
    //单选
    $('.s-check-busines-btn').unbind('click').click(function () {
        $("#search_busines_Key").siblings('.result-inner').hide();
        $(this).toggleClass('active');
        Busines_Check_SelectAll();
    });
    //一级全选
    $("#selectAllBtn").unbind('click').click(function () {
        $("#search_busines_Key").siblings('.result-inner').hide();
        $(this).toggleClass('active');
        if ($(this).hasClass('active')) {
            $('.s-check-busines-btn').each(function () {
                if (!$(this).hasClass('active')) {
                    $(this).addClass('active');
                }
            });
        } else {
            $('.s-check-busines-btn').each(function () {
                if ($(this).hasClass('active')) {
                    $(this).removeClass('active');
                }
            });
        }
        Busines_Check_SelectAll();
    });
    //二级全选
    $('.all-check-Business-btn').unbind('click').click(function () {
        var $this = $(this).parents('.select-item').find('.s-check-busines-btn');
        $("#search_busines_Key").siblings('.result-inner').hide();
        $(this).toggleClass('active');
        if ($(this).hasClass('active')) {
            $this.addClass('active');
        } else {
            $this.removeClass('active');
        }
        Busines_Check_SelectAll();
    });
    //关闭按钮
    $(".close-btn").click(function () {
        $(this).parents(".result-inner").hide();
    });
    //输入框
    $("#search_busines_Key").bind('input propertychange focus', function () {
        Busines_SearchData();
    });
    //弹窗关闭，输入框内容重置
    $(".closeSellter").click(function () {
        $("#search_busines_Key").val("");
        $("#search_busines_Key").siblings('.result-inner').hide().find('.result-list').html('');
        $('.s-check-busines-btn').each(function () {
            $(this).removeClass('active');
            for (i in busine_lastSelData) {
                if ($(this).attr('data-mallId') == busine_lastSelData[i]) {
                    $(this).addClass('active');
                }
            }
        });
        Update_Busines_SelectData();
    });

};

//初始加载
$(document).ready(function () {
    getMallList();
    $("#btnConfirmSeller").click(function () {
        Update_Busines_SelectData();
    });
    if (typeof (busine_IsOnlyShow) == "undefined") {
        $("#btnConfirmSeller").show();
    } else {
        if (busine_IsOnlyShow) {
            $("#btnConfirmSeller").hide();
        } else {
            $("#btnConfirmSeller").show();
        }
    }
});