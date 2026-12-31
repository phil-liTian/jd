var tell = "";
var mall = {
  //商场配置信息
  getMallCardSetting: function () {
    var postData = {
      MallID: $mid,
    };
    invokeAPI(
      $SiteDomain_UserCenter_API +
        "MallCardSetting/GetMallCardSettingAndMallConfig",
      postData,
      {
        successCallback: function (res) {
          if (res != null && res.d != null && res.d.IsUserAccountLogout) {
            $("#btnLoginOff").attr(
              "data-href",
              $SiteDomain_UserCenter + $mid + "/UserAccountLoginOff"
            );
            $("#btnLoginOff").show();
          }
        },
      },
      1
    );

    invokeAPI(
      $SiteDomain_UserCenter_API + "Agreement/GetNewUserAgreementConfig",
      {
        MallID: $mid,
      },
      {
        successCallback: function (res) {
          if (res != null && res.m === 1 && res.d != null) {
            if (!res.d.IsOpenUserAgreement) return;
            var Type = res.d.Type
            if (res.d.UserAgreement) {
              var userAgreementList = [];
              var ID = res.d.UserAgreement.ID;
              var AgreementShowType = res.d.UserAgreement.AgreementShowType;
              var AgreementName = res.d.UserAgreement.AgreementName;
              var AgreementContent = res.d.UserAgreement.AgreementContent;
              var PrivacyAgreementName =
                res.d.UserAgreement.PrivacyAgreementName;
              var AgreementDiyContent = res.d.UserAgreement.AgreementDiyContent;

              if (AgreementShowType === 0) {
                userAgreementList = [
                  {
                    ID: ID,
                    AgreementName: AgreementName,
                    Type: "agre",
                    HasLink: true,
                    IsShow: !!AgreementName && !!AgreementContent,
                    AgreementShowType: AgreementShowType,
                    Config: {
                      Title: AgreementName,
                      ID,
                      Type,
                      AgreementShowType,
                    },
                  },
                  {
                    ID: ID,
                    AgreementName: PrivacyAgreementName,
                    Type: "private",
                    HasLink: true,
                    IsShow: !!PrivacyAgreementName,
                    AgreementShowType: AgreementShowType,
                    Config: {
                      Title: PrivacyAgreementName,
                      ID,
                      Type,
                      AgreementShowType,
                    },
                  },
                ];
              } else if (AgreementShowType === 1) {
                userAgreementList = [
                  {
                    ID: ID,
                    AgreementName: AgreementDiyContent,
                    Type: "agre",
                    HasLink: false,
                    IsShow: !!AgreementDiyContent,
                    AgreementShowType: AgreementShowType,
                    Config:'',
                  },
                ];
              } else if (AgreementShowType === 2) {
                if (res.d.CustomUserAgreementList && res.d.CustomUserAgreementList.length) {
                  userAgreementList = res.d.CustomUserAgreementList.map(
                    function (item) {
                      return {
                        ID: item.ID,
                        AgreementName: item.AgreementName,
                        Type: "agre",
                        HasLink: true,
                        IsShow: !!item.AgreementName && item.IsAgreementContent,
                        AgreementShowType: AgreementShowType,
                        Config: {
                          Title: item.AgreementName,
                          ID: item.ID,
                          Type,
                          AgreementShowType,
                        },
                      };
                    }
                  );
                }
              }

              userAgreementList = userAgreementList.filter(function (item) {
                return item.IsShow;
              });

              var strHtml = "";
              var ellipsisStyle =
                "text-overflow:ellipsis;overflow:hidden;white-space:nowrap;";

              function getLink(i, type) {
                return (
                  $SiteDomain_UserCenter +
                  $mid +
                  "/UserAgreement?config=" +
                  encodeURIComponent(JSON.stringify(userAgreementList[i].Config)) +
                  "&type=" +
                  type
                );
              }

              for (var i = 0, len = userAgreementList.length; i < len; i++) {
                strHtml +=
                  '<div class="bar" ' +
                  (userAgreementList[i].HasLink
                    ? "data-href=" +
                      getLink(
                        i,
                        userAgreementList[i].Type
                      )
                    : "") +
                  ">" +
                  '<span style="' +
                  (userAgreementList[i].AgreementShowType !== 1
                    ? ellipsisStyle
                    : "") +
                  '">' +
                  userAgreementList[i].AgreementName +
                  "</span>" +
                  (userAgreementList[i].HasLink
                    ? '<i class="arrow-r"></i>'
                    : "") +
                  "</div>";
              }

              $("#bdBarWrap").prepend(strHtml);
            }
          }
        },
      },
      1
    );
  },
  //商场付费会员配置信息
  getMemberPulsConfig: function () {
    var postData = {
      MallID: $mid,
    };
    invokeAPI(
      $SiteDomain_API + "MemberPlus/GetMemberPlusConfig",
      postData,
      {
        successCallback: function (res) {
          if (res != null && res.d != null && res.d.IsGranted) {
            if (!util.isNullOrEmpty(res.d.AgreementName)) {
              $("#vipMemberAgreementName").text(res.d.AgreementName);
            }
            $("#divVipMember").attr(
              "data-href",
              $SiteDomain_MemberPlus + $mid + "/order/Agreement"
            );
            $("#divVipMember").show();
          }
        },
      },
      1
    );
  },
  //商场简介
  introduction: function () {
    var postData = {
      ID: $mid,
    };
    invokeAPI(
      $SiteDomain_API + "Mall/Get",
      postData,
      {
        successCallback: function (res) {
          console.log(res);
          if (res != null && res.d != null) {
            tell = res.d.Telphone;
            $("#logo").attr("src", util.formatImgUrl(res.d.Logo, 230, 230)); //logo
            $("#logo").show();
            $("#photo").attr(
              "src",
              util.formatImgUrl(res.d.Photo, 500, 230, 4)
            );
            $("#desc").html(res.d.Desc); //简介
            $("#tell span").html(tell);
            var name = res.d.Name;
            $("#name1").html(name);
            if ($IsFromApp) {
              appNative.getAppVersion("mall.appVersion");
            }
          }
        },
      },
      1
    );
  },
  appVersion: function (appVersion) {
    $("#name2").html("版本：" + appVersion);
  },
  //商场列表
  list: function () {
    var projectAppId = util.getQueryString("_appId");
    var isSameAppId = util.getQueryString("_isSameAppId") || 0;
    if (!util.isNullOrEmpty(projectAppId)) {
      mall.getListByProjectAppId(projectAppId);
    } else {
      mall.getListByMid(isSameAppId);
    }
  },
  //根据mid获取list
  getListByMid: function (isSameAppId) {
    var postData = { MallID: $mid, IsSameAppId: isSameAppId };
    invokeAPI($SiteDomain_API + "Mall/GetListByMallID", postData, {
      successCallback: function (res) {
        if (res.d != null && res.d.MallList != null) {
          var str = "";
          var ml = res.d.MallList;
          if (ml.length > 0) {
            for (var i = 0; i < ml.length; i++) {
              if (ml[i]) {
                str +=
                  '<div class="cofco-item" data-id="' +
                  ml[i].ID +
                  '">' + //data-href="' + $SiteDomain + ml[i].ID + '"
                  '<div class="cofco-name">' +
                  '<span class="en">' +
                  ml[i].ENName +
                  "</span>" +
                  '<span class="ch"><em class="higli"></em>' +
                  ml[i].Name +
                  "</span>" +
                  "</div>" +
                  '<div class="cofco-addr dis_box">' +
                  '<div class="cofco-addr-top"></div>' +
                  '<div class="pic"><img src="' +
                  util.formatImgUrl(ml[i].Photo, 200, 120) +
                  '" alt="" width="100" height="60"></div>' +
                  '<p class="box_flex cofco-addr-des"><i class="Sicon-addr-3"></i>' +
                  ml[i].Address +
                  "</p>" +
                  "</div></div>";
              }
            }
          }
        } else {
          str = '<div class="nodata">暂无数据</div>';
        }
        $("#theList").html(str);
      },
    });
  },
  //根据appid获取list
  getListByProjectAppId: function (appId) {
    var postData = { ProjectAPPID: appId };
    invokeAPI($SiteDomain_API + "Mall/GetListByProjectAPPID", postData, {
      successCallback: function (res) {
        if (res.d != null && res.d.MallList != null) {
          var str = "";
          var ml = res.d.MallList;
          for (var i = 0; i < ml.length; i++) {
            str +=
              '<div class="cofco-item" data-id="' +
              ml[i].ID +
              '">' + //data-href="' + $SiteDomain + ml[i].ID + '"
              '<div class="cofco-name">' +
              '<span class="en">' +
              ml[i].ENName +
              "</span>" +
              '<span class="ch"><em class="higli"></em>' +
              ml[i].Name +
              "</span>" +
              "</div>" +
              '<div class="cofco-addr dis_box">' +
              '<div class="cofco-addr-top"></div>' +
              '<div class="pic"><img src="' +
              util.formatImgUrl(ml[i].Photo, 200, 120) +
              '" alt="" width="100" height="60"></div>' +
              '<p class="box_flex cofco-addr-des"><i class="Sicon-addr-3"></i>' +
              ml[i].Address +
              "</p>" +
              "</div></div>";
          }
          $("#theList").html(str);
        }
      },
    });
  },
  //APP下载
  appDown: function () {
    var postData = { ProjectAppID: util.getQueryString("appId") };
    invokeAPI($SiteDomain_API + "Mall/GetAppInfoList", postData, {
      successCallback: function (res) {
        var list = res.d;
        var str = "";
        if (list != null && list.length > 0) {
          for (var i = 0; i < list.length; i++) {
            str += "Name:" + list[i].Name + "<br>";
          }
        }
        $("#theList").html(str);
      },
    });
  },
};

//拨打电话
$("#tell").tapDelegate(function () {
  if ($IsFromApp) {
    appNative.device.phoneCall(tell);
  } else {
    $("#tell a").attr("href", "tel:" + tell);
  }
});

//商场列表跳转
$("#theList").bind("click", function (e) {
  var $tar = $(e.target),
    $item = $tar.closest(".cofco-item");
  var gotoMid = $item.data("id");
  if ($item.length) {
    if ($IsFromApp) {
      appNative.goBackHome(gotoMid);
    } else {
      app.gotoPage($SiteDomain + gotoMid);
    }
  }
});
