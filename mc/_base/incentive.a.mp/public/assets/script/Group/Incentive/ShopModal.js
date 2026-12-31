var groupIncentiveShopGlobalMasl = {
    ruleType: 2,//2:商户，3：业态
    ruleTypeShop: 2,
    ruleTypeYeTai: 3,
    isInited: false,
    isCanEdit: true,  //是否是可编辑转态
    busines_shopList: {}, //切换顶部菜单后对应的数据
    seller_selectIdList: [], //单次处理变动数据（商户或业态ID）
    busines_mallList: [], //初始数据
    busines_lastmallList: [], //暂存初始数据，如果用户取消则复原
    curselectMall: {}, //当前切换的项目
    busines_shopListGroup: [], //存储已加载过的数据，下次切换不用重新加载
    init: function () {
        $("#incentive_search_busines_Key").val("");
        $("#incentive_selectAllBtn").removeClass('active');
        if (this.ruleType == this.ruleTypeShop) {
            $(".shopModalRuleTypeName").text("商户");
        } else if (this.ruleType == this.ruleTypeYeTai) {
            $(".shopModalRuleTypeName").text("业态");
        }
        this.getMallItemList();
        if (!this.isInited) {
            this.initBusinesEvent();
            this.isInited = true;
        }
        if (this.isCanEdit) {
            $("#incentive_btnConfirmSeller").show();
        } else {
            $("#incentive_btnConfirmSeller").hide();
        }
    },
    getMallItemList: function () {
        var that = this;
        if (!$.isEmptyObject(that.busines_mallList)) {
            that.busines_lastmallList = JSON.parse(JSON.stringify(that.busines_mallList));
            that.curselectMall = that.busines_mallList[0];
            that.seller_selectIdList = that.curselectMall.selectIDs;
            $("#incentive_selectShopName").html(that.curselectMall.Name);
            that.renderMall(that.busines_mallList);
        }

        that.getShop(that.curselectMall.ID);
    },
    getShop(mallId) {
        var that = this;
        var isSave = false; //是否缓存过
        this.busines_shopListGroup.forEach(function (item, index) {
            if (item.ID == mallId) {
                isSave = true;
                that.renderShop(item.busines_shopList);
            }
        })
        if (!isSave) {
            this.getBusinesShopList(mallId);
        }
    },
    getBusinesShopList: function (mallId) {
        var that = this;
        var pageContent = $("#incentive_shopSelList");
        var postData = {
            mallID: mallId,
            tpstid: $("#hid_tpstid").val()
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            contentType: 'application/json',
            url: "/api/incentive/Group/Incentive/GetShopAndYeTai?mallID="+mallId+'&tpstid='+$("#hid_tpstid").val(),
            success: function (res) {
                App.unblockUI(pageContent);
                var result = res.Data;
                if (!$.isEmptyObject(result)) {
                    that.busines_shopListGroup.push({
                        ID: mallId,
                        busines_shopList: result
                    })
                    that.renderShop(result);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    },
    renderMall: function (malldata) {
        var that = this;
        var str = '';
        malldata.forEach(function (item, index) {
            str += '<div class="mall-item ' + (item.ID == that.curselectMall.ID ? 'active' : '') + '" data-name="' + item.Name + '" data-id="' + item.ID + '">' + item.Name + '<span class="mall-item-tagnum">' + (item.selectIDs.length > 0 ? '(' + item.selectIDs.length + ')' : '') + '</span></div>'
        })
        $('#incentive_mallItemList').html(str);
    },
    renderShop: function (shopdata) {
        var str = "";
        var that = this;
        this.busines_shopList = shopdata;
        if (this.ruleType === this.ruleTypeShop) {
            shopdata.Data2.forEach(function (typeItem) {
                str +=
                    "<div class='incentive-select-item'>"
                    + "<div class='select-title'><span class='incentive-all-check-Business-btn check-business-btn' data-type='" + typeItem.ID + "'></span><span>" + typeItem.Name + "</span></div>"
                    + "<div class='select-business-inner clearfix'>";
                shopdata.Data.forEach(function (subItem) {
                    if (subItem.MCT && subItem.MCT.ID == typeItem.ID) {
                        var isCheck = that.seller_selectIdList.indexOf(subItem.ID) != -1;
                        str += "<span class='incentive-s-check-busines-btn" + (isCheck ? " active" : "") + " 'data-type='" + subItem.MCT.ID + "' data-shopId='" + subItem.ID + "' title='" + subItem.Name + "'>" + subItem.Name + "</span>";
                    }
                });
                str += "</div></div>";
            });
        } else if (this.ruleType === this.ruleTypeYeTai) {
            str += "<div class='incentive-select-item'>"
                + "<div class='select-business-inner clearfix'>";
            shopdata.Data2.forEach(function (item) {
                var isCheck = that.seller_selectIdList.indexOf(item.ID) != -1;
                str += "<span class='incentive-s-check-busines-btn" + (isCheck ? " active" : "") + " 'data-type='" + item.ID + "'  data-shopId='" + item.ID + "'>" + item.Name + "</span>";
            });
            str += "</div></div>";
        }

        $("#incentive_shopSelList").html(str);
        this.updateSelectedStatus();
    },
    getSearchShopData: function (searchVal) {
        searchVal = $.trim(searchVal);
        if (!$.isEmptyObject(this.busines_shopList)) {
            var str = "", filterData = [];
            if (searchVal) {
                this.busines_shopList.Data.forEach(function (item) {
                    if (item.Name != null && item.Name != '') {
                        if (item.Name.match(new RegExp(searchVal, 'gi'))) {
                            filterData.push(item);
                        }
                    }
                });
                if (filterData.length > 0) {
                    for (var i = 0; i < filterData.length; i++) {
                        if (i <= 9) {
                            var isCheck = this.seller_selectIdList.indexOf(filterData[i].ID) != -1;
                            str += "<div class='check-business-item clearfix'><span>" + filterData[i].Name + "</span><span class='incentive-i-check-busines-btn" + (isCheck ? " active" : "") + "' data-type='" + filterData[i].MCT.ID + "' data-shopId='" + filterData[i].ID + "'></span></div>";
                        } else {
                            break;
                        }
                    }
                } else {
                    str += '<p class="nodata-tips">暂无数据</p>';
                }
                $("#incentive_businessSearchResult").show().find('.result-list').html(str);
            } else {
                $("#incentive_businessSearchResult").hide();
            }
        }
    },
    getSearchYeTaiData: function (searchVal) {
        searchVal = $.trim(searchVal);
        if (!$.isEmptyObject(this.busines_shopList)) {
            var str = "", filterData = [];
            if (searchVal) {
                this.busines_shopList.Data2.forEach(function (item) {
                    if (item.Name != null && item.Name != '') {
                        if (item.Name.match(new RegExp(searchVal, 'gi'))) {
                            filterData.push(item);
                        }
                    }
                });
                if (filterData.length > 0) {
                    for (var i = 0; i < filterData.length; i++) {
                        if (i <= 9) {
                            var isCheck = this.seller_selectIdList.indexOf(filterData[i].ID) != -1;
                            str += "<div class='check-business-item clearfix'><span>" + filterData[i].Name + "</span><span class='incentive-i-check-busines-btn" + (isCheck ? " active" : "") + "' data-type='" + filterData[i].ID + "' data-shopId='" + filterData[i].ID + "'></span></div>";
                        } else {
                            break;
                        }
                    }
                } else {
                    str += '<p class="nodata-tips">暂无数据</p>';
                }
                $("#incentive_businessSearchResult").show().find('.result-list').html(str);
            } else {
                $("#incentive_businessSearchResult").hide();
            }
        }
    },
    updateSelectedStatus: function () {
        var that = this;
        $('#incentive_shopSelList .incentive-s-check-busines-btn').each(function () {
            var id = $(this).data('shopid');
            var i = that.seller_selectIdList.indexOf(id)
            if (i != -1) {
                if (!$(this).hasClass('active')) {
                    that.seller_selectIdList.splice(i, 1);
                }
            } else {
                if ($(this).hasClass('active')) {
                    that.seller_selectIdList.push(id);
                }
            }
        });
        //二级全选框
        $('#incentive_shopSelList .incentive-select-item').each(function () {
            if ($(this).find('.incentive-s-check-busines-btn').length == $(this).find('.incentive-s-check-busines-btn.active').length) {
                $(this).find('.incentive-all-check-Business-btn').addClass('active');
            } else {
                $(this).find('.incentive-all-check-Business-btn').removeClass('active');
            }
        });
        //一级全选框
        if (that.ruleType === that.ruleTypeYeTai) {
            $('#incentive_shopSelList .incentive-select-item').each(function () {
                if ($(this).find('.incentive-s-check-busines-btn').length == $(this).find('.incentive-s-check-busines-btn.active').length) {
                    $('#incentive_selectAllBtn').addClass('active');
                } else {
                    $('#incentive_selectAllBtn').removeClass('active');
                }
            });
        } else {
            if ($('#incentive_shopSelList .incentive-all-check-Business-btn').length == $('#incentive_shopSelList .incentive-all-check-Business-btn.active').length) {
                $('#incentive_selectAllBtn').addClass('active');
            } else {
                $('#incentive_selectAllBtn').removeClass('active');
            }
        }
        //选择数量
        $("#incentive_selectShopNum").html(this.seller_selectIdList.length);
        this.busines_mallList.forEach(function (item) {
            if (item.ID == that.curselectMall.ID) {
                item.selectIDs = that.seller_selectIdList;
            }
        });
        this.renderMall(this.busines_mallList);
    },
    initBusinesEvent: function () {
        var that = this;
        //集团切换
        $(document).on('click', '#incentive_seller_Content .incentive-mall-list .mall-item', function () {
            var mallid = $(this).data('id'), name = $(this).data('name'), i = $(this).index();
            if (i > -1) {
                $(this).addClass('active').siblings().removeClass('active');
                $("#incentive_selectShopName").html(name);
                $("#incentive_search_busines_Key").val("");
                $("#incentive_businessSearchResult").hide();
                $("#incentive_shopSelList").html("");
                that.curselectMall = that.busines_mallList[i];
                that.seller_selectIdList = that.curselectMall.selectIDs;
                that.getShop(mallid);
            }
        })
        //单选
        $(document).on('click', '#incentive_shopSelList .incentive-s-check-busines-btn', function () {
            $(this).toggleClass('active');
            $("#incentive_businessSearchResult").hide();
            that.updateSelectedStatus();
        });
        //一级全选
        $(document).on('click', '#incentive_selectAllBtn', function () {
            var $this = $(this);
            $('#incentive_seller_Content .incentive-s-check-busines-btn').each(function () {
                if ($this.hasClass('active')) {
                    $(this).removeClass('active');
                } else {
                    $(this).addClass('active');
                }
            });
            $("#incentive_businessSearchResult").hide();
            that.updateSelectedStatus();
        });
        //二级全选
        $(document).on('click', '#incentive_shopSelList .incentive-all-check-Business-btn', function () {
            var $this = $(this).parents('.incentive-select-item').find('.incentive-s-check-busines-btn');
            if ($(this).hasClass('active')) {
                $this.removeClass('active');
            } else {
                $this.addClass('active');
            }
            $("#incentive_businessSearchResult").hide();
            that.updateSelectedStatus();
        });
        //关闭搜索按钮
        $("#incentive_resultCloseBtn").click(function () {
            $("#incentive_businessSearchResult").hide();
        });
        //搜索输入
        $("#incentive_search_busines_Key").bind('input propertychange focus', function () {
            var val = $("#incentive_search_busines_Key").val();
            if (that.ruleType == that.ruleTypeShop) {
                that.getSearchShopData(val);
            }
            else if (that.ruleType == that.ruleTypeYeTai) {
                that.getSearchYeTaiData(val);
            }
        });
        //项目展开收起
        $(document).on('click', "#incentive_toggleMallBtn", function () {
            $('#incentive_seller_Content .incentive-mall-list').toggleClass('mall-list-hide');
            if ($('#incentive_seller_Content .incentive-mall-list').hasClass('mall-list-hide')) {
                $(this).html('展开');
            } else {
                $(this).html('收起');
            }
        });
        //搜素结果选择
        $(document).on('click', '.incentive-i-check-busines-btn', function () {
            var type = $(this).data('type'), id = $(this).data('shopid');
            $(this).toggleClass('active');
            $('#incentive_seller_Content .incentive-s-check-busines-btn').each(function () {
                if ($(this).data('type') == type && $(this).data('shopid') == id) {
                    $(this).toggleClass('active');
                }
            });
            that.updateSelectedStatus();
        });
        //弹窗关闭
        $(".incentive-closeSellter").click(function () {
            $("#incentive_search_busines_Key").val("");
            $("#incentive_businessSearchResult").hide();
            that.busines_mallList = JSON.parse(JSON.stringify(that.busines_lastmallList));
            that.busines_mallList.forEach(function (item) {
                if (item.ID == that.curselectMall.ID) {
                    that.seller_selectIdList = item.selectIDs;
                    that.curselectMall = item;
                }
            });
            that.getShop(that.curselectMall.ID);
        });
        //确定
        $("#incentive_btnConfirmSeller").click(function () {
            that.busines_lastmallList = JSON.parse(JSON.stringify(that.busines_mallList));
            $("#incentive_search_busines_Key").val("");
            $("#incentive_businessSearchResult").hide();

            var shopNum = 0;
            that.busines_mallList.forEach(function (item) {
                shopNum += item.selectIDs.length;
            });
            $("#selectedShopCount").text(shopNum);
        });
    }
};