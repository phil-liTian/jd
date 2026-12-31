
var GradeRule = {

    GradeRuleList:function()
    {
        var postData = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API+"User/GetLiftRule", postData, {
            successCallback: function (res) {
                if(res!=null)
                {
                    var upList = res.d.UpgradeList;
                    var dpList = res.d.DownGradeList;
                    //升级
                    if(upList!=null && upList.length>0)
                    {
                        var str = '';
                        for(i=0;i<upList.length;i++)
                        {
                            str += '<p><em class="marr10">•</em>' + upList[i] + '</p>';
                        }
                        $("#upRuleDiv").html(str);
                        
                    }
                    //降级
                    if (upList != null && upList.length > 0) {
                        var str = '';
                        for(i=0;i<dpList.length;i++)
                        {
                            str += '<p><em class="marr10">•</em>' + upList[i] + '</p>';
                        }
                        $("#dpRuleDiv").html(str);
                    }
                }
            }
        }, 1);

    }
}