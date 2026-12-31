/* iMC Technology */
//Version: 1.0 2021.5.4     初始版本
//Version: 1.0.1 2021.5.12  U getMissionDetail, getInventoryDetail
//Version: 1.0.2 2021.6.17  A joinCampaign, getCampaign, getArticle
//Version: 1.0.3 2021.6.22  A getContent
//Version: 1.0.4 2021.6.24  A getRunData
//Version: 1.0.4 2021.8.5   A showMessage
//Version: 1.0.5 2021.8.19  A getUserinfo, setUID

var gmsplugin = requirePlugin("GMSPlugin");
var gmsdata = {};

function init(app, handler) {
  if (app.globalData == null) {
    handler.fail('初始化失败，缺少参数');
    return;
  }
  gmsdata.arpkey = app.globalData.arpkey;
  gmsdata.arpsecret = app.globalData.arpsecret;
  gmsdata.openid = app.globalData.openid;
  gmsdata.gmsid = app.globalData.gmsid;
  if (gmsdata.openid == null || gmsdata.openid.length < 10) {
    gmsdata.openid = wx.getStorageSync('openid');
  }
  if (gmsdata.openid == null || gmsdata.openid.length < 10) {
    wx.login({
      complete: (res) => {
        if (res.code) {
          console.log("request code:" + res.code);
          gmsplugin.getOpenID(gmsdata, res.code, function (result) {
            if (result.name == 'ok') {
              gmsdata.openid = result.openid;
              app.globalData.openid = gmsdata.openid;
              wx.setStorageSync('openid', gmsdata.openid);
              handler.success(gmsdata.openid);
            } else {
              handler.fail('初始化失败，' + result.msg);
            }
          });
        } else {
          handler.fail('初始化失败，无法获取OpenId');
        }
      },
    })
  } else {
    app.globalData.openid = gmsdata.openid;
    handler.success(gmsdata.openid);
  }
}

function start(handler) {
  gmsplugin.start(gmsdata, handler);
}

function getTask(tag, handler) {
  gmsplugin.getTask(gmsdata, tag, handler);
}

function getMission(tag, handler) {
  gmsplugin.getMission(gmsdata, tag, handler);
}

function getMissionList(handler) {
  gmsplugin.getMissionList(gmsdata, handler);
}

function getMissionDetail(transid, tag, token, handler) {
  gmsplugin.getMissionDetail(gmsdata, transid, tag, token, handler);
}

function getInventoryList(handler) {
  gmsplugin.getInventoryList(gmsdata, handler);
}

function getInventoryDetail(transid, token, handler) {
  gmsplugin.getInventoryDetail(gmsdata, transid, token, handler);
}

function getInventory(id, handler) {
  gmsplugin.getInventory(gmsdata, id, handler);
}

function useInventory(transid, handler) {
  gmsplugin.useInventory(gmsdata, transid, handler);
}

function transferMission(transid, handler) {
  gmsplugin.transferMission(gmsdata, transid, handler);
}

function transferInventory(transid, handler) {
  gmsplugin.transferInventory(gmsdata, transid, handler);
}

function joinCampaign(tag, handler) {
  gmsplugin.joinCampaign(gmsdata, tag, handler);
}

function getCampaign(tag, handler) {
  gmsplugin.getCampaign(gmsdata, tag, handler);
}

function getArticle(tag_id, handler) {
  gmsplugin.getArticle(tag_id, handler);
}

function getContent(tag, handler) {
  gmsplugin.getContent(gmsdata, tag, handler);
}

function getRunData(tag, code, encryptedData, iv, handler) {
  gmsplugin.getRunData(gmsdata, tag, code, encryptedData, iv, handler);
}

//显示信息并自动返回
//redirect = 为空，则返回上一页
function showMessage(msg, redirect) {
  wx.hideLoading();
  wx.showModal({
      title: '提示',
      content: msg,
      showCancel: false,
      success(res) {
        if (redirect != ''){
          wx.reLaunch({
              url: redirect,
          });
        }else{
          wx.navigateBack();
        }
      }
  });
}

function setUID(tokenData, handler) {
  gmsplugin.setUID(gmsdata, tokenData, handler);
}

function getUserinfo(handler) {
  gmsplugin.getUserinfo(gmsdata, handler);
}

module.exports = {
  init: init,
  start: start,
  getTask: getTask,
  getMission: getMission,
  getMissionList: getMissionList,
  getMissionDetail: getMissionDetail,
  getInventoryList: getInventoryList,
  getInventoryDetail: getInventoryDetail,
  useInventory: useInventory,
  getInventory: getInventory,
  transferMission: transferMission,
  transferInventory: transferInventory,
  joinCampaign: joinCampaign,
  getCampaign: getCampaign,
  getArticle: getArticle,
  getContent: getContent,
  getRunData: getRunData,
  showMessage: showMessage,
  setUID: setUID,
  getUserinfo: getUserinfo
}