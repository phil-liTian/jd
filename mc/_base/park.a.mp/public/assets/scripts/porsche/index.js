var _warpItem = "";
var _template = "";
var Edit = function () {
    var folder = "mc";
    
    var form = $('#form');

    var postData = function () {
        var pageContent = $('.form');
            
        var arr = [];
        var tipString = ""
        var flag = true;
        $(".fieldItem").each(function () {
            var $this = $(this), $item = $this.find(".fieldName"), id = $item.attr("data-id"), name = $item.attr("data-name")
            var ThirdParkId = $("[data-name='ThirdParkId_" + id + "']").val()
            var province = $("[data-name='province_" + id + "']").val()
            var city = $("[data-name='city_" + id + "']").val()
            var district = $("[data-name='district_" + id + "']").val()
            var MCAddress = $("[data-name='address_" + id + "']").val()
            var latitude = $("[data-name='latitude_" + id + "']").val()
            var longtitude = $("[data-name='longtitude_" + id + "']").val()
            var openTime = $("[data-name='openTime_" + id + "']").val()
            var closeTime = $("[data-name='closeTime_" + id + "']").val()
            var maxFeePerDay = $("[data-name='maxFeePerDay_" + id + "']").val()
            var otherFee = $("[data-name='otherFee_" + id + "']").val()
            var entranceFreeTime = $("[data-name='entranceFreeTime_" + id + "']").val()
            if (ThirdParkId == "" || province == "" || city == "" || district == "" || MCAddress == ""
                || latitude == "" || longtitude == "" || openTime == "" || closeTime == ""
                || maxFeePerDay == "" || otherFee == "" || entranceFreeTime == "") {
                tipString += "【数据都是必填，请检查每一项】";
                flag = false
                return
            }
            arr.push({
                MCPID: id,
                MCPName: name,
                ThirdParkId: ThirdParkId,
                province: province,
                city: city,
                district: district,
                MCAddress: MCAddress,
                latitude: latitude,
                longtitude: longtitude,
                openTime: openTime,
                closeTime: closeTime,
                onlinePay: $("[data-name='IsOpen_" + id + "']").closest(".switch-animate").hasClass("switch-on") ? 1 : 0,
                maxFeePerDay: maxFeePerDay,
                otherFee: otherFee,
                entranceFreeTime: entranceFreeTime,
            });
            console.log('arr', arr);
        });
        if (!flag) {
            App.showTips(tipString, 5000);
            return
        }
        // 表单数据
        var formData = form.serializeObject();
        formData.PBParkMapping = arr;
        var postData = { formData: JSON.stringify(formData) };
        console.log(postData);
        App.blockUI(pageContent, false);
        //return
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Porsche/BaseInfoSave"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        window.location.reload();
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
        
    }


    //初始化数据
    var handleEdit = function () {

        //保存数据
        $('#btnSave').click(function () {
            postData();
        });

        $(document).on("click", ".item_ope_del", function () {
            var $this = $(this), $item = $this.closest(".fieldItem"), $wrap = $this.closest(".item_ope").find(".item_ope_line_wrap");
            $item.remove();
            //refreshDom($wrap);
        });

        //Inputmask("hh:mm:ss").mask($("[data-name^='openTime_']"));
        //Inputmask("hh:mm:ss").mask($("[data-name^='closeTime_']"));

    }

    var refreshDom = function ($obj) {
        var $items = $obj.find(".item_ope_line");
        $items.each(function (index, item) {
            var $this = $(this), $em = $this.find("em"), $ipnut = $this.find("input"), indexValue = index + 1;
            $em.html(indexValue);
            $ipnut.eq(0).attr("name", "ThirdParkId_" + indexValue);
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

    return {
        init: function () {
            handleEdit();

        }
    };
}();