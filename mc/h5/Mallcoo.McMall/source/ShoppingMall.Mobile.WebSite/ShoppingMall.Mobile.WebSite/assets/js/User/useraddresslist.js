//收货地址列表页面js
(function ($) {
    var bindData = function (type) {
        invokeAPIAsync("/UserInfo/GetUserAddressList", {}, true, null, function (res) {
            var regions = {};

            var template = new EJS({ text: $("#listViewTemp").html() });
            var htmlStr = template.render({ list: res.d.GetUserAddressList, regions: regions });

            $("#addrlist").html(htmlStr);
            //执行删除后让页面回复原样
            if (type == 1) {
                $(".editBtn").html("完成");
                $(".addr_btn_group").show();
            }
        });
    }

    function userAddressList() {
        this.init = function () {
            bindData(0);
        }

        this.event = function () {
            //新增收货地址
            $("#a_insertAddress").tapLive(function () {
                app.gotoPage(urlUserAddress);
            });

            $("#addrlist .item .firstDiv").tapLive(function (event) {
                var t = this;
                var id = $(t).parent().attr("data-id");
                //点击前面的默认图标时设置该地址为默认地址
                if (event.target.tagName.toLowerCase() == "span") {
                    invokeAPIAsync("/UserInfo/SetDefault", { addrId: id }, true, "post", function (res) {
                        //将当前用户的所有默认收货地址全部变为灰色
                        $(".addrdefault").removeClass("cur");
                        //将当前用户选中的变为默认
                        $(t).find("span").addClass("cur");
                    });
                }
                else {//点击地址时为选择该地址（不包括前面的默认图标）
                    var isValid = $(t).parent().attr("data-isValid"); 

                    if (isValid == "false") {
                        //修改后让收货地址页面还原
                        flagEdit = false;
                        if (parseInt(id) > 0) {
                            var splicFlag = "?";
                            if (urlUserAddress.indexOf("?") >= 0) {
                                splicFlag = "&";
                            }
                            var url = urlUserAddress + splicFlag + "id=" + id;
                            app.gotoPage(url)
                        }
                        else {
                            dialog("数据出错，请重试");
                        }
                    }
                    else {
                        util.setCookie("addrId", id);
                        app.gotoPage(callbackUrl);
                    }
                }
            });

            // 编辑按钮
            $(".editBtn").tapLive(function () {
                editOrFinish();
            })

            //修改
            $(".add-btn_edit").tapLive(function () {
                var addrId = $(this).attr("data-id");
                //修改后让收货地址页面还原
                flagEdit = false;
                if (parseInt(addrId) > 0) {
                    var splicFlag = "?";
                    if (urlUserAddress.indexOf("?") >= 0) {
                        splicFlag = "&";
                    }
                    var url = urlUserAddress + splicFlag + "id=" + addrId;
                    app.gotoPage(url)
                }
                else {
                    dialog("数据出错，请重试");
                }
            });

            //删除
            $(".addr_btn_del").tapLive(function () {
                var addrId = $(this).attr("data-id");
                if (parseInt(addrId) <= 0) {
                    dialog("数据出错，请重试");
                    return;
                }
                $mcConfirm("确定删除该收货地址吗？", null, function () {
                    //执行删除
                    var data = { addrId: addrId }
                    invokeAPIAsync("/userinfo/DeleteById", data, true, "post", function (res) {
                        dialog("删除成功", function () {
                            //如果删除的是当前已选中过的收货地址，则将当前选中的地址删除
                            if (util.getCookie("addrId") == addrId) {
                                util.delCookie("addrId");
                            }
                            //重新绑定数据
                            bindData(1);
                        });
                    });
                }, "删除", null, "取消");
            });
        }
    }

    window.userAddressList = new userAddressList();
})(Zepto || jQuery);