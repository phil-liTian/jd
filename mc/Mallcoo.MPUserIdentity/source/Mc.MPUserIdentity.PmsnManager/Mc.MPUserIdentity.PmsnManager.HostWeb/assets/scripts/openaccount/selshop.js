var shopSelectCompent = {
    //已选择数据
    hasSelectList: [], //CVE.UpdateData.data.JoinShopList
    //商户相关数据
    shopList: [],      //CVE.shopList {data,data2}
    //商户ID数据
    shopIdList: [],
    //初始化
    init: function () {
        this.initMockData();
        this.initTemplate();
        this.active();
    },
    //底部选区数据
    initTemplate: function () {
        if (!$.isEmptyObject(this.shopList)) {
            var html = "",
                _that = this,
                isCheck = false;
            $(_that.shopList.data2).each(function (index, item) {
                html += "<div class='select-item'><div class='select-title'><span class='all-check-btn check-btn' data-type='" + item.ID + "'></span><span>" + item.Name + "</span></div><div class='select-inner clearfix'>";
                $(_that.shopList.data).each(function (index2, item2) {
                    if (item2.MCT.ID == item.ID) {
                        if ($.isEmptyObject(_that.hasSelectList)) {
                            html += "<span class='s-check-btn' data-shopId='" + item2.Id + "'>" + item2.Name + "</span>";
                        } else {
                            $(_that.hasSelectList).each(function (index3, item3) {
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
            $("#shopList").html(html);
            _that.updateSelectData();
        }
    },
    //关键字查询
    searchData: function () {
        if (!$.isEmptyObject(this.shopList)) {
            var html = "",
                _that = this,
                val = $("#searchKey").val(),
                isCheck = false,
                i = 0,
                filterData = [];
            if (!val) {
                $("#searchKey").siblings('.result-inner').hide().find('.result-list').html('');
            } else {
                $(_that.shopList.data).each(function (index2, item2) {
                    if (item2.Name.indexOf(val) != -1) {
                        filterData.push(item2); //过滤搜索数据
                    }
                });
                if (filterData.length > 0) {
                    $(_that.shopList.data2).each(function (index, item) {
                        $(filterData).each(function (index2, item2) {
                            if (item2.MCT.ID == item.ID) {
                                isCheck = _that.getStatus(item.ID + "", item2.ID + "");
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
    },
    //模拟接口数据
    initMockData: function () {
        //已核销数据
        this.hasSelectList = [
            {
                ID: 1045212,
                Name: "珠宝首饰1",
                Logo: ""
            },
            {
                ID: 1045213,
                Name: "珠宝首饰2",
                Logo: ""
            }
        ];
        //商户相关数据
        this.shopList = {
            // 商户数据
            data: [{
                HasPasswordForVerify: false,
                FunModuleList: null,
                ID: 1045211,
                Logo: "",
                MCT: {
                    ID: 220,
                    ParentId: 0,
                    Name: "珠宝首饰1"
                },
                Name: "t1-1"
            },
                {
                    HasPasswordForVerify: false,
                    FunModuleList: null,
                    ID: 1045212,
                    MCT: {
                        ID: 220,
                        ParentId: 0,
                        Name: "珠宝首饰1"
                    },
                    Logo: "",
                    Name: "t1-2"
                },
                {
                    HasPasswordForVerify: false,
                    FunModuleList: null,
                    ID: 1045213,
                    MCT: {
                        ID: 221,
                        ParentId: 0,
                        Name: "珠宝首饰2"
                    },
                    Logo: "",
                    Name: "t2-1"
                },
                {
                    HasPasswordForVerify: false,
                    FunModuleList: null,
                    ID: 1045214,
                    MCT: {
                        ID: 221,
                        ParentId: 0,
                        Name: "珠宝首饰2"
                    },
                    Logo: "",
                    Name: "t2-2"
                },
                {
                    HasPasswordForVerify: false,
                    FunModuleList: null,
                    ID: 1045215,
                    MCT: {
                        ID: 222,
                        ParentId: 0,
                        Name: "珠宝首饰3"
                    },
                    Logo: "",
                    Name: "t3-1"
                },
                {
                    HasPasswordForVerify: false,
                    FunModuleList: null,
                    ID: 1045216,
                    MCT: {
                        ID: 222,
                        ParentId: 0,
                        Name: "珠宝首饰3"
                    },
                    Logo: "",
                    Name: "t3-2"
                }
            ],
            //商户类型数据
            data2: [{
                ID: 220,
                ParentId: 0,
                Name: "珠宝首饰1"
            },
                {
                    ID: 221,
                    ParentId: 0,
                    Name: "珠宝首饰2"
                },
                {
                    ID: 222,
                    ParentId: 0,
                    Name: "珠宝首饰3"
                }
            ]
        }
    },
    //更新全选按钮状态
    checkSelectAll: function () {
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
    },
    //底部选区选中状态
    getStatus: function (type, Id) {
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
    },
    //更新选取信息
    updateSelectData: function () {
        var _that = this;
        _that.shopIdList = [];
        _that.checkSelectAll();
        $('.s-check-btn').each(function () {
            if ($(this).hasClass('active')) {
                _that.shopIdList.push($(this).attr('data-shopId'));
            }
        });
        $(".has-select-num").html(_that.shopIdList.length);
    },
    //事件
    active: function () {
        var _that = this;
        //单选
        $('body').on('click', '.s-check-btn', function () {
            $("#searchKey").siblings('.result-inner').hide();
            $(this).toggleClass('active');
            _that.updateSelectData();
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
            _that.updateSelectData();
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
            _that.updateSelectData();
        });
        //下拉框单选
        $('body').on('click', '.i-check-btn', function () {
            var type = $(this).attr('data-type');
            var Id = $(this).attr('data-shopId');
            $(this).toggleClass('active');
            $('.s-check-btn').each(function () {
                if ($(this).attr('data-type') == type && $(this).attr('data-shopId') == Id) {
                    $(this).toggleClass('active');
                    _that.updateSelectData();
                }
            });
        });
        //关闭按钮
        $(".close-btn").click(function () {
            $(this).parents(".result-inner").hide();
        });
        //输入框
        $("#searchKey").bind('input propertychange focus', function () {
            _that.searchData();
        });
        //弹窗关闭，输入框内容重置
        $('#myModal').on('hide.bs.modal', function (e) {
            $("#searchKey").val("");
            $("#searchKey").siblings('.result-inner').hide().find('.result-list').html('');
        });
    }
}

shopSelectCompent.init();