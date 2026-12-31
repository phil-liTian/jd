var ImportMallcategory = function() {

    ///弹出提示
    var showTips = function (content, height, time) {
        //窗口的宽度
        var windowWidth = $(window).width();
        var tipsDiv = '<div id="tips"><div class="tipsImg"></div><div class="tipsClass">' + content + '</div></div>';

        $('body').append(tipsDiv);
        $('div.tipsClass').css({
            'top': height + 'px',
            'left': (windowWidth / 2) - 350 / 2 + 'px',
            'position': 'absolute',
            'padding': '3px 5px',
            'padding-top': '10px',
            'margin-left': '60px',
            'font-size': 16 + 'px',
            'margin': '0 auto',
            'text-align': 'center',
            'width': '350px',
            'height': 'auto',
            'color': 'black',
            'opacity': '0.8'
        }).show();

        $('div.tipsImg').css({
            'top': height + 'px',
            'left': (windowWidth / 2) - 350 / 2 + 'px',
            'position': 'absolute',
            'padding': '3px 5px',

            'background-image': 'url(../../assets/img/pms_layout_ok.gif)',
            'background-position': 'center center',
            'background-repeat': 'no-repeat',
            'font-size': 16 + 'px',
            'margin': '0 auto',
            'text-align': 'center',

            'width': '60px',
            'height': '30px',
            'color': 'black',
            'opacity': '0.8'
        }).show();
        setTimeout(function () {
            // $('div.tipsClass, div.tipsImg').fadeOut(); 隐藏div，多次append的时候会让上一次显示的文字和本次重合显示
            document.body.removeChild(document.getElementById("tips"));//直接删除前面append 的div
        }
            , (time * 1000)
        )
    }

    ///初始加载
    var initLoad = function() {
        $("#Uploadify1").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "excel批量导入一级业态",
            'width': 180,
            'height': 45,
            'queueID': "file_picture_queueID",
            'removeCompleted': true,
            'uploadScript': controller1,
            'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
            'onUpload': function () {
                $('#Uploadify1').data('uploadifive').settings.formData = {
                    'mallID': $("#hidImportMallID").val(),
                    'userID': $("#hidImportUserID").val()
                };
            },
            'onProgress': function () {
                //App.blockUI(pageContent, false);
            },
            'onError': function () {
                if (arguments[0] == "FORBIDDEN_FILE_TYPE") {
                    alert("上传的文件格式有误");
                } else {
                    alert("请使用正确的模板文件");
                }
            },

            'onUploadComplete': function (file, data) {
                //App.unblockUI(pageContent);
                if (data != null) {
                

                    data = JSON.parse(data);
                    if (data.d && data.m === 1) {
                        if (data.d.err) {
                            showTips("部分更新成功,请看下面的提示", 120, 2);
                            $('#divError').html("");
                            $('#divError').show();
                            $('#divError').html(data.d.err);
                        } else {
                            showTips("全部更新成功", 120, 2);
                            $('#divError').html("");
                            $('#divError').hide();
                        }
                    } else {
                        showTips("更新失败,请看下面的提示", 120, 2);
                        $('#divError').html("");
                        $('#divError').show();
                        $('#divError').html(data.e);
                    }
                }
            }
        });
        $("#Uploadify2").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "excel批量导入二级业态",
            'width': 180,
            'height': 45,
            'queueID': "file_picture_queueID",
            'removeCompleted': true,
            'uploadScript': controller2,
            'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
            'onUpload': function () {
                $('#Uploadify2').data('uploadifive').settings.formData = {
                    'mallID': $("#hidImportMallID").val(),
                    'userID': $("#hidImportUserID").val()
                };
            },
            'onProgress': function () {
                //App.blockUI(pageContent, false);
            },
            'onError': function () {
                if (arguments[0] == "FORBIDDEN_FILE_TYPE") {
                    alert("上传的文件格式有误");
                } else {
                    alert("请使用正确的模板文件");
                }
            },

            'onUploadComplete': function (file, data) {
                //App.unblockUI(pageContent);
                if (data != null) {
                    data = JSON.parse(data);
                    if (data.m === 1) {
                        if (data.d.err) {
                            showTips("部分更新成功,请看下面的提示", 120, 2);
                            $('#divError').html("");
                            $('#divError').show();
                            $('#divError').html(data.d);
                        } else {
                            showTips("全部更新成功", 120, 2);
                            $('#divError').html("");
                            $('#divError').hide();
                        }
                    } else {
                        showTips("更新失败,请看下面的提示", 120, 2);
                        $('#divError').html("");
                        $('#divError').show();
                        $('#divError').html(data.e);
                    }
                }
            }
        });
        $("#Uploadify3").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "zip批量导入一级业态图标",
            'width': 180,
            'height': 45,
            'queueID': "file_picture_queueID",
            'removeCompleted': true,
            'uploadScript': controller3,
            'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
            'onUpload': function () {
                $('#Uploadify3').data('uploadifive').settings.formData = {
                    'mallID': $("#hidImportMallID").val(),
                    'userID': $("#hidImportUserID").val()
                };
            },
            'onProgress': function () {
                //App.blockUI(pageContent, false);
            },
            'onError': function () {
                if (arguments[0] == "FORBIDDEN_FILE_TYPE") {
                    alert("上传的文件格式有误");
                } else {
                    alert("请使用正确的模板文件");
                }
            },

            'onUploadComplete': function (file, data) {
                //App.unblockUI(pageContent);
                if (data != null) {
                    data = JSON.parse(data);
                    if (data.m === 1) {
                        if (data.e) {
                            showTips("更新成功", 120, 2);
                            $('#divError').html("");
                            $('#divError').show();
                            $('#divError').html(data.e);
                        } else {
                            showTips("全部更新成功", 120, 2);
                            $('#divError').html("");
                            $('#divError').hide();
                        }
                    } else {
                        showTips("更新失败,请看下面的提示", 120, 2);
                        $('#divError').html("");
                        $('#divError').show();
                        $('#divError').html(data.e);
                    }
                }
            }
        });

        $('#Uploadify1-button').removeClass('uploadify-button');
        $('#Uploadify2-button').removeClass('uploadify-button');
        $('#Uploadify3-button').removeClass('uploadify-button');

    }

    return {
        init: function() {
            initLoad();
        }
    }

}();
