var List = function () {

    //正负整数
    var PosiInt = function (value) {
        var ex = /^[-]\d*$/;
        var exp = /^[0-9]\d*$/;
        if (value.indexOf('-') == 0 && value.lastIndexOf('-')==0)
        {
            if (value.length == 1)
            {
                return false;                
            } else if (value.length == 2 && value.indexOf('0')==1) {
                return true;
            }
            else
            {
                return !ex.test(value);
            }           
        }

        return !exp.test(value);
    }

    //正整数
    var pastInt = function (value) {
        var reg = /^[0-9]\d*$/;
        return !reg.test(value);
    }

    var searchList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#mallID").val(),
            ruleNo: $("#txt_RuleNo").val(),
            ruleNa: $("#txt_Name").val(),
            verify: $("#selVer").val(),
            shopNa: $("#txt_ShopName").val(),
            jsFunc: "List.searchList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/OfflineCoupon/DeliveryListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    };

    ///下载
    var searchListExport=function()
    {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#mallID").val(),
            ruleNo: $("#txt_RuleNo").val(),
            ruleNa: $("#txt_Name").val(),
            verify: $("#selVer").val(),
            shopNa: $("#txt_ShopName").val()
        }
        $.ajax({
            type: "Post",
            data: postData,
            url: "/OfflineCoupon/OfflienCouponExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divMsg2").html(res.mess);
                    $("#divFooter").show();
                    $('#divShow').modal('show');
                } else {
                    $("#divMsg2").html(res.mess);
                    $('#divShow').modal('show');
                    $("#divFooter").show();
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });

    }

    ///更改投放数量
    var ChangeNum = function (id, overCount,cvrNo,cvrN,cvrCount,cvrOverCount) {
        $("#hidid").val(id);
        $("#hidOverCount").val(overCount);
        $("#ChangeNum").val("");
        $("#td_RuleNo").html(cvrNo);
        $("#td_Name").html(cvrN);
        $("#td_CVROverCount").html(cvrOverCount);
        $("#td_StoreCount").html(cvrCount);
        $("#td_StoreOverGount").html(overCount);
        $('#divEditeReward').show();
    }

    ///修改每人最多领取数量
    var ChangeEPNum = function (id, epCount, cvrNo, cvrN, cvrCount, overCount)
    {
        $("#hidid").val(id);
        $("#hidEPCount").val(epCount);
        $("#ChangeEPNum").val("");
        $("#td_RuleNo1").html(cvrNo);
        $("#td_Name1").html(cvrN);
        $("#td_StoreCount1").html(cvrCount);
        $("#td_StoreOverGount1").html(overCount);
        $("#td_EpMax1").html(epCount);
        $('#divEPEditeReward').show();
    }

    //修改项目用户
    var UpdateMallUser=function(id,obj,strid)
    {
        $("#hidofflineid").val(id);
        List.MallUserIDList = "";
        var str = '<select multiple="multiple" class="multi-select" id="dll_MallUser" name="dll_MallUser[]"></select><span id="span_MallUser" class="help-block text-muted" style="color: red;"></span>';
        $("#divSelMallUser").html(str);

        //$("#dll_MallUser").html("");
        //$("#ms-dll_MallUser").html("");
        //LoadMallUser(false, []);
        //List.LoadMallUser(false, [{ "ID": 18271, "UName": "mc_xycSC001" }, { "ID": 18342, "UName": "bjxd1" }]);
        List.MallUserIDList = strid+",";
        List.LoadMallUser(false, obj.data);
        $("#divMallUser").show();
    }

    ///更改项目用户
    var mallUserCommit=function()
    {
        var id = $("#hidofflineid").val();
        //获取选择的项目用户

        var JoinMallUserIDList = [];
        if (List.MallUserIDList == "")
        {
            alert("请选择项目用户");
            return;
        }
        $(List.MallUserIDList.substring(0, List.MallUserIDList.length - 1).split(',')).each(function (index, item) {
            var JoinMallUser = {};
            JoinMallUser.ID = item;
            $(List.MallUserList.data).each(function (index1, item0) {
                if (item0.ID == item) {
                    JoinMallUser.UName = item0.Name;
                }
            });
            JoinMallUserIDList.push(JoinMallUser);
        });
        if (JoinMallUserIDList.length == 0)
        {
            alert("请选择项目用户");
            return;
        }

        var postData = {
            id: id,
            joinMUIDList: JSON.stringify(JoinMallUserIDList)
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/OfflineCoupon/UpdateMallUser",
            success: function (res) {
                if(res.success)
                {
                    alert("修改成功");
                    $("#divMallUser").modal('hide');
                    List.MallUserIDList = "";
                    LoadMallUser(false, []);
                    searchList();
                }else
                {
                    alert(res.mess);
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    //修改每人最多领取
    var ChangEPNumPost=function()
    {
        var numb = $("#ChangeEPNum").val();
        if ((Number(numb)) < 0) {
            alert("每人最多领取必须不能小于0");
            return;
        }
        if (numb.length > 9) {
            alert("每人最多领取数据长度不能大于9位");
            return;
        }

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            id: $("#hidid").val(),
            epCount: numb
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/OfflineCoupon/UpdateEPCount",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    $("#divEPEditeReward").modal('hide');
                    searchList();
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });

    }

    //提交库存投放
    var ChangeNumPost = function () {
        var numb = $("#ChangeNum").val();
        //var ex = /^[-]\d+$/;
        var exp = /^\d+$/;
        if (!(exp.test(numb))) {
            alert("请输入整数");
            return;
        }
        var _numb = Number(numb);
        if ($("#inlineRadio4").is(":checked") == true)
        {
            _numb = 0 - _numb;
        }
        
        if ((Number(_numb) + Number($("#hidOverCount").val())) < 0)
        {
            alert("减少量必须小于剩余量");
            return;
        }

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            id: $("#hidid").val(),
            putCount: _numb
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/OfflineCoupon/UpdatePut",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    $("#divEditeReward").modal('hide');
                    searchList();
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
    }

    //初始化
    var handleForm = function () {
        $("#btnSearch").click(function () {
            searchList();
        });

        ///修改库存
        $("#btnConfirm").click(function () {
            ChangeNumPost();
        });

        ///修改每人最多领取
        $("#btnEPConfirm").click(function () {
            ChangEPNumPost();
        });

        //选择项目用户
        $("#btnCommit").click(function () {
            mallUserCommit();
        });

        //导出数据
        $("#btnOfflineExport").click(function () {
            searchListExport();
        });

        searchList();
    };

    //显示项目用户数据
    var showShopName = function (name) {
        $("#divFooter").hide();
        $("#divMsg2").html(name);
        $('#divShow').modal('show');
    }

    var  LoadMallUser= function (isAsync, JoinMallUserList) {
        //判断是否已经加载过商户数据
        var PostData = {};
        PostData.mid = $('#mallID').val();
        $.ajax({
            type: "Post",
            data: PostData,
            async: isAsync,//同步
            url: "/Service/GetMallUserList/",
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var html = "";
                    //是否选中
                    var isCheck = false;
                    List.MallUserList = res;
                    //循环组装数据
                    //$(Edit.MallUserList.data2).each(function (index, item) {
                    html += "<optgroup label='" + $('#mallID').val() + "' text='项目'>";
                    $(List.MallUserList.data).each(function (index2, item2) {
                        //if (item2.MCT.ID == item.ID) {
                        //判断是否为修改时的初始化
                        if (jQuery.isEmptyObject(JoinMallUserList)) {
                            html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                        } else {
                            //判断当前商户是否为已经选择过的
                            $(JoinMallUserList).each(function (index3, item3) {
                                if (item3.ID == item2.ID) {
                                    isCheck = true;
                                }
                            });
                            //判断当前商户是否需要设置为选中状态
                            if (isCheck) {
                                html += "<option value='" + item2.ID + "' selected>" + item2.Name + "</option>";
                                isCheck = false;
                            } else {
                                html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                            }
                        }
                        //}
                    });
                    html += "</optgroup>";
                    //});
                    $("#dll_MallUser").html(html);
                    //初始化商户选择控件
                    $('#dll_MallUser').multiSelect({
                        selectableOptgroup: true,
                        selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                        selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                        afterInit: function (ms) {
                            var that = this,
                                $selectableSearch = that.$selectableUl.prev(),
                                $selectionSearch = that.$selectionUl.prev(),
                                selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                                selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                            that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                            .on('keydown', function (e) {
                                if (e.which === 40) {
                                    that.$selectableUl.focus();
                                    return false;
                                }
                            });

                            that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                            .on('keydown', function (e) {
                                if (e.which == 40) {
                                    that.$selectionUl.focus();
                                    return false;
                                }
                            });
                        },
                        afterSelect: function (t) {
                            this.qs1.cache();
                            this.qs2.cache();
                            //取得商户ID，存入集合
                            List.MallUserIDList += t + ",";
                            //AwardInfo.ShopVerification();
                        },
                        afterDeselect: function (t) {
                            this.qs1.cache();
                            this.qs2.cache();
                            //取得商户ID，移出集合
                            List.MallUserIDList = List.MallUserIDList.replace(t + ",", "");
                        }
                    });
                } else {
                    App.showTips("获取项目用户数据失败");
                }
            },
            error: function (res) {
                App.showTips("网络异常，获取项目用户数据失败");
            }
        });
    }

    return {
        init: function () {
            handleForm();
            window.PosiInt = PosiInt;
            window.pastInt = pastInt;
        },
        ChangeNum: ChangeNum,
        ChangeEPNum:ChangeEPNum,
        searchList: searchList,
        showShopName: showShopName,
        UpdateMallUser:UpdateMallUser,

        //已选择项目用户ID集合
        MallUserIDList: "",
        //项目用户集合
        MallUserList: {},
        LoadMallUser: LoadMallUser
               
    }
}();