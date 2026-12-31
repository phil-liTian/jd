var mapFacility = function () {

    var initial = function () {
        $("#btnAdd").click(function () { facilityAdd(-999)});
        $("#btnSaveSort").click(facilitySort);
        console.log('123');
        
        // 加载设施列表数据
        loadFacilityList();
    }

    var loadFacilityList = function () {
        $.ajax({
            type: "GET",
            url: "/api/mp/Map/GetFacilityIndexData",
            data: { mallId: Tools.GetParam("MallID") },
            success: function (res) {
                if (res && res.d && res.d.FacilityList) {
                    var template = $('#facilityListTemplate').html();
                    var strHtml = nunjucks.renderString(template, {data: res.d.FacilityList});
                    $('#tbFacilityList').html(strHtml);
                    
                    // 初始化排序按钮状态
                    upDowmScrollPicRow("tb");
                } else {
                    $('#tbFacilityList').html('<tr><td colspan="7" style="text-align: center;">暂无数据</td></tr>');
                }
            },
            error: function () {
                $('#tbFacilityList').html('<tr><td colspan="7" style="text-align: center;">加载失败</td></tr>');
            }
        });
    }

    var ImgInit = function () {
        App.uploadifive("up_IconForSearch_file", "上传", 56, 25, "div_QueueIconForSearch", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 72 || ph != 72) { App.showTips("请上传72PX*72PX的图片"); return false; }
                        $("#img_IconForSearch").attr("src", getUrl(App.img_folder+"/"+resJSON.filePath, 200, 1));
                        $("#IconForSearch").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //初始列表图删除
        $('#btn_IconForSearch_del').click(function () {
            $("#img_IconForSearch").attr("src", App.FullDefaultSrc);
            $("#IconForSearch").val('');
        });

        if ($("#ID").val() > 0) {
            $("#img_IconForSearch").attr("defaultsrc", getUrl($("#IconForSearch").val(), 200, 1)).attr("src", getUrl($("#IconForSearch").val(), 200, 1));
        }
        else {
            $("#img_IconForSearch").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        }


        App.uploadifive("up_IconForMap_file", "上传", 56, 25, "div_QueueIconForMap", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 72 || ph != 72) { App.showTips("请上传72PX*72PX的图片"); return false; }
                        $("#img_IconForMap").attr("src",getUrl(App.img_folder+"/"+resJSON.filePath,200,1));
                        $("#IconForMap").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //初始列表图删除
        $('#btn_IconForMap_del').click(function () {
            $("#img_IconForMap").attr("src", App.FullDefaultSrc);
            $("#IconForMap").val('');
        });
        if ($("#ID").val() > 0) {
            $("#img_IconForMap").attr("defaultsrc", getUrl($("#IconForMap").val(), 200, 1)).attr("src", getUrl($("#IconForMap").val(), 200, 1));
        }
        else {
            $("#img_IconForMap").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        }
    }
    var ruleVali = function () {

        MallValiDate($('#formInfo'), {
            ClassID: {
                required:true,
            },
            Name: {
                required: true,
            },
            //IconForSearch: {
            //    required: true,
            //},
            //IconForMap: {
            //    required: true,
            //},
        },
        {
            ClassID: {
                required:"设施ID不能为空",
            },
            ShopID: {
                required: "请填写设施名称",
            },
            //IconForSearch: {
            //    required: "搜索页图标不能为空",
            //},
            //IconForMap: {
            //    required: "地图页图标不能为空",
            //},
        });

    }

    var getUrl = function (path, width, height) {
        return App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(path, width, height)
    }


    var facilityAdd = function (id) {
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "GET",
            data: {id: id},
            url: "/api/mp/Map/FacilityConfigEdit",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res == "" || (res.m !== 1 && !res.d))
                {
                    return;
                }
                
                // 使用Nunjucks模板渲染弹出框内容
                var template = $('#facilityEditTemplate').html();
                var html = nunjucks.renderString(template, {facility: res.d.facility});
                
                jetDialog(html, function (res) {
                    var form = $("#formInfo");
                    if (form.validate().form())
                    {
                        var formObj = form.serializeObject();
                        if (formObj.IconForSearch == "")
                        {
                            alert("搜索页图标不能为空");
                            return
                        }
                        if (formObj.IconForMap == "") {
                            alert("地图页图标不能为空");
                            return
                        }

                     //   formObj.IsDefault = formObj.IsDefault ==1;

                        SubFrom($("#formInfo"), "/api/mp/Map/FacilityConfigEditSave", formObj, function (res) {
                            if (res.Code == 1) {
                                App.showTips("操作成功");
                                location.reload();
                            }
                            else {
                                App.showTips(res.msg);
                            }
                        })

                    }

                }, { width: "600px", title: id > 0 ? "编辑公共设施" : "新增公共设施" });

                ImgInit();
                ruleVali();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        })

     
    }
    var facilitySort = function () {
        var posData = [];
        $("#tb tbody tr").each(function (k,v) {
            var va = $(v).find("td").eq(0).data("id");
            var d = { sid: va, sort: k + 1 };
            posData.push(d);
        })

        $.ajax({
            type: "POST",
            data: JSON.stringify({ listSort: posData }),
            contentType: "application/json, charset=utf-8",
            url: "/api/mp/Map/FacilitySort",
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips('操作成功');
                    location.reload();
                }
                else {
                    App.showTips(res.Msg || "操作失败");
                }
            }
        });



    }
    var MoveSoer = function (v, target) {
        var $tr = $(target).parents("tr");
        if ($tr.index() != 0 && v == 1) {
            $tr.fadeOut().fadeIn();
            var currRowNum = $tr.find("td:first").text();
            $tr.find("td:first").text($tr.prev().find("td:first").text());
            $tr.prev().find("td:first").text(currRowNum);
            $tr.prev().before($tr);
        }
        if (v == 2) {
            var $tr = $(target).parents("tr");
            $tr.fadeOut().fadeIn();
            var currRowNum = $tr.find("td:first").text();
            $tr.find("td:first").text($tr.next().find("td:first").text());
            $tr.next().find("td:first").text(currRowNum);
            $tr.next().after($tr);
        }

        upDowmScrollPicRow("tb");

    }

    var upDowmScrollPicRow = function (tableId) {
        var allTrs = $("#" + tableId + " tbody").find("tr");
        // 重置tr上移下移动状态
        if (allTrs.length > 1) {
            // 全部置为可移动
            allTrs.find("td[data-name='UpDownIcon'] a").removeAttr("disabled");
            var firstTr = $("#" + tableId + " tbody").find("tr:first");
            firstTr.find("td[data-name='UpDownIcon'] a:first").attr("disabled", "disabled");
            var lastTr = $("#" + tableId + " tbody").find("tr:last");
            lastTr.find("td[data-name='UpDownIcon'] a:last").attr("disabled", "disabled");
        }
    };


    var editState = function (id, state) {
        var msg = "";
        var s = -1;
        if (state == 1) {
            msg = "确认禁用此设施吗";
            s = 0;
        }
        else {
            msg = "确认启用此设施吗";
            s=1
        }

        jetDialog(msg, function () {
            $.ajax({
                type: "POST",
                data: { Id: id, state:s },
                url: "/api/mp/Map/SetFacilityConfigState",
                success: function (res) {
                    if (res.Code == 1) {
                        App.showTips('操作成功');
                        location.reload();
                    }
                    else {
                        App.showTips(res.msg||"操作失败");
                    }
                }
            });

        }, { width: "300px", title: "提示" });



    }

    /****
     * 弹出框 -> 弹出内容 | 确定回调事件 |
    ****/
    var jetDialog = function (_body, callback, options) {

        var _options = {
            title: "警告",
            width:""|| "50%",
            body: "" || _body,
            onOk: callback,
            onClose: close,
            btnOk: "确认",
            hideOk: false,
            btnClose: "取消",
            hideClose: false,
            clickShow: false,
            show: false,
            remote: false,
            backdrop: 'static',
            keyboard: true,
            style: '',
            mstyle: '',
            id:"jet1"
        };
     

        $.extend(_options, options);
        if ($("#" + _options.id).size() > 0) {
            alert("框已弹出！");
            return;
        }
        var $this = this;

        var $html = $('<div id="'+_options.id+'" class="modal fade" tabindex="-1" role="dialog"  aria-labelledby="exampleModalLabel">'
                                + '<div class="modal-dialog" style="width:' + _options.width + '  !important; ' + _options.style + ' " role="document">'
                                        + '<div class="modal-content">'  
                                            + ' <div class="modal-header">'  
                                              + ' <button type="button" class="close" data-dismiss="modal"></button>'
                                            + '<h4 class="modal-title">' + _options.title + '</h4>'
                                            + ' </div>'  
                                            + '<div myId="content" class="modal-body">'+_options.body+'</div>'  
                                            + '<div myId="dialog-btn" class="modal-footer"> </div>'  
                                        + '</div>'  
                                + '</div>'  
                            + ' </div>');

        var $okBtn = $('<button type="button" class="btn btn-primary">' + _options.btnOk + '</button>');
        var $cancelBtn = $('<button type="button" class="btn btn-default">' + _options.btnClose + '</button>');

        if (!_options.hideClose) {
            $html.find("div[myId='dialog-btn']").append($cancelBtn)
            $cancelBtn.unbind().bind("click", function () {
                _options.onClose();
            });
        };
        if (!_options.hideOk) {
            $html.find("div[myId='dialog-btn']").append($okBtn)
            $okBtn.unbind().bind("click", function () {
                _options.onOk();
            });
        };
      
        $("body").append($html);
        var obj = $("#" + _options.id);

        obj.modal(_options);
        obj.unbind().on("hidden.bs.modal", function () {
            obj.remove();
        });
        obj.modal('show');
        function close() {
            obj.modal('hide');
        };
    }
      

    //表单验证
    var MallValiDate= function (form, rule, msg) {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules:rule,
            messages:msg,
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
            },
            errorPlacement: function (error, element) {
                if (element.is(":checkbox"))
                    error.appendTo($("#chkTargetParent"));
                else
                    error.insertAfter(element);
            }
        });
    };
         
    var  SubFrom=function(form,url,formObj,callBack)
    {
        var pageContent = $('form');
        App.blockUI(form, false);
        $.ajax({
            type: "POST",
            data: formObj,
            url: url,
            success: callBack,
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    };


    return {
        init: initial,
        edit: facilityAdd,
        editState: editState,
        moveSoer: MoveSoer
    };
}()