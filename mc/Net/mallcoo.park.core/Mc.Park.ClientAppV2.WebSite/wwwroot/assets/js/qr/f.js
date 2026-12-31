var poid = 0;
var paytype = 0;
var parkfee_ofl = {
    excute: function (res) {
        if (res != null) {
            poid = res.ID;
            paytype = res.PayType;
            $("#plate").text(res.PlateNo);
            if (res.PlateNo == '') {
                $('#plate').parent().find('strong').text('小票号');
                $("#plate").text(res.Barcode);
            }
            $("#entrytime").text(res.EntryTime);
            $("#parkingminutes").text(revert(res.ParkingMinutes));
            var parkingFee = parseFloat(res.ParkingFee / 100.0);
            var needPayAmount = parseFloat(res.NeedPayAmount / 100.0);
            $("#parkingfee").text(parkingFee > 0 ? parkingFee : 0);
            $("#needPay").text(needPayAmount > 0 ? needPayAmount : 0);

            $("#hdentotal").val(needPayAmount);

            if (res.ParkingFee == 0) {
                $("#btnPay").addClass("disabled");
            }
            else {
                $("#btnPay").removeClass("disabled");
            }

            $(".carPark-container").show();

            // 首次直接调起支付
            //parkfee_ofl.pay();
        }
    },
    pay: function () {
        var orderPrice = $("#hdentotal").val();
        if (orderPrice <= 0) {
            lib.showError("支付金额小于等于0元不需要支付");
            return;
        }
        $("#btnPay").addClass("disabled");

        var postData = {
            paytype: paytype,
            parkid: parkid,
            poid: poid,
            queryString: queryString,
        };

        $.ajax({
            type: "POST",
            url: CreateWholeUrl("/Qr_PayParkFee"),
            data: postData,
            dataType: "json",
            success: function (res) {
                if (res.success == true) {
                    app.gotoPage(res.url);
                    $("#btnPay").removeClass("disabled");
                }
                else {
                    var url = $SiteDomain + "/" + $mid + "/Error/Error?msg=" + res.message + "&pid=" + parkid;
                    app.gotoPage(url);
                    $("#btnPay").removeClass("disabled");
                }
            },
            error: function () {
                $("#btnPay").removeClass("disabled");
            }
        });
    }
}

$('#btnPay').click(function () {
    parkfee_ofl.pay();
});