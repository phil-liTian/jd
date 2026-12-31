/* iMC Technology */
//Version: 1.0.2, 2020.2.26
//Version: 1.0.3, 2020.3.9  增加场景留言模块，优化3D模型渲染效果。
//Version: 1.0.4, 2020.3.17 提示信息修改。
//Version: 1.0.5, 2020.4.22 增加处理按钮动作 wxaction://back
//Version: 1.0.6, 2020.5.2  增加射击游戏 arshoot
//Version: 1.0.7, 2020.5.19 增加动作 wxaction://call
//Version: 1.0.8, 2020.6.1  增加动作 wxaction://copy, wxaction://openlocation|经度,纬度
//Version: 1.0.9, 2020.6.9  增加集宝 wxaction://treasure|etag,tag
//Version: 1.0.10,2020.6.18 增加函数 setShareLink
//Version: 1.0.11,2020.7.23 增加插件页面 arpano
//Version: 1.0.12,2020.11.2 error_camera处理，提示打开摄像头设置

var plugin = requirePlugin("ARPlugin");
var page, webview, plugin_page, userid, arpkey, arpsecret, target, navigation;
const ARCACHE_DIR = "/arfiles"
const PLUGIN_ID = 'wxca94655a0d95423d';

var TITLE = ''; //若为空，默认标题为应用标题。
var SHARE_LINK = "/arservice/pages/imcar/index?tag=";

function initAR(_arpkey, _arpsecret, _userid, _page, _webview) {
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

//设置插件页内部跳转模式，navigation数值定义： 
//1. 缺省方式，点击按钮或onHide事件后都是navigateBack();
//2. 不自动返回，点击按钮后新开页面（仅支持打开Webview或跳转小程序其他页面）
function setNavigation(_navigation) {
  navigation = _navigation;
}

function openARPlugin(arp_name, title) {
  wx.navigateTo({
    url: 'plugin-private://' + PLUGIN_ID + '/pages/' + arp_name + '/index',
    events: {
      onAREvent: function (data) {
        handleAREvent(data);
      }
    },
    success: function (res) {
      plugin_page = res;
      var param = prepareARService();
      param.title = title;
      param.target = target;
      param.navigation = navigation;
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
  param.arpsecret = arpsecret; //元云AR平台分发的AR插件secret
  param.arpkey = arpkey; //元云AR平台分发的AR插件key
  param.userid = userid; //元云AR平台分发的AR插件key
  param.webview = webview; //传递Webview绝对路径 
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
    case 0:
      openARPlugin('arvideo', TITLE);
      break;
    case 1:
      openARPlugin('arphoto1', TITLE);
      break;
    case 2:
      openARPlugin('arnavigator', TITLE);
      break;
    case 3:
      getPackage(1); //场景动画
      break;
    case 4:
      openARPlugin('arphoto2', TITLE);
      break;
    case 5:
      openARPlugin('arphoto2', TITLE);
      break;
    case 8:
      openARPlugin('arphoto2', TITLE);
      break;
    case 6:
      getPackage(2); //实物展示
      break;
    case 9:
      addCard(); //微信卡券
      break;
    case 10:
      openARPlugin('detect_gesture', TITLE);
      break;
    case 11:
      openARPlugin('arspirit', TITLE);
      break;
    case 12:
      openARPlugin('arlocation', TITLE);
      break;
    case 13:
      openARPlugin('detect_object', TITLE);
      break;
    case 14:
      openARPlugin('armodel', TITLE);
      break;
    case 15:
      getPackage(3); //商品展示
      break;
    case 16:
      openARPlugin('arcomment', TITLE);
      break;
    case 17:
      openARPlugin('arshoot', TITLE);
      break;
    case 19:
      openARPlugin('arpano', TITLE);
      break;
    case 100: //URL跳转
      var url = target.url;
      //目前仅支持协议：https://..., target://, wxapp://, path://
      if (url.indexOf('target://') != -1) {
        var tag = url.replace("target://", '');
        loadTarget(tag);
      } else if (url.indexOf('https://') != -1) {
        openWebView(url, false);
      } else if (url.indexOf('path://') != -1) {
        var path = url.replace("path://", '');
        wx.navigateTo({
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
        if (action == 'openlocation') {
          var loc = fields[1].split(',');
          wx.openLocation({
            latitude: Number.parseFloat(loc[1]),
            longitude: Number.parseFloat(loc[0]),
            scale: 18
          })
        }
        if (action == 'treasure') {
          var tags = fields[1].split(',');
          wx.redirectTo({
            url: 'plugin-private://' + PLUGIN_ID + '/pages/treasure/index?etag=' + tags[0] + '&tag=' + tags[1] + '&openid=' + userid + '&arpkey=' + arpkey + '&arpsecret=' + arpsecret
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

function addCard() {
  console.log("Ready to addCard");
  wx.addCard({
    cardList: [{
      cardId: target.cardid,
      cardExt: '{"code": "", "openid": "", "timestamp": "' + target.timestamp + '", "signature":"' + target.signature + '", "nonce_str":"' + target.nonce_str + '"}'
    }],
    success(res) {
      console.log(res);
    },
    fail(res) {
      console.log(res);
    }
  });
}

function clearCaches() {
  const fs = wx.getFileSystemManager();
  var files = fs.readdirSync(wx.env.USER_DATA_PATH);
  for (var i = 0; i < files.length; i++) {
    if (files[i].indexOf('artmp') != -1)
      fs.unlinkSync(wx.env.USER_DATA_PATH + '/' + files[i]);
  }
  var cachesDir = wx.env.USER_DATA_PATH + ARCACHE_DIR;
  try {
    fs.accessSync(cachesDir);
  } catch (e) {
    fs.mkdirSync(cachesDir);
  }
  var files = fs.readdirSync(cachesDir);
  var count = files.length;
  for (var i = 0; i < count; i++) {
    var fn = cachesDir + "/" + files[i];
    fs.unlinkSync(fn);
  }
}

//type: 1, 调用动画展示插件
//type: 2, 调用实物展示插件
//type: 3, 调用商品展示插件
function getPackage(type) {
  clearCaches();
  plugin.downloadPackage(prepareARService(),
    target.anifile,
    type,
    processPackage,
    processFail,
    processTask
  );
}

function processPackage(tempFilePath, type) {
  const fs = wx.getFileSystemManager();
  var cachesDir = wx.env.USER_DATA_PATH + ARCACHE_DIR;
  var files;
  fs.unzip({
    zipFilePath: tempFilePath,
    targetPath: cachesDir,
    fail: function (res) {
      console.log(res);
    },
    success: function (res) {
      target.surfix = Date.now();
      files = fs.readdirSync(cachesDir);
      target.totalFrames = files.length;
      target.bHasAudio = false;
      target.bHasBackground = false;
      wx.getImageInfo({
        src: cachesDir + "/0.png",
        success: function (imginfo) {
          target.frameRatio = imginfo.height / imginfo.width;
          var list = fs.readdirSync(cachesDir);
          for (var i = 0; i < list.length; i++) {
            if (list[i] == "audio.mp3") {
              target.bHasAudio = true;
              fs.renameSync(cachesDir + "/" + list[i], cachesDir + "/" + target.surfix + "-audio.mp3");
              continue;
            }
            if (list[i] == "bg.png") {
              target.bHasBackground = true;
            }
            var framePic = cachesDir + "/" + list[i];
            fs.renameSync(framePic, cachesDir + "/" + target.surfix + "-" + list[i]);
          }

          if (target.bHasAudio)
            target.totalFrames--;

          if (target.bHasBackground)
            target.totalFrames--;

          //调用插件
          target.cachesDir = cachesDir;
          if (type == 1)
            openARPlugin('aranimation', TITLE);
          else if (type == 2)
            openARPlugin('arobject', TITLE);
          else
            openARPlugin('arproduct', TITLE);
        }
      });
      wx.hideLoading();
    }
  });
}

function processFail(res) {
  wx.hideLoading();
  console.log(res);
}

function processTask(res) {
  if (page.onDownloadListener)
    page.onDownloadListener(res);
  else
    console.log(res);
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

module.exports = {
  initAR: initAR,
  handleAR: handleAR,
  openARPlugin: openARPlugin,
  loadTarget: loadTarget,
  loadTargetWithHandler: loadTargetWithHandler,
  clearCaches: clearCaches,
  openWebView: openWebView,
  setNavigation: setNavigation,
  setShareLink: setShareLink
}