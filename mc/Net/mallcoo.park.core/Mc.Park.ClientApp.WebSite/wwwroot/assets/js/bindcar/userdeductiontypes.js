var parkid = util.getQueryString('pid');
var plateno = util.getQueryString('plateno');
var formanage = util.getQueryString('formanage');
var path = decodeURIComponent(util.getQueryString('path'));

var userdeductiontypes = {
    init: function () {
        $(document).on("click", ".feebar .item", function () {
            $(this).toggleClass("cur");
        });

        $(document).on("click", ".feebar .js_item", function () {
            $(this).toggleClass("cur");
        });
    }
}

var BindUserDeductionTypes = function () {
    var deductionTypes = [];
    $(".cur").each(function () {
        deductionTypes.push($(this).attr("data-value"));
    });

    var postData = {
        MallID: $mid,
        AllowDeductionTypes: JSON.stringify(deductionTypes)
    };
    invokeAPI($SiteDomain_API + "BindCar/BindUserDeductionTypesV3", postData, {
        successCallback: function (res) {
            if (res.m == 1) {
                newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                return;
            }
        }
    });
};

$("#confirm").click(function () {
    BindUserDeductionTypes();
});


//$(function () {
//    if (formanage == "true") {
//        $("#confirm").html("确认");
//    }
//});
