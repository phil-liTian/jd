function getAuthFlag(id) {
  const authflagEnum = [{
    id: 'accept',
    authFlag: 1,
  }, {
    id: 'reject',
    authFlag: 2,
  }, {
    id: 'ban',
    authFlag: 3,
  }, {
    id: 'filter',
    authFlag: 4,
  }]

  const authFlag = authflagEnum.find(item => item.id === id).authFlag

  return authFlag
}

function getMsgTemplate(postData) {
  const api = require('../config/api')
  const common = require("../common")

  return new Promise((resolve, reject) => {
    common.invokeAPI(
      `${api.ApiRoutUrl_Msg2}sub/getTemplate`,
      postData,
      {
        successCallback: function (res) {
          resolve(res)
        },
        errorCallback: function () {
          reject('')
        }
      }
    )
  })
}

// 回传用户订阅消息
async function uploadAuthData(params) {
  const api = require("../config/api")
  const common = require("../common")

  const { getMiniOpenIdSync } = require("../app/basicData")
  const { getLigthUIDSync } = require("../userInfo/lightUser.js")

  const { templateList, moduleId, nodeId, applyId } = params

  try {
    const miniOpenId = await getMiniOpenIdSync()
    const uuid = await getLigthUIDSync()

    common.invokeAPI(
      `${api.ApiRoutUrl_Msg2}sub/uploadAuthData`,
      {
        mallId: getApp().globalData.mallId,
        source: 2,
        auth: {
          userId: common.getCookie("_uid") || "",
          appId: getApp().globalData.appId,
          channelUserId: miniOpenId,
          uuid,
        },
        authApplies: templateList,
        moduleId: moduleId,
        nodeId: nodeId,
        ApplyId: applyId,
      },
      {
        successCallback: function (res) { },
        errorCallback: function () { }
      }
    )

  } catch (err) {
    reject('')
  }
}

// 订阅微信模板消息
function requestSubscribeMessage(e, _this) {
  const common = require("../common")

  const { msgkey, tap } = e.currentTarget.dataset
  const { subscribeMessageConfig } = _this.data

  // 页面data中没有模板消息配置，直接返回
  if (!subscribeMessageConfig) {
    _this[tap].call(_this, e)
    return
  }

  const result = subscribeMessageConfig.find(item => item.msgkey == msgkey).template

  // 没有获取到后台配置的模板 ID，直接返回
  if (result == null) {
    _this[tap].call(_this, e)
    return
  }

  const { templateList, moduleId, nodeId } = result
  const tmplIds = templateList.map(item => item.priTemplateId)
  const applyId = common.Guid.newGuid().toString("N") // 用于各业务查询订阅消息

  wx.requestSubscribeMessage({
    tmplIds,
    success: (res) => {
      // 回传订阅数据
      for (let i = 0; i < tmplIds.length; i++) {
        const TEMPLATE_ID = tmplIds[i]
        if (res[TEMPLATE_ID]) {
          templateList[i].authFlag = getAuthFlag(res[TEMPLATE_ID])
        } else {
          templateList[i].authFlag = -1
        }
      }
      uploadAuthData({ templateList, moduleId, nodeId, applyId })

      e.applyId = applyId
      _this[tap].call(_this, e)

    },
    fail: (res) => {
      // 回传订阅数据
      templateList.forEach(item => {
        item.authFlag = -1
        item.failreason = res.errMsg
      })
      uploadAuthData({ templateList, moduleId, nodeId, applyId })

      e.applyId = applyId
      _this[tap].call(_this, e)
    }
  })
}

// 非直接点击状态直接通过页面模板获取applyId
function requestSubscribeMessageByTemplate(template, cb) {
  const common = require("../common")
  const result = template

  // 没有获取到后台配置的模板 ID，直接返回
  if (result == null) {
    cb('')
    return
  }

  const { templateList, moduleId, nodeId } = result
  const tmplIds = templateList.map(item => item.priTemplateId)
  const applyId = common.Guid.newGuid().toString("N") // 用于各业务查询订阅消息

  wx.requestSubscribeMessage({
    tmplIds,
    success: (res) => {
      // 回传订阅数据
      for (let i = 0; i < tmplIds.length; i++) {
        const TEMPLATE_ID = tmplIds[i]
        if (res[TEMPLATE_ID]) {
          templateList[i].authFlag = getAuthFlag(res[TEMPLATE_ID])
        } else {
          templateList[i].authFlag = -1
        }
      }
      uploadAuthData({ templateList, moduleId, nodeId, applyId })

      cb(applyId)
    },
    fail: (res) => {
      // 回传订阅数据
      templateList.forEach(item => {
        item.authFlag = -1
        item.failreason = res.errMsg
      })
      uploadAuthData({ templateList, moduleId, nodeId, applyId })

      cb(applyId)
    }
  })
}

// 获取配置模板 ID
async function getMessageTemplate(_page) {
  const { msgKeyConfig } = require("../config/msg")
  let subscribeMessageConfig = _page.data.subscribeMessageConfig
  if (subscribeMessageConfig?.length) {
    let targetData = JSON.parse(JSON.stringify(subscribeMessageConfig))
    for (let i = 0; i < targetData.length; i++) {
      const { moduleLabel, nodeLabel } = msgKeyConfig.find(item => item.key == targetData[i].msgkey).value // 匹配业务节点
      try {
        let res = await getMsgTemplate({
          mallId: getApp().globalData.mallId,
          appId: getApp().globalData.appId,
          source: 2,
          moduleLabel,
          nodeLabel,
        })
        if (res.m === 1 && res.d != null) {
          const { templateList, moduleId, nodeId } = res.d
          if (templateList != null && templateList.length) {
            targetData[i].template = {
              templateList, moduleId, nodeId
            }
          } else {
            targetData[i].template = null
          }
        }
      } catch (e) {
        targetData[i].template = null
      }
    }
    _page.data.subscribeMessageConfig = targetData
  }
}

module.exports = {
  getMessageTemplate,
  requestSubscribeMessage,
  requestSubscribeMessageByTemplate,
}