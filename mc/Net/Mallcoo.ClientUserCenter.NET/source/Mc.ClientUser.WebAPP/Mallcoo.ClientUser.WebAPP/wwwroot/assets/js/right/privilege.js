;


var privilege = {

    privilegeList: function () {
        var postData = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "User/GetUserPrivilege", postData, {
            successCallback: function (res) {
                console.log(res);
                if (res.d != null) {
                    var str = '';
                    if (res.d.PrivilegeTemplate == 2)//详情
                    {
                        $("#listviewDiv").show();
                        $("#detailDiv").hide();
                        var menberPriList = res.d.MenberPrivilegeList;
                        var otherMenberPriList = res.d.NextMenberPrivilegeList;
                        if (menberPriList != null && menberPriList.length > 0) {
                            for (i = 0; i < menberPriList.length; i++) {
                                str += '<div class="bar"><div class="title"><p class="font16">' + menberPriList[i].Title + '</p><cite class="font14">' + menberPriList[i].SubTitle + '</cite>' +
		    				'<i class="togglearw rotate"></i></div>';
                                if (menberPriList[i].Desc != "") {
                                    str += '<div class="showcon"><p class="font14">' + menberPriList[i].Desc + '</p></div>'
                                }
                                str += '</div>';
                            }

                            if (otherMenberPriList == null || otherMenberPriList.length == 0) {
                                $("#divMorePrivilege").css("display", "none");
                                //$("#divNoMorePrivilegeTips").css("display", "block");
                            }
                        }
                        else {
                            if (otherMenberPriList != null && otherMenberPriList.length > 0) {
                                str = '<div class="nodata">暂时没有可享受的' + title + '哦~</div>';
                            } else {
                                $("#divMorePrivilege").css("display", "none");
                                $("#divNoPrivilegeTips").css("display", "block");
                            }
                        }
                        $("#divPrivilege").html(str);//可享受权益
                        str = '';
                        if (otherMenberPriList != null && otherMenberPriList.length > 0) {
                            for (i = 0; i < otherMenberPriList.length; i++) {
                                str += '<div class="bar"><div class="title"><p class="font16">' + otherMenberPriList[i].Title + '</p><cite class="font14">' + otherMenberPriList[i].SubTitle + '</cite>' +
                                    '<i class="togglearw rotate"></i></div>';
                                if (otherMenberPriList[i].Desc != "") {
                                    str += '<div class="showcon"><p class="font14">' + otherMenberPriList[i].Desc + '</p></div>'
                                }
                                str += '</div>';
                            }
                        }
                        $("#divNextPrivilege").html(str);//更多高级权益

                        privilege.ClickItem();
                    }
                    else//列表
                    {
                        //获取当前卡等级
                        $("#listviewDiv").hide();
                        $("#detailDiv").show();
                        var memberCardList = res.d.MemberCardConfigList;//会员卡列表
                        if (memberCardList != null && memberCardList.length > 0) {
                            var str = ''; var showIndex = 0;//第几列为当前用户等级
                            for (i = 0; i < memberCardList.length; i++) {
                                if (memberCardList[i].ID == res.d.MenberCardConfigID) {
                                    showIndex = i;//columnColor
                                    str += '<th class="fc_default">' + memberCardList[i].Title + '</th>';
                                } else {
                                    str += '<th>' + memberCardList[i].Title + '</th>';
                                }
                            }
                            $("#trTitle").html(str);//等级

                            var nameList = res.d.AllNextMenberPrivilegeList;//权益名称列表
                            var strName = '<tr><th>' + title + '名称</th></tr>';
                            if (nameList != null && nameList.length > 0) {
                                for (i = 0; i < nameList.length; i++) {
                                    strName += '<tr><th>' + nameList[i].Title + '</th></tr>';
                                }
                            }
                            $("#tabledetailDiv").html(strName);

                            var detailList = res.d.DetailList;//是否有次权限
                            if (detailList != null && detailList.length > 0) {
                                var strNamelist = '';
                                for (i = 0; i < detailList.length; i++) {
                                    var strName = '<tr>';
                                    var namelist = detailList[i].split(',');
                                    if (namelist.length > 0) {
                                        for (j = 0; j < namelist.length; j++) {
                                            if (showIndex == j) {
                                                strName += '<td class="fc_default">' + namelist[j] + '</td>';
                                            } else {
                                                strName += '<td>' + namelist[j] + '</td>';
                                            }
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
                var lfixedWidth = $("#tabledetailDiv").width();
                var lfixedHeight = $("#tabledetailDiv").height() + 60;
                $(".rtable").css("left", lfixedWidth);   //计算左边表格宽度
                $("#rtable").height(lfixedHeight);
                if ($(".wrapfixed .hd_nav").css("display") == "none") {
                    $(".knowmore").css("top", lfixedHeight - 40);
                } else {
                    $(".knowmore").css("top", lfixedHeight);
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

////跳转到升降机规则privilege.dataHref()
//$('#gradeRule').tapDelegate(function (e) {
//    $("#gradeRule").attr("data-href", privilege.dataHref());
//})

