var error = function () {

    var handleForm = function () {
        $("#divMap").modal("show");

        $("#btnSave").click(function () {
            location.href = Menu.$SiteDomain_MP + "a/mp/Mall/MallConfig?mallID=" + Menu.mallID + "&groupID=4";
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handleForm();
        }

    };

}();