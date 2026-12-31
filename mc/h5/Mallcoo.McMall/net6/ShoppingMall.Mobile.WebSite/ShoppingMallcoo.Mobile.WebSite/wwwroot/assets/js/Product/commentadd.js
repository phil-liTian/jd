//商品评价详情页面js
var commentAdd = {
    //查询该订单的商品信息，显示给用户评价
    getList: function (data) {
        invokeAPIAsync("/Comment/GetListOrderDetailByOrderID", data, true, null, function (res) {
            addList = res.d;
            commentAdd.callbackList(res.d);
        });
    },
    callbackList: function (res) {
        var html = new EJS({ text: $('#CommentList').html() }).render({ CommentList: res });
        $("#div_ShowList").html(html);
    },
    count: function (e, $box) {
        var markOffsetLeft = $('.ratings').offset().left;
        var Margin = 4, len1 = 11, len2 = len1 * 2, x = e.touches[0].clientX - markOffsetLeft, n;
        $box.find('li').removeClass('on');
        if (x < 0) {
            $box.next(score).html('');
            return -1;
        }
        // n个9*2, 18px后才有4px, 找出第几块
        for (var i = 0; i < 5; i++) {
            if (x < len2 * (i + 1) + Margin * i) {
                // 根据n算索引
                n = parseInt((x - i * 4) / len1);
                break;
            }
        }
        if (x >= len2 * 5 + Margin * 4) {  //len2*5+Margin*4右边界
            n = 9
        }
        for (var j = 0; j <= n; j++) {
            $box.find('li').eq(j).addClass('on');
        }
        return n;
    },
    getValue: function ($box, n) {
        var $self = $box.find('li').eq(n);
        var str = $self.attr('lang');
        $box.next(".num").html($self.data('score') + '.0');
    },
    fileSelect2: function (e) {
        e = e || window.event;
        var files = this.files;
        var p = $(this).next();
        p = p[0];

        for (var i = 0, f; f = files[i]; i++) {
            var reader = new FileReader();
            reader.onload = (function (file) {
                return function (e) {
                    p.innerHTML = '<img src="' + this.result + '" alt="' + file.name + '"/><i id="result_del"></i>'
                    var tempResult = $(p).find("img");
                    var w = tempResult.width(), h = tempResult.height();
                    if (w / h > 1) {
                        tempResult.width('100%');
                    } else {
                        tempResult.height('100%');
                    }
                    p.style.visibility = 'visible';
                };
            })(f);
            //读取文件内容
            reader.readAsDataURL(f);
        }
    },
    //提交数据
    submitPost: function () {
        var postdata = [];
        for (var i = 0; i < addList.length; i++) {
            //评价内容
            var content = $("#comment" + i + " .textFrame textarea ").val();
            //评分
            var score = $("#comment" + i + " .num ").html();
            //商品名
            var p_Title = $("#info" + i + " .p_title").html();
            //商场Id
            var mallID = addList[i].MallID;
            //商户Id
            var shopID = addList[i].ShopID;
            //内部订单Id
            var orderID = addList[i].OrderID;
            //内部订单详细Id
            var orderDetailID = addList[i].ID;
            //内部订单编号
            var orderNo = addList[i].OrderNo;
            //关联商品Id
            var refID = addList[i].ProductID;
            //关联商品名称
            var refName = addList[i].ProductName;
            if (util.isNullOrEmpty(score)) {
                dialog("请选择评分");
                return;
            }

            if (util.isNullOrEmpty(content)) {
                dialog("请输入评论内容");
                return;
            }

            //图片数组（图片先暂时剔除）
            //var imgList =  $("#comment" + i + " .textFrame .clearfixed ").find("img");
            //var img_Array = [];
            //for(var j = 0;j<imgList.length;j++){
            //    var imgSrc = $(imgList[j]).attr("src");
            //    img_Array[j] = imgSrc;
            //}
            //写死的基本上都是测试数据（到时候需要根据情况修改成正式数据）
            //postdata[i] = {_token:"123456789",RefID:"2",RefName:"商品名称111",Content: content, Score: score,AttributeValueIds:"1",PropertyNames:"均码",PropertyValuesNames:"黑色",MallID:"1",ShopID:"1",OrderID:"2",OrderNo:"15245",ParentID:"0",Img_Array:img_Array,_token:"111" };

            postdata[i] = { Score: score, Content: content, MallID: mallID, ShopID: shopID, OrderID: orderID, OrderDetailID: orderDetailID, OrderNo: orderNo, RefID: refID, RefName: refName, CommitType: 1 };
        }
        var callback = function (res) {
            dialog("评论成功", function () {
                app.backPage();
            });
        }
        var data = {
            postdata: JSON.stringify(postdata)
        };
        commentAdd.post(data, callback);
    },
    post: function (data, callback) {
        invokeAPIAsync("/Comment/AddComment", data, true, "post", function (res) {
            if (res.m == 1) {
                callback(res);
            }
            else {
                dialog(res.e);
            }
        });
    },
    init: function () {
        var data = {
            orderID: orderId
        }
        commentAdd.getList(data);
    },
    event: function () {
        $("#submitComments").tapLive(function () {
            commentAdd.submitPost();
        });

        $(document).delegate(".ratings", "touchstart", function (e) {
            console.log("touchstart");
            var n = commentAdd.count(e, $(this));
            commentAdd.getValue($(this), n);
            var count1 = Math.ceil(n / 2) * 4;
            var wid = (n + 1) * 11 + count1;
            $(this).parent().next().find('.ratings2').css({
                "width": wid
            });
        });
        $(document).delegate(".ratings", "touchmove", function (e) {
            console.log("touchmove");
            e.preventDefault();
            var n = commentAdd.count(e, $(this));
            if (n >= 0) {
                commentAdd.getValue($(this), n);
            }
        });


        //$('.ratings').bind('touchstart', function (e) {
        //    var n = commentAdd.count(e, $(this));
        //    commentAdd.getValue($(this), n);
        //    var count1 = Math.ceil(n / 2) * 4;
        //    var wid = (n + 1) * 11 + count1;
        //    $(this).parent().next().find('.ratings2').css({
        //        "width": wid
        //    });
        //})

        //$('.ratings').bind('touchmove', function (e) {
        //    e.preventDefault();
        //    var n = commentAdd.count(e, $(this));
        //    if (n >= 0) {
        //        commentAdd.getValue($(this), n);
        //    }
        //})

        //图片先暂时剔除
        //$('input[name="filePhotoBox"]').bind('change', fileSelect2);

        //$('.img').bind('tap', function (e) {
        //    if (e.target.tagName.toLowerCase() == 'i') {
        //        setTimeout(function () {
        //            $(e.target).parent().html('').css('visibility', 'hidden');
        //        }, 10)
        //    }
        //})
    }
}