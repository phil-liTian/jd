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
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: Menu.mallID,
            ruleNo: $("#txt_RuleNo").val(),
            ruleName: $("#txt_RuleName").val(),
            type: $("#selVer").val(),
            name: $("#txt_Name").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize,
            ShopId: 0//后台查询默认是查询项目的数据
        }
        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/catcoupon/CatCoupon/ListView",
            success: function (res) {
                var container = document.getElementById('divListView');
                var template = document.getElementById('catcoupon-listview-template').innerHTML;
                if(res && res.Data) {
                    container.innerHTML = nunjucks.renderString(template, {
                        list: res.Data.List,
                        pager: '',
                        isEdit: checkPermission(['cv_CatSendVoucherEdit']),
                        isExport: checkPermission(['cv_CatSendVoucherExport']),
                        isSendCoupon: checkPermission(['cv_SendVoucherRecord']),
                        isQrCode: checkPermission(['cv_QrCodeDays']),
                        cv_OperationRecord: checkPermission(['cv_OperationRecord']),
                        catPutList: res.Data.CatPutList,
                        putList: res.Data.PutList,
                        ruleList: res.Data.RuleList,
                        memberCardList: res.Data.MemberCardList,
                        sitePath: Menu.sitePath
                    });
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: 10,
                        totalPageCount: res.Data.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.getList({0})"
                    });
                    $('.cvr-tooltip').tooltip();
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

    /* 修改项目用户 */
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

    /*  加载项目用户信息 */
    var LoadMallUser = function (isAsync, JoinMallUserList) {
        //判断是否已经加载过商户数据
        var PostData = {};
        PostData.mallID = Menu.mallID;
        $.ajax({
            type: "Post",
            data: PostData,
            async: isAsync,//同步
            url: "/api/catcoupon/Service/GetMallUserList/",
            success: function (res) {
                //判断是否获取成功
                if (res.Code == 1) {
                    var html = "";
                    //是否选中
                    var isCheck = false;
                    List.MallUserList = res;
                    //循环组装数据
                    //$(Edit.MallUserList.data2).each(function (index, item) {
                    html += "<optgroup label='" + Menu.mallID + "' text='项目'>";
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
                    App.showTips("获取项目用户数据失败");
                }
            },
            error: function (res) {
                App.showTips("网络异常，获取项目用户数据失败");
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
            url: "/api/catcoupon/CatCoupon/UpdatePut",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.Code == 1) {
                    $("#divEditeReward").modal('hide');
                    getList(_pageIndex);
                } else {
                    alert(res.mess);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    /* 更改项目用户 */
    var mallUserCommit = function () {
        var id = $("#hidofflineid").val();
        //获取选择的项目用户
        var JoinMallUserIDList = [];
        if (List.MallUserIDList == "") {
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

        if (JoinMallUserIDList.length == 0) {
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
            url: "/api/catcoupon/CatCoupon/UpdateMallUser",
            success: function (res) {
                if (res.Code == 1) {
                    alert("修改成功");
                    $("#divMallUser").modal('hide');
                    List.MallUserIDList = "";
                    LoadMallUser(false, []);
                    getList(_pageIndex);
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
            url: "/api/catcoupon/CatCoupon/UpdateEPCount",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.Code == 1) {
                    $("#divEPEditeReward").modal('hide');
                    getList(_pageIndex);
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
            url: "/api/catcoupon/CatCoupon/UpdateEPedCount",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.Code == 1) {
                    $("#divEPedEditeReward").modal('hide');
                    getList(_pageIndex);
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
            url: "/api/catcoupon/CatCoupon/UpdateEDMaxSendCount",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.Code == 1) {
                    $("#divEdMaxSendEditeReward").modal('hide');
                    getList(_pageIndex);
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

        /* 修改项目用户 */
        $("#btnCommit").click(function () {
            mallUserCommit();
        });

        /* 查询 */
        $("#btnSearch").click(function () {
            getList(1);
        });

        getList(1);

        $("#btnOfflineExport").click(function () {
            catSendVoucherListExport();
        });

    }

    /* 导出 */
    var catSendVoucherListExport = function () {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: Menu.mallID,
            ruleNo: $("#txt_RuleNo").val(),
            ruleName: $("#txt_RuleName").val(),
            type: $("#selVer").val(),
            name: $("#txt_Name").val(),
            shopId: 0
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/catcoupon/CatCoupon/CatSendVoucherListExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.Code == 1) {
                    $("#divMsg2").html(res.Message);
                    $('#divShow').modal('show');
                } else {
                    $("#divMsg2").html(res.Message);
                    $('#divShow').modal('show');
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }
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
        getList: getList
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
            url: "/api/coupon/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Menu.mallID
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
            url: "/api/coupon/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Menu.mallID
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
            url: "/api/catcoupon/Service/AutoCompleteShopName",
            data: function (params) {
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Menu.mallID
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