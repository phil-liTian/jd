var EditGroup = function () {
    var form = $('#formConfig');
    var Initial = function () {
        //$(".savegroup").on("click", function () {
        //    SaveGroupRow();
        //});
    };

    var SelectCoupon = function (target) {

        SelectBirthdayGiftCouponList();
    }
    var GetCouponList = function (target) {
        //Seach
        SelectBirthdayGiftCouponList();
    }
    var SelectBirthdayGiftCouponList = function (pageIndex) {

        var channel = $("#CouponChannel").val();
        if (channel == null || channel == "") {
            App.showTips('请选择发券渠道!');
            return;
        }

        var cardID = $("#CardID").val();
        if (cardID == null || cardID == "") {
            App.showTips('请选择卡等级!');
            return;
        }

        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: $("#MallID").val(),
            couponChannel: $("#CouponChannel").val(),
            //cGroupID: $("#CardTimeStart").val(),
            name: $("#CouponTitle").val(),
            jsFunc: "EditGroup.SelectBirthdayGiftCouponList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/BirthdayGift/SelectCouponView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divShowCardVoucher').html(res);
                } else {
                    $('#divShowCardVoucher').html("暂无数据");
                }
                $("#divShowAddCoupon").modal("show");
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    var couponTemplate = "{{if(it!=null){}}"
    + " <tr>"
    + "        <td data-no='{{=it.RuleNo}}' data-ruleid='{{=it.RuleID}}' data-putid='{{=it.PutID}}' data-val='{{=it.ID}}'>{{=(it.RuleNo?it.RuleNo:'')}}</td>"
    + "<td>{{=(it.TypeName?it.TypeName:'')}}</td>"
    + "                <td data-subtitle='{{=it.SubName}}'><div>{{=it.Name}}</div></td>"
    + "                    <td>{{=it.PutInCount}}</td>"
    + "                     <td>{{=it.RemainCount}}</td>"
    + "                     <td>{{=it.MallOrShopName}}</td>"
    + "                     <td>{{=(it.IsPwdForVerify?'否':'是')}}</td>"
    + "             <td data-rewardcount='{{=it.RewardCount}}'>{{=(it.RewardCount==0? '不限制' : it.RewardCount)}}</td>"
    + " {{ var iconUrl = App.ImgBaseURL + 'mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_80x1_3_0_0.jpg'; }}"
    + " {{ if(it.Icon != null && it.Icon != '' ){ iconUrl = App.ImgBaseURL + '/' + App.img_folder + '/' + App.getNewImage(it.Icon, 80, 1); } }}"
    + "             <td data-icon='{{=it.Icon}}'> <div class='fileupload-new thumbnail' style='width: 80px; margin-bottom: 5px;overflow:hidden;'> <img id='photoUrl' style='width: 80px;' defaultsrc='{{=iconUrl}}' src='{{=iconUrl}}' alt='' /></div></td>"
    + "              <td><a class='btn btn-default green' onclick='EditGroup.DeleteCouponRow(this)'>删除</a></td>"
    + "              </tr>"
    + "               {{}}}";
 
    var DoAddCoupon = function () {
        //券规则ID
        var selectedCoupon = $("input[name='redName']:checked").val();
        if (selectedCoupon == "") {
            return;
        }

        // 是否已添加
        var isadded = false;
        $.each($(".taskAssign table tbody tr").find("td:eq(0)"), function (index, item) {
            if ($.trim($(item).data('val')) == selectedCoupon) {
                isadded = true;
                App.showTips("券 " + $(item).data('no') + " 已添加,请勿重复添加!");
                return false;
            }
        });
        if (isadded) {
            return false;
        }

        var pageContent = $('formRewardPlan');

        var taskAssign = $(".taskAssign");

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: {
                mallId: Menu.mallID,
                ID: selectedCoupon,
                couponChannel: $("#CouponChannel").val(),
                cardID: $("#CardID").val(),
            },
            url: "/BirthdayGift/CheckGiftCouponGroup",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        $('#divShowAddCoupon').modal('hide');
                        var list = doT.template(couponTemplate);
                        taskAssign.find('table tbody').append(list(res.data));
                    } else {
                        App.showTips("当前券已在"+ $('#CardID  option:selected').text() +"中添加,请勿重复添加!");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('添加券失败，请重试!');
            }
        });
    }
    //删除组中券
    var DeleteCouponRow = function (target) {
        $(target).closest("tr").remove();
    }

    var BackGroupList = function () {
        location.href = Menu.siteUrl + "/BirthdayGift/GroupList?mallID=" + Menu.mallID + "&groupID=" + $("#groupID").val();
    }

    var SaveGroupRow = function () {
        var pageContent = $('form');

        var groupTitle = $('#GroupTitle').val();
        if(groupTitle == null || groupTitle == ""){
            App.showTips('请输入分组标题!');
            return false;
        }

        var cardId = $("#CardID").val();
        var cardTitle = $('#CardID  option:selected').text();
        // 奖励券
        var CouponRuleList = [];
        var $groupRow = $(".taskAssign");
        var coupons = $groupRow.find('table tbody tr');// $("#tblCoupon tbody tr");
        if (coupons.length == 0) {
            App.showTips('请选择可被领取的券!');
            return false;
        } else {
            $.each(coupons, function (index, coupon) {
                var cobj = {};
                cobj.CouponRulesID = $.trim($(coupon).find("td:eq(0)").data('val'));
                cobj.RuleNo = $.trim($(coupon).find("td:eq(0)").text());
                cobj.RuleID = $.trim($(coupon).find("td:eq(0)").data('ruleid'));
                cobj.PutID = $.trim($(coupon).find("td:eq(0)").data('putid'));
                cobj.TypeName = $.trim($(coupon).find("td:eq(1)").text());
                cobj.Name = $.trim($(coupon).find("td:eq(2)").text());
                cobj.SubName = $.trim($(coupon).find("td:eq(2)").data("subtitle"));
                cobj.PutInCount = $.trim($(coupon).find("td:eq(3)").text());
                cobj.RemainCount = $.trim($(coupon).find("td:eq(4)").text());
                cobj.MallOrShopName = $.trim($(coupon).find("td:eq(5)").text());
                cobj.IsPwdForVerify = $.trim($(coupon).find("td:eq(6)").text()) == "是" ? true : false;
                cobj.RewardCount = $.trim($(coupon).find("td:eq(7)").data('rewardcount'));
                cobj.Icon = $.trim($(coupon).find("td:eq(8)").data('icon'));
                cobj.CardID = cardId;
                //var couponIcon = $(coupon).find("td:eq(10)").find("img").data("url");//券图片

                CouponRuleList.push(cobj);
            });
        }

        var groupObj = {
            MallID: Menu.mallID,
            ID: $groupRow.data("id") || 0,
            CardID: cardId,
            CardTitle: cardTitle,
            CouponChannel: $("#CouponChannel").val(),
            GroupTitle: groupTitle,
            CouponInfoList: CouponRuleList,
        }

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: {
                fromdata: JSON.stringify(groupObj),
                mallId: Menu.mallID,
            },
            url: "/BirthdayGift/SaveCouponGroup",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        if (res.success) {
                            location.href = "/BirthdayGift/GroupList?mallID=" + Menu.mallID + "&groupID=" + $("#groupID").val();;
                        }
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });


        return false;
    };

    

    return {
        init: function () {
            Initial();
        },
        SelectCoupon: SelectCoupon,
        SelectBirthdayGiftCouponList: SelectBirthdayGiftCouponList,
        DoAddCoupon: DoAddCoupon,
        DeleteCouponRow: DeleteCouponRow,
        SaveGroupRow: SaveGroupRow,
        BackGroupList: BackGroupList,
        GetCouponList: GetCouponList,

    };
}();