//统一系统功能组件
//使用场景一：同一页面有多个对象关联系统功能组件，可动态增减，任一时刻仅显示当前激活对象的系统功能，共用一个系统功能组件的展现，但是系统功能组件数据各自独立。
//使用场景二：同一页面有多个对象关系系统功能组件，可动态增减，多个系统功能同时展现，各自独立。

(function () {
    var _mallID = 0;
    // 从location.search中获取mallID参数
    var match = location.search.match(/[?&]mallID=([^&]*)/);
    if (match && match[1]) {
        _mallID = parseInt(match[1], 10) || 0;
    }
    console.log('_mallID', _mallID);
    
    var _optionList = [];
    var _supportKeyup = false;//是否开启自定义链接的keyup事件
    //临时分类集合
    var CategoryList = {};

    function template()  {
        return  `
        <div class="mc-sysfunction-root">
            <input class="mc-sysfunction-hdoptionList" type="hidden" value='{{ optionListJson | safe }}' />
            <div class="row">
                <div class="col-md-12" style="margin-left:20px;">
                    <div class="form-group">
                        <div class="col-md-9">
                            <div class="radio-list" data-code="">
                                <label class="radio-inline" style="display:none;">
                                    <input type="radio" name="mc-sysfunction-cmstype" value="0">无
                                </label>
                                <label class="radio-inline">
                                    <input type="radio" name="mc-sysfunction-cmstype" value="1">系统功能
                                </label>
                                <label class="radio-inline">
                                    <input type="radio" name="mc-sysfunction-cmstype" value="2">自定义链接
                                </label>
                                <label class="radio-inline mc-sysfunction-cmstype-miniprogram" style="display:none;">
                                    <input type="radio" name="mc-sysfunction-cmstype" value="3">小程序跳转
                                </label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <!--/row-->
            <div class="row" style="display:none;">
                <div class="col-md-12">
                    <div class="form-group mc-sysfunction-url">
                        <div class="col-md-9">
                            <input type="text" class="form-control mc-sysfunction-funtionurl" placeholder="">
                        </div>
                    </div>
                </div>
            </div>
            <!--/row-->
            <div class="row" style="display:none;">
                <div class="col-md-12">
                    <div class="form-group">
                        <!--<label class="col-md-3 control-label"></label>-->
                        <div class="col-md-4">
                            <select class="form-control mc-sysfunction-first">
                                <option value="">请选择</option>
                                ${_optionList.map(function(item) {
                                    return `<option value="${item.MSysfunction}" data-optiontype="${item.OptionType}">${item.Name}</option>`
                                }).join("")}
                            </select>
                        </div>
                        <div class="col-md-4" style="display:none;">
                            <select class="form-control mc-sysfunction-second">
                                <option value="">请选择</option>
                            </select>
                        </div>
                        <!--分类-->
                        <div class="col-md-4" style="display:none;">
                            <select class="form-control select2 mc-sysfunction-category">
                                <option value="">请选择</option>
                            </select>
                        </div>
                        <!--详情-->
                        <div class="col-md-4" style="display:none;">
                            <select class="form-control mc-sysfunction-detail">
                                <option value="">请选择</option>
                            </select>
                        </div>
                    </div>
                </div>
            </div>
            <!--/row-->
            <div class="row mc-sysfunction-miniprogram" style="display:none;">
                <div class="col-md-12">
                    <div class="form-group">
                        <label class="col-md-2 control-label">小程序appid</label>
                        <div class="col-md-10">
                            <input type="text" class="form-control mc-sysfunction-miniprogram-appid" placeholder="">
                        </div>
                    </div>
                </div>
                <div class="col-md-12">
                    <div class="form-group">
                        <label class="col-md-2 control-label">小程序path</label>
                        <div class="col-md-10">
                            <input type="text" class="form-control mc-sysfunction-miniprogram-path" placeholder="">
                        </div>
                    </div>
                </div>
                <div class="col-md-12">
                    <div class="form-group">
                        <label class="col-md-2 control-label" style="white-space: nowrap !important;">小程序extraData</label>
                        <div class="col-md-10">
                            <input type="text" class="form-control mc-sysfunction-miniprogram-extradata" placeholder="">
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal fade mc-sysfunction-modal" aria-hidden="true">
                <div class="modal-dialog modal-wide">
                    <div class="modal-content">
                        <div class="modal-header">
                            <input class="mc-sysfunction-searchtype" type="hidden" />
                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                            <h4 class="modal-title">选择详情</h4>
                        </div>
                        <div class="modal-body">
                            <form action="#" class="horizontal-form" onkeydown="if(event.keyCode==13)return false;">
                                <div class="form-body" data-always-visible="1" data-rail-visible1="1">
                                    <div class="row">
                                        <div class="form-group col-md-12 sysfuncd_detail">
                                            <label>
                                                <span class="tuanClass"> 团购名称:</span>
                                                <span class="shopClass"> 商品名称/编号:</span>
                                                <span class="wechatClass"> 客服名称:</span>
                                            </label>
                                            <input type="text" class="form-control input-medium inline mc-sysfunction-keyword" />

                                            <label class="tuanClass">
                                                <span style="display:inline-block;">分类:</span>
                                            </label>
                                            <select class="form-control input-medium inline mc-sysfunction-categoryId tuanClass">
                                                <option>请选择</option>
                                            </select>
                                            <label class="tuanClass">
                                                <span style="display:inline-block;">团购类型:</span>
                                            </label>
                                            <select class="form-control input-medium inline mc-sysfunction-type tuanClass">
                                                <option value="">请选择</option>
                                                <option value="1">团购</option>
                                                <option value="2">拼团</option>
                                                <option value="3">秒杀</option>
                                            </select>

                                            <label class="shopClass wechatClass">
                                                <span style="display:inline-block;">商户:</span>
                                            </label>
                                            <select class="form-control input-medium inline mc-sysfunction-shoId shopClass wechatClass">
                                            </select>
                                            <label class="shopClass">
                                                <span style="display:inline-block;">商品库:</span>
                                            </label>
                                            <select class="form-control input-medium inline mc-sysfunction-channelId shopClass">
                                            </select>

                                            <label class="wechatClass">
                                                <span style="display:inline-block;">客服属性:</span>
                                            </label>
                                            <select class="form-control input-medium inline mc-sysfunction-kfAttribute wechatClass">
                                                <option value="0">全部</option>
                                                <option value="2">项目企微客服</option>
                                                <option value="3">第三方企微客服</option>
                                            </select>
                                            <br /><br />
                                            <label class="wechatClass">
                                                <span style="display:inline-block;">客服类型:</span>
                                            </label>
                                            <select class="form-control input-medium inline mc-sysfunction-kfType wechatClass">
                                                <option value="0">全部</option>
                                                <option value="1">项目客服</option>
                                                <option value="2">商户客服</option>
                                            </select>
                                            <label class="wechatClass">
                                                <span style="display:inline-block;">应用场景:</span>
                                            </label>
                                            <select class="form-control input-medium inline mc-sysfunction-scene wechatClass">
                                                <option value="0">全部</option>
                                                <option value="1">项目小程序客服</option>
                                                <option value="2">电商客服</option>
                                            </select>
                                            <label class="wechatClass" >
                                                <span style="display:inline-block;"> 客服ID:</span>
                                            </label>
                                            <input type="text" class="form-control input-medium inline mc-sysfunction-wechatId wechatClass" />

                                            <br />
                                            <br />
                                            <button class="btn blue mc-sysfunction-searchdetail" onclick="mc_sysfunction_searchData()" type="button"><i class="icon-search"></i>搜索</button>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="portlet box">
                                                <div class="portlet-body">
                                                    <div class="table-responsive mc-sysfunction-list">
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </form>
                        </div>
                        <div class="modal-footer">
                            <button type="button" data-dismiss="modal" class="btn default">关闭</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>`
    }

    window.curCommonSysfunction = null;//当前正在操作的系统功能组件（一个页面可能有一个或多个系统功能组件，但只有一个当前正在操作的）
    window.mc_sysfunction_template = null;//html模板数据
    var mc_sysfunction_domainurl = null;
    var mc_sysfunction_modal = null;
    var mSysfunction = {//MSysfunctionList 枚举值 目前只添加了需要的，如需要别的枚举值，请自行添加
        Movie: 10,
        CinemaList: 11,
        CinemaDetail: 12,
        MovieOrderList: 14,
        MallGroupon: 20,
        MallGrouponList: 21,
        MallGrouponCategory: 22,
        MallGrouponDetail: 23,
        MallGrouponOrderList: 24,
        Promotion: 30,
        PromotionList: 31,
        PromotionCategory: 32,
        PromotionDetail: 33,
        Activity: 40,
        ActivityList: 41,
        ActivityCategory: 42,
        ActivityDetail: 43,
        MyAtivity: 44,
        SignUpRecord: 45,
        Shop: 50,
        ShopList: 51,
        ShopDetail: 52,
        Food: 60,
        FoodList: 61,
        MyBook: 62,
        Integral: 70,
        SelfIntegral: 71,
        PhotoIntegral: 72,
        ScanQRCodeIntegral: 73,
        BonusSearch: 74,
        AppletIntegral: 75,
        Lottery: 80,
        LotteryGGL: 81,
        LotteryYYY: 82,
        LotteryLHJ: 83,
        LotteryDZP: 84,
        Map: 90,
        ShopLocation: 91,
        FloorMap: 92,
        Park: 100,
        ParkList: 101,
        ParkOrderList: 102,
        ParkBindCarManage: 103,
        Content: 110,
        ContentCategoryList: 111,
        ContentList: 112,
        ContentDetail: 113,
        Application: 120,
        ScanQRCode: 121,
        Checkin: 122,
        Wait: 123,
        Feedback: 124,
        MallIntro: 125,
        Register: 130,
        Notice: 131,
        UserCenter: 140,
        UserCenterIndex: 141,
        CouponIndex: 142,
        MemberBenefits: 143,
        MyQueue: 151,
        Service: 160,
        ServiceList: 161,
        Gift: 170,
        GiftList: 171,
        GiftRecord: 172,
        GiftCategory: 173,
        GiftDetail: 174,
        Shopping: 180,
        ProductDetail: 184,
        ProductChoiseCategory: 185,
        ProductCategory: 186,
        ProductShoppingCar: 187,
        ProductOrder: 188,
        MallcooPay: 190,
        MallcooPayDetail: 194,
        Medal: 210,
        MedalMissionList: 211,
        MedalList: 212,
        GoldCoinParadise: 220,
        GoldCoinParadiseIndex: 221,
        WeChatCustomer: 230,
        WeChatCustomerIndex: 231,
        MarketingPlugin: 260,
        Marketing_Rotary: 261,
        Marketing_Shake: 262,
        Marketing_Scroll: 263,
        Marketing_Scratch: 264
    };
    // CommonSysfunction object，index从0开始
    var CommonSysfunction = function (element, index) {
        index = index || 0;
        this.index = index;
        this.element = $(element);
        this.sysfunctionResID = null;//系统功能资源ID，未保存过的为null，可以通过>0来判断是否存在

        if (mc_sysfunction_modal == null) {
            mc_sysfunction_modal = $('.mc-sysfunction-modal');
        }
        else {//仅需要一个全局modal
            this.element.find('.mc-sysfunction-modal').remove();
        }
        this.element_cmstype = this.element.find('.radio-inline [name=mc-sysfunction-cmstype]');
        this.element_cmstype.attr("name", "mc-sysfunction-cmstype" + index);//增加序号
        this.element_funtionurl = this.element.find(".mc-sysfunction-funtionurl");//自定义链接
        this.element_first = this.element.find(".mc-sysfunction-first");
        this.element_second = this.element.find(".mc-sysfunction-second");
        this.element_category = this.element.find(".mc-sysfunction-category");
        this.element_detail = this.element.find(".mc-sysfunction-detail");
        //miniprogram
        this.element_miniprogram_appid = this.element.find(".mc-sysfunction-miniprogram-appid");
        this.element_miniprogram_path = this.element.find(".mc-sysfunction-miniprogram-path");
        this.element_miniprogram_extradata = this.element.find(".mc-sysfunction-miniprogram-extradata");

        //bind event
        this.element_cmstype.on({ 'click': $.proxy(this.changeCmsType, this) });
        this.element_funtionurl.on({ 'blur': $.proxy(this.changeUrl, this) });
        this.element_miniprogram_appid.on({ 'blur': $.proxy(this.changeMiniprogramAppid, this) });
        this.element_miniprogram_path.on({ 'blur': $.proxy(this.changeMiniprogramPath, this) });
        this.element_miniprogram_extradata.on({ 'blur': $.proxy(this.changeMiniprogramExtradata, this) });
        if (_supportKeyup) {
            this.element_funtionurl.on({ 'keyup': $.proxy(this.changeUrl, this) });
            this.element_miniprogram_appid.on({ 'keyup': $.proxy(this.changeMiniprogramAppid, this) });
            this.element_miniprogram_path.on({ 'keyup': $.proxy(this.changeMiniprogramPath, this) });
            this.element_miniprogram_extradata.on({ 'keyup': $.proxy(this.changeMiniprogramExtradata, this) });
        }
        this.element_first.on({ 'change': $.proxy(this.changeFirst, this) });
        this.element_second.on({ 'change': $.proxy(this.changeSecond, this) });
        this.element_category.on({ 'change': $.proxy(this.changeCategory, this) });
        this.element_detail.on({ 'click': $.proxy(this.clickDetail, this) });

        //自定义变更事件
        this.onCustomerChange = null;
    };

    CommonSysfunction.prototype = {
        constructor: CommonSysfunction,

        //变更功能-打开内容类型
        changeCmsType: function (e) {
            var cmsType = $(e.target).val();
            var rowUrl = this.element.find(".row:eq(1)");
            var rowSysfunc = this.element.find(".row:eq(2)");
            var miniUrl = this.element.find(".row:eq(3)");

            rowSysfunc.hide();
            rowUrl.hide();
            miniUrl.hide();
            if (cmsType == 1) {
                this.element_first.val("");
                this.element_first.trigger("change");
                rowSysfunc.show();
            }
            else if (cmsType == 2) {
                rowUrl.show();
            }
            else if (cmsType == 3) {//miniprogram
                miniUrl.show();
            }

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        changeUrl: function (e) {
            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },
        changeMiniprogramAppid: function (e) {
            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },
        changeMiniprogramPath: function (e) {
            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },
        changeMiniprogramExtradata: function (e) {
            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        changeFirst: function (e) {
            this.element_second.closest("div").hide();
            this.element_category.closest("div").hide();
            this.element_detail.closest("div").hide();

            var optiontype = this.element_first.find("option:selected").data("optiontype");
            if (optiontype != 1) {//SysFuncOptionType.Label 只有标签类型才显示第二级选项
                this.element_second.empty();
                this.element_category.empty();
                this.element_detail.empty();

                if (typeof (this.onCustomerChange) == "function") {
                    this.onCustomerChange();
                }
                return;
            }

            var html = '<option value="">请选择</option>';
            var val = this.element_first.val();
            var jsevent = "";
            if (val != "") {
                $(_optionList).each(function (index, item) {
                    if (item.MSysfunction == val) {
                        $(item.ChildrenList).each(function (subIndex, subItem) {
                            jsevent = "";
                            if (subItem.OptionType == 3) {//jsevent
                                jsevent = 'data-jsevent="' + subItem.JsEvent + '"';
                            }
                            html += '<option value="' + subItem.MSysfunction + '" data-optiontype="' + subItem.OptionType + '" " ' + jsevent + '>' + subItem.Name + '</option>';
                        });
                    }
                });
            }

            this.element_second.closest("div").show();
            this.element_second.empty();
            this.element_second.html(html);

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }

            this.element_second.trigger("change");
        },

        changeSecond: function (e) {
            var optiontype = this.element_second.find("option:selected").data("optiontype");
            var val = this.element_second.val();
            this.element_category.closest("div").hide();
            this.element_detail.closest("div").hide();
            if (optiontype == 4) {//分类，对应枚举SysFuncOptionType.Category
                this.element_category.closest("div").show();
                this.loadCategory(_mallID, val);
            }
            else if (optiontype == 6) {//详情Detail
                this.element_detail.html('<option value="">请选择</option>');
                this.element_detail.closest("div").show();
            }
            else {
            }

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        changeCategory: function (e) {
            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        //点击详情下拉列表
        clickDetail: function (e) {
            var lastSearchType = mc_sysfunction_modal.find(".mc-sysfunction-searchtype").val();
            var searchType = this.element_second.val();
            $("#FuncItemName").focus();
            if (searchType == lastSearchType) {
                /*if (searchType != 231 && searchType != "231") {
                    mc_sysfunction_modal.modal('show');
                    $("#qyKfID").modal('hide');
                }
                else {
                    mc_sysfunction_modal.modal('hide');
                    $("#qyKfID").modal('show'); 
                    selctQwKf(Tools.GetParam('mallid'), null, this.element_detail.val());
                }*/
                if (searchType != 231 && searchType != "231")
                    mc_sysfunction_modal.modal('show');
                else {
                    //清空上次的详情列表
                    mc_sysfunction_modal.find('.mc-sysfunction-keyword').val("");
                    mc_sysfunction_modal.find('.mc-sysfunction-list').empty();

                    var title = this.element_second.find("option:selected").text();
                    mc_sysfunction_modal.find(".mc-sysfunction-searchtype").val(this.element_second.val());
                    mc_sysfunction_modal.find('.modal-title').text(title);
                    mc_sysfunction_modal.modal('show');
                }
            }else {
                //清空上次的详情列表
                mc_sysfunction_modal.find('.mc-sysfunction-keyword').val("");
                mc_sysfunction_modal.find('.mc-sysfunction-list').empty();

                var title = this.element_second.find("option:selected").text();
                mc_sysfunction_modal.find(".mc-sysfunction-searchtype").val(this.element_second.val());
                mc_sysfunction_modal.find('.modal-title').text(title);
                mc_sysfunction_modal.modal('show');
            }
            curCommonSysfunction = this;
            if (searchType == "231" || searchType != lastSearchType) {
                mc_sysfunction_searchData(null, this.element_detail.val(),true);
                //$(".mc-sysfunction-searchdetail").click();
            }

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        //搜索详情列表
        searchData: function (pageIndex,svalue,firstclick) {
            var pageContent = $('.mc-sysfunction-list');
            App.blockUI(pageContent, false);
            var shopId = "";
            var channelId = "";
            if ($(".mc-sysfunction-shoId").length>0 && $(".mc-sysfunction-shoId").html().indexOf("select2") > -1 && this.element_second.val()==mSysfunction.ProductDetail) {
                shopId = $(".mc-sysfunction-shoId").data('select2').val();
                channelId = $(".mc-sysfunction-channelId").data('select2').val();
                shopId = shopId == "全部" ? "" : shopId;
                channelId = channelId == "全部" ? "" : channelId;
            }
            console.log('_mallID', _mallID);
            
            var postData = {
                mallId: _mallID,
                type: this.element_second.val(),
                keyword: $(".mc-sysfunction-keyword").val(),
                categoryId: $(".mc-sysfunction-categoryId").val(),
                dataType: $(".mc-sysfunction-type").val(),
                jsFunc: "mc_sysfunction_searchData",
                shopId: shopId,
                channelId: channelId,
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            };
            var that = this;
            if (postData.type == "231") {
                $(".tuanClass").css("display", "none");
                $(".shopClass").css("display", "none");
                $(".wechatClass").css("display", "inline-block");
                if ($(".mc-sysfunction-shoId").length > 0 && $(".mc-sysfunction-shoId").html().indexOf("select2") > -1) {
                    shopId = $(".mc-sysfunction-shoId").data('select2').val();
                    shopId = shopId == "全部" ? "" : shopId;
                    shopId == null ? "" : shopId;
                }
                if (firstclick) {
                    $(".mc-sysfunction-wechatId").val(svalue);
                }
                    var postWeChatData = {
                        "mallId": _mallID,
                        "pageIndex": (pageIndex == null) ? 1 : pageIndex,
                        "pageSize": App.PageSize,
                        "id": firstclick == null ? $(".mc-sysfunction-wechatId").val() : svalue,
                        "kfAttribute": $(".mc-sysfunction-kfAttribute").val(),
                        "kfType": $(".mc-sysfunction-kfType").val(),
                        "scene": $(".mc-sysfunction-scene").val(),
                        "shopId": shopId,
                        "shopName": "",
                        "kfName": $(".mc-sysfunction-keyword").val()
                };
                $.ajax({
                    type: "POST",
                    xhrFields: { withCredentials: true },
                    url: mc_sysfunction_domainurl + "/api/mp/enterprisewx/corpKf/moduleList",
                    dataType: 'json',
                    data: JSON.stringify(postWeChatData),
                    headers: {
                        'Content-Type': 'application/json',
                        'Cookie': "mp_session=" + getCookie("mp_session")
                    },
                    success: function (res) {
                        if (res.m == 1) {
                            postData.WechatTotalCount = res.d.data.totalCount;
                            postData.WechatCustomes = res.d.data.data;
                            that.searcList(postData, that, pageContent);
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips('查询企微客服失败，请重试！');
                    }
                });
            } else {
                that.searcList(postData, that, pageContent);
            }
        },
        searcList: function (postData, that, pageContent) {
            if (postData.type == mSysfunction.MallGrouponDetail) {
                $(".shopClass").css("display", "none");
                $(".wechatClass").css("display", "none");
                $(".tuanClass").css("display", "inline-block");
            } else if (postData.type == mSysfunction.ProductDetail) {
                $(".tuanClass").css("display", "none");
                $(".wechatClass").css("display", "none");
                $(".shopClass").css("display", "inline-block");
            } else if (postData.type == "231") {
                $(".tuanClass").css("display", "none");
                $(".shopClass").css("display", "none");
                $(".wechatClass").css("display", "inline-block");
            } else {
                $(".tuanClass").css("display", "none");
                $(".shopClass").css("display", "none");
                $(".wechatClass").css("display", "none");
            }
            if ( postData.categoryId === '请选择' ) {
                delete postData.categoryId;
            }
            
            $.ajax({
                type: "POST",
                xhrFields: { withCredentials: true },
                data: JSON.stringify(postData),
                contentType: "application/json;charset=UTF-8",
                url: mc_sysfunction_domainurl + "/api/mp/Sysfunction/SysfunctionListView",
                success: function (res) {
                    console.log('res========>', res);
                    
                    App.unblockUI(pageContent);
                    if (postData.type == "231") {
                        //Edit.selctQwKf(Tools.GetParam('mallid'));
                        // selctQwKf(Tools.GetParam('mallid'), "", svalue);

                        if ($(".mc-sysfunction-shoId").length > 0 && $(".mc-sysfunction-shoId").html().indexOf("select2") == -1) {
                            that.shopSelect(_mallID, $(".mc-sysfunction-shoId"), postData.shopId);
                        }
                        
                        // 使用前端渲染微信客服列表
                        if (res != null && res.m == 1 && res.d != null) {
                            var html = renderWechatCustomerListView(res.d);
                            pageContent.html(html);
                        } else {
                            pageContent.html("暂无数据");
                        }

                    } else {
                        if (postData.type == mSysfunction.MallGrouponDetail) {
                            that.tuanCategorySelect(_mallID, mSysfunction.MallGrouponCategory, $(".mc-sysfunction-categoryId"), postData.categoryId);
                        } else if (postData.type == mSysfunction.ProductDetail) {
                            if ($(".mc-sysfunction-shoId").length > 0 && $(".mc-sysfunction-shoId").html().indexOf("select2") == -1) {
                                that.shopSelect(_mallID, $(".mc-sysfunction-shoId"), postData.shopId);
                                that.channelSelect($(".mc-sysfunction-channelId"), postData.channelId);
                            }
                        }
                        
                        // 使用前端渲染不同类型的列表
                        if (res != null && res.m == 1 && res.d != null) {
                            var html = '';
                            var sf = '_id';
                            var sd = 'desc';
                            console.log('postData.type', postData.type, mSysfunction.CinemaDetail);
                            
                            switch (Number(postData.type)) {
                                case mSysfunction.ActivityDetail: // 活动
                                case mSysfunction.PromotionDetail: // 优惠
                                    var usedForType = postData.type === mSysfunction.ActivityDetail ? 1 : 2;
                                    html = renderPromotionListView(res.d.items, sf, sd, usedForType);
                                    break;
                                case mSysfunction.MallGrouponDetail: // 团购
                                    html = renderTuanListView(res.d.items, res.d.categoryList);
                                    break;
                                case mSysfunction.ShopDetail: // 商户
                                    html = renderShopListView(res.d.items);
                                    break;
                                case mSysfunction.CinemaDetail: // 影院
                                    html = renderShopMovieListView(res.d.items);
                                    break;
                                case mSysfunction.GiftDetail: // 礼品
                                    html = renderGiftListView(res.d.items);
                                    break;
                                case mSysfunction.ProductDetail: // 商品
                                    html = renderShoppingProductListView(res.d.items);
                                    break;
                                case mSysfunction.LotteryDZP: // 大转盘
                                case mSysfunction.LotteryGGL: // 刮刮乐
                                case mSysfunction.LotteryLHJ: // 老虎机
                                case mSysfunction.LotteryYYY: // 摇一摇
                                    html = renderLotteryListView(res.d.items);
                                    break;
                                case mSysfunction.Marketing_Rotary: // 幸运大转盘
                                case mSysfunction.Marketing_Shake: // 幸运摇一摇
                                case mSysfunction.Marketing_Scroll: // 幸运滚滚乐
                                case mSysfunction.Marketing_Scratch: // 幸运刮刮乐
                                    html = renderFunListView(res.d.items);
                                    break;
                                default:
                                    html = '<div>暂无数据</div>';
                                    break;
                            }
                            
                            pageContent.html(html);
                            
                            // 初始化分页
                            if (res.d && res.d.totalCount && res.d.pageIndex) {
                                $("#pageContainer").mcPager({
                                    pageIndex: res.d.pageIndex,
                                    pageSize: res.d.pageSize || 10,
                                    className: "pagination",
                                    totalPageCount: res.d.totalCount,
                                    ajaxProviderFormat: postData.jsFunc + "({0})"
                                });
                            }
                        } else {
                            if (typeof res === 'string' && res !== "") {
                                // 兼容旧格式
                                pageContent.html(res);
                            } else {
                                pageContent.html("暂无数据");
                            }
                        }
                    }

                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('操作失败，请重试！');
                }
            });
        },
        //团购分类下拉
        tuanCategorySelect: function (mallID, mSysfunction, $Id, val) {
            var PostData = {};
            PostData.mallID = mallID;
            PostData.mSysfunction = mSysfunction;
            var that = this;
            $.ajax({
                type: "POST",
                async: false,
                xhrFields: { withCredentials: true },
                data: JSON.stringify(PostData),
                contentType: "application/json;charset=UTF-8",
                url: mc_sysfunction_domainurl + "/api/mp/Sysfunction/GetSysfuncCategoryList",
                success: function (res) {
                    //判断是否获取成功
                    if (res.m === 1) {
                        that.showSearchCategory(res.d, $Id);
                        $Id.val(val);
                    } else {
                        App.showTips("获取分类列表失败");
                    }
                },
                error: function (res) {
                    App.showTips("网络异常，获取分类列表失败；" + res.responseText);
                }
            });
        },
        //根据数据展现团购搜索分类
        showSearchCategory: function (categoryList, $ddl) {
            var html = "<option>请选择</option>";
            var option = "";
            //循环组装数据
            $(categoryList).each(function (index, item) {
                //只获取一级分类
                if (item.Level == 1) {
                    html += "<option class=\"optiongroup\" value=\"" + item.ID + "\">" + item.Name + "</option>";
                    html += option;
                    option = "";
                    isDisabled = false;
                }
            });
            $ddl.html(html);
        },
        //商户选择下拉框
        shopSelect: function (mallID, $Id, val) {
            var data = {
                mallId: mallID,
            };
            var that = this;
            $.ajax({
                type: "POST",
                async: false,
                xhrFields: { withCredentials: true },
                data: data,
                url: mc_sysfunction_domainurl + "/api/mp/Sysfunction/GetShopListByMallID",
                success: function (res) {
                    //判断是否获取成功
                    if (res.success) {
                        var dataList = [];
                        $(res.data).each(function (index, item) {
                            dataList.push({
                                ID: item.ID,
                                Name: "[" + item.ID + "]" + item.ShopName
                            });
                        });
                        that.showSelect2(dataList, $Id);
                        $Id.val(val);
                    } else {
                        App.showTips("获取商户列表失败");
                    }
                },
                error: function (res) {
                    App.showTips("网络异常，获取商户列表失败；" + res.responseText);
                }
            });
        },
        //商品库下拉框
        channelSelect: function ($Id, val) {
            var that = this;
            $.ajax({
                type: "POST",
                async: false,
                xhrFields: { withCredentials: true },
                data: {},
                url: mc_sysfunction_domainurl + "/api/mp/Sysfunction/GetChannelListByMallID",
                success: function (res) {
                    //判断是否获取成功
                    if (res.success) {

                        that.showSelect2(res.data, $Id);
                        $Id.val(val);
                    } else {
                        App.showTips("获取商品库列表失败");
                    }
                },
                error: function (res) {
                    App.showTips("网络异常，获取商品库列表失败；" + res.responseText);
                }
            });
        },
        showSelect2: function (dataList, $id) {
            var html = "<option>全部</option>";
            var option = "";
            //循环组装数据
            $(dataList).each(function (index, item) {
                //只获取一级分类
                html += "<option class=\"optiongroup\" value=\"" + item.ID + "\">" + item.Name + "</option>";
                html += option;
                option = "";
            });
            $id.html(html);
            $id.select2({
                placeholder: "全部"//需要一个<option></option>才会起效
                //allowClear: true
            });
        },
        //选择详情，如活动详情等
        choose: function (id, title, pic, url, startTime, endTime, content) {
            title = decodeURIComponent(title);
            //content = decodeURIComponent(content);
            //content = content.replace(new RegExp(/(\+)/g), ' ');
            //content = decodeURI(content); //此处有英文百分号将会出错

            var html = "<option value=\"" + id + "\">" + title + "</option>";
            mc_sysfunction_modal.modal('hide');
            this.element_detail.html(html);

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },
        //选择详情，如活动详情等
        chooseEx: function (obj) {
            if (!obj) {
                return;
            }
            choose(obj.ID, obj.Title, obj.Pic, obj.Url, obj.StartTime, obj.EndTime, obj.Content);
        },

        //加载分类
        loadCategory: function (mallID, sysfunction) {
            var PostData = {};
            PostData.mallID = mallID;
            PostData.mSysfunction = sysfunction;
            var that = this;
            $.ajax({
                type: "POST",
                async: false,
                xhrFields: { withCredentials: true },
                data: JSON.stringify(PostData),
                contentType: "application/json;charset=UTF-8",
                url: mc_sysfunction_domainurl + "/api/mp/Sysfunction/GetSysfuncCategoryList",//"/a/hui/Promotion/GetPromotionCategoryList/",//
                success: function (res) {
                    //判断是否获取成功
                    if (res.m === 1) {
                        var html = "<option></option>";
                        //取得活动分类数据
                        CategoryList = res.d;
                        that.showCategory(CategoryList);
                    } else {
                        App.showTips("获取分类列表失败");
                    }
                },
                error: function (res) {
                    App.showTips("网络异常，获取分类列表失败；" + res.responseText);
                }
            });
        },

        //根据数据展现分类
        showCategory: function (categoryList) {
            var $ddl = this.element_category;
            var html = "<option></option>";
            //是否禁用一级分类
            var isDisabled = false;
            var option = "";
            //循环组装数据
            $(categoryList).each(function (index, item) {
                //先取得一级分类
                if (item.Level == 1) {

                    //循环遍历集合判断一级分类下是否存在二级分类
                    $(categoryList).each(function (index1, item1) {
                        if (item1.ParentID == item.ID) {
                            //isDisabled = true;
                            option += "<option class=\"optionchild\" value=\"" + item1.ID + "\" data-parentID=\"" + item.ID + "\" >" + item1.Name + "</option>";
                        }
                    });

                    //判断是否禁用一级分类
                    if (isDisabled) {
                        html += "<option class=\"optiongroup\" disabled value=\"" + item.ID + "\">" + item.Name + "</option>";
                    } else {
                        html += "<option class=\"optiongroup\" value=\"" + item.ID + "\">" + item.Name + "</option>";
                    }

                    html += option;
                    option = "";
                    isDisabled = false;
                }
            });
            $ddl.html(html);
            $ddl.select2({
                placeholder: "选择一个分类"//需要一个<option></option>才会起效
                //allowClear: true
            });
        },

        //获取选择结果
        getResult: function (index) {
            index = index || 0;

            var _msg0 = "未选择打开内容！";
            var _msg = "未选择系统功能！";

            //获取数据
            var result = {
                success: false,
                err: "",
                ID: this.sysfunctionResID || 0,
                MallID: _mallID,
                CmsType: this.element_cmstype.parent().find(":checked").val(),
                Url: null,
                OptionType: -1,
                OptionLevel1: this.element_first.val(),
                OptionLevel2: this.element_second.val(),
                TypeLevel1: this.element_first.find("option:selected").data("optiontype"),
                TypeLevel2: this.element_second.find("option:selected").data("optiontype"),
                CategoryID: null,
                SubCategoryID: null,
                RefID: null,
                RefName: null,
                JsEvent: null,
                ResDesc: "",//文本结果，如：活动>活动分类>某分类
            };
            if (!result.CmsType) {
                result.CmsType = null;
            }

            if (this.element_first.closest("div").is(":hidden")) {
                result.OptionLevel1 = null;
                result.TypeLevel1 = null;
            }
            if (this.element_second.closest("div").is(":hidden")) {
                result.OptionLevel2 = null;
                result.TypeLevel2 = null;
            }

            if (result.TypeLevel2 == 4) {//分类
                var $cate = this.element_category.find("option:selected");
                if (!$cate) {
                    result.err = "请选择系统功能的分类！";
                    return result;
                }

                if ($cate.hasClass("optiongroup")) {//一级分类
                    result.CategoryID = $cate.val();
                }
                else {//二级分类
                    result.CategoryID = $cate.data("parentid");
                    result.SubCategoryID = $cate.val();
                }
            }
            else if (result.TypeLevel2 == 6) {//详情Detail
                result.RefID = this.element_detail.find("option:selected").val();
                result.RefName = this.element_detail.find("option:selected").text();
            }

            //没选择CmsType
            if (!result.CmsType || ($.inArray(parseInt(result.CmsType), [1, 2, 3]) < 0)) {
                result.err = _msg;
                return result;
            }

            //选择了自定义链接
            if (result.CmsType == 2) {
                result.Url = this.element_funtionurl.val().replace(/\s/g, "");

                if (Tools.isURL(result.Url)) {
                    result.OptionType = 0;
                    result.ResDesc = result.Url;
                    result.success = true;
                }
                else {
                    result.err = "无效的URL！";
                }
                return result;
            }

            //选择了小程序
            if (result.CmsType == 3) {
                if (!this.element_miniprogram_appid.val()) {
                    result.err = "无效的小程序appid！";
                    return result;
                }

                var appid = this.element_miniprogram_appid.val();
                var path = this.element_miniprogram_path.val();
                var extradata = this.element_miniprogram_extradata.val();
                result.Miniprogram = {
                    AppID: appid,
                    Path: path,
                    ExtraData: extradata
                };
                result.ResDesc = "小程序跳转";
                result.success = true;
                return result;
            }


            //选择了系统功能的各个情况
            if (!result.OptionLevel1) {//未选一级
                result.err = _msg;
            }
            else {//选了一级
                if (result.TypeLevel1 == 2 || result.TypeLevel1 == 3) {//仅第一选项时，url或jsevent
                    result.OptionType = result.TypeLevel1;
                    result.ResDesc = this.element_first.find("option:selected").text();
                    result.success = true;
                }
                else {//二级
                    if (!result.OptionLevel2) {//未选二级
                        result.err = _msg;
                    }
                    else {//选了二级
                        if (result.TypeLevel2 == 2 || result.TypeLevel2 == 3) {//第二选项为url或jsevent时
                            result.OptionType = result.TypeLevel2;
                            if (result.TypeLevel2 == 3) {
                                result.JsEvent = this.element_second.find("option:selected").data("jsevent");
                            }
                            result.ResDesc = this.element_first.find("option:selected").text() + ">" + this.element_second.find("option:selected").text();
                            result.success = true;
                        }
                        else if (result.CategoryID) {//选了具体分类（选了二级时，一级也肯定有值的）
                            if (!result.SubCategoryID) {
                                result.OptionType = 4;//一级分类
                            }
                            else {
                                result.OptionType = 5;//二级分类
                            }
                            result.ResDesc = this.element_first.find("option:selected").text() + ">" + this.element_second.find("option:selected").text() + ">"
                                + this.element_category.find("option:selected").text();
                            result.success = true;
                        }
                        else if (result.RefID) {//选了具体详情
                            result.OptionType = 6;
                            result.ResDesc = this.element_first.find("option:selected").text() + ">" + this.element_second.find("option:selected").text() + ">"
                                + this.element_detail.find("option:selected").text();
                            result.success = true;
                        }
                        else {
                            result.err = _msg;
                        }
                    }
                }
            }

            return result;
        },

        //给组件赋值，一般在编辑时用于初始化赋值
        setValue: function (initData) {
            if (!initData || !initData.CmsType || initData.CmsType == 0) {
                this.resetState();
                return false;
            }
            this.sysfunctionResID = initData.ID;


            if (initData.CmsType == 1) {
                this.element_funtionurl.val("");
                $(this.element_cmstype[1]).trigger("click");
                this.element_first.val(initData.OptionLevel1);
                this.element_first.trigger("change");

                this.element_second.val(initData.OptionLevel2);
                this.element_second.trigger("change");

                var $ddl = this.element_category;//select2好像要基于id，试过基于class重新select2失效
                if (initData.OptionType == 4) {//一级分类
                    $ddl.data('select2').val([initData.CategoryID]);
                }
                else if (initData.OptionType == 5) {//二级分类
                    $ddl.data('select2').val([initData.SubCategoryID]);
                }
                else if (initData.OptionType == 6) {//详情
                    var html = "<option value=\"" + initData.RefID + "\">" + initData.RefName + "</option>";
                    $(".mc-sysfunction-detail").html(html);
                }
            }
            else if (initData.CmsType == 2) {
                this.element_funtionurl.val(initData.Url);
                $(this.element_cmstype[2]).trigger("click");
            }
            else if (initData.CmsType == 3) {
                this.element_miniprogram_appid.val(initData.Miniprogram.AppID);
                this.element_miniprogram_path.val(initData.Miniprogram.Path);
                this.element_miniprogram_extradata.val(initData.Miniprogram.ExtraData);
                $(this.element_cmstype[3]).trigger("click");
            }
            return true;
        },

        //重置组件为没有任何选择的状态
        resetState: function () {
            $(this.element_cmstype[0]).attr("checked", true);
            $(this.element_cmstype[1]).attr("checked", false);
            $(this.element_cmstype[2]).attr("checked", false);
            this.element_funtionurl.val("");
            this.element_miniprogram_appid.val("");
            this.element_miniprogram_path.val("");
            this.element_miniprogram_extradata.val("");
            //this.changeCmsType(this);
            var rowUrl = this.element.find(".row:eq(1)");
            var rowSysfunc = this.element.find(".row:eq(2)");
            var miniUrl = this.element.find(".row:eq(3)");
            rowSysfunc.hide();
            rowUrl.hide();
            miniUrl.hide();

            this.doCustomerChangeFunction();
        },

        doCustomerChangeFunction: function () {
            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        //获取结果
        getFinalURL: function (index) {
            var myRes = null;
            $.ajax({
                type: "Post",
                async: false,
                xhrFields: { withCredentials: true },
                //data:postData,
                url: mc_sysfunction_domainurl + "/api/mp/sysfunction/GetSysfunctionUrl?mallID=" + _mallID + "&resID=" + this.sysfunctionResID,
                success: function (res) {
                    if (res.success) {
                        //App.showTips('URL：' + res.data, 5000);
                        myRes = { success: true, err: '', data: res.data };
                    }
                    else {
                        //App.showTips(res.err);
                        myRes = { success: false, err: res.err };
                    }
                },
                error: function (res) {
                    myRes = { success: false, err: '加载数据失败!' };
                    //App.showTips('加载数据失败!');
                }
            });

            return myRes;
        },



    };

    //初始化
    //$.fn.commonSysfunction = function (sysfunctionDomain, mallID, isEdit, sysfunctionResIDList, changeFunction) {
    //option = {domain:"",mallID:10002,isEdit:false,resList:[],resIDList:[],change:function(){}}//有resList时优先采用，没有resList时采用resIDList
    $.fn.commonSysfunction = function (option) {
        mc_sysfunction_domainurl = option.domain;
        console.log("进入："+option.domain);
        _mallID = option.mallID || _mallID;
        _supportKeyup = option.supportKeyup;
        window.choose = choose;//选择详情
        window.chooseEx = chooseEx;//选择详情
        window.mc_sysfunction_searchData = mc_sysfunction_searchData;//按关键字查找详情

        option.isEdit = option.isEdit || false;

        if (option.isEdit == true) {
            if (option.resList && option.resList.length > 0) {//有resList时优先采用
                ;
            }
            else if (option.resIDList && option.resIDList.length > 0) {//没有resList时采用resIDList
                option.resList = getSysfunctionResList(option.resIDList);
            }
        }
        commonSysfunctionEx(this, option);
    };

    //初始化
    commonSysfunctionEx = function (e, option) {

        return e.each(function (index) {
            var $this = $(this);
            var data = $this.data('commonsysfunction');

            getSysfunctionTemplate(option.mallID, function () {
                
                if (!data) {
                    $this.append(template());
                    $this.find(".mc-sysfunction-hdoptionList").remove();
                    if (option.showNoOption) {
                        $('.radio-inline [name=mc-sysfunction-cmstype][value=0]').closest(".radio-inline").show();
                    }
                    if (option.showMiniOption) {//小程序
                        $('.radio-inline [name=mc-sysfunction-cmstype][value=3]').closest(".radio-inline").show();
                    }

                    var commonSysfunction = new CommonSysfunction($this[0], index);
                    $this.data('commonsysfunction', (data = commonSysfunction));

                    if (option.isEdit == true && option.resList) {
                        commonSysfunction.setValue(option.resList[index]);
                    }
                    commonSysfunction.onCustomerChange = option.onChange;
                }
            });
        });
    };

    //给所有系统功能组件设置值
    $.fn.setAllCommonSysfunction = function (sysfunctionResIDList) {
        var errIndexList = [];

        var resList = null;
        if (sysfunctionResIDList && sysfunctionResIDList.length > 0) {
            var resList = getSysfunctionResList(sysfunctionResIDList);
            if (resList) {
                this.each(function (index) {
                    var commonSysfunction = $(this).data("commonsysfunction");
                    var isOk = commonSysfunction.setValue(resList[index]);
                    if (!isOk) {
                        errIndexList.push(index);
                        console.error("系统功能设置失败，index=" + index);
                    }
                });
            }
        }

        return errIndexList;
    };

    //给单个系统功能组件设置值，如果sysfunctionRes有值则优先，否则使用sysfunctionResID
    $.fn.setCommonSysfunction = function (index, sysfunctionRes, sysfunctionResID) {
        index = index || 0;
        var $this = $(this[index]);
        var commonSysfunction = $this.data("commonsysfunction");

        if (commonSysfunction) {
            if (!sysfunctionRes && !sysfunctionResID) {//清空所有选择
                commonSysfunction.resetState();
                return true;
            }
            if (sysfunctionRes) {
                var isOk = commonSysfunction.setValue(sysfunctionRes);
                return isOk;
            }
            else if (sysfunctionResID) {
                var resList = getSysfunctionResList([sysfunctionResID]);
                if (resList && resList.length > 0) {
                    var isOk = commonSysfunction.setValue(resList[0]);
                    return isOk;
                }
            }
        }

        if (sysfunctionRes || sysfunctionResID > 0) {
            console.error("系统功能设置失败，index=" + index);
        }
        return false;
    };

    //清空所有选择
    $.fn.emptyCommonSysfunction = function (index) {
        return this.setCommonSysfunction(index);
    }

    //获取选择结果，当同一页面有多个系统功能组件时，传入参数index以确定第几个系统功能组件，从0开始，不传入则默认为0
    $.fn.getSysfunctionResult = function (index) {
        index = index || 0;

        var $this = $(this[index]);
        if (!$this) {
            return { success: false, err: "index参数有误" };
        }
        var commonSysfunction = $this.data("commonsysfunction");
        if (!commonSysfunction) {
            return { success: false, err: "index参数有误" };
        }

        return commonSysfunction.getResult();
    };


    //解释系统功能url，当同一页面有多个系统功能组件时，传入参数index以确定第几个系统功能组件，从0开始，不传入则默认为0
    $.fn.getSysfunctionFinalURL = function (index) {
        index = index || 0;

        var $this = $(this[index]);
        if (!$this) {
            return { success: false, err: "index参数有误" };
        }
        var commonSysfunction = $this.data("commonsysfunction");
        if (!commonSysfunction) {
            return { success: false, err: "index参数有误" };
        }

        return commonSysfunction.getFinalURL(index);
    }

    $.fn.getSysfunctionUrlByObj = function (sysRes, autoHeader) {
        var resUrl = "";
        if (!sysRes.success) {
            return resUrl;
        }

        $.ajax({
            type: "POST",
            async: false,
            xhrFields: { withCredentials: true },
            data: sysRes,
            url: mc_sysfunction_domainurl + "/api/mp/Sysfunction/GetSysfunctionUrlByObj",
            success: function (res) {
                if (res && res.success && res.data) {
                    resUrl = (autoHeader && res.data.Url.indexOf("http") != 0 ? "https:" : "") + res.data.Url;
                }
            },
            error: function (res) {
                console.warn('getSysResUrlByObj 操作失败，请稍后重试！');
            }
        });
        return resUrl;
    }

    $.fn.getSysfunctionByObj = function (sysRes) {
        var resObj = { Url: "", TarOption: "" };
        if (!sysRes.success) {
            return resObj;
        }

        $.ajax({
            type: "POST",
            async: false,
            xhrFields: { withCredentials: true },
            data: sysRes,
            url: mc_sysfunction_domainurl + "/api/mp/Sysfunction/GetSysfunctionUrlByObj",
            success: function (res) {
                if (res && res.success && res.data) {
                    resObj = res.data;
                }
            },
            error: function (res) {
                console.warn('getSysResUrlByObj 操作失败，请稍后重试！');
            }
        });
        return resObj;
    }

    //保存系统功能组件，返回系统功能组件ID列表，修改时返回原有ID
    $.fn.updateSysfunctionRes = function (index) {
        alert("保存系统功能组件");
        var $this = this;
        var resultList = [];
        var length = this.length;
        index = index || -1;
        if (index >= 0) {
            var $this = $(this[index]);
            if (!$this) {
                return { success: false, err: "index参数有误" };
            }
            var commonSysfunction = $this.data("commonsysfunction");
            if (!commonSysfunction) {
                return { success: false, err: "index参数有误" };
            }

            var result = commonSysfunction.getResult(index);
            if (result.success == true) {
                resultList.push(result);
            }
            else {
                return { success: false, err: result.err };
            }
        }
        else {//不传入index，默认保存所有
            index = 0;
            for (; index < length; index++) {
                var $this = $(this[index]);
                if (!$this) {
                    return { success: false, err: "index参数有误" };
                }
                var commonSysfunction = $this.data("commonsysfunction");
                if (!commonSysfunction) {
                    return { success: false, err: "index参数有误" };
                }

                var result = commonSysfunction.getResult(index);
                if (result.success == true) {
                    resultList.push(result);
                }
                else {
                    return { success: false, err: result.err };
                }
            }
        }

        if (resultList.length > 0) {//保存到库
            var resEnd = { success: false };
            $.ajax({
                type: "POST",
                xhrFields: { withCredentials: true },
                //crossDomain: true,
                async: false,
                data: { updateList: resultList },
                url: mc_sysfunction_domainurl + "/api/mp/sysfunction/UpdateSysfunctionRes",
                success: function (res) {
                    resEnd = { success: true, err: "", data: res.Data };
                },
                error: function (res) {
                    resEnd = { success: false, err: res.err };
                }
            });
            return resEnd;
        }
        else {
            return { success: false, err: "没有找到要保存的系统功能" };
        }
    }

    //搜索详情列表
    var mc_sysfunction_searchData = function (pageIndex, svalue,firstclick) {
        curCommonSysfunction.searchData(pageIndex, svalue, firstclick);
    }

    //选择详情，如活动详情等，可以传入单个的json数据
    var choose = function (id, title, pic, url, startTime, endTime, content) {
        var obj = id;
        if (obj && obj.ID) {
            chooseEx(obj);
        }
        else {
            curCommonSysfunction.choose(id, title, pic, url, startTime, endTime, content)
        }
    };

    var chooseEx = function (obj) {
        choose(obj.ID, obj.Title, obj.Pic, obj.Url, obj.StartTime, obj.EndTime, obj.Content);
    };

    var getSysfunctionTemplate = function (mallID, func) {
        if (mc_sysfunction_template != null) {
            if (typeof (func) == "function") {
                func();
            }
            return;
        }
        console.log('mc_sysfunction_domainurl', mc_sysfunction_domainurl);
        
        $.ajax({
            type: "POST",
            xhrFields: { withCredentials: true },
            async: false,
            data: JSON.stringify({ mallid: mallID }),
            contentType: 'application/json; charset=utf-8',
            //crossDomain: true,
            //data: postData,
            url: "/api/mp/sysfunction/commonsysfunction?mallid=" + mallID,
            success: function (res) {
                console.log('res', res);
                
                mc_sysfunction_template = res;
                _optionList = res.d;
                $(mc_sysfunction_template).find(".mc-sysfunction-hdoptionList").val("");//清空传值hidden

                if (typeof (func) == "function") {
                    func();
                }
            },
            error: function (res) {
                App.showTips('加载数据失败!');
            }
        });
    }

    //根据ID获取资源列表
    var getSysfunctionResList = function (sysfunctionResIDList) {
        if (!sysfunctionResIDList) {
            return null;
        }

        var list = null;
        $.ajax({
            type: "POST",
            xhrFields: { withCredentials: true },
            async: false,
            //crossDomain: true,
            data: JSON.stringify({ resIDList: sysfunctionResIDList }),
            contentType: 'application/json; charset=utf-8',
            url: mc_sysfunction_domainurl + "/api/mp/sysfunction/GetSysfunctionResList",
            success: function (res) {
                list = res.d;
            },
            error: function (res) {
            }
        });
        return list;
    };
    /* ---------------企业微信客服组件 start------------- */

    var selctQwKf = function (mallId, shoId, kfId) {
        if (!kfId) { kfId = 0; }
        initQyKfWxUtil(mallId, shoId, kfId, function (id, name) {
            choose(id, decodeURIComponent(name));
        })
    }

    var qyKfUtil = {
        qyIframe: null,
        init: function (options) {
            $("#" + options.iframeId).modal("show");
            var iframe = $("#" + options.iframeId).find("iframe")[0];
            if (!$(iframe).attr("src")) {
                $(iframe).attr("src", options.iframeUrl);
                $("#" + options.confirmBtnId).click(function () {
                    qyKfUtil.postMsg(qyKfUtil.qyIframe, "4-confirm");
                });
                qyKfUtil.getMsg("4-close", function (e) {
                    options.confirm(e);
                    $("#" + options.iframeId).modal("hide");
                });
            }
            else {
                qyKfUtil.qyIframe = iframe.contentWindow;
                qyKfUtil.postMsg(qyKfUtil.qyIframe, "4-open", options.data);
            }

            $(iframe)
                .off("load")
                .on("load", function () {
                    qyKfUtil.qyIframe = iframe.contentWindow;
                    qyKfUtil.postMsg(qyKfUtil.qyIframe, "4-open", options.data);
                });
        },
        postMsg: function (iframe, name, data) {
            iframe.postMessage(
                {
                    type: "mp-wecom-" + name + "-message",
                    data: data ? data : {},
                },
                "*"
            );
        },
        getMsg: function (name, cb) {
            window.addEventListener("message", function (event) {
                var type = event.data.type;
                var data = event.data.data;
                if (type == "mp-wecom-" + name + "-message") {
                    cb && cb(data);
                }
            });
        },
    };

    //组件初始化
    //mallid 项目ID
    //defaultConfigId 默认选中值
    //fuc 回调方法
    initQyKfWxUtil = function (mallId, shopId, selectId, fuc) {
        // 初始化
        qyKfUtil.init({
            iframeId: 'qyKfID',
            iframeUrl: mc_sysfunction_domainurl + '/a/commpage/wecom/selectservice?mallID=' + mallId,  // 测试环境，企微码弹窗内嵌url（动态传入）
            //iframeUrl:  'https://mp-t.mallcoo.cn/a/commpage/wecom/selectservice?mallID=' + mallId,  // 测试环境，企微码弹窗内嵌url（动态传入）
            confirmBtnId: 'btnConfirm',
            data: {
                id: selectId
            },
            confirm: function (e) {
                fuc(e.id, decodeURIComponent(e.name));
            }
        });
    };

/* ---------------企业微信客服组件 end------------- */

    var getCookie=function(cookieName){
        var cookieValue = "";
        if (document.cookie && document.cookie != '') {
            var cookies = document.cookie.split(';');
            for (var i = 0; i < cookies.length; i++) {
                var cookie = cookies[i];
                if (cookie.substring(0, cookieName.length + 2).trim() == cookieName.trim() + "=") {
                    cookieValue = cookie.substring(cookieName.length + 2, cookie.length);
                    break;
                }
            }
        }
        return cookieValue;
    }

    return {
    };
})();

/**
 * 功能列表视图渲染
 * 从 FunListView.cshtml 转换而来
 */

/**
 * 格式化日期时间
 * @param {Date} dateTime - 日期时间对象
 * @returns {String} - 返回格式化后的字符串 yyyy-MM-dd HH:mm:ss
 */
function formatFunDateTime(dateTime) {
    if (!dateTime) return '';
    var year = dateTime.getFullYear();
    var month = ('0' + (dateTime.getMonth() + 1)).slice(-2);
    var day = ('0' + dateTime.getDate()).slice(-2);
    var hour = ('0' + dateTime.getHours()).slice(-2);
    var minute = ('0' + dateTime.getMinutes()).slice(-2);
    var second = ('0' + dateTime.getSeconds()).slice(-2);
    return year + '-' + month + '-' + day + ' ' + hour + ':' + minute + ':' + second;
}

/**
 * 渲染功能列表视图
 * @param {Array} list - 功能列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderFunListView(list) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>类型</th>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>名称</th>\n';
    html += '                <th>是否次日清零</th>\n';
    html += '                <th>有效期</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (list && list.length > 0) {
        for (var i = 0; i < list.length; i++) {
            var t = list[i];
            var title = encodeURIComponent(t.Name);
            
            var isDailyClearedText = t.IsDailyCleared ? '是' : '否';
            var periodText = formatFunDateTime(new Date(t.StartTime)) + ' - ' + formatFunDateTime(new Date(t.EndTime));
            
            html += '                <tr>\n';
            html += '                    <td>' + (t.TypeStr || '') + '</td>\n';
            html += '                    <td>' + t.ID + '</td>\n';
            html += '                    <td>' + (t.Name || '') + '</td>\n';
            html += '                    <td>' + isDailyClearedText + '</td>\n';
            html += '                    <td>' + periodText + '</td>\n';
            html += '                    <td>\n';
            html += '                        <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + t.ID + ', \'' + title + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
            html += '                    </td>\n';
            html += '                </tr>\n';
        }
    } else {
        html += '                <tr>\n';
        html += '                    <td colspan="6" style="text-align: center;">暂无数据</td>\n';
        html += '                </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}

/**
 * 礼品列表视图渲染
 * 从 GiftListView.cshtml 转换而来
 */

/**
 * 渲染礼品列表视图
 * @param {Array} commonList - 礼品列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderGiftListView(commonList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>礼品名称</th>\n';
    html += '                <th>归属分类</th>\n';
    html += '                <th>剩余库存数</th>\n';
    html += '                <th>库存来源</th>\n';
    html += '                <th>支付方式</th>\n';
    html += '                <th>所需积分</th>\n';
    html += '                <th>需支付金额</th>\n';
    html += '                <th>物流方式</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (commonList && commonList.length > 0) {
        for (var i = 0; i < commonList.length; i++) {
            var item = commonList[i];
            var title = encodeURIComponent(item.Name);
            
            html += '            <tr>\n';
            html += '                <td>' + item.ID + '</td>\n';
            html += '                <td>' + item.Name + '</td>\n';
            html += '                <td>' + (item.GiftCategoryName || '') + '</td>\n';
            html += '                <td>' + (item.StockCount || 0) + '</td>\n';
            html += '                <td>' + (item.GiftTypeName || '') + '</td>\n';
            html += '                <td>' + (item.PayTypeName || '') + '</td>\n';
            html += '                <td>' + (item.Bonus || 0) + '</td>\n';
            html += '                <td>' + (item.PayMoney || 0) + '</td>\n';
            html += '                <td>' + (item.ExpressTypeName || '') + '</td>\n';
            html += '                <td>\n';
            html += '                    <span class="label label-sm label-success">' + (item.StatusName || '') + '</span>\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + item.ID + ', \'' + title + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
            html += '                </td>\n';
            html += '            </tr>\n';
        }
    } else {
        html += '            <tr>\n';
        html += '                <td colspan="12" style="text-align: center;">暂无数据</td>\n';
        html += '            </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}

/**
 * 抽奖列表视图渲染
 * 从 LotteryListView.cshtml 转换而来
 */

/**
 * 获取状态对应的CSS类名
 * @param {Number} status - 状态值
 * @returns {String} - 返回CSS类名
 */
function getLotteryStatusExtCss(status) {
    switch (status) {
        case 0: // 未开始
            return 'label-default';
        case 1: // 进行中
            return 'label-success';
        case 2: // 已结束
            return 'label-warning';
        default:
            return 'label-default';
    }
}

/**
 * 格式化日期时间
 * @param {Date} dateTime - 日期时间对象
 * @returns {String} - 返回格式化后的字符串 yyyy-MM-dd HH:mm
 */
function formatLotteryDateTime(dateTime) {
    if (!dateTime) return '';
    var year = dateTime.getFullYear();
    var month = ('0' + (dateTime.getMonth() + 1)).slice(-2);
    var day = ('0' + dateTime.getDate()).slice(-2);
    var hour = ('0' + dateTime.getHours()).slice(-2);
    var minute = ('0' + dateTime.getMinutes()).slice(-2);
    return year + '-' + month + '-' + day + ' ' + hour + ':' + minute;
}

/**
 * 渲染抽奖列表视图
 * @param {Array} list - 抽奖列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderLotteryListView(list) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>抽奖名称</th>\n';
    html += '                <th>抽奖类型</th>\n';
    html += '                <th>开始时间</th>\n';
    html += '                <th>结束时间</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (list && list.length > 0) {
       for (var i = 0; i < list.length; i++) {
           var t = list[i];
           var title = encodeURIComponent(t.Name);
           
           html += '                <tr>\n';
           html += '                    <td>' + t.ID + '</td>\n';
           html += '                    <td>' + t.Name + '</td>\n';
           html += '                    <td>' + (t.TypeStr || '') + '</td>\n';
           html += '                    <td>' + formatLotteryDateTime(new Date(t.DisplayTimeBegin)) + '</td>\n';
           html += '                    <td>' + formatLotteryDateTime(new Date(t.DisplayTimeEnd)) + '</td>\n';
           html += '                    <td>\n';
           html += '                        <span class="label label-sm ' + getLotteryStatusExtCss(t.Status) + '">' + (t.StatusStr || '') + '</span>\n';
           html += '                    </td>\n';
           html += '                    <td>\n';
           html += '                        <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + t.ID + ', "' + title + '","","","","","","","","","");"><i class="icon-edit"></i>选择</a>\n';
            html += '                    </td>\n';
            html += '                </tr>\n';
        }
    } else {
        html += '                <tr>\n';
        html += '                    <td colspan="7" style="text-align: center;">暂无数据</td>\n';
        html += '                </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}

/**
 * 促销活动列表视图渲染
 * 从 PromotionListView.cshtml 转换而来
 */

/**
 * 渲染促销活动列表视图
 * @param {Array} promotionList - 促销活动列表
 * @param {String} sf - 当前排序字段
 * @param {String} sd - 当前排序方向
 * @param {Number} usedForType - 使用类型: 1=活动, 2=优惠
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderPromotionListView(promotionList, sf, sd, usedForType) {
    var typeString = usedForType === 1 ? "活动" : "优惠";
    
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th class="' + (sf === "_id" ? "sorting_" + sd : "sorting") + '" onclick="List.toggleSort(this,\'_id\')"><span>编号&nbsp;&nbsp;<i class="sorticon"></i></span></th>\n';
    html += '                <th class="' + (sf === "Name" ? "sorting_" + sd : "sorting") + '" onclick="List.toggleSort(this, \'Name\')"><span>' + typeString + '名称<i class="sorticon"></i></span></th>\n';
    html += '                <th class="' + (sf === "StartTime" ? "sorting_" + sd : "sorting") + '" onclick="List.toggleSort(this, \'StartTime\')"><span>' + typeString + '时间<i class="sorticon"></i></span></th>\n';
    html += '                <th class="' + (sf === "PublishStartTime" ? "sorting_" + sd : "sorting") + '" onclick="List.toggleSort(this, \'PublishStartTime\')"><span>展示时间<i class="sorticon"></i></span></th>\n';
    
    if (usedForType === 1) {
        html += '                <th>需报名</th>\n';
    }
    
    html += '                <th>最后修改</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (promotionList && promotionList.length > 0) {
        for (var i = 0; i < promotionList.length; i++) {
            var promotion = promotionList[i];
            var title = encodeURIComponent(promotion.Name);
            var startTime = formatPromotionDate(promotion.PublishStartTime);
            var endTime = formatPromotionDate(promotion.PublishEndTime);
            
            html += '            <tr>\n';
            html += '                <td>' + promotion.ID + '</td>\n';
            html += '                <td>' + promotion.Name + '</td>\n';
            html += '                <td>\n';
            html += '                    ' + formatPromotionDateSimple(promotion.StartTime) + '<br />\n';
            html += '                    ' + formatPromotionDateSimple(promotion.EndTime) + '\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    ' + formatPromotionDateSimple(promotion.PublishStartTime) + '<br />' + formatPromotionDateSimple(promotion.PublishEndTime) + '\n';
            html += '                </td>\n';
            
            if (usedForType === 1) {
                html += '                <td>\n';
                html += '                    ' + (promotion.IsNeedSign ? "是" : "否") + '\n';
                html += '                </td>\n';
            }
            
            html += '                <td>' + formatPromotionDateSimple(promotion.UpdateTime) + ' ，' + promotion.Updator + '</td>\n';
            html += '                <td>\n';
            html += '                    <span class="label label-sm ' + getPromotionStatusCss(promotion.Status) + '">' + getPromotionStatusName(promotion.Status) + '</span>\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <a href="javascript:void(0);" class="btn default btn-xs " onclick=\'choose(' + promotion.ID + ', "' + title + '", "' + (promotion.Photo || "") + '","","' + startTime + '","' + endTime + '","' + encodeURIComponent(promotion.Pact || "") + '","' + (promotion.CategoryId || "") + '","","' + (promotion.SubCategoryId || "") + '","");\'><i class="icon-edit"></i>选择</a>\n';
            html += '                </td>\n';
            html += '            </tr>\n';
        }
    } else {
        html += '            <tr>\n';
        html += '                <td colspan="12" style="text-align: center;">暂无数据</td>\n';
        html += '            </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}

/**
 * 格式化日期（完整格式）
 */
function formatPromotionDate(date) {
    var d = new Date(date);
    return d.getFullYear() + '-' +
           String(d.getMonth() + 1).padStart(2, '0') + '-' +
           String(d.getDate()).padStart(2, '0') + ' ' +
           String(d.getHours()).padStart(2, '0') + ':' +
           String(d.getMinutes()).padStart(2, '0') + ':' +
           String(d.getSeconds()).padStart(2, '0');
}

/**
 * 格式化日期（简单格式）
 */
function formatPromotionDateSimple(date) {
    var d = new Date(date);
    return d.getFullYear() + '-' +
           String(d.getMonth() + 1).padStart(2, '0') + '-' +
           String(d.getDate()).padStart(2, '0') + ' ' +
           String(d.getHours()).padStart(2, '0') + ':' +
           String(d.getMinutes()).padStart(2, '0');
}

/**
 * 获取状态CSS类名
 */
function getPromotionStatusCss(status) {
    var cssMap = {
        1: 'label-success',
        0: 'label-warning',
        '-1': 'label-danger'
    };
    return cssMap[status] || 'label-default';
}

/**
 * 获取状态名称
 */
function getPromotionStatusName(status) {
    var nameMap = {
        1: '正常',
        0: '冻结',
        '-1': '删除'
    };
    return nameMap[status] || '未知';
}

/**
 * 商户列表视图渲染
 * 从 ShopListView.cshtml 转换而来
 */

/**
 * 渲染商户列表视图
 * @param {Array} shopList - 商户列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderShopListView(shopList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>商户名称</th>\n';
    html += '                <th>业态</th>\n';
    html += '                <th>楼层/铺位号</th>\n';
    html += '                <th>Logo</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (shopList && shopList.length > 0) {
        for (var i = 0; i < shopList.length; i++) {
            var shop = shopList[i];
            var title = encodeURIComponent(shop.Name);
            
            html += '            <tr>\n';
            html += '                <td>' + shop.ID + '</td>\n';
            html += '                <td>' + shop.Name + '</td>\n';
            html += '                <td>' + (shop.CommercialTypeName || '') + '</td>\n';
            html += '                <td>\n';
            
            // 处理楼层铺位信息
            if (shop.ShopFloorList && shop.ShopFloorList.length > 0) {
                for (var j = 0; j < shop.ShopFloorList.length; j++) {
                    var sf = shop.ShopFloorList[j];
                    if (!sf.FloorName && !sf.DoorNo) {
                        continue;
                    } else if (!sf.FloorName) {
                        html += '                    ' + sf.DoorNo + '<br />\n';
                    } else if (!sf.DoorNo) {
                        html += '                    ' + sf.FloorName + '<br />\n';
                    } else {
                        html += '                    ' + sf.FloorName + '<span>/</span> ' + sf.DoorNo + '<br />\n';
                    }
                }
            }
            
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <img src="' + getShopLogoUrl(shop.Logo, 50, 50) + '" style="width:50px;height:50px;" />\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <span class="label label-sm ' + getStatusCss(shop.Status) + '">' + getStatusName(shop.Status) + '</span>\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + shop.ID + ', \'' + title + '\',\'' + (shop.Photo || '') + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
            html += '                </td>\n';
            html += '            </tr>\n';
        }
    } else {
        html += '            <tr>\n';
        html += '                <td colspan="12" style="text-align: center;">暂无数据</td>\n';
        html += '            </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}

/**
 * 获取商户Logo图片URL
 */
function getShopLogoUrl(url, width, height) {
    // 简化处理，实际使用时可根据需要添加尺寸处理逻辑
    if (!url) return '';
    // 如果已经包含尺寸参数，则直接返回
    if (url.indexOf('?') > -1) {
        return url;
    }
    return url + '?width=' + width + '&height=' + height;
}

/**
 * 获取状态CSS类名
 */
function getStatusCss(status) {
    var cssMap = {
        1: 'label-success',
        0: 'label-warning',
        '-1': 'label-danger'
    };
    return cssMap[status] || 'label-default';
}

/**
 * 获取状态名称
 */
function getStatusName(status) {
    var nameMap = {
        1: '正常',
        0: '冻结',
        '-1': '删除'
    };
    return nameMap[status] || '未知';
}

/**
 * 商户电影列表视图渲染
 * 从 ShopMovieListView.cshtml 转换而来
 */

/**
 * 渲染商户电影列表视图
 * @param {Array} shopList - 商户列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderShopMovieListView(shopList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>商户名称</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (shopList && shopList.length > 0) {
        for (var i = 0; i < shopList.length; i++) {
            var shop = shopList[i];
            var title = encodeURIComponent(shop.Name);
            
            html += '            <tr>\n';
            html += '                <td>' + shop.ID + '</td>\n';
            html += '                <td>' + shop.Name + '</td>\n';
            html += '                <td>\n';
            html += '                    <span class="label label-sm ' + getStatusCss(shop.Status) + '">' + getStatusName(shop.Status) + '</span>\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + shop.ID + ', \'' + title + '\',\'' + (shop.Photo || '') + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
            html += '                </td>\n';
            html += '            </tr>\n';
        }
    } else {
        html += '            <tr>\n';
        html += '                <td colspan="12" style="text-align: center;">暂无数据</td>\n';
        html += '            </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}

/**
 * 购物商品列表视图渲染
 * 从 ShoppingProductListView.cshtml 转换而来
 */

/**
 * 渲染购物商品列表视图
 * @param {Array} productList - 商品列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderShoppingProductListView(productList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th style="width:10%;text-align:center;">商品编号</th>\n';
    html += '                <th style="width:20%;text-align:center;">商品名称</th>\n';
    html += '                <th style="width:10%;text-align:center;">商户名称</th>\n';
    html += '                <th style="width:10%;text-align:center;">商品库</th>\n';
    html += '                <th style="width:15%;text-align:center;">售价</th>\n';
    html += '                <th style="width:15%;text-align:center;">规格</th>\n';
    html += '                <th style="width:10%;text-align:center;">库存</th>\n';
    html += '                <th style="width:10%;text-align:center;">状态</th>\n';
    html += '                <th style="width:10%;text-align:center;">操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '        <tbody>\n';
    
    if (productList && productList.length > 0) {
        for (var i = 0; i < productList.length; i++) {
            var item = productList[i];
            var title = encodeURIComponent(item.ProductName);
            
            // 截断商品名称
            var displayName = item.ProductName;
            if (item.ProductName.length > 10) {
                displayName = item.ProductName.substring(0, 10) + '...';
            }
            
            html += '            <tr>\n';
            html += '                <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                    ' + (item.ProductCode || '') + '\n';
            html += '                </td>\n';
            html += '                <td style="vertical-align:middle;text-align:center;" title="' + item.ProductName + '">\n';
            html += '                    ' + displayName + '\n';
            html += '                </td>\n';
            html += '                <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                    ' + (item.ShopName || '') + '\n';
            html += '                </td>\n';
            html += '                <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                    ' + (item.ChannelName || '') + '\n';
            html += '                </td>\n';
            html += '                <td colspan="3"  style="vertical-align:middle;text-align:center;">\n';
            html += '                    <table style="width: 100%;">\n';
            
            if (item.ProductSkus && item.ProductSkus.length > 0) {
                for (var j = 0; j < item.ProductSkus.length; j++) {
                    var it = item.ProductSkus[j];
                    var priceText = it.Price + '元';
                    if (it.Points > 0) {
                        priceText += '+' + it.Points + '积分';
                    }
                    
                    html += '                                <tr>\n';
                    html += '                                    <td style="width:36.67%;border-top: 0px;text-align:center;">\n';
                    html += '                                        ' + priceText + '\n';
                    html += '                                    </td>\n';
                    html += '                                    <td style="width:30%;border-top: 0px;text-align:center;">\n';
                    html += '                                        ' + (it.PropertyValueNames || '') + '\n';
                    html += '                                    </td>\n';
                    html += '                                    <td style="width:33.33%;border-top: 0px;text-align:center;">\n';
                    html += '                                        ' + (it.StoreCount || 0) + '\n';
                    html += '                                    </td>\n';
                    html += '                                </tr>\n';
                }
            }
            
            html += '                            </table>\n';
            html += '                        </td>\n';
            html += '                        <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                            ' + (item.StatusName || '') + '\n';
            html += '                        </td>\n';
            html += '                        <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                            <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + item.ProductId + ', "' + title + '","","","","","","","","","");"><i class="icon-edit"></i>选择</a>\n';
            html += '                        </td>\n';
            html += '\n';
            html += '                    </tr>\n';
            html += '\n';
            html += '\n';
        }
    } else {
        html += '            <tr>\n';
        html += '                <td colspan="9" style="text-align: center;">暂无数据</td>\n';
        html += '            </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}

/**
 * 团购列表视图渲染
 * 从 TuanListView.cshtml 转换而来
 */

/**
 * 团购类型描述映射
 */
var tuanTypeMap = {
    1: '团购',
    2: '拼团',
    3: '秒杀'
};

/**
 * 渲染团购列表视图
 * @param {Array} tuanList - 团购列表
 * @param {Array} categoryList - 分类列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderTuanListView(tuanList, categoryList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>团购名称</th>\n';
    html += '                <th>团购分类</th>\n';
    html += '                <th>团购类型</th>\n';
    html += '                <th>团购价</th>\n';
    html += '                <th>当前库存</th>\n';
    html += '                <th>团购时间</th>\n';
    html += '                <th>最后修改</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>上下架</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (tuanList && tuanList.length > 0) {
       for (var i = 0; i < tuanList.length; i++) {
           var tuan = tuanList[i];
           var title = encodeURIComponent(tuan.Name);
           
           // 获取分类名称
           var categoryName = '';
           if (categoryList) {
               for (var j = 0; j < categoryList.length; j++) {
                   if (categoryList[j].ID === tuan.CategoryId) {
                       categoryName = categoryList[j].Name;
                       break;
                   }
               }
           }
           
           // 获取团购类型描述
           var tuanTypeDesc = tuanTypeMap[tuan.Type] || '';
           
           // 获取上下架状态
           var shelfStatusText = tuan.ShelfStatus === 1 ? '已上架' : '已下架';
           
           html += '            <tr>\n';
           html += '                <td>' + tuan.ID + '</td>\n';
           html += '                <td>' + tuan.Name + '</td>\n';
           html += '                <td>' + categoryName + '</td>\n';
           html += '                <td>' + tuanTypeDesc + '</td>\n';
           html += '                <td>' + tuan.Price + '</td>\n';
           html += '                <td>' + tuan.Stock + '</td>\n';
           html += '                <td>\n';
           html += '                    ' + formatDateSimple(tuan.ShowBeginTime) + '<br />\n';
           html += '                    ' + formatDateSimple(tuan.ShowEndTime) + '\n';
           html += '                </td>\n';
           html += '                <td>' + formatDateSimple(tuan.UpdateTime) + ' ，' + tuan.Updator + '</td>\n';
           html += '                <td>\n';
           html += '                    <span class="label label-sm ' + getStatusCss(tuan.Status) + '">' + getStatusName(tuan.Status) + '</span>\n';
           html += '                </td>\n';
           html += '                <td>' + shelfStatusText + '</td>\n';
           html += '                <td>\n';
           html += '                    <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + tuan.ID + ', \'' + title + '\',\'' + (tuan.BigImage || '') + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
            html += '                </td>\n';
            html += '            </tr>\n';
        }
    } else {
        html += '            <tr>\n';
        html += '                <td colspan="12" style="text-align: center;">暂无数据</td>\n';
        html += '            </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}

/**
 * 格式化日期（简单格式）
 */
function formatDateSimple(date) {
    var d = new Date(date);
    return d.getFullYear() + '-' +
           String(d.getMonth() + 1).padStart(2, '0') + '-' +
           String(d.getDate()).padStart(2, '0') + ' ' +
           String(d.getHours()).padStart(2, '0') + ':' +
           String(d.getMinutes()).padStart(2, '0');
}

/**
 * 微信客服列表视图渲染
 * 从 WechatCustomerList.cshtml 转换而来
 */

/**
 * 场景字典 - 场景名称映射
 */
var sceneDict = {
    0: "全部",
    1: "项目小程序客服",
    2: "电商客服"
};

/**
 * 客服类型字典
 */
var kfTypeDict = {
    0: "全部",
    1: "项目客服",
    2: "商户客服"
};

/**
 * 客服属性字典
 */
var kfAttributeDict = {
    0: "全部",
    1: "猫酷企微客服",
    2: "项目企微客服",
    3: "第三方企微客服"
};

/**
 * 获取场景名称
 * @param {Array} scenes - 场景数组
 * @returns {String} - 返回场景名称拼接字符串
 */
function getWechatSceneName(scenes) {
    if (!scenes || !scenes.length) return '';
    
    var sceneName = '';
    for (var i = 0; i < scenes.length; i++) {
        var sceneValue = scenes[i];
        if (sceneDict[sceneValue]) {
            sceneName += ',' + sceneDict[sceneValue];
        }
    }
    
    if (sceneName.startsWith(',')) {
        sceneName = sceneName.substring(1);
    }
    
    return sceneName;
}

/**
 * 渲染微信客服列表视图
 * @param {Array} wechatList - 微信客服列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderWechatCustomerListView(wechatList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>客服ID</th>\n';
    html += '                <th>客服名称</th>\n';
    html += '                <th>应用场景</th>\n';
    html += '                <th>客服属性</th>\n';
    html += '                <th>客服类型</th>\n';
    html += '                <th>所属商户</th>\n';
    html += '                <th>备注</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (wechatList && wechatList.length > 0) {
       for (var i = 0; i < wechatList.length; i++) {
           var wechatEn = wechatList[i];
           var title = encodeURIComponent(wechatEn.Name);
           var sceneName = getWechatSceneName(wechatEn.Scene);
           var kfAttributeName = kfAttributeDict[wechatEn.KfAttribute] || '';
           var kfTypeName = kfTypeDict[wechatEn.KfType] || '';
           
           html += '                <tr>\n';
           html += '                    <td>' + wechatEn.ID + '</td>\n';
           html += '                    <td>' + (wechatEn.Name || '') + '</td>\n';
           html += '                    <td>' + sceneName + '</td>\n';
           html += '                    <td>' + kfAttributeName + '</td>\n';
           html += '                    <td>' + kfTypeName + '</td>\n';
           html += '                    <td>' + (wechatEn.ShopName || '') + '</td>\n';
           html += '                    <td>' + (wechatEn.Remark || '') + '</td>\n';
           html += '                    <td>\n';
           html += '                        <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + wechatEn.ID + ', \'' + title + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
            html += '                    </td>\n';
            html += '                </tr>\n';
        }
    } else {
        html += '                <tr>\n';
        html += '                    <td colspan="8" style="text-align: center;">暂无数据</td>\n';
        html += '                </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}
