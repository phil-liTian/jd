$('#Desc').xheditor({
    tools: 'skin1',
    loadCSS: "https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/xheditorResetSet.css",
    upImgUrl: "!https://mem-mpres" + _siteDomain +"/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
});

$("#btnSubmit").click(function () {
    submit();
})

function getInfo() {
    $.ajax({
        type: "post",
        url: "/QualifyConfig/GetQualify",
        data: { mallID: mallID, shopID: shopID },
        dataType: "JSON",
        success: function (res) {
            if (res.Code == 1) {
                $('#IsOpen').bootstrapSwitch('state', res.Data.IsOpen);
                $("#Desc").val(res.Data.Desc);
            } else {
                App.showTips(res.Message);
            }
        },
        error: function () {
            App.showTips("error");
        }
    })

}

function submit() {
    var isOpen = $("#IsOpen").is(':checked');
    var content = $("#Desc").val();
    content = window.filterXSSVal(content);
  if (!content) {
      App.showTips("请输入经营许可证明材料！");
        return;
    }
    var model = {
        mallID: mallID,
        shopID: shopID,
        IsOpen: isOpen,
        Desc: content
    }
    $.ajax({
        type: "post",
        url: "/QualifyConfig/SaveQualify?mallID=" + mallID,
        data: model,
        traditional: true,
        success: function (res) {
            if (res.Code) {
                App.showTips("保存成功！");
                
            } else {
                App.showTips(res.Message);
            }
        },
        error: function () {

        }
    })
}


