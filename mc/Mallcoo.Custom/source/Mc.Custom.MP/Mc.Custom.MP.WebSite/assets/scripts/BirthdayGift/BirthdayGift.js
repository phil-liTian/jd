var CouponList = function () {
    var form = $('#formSearch');

    var Initial = function () {
       

        
    }

    var GetBirthdayGiftCouponList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: $("#MallID").val(),
            couponChannel: $("#CouponChannel").val(),
            //cGroupID: $("#CardTimeStart").val(),
            name: $("#Name").val(),
            jsFunc: "CouponList.GetBirthdayGiftCouponList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/BirthdayGift/IndexListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };


    var updateCountRow;
    var UpdatePutInCount = function (target) {
        updateCountRow = target;
        $("#UpdatePutInCount").val("");
        $("#UpdatePutInCount").closest('.form-group').removeClass('has-error');
        $("#divUpdatePutIn").modal("show");
    };
    var DoUpdatePutInCount = function () {
        var count = $("#UpdatePutInCount").val();
        //var newpuCount = parseInt($(updateCountRow).closest("td").data("ucount") || "0");
        if (count != "" && !/^-?\d+$/.test(count)) {
            //App.showTips("调整投放量需为整数!");
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        if (parseInt(count) < 0) {
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        var zf = $("input[name='updatestock']:checked").val();
        if (zf == 'False') {
            count = "-" + count;
        }

        if (parseInt(count) != 0) {
            // 剩余量
            var allCount = parseInt($(updateCountRow).find("span").text());
            if (allCount + parseInt(count) < 0) {
                App.showTips("投放量不能小于0!");
                return;
            }
            var remainCount = parseInt($(updateCountRow).closest("tr").find("td:eq(8)").text());//剩餘量
            var storeOverCount = parseInt($(updateCountRow).closest("tr").find("td:eq(6)").text());//可用量
            var oldPutInCount = parseInt($(updateCountRow).closest("tr").find("td:eq(7)").text());//投放量
            //newpuCount = newpuCount + parseInt(count);
            var newpuCount = parseInt(count);//修改量

            var cid = $(updateCountRow).closest("td").data("cid");
            var pageContent = $('divList');
            var postData = {
                MallID: $("#MallID").val(),
                ruleID: cid,
                putInCount: count,
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/BirthdayGift/UpdatePutInCount",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {

                        if (res.success) {
        
                            App.showTips('操作成功！');
                            $(updateCountRow).closest("td").data("ucount", newpuCount);
                            $(updateCountRow).closest("tr").find("td:eq(7)").data("val", parseInt(oldPutInCount + newpuCount));
                            $(updateCountRow).closest("tr").find("td:eq(6)").text(parseInt(storeOverCount - newpuCount));;
                            $(updateCountRow).closest("tr").find("td:eq(8)").text(parseInt(remainCount + newpuCount));;
                            $(updateCountRow).find("span").text(parseInt(oldPutInCount + newpuCount));
                            updateCountRow = null;
                            $("#divUpdatePutIn").modal("hide");

                        } else {
                            App.showTips(res.err);
                        }
                    }

                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }

            });

        } else {
            updateCountRow = null;
            $("#divUpdatePutIn").modal("hide");
        }

    }


    var updateRewardCountRow;
    var UpdateRewardCount = function (target) {
        updateRewardCountRow = target;
        $("#UpdateRewardCount").val("");
        $("#UpdateRewardCount").closest('.form-group').removeClass('has-error');
        $("#divUpdateRewardCount").modal("show");
    };
    var DoUpdateRewardCount = function () {
        var count = $("#UpdateRewardCount").val();
        if (count != "" && !/^-?\d+$/.test(count)) {
            //App.showTips("调整限额领取量需为整数!");
            $("#UpdateRewardCount").closest('.form-group').addClass('has-error');
            $("#UpdateRewardCount").closest('div').append('<span for="UpdateRewardCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        if (parseInt(count) < 0) {
            $("#UpdateRewardCount").closest('.form-group').addClass('has-error');
            $("#UpdateRewardCount").closest('div').append('<span for="UpdateRewardCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }


        var cid = $(updateRewardCountRow).closest("td").data("cid");
        var pageContent = $('divList');
        var postData = {
            MallID: $("#MallID").val(),
            ruleID: cid,
            rewardCount: count,
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/BirthdayGift/UpdateRewardCount",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {

                    if (res.success) {
                 
                        App.showTips('操作成功！');

                        $(updateRewardCountRow).closest("td").data("ucount", count);
                        $(updateRewardCountRow).closest("tr").find("td:eq(11)").data("val", parseInt(count));

                        if (parseInt(count) != 0) {
                            $(updateRewardCountRow).find("span").text(parseInt(count));
                        } else {
                            $(updateRewardCountRow).find("span").text('不限制');
                        }

                        updateRewardCountRow = null;
                        $("#divUpdateRewardCount").modal("hide");

                    } else {
                        App.showTips(res.err);
                    }
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }

        });

        //updateRewardCountRow = null;
        //$("#divUpdateRewardCount").modal("hide");
    }

    var deleteCouponRow = function (cid, couponChannel) {
        console.log("deleteCouponRow");

        var msg = "确认要删除该投放规则吗？";
        if (!confirm(msg)) {
            return;
        }

        var pageContent = $('divList');
        var postData = {
            MallID: $("#MallID").val(),
            CID: cid,
            CouponChannel: couponChannel
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/BirthdayGift/DeletePutInCouponRow",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {

                    App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                        if (res.success) {
                            window.location.reload();
                        }
                    });

                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }

        });

    }

    var LogModal = function (ruleid) {
        console.log("logModal = " + ruleid);
        $logContent = $('#logModalContent');
        $logContent.html('');
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: { mallId: $("#MallID").val(), ruleID: ruleid },
            url: "/BirthdayGift/OperationLog",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    console.log(res);
                    $.each(res.data, function (i) {
                        $_tr = $('<tr>');
                        $_tr.append($('<td>').html(i + 1));
                        $_tr.append($('<td>').html(this.UpdateTime));
                        $_tr.append($('<td>').html(this.Operation));
                        $_tr.append($('<td>').html(this.PutInCount));
                        $_tr.append($('<td>').html(this.RewardCount == 0 ? "不限制" : this.RewardCount));
                        $_tr.append($('<td>').html(this.Updator));
                        $logContent.append($_tr);
                    });
                    $('#logModal').modal('show');
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');

            }
        });

    };

    var uploadImage = function (_id, icon) {
        console.log("修改图片");
        $("#divUpdateIcon").modal("show");
        $("#photoUrl").data("url","");
        $("#photoUrl").data("id", "");

        if(icon != null && icon != ""){
            $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(icon, 120, 1));
        } else {
            $("#photoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
        }
        handleUploadify(_id);
    };

    var handleUploadify = function (ruleID) {

        App.uploadifive("photoUploadify", "上传", 120, 30, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                    window.alert("图片格式不正确！");
                    return false;
                }
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 120, 1));
                        $("#iconid").val(App.img_folder + "/" + resJSON.filePath);
                        $("#photoUrl").data("url", App.img_folder + "/" + resJSON.filePath);
                        $("#photoUrl").data("id", ruleID);

                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    };

    var DoUpdateIconUrl = function () {

        var cid = $("#photoUrl").data("id");
        var url = $("#photoUrl").data("url");
        if (url == null || url == "") {
            App.showTips('上传图片不能为空！');
            return;
        }
        var pageContent = $('divList');
        var postData = {
            MallID: $("#MallID").val(),
            ruleID: cid,
            iconUrl: url,
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/BirthdayGift/UpdateIconUrl",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {

                    App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                        if (res.success) {
                            updateRewardCountRow = null;
                            $("#divUpdateIcon").modal("hide");
                            window.location.reload();
                        }
                    });

                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }

        });

    }

    return {
        init: function () {
            Initial();
            GetBirthdayGiftCouponList();

        },
        GetBirthdayGiftCouponList: GetBirthdayGiftCouponList,
        UpdatePutInCount: UpdatePutInCount,
        DoUpdatePutInCount: DoUpdatePutInCount,
        UpdateRewardCount: UpdateRewardCount,
        DoUpdateRewardCount: DoUpdateRewardCount,
        deleteCouponRow: deleteCouponRow,
        LogModal: LogModal,
        uploadImage: uploadImage,
        handleUploadify: handleUploadify,
        DoUpdateIconUrl: DoUpdateIconUrl,

    };
}();