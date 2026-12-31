var index = {
    get: function () {
        var postData = {
            ID: 1,
            Name: "jack"
        }
        invokeAPI($SiteDomain_API + "test/GetTest", postData, {
            successCallback: function (res) {
                var resStr = JSON.stringify(res);
                $("#btn_CallAPI_Result").html(resStr);
            }
        })
    },
    init: function () {
        $(document).tapDelegate("#btn_CallAPI", function () {
            index.get();
        })
    }
}