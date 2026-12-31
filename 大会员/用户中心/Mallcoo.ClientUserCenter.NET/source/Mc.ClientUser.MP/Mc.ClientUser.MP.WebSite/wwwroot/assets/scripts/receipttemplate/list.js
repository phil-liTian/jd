var List = function () {
    var editData = { ID: 0 };
    var shopTimer = null;
    var shopSearchTimer = null;
    var count = 0;
    var mo = 1;
    var pic_img = null;

    function resetEditData() {
        editData.ID = 0;
        editData.ShopID = 0;
        editData.ShopName = '';
        editData.ShopCode = '';
        editData.IsMallReceipt = false;
        editData.InnerTemplatePhoto = '';
        editData.InnerRemark = '';
        editData.CustomerTemplatePhoto = '';
        editData.CustomerRemark = '';
    }

    function searchData(pageIndex) {
        var rqData = "mallID=" + $('#MallID').val() + "&shopName=" + encodeURIComponent($('#ShopName').val() || '') + "&pageIndex=" + (pageIndex || 1) + "&pageSize=20&jsfunc=searchData";
        App.blockUI($('#list').closest('.portlet'), false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ReceiptTemplate/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                $('#list').html(res);
                App.unblockUI($('#list').closest('.portlet'));
            }
        });
    }

    // 店铺候选结果缓存（关键词级，会话内有效），减少 ShopSearch 调用
    var shopCache = {};

    // 统一查询入口：命中缓存直接返回，未命中才调接口并写缓存
    function queryShop(name, callback) {
        var key = $('#MallID').val() + '_' + name;
        if (shopCache[key] !== undefined) {
            callback(shopCache[key]);
            return;
        }
        $.ajax({
            type: "POST",
            data: { mallID: $('#MallID').val(), name: name },
            url: "/ReceiptTemplate/ShopSearch",
            success: function (res) {
                shopCache[key] = res;
                callback(res);
            }
        });
    }

    function renderShopResult(box, res) {
        box.empty();
        if (res.shops && res.shops.length > 0) {
            $(res.shops).each(function () {
                var d = $('<div style="padding:5px 10px;cursor:pointer;"></div>').text(this.Name + '（ID:' + this.ID + (this.ShopCode ? '，编号:' + this.ShopCode : '') + '）');
                d.data('shop', this);
                box.append(d);
            });
        } else {
            box.append('<div style="padding:5px 10px;">无匹配店铺</div>');
        }
        box.show();
    }

    // 列表搜索栏店铺候选下拉（至少2个字符才触发；选中后立即查询；不选候选直接点搜索=模糊查询）
    function searchShopList() {
        var name = $.trim($('#ShopName').val());
        var box = $('#shopSearchResult');
        if (name.length < 2) {
            box.hide();
            return;
        }
        clearTimeout(shopSearchTimer);
        shopSearchTimer = setTimeout(function () {
            queryShop(name, function (res) { renderShopResult(box, res); });
        }, 500);
    }

    // 编辑弹窗店铺候选下拉（至少2个字符才触发）
    function shopSearch() {
        var name = $.trim($('#txtShopName').val());
        var box = $('#shopResult');
        if (name.length < 2) {
            box.hide();
            return;
        }
        clearTimeout(shopTimer);
        shopTimer = setTimeout(function () {
            queryShop(name, function (res) { renderShopResult(box, res); });
        }, 500);
    }

    function selectShop(shop) {
        editData.ShopID = shop.ID;
        editData.ShopName = shop.Name;
        editData.ShopCode = shop.ShopCode || '';
        $('#txtShopName').val(shop.Name);
        $('#txtShopCode').val(editData.ShopCode);
        $('#txtShopID').val(shop.ID);
        $('#shopResult').hide();
    }

    // make-switch 开关状态设置（本站为 bootstrap-switch v2：方法名 setState，需调在 .make-switch 包装 div 上）
    function setMallReceipt(checked) {
        var wrapper = $('#chkIsMallReceipt').closest('.make-switch');
        if (wrapper.length > 0 && typeof $.fn.bootstrapSwitch === 'function') {
            wrapper.bootstrapSwitch('setState', checked, true);
        } else {
            $('#chkIsMallReceipt').prop('checked', checked);
        }
    }

    function uploadImage(fileInput, callback) {
        var file = fileInput.files[0];
        if (!file) {
            return;
        }
        var formData = new FormData();
        formData.append("file", file);
        formData.append("folder", "sp_mall");
        formData.append("UpLoadFileType", 1);
        $.ajax({
            url: App.UploadBaseURL,
            type: "POST",
            data: formData,
            beforeSend: function (xhr) {
                xhr.setRequestHeader('SSOCookie', document.cookie)
            },
            processData: false,
            contentType: false,
            success: function (res) {
                if (res.filePath) {
                    callback(res.filePath);
                }
            }
        });
    }

    // 库内规范：带 sp_mall/ 前缀、不含 i1 域名（对齐 CsTicketPhoto）。展示时去掉重复前缀再拼环境 ImgBaseURL。
    function normalizeStorePath(filePath) {
        if (!filePath) return '';
        var p = String(filePath).replace(/^sp_mall\//i, '');
        return App.img_folder + '/' + p;
    }
    function photoForCdn(photo) {
        if (!photo) return '';
        return String(photo).replace(/^sp_mall\//i, '');
    }
    // 图片直连 i1 图片服务（与标准客服台积分同款：ImgBaseURL + sp_mall/ + getNewImage 宽高规格）
    function getImageUrl(photo, width, height) {
        var raw = photoForCdn(photo);
        return App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + raw, width, height);
    }

    function rotate_img() {
        var _deg = count * 90;
        pic_img.style.webkitTransform = 'rotate(' + _deg + 'deg) scale(' + mo + ')';
    }

    function previewImg(photo, width, height) {
        if (!photo) {
            return;
        }
        count = 0;
        mo = 1;
        pic_img = $('#imgPreview')[0];
        pic_img.style.webkitTransform = 'rotate(0deg) scale(1)';
        pic_img.src = getImageUrl(photo, width || 1400, height || 1400);
        $('#divPreview').modal('show');
    }

    function addContent(elem) {
        if (elem) {
            var tr = $(elem);
            editData.ID = parseInt(tr.data('id'));
            editData.ShopID = tr.data('shopid');
            editData.ShopName = tr.data('shopname');
            editData.ShopCode = tr.data('shopcode');
            editData.IsMallReceipt = tr.data('ismallreceipt') == 1;
            editData.InnerTemplatePhoto = tr.data('innerphoto');
            editData.InnerRemark = tr.data('innerremark');
            editData.CustomerTemplatePhoto = tr.data('customerphoto');
            editData.CustomerRemark = tr.data('customerremark');
            $('#txtShopName').val(editData.ShopName).prop('disabled', true);
            $('#txtShopCode').val(editData.ShopCode);
            $('#txtShopID').val(editData.ShopID);
            setMallReceipt(editData.IsMallReceipt);
            $('#txtInnerRemark').val(editData.InnerRemark || '');
            $('#txtCustomerRemark').val(editData.CustomerRemark || '');
            $('#imgInnerPreview').attr('src', editData.InnerTemplatePhoto ? getImageUrl(editData.InnerTemplatePhoto, 400, 400) : '');
            $('#imgCustomerPreview').attr('src', editData.CustomerTemplatePhoto ? getImageUrl(editData.CustomerTemplatePhoto, 400, 400) : '');
        } else {
            resetEditData();
            $('#formInfo')[0].reset();
            $('#txtShopName').prop('disabled', false);
            $('#txtShopID').val('');
            setMallReceipt(false);
            $('#imgInnerPreview').attr('src', '');
            $('#imgCustomerPreview').attr('src', '');
        }
        $('#shopResult').hide();
        $('#divEdit').modal('show');
    }

    function delContent(id) {
        $('#divConfirm').modal('show');
        $("#btnOK").unbind().bind("click", function () {
            $.ajax({
                type: "POST",
                data: { id: id, mallID: $('#MallID').val() },
                url: "/ReceiptTemplate/Delete",
                success: function (res) {
                    $('#divConfirm').modal('hide');
                    App.showTips(res.success ? '删除成功' : (res.err || '删除失败'));
                    if (res.success) {
                        searchData();
                    }
                }
            });
        });
    }

    function handleEdit() {
        // 列表搜索栏店铺候选
        $('#ShopName').on('input propertychange', searchShopList);
        $('#btnSearch').click(function () {
            searchData();
        });
        $('#shopSearchResult').on('click', 'div', function () {
            $('#ShopName').val($(this).data('shop').Name);
            $('#shopSearchResult').hide();
            searchData();
        });
        $('#txtShopName').on('input propertychange', shopSearch);
        $('#shopResult').on('click', 'div', function () {
            selectShop($(this).data('shop'));
        });
        $(document).click(function (e) {
            if (!$(e.target).closest('#txtShopName').length && !$(e.target).closest('#shopResult').length) {
                $('#shopResult').hide();
            }
            if (!$(e.target).closest('#ShopName').length && !$(e.target).closest('#shopSearchResult').length) {
                $('#shopSearchResult').hide();
            }
        });

        $('#fileInner').change(function () {
            uploadImage(this, function (filePath) {
                editData.InnerTemplatePhoto = normalizeStorePath(filePath);
                $('#imgInnerPreview').attr('src', getImageUrl(editData.InnerTemplatePhoto, 400, 400));
            });
        });
        $('#fileCustomer').change(function () {
            uploadImage(this, function (filePath) {
                editData.CustomerTemplatePhoto = normalizeStorePath(filePath);
                $('#imgCustomerPreview').attr('src', getImageUrl(editData.CustomerTemplatePhoto, 400, 400));
            });
        });

        $('.left-deg').click(function () {
            --count;
            if (count == -4) { count = 0; }
            rotate_img();
        });
        $('.right-deg').click(function () {
            ++count;
            if (count == 4) { count = 0; }
            rotate_img();
        });
        $('.zoom-in').click(function () {
            mo = mo + 0.2;
            rotate_img();
        });
        $('.zoom-out').click(function () {
            mo = mo - 0.2;
            if (mo < 0.2) { mo = 0.2; }
            rotate_img();
        });

        $('#btnConfirm').click(function () {
            if (!(editData.ID > 0) && !editData.ShopID) {
                App.showTips('请选择店铺');
                return;
            }
            if (!editData.InnerTemplatePhoto) {
                App.showTips('请上传对内模板图片');
                return;
            }
            if (!editData.CustomerTemplatePhoto) {
                App.showTips('请上传对客模板图片');
                return;
            }
            var data = {
                ID: editData.ID || 0,
                MallID: parseInt($('#MallID').val()),
                ShopID: editData.ShopID || 0,
                ShopName: editData.ShopName || '',
                ShopCode: editData.ShopCode || '',
                IsMallReceipt: $('#chkIsMallReceipt').is(':checked'),
                InnerTemplatePhoto: editData.InnerTemplatePhoto,
                InnerRemark: $('#txtInnerRemark').val(),
                CustomerTemplatePhoto: editData.CustomerTemplatePhoto,
                CustomerRemark: $('#txtCustomerRemark').val()
            };
            $.ajax({
                type: "POST",
                data: "&postData=" + encodeURIComponent(JSON.stringify(data)),
                url: "/ReceiptTemplate/Save?mallID=" + $("#MallID").val(),
                success: function (res) {
                    if (res.success) {
                        $('#divEdit').modal('hide');
                        searchData();
                    } else {
                        App.showTips(res.err || '保存失败');
                    }
                }
            });
        });
    }

    return {
        editData: editData,
        init: function () {
            handleEdit();
            searchData();
            window.searchData = searchData;
        },
        searchData: searchData,
        addContent: addContent,
        delContent: delContent,
        previewImg: previewImg
    };
}();
