var rule = {
    getRuleList: function () {
        var postData = {
            MallID: $mid
        };
        var url = $SiteDomain_API+"User/GetCheckinRuleList";

        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    if (!util.isNullOrEmpty(res.d.CheckinRuleDescribe)) {
                        $("#divData").html(res.d.CheckinRuleDescribe);
                        $(".nodata").hide();
                    } else {
                        if (res.d.CheckinRewardRuleList.length>0)
                        {
                            var listHtml = getListHtml(res.d.CheckinRewardRuleList);
                            $('#ruleList').html(listHtml);
                            $(".nodata").hide();
                            $('#ruleList').show();
                        }
                    }  
                }
            }
        }, 1);

        var getListHtml = function (list) {
            var html = '<li><h3 class="tit font16">连续签到奖励规则</h3></li>';
            var oneRow = '';
            var rowFormat = '<li>连续签到<em class="fc_default">{title}</em>，{day}奖励<em class="fc_default">{content}{num}</em>。</li>';
           // var rowFormatPerDay = '<tr><td class="type_daily">{title}</td><td>{content}</td></tr>';

            $(list).each(function () {
                //if (this.IsPerDay == true) {//是否每日签到
                //    oneRow = rowFormatPerDay.replace('{title}', this.RewardTitle).replace('{content}', this.RewardContent);
                //} else {
                //    oneRow = rowFormat.replace('{title}', this.RewardTitle).replace('{content}', this.RewardContent);
                //}
                oneRow = rowFormat.replace('{title}', this.RewardTitle).replace('{day}', this.IsPerDay?"每天":"当天").replace('{content}', this.RewardContent).replace('{num}', this.Num);
                html += oneRow;
            });

            return html;
           // var html = '';
           // var oneRow = '';
           // var rowFormat = '<tr><td class="sign_cor_num cor_f_2">{title}</td><td class="fc_default">{content}</td><td class="fc_default">{num}</td></tr>';
           //// var rowFormatPerDay = '<tr><td class="type_daily">{title}</td><td>{content}</td></tr>';

           // $(list).each(function () {
           //     //if (this.IsPerDay == true) {//是否每日签到
           //     //    oneRow = rowFormatPerDay.replace('{title}', this.RewardTitle).replace('{content}', this.RewardContent);
           //     //} else {
           //     //    oneRow = rowFormat.replace('{title}', this.RewardTitle).replace('{content}', this.RewardContent);
           //     //}
           //     oneRow = rowFormat.replace('{title}', this.RewardTitle).replace('{content}', this.RewardContent).replace('{num}',this.Num);
           //     html += oneRow;
           // });

           // return html;
        }
    },


}