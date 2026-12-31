;


var privilege = {

    privilegeList: function () {
        var postData = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "User/GetUserPrivilege", postData, {
            successCallback: function (res) {
                console.log(res);
                if (res.d != null)
                {
                    var str = '';
                    if(res.d.PrivilegeTemplate==1)//列表
                    {
                        $("#listviewDiv").show();
                        $("#detailDiv").hide();
                        var menberPriList = res.d.MenberPrivilegeList;
                        var otherMenberPriList = res.d.NextMenberPrivilegeList;
                        if (menberPriList != null && menberPriList.length > 0)
                        {
                            for(i=0;i<menberPriList.length;i++)
                            {
                                str += '<div class="bar"><div class="title"><p class="font16">' + menberPriList[i].Title + '</p><cite class="font14">' + menberPriList[i].SubTitle + '</cite>' +
		    				'<i class="togglearw rotate"></i></div><div class="showcon">' +
		    				'<p class="font14">' + menberPriList[i].Desc + '</p></div></div>';
                            }
                        }
                        $("#divPrivilege").html(str);//可享受特权
                        str = '';
                        if (otherMenberPriList != null && otherMenberPriList.length > 0) {
                            for (i = 0; i < otherMenberPriList.length; i++) {
                                str += '<div class="bar"><div class="title"><p class="font16">' + otherMenberPriList[i].Title + '</p><cite class="font14">' + otherMenberPriList[i].SubTitle + '</cite>' +
		    				'<i class="togglearw rotate"></i></div><div class="showcon">' +
		    				'<p class="font14">' + otherMenberPriList[i].Desc + '</p></div></div>';
                            }
                        }
                        $("#divNextPrivilege").html(str);//更多高级特权

                        privilege.ClickItem();
                    }
                    else//2详细
                    {
                        //获取当前卡等级
                        $("#listviewDiv").hide();
                        $("#detailDiv").show();
                        var memberCardList = res.d.MemberCardConfigList;//会员卡列表
                        if(memberCardList!=null && memberCardList.length>0)
                        {
                            var str = '';
                            for(i=0;i<memberCardList.length;i++)
                            {
                                str += '<th>' + memberCardList[i].Title + '</th>';
                            }
                            $("#trTitle").html(str);//等级

                            var nameList = res.d.AllNextMenberPrivilegeList;//权益名称列表
                            if (nameList != null && nameList.length > 0)
                            {
                                var strName = '<tr><th>特权名称</th></tr>';
                                for (i = 0; i < nameList.length; i++)
                                {
                                    strName += '<tr><th>' + nameList[i].Title + '</th></tr>';
                                }
                                $("#tabledetailDiv").html(strName);
                            }

                            var detailList = res.d.DetailList;//是否有次权限
                            if(detailList!=null && detailList.length>0)
                            {
                                var strNamelist = '';
                                for(i=0;i<detailList.length;i++)
                                {
                                    var strName = '<tr>';
                                    var namelist = detailList[i].split(',');
                                    if (namelist.length > 0)
                                    {
                                        for(j=0;j<namelist.length;j++)
                                        {
                                            strName += '<td>'+namelist[j]+'</td>';
                                        }
                                    }
                                    strName += '</tr>';

                                    strNamelist += strName;
                                }

                                $("#tableTitle").append(strNamelist);
                            }

                        }

                    }
                }



            }
        }, 1);
    },
    ClickItem: function () {
        $(".pitem .bar").each(function () {
            if (!$(this).find("div").hasClass("showcon")) {
                $(this).find(".togglearw").hide();
            } else {
                $(this).find(".togglearw").show();
            }
        })
        $(".togglearw").click(function () {
            $(this).parent().parent().find(".showcon").toggle();
            $(this).toggleClass("rotate");
        })
    }
};
