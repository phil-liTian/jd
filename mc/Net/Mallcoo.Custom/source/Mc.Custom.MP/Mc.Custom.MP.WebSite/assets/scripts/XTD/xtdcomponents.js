var xtdcomponents = function () {
    var init = function () {
       // $('.make-switch').bootstrapSwitch();
        //初始化图片组件
        App.uploadifive("confirmImgUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传2MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 688) {
                        //    window.alert("请上传宽度为688px的图片");
                        //    return false;
                        //}
                        //if (ph != 1036) {
                        //    window.alert("请上传高度为1036px的图片");
                        //    return false;
                        //}
                        $("#confirmImg").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
                        $("#confirmImgUrl").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //初始化图片组件
        App.uploadifive("contentPictureImgUploadify", "上传", 56, 25, "divQueueForcontentPictureImgUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传2MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 688) {
                        //    window.alert("请上传宽度为688px的图片");
                        //    return false;
                        //}
                        //if (ph != 1036) {
                        //    window.alert("请上传高度为1036px的图片");
                        //    return false;
                        //}
                        $("#contentPictureImg").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
                        $("#contentPictureImgUrl").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $(document).ajaxComplete(function () {
            $("[data-toggle='tooltip']").tooltip();
        });
    }
    ///弹出地址框
    var doshowConfirmContent = function (code, content, index) {
        var pageContent = $('#divComContent');
        App.blockUI(pageContent, false);
        if (code == 5) {
            $("#contentPictureImg").attr("src", $("#contentPictureImg").attr("defaultsrc"))
            $(":input", "#divConfirmConFrom")
                .not(":button", ":reset", "hidden", "submit")
                .val("")
                .removeAttr("checked")
                .removeAttr("selected");
            if (handleEdit5Validate) {
                $("#divConfirmConFrom .has-error").removeClass("has-error");
                handleEdit5Validate.resetForm()
            }
               
            if (content) {
                $("#divConfirmConFrom #confirmCode").val(code)
                $("#divConfirmConFrom #confirmConIndex").val(index)
                $("#divConfirmConFrom #contentName").val(index)
                $("#contentPictureImg").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(content.picture, 180, 1));
                $("#contentPictureImgUrl").val(content.picture);
                $("#divConfirmConFrom #contentBonus").val(content.bonus);
                $("#divConfirmConFrom #contentPrice").val(content.price);
                $("#divConfirmConFrom #contentLinkUrl").val(content.link)
            }
            $("#divConfirmCon_FuncItem").modal("show");
            App.unblockUI(pageContent);
        } else if (code == 1||code==9) {
            $("#confirmImg").attr("src", $("#confirmImg").attr("defaultsrc"))
            $(":input", "#divConfirmFrom")
                .not(":button", ":reset", "hidden", "submit")
                .val("")
                .removeAttr("checked")
                .removeAttr("selected");
            if (handleEdit1Validate) {
                $("#divConfirmFrom .has-error").removeClass("has-error");
                handleEdit1Validate.resetForm()
            }
            $("#divConfirm_FuncItem #btnConfirm").data("code", code)
            if (content) {
                $("#divConfirmFrom #confirmCode").val(code)
                $("#divConfirmFrom #confirmIndex").val(index)
                $("#confirmTitle").val(content.title)
                $("#confirmImg").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(content.imgUrl, 180, 1));
                $("#confirmImgUrl").val(content.imgUrl)
                $("#confirmLinkUrl").val(content.link)
            }
            $("#divConfirm_FuncItem").modal("show");
            App.unblockUI(pageContent);
        } else if (code == 2) {
            $(":input", "#divConfirmNewsFrom")
                .not(":button", ":reset", "hidden", "submit")
                .val("")
                .removeAttr("checked")
                .removeAttr("selected");
            if (handleEdit2Validate) {
                $("#divConfirmNewsFrom .has-error").removeClass("has-error");
                handleEdit2Validate.resetForm()
            }
            if (content) {
                $("#confirmNewsIndex").val(index)
                $("#newsTitle").val(content.title)
                $("#btnName").val(content.btnName)
                $("#newsLinkUrl").val(content.link)
            }
            $("#divConfirmNews_FuncItem").modal("show");
            App.unblockUI(pageContent);
        } else if (code == 4) {
            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                url: Menu.siteDomain_Shopping_MP + "ProductModule/List?mallID=" + Menu.mallID,
                success: function (res) {
                    $("#divSelect_FuncItem #hxTitle").text("选择商品");
                    $("#divShowSelect").html(res)
                    $("#divSelect_FuncItem").modal("show")
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                    App.unblockUI(pageContent);
                }
            });
        } else if (code == 6) {
            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                url: Menu.siteDomain_Tuan_MP + "TuanPop/PopList?mallId=" + Menu.mallID,
                success: function (res) {
                    $("#divShowTuanList").html(res);
                    $("#divShowTuan").modal("show")
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                    App.unblockUI(pageContent);
                }
            });
        }

    }
    //弹出框保存内容
    var doAddConfirmContent = function (code) {
        if (code == 1) {
            handleEdit1()
            var selectCode = $("#divConfirm_FuncItem #btnConfirm").data("code");
            var form = $("#divConfirmFrom")
            if (form.validate().form()) {
                var code = $("#confirmCode").val()
                var index = $("#confirmIndex").val()
                var confirmTitle = $("#confirmTitle").val()
                var confirmLinkUrl = $("#confirmLinkUrl").val()
                var confirmImg = $("#confirmImgUrl").val()
                var confirmImgUrl = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(confirmImg, 60, 1)
                var list = getCurItemList(selectCode)
                if (index) {
                    list[index] = {
                        title: confirmTitle,
                        link: confirmLinkUrl,
                        imgUrl: confirmImg
                    }
                } else {
                    list.push({
                        title: confirmTitle,
                        link: confirmLinkUrl,
                        imgUrl: confirmImg
                    })
                }
                formatTable(selectCode, list)
                $("#divConfirm_FuncItem").modal('hide')
            } else {
                console.log("验证未通过")
            }
        } else if (code == 5) {
            handleEdit5()
            var form = $("#divConfirmConFrom")
            if (form.validate().form()) {
                var formData = form.serializeObject();
                var list = getCurItemList(5)
                var index = formData.confirmConIndex
                if (formData.confirmConIndex) {
                    list[index] = {
                        name: formData.contentName,
                        picture: formData.contentPictureImgUrl,
                        bonus: formData.contentBonus,
                        price: formData.contentPrice,
                        link: formData.contentLinkUrl
                    }
                } else {
                    list.push({
                        name: formData.contentName,
                        picture: formData.contentPictureImgUrl,
                        bonus: formData.contentBonus,
                        price: formData.contentPrice,
                        link: formData.contentLinkUrl
                    })
                } 
                formatTable(5, list)
                $("#divConfirmCon_FuncItem").modal('hide')
            }
        } else if (code == 2) {
            handleEdit2()
            var form = $("#divConfirmNewsFrom")
            if (form.validate().form()) {
                var formData = form.serializeObject();
                var list = getCurItemList(2)
                var index = formData.confirmNewsIndex
                if (formData.confirmNewsIndex) {
                    list[index] = {
                        title: formData.newsTitle,
                        btnName: formData.btnName,
                        link: formData.newsLinkUrl
                    }
                } else {
                    list.push({
                        title: formData.newsTitle,
                        btnName: formData.btnName,
                        link: formData.newsLinkUrl
                    })
                }
                formatTable(2, list)
                $("#divConfirmNews_FuncItem").modal('hide')
            }

        }
    }
    var headerBannerTemplate = "{{if(it!=null){}}"
        + "{{for(var i in it){}}"
        + " <tr>"
        + "        <td>{{=(parseInt(i)+1)}}</td>"
        + "                  <td><img style='width:60px;' src='{{= App.ImgBaseURL + App.img_folder + '/'+ App.getNewImage(it[i].imgUrl, 60, 1)}}'/><input type='hidden' value='{{=it[i].imgUrl}}'></td>"
        + "                 <td class='white-space'>{{=it[i].title}}</td>"
        + "                     <td class='white-space'>{{=it[i].link}}</td>"
        + "                     <td><a href='javascript: void(0);' target='_self' class='c-sort-row' onclick = 'xtdcomponents.moveUpFuncItem({{=i}},1,this)'><i class='fa fa-angle-up'></i></a><a href='javascript:void(0);' class='c-sort-row'onclick='xtdcomponents.moveDownFuncItem({{=i}},1,this)'><i class='fa fa-angle-down'></i></a></td>"
        + "                     <td><a href='javascript: void(0); ' class='btn default btn-xs purple' onclick = 'xtdcomponents.editFuncItem({{=i}},1); '><i class='icon-edit'></i>编辑</a><a href='javascript: void (0); ' class='btn default btn-xs black'  onclick = 'xtdcomponents.delFuncItem({{=i}},1);'><i class='icon-trash'></i>删除</a></td>"
        + "              </tr>"
        + "               {{}}}"
        + "               {{}}}";
    var H5BannerTemplate = "{{if(it!=null){}}"
        + "{{for(var i in it){}}"
        + " <tr>"
        + "        <td>{{=(parseInt(i)+1)}}</td>"
        + "                  <td><img style='width:60px;' src='{{= App.ImgBaseURL + App.img_folder + '/'+ App.getNewImage(it[i].imgUrl, 60, 1)}}'/><input type='hidden' value='{{=it[i].imgUrl}}'></td>"
        + "                 <td class='white-space'>{{=it[i].title}}</td>"
        + "                     <td class='white-space'>{{=it[i].link}}</td>"
        + "                     <td><a href='javascript: void(0);' target='_self' class='c-sort-row' onclick = 'xtdcomponents.moveUpFuncItem({{=i}},9,this)'><i class='fa fa-angle-up'></i></a><a href='javascript:void(0);' class='c-sort-row'onclick='xtdcomponents.moveDownFuncItem({{=i}},9,this)'><i class='fa fa-angle-down'></i></a></td>"
        + "                     <td><a href='javascript: void(0); ' class='btn default btn-xs purple' onclick = 'xtdcomponents.editFuncItem({{=i}},9); '><i class='icon-edit'></i>编辑</a><a href='javascript: void (0); ' class='btn default btn-xs black'  onclick = 'xtdcomponents.delFuncItem({{=i}},9);'><i class='icon-trash'></i>删除</a></td>"
        + "              </tr>"
        + "               {{}}}"
        + "               {{}}}";
    var goodsContentTemplate = "{{if(it!=null){}}"
        + "{{for(var i in it){}}"
        + " <tr>"
        + "        <td>{{=(parseInt(i)+1)}}</td>"
        + "                  <td><img style='width:60px;' src='{{= App.ImgBaseURL + App.img_folder + '/'+ App.getNewImage(it[i].picture, 60, 1)}}'/><input type='hidden' value='{{=it[i].picture}}'></td>"
        + "                 <td class='white-space'>{{=it[i].name}}</td>"
        + "                     <td>{{=it[i].bonus}}</td>"
        + "                     <td>{{=it[i].price}}</td>"
        + "                     <td class='white-space'>{{=it[i].link}}</td>"
        + "                     <td><a href='javascript: void(0);' target='_self' class='c-sort-row' onclick = 'xtdcomponents.moveUpFuncItem({{=i}},5,this)'><i class='fa fa-angle-up'></i></a><a href='javascript:void(0);' class='c-sort-row'onclick='xtdcomponents.moveDownFuncItem({{=i}},5,this)'><i class='fa fa-angle-down'></i></a></td>"
        + "                     <td><a href='javascript: void(0); ' class='btn default btn-xs purple' onclick = 'xtdcomponents.editFuncItem({{=i}},5); '><i class='icon-edit'></i>编辑</a><a href='javascript: void (0); ' class='btn default btn-xs black'  onclick = 'xtdcomponents.delFuncItem({{=i}},5);'><i class='icon-trash'></i>删除</a></td>"
        + "              </tr>"
        + "               {{}}}"
        + "               {{}}}";
    var newsContentTemplate = "{{if(it!=null){}}"
        + "{{for(var i in it){}}"
        + " <tr>"
        + "        <td>{{=(parseInt(i)+1)}}</td>"
        + "                 <td class='white-space'>{{=it[i].title}}</td>"
        + "                 <td>{{=it[i].btnName}}</td>"
        + "                     <td class='white-space'>{{=it[i].link}}</td>"
        + "                     <td><a href='javascript: void(0);' target='_self' class='c-sort-row' onclick = 'xtdcomponents.moveUpFuncItem({{=i}},2,this)'><i class='fa fa-angle-up'></i></a><a href='javascript:void(0);' class='c-sort-row'onclick='xtdcomponents.moveDownFuncItem({{=i}},2,this)'><i class='fa fa-angle-down'></i></a></td>"
        + "                     <td><a href='javascript: void(0); ' class='btn default btn-xs purple' onclick = 'xtdcomponents.editFuncItem({{=i}},2); '><i class='icon-edit'></i>编辑</a><a href='javascript: void (0); ' class='btn default btn-xs black'  onclick = 'xtdcomponents.delFuncItem({{=i}},2);'><i class='icon-trash'></i>删除</a></td>"
        + "              </tr>"
        + "               {{}}}"
        + "               {{}}}";
    var mcGoodsContentTemplate = "{{if(it!=null){}}"
        + "{{for(var i in it){}}"
        + " <tr>"
        + "        <td>{{=it[i].id}}</td>"
        + "                  <td><img style='width:60px;' src='{{= App.ImgBaseURL +'mc/'+ App.getNewImage(it[i].picture, 200, 1)}}'/><input type='hidden' value='{{=it[i].picture}}'></td>"
        + "                 <td class='white-space'>{{=it[i].name}}</td>"
        + "                     <td>{{=it[i].bonus}}</td>"
        + "                     <td>{{=it[i].price}}</td>"
        + "                     <td><a href='javascript: void(0);' target='_self' class='c-sort-row' onclick = 'xtdcomponents.moveUpFuncItem({{=i}},4,this)'><i class='fa fa-angle-up'></i></a><a href='javascript:void(0);' class='c-sort-row'onclick='xtdcomponents.moveDownFuncItem({{=i}},4,this)'><i class='fa fa-angle-down'></i></a></td>"
        + "                     <td><a href='javascript: void (0); ' class='btn default btn-xs black'  onclick = 'xtdcomponents.delFuncItem({{=i}},4);'><i class='icon-trash'></i>删除</a></td>"
        + "              </tr>"
        + "               {{}}}"
        + "               {{}}}";

    var mcTuanContentTemplate = "{{if(it!=null){}}"
        + "{{for(var i in it){}}"
        + " <tr>"
        + "        <td>{{=it[i].id}}</td>"
        + "                  <td><img style='width:60px;' src='{{= App.ImgBaseURL + App.img_folder + '/'+ App.getNewImage(it[i].picture, 200, 1)}}'/><input type='hidden' value='{{=it[i].picture}}'></td>"
        + "                 <td class='white-space'>{{=it[i].name}}</td>"
        + "                     <td>{{=it[i].price}}</td>"
        + "                     <td><a href='javascript: void(0);' target='_self' class='c-sort-row' onclick = 'xtdcomponents.moveUpFuncItem({{=i}},6,this)'><i class='fa fa-angle-up'></i></a><a href='javascript:void(0);' class='c-sort-row'onclick='xtdcomponents.moveDownFuncItem({{=i}},6,this)'><i class='fa fa-angle-down'></i></a></td>"
        + "                     <td><a href='javascript: void (0); ' class='btn default btn-xs black'  onclick = 'xtdcomponents.delFuncItem({{=i}},6);'><i class='icon-trash'></i>删除</a></td>"
        + "              </tr>"
        + "               {{}}}"
        + "               {{}}}";


    //排序-上
    var moveUpFuncItem = function (index, code, obj) {
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getCurItemList(code)
            list[index] = list.splice(index - 1, 1, list[index])[0];
            formatTable(code, list)
        }
    }
    //排序-下
    var moveDownFuncItem = function (index, code, obj) {
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getCurItemList(code)
            list[index] = list.splice(index + 1, 1, list[index])[0];
            formatTable(code, list)
        }
    }
    //编辑
    var editFuncItem = function (index, code)
    {
        var list = getCurItemList(code)
        if (list[index])
        {
            doshowConfirmContent(code, list[index], index)
        }
    }
    //删除
    var delFuncItem = function (index, code)
    {
        var list = getCurItemList(code)
        list.splice(index,1)
        formatTable(code, list)
    }
    //格式化表格
    var formatTable = function (code, list) {
        console.log(code, list)
        if (code == 1) {
            $("#divFuncItems_FocusPhoto table tbody").empty()
            var doTTemplate = doT.template(headerBannerTemplate);
            console.log(doTTemplate(list))
            $("#divFuncItems_FocusPhoto table tbody").append(doTTemplate(list));
            $("#divFuncItems_FocusPhoto table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
            $("#divFuncItems_FocusPhoto table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
            $("#focusPhotoLength").val(list.length)
        } else if (code == 5) {
            $("#divFuncItems_GoodsList table tbody").empty()
            var doTTemplate = doT.template(goodsContentTemplate);
            console.log(doTTemplate(list))
            $("#divFuncItems_GoodsList table tbody").append(doTTemplate(list));
            $("#divFuncItems_GoodsList table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
            $("#divFuncItems_GoodsList table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
            $("#goodsLength").val(list.length)
        } else if (code == 2) {
            $("#divFuncItems_newsList table tbody").empty()
            var doTTemplate = doT.template(newsContentTemplate);
            console.log(doTTemplate(list))
            $("#divFuncItems_newsList table tbody").append(doTTemplate(list));
            $("#divFuncItems_newsList table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
            $("#divFuncItems_newsList table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
            $("#newsLength").val(list.length)
        } else if (code == 4) {
            $("#divFuncItems_MCGoodsList table tbody").empty()
            var doTTemplate = doT.template(mcGoodsContentTemplate);
            console.log(doTTemplate(list))
            $("#divFuncItems_MCGoodsList table tbody").append(doTTemplate(list));
            $("#divFuncItems_MCGoodsList table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
            $("#divFuncItems_MCGoodsList table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
            $("#mcGoodsLength").val(list.length)
        } else if (code == 6) {
            $("#divFuncItems_TuanList table tbody").empty()
            var doTTemplate = doT.template(mcTuanContentTemplate);
            console.log(doTTemplate(list))
            $("#divFuncItems_TuanList table tbody").append(doTTemplate(list));
            $("#divFuncItems_TuanList table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
            $("#divFuncItems_TuanList table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
            $("#tuanLength").val(list.length)
        } else if(code==9){
            $("#divFuncItems_H5Banner table tbody").empty()
            var doTTemplate = doT.template(H5BannerTemplate);
            console.log(doTTemplate(list))
            $("#divFuncItems_H5Banner table tbody").append(doTTemplate(list));
            $("#divFuncItems_H5Banner table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
            $("#divFuncItems_H5Banner table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
            $("#focusH5BannerLength").val(list.length)
        }
    }
    //获取
    var getCurItemList = function (code) {
        var curList = []
        if (code == 1) {//获取头组件banner
            $("#divFuncItems_FocusPhoto table tbody tr").each(function () {
                var title = $(this).find("td:eq(2)").text()
                var link = $(this).find("td:eq(3)").text()
                var imgUrl = $(this).find("td:eq(1) input").val()
                curList.push({
                    title: title,
                    link: link,
                    imgUrl: imgUrl
                })
            })
        } else if (code == 5) {
            $("#divFuncItems_GoodsList table tbody tr").each(function () {
                var name = $(this).find("td:eq(2)").text()
                var bonus = $(this).find("td:eq(3)").text()
                var price = $(this).find("td:eq(4)").text()
                var link = $(this).find("td:eq(5)").text()
                var picture = $(this).find("td:eq(1) input").val()
                curList.push({
                    name: name,
                    picture: picture,
                    bonus: bonus,
                    price: price,
                    link: link
                })
            })
        } else if (code == 2) {
            $("#divFuncItems_newsList table tbody tr").each(function () {
                var title = $(this).find("td:eq(1)").text()
                var btnName = $(this).find("td:eq(2)").text()
                var link = $(this).find("td:eq(3)").text()
                curList.push({
                    title: title,
                    btnName: btnName,
                    link: link
                })
            })
        } else if (code == 4) {
            $("#divFuncItems_MCGoodsList table tbody tr").each(function () {
                var name = $(this).find("td:eq(2)").text()
                var bonus = $(this).find("td:eq(3)").text()
                var price = $(this).find("td:eq(4)").text()
                var link = $(this).find("td:eq(5)").text()
                var picture = $(this).find("td:eq(1) input").val()
                var id = $(this).find("td:eq(0)").text()
                curList.push({
                    name: name,
                    picture: picture,
                    bonus: bonus,
                    price: price,
                    id: id,
                })
            })
        } else if (code == 6) {
            $("#divFuncItems_TuanList table tbody tr").each(function () {
                var name = $(this).find("td:eq(2)").text()
                var price = $(this).find("td:eq(3)").text()
                var picture = $(this).find("td:eq(1) input").val()
                var id = $(this).find("td:eq(0)").text()
                curList.push({
                    name: name,
                    picture: picture,
                    price: price,
                    id: id,
                })
            })
        } else if (code==9) {
            $("#divFuncItems_H5Banner table tbody tr").each(function () {
                var title = $(this).find("td:eq(2)").text()
                var link = $(this).find("td:eq(3)").text()
                var imgUrl = $(this).find("td:eq(1) input").val()
                curList.push({
                    title: title,
                    link: link,
                    imgUrl: imgUrl
                })
            })
        }
        return curList
    }
    //弹出框的表单提交
    var handleEdit1Validate;
    var handleEdit1 = function () {
        var form = $("#divConfirmFrom")
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        handleEdit1Validate=form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                //confirmTitle: {
                //    required: true,
                //    maxlength: 20,
                //},
                confirmImgUrl: {
                    required: true
                },
                //confirmLinkUrl: {
                //    required: true
                //},
            },

            messages: {
                //confirmTitle: {
                //    required: "请输入标题"
                //},
                confirmImgUrl: {
                    required: "请上传图片"
                },
                //confirmLinkUrl: {
                //    required: "请输入跳转链接"
                //}
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

    }
    var handleEdit2Validate;
    var handleEdit2 = function () {
        var form = $("#divConfirmNewsFrom")
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        handleEdit2Validate=form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                newsTitle: {
                    required: true
                },
                btnName: {
                    required: true,
                    maxlength: 4,
                },
                newsLinkUrl: {
                    required: true
                },
            },

            messages: {
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

    }
    var handleEdit5Validate;
    var handleEdit5 = function () {
        var form = $("#divConfirmConFrom")
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        handleEdit5Validate=form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                contentName: {
                    required: true,
                    maxlength: 20,
                },
                contentPictureImgUrl: {
                    required: true
                },
                contentBonus: {
                    required: true,
                    number: true,
                    contentBonus:true
                },
                contentPrice: {
                    required: true,
                    number: true,
                    contentPrice: true
                },
                contentLinkUrl: {
                    required: true,
                }
            },

            messages: {
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
        // 判断浮点数value是否大于0
        jQuery.validator.addMethod("contentBonus", function (value, element) {
            var bonus = $("#divConfirmConFrom #contentBonus").val()
            return /(^[1-9]\d*$)/.test(bonus);
        }, "请输入一个正确的积分值");
        // 判断浮点数value是否大于0
        jQuery.validator.addMethod("contentPrice", function (value, element) {
            var price = $("#divConfirmConFrom #contentPrice").val()
            return /^(([1-9]\d*)|\d)(\.\d{1,2})?$/.test(price); 
        }, "请输入一个正确的价格");


    }
    ///验证表单
    var handleEdit = function (code) {
        var form = $("#contentFrom")
        var rules = {}
        var messages = {}
        if (code == 1) {
            rules = {
                focusPhotoLength: {
                    required: true,
                    //range: [3, 7],
                }
            }
            messages = {
                focusPhotoLength: {
                    required: "Banner图必须上传",
                    //range: "Banner图必须介于3-6之间"
                }
            }
        }
        else if (code == 2) {
            rules = {
                newsLength: {
                    required: true,
                    min: 1,
                }
            }
            messages = {
                newsLength: {
                    required: "消息必须上传",
                    min: "最少上传一条滚屏消息"
                }
            }
        } else if (code == 3) {
            rules = {
                name: {
                    maxlength: 10
                },
                title: {
                    required: true
                },
                picture: {
                    required: true
                },
                timeArea: {
                    required: true
                },
                speakerName:
                {
                    required: true
                },
                link: {
                    required: true
                }
            }
            messages = {
                title: {
                    required: "直播标题必须填写"
                },
                picture: {
                    required: "直播图片必须上传"
                },
                timeArea: {
                    required: "直播时间必须选择"
                },
                speakerName: {
                    required: "主播名字必须填写"
                },
                link: {
                    required: "主播链接必须填写"
                }
            }
        } else if (code == 5) {
            rules = {
                name: {
                    maxlength: 10
                },
                goodsLength: {
                    required: true,
                    range: [3, 6],
                },
                moreLink: {
                    required: true,
                },
                backgroundImg: {
                    CheckBackgroundImg: true
                }
            }
            messages = {
                goodsLength: {
                    required: "内容必须添加",
                    range: "内容数量必须介于3-6之间",
                },
                moreLink: {
                    required: "查看更多打开内容必须填写"
                }
            }
            // 判断浮点数value是否大于0
            jQuery.validator.addMethod("CheckBackgroundImg", function (value, element) {
                var isDefaultBackGroundImg = $("#isDefaultBackGroundImg").is(':checked')
                console.log(isDefaultBackGroundImg, "isDefaultBackGroundImg")
                return isDefaultBackGroundImg || value;
            }, "请选择背景图");

        } else if (code == 4) {
            rules = {
                name: {
                    maxlength: 10
                },
                mcGoodsLength: {
                    required: true,
                    range: [3, 6],
                },
                moreLink: {
                    required: true,
                },
                backgroundImg: {
                    CheckBackgroundImg: true
                }

            }
            messages = {
                mcGoodsLength: {
                    required: "内容必须添加",
                    range: "内容数量必须介于3-6之间",
                },
                moreLink: {
                    required: "查看更多打开内容必须填写"
                }
            }
            // 判断浮点数value是否大于0
            jQuery.validator.addMethod("CheckBackgroundImg", function (value, element) {
                var isDefaultBackGroundImg = $("#isDefaultBackGroundImg").is(':checked')
                console.log(isDefaultBackGroundImg, "isDefaultBackGroundImg")
                return isDefaultBackGroundImg || value;
            }, "请选择背景图");

        } else if (code == 8) {
            rules = {
                link: {
                    required: true,
                },
                floatIcon: {
                    required: true,
                }
            }
            messages = {
                link: {
                    required: "打开内容必须填写"
                },
                floatIcon: {
                    required: "图标必须上传"
                }
            }

        } else if (code==6) {
            rules = {
                moreLink: {
                    required: true,
                },
                tuanTimeArea: {
                    required: true,
                },
                tuanLength: {
                    required: true,
                    min:3,
                }
            }
            messages = {
                link: {
                    required: "打开内容必须填写"
                },
                tuanTimeArea: {
                    required: "秒杀时间必须填写"
                },
                tuanLength: {
                    required: "秒杀内容必须填写",
                    min:"内容数量不能小于三条"
                }
            }

        }
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: rules,

            messages: messages,

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });


    }
    var addFunction = function (code,obj)
    {
        var pageContent = $('#divComContent');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: Menu.mallID,
            code: code
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/xtd/ComponentView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divComContent').html(res);
                    if (obj) {
                        $(obj).addClass("active").parent("li").siblings("li").find("a").removeClass("active")
                    }
                } else {
                    App.showTips('暂无数据');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('暂无数据');
            }
        });

    }
    //删除图片
    var delConfirmImg = function (obj) {
        var $imgInput = $(obj).siblings("input")
        var $img = $(obj).parent().siblings(".fileupload-new").find("img")
        $imgInput.val("");
        $img.attr("src", $img.attr("defaultsrc"))
    }
    //保存
    var save = function (code) {
        handleEdit(code)
        if (!$("#contentFrom").validate().form()) {
            return
        }
        var pageContent = $('#divComContent');
        App.blockUI(pageContent, false);
        var formData = $("#contentFrom").serializeObject();
        console.log("formData", formData)
        var paraData = {
            ID: formData.ID,
            MallID: formData.MallID,
            ComponentCode: formData.ComponentCode,
        }
        var content = {}
        if (code == 1)//头组件
        {
            content = {
                name: formData.name,
                isShowNotice: formData.isShowNotice == "on",
                isShowMedal: formData.isShowMedal == "on",
                isShowAboutClearPoints: formData.isShowAboutClearPoints == "on",
                isShowStandardMedal: formData.isShowStandardMedal == "on",
                isShowAuthWechatPoints: formData.isShowAuthWechatPoints == "on",
                isShowTencentCustomerService: formData.isShowTencentCustomerService=="on",
                bannerList: getCurItemList(code)
            }
        } else if (code == 3) {//直播组件
            var timeArea = formData.timeArea.split('~');
            content = {
                name: formData.name,
                icon: formData.componentIcon,
                content: {
                    title: formData.title,
                    picture: formData.picture,
                    speakerName: formData.speakerName,
                    startTime: timeArea[0],
                    endTime: timeArea[1],
                    link: formData.link
                }
            }
        } else if (code == 4 || code == 5) {
            content = {
                name: formData.name,
                //icon: formData.componentIcon,
                //mainTitle: formData.mainTitle,
                //subTitle: formData.subTitle,
                backgroundImg: formData.isDefaultBackGroundImg == "on" ? formData.defaultBackgroundImg : formData.backgroundImg,
                moreLink: formData.moreLink
            }
            var list = getCurItemList(code)
            if (code == 5) {
                content.contentList = list
            } else if (code == 4) {
                content.contentList = []
                list.forEach(function (item) {
                    content.contentList.push(item.id);
                });
            }
        } else if (code == 2) {
            content = getCurItemList(2)
        } else if (code == 6) {
            var list = getCurItemList(code)
            var timeArea = formData.tuanTimeArea.split('~');
            content = {
                moreLink: formData.moreLink,
                startTime: timeArea[0],
                endTime: timeArea[1]
            }
            content.contentList = []
            list.forEach(function (item) {
                content.contentList.push(item.id);
            });
        } else if (code == 7) {
            content = {
                moreLink: formData.moreLink,
            }
        } else if (code == 8) {
            content = {
                link: formData.link,
                floatIcon: formData.floatIcon,
                title: formData.title
            }
        } else if (code == 9) {
            content = {
                bannerList: getCurItemList(code)
            }
        } else if (code == 10) {
            content = {
                downGradeTitle:formData.downGradeTitle,
                downGradeLink: formData.downGradeLink,
                expiredBounsLink: formData.isShowIndex == "on"?formData.expiredBounsLink:"",
                isShowIndex: formData.isShowIndex == "on" ? true : false,
                isShowGiftIndex: formData.isShowGiftIndex == "on" ? true : false,
                isShowPointList: formData.isShowPointList == "on" ? true : false,
                expiredBounsLinkByGiftIndex: formData.isShowGiftIndex == "on" ? formData.expiredBounsLinkByGiftIndex : "",
                expiredBounsLinkByPointList: formData.isShowPointList == "on" ? formData.expiredBounsLinkByPointList : ""
            }
        }
        paraData.ComponentContent = JSON.stringify(content)
        console.log("paraData", paraData)
        $.ajax({
            type: "POST",
            data: paraData,
            url: "/xtd/EditComponent",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500);
                    loaddivComTools(formData.ComponentCode)
                } else {
                    App.showTips('操作失败');
                }
               
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败');
            }
        });
    }
    var loadMcGoosList = function (idList) {
        console.log(idList, "idList")
        if (!idList)
        {

            return
        }
        postData = {
            MallID: Menu.mallID,
            ProductIDs: idList
        }
        var list=[]
        $.ajax({
            type: "POST",
            xhrFields: { withCredentials: true },
            dataType:"json",
            data:postData,
            url: Menu.siteDomain_Shopping_MPAPI+"MallProductApi/GetProductListByIds",
            success: function (res) {
                if (res.Code == 1 && res.Data) {
                    res.Data.sort(function (a, b) {
                        return idList.indexOf(a.ProductID.toString()) - idList.indexOf(b.ProductID.toString());
                    });
                    res.Data.forEach(function (item) {
                        list.push({
                            id: item.ProductID,
                            name: item.ProductName,
                            picture: item.Photo,
                            bonus: item.Points,
                            price: item.Price,
                        });
                    })
                    xtdcomponents.formatTable(4, list)
                }
            },
            error: function (res) {
               // App.showTips('加载数据失败!');
            }
        });
    }
    var loaddivComTools = function (componentCode) {
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: Menu.mallID,
            componentCode: componentCode
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/xtd/SelectComponent",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divComTools').html(res);
                    //$(obj).addClass("active").parent("li").siblings("li").find("a").removeClass("active")
                } else {
                    App.showTips('暂无数据');
                }
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('暂无数据');
            }
        });

    }
    var loadMcTuanList = function (idList) {
        console.log(idList, "idList")
        if (!idList) {

            return
        }
        postData = {
            idList: idList
        }
        var list = []
        $.ajax({
            type: "POST",
            dataType: "json",
            data: postData,
            url: "GetTuanListByIds",
            success: function (res) {
                if (res.success == 1 && res.data) {
                    var data = JSON.parse(res.data)
                    data.Tuans = data.Tuans||[]
                    data.Tuans.sort(function (a, b) {
                        return idList.indexOf(a.ID.toString()) - idList.indexOf(b.ID.toString());
                    });
                    console.log(data,"data")
                    data.Tuans.forEach(function (item) {
                               list.push({
                                   id: item.ID,
                                   name: item.Name,
                                   picture: item.SmallImage || item.BigImage,
                                   price: item.Price,
                        })

                    });
                    xtdcomponents.formatTable(6, list)
                }
            },
            error: function (res) {
                // App.showTips('加载数据失败!');
            }
        });
    }
    //选择背景图
    var isDefaultBackGroundImg = function (obj) {
        var value = $(obj).val()
        console.log(value)
        if (value == "on") {
            $("#backgroundImgDiv").hide()
            $("#selectBackgroundImgDiv").show()
        } else {
            $("#backgroundImgDiv").show()
            $("#selectBackgroundImgDiv").hide()
        }
    }
    //确认团购
    var doAddTuanContent = function () {
        var selectedTuan = confirmTuanOn();
        if (!selectedTuan) {
            return
        }
        var list = xtdcomponents.getCurItemList(6)
        var isSome = list.some(function (item) {
            return item.id == selectedTuan.ID
        })
        if (isSome) {
            App.showTips('不能重复选择团购!');
            return
        }
        list.push({
            id: selectedTuan.ID,
            name: selectedTuan.TuanName,
            picture: selectedTuan.SmallImage || selectedTuan.BigImage,
            price: selectedTuan.Price,
        })
        xtdcomponents.formatTable(6, list)
        $("#divShowTuan").modal('hide')
    }
     //清空组件内容
    var del = function (code) {
        var paraData = {
            mallId: Menu.mallID,
            code: code,
        }
        if (confirm("确定清空该组件配置吗?"))
        {
            var pageContent = $("#contentFrom");
            App.unblockUI(pageContent, false)
              $.ajax({
            type: "POST",
            data: paraData,
                  url: "/xtd/DelComponent",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500);
                    addFunction(code)
                } else {
                    App.showTips('操作失败');
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败');
            }
        });
        }
    }
    return {
        init: function () {
            debugger;
            init()
            //handleEdit()
            //addFunction()
            //handleEdit1()
            //handleEdit2()
            //handleEdit5()
            loaddivComTools()
            //addFunction("新天地-小程序-首页-头部组件")
        },
        doshowConfirmContent: doshowConfirmContent,
        doAddConfirmContent: doAddConfirmContent,
        moveUpFuncItem: moveUpFuncItem,
        moveDownFuncItem: moveDownFuncItem,
        editFuncItem: editFuncItem,
        delFuncItem: delFuncItem,
        addFunction: addFunction,
        save: save,
        delConfirmImg: delConfirmImg,
        getCurItemList: getCurItemList,
        formatTable: formatTable,
        loadMcGoosList: loadMcGoosList,
        isDefaultBackGroundImg: isDefaultBackGroundImg,
        doAddTuanContent: doAddTuanContent,
        loadMcTuanList: loadMcTuanList,
        loaddivComTools: loaddivComTools,
        del: del
    }
}()