var groupIncentiveGlobalMasl = {
    isCanEdit: true,  //是否是可编辑转态
    init_mallList: [], //初始选择的数据
    select_mallList: [],
    joinMallList: [],
    mallGroup: [],
    init: function () {
        this.select_mallList = JSON.parse(JSON.stringify(this.init_mallList));
        this.joinMallList = this.mallGroup.filter(x => this.select_mallList.indexOf(x.ID) > -1);
        this.getMallList();
        this.initBusinesEvent();
        if (this.isCanEdit) {
            $("#incentive_btnConfirmMall").show();
        } else {
            $("#incentive_btnConfirmMall").hide();
        }
    },
    getMallList: function () {
        var that = this;
        if (!$.isEmptyObject(that.mallGroup)) {
            that.readerMall(that.mallGroup);
        }
    },
    readerMall: function (shopdata) {
        var str = "";
        var that = this;
        str += "<div class='m-select-item'>"
            + "<div class='select-business-inner clearfix'>";
        shopdata.forEach(function (item) {
            var isCheck = that.select_mallList.indexOf(item.ID) != -1;
            str += "<span class='incentive-m-check-busines-btn" + (isCheck ? " active" : "") + "'  data-mallId='" + item.ID + "'>" + item.Name + "</span>";
        });
        str += "</div></div>";

        $("#incentive_mallSelList").html(str);
        this.updateSelectedStatus();
    },
    getSearchData: function (searchVal) {
        searchVal = $.trim(searchVal);
        if (!$.isEmptyObject(this.mallGroup)) {
            var str = "", filterData = [];
            if (searchVal) {
                this.mallGroup.forEach(function (item) {
                    if (item.Name != null && item.Name != '') {
                        if (item.Name.match(new RegExp(searchVal, 'gi'))) {
                            filterData.push(item);
                        }
                    }
                });
                if (filterData.length > 0) {
                    for (var i = 0; i < filterData.length; i++) {
                        if (i <= 9) {
                            var isCheck = this.select_mallList.indexOf(filterData[i].ID) != -1;
                            str += "<div class='check-business-item clearfix'><span>" + filterData[i].Name + "</span><span class='incentive-i-check-busines-mall-btn" + (isCheck ? " active" : "" ? " active" : "") + "' data-mallId='" + filterData[i].ID + "'></span></div>";
                        } else {
                            break;
                        }
                    }
                } else {
                    str += '<p class="nodata-tips">暂无数据</p>';
                }
                $("#incentive_businessSearchMallResult").show().find('.result-list').html(str);
            } else {
                $("#incentive_businessSearchMallResult").hide();
            }
        }
    },
    updateSelectedStatus: function () {
        var that = this;
        $('.incentive-m-check-busines-btn').each(function () {
            var id = $(this).data('mallid');
            var i = that.select_mallList.indexOf(id)
            if (i != -1) {
                if (!$(this).hasClass('active')) {
                    that.select_mallList.splice(i, 1);
                }
            } else {
                if ($(this).hasClass('active')) {
                    that.select_mallList.push(id);
                }
            }
        });
        if ($('.incentive-m-check-busines-btn').length == $('.incentive-m-check-busines-btn.active').length) {
            $('#incentive_selectAllMallBtn').addClass('active');
        } else {
            $('#incentive_selectAllMallBtn').removeClass('active');
        }
        //选择数量
        $("#incentive_selectMallNum").html(this.select_mallList.length);
    },
    initBusinesEvent: function () {
        var that = this;
        //单选
        $(document).on('click', '.incentive-m-check-busines-btn', function () {
            $(this).toggleClass('active');
            $("#incentive_businessSearchMallResult").hide();
            that.updateSelectedStatus();
        });
        //一级全选
        $(document).on('click', '#incentive_selectAllMallBtn', function () {
            var $this = $(this);
            $('.incentive-m-check-busines-btn').each(function () {
                if ($this.hasClass('active')) {
                    $(this).removeClass('active');
                } else {
                    $(this).addClass('active');
                }
            });
            $("#incentive_businessSearchMallResult").hide();
            that.updateSelectedStatus();
        });
        //关闭搜索按钮
        $("#incentive_resultMallCloseBtn").click(function () {
            $("#incentive_businessSearchMallResult").hide();
        });
        //搜索输入
        $("#incentive_search_busines_Mall_Key").bind('input propertychange focus', function () {
            var val = $("#incentive_search_busines_Mall_Key").val();
            that.getSearchData(val);
        });
        //搜素结果选择
        $(document).on('click', '.incentive-i-check-busines-mall-btn', function () {
            var id = $(this).data('mallid');
            $(this).toggleClass('active');
            $('.incentive-m-check-busines-btn').each(function () {
                if ($(this).data('mallid') == id) {
                    $(this).toggleClass('active');
                }
            });
            that.updateSelectedStatus();
        });
        //弹窗关闭
        $(".incentive-closeSellterMall").click(function () {
            $("#incentive_search_busines_Mall_Key").val("");
            $("#incentive_businessSearchMallResult").hide();
            that.select_mallList = JSON.parse(JSON.stringify(that.init_mallList));

            that.joinMallList = that.mallGroup.filter(x => that.select_mallList.indexOf(x.ID) > -1);
            that.readerMall(that.mallGroup);
        });
        //确定
        $("#incentive_btnConfirmMall").click(function () {
            that.init_mallList = JSON.parse(JSON.stringify(that.select_mallList));
            $("#incentive_search_busines_Mall_Key").val("");
            $("#incentive_businessSearchMallResult").hide();
            
            that.joinMallList = that.mallGroup.filter(x => that.select_mallList.indexOf(x.ID) > -1);
            $("#selectedMallNum").html(that.select_mallList.length);
            //console.log(that.joinMallList);
        });
    }
};