var PlateNoBindManage = function () {
    //执行解绑操作
    var changeStatus = function (id, reason) {
        var rqData = {
            mallID: $("#mallID").val(),
            id: id,
            reason: reason
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/PlateNoManageExtend/UnBindPlateNo",
            success: function (res) {
                if (res.success) {
                    getPlateNoList();
                } else {
                    String.format(App.showTips('解绑失败:{0}'), res.err);
                }

            },
            error: function (res) {
                App.showTips('解绑失败，请重试!');
            }
        });
    }



    //获取分页列表
    var getPlateNoList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            plateNo: $.trim($("#plateNo").val()),
            mobile: $.trim($("#mobile").val()),
            cardNo: $.trim($("#cardNo").val()),
            IsDel: $.trim($("#IsDel").val()),
            jsFunc: "PlateNoBindManage.getPlateNoList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PlateNoManageExtend/PlateNoBindListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    var handle = function (placeholder) {
        
        PlateNoBindManage.placeholder = placeholder;

        $("#btnSearch").click(function () {
            getPlateNoList();
        });
        
        $("#btn_delate").click(function () {
            $("#bindid").val(0);
            $("#reason").val("");
            $("#plateNoModel").html('');
            $('#unbindModal').modal('hide');
        });

        $("#btn_submit").click(function () {

            changeStatus($("#bindid").val(), $("#reason").val())

            $('#unbindModal').modal('hide');
        });

        $("#btnBind").click(function () {

            $("#mobileBindTips").html("").hide();
            $("#plateNoBindTips").html("").hide();
            var pageContent = $('#btnBindWrap');
            App.blockUI(pageContent, false);

            // 检查车牌号，手机号
            var typePlateNo = $("input[name='CarInputType']:checked").val();
            var plateNo = $("#plateNoBind").val();
            var mobile = $("#mobileBind").val();
            if (plateNo == undefined || plateNo == "") {
                $("#plateNoBindTips").html("检查车牌号，请重试!").show();
                //App.showTips('检查车牌号，请重试!');
                App.unblockUI(pageContent);
                return false;
            } else {
                if (0 == typePlateNo && !isValidPlateNumber(plateNo)) {
                    $("#plateNoBindTips").html("不是合法的车牌号，请重试!!").show();
                    //App.showTips('不是合法的车牌号，请重试!!');
                    App.unblockUI(pageContent);
                    return false;
                } else if (1 == typePlateNo) {
                    plateNo = plateNo.replace(/[^a-zA-Z0-9]/g, '').toUpperCase().slice(0, 10); // 港澳车牌数字+大写字母，最多10位
                    if (plateNo) {
                        // ToDo
                    } else {
                        $("#plateNoBindTips").html("不是合法的港澳车牌号，请重试!!").show();
                        App.unblockUI(pageContent);
                        return false;
                    }
                }
            }
            if (mobile == undefined || mobile == "") {
                $("#mobileBindTips").html("检查手机号，请重试!").show();
                //App.showTips('检查手机号，请重试!');
                App.unblockUI(pageContent);
                return false;
            }
            bindCarMp(plateNo, mobile, typePlateNo);
        });

    }

    var isValidPlateNumber = function (plateNumber) {
        //const plateNumberRegex = /^[京津沪渝冀晋蒙辽吉黑苏浙皖闽赣鲁豫鄂湘粤桂琼川贵云藏陕甘青宁新使领A-Z]{1}[A-Z]{1}[A-Z0-9]{4}[A-Z0-9挂学警港澳]{1}$/;
        const express = /(^[京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼A-Z]{1}[A-Z]{1}[A-Z0-9]{4}[A-Z0-9挂学警港澳领使]{1,2}$)|([0-9]{6}使)/;
        return express.test(plateNumber);
    }



    var bindCarMp = function (plateNo, mobile, typePlateNo) {
        var pageContent = $('#btnBindWrap');
      
        var rqData = {
            mallID: $("#mallID").val(),
            plateNo: plateNo,
            mobile: mobile,
            carInputType: typePlateNo
        };
        $("#mobileBindTips").html("").hide();
        $("#plateNoBindTips").html("").hide();

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/PlateNoManageExtend/BindCarMp",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('绑定成功!');
                    getPlateNoList();
                } else {
                    if (res.typeNum == 1) {
                        $("#mobileBindTips").html(res.err).show();
                    } else {
                        App.showTips('绑定失败:' + res.err)
                    }
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('绑定失败，请重试!');
            }
        });
    }

    var setModal = function (id, reason,plateno) {
        $("#bindid").val(id);
        $("#reason").val(reason);
        $("#plateNoModel").html(plateno);
        $('#unbindModal').modal();
    }

    var getReason = function (reason, updator) {
        $("#reasonModel").html(reason);
        $("#updator").html(updator);
        $('#reasonModal').modal();
    }

    var gotoUserCenter = function (mallID, uid) {
        var href = '//user.mp' + PlateNoBindManage.placeholder + '.mallcoo.cn/Member/UserList?mallID=' + mallID + '&groupID=5&uid=' + uid;
        window.open(href);
    }
    
    return {
        //main function to initiate the module
        placeholder: '-t',
        init: function (placeholder) {
            handle(placeholder);
            getPlateNoList();
            fixedTableColumn();
            window.changeStatus = changeStatus;
            window.setModal = setModal;
            window.getReason = getReason;
            window.gotoUserCenter = gotoUserCenter;
        },

        getPlateNoList: getPlateNoList
    };

}();