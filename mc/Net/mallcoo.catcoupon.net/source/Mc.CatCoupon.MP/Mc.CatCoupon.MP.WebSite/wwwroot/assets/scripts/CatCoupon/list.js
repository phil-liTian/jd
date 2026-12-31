var List = function () {
    var _pageIndex = 1;//记录当前的分页
    /*正负整数 */
    var PosiInt = function (value) {
        var ex = /^[-]\d*$/;
        var exp = /^[0-9]\d*$/;
        if (value.indexOf('-') == 0 && value.lastIndexOf('-') == 0) {
            if (value.length == 1) {
                return false;
            } else if (value.length == 2 && value.indexOf('0') == 1) {
                return true;
            }
            else {
                return !ex.test(value);
            }
        }

        return !exp.test(value);
    }

    /* 正整数 */
    var pastInt = function (value) {
        var reg = /^[0-9]\d*$/;
        return !reg.test(value);
    }

    /* 加载列表 */
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: $("#mallID").val(),
            ruleNo: $("#txt_RuleNo").val(),
            ruleName: $("#txt_RuleName").val(),
            type: $("#selVer").val(),
            name: $("#txt_Name").val(),
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize,
            ShopId: 0//后台查询默认是查询商场的数据
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatCoupon/ListView",
            success: function (res) {
                _pageIndex = (pageIndex == null) ? 1 : pageIndex;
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

    /* 修改剩余库存 */
    var ModifyOverCount = function (id, overCount, cvrNo, cvrN, cvrCount, cvrOverCount) {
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

    /* 修改每人最多领取数量 */
    var ChangeEPNum = function (id, epCount, cvrNo, cvrN, cvrCount, overCount) {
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

    /* 修改每人每天最多领取数量 */
    var ChangeEPedNum = function (id, epedCount, cvrNo, cvrN, epCount) {
        $("#hidid").val(id);
        $("#hidEPedCount").val(epedCount);
        $("#ChangeEPedNum").val("");
        $("#td_RuleNo2").html(cvrNo);
        $("#td_Name2").html(cvrN);
        var ePedMaxGetText = epedCount == 0 ? "不限制" : epedCount;
        $("#td_EpedMax2").html(ePedMaxGetText);
        $("#td_EpMax2").html(epCount);
        $('#divEPedEditeReward').show();
    }

    /* 修改每日最多发放数量 */
    var ChangeEdMaxSendNum = function (id, edMaxSendCount, cvrNo, cvrN, cvrCount, overCount) {
        $("#hidid").val(id);
        $("#hidEdMaxSendCount").val(edMaxSendCount);
        $("#ChangeEdMaxSendNum").val("");
        $("#td_RuleNo3").html(cvrNo);
        $("#td_Name3").html(cvrN);
        $("#td_StoreCount3").html(cvrCount);
        $("#td_StoreOverGount3").html(overCount);
        $("#td_EdMaxSendMax1").html(edMaxSendCount);
        $('#divEdMaxSendEditeReward').show();
    }

    /* 修改商场用户 */
    var UpdateMallUser = function (id, obj, strid) {
        $("#hidofflineid").val(id);
        List.MallUserIDList = "";
        var str = '<select multiple="multiple" class="multi-select" id="dll_MallUser" name="dll_MallUser[]"></select><span id="span_MallUser" class="help-block text-muted" style="color: red;"></span>';
        $("#divSelMallUser").html(str);

        //$("#dll_MallUser").html("");
        //$("#ms-dll_MallUser").html("");
        //LoadMallUser(false, []);
        //List.LoadMallUser(false, [{ "ID": 18271, "UName": "mc_xycSC001" }, { "ID": 18342, "UName": "bjxd1" }]);
        List.MallUserIDList = strid + ',';
        List.LoadMallUser(false, obj.data);
        $("#divMallUser").show();
    }

    /*  加载商场用户信息 */
    var LoadMallUser = function (isAsync, JoinMallUserList) {
        //判断是否已经加载过商户数据
        var PostData = {};
        PostData.mallID = $('#mallID').val();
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
                    html += "<optgroup label='" + $('#mallID').val() + "' text='商场'>";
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
                            List.MallUserIDList = addNewItem(List.MallUserIDList, t);
                            //List.MallUserIDList += t + ",";
                            //AwardInfo.ShopVerification();
                        },
                        afterDeselect: function (t) {
                            this.qs1.cache();
                            this.qs2.cache();
                            //取得商户ID，移出集合
                            List.MallUserIDList = deleteItems(List.MallUserIDList, t);
                            //List.MallUserIDList = List.MallUserIDList.replace(t + ",", "");
                        }
                    });
                } else {
                    App.showTips("获取商场用户数据失败");
                }
            },
            error: function (res) {
                App.showTips("网络异常，获取商场用户数据失败");
            }
        });
    }

    var addNewItem = function (list, newItem) {
        if (!list) return newItem + ",";
        var tmplist = list.substring(0, list.length - 1);
        var datas = tmplist.split(",");
        var p = datas.indexOf(newItem);
        if (p == -1) {
            list = list + newItem + ",";
        }
        return list;
    };

    var deleteItems = function (list, delItems) {
        $.each(delItems,
            function (i, item) {
                list = list.replace(item + ",", "");
            });
        return list;
    }
    /*  修改剩余库存  */
    var ChangeNumPost = function () {
        var numb = $("#ChangeNum").val();
        var exp = /^\d+$/;
        if (!(exp.test(numb))) {
            alert("请输入整数");
            return;
        }
        var _numb = Number(numb);
        if ($("#inlineRadio4").is(":checked") == true) {
            _numb = 0 - _numb;
        }

        if ((Number(_numb) + Number($("#hidOverCount").val())) < 0) {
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
            url: "/CatCoupon/UpdatePut",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    $("#divEditeReward").modal('hide');
                    getlist(_pageIndex);
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    /* 更改商场用户 */
    var mallUserCommit = function () {
        var id = $("#hidofflineid").val();
        //获取选择的商场用户
        var JoinMallUserIDList = [];
        if (List.MallUserIDList == "") {
            alert("请选择商场用户");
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

        if (JoinMallUserIDList.length == 0) {
            alert("请选择商场用户");
            return;
        }

        var postData = {
            id: id,
            joinMUIDList: JSON.stringify(JoinMallUserIDList)
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatCoupon/UpdateMallUser",
            success: function (res) {
                if (res.success) {
                    alert("修改成功");
                    $("#divMallUser").modal('hide');
                    List.MallUserIDList = "";
                    LoadMallUser(false, []);
                    getlist(_pageIndex);
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    /*  修改每人最多领取  */
    var ChangEPNumPost = function () {
        var numb = $("#ChangeEPNum").val();
        if (numb.trim() == "") {
            alert("每人最多领取必须不能小于0");
            return;
        }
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
            url: "/CatCoupon/UpdateEPCount",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    $("#divEPEditeReward").modal('hide');
                    getlist(_pageIndex);
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

    }

    /*  修改每人每天最多领取  */
    var ChangEPedNumPost = function () {
        var numb = $("#ChangeEPedNum").val();
        if (numb.trim() == "") {
            alert("每人每天最多领取必须不能小于0");
            return;
        }
        if ((Number(numb)) < 0) {
            alert("每人每天最多领取必须不能小于0");
            return;
        }
        if (numb.length > 9) {
            alert("每人每天最多领取数据长度不能大于9位");
            return;
        }
        if (Number(numb) > Number($("#td_EpMax2").html())) {
            alert("数量超过限制");
            return;
        }

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            id: $("#hidid").val(),
            epedCount: numb
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatCoupon/UpdateEPedCount",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    $("#divEPedEditeReward").modal('hide');
                    getlist(_pageIndex);
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

    }


    /*  修改每日最多发放  */
    var ChangEdMaxSendNumPost = function () {
        var numb = $("#ChangeEdMaxSendNum").val();
        if ((Number(numb)) < 0) {
            alert("每日最大发放数量必须不能小于0");
            return;
        }
        if (numb.length > 9) {
            alert("每日最大发放数量数据长度不能大于9位");
            return;
        }

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            id: $("#hidid").val(),
            edMaxSend: numb
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatCoupon/UpdateEDMaxSendCount",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    $("#divEdMaxSendEditeReward").modal('hide');
                    getlist(_pageIndex);
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

    }

    //处理url中传入的查询条件
    var searchForUrl = function () {
        var ruleNo = Tools.GetParam("ruleNo");
        if (ruleNo != null) {
            $("#s2id_txt_RuleNo").find(".select2-chosen").text(ruleNo);
            $("#txt_RuleNo").val(ruleNo);
        }
    }

    /* 初始数据 */
    var handForm = function () {

        //中传入的查询条件
        searchForUrl();

        /*修改剩余库存*/
        $("#btnConfirm").click(function () {
            ChangeNumPost();
        });

        /*修改每人最多领取*/
        $("#btnEPConfirm").click(function () {
            ChangEPNumPost();
        });

        /*修改每人每日最多领取*/
        $("#btnEPedConfirm").click(function () {
            ChangEPedNumPost();
        });

        /*修改每日最多发放*/
        $("#btnEdMaxSendConfirm").click(function () {
            ChangEdMaxSendNumPost();
        });

        /* 修改商场用户 */
        $("#btnCommit").click(function () {
            mallUserCommit();
        });

        // /* 修改商户 */
        // $("#btnShopCommit").click(function () {
        //     shopCommit();
        // });

        /* 查询 */
        $("#btnSearch").click(function () {
            getlist(1);
        });

        getlist(1);

        $("#btnOfflineExport").click(function () {
            catSendVoucherListExport();
        });

    }

    /* 导出 */
    var catSendVoucherListExport = function () {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: $("#mallID").val(),
            ruleNo: $("#txt_RuleNo").val(),
            ruleName: $("#txt_RuleName").val(),
            type: $("#selVer").val(),
            name: $("#txt_Name").val(),
            shopId: 0
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatCoupon/CatSendVoucherListExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divMsg2").html(res.mess);
                    $('#divShow').modal('show');
                } else {
                    $("#divMsg2").html(res.mess);
                    $('#divShow').modal('show');
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }
    /* 修改券领取限制 - 打开弹框 */
    var ModifyCouponReceiveLimit = function (id, isOpen, limitType, memberCardIds) {
        $("#hidid").val(id);
        var $cb = $("#chkIsOpenCouponReceiveLimit");
        // if (!$cb.data('bs.switch')) {
        //     $cb.bootstrapSwitch({
        //         onText: '<i class="icon-ok icon-white"></i>',
        //         offText: '<i class="icon-remove"></i>'
        //     });
        //     $cb.on('switchChange.bootstrapSwitch', function (e, state) {
        //         List.ToggleReceiveLimitSections();
        //     });
        // }
        $("#openCouponReceiveLimitSwitch").change(function () {
            List.ToggleReceiveLimitSections();
        });


        $('#openCouponReceiveLimitSwitch').bootstrapSwitch('setState', isOpen);
        $("#chkIsOpenCouponReceiveLimit").attr("checked", isOpen)
        if (isOpen) {
            $("#radioCouponReceiveSel").show();
        } else {
            $("#radioCouponReceiveSel").hide();
        }
        if (limitType == 2) {
            $("input:radio[name='CouponReceiveSel'][value='2']").prop("checked", true);
            // $("input:radio[name='CouponReceiveSel'][value='2']").click();
            $("#mallCardCheckboxDiv").show();
        } else {
            $("input:radio[name='CouponReceiveSel'][value='1']").prop("checked", true);
            // $("input:radio[name='CouponReceiveSel'][value='1']").click();
            $("#mallCardCheckboxDiv").hide();
        }
        $("input[name='MallCardTypes']").prop("checked", false);
        if (memberCardIds && memberCardIds.length > 0) {
            var idArr = memberCardIds.split(',');
            for (var i = 0; i < idArr.length; i++) {
                $("input[name='MallCardTypes'][value='" + idArr[i] + "']").prop("checked", true);
            }
        }
        $.uniform.update();
    };

    /* 修改券领取限制 - 切换显示 */
    var ToggleReceiveLimitSections = function () {
        if ($("#chkIsOpenCouponReceiveLimit").is(":checked")) {
            $("#radioCouponReceiveSel").show();
            if ($("input:radio[name='CouponReceiveSel']:checked").val() == "2") {
                $("#mallCardCheckboxDiv").show();
            } else {
                $("#mallCardCheckboxDiv").hide();
            }
        } else {
            $("#radioCouponReceiveSel").hide();
            $("#mallCardCheckboxDiv").hide();
        }
    };

    /* 修改券领取限制 - 提交 */
    var CouponReceiveLimitPost = function () {
        var id = $("#hidid").val();
        var isOpen = $("#chkIsOpenCouponReceiveLimit").is(":checked");
        var limitType = $("input:radio[name='CouponReceiveSel']:checked").val();
        var memberCardIds = "";
        if (isOpen && limitType == 2) {
            $("input[name='MallCardTypes']:checked").each(function () {
                memberCardIds += $(this).val() + ",";
            });
            if (memberCardIds == "") {
                alert("请选择会员卡类型");
                return;
            }
            memberCardIds = memberCardIds.substring(0, memberCardIds.length - 1);
        }
        if (!confirm("确定要保存吗?")) {
            return;
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            id: id,
            isOpen: isOpen,
            limitType: limitType ? limitType : 1,
            memberCardIds: memberCardIds
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatCoupon/UpdateCouponReceiveLimit",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    $("#divCouponReceiveLimitEdit").modal('hide');
                    $('body').removeClass('modal-open');
                    $('.modal-backdrop').remove();
                    getlist(_pageIndex);
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    // /* 修改商户 */
    // var UpdateShop = function (id, shopObj) {
    //     $("#hidid").val(id);
    //     List.ShopIDList = "";
    //     var str = '<select multiple="multiple" class="multi-select" id="dll_Shop" name="dll_Shop[]"></select><span id="span_Shop" class="help-block text-muted" style="color: red;"></span>';
    //     $("#divSelShop").html(str);
    //     if (shopObj && shopObj.id) {
    //         List.ShopIDList = shopObj.id + ",";
    //     }
    //     List.LoadShop(false, shopObj);
    //     $("#divShopEdit").show();
    // }

    // /* 加载商户信息 */
    // var LoadShop = function (isAsync, joinShopObj) {
    //     var PostData = {};
    //     PostData.mallID = $('#mallID').val();
    //     $.ajax({
    //         type: "Post",
    //         data: PostData,
    //         async: isAsync,
    //         url: "/Service/GetShopList/",
    //         success: function (res) {
    //             if (res.success) {
    //                 List.ShopList = res;
    //                 var html = "";
    //                 var selShopId = (joinShopObj && joinShopObj.id) ? joinShopObj.id.toString() : "";
    //                 $(List.ShopList.data).each(function (index2, item2) {
    //                     if (selShopId != "" && item2.ID.toString() == selShopId) {
    //                         html += "<option value='" + item2.ID + "' selected>" + item2.Name + "</option>";
    //                     } else {
    //                         html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
    //                     }
    //                 });
    //                 $("#dll_Shop").html(html);
    //                 $('#dll_Shop').multiSelect({
    //                     selectableOptgroup: true,
    //                     selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
    //                     selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
    //                     afterInit: function (ms) {
    //                         var that = this,
    //                             $selectableSearch = that.$selectableUl.prev(),
    //                             $selectionSearch = that.$selectionUl.prev(),
    //                             selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
    //                             selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

    //                         that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
    //                             .on('keydown', function (e) {
    //                                 if (e.which === 40) {
    //                                     that.$selectableUl.focus();
    //                                     return false;
    //                                 }
    //                             });

    //                         that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
    //                             .on('keydown', function (e) {
    //                                 if (e.which == 40) {
    //                                     that.$selectionUl.focus();
    //                                     return false;
    //                                 }
    //                             });
    //                     },
    //                     afterSelect: function (t) {
    //                         this.qs1.cache();
    //                         this.qs2.cache();
    //                         List.ShopIDList = addNewItem(List.ShopIDList, t);
    //                     },
    //                     afterDeselect: function (t) {
    //                         this.qs1.cache();
    //                         this.qs2.cache();
    //                         List.ShopIDList = deleteItems(List.ShopIDList, t);
    //                     }
    //                 });
    //             } else {
    //                 App.showTips("获取商户数据失败");
    //             }
    //         },
    //         error: function (res) {
    //             App.showTips("网络异常，获取商户数据失败");
    //         }
    //     });
    // }

    // /* 更改商户 */
    // var shopCommit = function () {
    //     var id = $("#hidid").val();
    //     if (List.ShopIDList == "") {
    //         alert("请选择商户");
    //         return;
    //     }
    //     var idArr = List.ShopIDList.substring(0, List.ShopIDList.length - 1).split(',');
    //     if (idArr.length > 1) {
    //         alert("商户发券只能选择一个商户");
    //         return;
    //     }
    //     if (!confirm("确定要保存吗?")) {
    //         return;
    //     }
    //     var JoinShopList = [];
    //     $(idArr).each(function (index, item) {
    //         var JoinShop = {};
    //         JoinShop.ID = item;
    //         $(List.ShopList.data).each(function (index1, item0) {
    //             if (item0.ID == item) {
    //                 JoinShop.Name = item0.Name;
    //                 JoinShop.Logo = item0.Logo;
    //             }
    //         });
    //         JoinShopList.push(JoinShop);
    //     });
    //     var pageContent = $('#divList');
    //     App.blockUI(pageContent, false);
    //     var postData = {
    //         id: id,
    //         joinShopList: JSON.stringify(JoinShopList)
    //     };
    //     $.ajax({
    //         type: "POST",
    //         data: postData,
    //         url: "/CatCoupon/UpdateShop",
    //         success: function (res) {
    //             App.unblockUI(pageContent);
    //             if (res != null && res.success) {
    //                 alert("修改成功");
    //                 $("#divShopEdit").modal('hide');
    //                 List.ShopIDList = "";
    //                 LoadShop(false, null);
    //                 getlist(_pageIndex);
    //             } else {
    //                 alert(res.mess);
    //             }
    //         },
    //         error: function (res) {
    //             App.unblockUI(pageContent);
    //         }
    //     });
    // }

    return {
        init: function () {
            initAutoCompleteForPage();
            handForm();
            window.PosiInt = PosiInt;
            window.pastInt = pastInt;
        },
        ModifyOverCount: ModifyOverCount,
        ChangeEPNum: ChangeEPNum,
        ChangeEPedNum: ChangeEPedNum,
        ChangeEdMaxSendNum: ChangeEdMaxSendNum,
        LoadMallUser: LoadMallUser,
        UpdateMallUser: UpdateMallUser,
        // LoadShop: LoadShop,
        // UpdateShop: UpdateShop,
        ModifyCouponReceiveLimit: ModifyCouponReceiveLimit,
        ToggleReceiveLimitSections: ToggleReceiveLimitSections,
        CouponReceiveLimitPost: CouponReceiveLimitPost,
        getlist: getlist
    };


    //完成券编号和券名称的自动补全,暂不考虑做更详细的封装
    function initAutoComplete(complete) {
        complete.input.select2({
            ajax: {
                url: complete.url,
                dataType: 'json',
                quietMillis: 250,
                delay: 250,
                type: "POST",
                data: function (params) {
                    complete.textChanged && complete.textChanged(params);
                    return complete.data(params);
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter the remote JSON data
                    //这边一个注意事项：data中必须含有id的字段
                    return { results: data.data };
                },
                cache: true
            },
            //escapeMarkup: function (markup) { return markup; }, // let our custom formatter work
            minimumInputLength: 0,
            initSelection: function (element, callback) {
                // the input tag has a value attribute preloaded that points to a preselected repository's id
                // this function resolves that id attribute to an object that select2 can render
                // using its formatResult renderer - that way the repository name is shown preselected
                var id = $(element).val();
            },
            formatResult: complete.formatResult,
            formatSelection: complete.formatSelection,
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) { return m; }, // we do not want to escape markup since we are displaying html in results
        });
    };
    //为当前页面初始化自动补全事件
    function initAutoCompleteForPage() {
        //初始化券编号
        initAutoComplete({
            input: $("#txt_RuleNo"),
            url: "/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID')
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (typeof (repo.ruleno) == 'undefined' || !repo.ruleno || repo.ruleno == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.ruleno;
                }
                var markup = repo.ruleno + "[" + repo.name + "]";;
                return markup;
            },
            formatSelection: function (repo) {
                $("#txt_RuleNo").val(repo.ruleno);
                if (repo.id != "-1") {
                    $("#s2id_txt_RuleName").find(".select2-chosen").text(repo.name);
                    $("#txt_RuleName").val(repo.name);
                } else {
                    $("#s2id_txt_RuleName").find(".select2-chosen").text("");
                    $("#txt_RuleName").val("");
                }
                return repo.ruleno;
            }
        });

        //初始化券名称
        initAutoComplete({
            input: $("#txt_RuleName"),
            url: "/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID')
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (typeof (repo.name) == 'undefined' || !repo.name || repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name + "[" + repo.ruleno + "]";
                return markup;
            },
            formatSelection: function (repo) {
                $("#txt_RuleName").val(repo.name);
                if (repo.id != "-1") {
                    $("#s2id_txt_RuleNo").find(".select2-chosen").text(repo.ruleno);
                    $("#txt_RuleNo").val(repo.ruleno);
                } else {
                    $("#s2id_txt_RuleNo").find(".select2-chosen").text("");
                    $("#txt_RuleNo").val("");

                }
                return repo.name;
            }
        });

        //初始化发券方名称
        initAutoComplete({
            input: $("#txt_Name"),
            url: "/Service/AutoCompleteShopName",
            data: function (params) {
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID')
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (typeof (repo.name) == 'undefined' || !repo.name || repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name;
                return markup;
            },
            formatSelection: function (repo) {
                $("#txt_Name").val(repo.name);
                return repo.name;
            }
        });

    }

}();