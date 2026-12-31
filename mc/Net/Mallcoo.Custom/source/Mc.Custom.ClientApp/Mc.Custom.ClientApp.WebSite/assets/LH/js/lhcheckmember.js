var check = {
    checkMember: function () {
        var postData = {
            MallID: $mid,
            UID: util.getCookie("_uid")
        }
        invokeAPI($SiteDomain_Custom_API + "LH/CheckMember", postData, {
            successCallback: function (res) {
            },
            errorCallback: function (err) {
            }
        });
    }
};
check.checkMember();
