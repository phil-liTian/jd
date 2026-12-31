var hl_common = {
    MallID: $mid,
    init: function () {
        this.getMallName();
    },
    getMallName: function () {
        var n = {
            ID: $mid
        };
        invokeAPI($sp_api_home + "Mall/Get", n, {
            successCallback: function (n) {
                document.title = n.d.Name;
            }
        }, 1);
    }
};