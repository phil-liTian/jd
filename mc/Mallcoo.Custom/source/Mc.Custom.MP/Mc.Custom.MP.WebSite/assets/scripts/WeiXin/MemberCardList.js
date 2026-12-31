var List = function () {
    return {
        autoSelect: function (id) {
            setTimeout(function () {
                var $activateurl = $(id);
                $activateurl.select();
                $activateurl.focus();
            }, 1000);
        }
    }
}();