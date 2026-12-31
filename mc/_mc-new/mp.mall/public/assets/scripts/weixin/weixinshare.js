
function getWinxinData()
{
    var jso = "{'Photo':'" + $('#weiXinPhoto').val() + "','Title':'" + $('#weiXinTitle').val() + "','Content':'" + $('#weiXinContent').val() + "'}";
    return jso;
}

//function Weixinvalidate() {
//    debugger;
//    var error = $('.alert-danger', formWeixin);
//    var success = $('.alert-success', formWeixin);

//    formWeixin.validate({
//            errorElement: 'span', //default input error message container
//            errorClass: 'help-block', // default input error message class
//            focusInvalid: true, // do not focus the last invalid input
//            ignore: "",
//            rules: {
//                weiXinPhoto: {
//                    required: true
//                },
//                weiXinTitle: {
//                    required: true
//                },
//                weiXinContent: {
//                    required: true
//                }
//            },

//            messages: {
//                weiXinPhoto: {
//                    required: "请上传微信分享图片"
//                },
//                weiXinTitle: {
//                    required: "请输入微信分享标题"
//                },
//                weiXinContent: {
//                    required: "请输入微信分享内容"
//                }
//            },

//            invalidHandler: function (event, validator) { //display error alert on form submit
//                success.hide();
//                error.show();
//            },
//            highlight: function (element) { // hightlight error inputs
//                $(element)
//                .closest('.form-group').addClass('has-error'); // set error class to the control group
//            },
//            unhighlight: function (element) { // revert the change done by hightlight
//                $(element)
//                .closest('.form-group').removeClass('has-error'); // set error class to the control group
//            },
//            success: function (label) {
//                label
//                .closest('.form-group').removeClass('has-error'); // set success class to the control group
//            },
//            submitHandler: function (formWeixin) {
//                success.show();
//                error.hide();
//            }

//        });
//    }

////嵌入微信分享模块
function WeixinShare(divID) {
    var jso = "{'Photo':'" + $("#wxPhone").val() + "','Title':'" + $("#wxTitle").val() + "','Content':'" + $("#wxContent").val() + "'}";
    var reqData = { weixinRelay: jso };
    $.ajax({
        type: "POST",
        data: reqData,
        url: "/Weixin/WeiXinShare",
        success: function (res) {

            if (res != null && res != "") {
                $('#' + divID).html(res);

                againShare();
            }
        },
        error: function (res) {

            App.showTips('操作失败，请重试!');
        }
    });
}


////重新加载微信分享模块
function againShare()
{
    $('#btnRemoveWeixinPhoto').click(function () {
        $("#imgWeiXinPhoto").attr("src", $("#imgWeiXinPhoto").attr("defaultSrc"));
        $("#weiXinPhoto").val('');
    });

    //var folder = "mc";

    App.uploadifive("PhotoUploadWeiXin", "上传", 56, 25, "divQueueForUploadWeiXin", App.img_folder, App.UpLoadType.File, function () {
        if (arguments[3] != null && arguments[2] != null) {
            var resJSON = eval('(' + arguments[3] + ')');
            if (resJSON.err == '') {
                //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                App.imgLoad(upUrl, function (pw, ph) {
                    if (pw != 100 || ph != 100) {
                        window.alert("图片大小100*100");
                        return false;
                    }
                    $("#imgWeiXinPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 100, 1));
                    $("#weiXinPhoto").val(App.img_folder + "/" + resJSON.filePath);
                });

            }
            else {
                window.alert(resJSON.err);
            }
        }
    });
  
}
   