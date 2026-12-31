import axios from 'axios'
import store from '@/store/index'
import common from '@/libs/utils/common'
import msgKeyConfig from '@/libs/utils/config/msgConfig/msg'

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

  const item = authflagEnum.find((item) => item.id === id)
  return item ? item.authFlag : ''
}

// 回传用户订阅消息
async function uploadAuthData(params) {
  const { templateList, moduleId, nodeId, applyId } = params
  const { miniOpenId, lightUid, appId, uid, mid } = store.getters

  await axios({
    url: 'api/msg2/sub/uploadAuthData',
    data: {
      mallId: mid,
      source: 2,
      auth: {
        appId,
        userId: uid,
        uuid: lightUid,
        channelUserId: miniOpenId,
      },
      authApplies: templateList,
      moduleId: moduleId,
      nodeId: nodeId,
      ApplyId: applyId,
    },
  })
}

// 打开订阅消息
function requestSubscribeMessage(config) {
  return new Promise(async (resolve) => {
    let result = null
    const { msgkey, subscribeMessageConfig, checkreauth } = config

    if (subscribeMessageConfig) {
      const item = subscribeMessageConfig.find((item) => item.msgkey == msgkey)
      if (item?.template) {
        result = item.template
      }
    }

    if (result == null) {
      resolve({ applyId: '', needReAuth: false })
      return
    }

    if (checkreauth) {
      const needReAuth = await getSubscribeMessageAuth({ msgkey })
      if (!needReAuth) {
        resolve({ applyId: '', needReAuth: false })
        return
      }
    }

    const { templateList, moduleId, nodeId } = result
    const tmplIds = templateList.map((item) => item.priTemplateId)
    const applyId = common.guid.createUuid().toString('N') // 用于各业务查询订阅消息

    uni.requestSubscribeMessage({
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
        resolve({ applyId, needReAuth: true })
      },
      fail: (res) => {
        // 回传订阅数据
        templateList.forEach((item) => {
          item.authFlag = -1
          item.failreason = res.errMsg
        })
        uploadAuthData({ templateList, moduleId, nodeId, applyId })
        resolve({ applyId, needReAuth: true })
      },
    })
  })
}

// 获取配置的消息模板
function getMessageTemplate(config) {
  return new Promise(async (resolve) => {
    const { mid, appId } = store.getters
    const { subscribeMessageConfig } = config
    if (subscribeMessageConfig?.length) {
      const subMsgConfig = JSON.parse(JSON.stringify(subscribeMessageConfig))
      for (let i = 0; i < subMsgConfig.length; i++) {
        const { moduleLabel, nodeLabel } = msgKeyConfig.find((item) => item.key == subMsgConfig[i].msgkey).value
        try {
          const res = await axios({
            url: 'api/msg2/sub/getTemplate',
            data: {
              mallId: mid,
              appId,
              source: 2,
              moduleLabel,
              nodeLabel,
            },
          })
          if (res.m === 1 && res.d != null) {
            const { templateList, moduleId, nodeId } = res.d
            if (templateList != null && templateList.length) {
              subMsgConfig[i].template = {
                templateList,
                moduleId,
                nodeId,
              }
            } else {
              subMsgConfig[i].template = null
            }
          }
        } catch (e) {
          subMsgConfig[i].template = null
        }
      }
      resolve(subMsgConfig)
    } else {
      resolve(null)
    }
  })
}

function getSubscribeMessageAuth({ msgkey }) {
  return new Promise(async (resolve) => {
    const { moduleLabel, nodeLabel } = msgKeyConfig.find((item) => item.key == msgkey).value // 匹配业务节点
    const { mid, appId, uid, miniOpenId } = store.getters

    const res = await axios({
      url: 'api/msg2/sub/authQuery',
      data: {
        moduleLabel,
        nodeLabel,
        mallId: mid,
        source: 2,
        appId: appId,
        userId: uid,
        channelUserId: miniOpenId,
      },
    })

    if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
      resolve(res.d.needReAuth)
    } else {
      resolve(false)
    }
  })
}

module.exports = {
  getMessageTemplate,
  requestSubscribeMessage,
  getSubscribeMessageAuth,
}
