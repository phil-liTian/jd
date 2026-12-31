//满赠各种拼接描述公用方法

var IncentiveDesc = {
    //满赠详细规则“参与条件”的描述
    JoinConditionDesc: function (rule) {
        var meetDesc = "活动期间，";
        var weekDesc = "";
        var dptDesc = "";
        var everyDayDesc = rule.IsEverydayHeapConsume ? "每日" : "";  //每日累计消费
        //星期展示
        if (rule.WeekList && rule.WeekList.length != 7) {
            weekDesc = "每逢" + rule.WeekDesc + "，"
        }
        //时段展示
        if (rule.DPTList && rule.DPTList.length > 0) {
            dptDesc = rule.DPTDesc + "之间，";
        }
        //累计或单笔的描述
        var singleDesc = rule.IsSingleConsume ? "单笔" : "累计";

        //消费要求描述
        var ConsumeDesc = "";
        //消费额度
        if (rule.IsConsumeQuota) {
            //按消费金额
            if (rule.IsConsumeMoney) {
                if (rule.ConsumeMoneyMax == 0) {
                    ConsumeDesc = singleDesc + "消费满" + rule.ConsumeMoney + "元，";
                }
                else {
                    ConsumeDesc = singleDesc + "消费" + rule.ConsumeMoney + "-" + rule.ConsumeMoneyMax + "元，";
                }
            }
            //按消费积分
            if (rule.IsConsumeScore) {
                if (rule.ConsumeScoreMax == 0) {
                    ConsumeDesc = singleDesc + "积分满" + rule.ConsumeScore + "积分，";
                }
                else {
                    ConsumeDesc = singleDesc + "积分" + rule.ConsumeScore + "-" + rule.ConsumeScoreMax + "积分，";
                }
            }
        }
        //消费笔数
        if (rule.IsConsumeNumber) {
            if (rule.ConsumeNumberMax == 0) {
                ConsumeDesc += "消费笔数满" + rule.ConsumeNumber + "笔";
            }
            else {
                ConsumeDesc += "消费笔数" + rule.ConsumeNumber + "-" + rule.ConsumeNumberMax + "笔";
            }
        }
        meetDesc = meetDesc + weekDesc + everyDayDesc + dptDesc + ConsumeDesc;
        meetDesc = (meetDesc.substring(meetDesc.length - 1) == '，') ? meetDesc.substring(0, meetDesc.length - 1) : meetDesc;

        //参与活动小票
        if (rule.JoinActivityTicket == 2) {
            meetDesc += "(" + rule.JoinActivityTicketDes + ")";
        }
        return meetDesc;
    },
    //满赠详细规则“参与次数”的描述
    JoinCountLimitDesc: function (JoinCountLimit, JoinLimitCount) {
        var JoinCountLimitDesc = "";
        switch (JoinCountLimit) {
            case 1: //无参与次数限制
                break;
            case 2: //每日参与次数限制
                JoinCountLimitDesc = "活动期间，每人每天至多参与" + JoinLimitCount + "次";
                break;
            case 3: //活动期间参与次数限制
                JoinCountLimitDesc = "活动期间，每人至多参与" + JoinLimitCount + "次";
                break;
        }
        return JoinCountLimitDesc;
    }
}
