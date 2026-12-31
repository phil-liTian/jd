var Import = {
    Init: function () {

        var pageContent = $("#loddingDiv");

        //初始化文件上传控件
        //$("#file_excel").uploadify({
        //    "auto": true,
        //    "multi": false,
        //    "width": 200,
        //    "height": 40,
        //    "queueID": "file_picture_queueID",
        //    "swf": "/assets/plugins/uploadify/uploadify.swf",
        //    "uploader": "/Import/ImportThirdPartyShopCode",
        //    "buttonText": "使用 Excel 批量导入",
        //    "fileTypeDesc": "Image Files",
        //    "fileTypeExts": "*.xlsx;*.xls;*.csv;",
        //    "successTimeout": "2000",
        //    "onSelect": function (file) {
        //        //$("#file_picture_queueID").hide();
        //    },
        //    "onUploadStart": function () {
        //        App.blockUI(pageContent, false);
        //        //更新动态参数
        //        $("#file_excel").uploadify('settings', 'formData', {
        //            'mallID': Import.GetQueryString('mallID')
        //        });
        //    },
        //    "onUploadProgress": function () {
        //        App.blockUI(pageContent, false);
        //    },
        //    "onUploadSuccess": function (file, data, response) {
        //        App.unblockUI(pageContent);
        //        $("#file_picture_queueID").hide().html("");
        //        $("#div_thirdCodeList tr").not(".templet").remove();
        //        var data = $.parseJSON(data);
        //        if (data != null && data.data != null && data.data.length > 0)//有错误数据
        //        {
        //            ErrList = data.data;
        //            $("#header").removeClass("templet");
        //            $(ErrList).each(function (index, item) {
        //                var html = $("#div_thirdCodeList tr.templet").clone().removeClass("templet");
        //                html.find('td:eq(0)').html(item.ShopID);
        //                html.find('td:eq(1)').html(item.ShopName);
        //                html.find('td:eq(2)').html(item.Type);
        //                html.find('td:eq(3)').html(item.ThirdPartyCode);
        //                html.find('td:eq(4)').html(item.ThirdPartyName);
        //                html.find('td:eq(5)').html(item.ExternalID);
        //                html.find('td:eq(6)').html(item.ErrorReason);

        //                $("#div_thirdCodeList").append(html);
        //            });

        //            var _str = "";
        //            if (data.Code == 1) {
        //                _str = "Excel数据共" + data.ocount + "条，重复数据" + data.rpeatCount + "条，导入失败" + data.errCount + "条，导入成功" + data.suCount + "条 ，" + "其中更新了" + data.updateCount + "条" + "， 新增了" + data.addCount + "条";
        //                $("#tab_thirdCodelist").show();
        //            }
        //            else {
        //                _str = data.Message;
        //            }
        //        }
        //        else {
        //            _str = "Excel数据共" + data.ocount + "条，重复数据" + data.rpeatCount + "条，导入失败" + data.errCount + "条，导入成功" + data.suCount + "条 ，" + "其中更新了" + data.updateCount + "条" + "， 新增了" + data.addCount + "条";
        //            $("#tab_thirdCodelist").hide();
        //        }
        //        $("#divThirdVCodeResult").html(_str);
        //    },
        //});
        
            $("#file_excel").uploadifive({
                "auto": true,
                'multi': false,
                'buttonText': "上传文件",
                'fileType': ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/vnd.ms-excel"],
                'width': 90,
                'height': 29,
                'queueID': "file_picture_queueID",
                'removeCompleted': true,
                'uploadScript': "/Import/ImportThirdPartyShopCode",
                'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
                'onUpload': function () {
                    $('#file_excel').data('uploadifive').settings.formData = {
                        'mallID': Tools.GetParam('mallID')
                    };
                },
                'onProgress': function () {
                    App.blockUI(pageContent, false);
                },
                'onError': function () {
                    if (arguments[0] == "FORBIDDEN_FILE_TYPE") {
                        alert("上传的文件格式有误");
                    }
                },
                'onUploadComplete': function (file, data) {
                    App.unblockUI(pageContent);
                    $("#file_picture_queueID").hide().html("");
                    $("#div_thirdCodeList tr").not(".templet").remove();
                    var data = $.parseJSON(data);
                    if (data != null && data.data != null && data.data.length > 0)//有错误数据
                    {
                        ErrList = data.data;
                        $("#header").removeClass("templet");
                        $(ErrList).each(function (index, item) {
                            var html = $("#div_thirdCodeList tr.templet").clone().removeClass("templet");
                            html.find('td:eq(0)').html(item.ShopID);
                            html.find('td:eq(1)').html(item.ShopName);
                            html.find('td:eq(2)').html(item.Type);
                            html.find('td:eq(3)').html(item.ThirdPartyCode);
                            html.find('td:eq(4)').html(item.ThirdPartyName);
                            html.find('td:eq(5)').html(item.ExternalID);
                            html.find('td:eq(6)').html(item.ErrorReason);

                            $("#div_thirdCodeList").append(html);
                        });

                        var _str = "";
                        if (data.Code == 1) {
                            _str = "Excel数据共" + data.ocount + "条，重复数据" + data.rpeatCount + "条，导入失败" + data.errCount + "条，导入成功" + data.suCount + "条 ，" + "其中更新了" + data.updateCount + "条" + "， 新增了" + data.addCount + "条";
                            $("#tab_thirdCodelist").show();
                        }
                        else {
                            _str = data.Message;
                        }
                    }
                    else {
                        _str = "Excel数据共" + data.ocount + "条，重复数据" + data.rpeatCount + "条，导入失败" + data.errCount + "条，导入成功" + data.suCount + "条 ，" + "其中更新了" + data.updateCount + "条" + "， 新增了" + data.addCount + "条";
                        $("#tab_thirdCodelist").hide();
                    }
                    $("#divThirdVCodeResult").html(_str);
                }
            });

    },

    GetQueryString: function (name) {
        var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
        var r = window.location.search.substr(1).match(reg);
        if (r != null) return unescape(r[2]); return null;
    }

};