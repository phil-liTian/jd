
var MallSiteList = function () {
    var form = $('#formMallSite');
    var isFirst = true;


    //编辑
    var editMallSite = function (elem) {
        form.validate().resetForm();
        editTr = $(elem).parents("tr");
        $("#hxTitle").html("编辑应用");
        var MallSite = {
            ID: $(editTr).find('span[data-name="ID"]').text(),
            Name: $(editTr).find('span[data-name="Name"]').text(),
            Url: $(editTr).find('span[data-name="Url"]').text(),
            Photo: $(editTr).find('span[data-name="Photo"]').text(),
            Rank: $(editTr).find('span[data-name="Rank"]').text()
        };

        $("#ID").val(MallSite.ID);
        $("#OldName").val(MallSite.Name);
        $("#Name").val(MallSite.Name);
        $("#Url").val(MallSite.Url);
        $("#Photo").val(MallSite.Photo);
        if (!!MallSite.Photo) {
            var appNewImg = App.getNewImage(MallSite.Photo, 500, 1);
            var newImg = appNewImg.substr(0, 36) + appNewImg.substr(48);
            var src = App.ImgBaseURL + App.img_folder + "/" + newImg;
            $("#img_MallSitePhoto").attr("src", src);
        }
        $("#Rank").val(MallSite.Rank);
        $('#divShowMallSite').modal('show');
    }
    //删除
    var delMallSite = function (id) {
        if (confirm("删除后将不能恢复,确删除该通知？")) {
            updateStatus(id);
        }
    }

    //执行删除操作
    var updateStatus = function (id) {
        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallSite/UpdateStatus",
            success: function (res) {
                if (res == true) {
                    App.showTips("删除成功");
                    searchData();
                }
                else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });
    }

    //新增
    var addMallSite = function () {
        form.validate().resetForm();
        $("#hxTitle").html("新增应用");
        clearText();
        $('#divShowMallSite').modal('show');
    }

    $('#btnConfirm').click(function () {
        if (isFirst) {
            isFirst = false;
            postData();
            isFirst = true;
        }
    });

    //新增、编辑
    var postData = function () {      
        if (form.validate().form()) {
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            if ($("#Url").val().indexOf("http://") == -1 && $("#Url").val().indexOf("https://") == -1) {
                App.showTips("应用URL请输入全地址", 1500);
                App.unblockUI(pageContent);
                return;
            }
            if (isNaN($("#Rank").val())) {
                App.showTips("权重请输入数字", 1500);
                App.unblockUI(pageContent);
                return;
            }
            var formData = form.serializeObject();
            var similarName = false;
            if (formData.Name == formData.OldName) {
                similarName = true;
            }
            var postData = {
                postData: encodeURIComponent(JSON.stringify(formData)),
                similarName: similarName,
                mallID: Tools.GetParam("mallID")
            };
            $.ajax({
                type: "POST",
                async: false,
                data: postData,
                url: "/MallSite/MallSiteDoEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            $('#divShowMallSite').modal('hide');
                            App.showTips("保存成功！", 1500, function () {
                                //加载列表
                                searchData();
                            });
                        }
                        else {
                            App.unblockUI(pageContent);
                            App.showTips(res.err, 2500);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }


    //清空数据
    var clearText = function () {
        $("#ID").val(0);
        $("#Name").val("");
        $("#Rank").val("");
        $("#Photo").val("");
        $("#Url").val("");
        $("#img_MallSitePhoto").attr("src", App.FullDefaultSrc);
    }

    var searchData = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallID: Tools.GetParam("mallID"),
            name: $("#name").val(),
            status: $("#Status").val(),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize:10
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallSite/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
               
            },
            error: function (res) {
                App.showTips(res.err, 2500);
            }
        });
    }
    setting = {
        view: {
            dblClickExpand: false,
            selectedMulti: false,
            showLine: true,
            showIcon: true
        },
        data: {
            key: {
                title: "name"
            },
            simpleData: {
                enable: true,
                idKey: "id",
                pIdKey: "pareId"
            }
        },
        callback: {
            onClick: function (event, treeId, treeNode) {
                zTreeOnClick(event, treeId, treeNode);
            }
        }
    };




    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                },
                Url: {
                    required: true
                },
                Photo: {
                    required: true
                }
            },
            messages: {
                Name: {
                    required: "请输入应用名称",
                    remote: "该分类已存在",
                },
                Url: {
                    required: "应用地址",
                },
                Photo: {
                    required: "请上传应用图片",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        $('#btnSave').click(function () {
            postData();
        });
        
        $('#btnSearch').click(function () {
            searchData();
        });

        //初始化应用图片
        App.uploadifive("up_MallSitePhoto", "上传", 56, 25, "div_QueueForUploadShop", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //胜利ar upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph) {
                            var tips = "请上传宽高比例为1:1,大小在1M以内的图片；仅支持:png/jpg/jpeg模式";
                            window.alert(tips);
                            return false;
                        }
                        $("#img_MallSitePhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //初始化应用图片删除
        $('#btn_RemoveMallSitePhoto').click(function () {
            $("#img_MallSitePhoto").attr("src", App.FullDefaultSrc);
            $("#Photo").val('');
        });
        var tips = "请上传宽高比例为1:1,大小在1M以内的图片；仅支持:png/jpg/jpeg模式";
        $("#spanTips_Share").html(tips);

    }


    return {
        init: function () {
            handleEdit();
            searchData();//加载List
            window.searchData = searchData;
            window.editMallSite = editMallSite;
            window.delMallSite = delMallSite;
            window.postData = postData;
            window.addMallSite = addMallSite;
        }
    };
}();