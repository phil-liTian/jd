var List = function () {
    let initControll = function (Groups) {
        let LoadGuid = undefined;
        let SearchGuid = undefined;
        $(".Load").click(function () {
            if ($('#LoadgroupId').val().trim() == "" && $('#LoadmallId').val().trim() == "") {
                App.showTips('请输入集团ID或商场ID');
                return false;
            }
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            var rqData = "&groupId=" + $('#LoadgroupId').val();
            rqData += "&Loadmallid=" + $('#LoadmallId').val();
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/SetMallCityPinyin/Load",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (!res.success) {
                        App.showTips(res.msg);
                    }
                    $("#SearchgroupId").select2("val", $('#LoadgroupId').val());
                    SearchData();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        });

        $(".searchButton").click(function () {
            SearchData();
        });

        $(".SaveBatchButton").click(function () {
            let postdata = []
            let trs = $("#list table tbody tr");
            for (let i = 0; i < trs.length; i++) {
                let data = {
                    ID: $(trs[i]).find("a").attr("trid"),
                    groupId: $(trs[i]).find("a").attr("groupid"),
                    MallID: $(trs[i]).find("a").attr("mallid"),
                    CreateTime: $(trs[i]).find("a").attr("createtime"),
                    Creator: $(trs[i]).find("a").attr("Creator"),
                    CreatorID: $(trs[i]).find("a").attr("CreatorID"),
                    PinYin: $(trs[i]).find("input").val()
                };
                postdata.push(data);
            }
            SaveData(postdata)
        })

        $(".UpBatchButton").click(function () {
            BatchChangeStatus(1)
        });

        $(".DownBatchButton").click(function () {
            BatchChangeStatus(2)
        });

        $("#LoadgroupId").select2({
            placeholder: "请选择集团",
            tags: function () {
                let temp = []
                Groups.GroupList.forEach(item => {
                    temp.push({ id: item.GroupID, text: "【" + item.GroupID + "】" + item.GroupName})
                })
                return temp
            },
            maximumSelectionSize: 1,
            formatSelection: function (shop) {
                return shop.text;
            }, 
            formatSelectionTooBig: function (e) {
                return "最多只能选择" + e + " 项"
            }
        });
        $("#LoadgroupId").on("change", function (e) {
            LoadGuid = e.val
            if (LoadGuid.length == 0) {
                $("#LoadmallId").select2("val", ""); 
            }
        });
        $("#LoadmallId").select2({
            placeholder: "请选择集团",
            tags: function () {
                let temp = []
                if (LoadGuid && LoadGuid.length == 1) {
                    Groups.GroupList.filter(function (item) { return item.GroupID == LoadGuid[0] }).forEach(item => {
                        item.GroupMallList.forEach(x => {
                            temp.push({ id: x.MallID, text: "【" + x.MallID + "】" + x.MallName })
                        });
                    })
                } else {
                    Groups.GroupList.forEach(item => {
                        item.GroupMallList.forEach(x => {
                            temp.push({ id: x.MallID, text: "【" + x.MallID + "】" + x.MallName })
                        });
                    })
                }
                return temp
            },
            maximumSelectionSize: 1,
            formatSelection: function (shop) {
                return shop.text;
            }, formatSelectionTooBig: function (e) {
                return "最多只能选择" + e + " 项"
            }
        });


        $("#SearchgroupId").select2({
            placeholder: "请选择集团",
            tags: function () {
                let temp = []
                Groups.GroupList.forEach(item => {
                    temp.push({ id: item.GroupID, text: "【" + item.GroupID + "】" + item.GroupName })
                })
                return temp
            },
            maximumSelectionSize: 1,
            formatSelection: function (shop) {
                return shop.text;
            },
            formatSelectionTooBig: function (e) {
                return "最多只能选择" + e + " 项"
            }
        });
        $("#SearchgroupId").on("change", function (e) {
            SearchGuid = e.val
            if (SearchGuid.length == 0) {
                $("#SearchmallId").select2("val", "");
            }
        });
        $("#SearchmallId").select2({
            placeholder: "请选择集团",
            tags: function () {
                let temp = []
                if (SearchGuid && SearchGuid.length == 1) {
                    Groups.GroupList.filter(function (item) { return item.GroupID == SearchGuid[0] }).forEach(item => {
                        item.GroupMallList.forEach(x => {
                            temp.push({ id: x.MallID, text: "【" + x.MallID + "】" + x.MallName })
                        });
                    })
                } else {
                    Groups.GroupList.forEach(item => {
                        item.GroupMallList.forEach(x => {
                            temp.push({ id: x.MallID, text: "【" + x.MallID + "】" + x.MallName })
                        });
                    })
                }
                return temp
            },
            maximumSelectionSize: 1,
            formatSelection: function (shop) {
                return shop.text;
            }, formatSelectionTooBig: function (e) {
                return "最多只能选择" + e + " 项"
            }
        });



    }
    let SaveData = function (postdata) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        debugger
        $.ajax({
            type: "POST",
            data: { list: postdata },
            url: "/SetMallCityPinyin/SaveList",
            success: function (res) {
                App.unblockUI(pageContent);
                $(".searchButton").click()
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

    }

    let SearchData = function (pageindex) {
        pageindex = pageindex || 1;
        var rqData = "&groupId=" + $('#SearchgroupId').val();
        rqData += "&Searchmallid=" + $('#SearchmallId').val();
        rqData += "&status=" + $('#SearchStatus').val();
        rqData += "&pageIndex=" + pageindex;
        rqData += "&pageSize=" +10;
        rqData += "&jsFunc=List.SearchData"

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/SetMallCityPinyin/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                    CallBack()
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });
    }

    let CallBack=function(){
        $(".SaveOne").click(function () {
            var isJump = $(this).parents("tr").find("input:eq(6)").attr("checked") == "checked";
            var appid = $(this).parents("tr").find("input:eq(7)").val();

            if (isJump && (appid == null || String.prototype.trim.call(appid) === "")) {
                App.showTips('请输入跳转小程序APPID!');
                return;
            }
            let data = {
                ID: $(this).attr("trid"),
                PinYin: $(this).parents("tr").find("input:eq(1)").val(),
                Longitude: $(this).parents("tr").find("input:eq(2)").val(),
                Latitude: $(this).parents("tr").find("input:eq(3)").val(),
                Status: $(this).parents("tr").find("select").val(),
                Address: $(this).parents("tr").find("input:eq(4)").val(),
                SearchMall: $(this).parents("tr").find("input:eq(5)").attr("checked") == "checked",
                IsJumpApplet: isJump,
                WXAppAppId: isJump ? $(this).parents("tr").find("input:eq(7)").val() : "",
                WXAppPath: isJump ? $(this).parents("tr").find("input:eq(8)").val() : "",
                WXAppExtraData: isJump ? $(this).parents("tr").find("input:eq(9)").val() : ""
            };
            SaveData([data])
        });
        $(".SelectAll").change(function () {
            if ($(".SelectAll").attr("checked")) {
                $.each($("tbody tr"), (index,ele) => {
                    $(ele).find("td input[type='checkbox']:eq(0)").attr("checked", $(".SelectAll").attr("checked"))
                })
            } else {
                $.each($("tbody tr"), (index, ele) => {
                    $(ele).find("td input[type='checkbox']:eq(0)").removeAttr("checked")
                })
            }
        });
    }

    let BatchChangeStatus = function (status) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        let Ids = [];
        let checkboxs = $("tbody input[type='checkbox']");
        for (let i = 0; i < checkboxs.length; i++) {
            if ($(checkboxs[i]).attr("checked")) {
                Ids.push($(checkboxs[i]).data("id"));
            }
        }

        if (Ids.length === 0) {
            App.showTips('请至少选择一个商场!');
            return false;
        }
        $.ajax({
            type: "POST",
            data: { Ids: Ids, status: status },
            url: "/SetMallCityPinyin/BatchChangeStatus",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('批量' + (status === 1 ? "上架" : "下架") + '成功!');
                    SearchData()
                } else {
                    App.showTips(res.msg);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

    }

    let LoadMalls = function () {

    }

    var $MallInfo;
    let SwitchCheckBox = function (target) {
        $MallInfo = $(target);
        var trid = $MallInfo.parents("tr").find("a").attr("trid");//$MallInfo.attr("trid");
        var PinYin = $MallInfo.parents("tr").find("input:eq(1)").val();
        var Longitude = $MallInfo.parents("tr").find("input:eq(2)").val();
        var Latitude = $MallInfo.parents("tr").find("input:eq(3)").val();
        var Status = $MallInfo.parents("tr").find("select").val();
        var Address = $MallInfo.parents("tr").find("input:eq(4)").val();
        var SearchMall = $MallInfo.parents("tr").find("input:eq(5)").attr("checked") == "checked";
        var jumpApplet = $MallInfo.parents("tr").find("input:eq(6)").attr("checked") == "checked";
        var wxAppID = $MallInfo.parents("tr").find("input:eq(7)").val();
        var wxAppPath = $MallInfo.parents("tr").find("input:eq(8)").val();
        var wxAppExtraData = $MallInfo.parents("tr").find("input:eq(9)").val();
        if (jumpApplet) {
            $("#jumpApplet").modal("show");
            $("#wxAppID").val(wxAppID);
            $("#wxAppPath").val(wxAppPath);
            $("#wxAppExtraData").val(wxAppExtraData);
        }
        else {
            $("#jumpApplet").modal('hide');
        }
    }

    let SaveJumpApplet = function () {
        var form = $("#jumpAppletForm");
        var formData = form.serializeObject()
        debugger;
        if (formData.wxAppID == "") {
            App.showTips('请输入跳转小程序APPID!');
            return;
        }
        $MallInfo.parents("tr").find("input:eq(7)").val(formData.wxAppID);
        $MallInfo.parents("tr").find("input:eq(8)").val(formData.wxAppPath);
        $MallInfo.parents("tr").find("input:eq(9)").val(formData.wxAppExtraData);
        $("#jumpApplet").modal('hide');
    }

    return {
        init: function (groups) {
            initControll(groups);
        },
        SearchData: SearchData,
        SwitchCheckBox: SwitchCheckBox,
        SaveJumpApplet: SaveJumpApplet,
    }
}();