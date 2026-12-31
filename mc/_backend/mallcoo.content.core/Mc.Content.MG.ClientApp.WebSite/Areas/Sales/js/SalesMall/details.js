var details = function () {
    var init = function () {
        $("#dataFail").click(function () {
            $.Zebra_Dialog('', {
                'title': '请输入驳回理由',
                'source': { 'inline': '<div class="pad10"><textarea rows="2" id="txtReason" style="border:0;width:100%;resize:none;font-size:14px;"></textarea></div>' },
                'buttons': [
                  {
                      caption: '确认', callback: function () {
                          if ($("#txtReason").val() == "")
                          {
                              lib.showError("请输入驳回理由");
                              return;
                          }
                          reviewed(0);
                      }
                  },
                  '取消'
                ],
                'custom_class': 'customer_prompt',
                'show_close_button': false
            });
           
        });
        $("#dataSuc").click(function () {

            $.Zebra_Dialog('', {
                'source': { 'inline': '<div class="pad10 mart20 marb20 taC font14">确认已审核?</div>' },
                'buttons': [
                  {
                      caption: '确认', callback: function () {
                          reviewed(1);
                      }
                  },
                  '取消'
                ],
                'custom_class': 'customer_prompt',
                'show_close_button': false
            });


           
        });
        $("#dataDel").click(function () {

            $.Zebra_Dialog('', {
                'title': '确认删除?',
                'source': { 'inline': '<div class="pad10 mart10 marb10 taC font14">删除后通知商户重新上传</div>' },
                'buttons': [
                  {
                      caption: '确认', callback: function () {
                          del();
                      }
                  },
                  '取消'
                ],
                'custom_class': 'customer_prompt',
                'show_close_button': false
            });


        });

        mall.showPic('.perphoto');
    };
    var del = function () {
        $.ajax({
            url: "/a/sale/Sales/salesMall/Del",
            type: "Post",
            data: {sId: $("#upShopId").val(), Time: $("#upTime").val() },
            success: function (res) {
                if (res != null && res.m == 1) {
                    $('#error').show().html("删除成功");
                    //3秒钟后 隐藏错误提示
                    setTimeout(function () {
                        $('#error').hide();
                        window.location.href = "a/sale/Sales/SalesMall/Index";
                    }, 1000);

                }
                else {
                    lib.showError(res.e);
                }
            }
        });
    };

    var reviewed = function (state) {
        ui_ctrl.showLoading("加载中");
        $('body').append('<div class="fixed-mask" style="position:fixed;top:0;left:0;width:100%;height: 100%;z-index: 999;"></div>');
        $.ajax({
            url: "/a/sale/Sales/salesMall/Reviewed",
            type: "Post",
            data: { State: state, sId: $("#upShopId").val(), Time: $("#upTime").val(), Reason: $("#txtReason").val() },
            success: function (res) {
                $(".fixed-mask").remove();
                if (res != null && res.m == 1) {
                    $('#error').show().html("审核成功");
                    //3秒钟后 隐藏错误提示
                    setTimeout(function () {
                        $('#error').hide();
                        location.reload();
                    }, 1000);
                   
                }
                ui_ctrl.hideLoading();
            },
            error: function () {
                ui_ctrl.hideLoading();
                lib.showError("审核失败");
                $(".fixed-mask").remove();
            }
        });
    }


    return {
        init: init
    };

}();