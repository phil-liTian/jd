
var unselected_shopIdList = [];
//最终返回的商家ID
var seller_shopIdList = [];
var List = function () {
    var pageContent = $('#divList');
    var shopList = [];
    var getList = function (pageIndex) {
        var postData = {
            jsFunc: "List.getList",
            pageIndex: pageIndex,
            mallID: Tools.GetParam("mallID"),
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesShopGroup/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };


    var form = $("#formEdit");
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span',
            errorClass: 'help-block',
            focusInvalid: true,
            ignore: '',
            rules: {
                Name: {
                    required: true,
                    nameLen: true,
                    nameSymbol: true,
                },
            },
            messages: {
                Name: {
                    required: "请输入名称",
                    nameLen: "名称最多只能10个字符",
                    nameSymbol: "请输入中文、英文或者数字",
                },
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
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

        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnPostSave").click(function () {
            save();
        });

        jQuery.validator.addMethod('nameLen', function (value, element) { if (value.length > 10) return false; return true; }, '名称最多只能10个字符');//!false
        jQuery.validator.addMethod('nameSymbol', function (value, element) { return charCodeSymbol(value) }, '请输入中文、英文或者数字');//!false

        //选择商家数据
        $("#seller_DivModal").click(function () {
            showShopSeller();
        });
        getSelectedShopList([]);
    }

    //执行修改状态操作
    var del = function (id) {
        if (!confirm("删除后将不可恢复，是否继续？"))
            return false;
        var rqData = {
            id: id,
            mallID: Tools.GetParam("mallID")
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Sales/SalesShopGroup/Delete",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success) {
                        App.showTips("删除成功");
                        getList();
                    }
                    else {
                        App.showTips(res.err);
                    }
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        //$("#btnConfirm").unbind("click");
    }

    //获取已选择的商户
    var getSelectedShopList = function (list) {
        $.ajax({
            url: "/Sales/SalesShopGroup/GetSelectedShopList",
            type: "POST",
            data: {
                mallID: Tools.GetParam("mallID"),
                selectedShopID: list
            },
            success: function (res) {
                if (res.data != null) {
                    unselected_shopIdList = res.data;
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            }
        });

    }
    //选择商户
    var showShopSeller = function () {
        var pageContent = $('#seller_DivModal');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //url: "/Seller/SelBusiness/Index?mallId=" + Tools.GetParam("mallID"),
            //url: "@WebConfig.SiteDomain_PMSN" + "Seller/SelBusiness/GetShopItem",
            url: $("#hidSiteDomain_MP").val()+"SelBusiness/Index?mallId=" + Tools.GetParam("mallID"),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(pageContent);
                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    };

    //编辑弹出
    var edit = function (id) {
        $('#divEdit').modal("show");

        //清除数据
        form[0].reset();
        $(".has-Business-Select-Num").html(0);
        seller_shopIdList = [];

        editInitData(id);
    }

    //编辑加载数据
    var editInitData = function (id) {
        $('#id').val(id);
        $('#hxTitles').text("编辑");
        if (id == 0) {
            $('#hxTitles').text("新增");
            getSelectedShopList([]);
            return;
        }
        $.ajax({
            url: "/Sales/SalesShopGroup/GetData",
            type: "POST",
            data: { id: id, mallID: Tools.GetParam("mallID") },
            success: function (res) {
                if (res.data != null) {
                    $('#name').val(res.data.Name);
                    $(".has-Business-Select-Num").html(res.data.ShopIDLists.length);
                    seller_shopIdList = res.data.ShopIDLists;
                    getSelectedShopList(res.data.ShopIDLists);
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            }
        });

    }

    //保存
    var save = function () {
        if (form.validate().form()) {
            if (!this.seller_shopIdList.length > 0) {
                App.showTips("请选择开户商家");
                return;
            }
            var data = form.serializeObject();
            data.MallID = $('#mallID').val();
            data.ShopIDLists = this.seller_shopIdList;

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var postData = {
                formData: JSON.stringify(data),
                mallID: $('#mallID').val()
            };
            $.ajax({
                url: "/Sales/SalesShopGroup/DoEdit",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        $('#divEdit').modal("hide");
                        App.showTips("操作成功", 2500, function () {
                            getList();
                        });
                    }
                    else {
                        App.showTips(res.err || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }


    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        edit: edit,
        save: save,
        del: del,
    };
}();
//字符长度
function charCodeLen(str) {
    var len = 0;
    for (var i = 0; i < str.length; i++) {
        if (str.charCodeAt(i) > 127 || str.charCodeAt(i) == 94) {
            len += 2;
        } else {
            len++;
        }
    }
    return len;
}
//验证不能有特殊符号
function charCodeSymbol(str) {
    var req = /^[^~!@#$%^&*()_+{}:"<>?！￥……（）——：“《》？\[\];',.\/，。、]+$/;
    return req.test(str);
}
//数字: 48 - 57
//小写字母: 97 - 122
//大写字母: 65 - 90