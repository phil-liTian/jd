var AppDetail = {
    AddContactInfo: function () {
        if (!$("#name").val() || !$("#mobile").val()) {
            alert('请输入姓名和手机！');
            return;
        }

        var Data = {
            name: $("#name").val().trim(),
            mobile: $("#mobile").val().trim()
        };
        $.ajax({
            type: "POST",
            data: Data,
            url: "/AppStore/AddContactInfo",
            success: function (res) {
                if (res.success) {
                    alert('提交成功！');
                    $("#name").val("");
                    $("#mobile").val("");
                } else {
                    alert(res.Message);
                }
            },
            error: function (res) {

            }
        });

    },

    skipUrl: function (PluginTypeID, SubPluginTypeID) {
        if (!PluginTypeID && !SubPluginTypeID) {
            window.location.href = $SiteDomain_Current;
        } else if (!!PluginTypeID && !SubPluginTypeID) {
            Tools.setCookie("PluginTypeID", PluginTypeID,1);
            window.location.href = $SiteDomain_Current;
        } else if (!!PluginTypeID && !!SubPluginTypeID) {
            Tools.setCookie("PluginTypeID", PluginTypeID, 1);
            Tools.setCookie("SubPluginTypeID", SubPluginTypeID, 1);
            window.location.href = $SiteDomain_Current;
        }
        

    }
}

