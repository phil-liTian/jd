var Edit = function () {


    //保存前验证
    var verify = function () {
        var flag = true;
        $(".help-block").each(function () {
            var html = $(this).html();
            if (html != "") {
                flag = false;
                return flag;
            }
        });
        console.log("verify flag=" + flag);
        return flag;
    }

    var form = $('#form');

    // 新增、编辑
    var postData = function () {
        var pageContent = $('.form');

        var ID = $("#ID").val();

        var MallIDList = [];
        var flag = true;
        $(".item_ope_line_wrap .item_ope_line").each(function (index, item) {
            var $that = $(this), indexValue = index, val = $that.find(".mg_input").val();
            if (!checking(val)) {
                MallIDList.push(val);
            }
        });
        App.blockUI(pageContent, false);
        // 表单数据
        var formData = form.serializeObject();

        formData.IsOpen = formData.IsOpen == 'on';

        var formDataT = {
            ID: ID,
            IsOpen: formData.IsOpen,
            MallIDList: MallIDList
        };
        //var postData = { formData: JSON.stringify(formDataT) };
        //console.log(postData);
        postData = JSON.stringify(formDataT);
        //App.unblockUI(pageContent);
        //return true;
        $.ajax({
            type: "POST",
            data: postData,
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/DiscountCore/HLLimitMallSetSave"),
            success: function (res) {
                if(res.e == 'success'){
                    App.unblockUI(pageContent);
                    alert("操作成功");
                    window.location.reload();
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                alert("操作失败");
                window.location.reload();
            }
        });
        //}
    }

    var refreshDom = function ($obj) {
        var $items = $obj.find(".item_ope_line"), name = $obj.closest(".wrap_item").find(".item_tit").html();
        $items.each(function (index, item) {
            var $this = $(this), $em = $this.find("em"), $ipnut = $this.find("input"), indexValue = index + 1;
            $em.html(indexValue);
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

    //初始化数据
    var handleEdit = function () {


        $(document).on("click", ".item_ope_btn", function () {
            var $this = $(this), $item = $this.closest(".item_ope").find(".item_ope_line_wrap"), indexValue = $item.find(".item_ope_line").length
            var content = doT.template($("#template").text());
            var dataInter = {
                "index": indexValue + 1,
                "name": "mallID_" + indexValue,
                "value": "",
            };
            $item.append(content(dataInter));
        });

        $(document).on("click", ".item_ope_del", function () {
            var $this = $(this), $item = $this.closest(".item_ope_line"), $wrap = $this.closest(".item_ope").find(".item_ope_line_wrap");
            $item.remove();
            refreshDom($wrap);
        });

        $('#btnClear').click(function () {
            closewin();
        });
        $('#btnSave').click(function () {
            postData();
        });

    }

    var signFigures = function (num, rank) {
        rank = rank || 6;
        if (!num) return (0);
        var sign = num / Math.abs(num);
        var number = num * sign;
        var temp = rank - 1 - Math.floor(Math.log10(number));
        var ans = 0.0;
        if (temp > 0) {
            ans = parseFloat(number.toFixed(temp));
        }
        else if (temp < 0) {
            ans = Math.round(number / Math.pow(10, temp)) * temp;
        }
        else {
            ans = Math.round(number);
        }
        return (ans * sign);
    };

    var checking = function (score, price) {
        var errMsg = "";
        var reg1 = /^[1-9]+[0-9]*$/;//请输入大于0的整数
        if (score == "") {
            errMsg += "数必填|";
        }
        else if (!reg1.test(score)) {
            errMsg += "数请输入大于0的整数|";
        }
        if (errMsg.length > 0) { errMsg = errMsg.substring(0, errMsg.length - 1) }
        return errMsg.length > 0;
    }

    return {
        init: function () {
            handleEdit();
        },
    };
}();
