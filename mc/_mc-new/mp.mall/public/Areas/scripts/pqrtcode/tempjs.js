var TempJS = function () {

    ///卡券Template
    var retCouponTemp = function () {
        var prositiveStr = 'onkeyup="PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value"';

        return '<tr><td style="text-align:center"><%=data.TypeName %></td><td style="text-align:center"><%=data.RuleNo %></td><td style="text-align:center"><%=data.Name %></td><td style="text-align:center"><%=data.StoreCount %></td><td style="text-align:center"><%=data.StoreOverCount %></td><td style="text-align:center"><input type="text" id="txt_couponEpMax" ' + prositiveStr + '/></td><td style="text-align:center"><%=data.MallOrShopName %></td><td style="text-align:center"><a class="btn btn-xs default black" onclick="Edit.delField(this,1)"><i class="icon-trash"></i>删除</a></td> </tr>';
    }
    //抽奖Template供EJS使用
    var retLotteryTemp = function () {
        var prositiveStr = 'onkeyup="PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value"';

        return '<tr><td style="text-align:center"><%=data.TypeName %></td><td style="text-align:center"><%=data.ID %></td><td style="text-align:center;max-width: 180px;min-width: 100px;white-space: normal;word-break: break-all;"><%=data.Name %></td><td style="text-align:center"><%=data.TicketTime %></td><td style="text-align:center"><input type="text" id="txt_lotteryDrawCount" ' + prositiveStr + '/></td><td style="text-align:center"><a class="btn btn-xs default black" onclick="Edit.delField(this,1)"><i class="icon-trash"></i>删除</a></td></tr>';
    }

    return {
        init: function () {

        },
        retCouponTemp: retCouponTemp,
        retLotteryTemp: retLotteryTemp

    }
}();
