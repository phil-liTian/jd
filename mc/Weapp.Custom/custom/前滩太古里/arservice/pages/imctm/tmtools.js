/* iMC Technology */
//Version: 1.0 2020.9.1  初始版本
//Version: 1.1 2020.9.25 增加跳转集宝活动
//Version: 1.2,2020.11.2 error_camera处理，提示打开摄像头设置
//Version: 1.3 2020.11.5 默认navigateTo改为redirectTo
//Version: 1.4 2020.11.18 支持自定义Loader函数：setLoaderStyle
//Version: 1.5 2021.01.19 支持自定义隐藏函数：hideBackButton
//Version: 1.6 2021.06.27 新增探索收集应用：tmobject

var plugin = requirePlugin("TMPlugin");
var page, webview, plugin_page, userid, arpkey, arpsecret, target, navigation, detectListener;
var loader_src = "", loader_bgcolor, loader_width, loader_height;
const ARCACHE_DIR = "/arfiles"
const PLUGIN_ID = 'wxae5e0505e98cf600';

var TITLE = ''; //若为空，默认标题为应用标题。
var SHARE_LINK = "/arservice/pages/imctm/index?tag=";
var backbutton_hidden = false;

function initAR(_arpkey, _arpsecret, _userid, _page, _webview, _detectListener) {
  page = _page;
  userid = _userid;
  arpkey = _arpkey;
  arpsecret = _arpsecret;
  webview = _webview;
  navigation = 1;
}

function setShareLink(link) {
  SHARE_LINK = link;
}

function openARPlugin(arp_name, title) {
  wx.navigateTo({
    url: 'plugin-private://' + PLUGIN_ID + '/pages/' + arp_name + "/index",
    events: {
      onAREvent: function (data) {
        handleAREvent(data);
      },
      onDetect: function (data) {
        if (page.onDetectListener)
          page.onDetectListener(data);
      }
    },
    success: function (res) {
      plugin_page = res;
      var param = prepareARService();
      param.title = title;
      param.target = target;
      param.navigation = navigation;
      if (loader_src != "" && loader_src.length > 10) {
        param.loader_src = loader_src;
        param.loader_width = loader_width;
        param.loader_height = loader_height;
        param.loader_bgcolor = loader_bgcolor;
      }
      param.backbutton_hidden = backbutton_hidden;
      res.eventChannel.emit('initService', param);
    },
    fail: function (res) {
      console.log(res);
    }
  });
}

function loadTarget(tag) {
  plugin.loadTarget(prepareARService(), tag, handleAREvent);
}

function loadTargetWithHandler(tag, handler) {
  plugin.loadTarget(prepareARService(), tag, handler);
}

function prepareARService() {
  var param = {};
  param.arpsecret = arpsecret;  //元云AR平台分发的AR插件secret
  param.arpkey = arpkey;        //元云AR平台分发的AR插件key
  param.userid = userid;        //元云AR平台分发的AR插件key
  param.webview = webview;      //传递Webview绝对路径 
  param.sharelink = SHARE_LINK;
  return param;
}

function handleAREvent(event) {

  var msg;
  switch (event.name) {
    case 'error':
      msg = "内部问题，请稍后。";
      break;
    case 'error_openid':
      msg = "无效userid";
      break;
    case 'error_arpkey':
      msg = "无效Arp Key或Arp Secret";
      break;
    case 'error_network':
      msg = "网络连接失败，请稍后重试。";
      break;
    case 'error_image':
      msg = "创建照片失败，请稍后重试。";
      break;
    case 'error_album':
      msg = "保存照片失败，请检查访问权限。";
      break;
      case 'error_camera':
        msg = "无法开启摄像头，请检查摄像头权限。";
        setTimeout(function() {
          wx.showModal({
            title: '提示',
            content: '打开“摄像头”权限，才能体验',
            success: function (res) {
              console.log("提示打开摄像头");
              if (res.confirm) {
                wx.openSetting({});
              }
            },
          })
        }, 1000);
        break;
    case 'detect_nothing':
      //未发现任何对象
      return;
    case 'detect_ok':
      target = event.data;
      if (event.show == "now") {
        page.ar_redirect = true;
        handleAR();
      } else if (event.show == "onshow") {
        page.ar_redirect = true;
      }
      return;
    case 'click':
      target = {};
      target.url = event.data;
      target.mode = 100;
      page.ar_redirect = true;
      return;
    default:
      msg = "This event is not implimented.";
      break;
  }

  wx.showToast({
    icon: 'none',
    title: msg
  });
}

//处理返回结果
function handleAR() {
  if (!page.ar_redirect)
    return;

  page.ar_redirect = false;
  switch (target.mode) {
    case 81:
      openARPlugin('tmimage', TITLE);
      break;
    case 82:
        openARPlugin('tmobject', TITLE);
        break;
    case 100: //URL跳转
      var url = target.url;     
      //目前仅支持协议：https://..., target://, wxapp://, path://
      if (url.indexOf('target://') != -1) {
        var tag = url.replace("target://", '');
        loadTarget(tag);
      } else if (url.indexOf('https://') != -1) {
        openWebView(url, true);
      } else if (url.indexOf('path://') != -1) {
        var path = url.replace("path://", '');
        wx.redirectTo({
          url: path,
        });
      } else if (url.indexOf('wxapp://') != -1) {
        var fields = url.split('|');
        var appId = fields[0].replace("wxapp://", '');
        var appPath = fields[1];
        wx.navigateToMiniProgram({
          appId: appId,
          path: appPath,
        });
      } else if (url.indexOf('wxaction://') != -1) {
        var value = url.replace("wxaction://", '');
        var fields = value.split('|');
        var action = fields[0];
        if (action == 'back') {
          wx.navigateBack();
        }
        if (action == 'call') {
          wx.makePhoneCall({
            phoneNumber: fields[1]
          });
        }
        if (action == 'copy') {
          wx.setClipboardData({
            data: fields[1],
            success(res) {
              wx.getClipboardData({
                success(res) {
                  wx.showToast({
                    title: '内容已复制到剪贴板',
                    icon: 'none',
                    duration: 3000
                  });
                }
              });
            }
          });
        }
		if (action == 'treasure') {
          var tags = fields[1].split(',');
          var plugin_imcar_id = 'wxca94655a0d95423d';
          wx.redirectTo({
            url: 'plugin-private://' + plugin_imcar_id + '/pages/treasure/index?etag=' + tags[0] + '&tag=' + tags[1] + '&openid=' + userid + '&arpkey=' + arpkey + '&arpsecret=' + arpsecret 
          });
        }
      } else {
        console.log("Invalid URL");
      }
      break;
    default:
      console.log("Invalid Mode.");
  }
}

function openWebView(url, redirect) {
  var arpdata = prepareARService();
  arpdata.url = url;
  wx.setStorageSync('arpdata', arpdata);
  if (redirect == true) {
    wx.redirectTo({
      url: webview,
    });
  } else {
    wx.navigateTo({
      url: webview,
    });
  }
}

function setLoaderStyle(src, width, height, bgcolor) {
  loader_src = src;
  loader_width = width;
  loader_height = height;
  loader_bgcolor = bgcolor;
}

function hideBackButton(bHidden) {
  backbutton_hidden = bHidden;
}

module.exports = {
  initAR: initAR,
  handleAR: handleAR,
  openARPlugin: openARPlugin,
  loadTarget: loadTarget,
  loadTargetWithHandler: loadTargetWithHandler,
  openWebView: openWebView,
  setShareLink: setShareLink,
  setLoaderStyle: setLoaderStyle,
  hideBackButton: hideBackButton,
}