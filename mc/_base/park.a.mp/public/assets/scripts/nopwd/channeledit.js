var Edit = function () {


    var form = $('#formEdit');

    // 新增、编辑
    var postData = function () {
        //if (form.validate().form()) {
        var pageContent = $('.form');
        
        var arr = [];
        var arrAdd = [];
        var flag = true;
        $(".wrap_item").each(function () {
            var $this = $(this), name = $this.find(".item_tit").text().replace("：", ""), $items = $this.find(".item_ope_line");
            $items.each(function (index, item) {
                var $that = $(this), indexValue = $that.attr("data-value"), name = $that.find("[data-name='name']").val(), desc = $that.find("[data-name='desc']").val()
                id = $that.attr("data-id"), auth = $that.find("[data-name='auth']").val();
                if (!$that.hasClass("dis_none") && name == "") {
                    flag = false;
                    App.showTips("支付方式名称不能为空", 4000);
                    return flag;
                }

                arr.push({
                    ID: id,
                    Name: name,
                    Desc: desc,
                    Auth: auth,
                    IsDel: $that.hasClass("dis_none")
                });

                if (id == 0) {
                    arrAdd.push({
                        ID: id,
                        Name: name,
                        Desc: desc,
                        Auth: auth,
                        IsDel: $that.hasClass("dis_none")
                    });
                }
            });
        });
        if (!flag) { return false; }

        App.blockUI(pageContent, false);

        //if (arrAdd.length > 0) {
        //    DataAdd(arrAdd)
        //}

        // var postData = {
        //     list: arr
        // };
        // console.log(postData);
        //return true;
        $.ajax({
            type: "POST",
            data: JSON.stringify({list: arr}),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/NoPwd/DoChannelEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.e == 'success') {
                    App.showTips(res.e == 'success' ? "保存成功！" : res.err, 1500, function () {
                        if (res.e == 'success') {
                            return;
                        }
                        $(".tips_wrap").hide();
                        //window.location.reload();
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });
        //}
        
    }

    var DataAdd = function (arrAdd) {
        var postData = {
            list: arrAdd
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/NoPwd/ChannelEditPost"),
            success: function (res) {
                console.log('DataAdd保存成功!');
            },
            error: function (res) {
               console.log('DataAdd保存失败，请重试!');
            }
        });
    }

    var refreshDom = function ($obj) {
        var $items = $obj.find(".item_ope_line:not('.dis_none')");
        $items.each(function (index, item) {
            var $this = $(this), $em = $this.find("em"), $ipnut = $this.find("input"), indexValue = index + 1;
            $em.html(indexValue);
            $ipnut.eq(0).attr("name", "name_" + indexValue);
            $ipnut.eq(1).attr("desc", "desc_" + indexValue);
        });
    }

    function closewin() {
        if (navigator.userAgent.indexOf("Firefox") != -1 || navigator.userAgent.indexOf("Chrome") != -1) {
            window.location.href = "about:blank";
            window.close();
        } else {
            window.opener = null;
            window.open("", "_self");
            window.close();
        }

    }

    var getList = function () {
        var pageContent = $('.form');
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/NoPwd/GetChannelList"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.e == 'success') {
                   
                    try {
                        var data = JSON.parse(res.data);
                        if (data != null && data.length > 0) {
                            data.forEach(function (item, index) {
                                item.index = index + 1;
                                item.Desc = item.Desc || '';
                                item.Auth = item.Auth || '';
                                item.name_Name = "name_" + item.index;
                                item.name_Desc = "desc_" + item.index;
                                item.name_Auth = "auth_" + item.index;
                            })
                            console.log(data)
                            var content = doT.template($("#template").text());
                            $(".item_ope_line_wrap").append(content(data));
                        }
                       
                    } catch(e){ }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('获取失败，刷新请重试!');
            }
        });
    }

    var getListNew = function () {
        var pageContent = $('.form');
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/NoPwd/GetChannelListNew"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.e == 'success') {
                    // $(".item_ope_line_wrap").html(res);
                    var mockData = {
                        authChannelList: [
                            { value: 1, name: '支付宝' },
                            { value: 2, name: '微信无感' },
                            { value: 5, name: '银联' },
                            { value: 4, name: '招行' },
                            { value: 6, name: '白条无感支付' },
                            { value: 7, name: '微信支付分停车' }
                        ],
                        list: res.d
                    }

                    // 表格模板
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'item_ope_line_wrap',
                        templateId: 'channel-list-template',
                        data: mockData,
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('获取失败，刷新请重试!');
            }
        });
    }

    var handle = function () {

        //getList();
        getListNew()

        $(document).on("click", ".item_ope_btn", function () {
            var $this = $(this), $item = $this.closest(".item_ope").find(".item_ope_line_wrap"), indexValue = $item.find(".item_ope_line").length + 1
                , name = $this.closest(".wrap_item").find(".item_tit").text().replace("：", "");
           
            var dataInter = [{
                "ID": "",
                "index": indexValue,
                "name_Name": "name_" + indexValue,
                "naem_Desc": "desc_" + indexValue,
                "Name": "",
                "Desc": "",
                "Auth":"",
            }];
            var content = doT.template($("#template").text());
            $item.append(content(dataInter));
        });


        $(document).on("click", ".item_ope_del", function () {
            var $this = $(this), $item = $this.closest(".item_ope_line"), $wrap = $this.closest(".item_ope").find(".item_ope_line_wrap")
                , id = $item.attr("data-id");
            if (id > 0) {
                $item.addClass("dis_none");
            } else {
                $item.remove();
            }
           
            refreshDom($wrap);
        });

        $('#btnClear').click(function () {
            closewin();
        });
        $('#btnSave').click(function () {
            //if (!verify()) {
            //    return;
            //}
            postData();
        });


    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
           
        },
    };

}();