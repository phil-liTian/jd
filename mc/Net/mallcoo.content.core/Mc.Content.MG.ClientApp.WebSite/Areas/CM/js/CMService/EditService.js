
var EditCMservice = {
    EditSave: function () {
        var photoList = "";
        $(".filephoto img").each(function (i) {
            photoList += $(this).attr("src") + ",";
            
        });
        if (photoList.length > 0) {
            photoList = photoList.substr(0, photoList.length - 1);
        }
        if ($("#showdate").val() == "") {
            alert("服务结束时间不能为空！");
            return;
        }
        if ($("#desciption").val() == "") {
            alert("请输入服务描述！");
            return;
        }

        $("#submitbtn").hide();
        var Data = {
            ID: $("#ID").html(),
            PhotoList: photoList,
            desciption: $("#desciption").val(), 
            serviceEndTime: $("#showdate").val(),
        };

        $.Zebra_Dialog('', {
            'source': { 'inline': '<div class="pad10 mart20 marb20 taC font14"><h1 style="font-weight: 700">确认提交服务单吗?<h1><br/>服务单完成后内容不可再次编辑，<br/>请仔细确认后再提交服务单</div>' },
            'buttons': [
                {
                    caption: '确认', callback: function () {
                        $.ajax({
                            type: "POST",
                            data: Data,
                            url: "/CM/CMService/ModifyCMService",
                            success: function (res) {
                                $("#submitbtn").show();
                                if (res.m == 1) {
                                    window.location.href = $SiteDomain_Current + "/CM/CMService/ServiceList?mallID=" + Tools.GetParam("mallID") + "&type=1";
                                }
                            },
                            error: function (res) {
                                $("#submitbtn").show();
                            }
                        });
                    }
                },
                '取消'
            ],
            'custom_class': 'customer_prompt',
            'show_close_button': false
        });
        $("#submitbtn").show();

        
    },
    Delete: function (id) {
        $.Zebra_Dialog('', {
            'source': { 'inline': '<div class="pad10 mart20 marb20 taC font14">确认删除此关联事项吗?<br/>删除后无法恢复，请仔细确认！</div>' },
            'buttons': [
                {
                    caption: '确认', callback: function () {
                        var Data = {
                            id: id,
                        };

                        $.ajax({
                            type: "POST",
                            data: Data,
                            url: "/CM/CMService/DeleteCMServiceItem",
                            success: function (res) {
                                location.reload();

                            },
                            error: function (res) {

                            }
                        });
                    }
                },
                '取消'
            ],
            'custom_class': 'customer_prompt',
            'show_close_button': false
        });
    },
    getDetial: function () {
        var Data = {
            ID: Tools.GetParam("ID"),
        };

        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetCMServiceDetial",
            success: function (res) {
                if (res.m == 1 && res.result != null && res.result.ServiceStatus == 1) {
                    window.location.href = $SiteDomain_Current + "CM/CMService/DetialService?mallID=" + Tools.GetParam("mallID") + "&ID=" + Tools.GetParam("ID");
                } else {
                    if (!!res.result.PhotoList) {
                        var arr = res.result.PhotoList.split(',');
                        for (item of arr) {
                            var s = '<div class="filephoto bar rechose" data-url="' + item + '">' +
                                '<div class="photobox"></div>' +
                                '<div class="imgbox">' +
                                '<div class="item">' +
                                '<div class="img">' +
                                '<img  src="' + item + '"/>' + '<i class="result_del"></i>'+
                                '</div>' +
                                '</div>' +
                                '</div>' +
                                '</div>';
                            $('#divUploadImg').closest(".filephoto").before(s);
                        }
                    }
                }
                //加载完图片，如果图片数量有3张(+1上传的框)则隐藏上传按钮隐藏
                var lgh = $(".filephoto").length;
                if (lgh >= 4) {
                    $('#divUploadImg').hide();
                }
            },
            error: function (res) {

            }
        });

    },
    savePhoto: function () {
        var photoList = "";
        $(".filephoto img").each(function (i) {
            photoList += $(this).attr("src") + ",";

        });
        if (photoList.length > 0) {
            photoList = photoList.substr(0, photoList.length - 1);
        }
        var Data = {
            ID: $("#ID").html(),
            PhotoList: photoList,
            onlyPhoto: true
        };
        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/ModifyCMService",
            success: function (res) {
            },
            error: function (res) {
                console.log("上传图片" + res.error);
            }
        });
    }
}

$(function () {
    $('#submitbtn').click(function (e) {
        EditCMservice.EditSave();
    })
})

