var UserAgreement = {
  init: function () {
    UserAgreement.getAgreement();
  },
  getFormatAgreement: function (d, type, id) {
    var agreementName = "用户协议";
    var agreementContent = "";

    var IsOpenUserAgreement = d.IsOpenUserAgreement;
    var UserAgreement = d.UserAgreement;
    var CustomUserAgreementList = d.CustomUserAgreementList;

    if (IsOpenUserAgreement) {
      if (UserAgreement) {
        var AgreementName = UserAgreement.AgreementName;
        var AgreementContent = UserAgreement.AgreementContent;
        var PrivacyAgreementName = UserAgreement.PrivacyAgreementName;
        var PrivacyAgreementContent = UserAgreement.PrivacyAgreementContent;
        var AgreementShowType = UserAgreement.AgreementShowType;

        if (AgreementShowType === 0) {
          if (!util.isNullOrEmpty(AgreementName) && type === "agre") {
            agreementName = AgreementName;
            agreementContent = AgreementContent;
          }
          if (!util.isNullOrEmpty(PrivacyAgreementName) && type === "private") {
            agreementName = PrivacyAgreementName;
            agreementContent = PrivacyAgreementContent;
          }
        } else if (AgreementShowType === 2) {
          if (CustomUserAgreementList && CustomUserAgreementList.length) {
            const agreementItem = CustomUserAgreementList.find(function (item) {
              return item.ID == id;
            });
            if (agreementItem) {
              agreementName = agreementItem.AgreementName;
              agreementContent = agreementItem.AgreementContent;
            }
          }
        }
      }
    }
    return { agreementName: agreementName, agreementContent: agreementContent };
  },
  getAgreement: function () {
    var type = util.getQueryString("type") || "agre";
    var id = util.getQueryString("id") || "";
    var config = util.getQueryString("config") || {};
    var params = JSON.parse(decodeURIComponent(config) || {});
    var url = "";
    var postData = {};

    if (id) {
      url = $SiteDomain_API + "Agreement/GetUserAgreementConfig";
      postData = {
        MallID: $mid,
      };
    } else {
      url = $SiteDomain_API + "Agreement/GetUserAgreementContent";
      postData = {
        MallID: $mid,
        ID: params.ID,
        Type: params.Type,
        AgreementShowType: params.AgreementShowType,
      };
    }

    invokeAPI(
      url,
      postData,
      {
        successCallback: function (res) {
          if (res.m === 1 && res.d != null) {
            var title = "";
            var content = '';

            if (id) {
              var agreement = UserAgreement.getFormatAgreement(res.d, type, id);
              title = agreement.agreementName;
              content = agreement.agreementContent;
            } else {
              title = params.Title;
              if (type === 'agre') {
                content = res.d.AgreementContent;
              } else if (type === 'private') {
                content = res.d.PrivacyAgreementContent;
              }
            }

            //IOS 修改微信title无效方案
            var $body = $("body");
            document.title = title;
            var $iframe = $(
              "<iframe style='display:none;' src='" +
                $SiteDomain_Res +
                "img/noimage2.png'></iframe>"
            );
            $iframe
              .on("load", function () {
                setTimeout(function () {
                  $iframe.off("load").remove();
                }, 0);
              })
              .appendTo($body);
            $("#proCateTitle").html(title);
            $("#agreement").html(content);
          }
        },
      },
      1
    );
  },
};
