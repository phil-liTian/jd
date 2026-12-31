var deviceLandscape = document.body.clientWidth > $DeviceLandscapeWidth ? true : false;
var page = {
    pageIndex: 0,
    pageSize: 6,//每页显示数量
    pageTotal: 0,
    dataList: [],
    switchVer: true,
    detailPath: '',
    detailPage: 'detail',
    Type: 0,
    request: {
        MallID: $mid,
        CID: 0,
        SCID: 0,
        PS:120
    },
    init: function () {

        if (deviceLandscape) {//横屏
            page.pageSize = 3;
        } else {
            page.pageSize = 4;
        }

        page.getMallConfig();

        //page.getListData(function () {
        //    page.loadListData();
        //});

        //十分钟后清除数据
        setTimeout(function () {
            page.activityList = [];
            page.dataList = [];
        }, 600000);
    },
    gotoMenuPage: function (url) {
        app.gotoPage(url);
    },
    getMallConfig: function () {
        var _this = this;
        var postData = {
            MallID: $mid,
            ConfigKey: "SGT_BigScreenActivities"
        }
        invokeAPI($SiteDomain_API + "MallExtentionConfig/GetMallExtentionConfig", postData, {
            successCallback: function (res) {
                var ConfigValue = res.d.ConfigValue;
                $(".nodata").hide();
                if (ConfigValue != null) {
                    var value = JSON.parse(ConfigValue);
                    if (value.length > _this.Type) {
                        var cid = value[0];
                        var sid = value[_this.Type];
                        console.log("cid = " + cid + ",sid = " + sid);
                        _this.request.CID = cid;
                        _this.request.SCID = sid;
                        page.getListData(function () {
                            page.loadListData();
                        });
                    }
                } else {
                    $(".nodata").show();
                }
            },
            errorCallback: function (err) {
                $(".nodata").show();
            }
        });
    },
    getListData: function (callback) {
        var requestData = {};
        $.extend(requestData, this.request);
        invokeAPI($ContentServiceUrl + "Article/GetList", requestData, {
            successCallback: function (res) {
                $(".nodata").hide();
                var data = res.d.l;
                if (data != null && data.length > 0) {
                    page.pageTotal = Math.ceil(data.length / page.pageSize);
                    for (var i = 0; i < page.pageTotal; i++) {
                        if (page.dataList[i] === undefined) {
                            page.dataList[i] = [];
                        }
                        for (var j = 0; j < page.pageSize; j++) {
                            var _index = i * page.pageSize + j;
                            if (_index < data.length) {
                                var _temp = data[_index];
                                _temp.BigImage = util.formatFullImgUrl(_temp.p, 392, 198, 2, 100);
                                _temp.Detail = util.formatFullImgUrl(_temp.ps, 156, 156, 2, 100);//二维码图片
                                _temp.Title = _temp.t;
                                _temp.SubTitle = _temp.s;
                                page.dataList[i].push(_temp);
                            }
                        }
                    }
                } else {
                    page.dataList = undefined;
                }
                if(page.pageTotal <= 1){
                    $(".fixedpagebtns").hide();
                } else {
                    $(".fixedpagebtns").show();
                }
                if (typeof (callback) === "function") {
                    callback();
                }
            },
            errorCallback: function (res) {
                page.activityList = undefined;
                page.dataList = undefined;
                $(".nodata").show();
                $(".fixedpagebtns").hide();
                $("#pagenum").hide();
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }

        });
    },
    loadListData: function () {
        $(".nodata").hide();
        if (page.dataList !== undefined && page.dataList.length === 0) {
            //获取数据
            page.getListData(page.loadListData);
            return;
        }
        if(page.dataList === undefined ){
            $(".nodata").show();
            $(".fixedpagebtns").hide();
            $("#pagenum").hide();
            return;
        }
        var data = page.dataList[page.pageIndex];
        if (data === undefined) {
            if (page.pageIndex > 0) {
                page.pageIndex = page.dataList.length - 1;
            } else {
                page.pageIndex = 0;
            }
            data = page.dataList[page.pageIndex];
        }
        //加载列表
        var html = doT.template($('#list_temp').html())(data);
        if (html.trim() == "") {
            //html = '<div class="nodata">暂无优惠</div>';
            $(".nodata").show();
            $("#pagenum").html('');
        } else {
            $("#pagenum").html(page.pageIndex + 1 + '/' + page.pageTotal);
        }
        $("#list").html(html);

        //处理 翻页按钮
        if (page.pageTotal <= 1) {
            $(".fixedpagebtns").hide();
            $("#pagenum").hide();
        } else {
            $(".fixedpagebtns").show();
            $("#pagenum").show();
        }
        $("#upPage").removeAttr('disabled');
        $("#nextPage").removeAttr('disabled');
        if (page.pageIndex == 0) {
            $("#upPage").attr('disabled', 'disabled');
        } else if (page.pageIndex + 1 == page.pageTotal) {
            $("#nextPage").attr('disabled', 'disabled');
        }
    },
    gotoPage: function (num) {
        if (num === 0) {
            this.pageIndex = 0;
        } else {
            if (num >= page.pageTotal) {
                page.pageIndex = page.pageTotal;
            } else if (num < 0) {
                //page.pageIndex = 0;
            }
            page.pageIndex += num;
        }
        page.loadListData();
    }
};