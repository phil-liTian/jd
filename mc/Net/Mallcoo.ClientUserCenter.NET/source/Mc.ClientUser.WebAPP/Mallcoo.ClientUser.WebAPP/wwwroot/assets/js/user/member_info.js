
////省
var province = $("#province").mobiscroll().list({
    mode: "scroller",
    display: "bottom",
    lang: "zh",
    placeholder: "省份",
    inputClass: "con-inpu",
    showInput: false,
    onSelect: function (id) {
        console.log('aaaaaaa')
        invokeAPI($SiteDomain_Home_API + "Region/GetList", { ParentID: 0 }, {
            successCallback: function (res) {
                console.log(res);
            }
        })
        var prov = $("#txtProvince").attr("data-val");
        $("#txtProvince").attr("data-val", id);
        $("#txtProvince").html('ss');
    }
});

$(document).tapDelegate('#txtProvince', function () {
    console.log('txtProvince');
    province.mobiscroll('show');
});
////市

////区




$(document).tapDelegate('.tab-close', function () {
    console.log('mask')
    $('.tab-eidt,.mask').hide();
});