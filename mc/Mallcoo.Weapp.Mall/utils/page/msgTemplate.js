function getAuthFlag(id) {
  const authflagEnum = [
    {
      id: 'accept',
      authFlag: 1,
    },
    {
      id: 'reject',
      authFlag: 2,
    },
    {
      id: 'ban',
      authFlag: 3,
    },
    {
      id: 'filter',
      authFlag: 4,
    },
  ]

  const item = authflagEnum.find(item => item.id === id)
  return item ? item.authFlag : ''
}


// 单label获取
// function getMsgTemplate(postData) {
//   const api = require('../config/api')
//   const common = require('../common')

//   return new Promise((resolve, reject) => {
//     common.invokeAPI(`${api.ApiRoutUrl_Msg2}sub/getTemplate`, postData, {
//       successCallback: function(res) {
//         resolve(res)
//       },
//       errorCallback: function() {
//         reject('')
//       },
//     })
//   })
// }

// 多label获取
function getMsgTemplates(postData) {
  const api = require('../config/api')
  const common = require('../common')

  return new Promise((resolve, reject) => {
    common.invokeAPI(`${api.ApiRoutUrl_Msg2}sub/getTemplates`, postData, {
      successCallback: function(res) {
        resolve(res)
      },
      errorCallback: function() {
        reject('')
      },
    })
  })
}

// 回传用户订阅消息
async function uploadAuthData(params) {
  const api = require('../config/api')
  const common = require('../common')

  const { getMiniOpenIdSync } = require('../app/basicData')
  const { getLigthUIDSync } = require('../userInfo/lightUser.js')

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
          userId: common.getCookie('_uid') || '',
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
        successCallback: function(res) {},
        errorCallback: function() {},
      }
    )
  } catch (err) {
    console.log(err)
  }
}

function subscribeMessage({ msgkey, subscribeMessageConfig }, cb) {
  const common = require('../common')
  let result = null
  if (subscribeMessageConfig) {
    const item = subscribeMessageConfig.find(item => item.msgkey == msgkey)
    if (item && item.template) {
      result = item.template
    }
  }

  if (result == null || !result?.templateList?.length) {
    cb('')
    return
  }

  const { templateList, moduleId, nodeId } = result
  const tmplIds = templateList.map(item => item.priTemplateId)
  const applyId = common.Guid.newGuid().toString('N') // 用于各业务查询订阅消息

  wx.requestSubscribeMessage({
    tmplIds,
    success: res => {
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
    fail: res => {
      // 回传订阅数据
      templateList.forEach(item => {
        item.authFlag = -1
        item.failreason = res.errMsg
      })
      uploadAuthData({ templateList, moduleId, nodeId, applyId })
      cb(applyId)
    },
  })
}

// 直接订阅微信模板消息
async function requestSubscribeMessage(e, _this) {
  const { msgkey, tap, checkreauth } = e.currentTarget.dataset
  const { subscribeMessageConfig } = _this.data

  // 校验是否需要能够重新发起订阅 (根据场景来，可能用不到)
  if (checkreauth) {
    const needReAuth = await getSubscribeMessageAuth({ msgkey })
    if (!needReAuth) {
      e.applyId = ''
      e.needReAuth = false
      _this[tap].call(_this, e)
      return
    }
  }

  subscribeMessage(
    {
      msgkey,
      subscribeMessageConfig,
    },
    applyId => {
      if (applyId) {
        e.applyId = applyId
      }
      _this[tap].call(_this, e)
    }
  )
}

// 间接订阅微信模板消息
function requestSubscribeMessageByMsgkey(config, _this) {
  return new Promise(resolve => {
    const { msgkey } = config
    const { subscribeMessageConfig } = _this.data

    subscribeMessage(
      {
        msgkey,
        subscribeMessageConfig,
      },
      applyId => {
        resolve(applyId)
      }
    )
  })
}

// 获取配置的消息模板
async function getMessageTemplate(_page) {
  const { msgKeyConfig } = require('../config/msg')
  let subscribeMessageConfig = _page.data.subscribeMessageConfig
  if (subscribeMessageConfig?.length) {
    let targetData = JSON.parse(JSON.stringify(subscribeMessageConfig))

    let target = []
    for (let i = 0; i < targetData.length; i++) {
      const { moduleLabel, nodeLabel } = msgKeyConfig.find(item => item.key == targetData[i].msgkey).value // 匹配业务节点
      const nodeLabelBindData = { nodeLabel, msgkey: targetData[i].msgkey, template: null }
      const item = target.find(item => item.moduleLabel === moduleLabel)
      if (item) {
        item.nodeLabels.push(nodeLabelBindData)
      } else {
        target.push({
          moduleLabel,
          nodeLabels: [nodeLabelBindData],
        })
      }
    }

    // 获取接口数据,组装数据
    for (let i = 0; i < target.length; i++) {
      try {
        let res = await getMsgTemplates({
          mallId: getApp().globalData.mallId,
          appId: getApp().globalData.appId,
          source: 2,
          moduleLabel: target[i].moduleLabel,
          nodeLabels: target[i].nodeLabels.map(item => item.nodeLabel),
        })
        if (res.m === 1 && res.d != null) {
          res.d.forEach((item, index) => {
            target[i].nodeLabels[index].template = item
          })
        }
      } catch (e) {}
    }

    for (let i = 0; i < targetData.length; i++) {
      const msgkey = targetData[i].msgkey
      let template = null
      target.forEach(item => {
        item.nodeLabels.forEach(item2 => {
          if (item2.msgkey === msgkey) {
            template = item2.template
          }
        })
      })
      targetData[i].template = template
    }
    _page.data.subscribeMessageConfig = targetData
  }
}

function getSubscribeMessageAuth({ msgkey }) {
  const api = require('../config/api')
  const common = require('../common')
  const { msgKeyConfig } = require('../config/msg')
  const { getMiniOpenIdSync } = require('../app/basicData')

  return new Promise(async resolve => {
    const { moduleLabel, nodeLabel } = msgKeyConfig.find(item => item.key == msgkey).value // 匹配业务节点
    const miniOpenId = await getMiniOpenIdSync()

    common.invokeAPI(
      `${api.ApiRoutUrl_Msg2}sub/authQuery`,
      {
        moduleLabel,
        nodeLabel,
        mallId: getApp().globalData.mallId,
        source: 2,
        appId: getApp().globalData.appId,
        userId: common.getCookie('_uid') || 0,
        channelUserId: miniOpenId,
      },
      {
        successCallback: function(res) {
          if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
            resolve(res.d.needReAuth)
          } else {
            resolve(false)
          }
        },
        errorCallback: function() {
          resolve(false)
        },
      }
    )
  })
}

module.exports = {
  getMessageTemplate,
  requestSubscribeMessage,
  requestSubscribeMessageByMsgkey,
  getSubscribeMessageAuth,
}
