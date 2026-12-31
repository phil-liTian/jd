var CVRule = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //数据
    PageData: [],
    //初始化
    init: function () {

        $("#btnSearch").click(function () {
            CVRule.PageSelect(1);
        });
        //选择
        $("#btnSelected").click(function () {
            CVRule.SelSure();
        });

        CVRule.LoadData(CVRule.PageData);

    },
    //选择确认
    SelSure:function(){
        alert("选择项的ID：" + $("#cvRuleID").val());
    },
    //选择行
    SelRow: function (id) {
        $("#btnSelected").show();
        //$("#cvRuleID").val(id);
        //alert("选择项的ID："+id);
    },
    //弹出商家名称
    ShowShopName:function(name)
    {
        $("#divMsg").html(name);
        $('#divConfirm').modal('show');
    },
    //加载数据
    LoadData: function (pageData) {
        $("#tbody_Data").html("");
        if (pageData.data == undefined) {
            pageData.data = pageData.Data;
            pageData.page = pageData.Page;
        }
        $(pageData.data).each(function (index, item) {
            var html = $($("#CVLTemplate").text()).clone();
            html.removeClass("Hide");
            //0单选按钮
            html.find('td:eq(0) input:eq(0)').click(function () {
                CVRule.SelRow(item.ID);
            });
            //券种类
            var cardvoucherType = "";
            switch (item.Type){
                case 1:
                    cardvoucherType = "代金券";
                    break;
                case 2:
                    cardvoucherType = "折扣券";
                    break;
                case 3:
                    cardvoucherType = "兑换券";
                    break;
                case 4:
                    cardvoucherType = "优惠券";
                    break;
                case 5:
                    cardvoucherType = "停车券";
                    break;
                case 6:
                    cardvoucherType = "团购券";
                    break;
                case 7:
                    cardvoucherType = "入场券";
                    break;
            }
            html.find('td:eq(1)').text(cardvoucherType);
            //券编号
            html.find('td:eq(2) a:eq(0)').text(item.RuleNo);
            html.find('td:eq(2) a:eq(0)').click(function () {
                window.location.href = "/CardVoucher/CardVoucherEdit?cvrid=" + item.ID + "&mallid=" + Tools.GetParam("mallid") + "&groupID=" + Tools.GetParam("groupID") + "&__its=" + Tools.GetParam("__its");
            });

            html.find('td:eq(3)').text(item.Name);
            html.find('td:eq(4)').text(item.Desc);            
            //设置有效期
            var yxq = "";
            if (item.IsFixedDate) {
                yxq = CVL.GetTime(item.FixedDateBegin) + " 至 " + CVL.GetTime(item.FixedDateEnd);
            } else {
                if (item.DelayEffectiveDays > 0) {
                    yxq = "领券" + item.DelayEffectiveDays + "天后起效，" + item.EffectiveDays + "天有效";
                } else {
                    yxq = "领券天后" + item.EffectiveDays + "天有效";
                }
            }
            html.find('td:eq(5)').text(yxq);
            //发放方
            var fff = "";
            switch (item.Verification) {
                case 2:
                    fff ="项目"
                    break;
                case 3:
                    fff = "商家"
                    break;
                default:
                    break;
            }
            html.find('td:eq(6) label:eq(0)').text(fff);
            if (item.Verification == 2)
            {
                //$("#imgClick").hide();
                
            } else if (item.Verification == 3)
            {
                //$("#imgClick").show();
                html.find('td:eq(6) label:eq(1)').html('<img src="../assets/img/search.png" />');
                html.find('td:eq(6) label:eq(1)').click(function () {
                    var _shopName = "";
                    if (item.JoinShopList.length > 0)
                    {
                        item.JoinShopList.forEach(function (child) {
                            _shopName += " | " + child.Name;
                        });
                    }
                    CVRule.ShowShopName(_shopName);
                });
            }

            //微信审核状态
            var wxCheckState = "";
            switch (item.WXCheckState) {
                case 1:
                    wxCheckState = "待审核";
                    break;
                case 2:
                    wxCheckState = "审核成功";
                    break;
                case 3:
                    wxCheckState = "审核失败";
                    break;
                case 4:
                    wxCheckState = "待投放";
                    break;
                case 5:
                    wxCheckState = "已投放";
                    break;
                case 6:
                    wxCheckState = "违规下架";
                    break;
                case 7:
                    wxCheckState = "审核中";
                    break;
            }
            html.find('td:eq(7)').text(wxCheckState);
            //库存
            html.find('td:eq(8)').text(item.StoreCount);
            //可用
            html.find('td:eq(9)').text(item.StoreOverGount);
            //每人至多领取
            html.find('td:eq(10)').text(item.EachPersonMaxReceive);
            //最后修改
            html.find('td:eq(11)').text(CVRule.GetTime(item.UpdateTime));
            $("#tbody_Data").append(html);
        });

        if (pageData.data.length == 0) {
            $("#div_Page").html("暂无数据")
        } else {
            //加载分页
            $("#div_Page").html(pageData.page)
        }
    },
    //分页
    PageSelect: function (pageIndex) {
        var postData = {};
        postData.mallID = Tools.GetParam("mallID");
        postData.cvr = {};
        postData.cvr.RuleNo = $("#txt_RuleNo").val().trim();
        postData.cvr.Name = $("#txt_Name").val().trim();
        postData.cvr.Type = $("#sel_Type").val();
        postData.pageIndex = pageIndex;
        postData.pageSize = CVRule.PageSize;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/SelCVRule/CardVoucherRulePage",
            success: function (res) {
                if (res.Code == 1) {
                    CVRule.LoadData(res);
                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {

            }
        });
    },
    //时间格式化
    GetTime: function (time) {
        return (time.indexOf('Date') == 1 ? (Tools.DateFormat(time)).substring(0, 10) : time.substring(0, 10))
    },

};