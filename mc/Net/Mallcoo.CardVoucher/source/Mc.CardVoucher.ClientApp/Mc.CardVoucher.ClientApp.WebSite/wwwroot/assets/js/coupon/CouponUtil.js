;

var CUtil = {
    //券ID名称
    couponIDName: "couponID",
    //待删除的券ID
    DeleteCouponID: 0,
    //获取券类型简称
    GetCouponTypeName: function (couponType) {
        switch (couponType) {
            case 1:
                return "代";
            case 2:
                return "折";
            case 3:
                return "兑";
            case 4:
                return "惠";
            case 5:
                return "停";
            case 6:
                return "团";
            case 7:
                return "入";
        }
    },
    //获取券要展示的 logo url
    getLogo: function (coupon) {
        if (!coupon) { return ""; }
        //要显示的logo
        var showLogo = "";

        if (coupon.Verification == 2) { //商场核销券显示商场logo
            showLogo = coupon.MallLogo;
        }
        else if (coupon.Verification == 3) {  //商户核销券
            if (coupon.JoinShopList) {
                if (coupon.JoinShopList.length == 1) {
                    showLogo = coupon.JoinShopList[0].Logo;
                }
                else {
                    showLogo = coupon.MallLogo;
                }
            }
        }

        if (showLogo == "") {
            showLogo = "~/assets/images/coupon_default_logo_icon.png";
        }
        else {
            showLogo = util.formatImgUrl(showLogo, 80, 80, 0, 100, "jpg");
        }
        return showLogo;
    },
    //获取券对应的 金额/折扣/时长 等数字
    getNumForType: function (coupon) {
        if (!coupon) { return ""; }

        var num = 0;
        switch (coupon.Type) {
            case 1:
                num = coupon.ReduceMoney;
                break;
            case 2:
                num = coupon.DiscountAmount;
                break;
            case 5:
                num = coupon.InsteadMoney > 0 ? coupon.InsteadMoney : coupon.InsteadTime;
                break;
        }
        if (num == 0) { return ""; }
        return num;
    },
    //获取券对应的 金额/折扣/时长 等描述
    getNumDescForType: function (coupon) {
        if (!coupon) { return ""; }

        var numDesc = "";
        switch (coupon.Type) {
            case 1:
                numDesc = "元";
                break;
            case 2:
                numDesc = "折";
                break;
            case 5:
                numDesc = coupon.InsteadMoney > 0 ? "元" : "分钟";
                break;
        }
        return numDesc;
    },
    //跳转页面
    Jump: function (id) {
        app.gotoPage($SiteDomain + $mid + "/MyCoupon/Details?couponID=" + id);
    },
    //加载滑动删除事件
    SlideDeleteEvent: function () {
        function slide(ele) {
            this.lastPosX = 0;
            this.isOpen = false;
            this.ele = ele;
            // 滑动开关
            this.status2 = true;
            this.init();
        }
        slide.prototype = {
            init: function (ele) {
                var _this = this;
                this.multitouch();

                // 触屏元素恢复列表
                $(this.ele).on('touchstart', function (ev) {
                    if (_this.isOpen) {
                        var ele = $(ev.target);
                        _this.status2 = false;
                        if (ele.is('.delebtn') == false) {
                            _this.reset();
                        }
                    }
                })
                // 松开之后才能起到左侧滑动
                $(this.ele).on('touchend', function () {
                    _this.status2 = true;
                })
            },
            multitouch: function () {
                var _this = this;
                this.ele.each(function () {
                    var li = this;
                    var item = $(li).find('.event_bar')[0];
                    var mc = new Hammer.Manager(li);
                    mc.add(new Hammer.Pan({ direction: Hammer.DIRECTION_HORIZONTAL, threshold: 10 }));
                    mc.add(new Hammer.Tap());
                    mc.on("pan panend", function (ev) {
                        if (!_this.status2) { return }
                        var ele = ev.target;
                        var posX = _this.lastPosX + ev.deltaX;
                        // 禁止左侧滑动
                        if (posX > 0) { posX = 0 }
                        // 滑动范围
                        if (posX <= -50) { posX = -50 }

                        item.style.webkitTransitionDuration = '0s';
                        item.style.webkitTransform = 'translate(' + posX + 'px,0)';
                        _this.currentLi = item;
                        if (ev.type == 'panend') {
                            if (posX > -20) {
                                _this.reset();
                            } else {
                                item.style.webkitTransitionDuration = '.5s';
                                item.style.webkitTransform = 'translate(-50px,0)';
                                _this.lastPosX = posX;
                                _this.isOpen = true;
                            }
                        }
                    });
                    $(li).on("click", function (ev) {
                        var ele = $(ev.target);
                        // 打开状态
                        if (_this.isOpen) {
                            // 点击的是删除
                            if (ele.is('.delebtn')) {
                                if ($(item).attr(CUtil.couponIDName) == CUtil.DeleteCouponID) {
                                    return;
                                }
                                CUtil.DeleteCouponID = $(li).attr(CUtil.couponIDName);
                                lib.mcDialog('你确定要删除券吗？', '确定', function () {
                                    //执行删除
                                    _this.del();
                                    CUtil.DeleteCoupon($(item));
                                }, '取消', function () {
                                    CUtil.DeleteCouponID = 0;
                                    item.style.webkitTransform = 'translate(0,0)';
                                });

                            }
                        } else {
                            // 跳转
                            CUtil.Jump($(item).attr('couponID'));
                        }
                    })
                })
            },
            reset: function () {
                var _this = this;
                this.lastPosX = 0;
                //tap事件之后触发
                setTimeout(function () {
                    _this.isOpen = false;
                }, 300)
                this.currentLi.style.webkitTransform = 'translate(0px,0)';
                this.currentLi.style.webkitTransitionDuration = '.5s';
            },
            del: function () {
                $(this.currentLi).parent().remove();
                this.isOpen = false;
                this.lastPosX = 0;
                this.status2 = true;
            }
        }
        new slide($('.architem'));
    },
    //删除券
    DeleteCoupon: function ($this) {
        var postData = {};
        invokeAPI($SiteDomain_API + "mycoupon/DeleteCoupon?id=" + $this.attr(CUtil.couponIDName) + "&mid=" + $mid, postData, {
            successCallback: function (res) {
                if (res != null) {
                    //判断是否删除失败
                    if (res.m != 0) {
                        lib.showError(res.e);
                        return;
                    }
                    //删除成功
                    //$this.hide();
                    //$("div[couponid='" + $this.attr(CUtil.couponIDName) + "']").addClass('dis_none');
                }
            },
            errorCallback: function (a, b, c) {
                CUtil.DeleteCouponID = 0;
                lib.showError('删除失败');
            }
        });
    },
};