var channelGroup = function () {
    var selectChange= function() {
        $("#mallSelect").hide();
        var selectVal = $("#channelSelect").val();
        if (selectVal == 'Mall') {
            $("#mallSelect").show();          
        }   
    }

    var appRadioChange = function () {
        var radionVal = $('input:radio[name ="AppRangeType"]:checked').val();
        if (radionVal == '2') {
            $("#appSelect").show();
        }
        else {
            $("#appSelect").hide();
        }
    }

    var init = function () {
        $("#channelSelect").change(function () {
            selectChange();
        });


        $('input:radio[name ="AppRangeType"]').change(function () {
            appRadioChange();
        });
    }
    return {
        init: function() {
            init();
            selectChange();

            appRadioChange();
        }
    }
}();