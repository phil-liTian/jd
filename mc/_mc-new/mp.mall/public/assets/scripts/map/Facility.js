var facility = (function () {
    var $itemEdit = null;      // 记录当前编辑dom对象
    var editCachingData = '';  // 编辑之前先copy一份数据用于数据恢复
    var leftDataList = [];     // 左侧全部数据
    var rightDataList = [];   // 右侧已添加数据



    function getData() {
        var $eleFrom = $('#imgListFrom'), $eleTarget = $('#imgListTarget');
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);
        const mallId = Tools.GetParam('mallID')
        $.ajax({
            type: "GET",
            data: { mallId: mallId },
            url: "/api/mp/Map/GetFacilityIndexData",
            success: function (res) {
                traversingHtml(res, $eleFrom, false);  //左边
           
                $.ajax({
                    type: "GET",
                    data: { mallId: mallId },
                    url: "/api/mp/Map/GetFacilityIndexData",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        traversingHtml(res.d.FacilityList, $eleTarget, true);

                        handleUploadifive();
                        handEvent();

                    },
                    error: function (d) {
                        App.unblockUI(pageContent);
                        App.showTips('操作失败，请重试!');
                    }
                });
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        })

          //editCachingData = JSON.stringify(rightDataList);
          //traversingHtml(rightDataList, $eleTarget, true);
    }

    function getUrl(path, width, height) {
        return App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(path, width, height)
    }

    function traversingHtml(arr, $item, status) {
        if (arr != null) {
            var str = '', del_icon = "<span class='mask'></span><a href='javasript:void(0);' title='删除图片' class='ui-icon ui-icon-trash'></a>";

            for (var i = 0; i < arr.length; i++) {
                str += '<li data-classId="' + arr[i].classId + '" data-id="' + arr[i].id + '"><img src="' + getUrl(arr[i].img1, 200, 1) + '"><p>' + arr[i].name + '</p>' + (status ? del_icon : '') + '</li>'
            }
            $item.html(str);

            if (status) {
                rightDataList = arr;
            } else {
                leftDataList = arr;
            }
        }
    }

    function resetEditData() {
        $("#_id").val('');
        $('#facilityId').val('');
        $('#facilityName').val('');
        $('#searchPageImg').attr({ 'defaultsrc': '', 'src': '' }).closest('.photo-display').hide().siblings('.photo-operating').show();
        $('#mapPageImg').attr({ 'defaultsrc': '', 'src': '' }).closest('.photo-display').hide().siblings('.photo-operating').show();
        $('#imgEditArea').hide();
    }

    function setEditData($item) {
       
        var dataID = $item.attr('data-id');
        rightDataList.forEach(function (item) {
            if (dataID == item.id) {
                $("#_id").val(item.id);
                $('#facilityId').val(item.classId);
                $('#facilityName').val(item.name);
                $("#hi_SearchPageImg").val(item.img1);
                $("#hi_MapPageImg").val(item.img2);
                
                $('#searchPageImg').attr({ 'defaultsrc': getUrl(item.img1, 200, 1), 'src': getUrl(item.img1, 200, 1) }).closest('.photo-display').show().siblings('.photo-operating').hide();
                $('#mapPageImg').attr({ 'defaultsrc': getUrl(item.img2, 200, 1), 'src': getUrl(item.img2, 200, 1) }).closest('.photo-display').show().siblings('.photo-operating').hide();
                $('#imgEditArea').show();
                return;
            }
        });
    }

    function deleteData($item) {
        var id = $item.attr('data-id'),
            arr = rightDataList;
        for (var i in arr) {
            if (id == arr[i].id) {
                arr.splice(i, 1);
                break;
            }
        }
        $item.siblings().removeClass('active').end().remove();
        resetEditData();
    }

    function handleUploadifive() {

        // $("#searchPageImg").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        // App.uploadifive("up_SearchPageImg", "上传", 72, 72, "div_QueueForUploadify_SearchPageImg", App.img_folder, App.UpLoadType.File, function () {
        //   if (arguments[3] != null && arguments[2] != null) {
        //     var resJSON = eval('(' + arguments[3] + ')');
        //     if (resJSON.err == '') {
        //       var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //       App.imgLoad(upUrl, function (pw, ph) {
        //         if (pw != 72 || ph != 72) {
        //           window.alert("请上传72PX*72PX，大小在 100KB 以内的图片");
        //           return false;
        //         }
        //         MpTools.setPhotoVal("SearchPageImg", App.img_folder + "/" + resJSON.filePath);
        //       });
        //     }
        //     else {
        //       window.alert(resJSON.err);
        //     }
        //   }
        // });

        // $("#mapPageImg").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        // App.uploadifive("up_MapPageImg", "上传", 72, 72, "div_QueueForUploadify_MapPageImg", App.img_folder, App.UpLoadType.File, function () {
        //   if (arguments[3] != null && arguments[2] != null) {
        //     var resJSON = eval('(' + arguments[3] + ')');
        //     if (resJSON.err == '') {
        //       var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //       App.imgLoad(upUrl, function (pw, ph) {
        //         if (pw != 72 || ph != 72) {
        //           window.alert("请上传72PX*72PX，大小在 100KB 以内的图片");
        //           return false;
        //         }
        //         MpTools.setPhotoVal("MapPageImg", App.img_folder + "/" + resJSON.filePath);
        //       });
        //     }
        //     else {
        //       window.alert(resJSON.err);
        //     }
        //   }
        // });

        $('#removeSearchPageImgBtn').click(function () {
            // MpTools.setPhotoVal("SearchPageImg", '');
            $(this).siblings('img').attr({ 'defaultsrc': '', 'src': '' }).end().closest('.fileupload-new').hide().siblings('.photo-operating').show();
        });

        $('#removeMapPageImgBtn').click(function () {
            // MpTools.setPhotoVal("MapPageImg", '');
            $(this).siblings('img').attr({ 'defaultsrc': '', 'src': '' }).end().closest('.fileupload-new').hide().siblings('.photo-operating').show();
        });
    }

    function handEvent() {
        var $eleTarget = $('#imgListTarget'),
            del_icon = "<span class='mask'></span><a href='javasript:void(0);' title='删除图片' class='ui-icon ui-icon-trash'></a>";

        $('#imgListTarget').sortable({
            cursor: 'move',
            opacity: '0.6',
            scroll: false,
            placeholder: 'border-placeholder',
            update: function (event, ui) {
                var arr = [];
                $('#imgListTarget li').each(function () {
                    var id = $(this).attr('data-id');
                    rightDataList.forEach(function (item) {
                        if (id == item.id) {
                            arr.push(item);
                            return;
                        }
                    });
                });
                rightDataList = arr;
            }
        }).disableSelection();

        $('#imgListFrom li').click(function () {
            var $item = $(this).clone(true).unbind(),
                id = $item.attr('data-id'),
                classId = $item.attr('data-classId'),
                isEdit = false;
         
            rightDataList.forEach(function (item) {
                if (classId == item.classId) {
                    isEdit = true;
                    $('#divConfirm').modal('show');
                    return;
                }
            });
            if (isEdit) return false;
            $item.append(del_icon).appendTo($eleTarget).fadeIn();
            leftDataList.forEach(function (item) {
                if (classId == item.classId) {
                    rightDataList.push(item);
                    return;
                }
            });

        });

        $(document).on('click', '#imgListTarget li', function (event) {
            var $item = $(this),
                $target = $(event.target);

            if ($target.is('a.ui-icon-trash')) {
                deleteData($item);
            } else {
                $item.addClass('active').siblings().removeClass('active');
                setEditData($item);
                $itemEdit = $item;
            }
        });

        $('#btnSaveImg').click(function () {
            //debugger;
            var id = $itemEdit.attr('data-id'),
                name = $('#facilityName').val(),
                imgUrl1 = $('#hi_SearchPageImg').val(),
                imgUrl2 = $('#hi_MapPageImg').val();

            if (name == "")
            {
                App.showTips("名称不能为空");
                return;
            }
            if (imgUrl1 == "") {
                App.showTips("搜索页图标不能为空");
                return;
            }
            if (imgUrl2 == "") {
                App.showTips("地图页图标不能为空");
                return;
            }

            rightDataList.forEach(function (item) {
                if (id == item.id) {
                    item.name = name;
                    item.img1 = imgUrl1;
                    item.img2 = imgUrl2;
                    return;
                }
            });

            $itemEdit.find('img').attr('src', getUrl(imgUrl1,200,1));
            $itemEdit.find('p').text(name);
        });

        $('#btnCancleImg').click(function () {
            setEditData($itemEdit);
        });

        $('#btnCancle').click(function () {
            var arr = JSON.parse(editCachingData);
            traversingHtml(arr, $eleTarget, true);
            resetEditData();
        });

        $('#btnSave').click(subData);

        //图片 搜索页
        App.uploadifive("up_SearchPageImg", "上传", 56, 25, "div_QueueForUploadify_SearchPageImg", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 72 || ph != 72) { App.showTips("请上传72PX*72PX的图片"); return false; }

                        $('#searchPageImg').attr({ 'defaultsrc': getUrl(App.img_folder + "/" + resJSON.filePath, 200, 1), 'src': getUrl(App.img_folder + "/" + resJSON.filePath, 200, 1) }).closest('.photo-display').show().siblings('.photo-operating').hide();
                      //  $("#searchPageImg").attr("src", getUrl(App.img_folder + "/" + resJSON.filePath, 200, 1));
                        $("#hi_SearchPageImg").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });


        App.uploadifive("up_MapPageImg", "上传", 56, 25, "div_QueueForUploadify_MapPageImg", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 72 || ph != 72) { App.showTips("请上传72PX*72PX的图片"); return false; }

                        $('#mapPageImg').attr({ 'defaultsrc': getUrl(App.img_folder + "/" + resJSON.filePath, 200, 1), 'src': getUrl(App.img_folder + "/" + resJSON.filePath, 200, 1) }).closest('.photo-display').show().siblings('.photo-operating').hide();
                        //  $("#searchPageImg").attr("src", getUrl(App.img_folder + "/" + resJSON.filePath, 200, 1));
                        $("#hi_MapPageImg").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });



    }


    function subData()
    {
        var data = [];
        for (var i = 0; i <rightDataList.length; i++) {
            var d = {
                id: rightDataList[i].id,
                classId: rightDataList[i].classId,
                name: rightDataList[i].name,
                sort: (i+1),
                img1: rightDataList[i].img1,
                img2: rightDataList[i].img2
            }; 
            data.push(d);
        } 

        $.ajax({
            type: "POST",
            data: { model: data, mallId: mallId },
            url: "/Map/SetFacilityData",
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips(res.Msg || "操作成功");
                    location.reload();
                }
                else {
                    App.showTips(res.Msg || "操作失败");
                }
            },
            error: function (d) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

    }


    return {
        init: function () {
            getData();
          
        }
    }
})();