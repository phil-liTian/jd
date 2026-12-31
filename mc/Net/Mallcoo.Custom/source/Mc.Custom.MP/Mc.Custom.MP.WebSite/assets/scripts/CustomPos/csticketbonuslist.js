var List = function () {
    let UnionNo = 0;
    let id = 0;
    let arryData = [];
    let UnionGift = [], selectActivity = []
    let giftResult=[]
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "cardno=" + $('#CardNo').val().trim();
        rqData += "&mobile=" + $('#Mobile').val().trim();
        rqData += "&status=" + $('#Status').val();
        rqData += "&verifyErrCode=" + $('#VerifyErrCode').val();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&Giftdetails=" + $('#Giftdetails').val();
        rqData += "&ActivityName=" + $('#ActivityName').val();
        rqData += "&UnionNo=" + $("#UnionNo").val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/CustomPos/CsTicketBonusListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }
    var ShowGiftExchangeRemarks = function (GiftExchangeRemarks, id) {
        $("#txtGiftExchangeRemarks").val(GiftExchangeRemarks)
        $("#txtGiftExchangeRemarks").data("id", id);
        $('#GiftExchangeRemarks').modal('show');
    }

    var Redeemgifts = function (Id, UnionNo1, MallID, equalsPosNo) {
        loadarryData(function () {
            $('#Redeemgifts').modal()
            UnionNo = UnionNo1;
            mallId = MallID;
            id = Id
            if (equalsPosNo) {
                $("#equalsPosNo").show();
            }
            else {
                $("#equalsPosNo").hide();
            }
            $.ajax({
                type: "POST",
                data: { MallID: $("#MallID").val() },
                url: "/CustomPos/ITCGiftUnionActivities",
                success: function (res1) {
                    if (res1.Success) {
                        UnionGift = res1.Data
                    }
                },
                error: function (res) {
                }
            });
        })
    }

    function loadGiftOrActivity(type) {
        loadarryData(function (res) {
            giftResult = res.giftResult
            $("#GeneralTable tbody tr").remove()
            $(".GeneralType").val(type)
            let html = "";
            res.result.filter(function (x) { return x.Type == type}).forEach(item => {
                html += "<tr>"
                html += "<td class='ItemID'>" + item.ID + "</td >"
                html += "<td class='ItemName'> " + item.Name + "</td>"
                html += "<td  class='GiftUnionActivity'><input type='hidden' name='GiftUnionActivity' style='width:100%' class='form-control select2 txtGiftUnionActivity'></td>"
                html += "<td  class='gift-standard'><input type='hidden' name='gift-standard' style='width:100%' class='form-control select2 txt-gift-standard'></td>"
                html += "<td>"
                html += "<a href='javascript:void(0);' class='btn default btn-xs black' onclick='List.GeneralDel(this)'><i class='icon-remove'></i>删除 </a>"
                html += "<a href='javascript:void(0);' class='btn default btn-xs black' onclick='List.GeneralSave(this)'><i class='icon-ok'></i>保存 </a>"
                html += "<input type='hidden' class='CreateTime' value='" + item.CreateTime + "'>"
                html += "<input type='hidden' class='CreatorID' value='" + item.CreatorID + "'>"
                html += "<input type='hidden' class='Creator' value='" + item.Creator + "'>"
                html += "</td >"
                html += "</tr> "
            });
            $("#GeneralTable tbody").append(html);
            if (type != 0) {
                $(".GiftUnionActivity").hide()
                $(".gift-standard").show()
                $.each($(".txt-gift-standard"), function (index, ele) {
                    let giftstandard = res.result.find(x => x.ID == $(ele).parents("tr").find(".ItemID").text()).giftstandard
                    $(ele).select2({
                        placeholder: "请选择礼品",
                        tags: function () {
                            let temp = []
                            giftResult.forEach(item => {
                                let k = { "id": item.ID, "text": item.Name, count:"0" }
                                if (giftstandard) {
                                    let temp = giftstandard.find(x => x.giftId == item.ID)
                                    if (temp) {
                                        k.count = temp.count
                                    }
                                }
                                temp.push(k)
                            })
                            $(ele).data("count", temp)
                            return temp
                        },
                        formatSelection: function (shop) {
                            return `${shop.text}(${shop.count ? shop.count:'0'})`;
                        }
                    });
                    let giftId = []
                    if (giftstandard) {
                        giftId = res.result.find(x => x.ID == $(ele).parents("tr").find(".ItemID").text()).giftstandard.map(x => x.giftId)
                    }
                    $(ele).val(giftId).trigger('change')
                })
                $(".txt-gift-standard").on("change", gift_change)
            }
            else {
                $(".GiftUnionActivity").show()
                $(".gift-standard").hide()
                    $.ajax({
                        type: "POST",
                        data: { MallID: $("#MallID").val() },
                        url: "/CustomPos/ITCGiftUnionActivities",
                        success: function (res1) {
                            $(".txtGiftUnionActivity").select2({
                                placeholder: "请选择礼品",
                                tags: function () {
                                    let temp = []
                                    res.result.filter(function (item) { return item.Type == 1 }).forEach(item => {
                                        temp.push({ "id": item.ID, "text": item.Name })
                                    })
                                    return temp
                                },
                                formatSelection: function (shop) {
                                    return shop.text;
                                }
                            });
                            $.each($(".txtGiftUnionActivity"), function (index, ele) {
                                res1.Data.forEach(item => {
                                    if ($(ele).parents("tr").find(".ItemID").text() == item.ActivityId) {
                                        item.GiftId = item.GiftId.filter(function (k) {
                                            return res.result.filter(function (item) { return item.Type == 1 && item.ID == k }).length > 0
                                        })
                                        $(ele).val(item.GiftId).trigger('change')
                                    }
                                })
                            })
                        },
                        error: function (res) {
                        }
                    });
            }
        })
    }

    function GeneralDel(_this) {
        if ($(_this).parents("tr").find("td.ItemID").text().trim() != "") {
            $.ajax({
                type: "POST",
                data: { id: $(_this).parents("tr").find("td.ItemID").text() },
                url: "/CustomPos/DelGiftOrActivity",
                success: function (res) {
                    if (res.success == true) {
                        loadGiftOrActivity($(".GeneralType").val())
                    }
                },
                error: function (res) {
                }
            });
        } else {
            $(_this).parents("tr").remove()
        }

    }

    function GeneralSave(_this) {
        let tr = $(_this).parents("tr")
        let ItemName = tr.find("td.ItemName input").val()
        if (!ItemName) {
            ItemName = tr.find("td.ItemName").text()
        }
        if (!ItemName) {
            App.showTips('礼品名称不能为空');
            return
        }
        let Id = tr.find("td.ItemID").text()
        let GiftUnionActivity = tr.find(".txtGiftUnionActivity").select2("val")
        let CreateTime = tr.find(".CreateTime").val()
        let CreatorID = tr.find(".CreatorID").val()
        let Creator = tr.find(".Creator").val()
        let type = $(".GeneralType").val();
        let giftstandard = []
        if (type == 1) {
            tr.find(".txt-gift-standard").select2("val").forEach(x => {                
                giftstandard.push({ giftId: x, giftName: giftResult.find(k => k.ID == x).Name, count: tr.find(".txt-gift-standard:eq(1)").data("count").find(k => k.id == x).count })
            });
        }
        let data = {
            type: type,
            MallID: $("#MallID").val(),
            Name: ItemName,
            Id: Id,
            GiftUnionActivity: type ==0 ? GiftUnionActivity : [],
            CreateTime: CreateTime,
            CreatorID: CreatorID,
            Creator: Creator,
            giftstandard: giftstandard
        }
        $.ajax({
            type: "POST",
            data: data,
            url: "/CustomPos/SaveGiftOrActivity",
            success: function (res) {
                if (res.success == true) {
                    loadGiftOrActivity($(".GeneralType").val())
                }
            },
            error: function (res) {
                console.info(res)
            }
        });
    }

    function loadarryData(fun) {
        $.ajax({
            type: "POST",
            data: { MallID: $("#MallID").val() },
            url: "/CustomPos/ListGiftOrActivity",
            success: function (res) {
                if (res.success == true && res.result != null && res.result.length > 0) {
                    arryData = res.result
                    if (fun) {
                        fun(res)
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    function gift_change(e) {
        if (e.added) {
            let count = 0
            while (true) {
                count = prompt("请输入赠送礼品数:", "1");
                if (isNaN(Number(count)) || Number(count)<=0) {
                    continue
                }
                break;
            }
            $(e.currentTarget).select2({
                tags: function () {
                    let temp = []
                    giftResult.forEach(item => {
                        let tempd = { "id": item.ID, "text": item.Name }
                        if (e.added.id == item.ID) {
                            tempd.count = count
                        } else {
                            if ($(e.currentTarget).data("count") && $(e.currentTarget).data("count").find(x => x.id == item.ID)) {
                                tempd.count = $(e.currentTarget).data("count").find(x => x.id == item.ID).count
                            }
                        }
                        temp.push(tempd)
                    })
                    $(e.currentTarget).data("count", temp)
                    return temp
                },
                formatSelection: function (shop) {
                    return `${shop.text}(${shop.count})`;
                }
            })
        }
    }

    var handleForm = function () {

        $("#btnGiftExchangeRemarks").click(function () {
            $.ajax({
                type: "POST",
                data: { id: $("#txtGiftExchangeRemarks").data("id"), GiftExchangeRemark: $("#txtGiftExchangeRemarks").val().trim() },
                url: "/CustomPos/EditGiftExchangeRemark",
                success: function (res) {
                    if (res.Success) {
                        App.showTips('处理成功!');
                        setTimeout(() => {
                            $('#GiftExchangeRemarks').modal("hide")
                            searchData()
                        }, 1000)
                    } else {
                        App.showTips(res.msg);
                    }
                },
                error: function (res) {
                    $("#btnRedeemgifts").attr("disabled", false);
                    App.showTips('处理失败，请重试!');
                }
            });
        })

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        // 录入时间默认值：结束时间为今天，开始时间为一年前
        var formatDate = function (d) {
            var month = d.getMonth() + 1;
            var day = d.getDate();
            return d.getFullYear() + '-' + (month < 10 ? '0' + month : month) + '-' + (day < 10 ? '0' + day : day);
        };
        var nowDate = new Date();
        var oneYearAgo = new Date(nowDate.getFullYear() - 1, nowDate.getMonth(), nowDate.getDate());
        if ($('#ApplyTimeStart').val() == '') {
            $('#ApplyTimeStart').val(formatDate(oneYearAgo));
        }
        if ($('#ApplyTimeEnd').val() == '') {
            $('#ApplyTimeEnd').val(formatDate(nowDate));
        }

        $('#btnSearch').click(function () {
            searchData();
        });

        $("#Status").change(function () {
            if ($(this).children('option:selected').val() == "-2") {
                $(this).addClass("col-md-5");
                $("#VerifyErrCode").addClass("col-md-5").attr("style", "margin-left:10px");
                $("#VerifyErrCode").show();

            } else {
                $("#VerifyErrCode").hide();
                $("#VerifyErrCode").find("option").eq(0).attr("selected", true);
                $(this).removeClass("col-md-5");
            }
        });


        $(".download").click(function () {
            var rqData = "cardno=" + $('#CardNo').val().trim();
            rqData += "&mobile=" + $('#Mobile').val().trim();
            rqData += "&status=" + $('#Status').val();
            rqData += "&verifyErrCode=" + $('#VerifyErrCode').val();
            rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
            rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
            rqData += "&Giftdetails=" + $('#Giftdetails').val();
            rqData += "&ActivityName=" + $('#ActivityName').val();
            rqData += "&UnionNo=" + $("#UnionNo").val();
            rqData += "&mallId=" + $('#MallID').val();
            window.open("/CustomPos/DownLoad?" + rqData, "_blank ")
        });

        //兑换礼品
        $("#btnSaveRedeemgifts").click(function () {
            let Giftdetails = $("#txtRedeemgifts").val();
            let giftIds = $("#txtRedeemgifts").select2("val");
            let mallId = $("#MallID").val();
            let ActivityName = selectActivity.map(x => x.text.trim()).join(",")

            if (ActivityName.trim() == "") {
                App.showTips('请选择活动');
                return;
            }
            if (Giftdetails.trim() == "") {
                App.showTips('请选择礼品信息');
                return;
            }
            if (!UnionNo && !id) {
                App.showTips('未选择小票！');
                return;
            }
            if (!mallId) {
                App.showTips('商场id不能为空！');
                return;
            }
            $("#btnRedeemgifts").attr("disabled", true);
            
            $.ajax({
                type: "POST",
                data: { id: id, UnionNo: UnionNo, Giftdetails: Giftdetails, mallId: mallId, ActivityName: ActivityName, giftIds: arryData.filter(x => giftIds.indexOf(x.ID) != -1).map(x => { return { "id": x.ID, "count": x.count } }), ActivityIds: selectActivity.map(x => x.id) },
                url: "/CustomPos/RedeemGifts",
                success: function (res) {
                    if (res.success) {
                        App.showTips('处理成功!');
                        setTimeout(() => {
                            window.location.reload();
                        }, 1000)
                    } else {
                        App.showTips(res.msg);
                    }
                },
                error: function (res) {
                    $("#btnRedeemgifts").attr("disabled", false);
                    App.showTips('处理失败，请重试!');
                }
            });
        });

        $(".GeneralTabActivity").click(function () {
            $("#GeneralTabLabel").text("添加活动");
            $("#GeneralTabCol").text("活动名称");
            loadGiftOrActivity(0)
            $('#GeneralTab').modal('show');
        });

        $(".GeneralTabGift").click(function () {
            $("#GeneralTabLabel").text("添加礼品");
            $("#GeneralTabCol").text("礼品名称");
            loadGiftOrActivity(1)
            $('#GeneralTab').modal('show');
        });

        $(".GeneralAdd").click(function () {
            var html = $("<tr>" +
                "<td class='ItemID'> </td >" +
                "<td class='ItemName'><input type='text' class='form-control input-inline'></td>" +
                "<td  class='GiftUnionActivity'><input style='width:100%' type='hidden' name='GiftUnionActivity' class='form-control select2 txtGiftUnionActivity'></td>" +
                "<td  class='gift-standard'><input name='gift-standard' style='width:100%' class='form-control select2 txt-gift-standard'></td>" +
                "<td>" +
                "<a href='javascript:void(0);' class='btn default btn-xs black' onclick='List.GeneralDel(this)'><i class='icon-remove'></i>删除 </a>" +
                "<a href='javascript:void(0);' class='btn default btn-xs black' onclick='List.GeneralSave(this)'><i class='icon-ok'></i>保存 </a>" +
                "</td>" +
                "</tr >");
            if ($(".GeneralType").val() != 0) {
                html.find(".GiftUnionActivity").hide()
                html.find(".txt-gift-standard").select2({
                    placeholder: "请选择礼品",
                    tags: function () {
                        let temp = []
                        giftResult.forEach(item => {
                            temp.push({ "id": item.ID, "text": item.Name })
                        })
                        return temp
                    },
                    formatSelection: function (shop) {
                        return `${shop.text}(${shop.count})`;
                    }
                });
                html.find(".txt-gift-standard").on("change", gift_change)
            } else {
                html.find(".gift-standard").hide()
                html.find(".txtGiftUnionActivity").select2({
                    placeholder: "请选择礼品",
                    tags: function () {
                        let temp = []
                        arryData.filter(function (item) { return item.Type == 1 }).forEach(item => {
                            temp.push({ "id": item.ID, "text": item.Name })
                        })
                        return temp
                    },
                    formatSelection: function (shop) {
                        return shop.text;
                    }
                })
            }
            $("#GeneralTable tbody").append(html);
        });

        $('#Redeemgifts').on('show.bs.modal', function () {
            $("#txtActivity").select2("val", "");
            $("#txtRedeemgifts").select2("val", "");
            $("#remark").val("")
        });

        $("#txtActivity").select2({
            placeholder: "请选择活动",
            tags: function () {
                let temp = []
                arryData.filter(function (item) { return item.Type == 0 }).forEach(item => {
                    temp.push({ id: item.ID, text: item.Name })
                })
                return temp
            },
            formatSelection: function (shop) {
                return shop.text;
            }
        });

        $('#txtActivity').on("change", function (e) {
            if (e.added) {
                selectActivity.push(e.added)
            } else if (e.removed) {
                selectActivity.forEach((x, index) => {
                    if (x.id == e.removed.id) {
                        delete selectActivity[index]
                    }
                })
            }
            $("#txtRedeemgifts").select2("val", "");
        });

        $("#txtRedeemgifts").select2({
            placeholder: "请选择礼品",
            tags: function () {
                let tempUnionGift = []
                $("#txtActivity").select2("val").forEach(x => {
                    UnionGift.forEach(k => {
                        if (k.ActivityId == x) {
                            k.GiftId.forEach(j => {
                                tempUnionGift.push(j)
                            })
                        }
                    })
                })
                let temp = []
                arryData.filter(function (item) {
                    return (item.Type == 1 && tempUnionGift.indexOf(item.ID) >= 0)
                }).forEach(item => {
                    if ($("#txtRedeemgifts").val().indexOf(item.Name.trim()) == -1) {
                        //temp.push(item.Name.trim())
                        temp.push({ "id": item.ID, "text": item.Name })
                    }
                })
                return temp
            },
            formatSelection: function (shop) {
                return shop.text;
            }
        });
        $("#txtRedeemgifts").on("change", function (e) {
            if (e.added) {
                let count = 0
                while (true) {
                    count = prompt("请输入赠送礼品数:", "1");
                    if (isNaN(Number(count)) || Number(count) <= 0) {
                        continue
                    }
                    break;
                }
                $(e.currentTarget).select2({
                    tags: function () {
                        let tempUnionGift = []
                        $("#txtActivity").select2("val").forEach(x => {
                            UnionGift.forEach(k => {
                                if (k.ActivityId == x) {
                                    k.GiftId.forEach(j => {
                                        tempUnionGift.push(j)
                                    })
                                }
                            })
                        })
                        let temp = []
                        arryData.filter(function (item) {
                            return (item.Type == 1 && tempUnionGift.indexOf(item.ID) >= 0)
                        }).
                            forEach(item => {
                                if ($("#txtRedeemgifts").val().indexOf(item.Name.trim()) == -1) {
                                    if (e.added.id == item.ID) {
                                        item.count=count
                                    }
                                let d = { "id": item.ID, "text": item.Name,"count": item.count }
                                temp.push(d)
                            }
                        })
                        temp.find(x => x.id == e.added.id).count = count
                        return temp
                    },
                    formatSelection: function (shop) {
                        return `${shop.text}【${shop.count}】`;
                    }
                })
            }
        })

        $(".giftAdd").click(function () {
            let html = `<tr class='add'><td></td>`
                + `<td></td>`
                + `<td><input style='width:100%' class='form-control select2 Activity'></td>`
                + `<td><input style='width:100%' class='form-control select2 Gift'></td>`
                + `<td><input style='width:100%' class='form-control orderNo'></td>`
                + `<td><input style='width:100%' class='form-control Count'></td>`
                + `<td><a href="javascript:void(0);" class="btn default btn-xs black delrow"><i class="icon-ok"></i>删除 </a></td></tr>`
            html = $(html)
            initActivitySelevt(html)
            $('#dialog_GiftDetails').find("tbody").append(html);
        });
        $("#btnGiftok").click(function () {
            let id = $('#dialog_GiftDetails .gift-id').val()
            var gift = []
            let hasErr = false

            $.each($('#dialog_GiftDetails').find("tbody tr"), (index, ele) => {
                let d = {}
                if ($(ele).hasClass("add")) {
                    d = {
                        "Success": true,
                        "userChange": true,
                        "userAdd": true,
                        "GiftId": 0,
                        "GiftName": "手动录入",
                        "Count": $(ele).find("td:eq(-2) input").val(),
                        "OrderNo": $(ele).find("td:eq(-3) input").val(),
                        "msg": null
                    }
                    if (!$(ele).find(".Activity:eq(1)").val()) {
                        App.showTips(`请完善第${index + 1}行的活动`);
                        hasErr = true
                        return false
                    }
                    if (!$(ele).find(".Gift:eq(1)").val()) {
                        App.showTips(`请完善第${index + 1}行的礼品`);
                        hasErr = true
                        return false
                    }
                    if (!d.Count) {
                        App.showTips(`请完善第${index + 1}行的礼物数量`);
                        hasErr = true
                        return false
                    }
                    if (!d.OrderNo) {
                        App.showTips(`请完善第${index + 1}行的礼物订单号`);
                        hasErr = true
                        return false
                    }
                    d.Activitie = { "id": $(ele).find(".Activity:eq(1)").val(), "name": arryData.find(x => x.ID == $(ele).find(".Activity:eq(1)").val()).Name.trim() };
                    d.CustomGiftName = $(ele).find(".Gift:eq(1)").val().trim();

                }
                else {
                    d = JSON.parse(decodeURIComponent($(ele).data("d")).replace(/&apos;/g, "'").replace(/&quot;/g, '"'))
                    if (!d.Success || d.userChange) {
                        d.Count = $(ele).find("td:eq(-2) input").val();
                        d.OrderNo = $(ele).find("td:eq(-3) input").val();
                        if (d.OrderNo) {
                            if (!$(ele).find(".Activity:eq(1)").val() && !d.userChange) {
                                App.showTips(`请完善第${index+1}行的活动`);
                                hasErr=true
                                return false
                            }
                            if (!$(ele).find(".Gift:eq(1)").val() && !d.userChange) {
                                App.showTips(`请完善第${index + 1}行的礼品`);
                                hasErr = true
                                return false
                            }
                            if (!d.Count) {
                                App.showTips(`请完善第${index + 1}行的礼物数量`);
                                hasErr = true
                                return false
                            }
                            if (!d.Success) {
                                d.Activitie = { "id": $(ele).find(".Activity:eq(1)").val(), "name": arryData.find(x => x.ID == $(ele).find(".Activity:eq(1)").val()).Name.trim() };
                                d.CustomGiftName = $(ele).find(".Gift:eq(1)").val().trim();
                            }
                        }
                    }
                }
                gift.push(d)
            })
            if (hasErr) {
                return
            }
            $.ajax({
                type: "POST",
                data: { id: id, giftRecords: gift },
                url: "/CustomPos/saveGiftRecord",
                success: function (res) {
                    if (res.success) {
                        App.showTips('处理成功!');
                        setTimeout(() => {
                            window.location.reload();
                        }, 1000)
                    } else {
                        App.showTips(res.msg);
                    }
                },
                error: function (res) {
                    App.showTips('处理失败，请重试!');
                }
            });
        })
    }
    function GiftDetails(_this) {
        loadarryData(function (res) {
            $('#dialog_GiftDetails').modal()
            $('#dialog_GiftDetails .gift-id').val($(_this).data("id"))
            let html = "";
            for (k of $(_this).data("gift")) {
                html += `<tr data-d='${encodeURIComponent(JSON.stringify(k)).replace(/'/g, "&apos;").replace(/"/g, "&quot;") }'><td>${k.GiftName}(${k.GiftId})</td>`
                    + `<td>${k.Success ? '成功' : '失败(' + k.msg + ')'}</td>`
                    + ((k.Success ) ? `<td>${k.Activitie.name}(${k.Activitie.id})</td>` : `<td><input value='${k.Activitie.id}' style='width:100%' class='form-control select2 Activity'></td>`)
                    + ((k.Success ) ? `<td>${k.CustomGiftName}</td>` : `<td><input value='${k.CustomGiftName}' style='width:100%' class='form-control select2 Gift'></td>`)
                    + ((k.Success && !k.userChange) ? `<td>${k.OrderNo}</td>` : `<td><input value='${k.OrderNo ? k.OrderNo:''}' style='width:100%' class='form-control orderNo'></td>`)
                    + ((k.Success && !k.userChange) ? `<td>${k.Count}</td>` : `<td><input value='${k.Count}' style='width:100%' class='form-control Count'></td>`
                        + `<td>${k.userAdd ? '<a href="javascript:void(0);" class="btn default btn-xs black delrow"><i class="icon-ok"></i>删除 </a>' : ''}</td></tr>`)
            }
            html = $(html)

            initActivitySelevt(html)
            html.find(".Activity").trigger('change')
            html.find(".Gift").trigger('change')
            $('#dialog_GiftDetails').find("tbody").html(html)
        })
    }
    function initActivitySelevt(ele, eleVal) {
        ele.find(".Activity").select2({
            maximumSelectionSize: 1,
            placeholder: "请选择活动",
            tags: function () {
                let temp = []
                arryData.filter(function (item) { return item.Type == 0 }).forEach(item => {
                    temp.push({ "id": item.ID, "text": item.Name })
                })
                return temp
            },
            formatSelection: function (shop) {
                return shop.text;
            }
        });

        ele.find(".Activity").on("change", function (e) {
                $.ajax({
                    type: "POST",
                    data: { MallID: $("#MallID").val() },
                    url: "/CustomPos/ITCGiftUnionActivities",
                    success: function (res1) {
                        if (res1.Success) {
                            let g = res1.Data.find(x => $(e.currentTarget).val() == x.ActivityId)
                            let tags = []
                            if (g) {
                                arryData.filter(function (item) { return item.Type == 1 && g.GiftId.indexOf(item.ID) != -1 }).forEach(item => {
                                    tags.push(item.Name)
                                })
                            }
                            $(e.currentTarget).parents("tr").find(".Gift").select2({
                                maximumSelectionSize: 1,
                                placeholder: "请选择礼品",
                                tags: tags,
                                formatSelection: function (shop) {
                                    return shop.text;
                                }
                            })
                        }
                    },
                    error: function (res) {
                    }
                });
        })
        ele.find(".delrow").click(function (e) {
            $(e.target).parents("tr").remove()
        })

    }

    //查看订单日志
    var showRecordListLog = function (obj) {
        var param = {
            mallId: obj.MallID,
            id: obj.ID
        };
        $.ajax({
            type: "POST",
            data: param,
            url: "/CustomPos/CsTicketBonusListLogView",
            success: function (res) {
                if (res != null && res != "") {
                    $("#RecordLog").html(res);
                    $('#divRecordLog').modal('show');
                }
            },
            error: function (res) {
            }
        });


    }
    return {
        init: function () {
            handleForm();
            searchData();
            window.Redeemgifts = Redeemgifts;
        },
        GeneralSave: GeneralSave,
        GeneralDel: GeneralDel,
        searchData: searchData,
        GiftDetails: GiftDetails,
        ShowGiftExchangeRemarks: ShowGiftExchangeRemarks,
        showRecordListLog: showRecordListLog
    };
}();