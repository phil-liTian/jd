var ProductEdit = function () {

    var GetSkip = function () {;
        if ($('#ProductTypeID').val() == "") {
            alert("请选择分类");
            return false;
        }
        if ($('#IsLast').val() != "1") {
            alert("请选择下一级分类");
            return false;
        }
        var strhref = "/Product/ShopProductEdit?typeid=" + $('#ProductTypeID').val() + "&shopid=" + $('#shopID').val() + "&t=" + $("#ProductPrepaidType").val();
        $('#btnAgreen').attr("href", strhref);

    }

    return {
        init: function () {
            window.GetSkip = GetSkip;
        }
    };

}();