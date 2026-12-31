import axios from './request'
import store from '@/store/index'
const handlerCodeV2URL = async (url) => {
  if (url.includes('a/code/v2/')) {
    const newUrlRegex = /a\/code\/v2(?!pos)\/\d+\/(\d+)\/(\d+)/
    if (url && newUrlRegex.test(url)) {
      console.log('duanmachulicodev2 ')
      url = await handleNewUrlFormat(url)
      console.log('处理完成url ', url)
      return url
    } else {
      console.log(url, 'pos222')
      // V2后面的 3 为后台生成的 id
      //普通二维码https://m-t.mallcoo.cn/a/code/v2/3/v%2Fhome%2Fuser%2Findex%3Fmid%3D10008
      const pattern = /\/\d+\/(.*)/
      const match = url.match(pattern)
      try {
        console.log(url, 'urlv2')
        url = hanlderPostURL(match[1])
        return url
      } catch (error) {
        console.error('Failed to decode URL:', error)
      }
    }
  } else {
    return url
  }
}
//处理普通二维码a/code/v2/9/xxx（短链生成）/10008
const handleNewUrlFormat = async (url) => {
  console.log(url, 'handleNewUrlFormat')
  // 提取URL中的查询参数
  const queryIndex = url.indexOf('?')
  let queryParams = ''
  if (queryIndex !== -1) {
    queryParams = url.substring(queryIndex)
    url = url.substring(0, queryIndex)
  }
  console.log(queryParams, 'queryParams')
  const newUrlRegex = /a\/code\/v2\/\d+\/(\d+)\/(\d+)/
  const newCollect = url.match(newUrlRegex)
  console.log(newCollect, 'newCollectcccc')
  if (newCollect && newCollect.length > 2) {
    const shortCode = newCollect[1]
    const tempMallId = parseInt(newCollect[2])
    const mallLogoUrl = `a/liteapp/api/WxMiniAppCode/GetWxaShortCodeOrign`
    const postData = {
      MallId: tempMallId,
      Key: parseInt(shortCode),
    }
    const res = await axios({
      url: mallLogoUrl,
      data: postData,
    })
    if (res.d?.OrignText) {
      let deCodeTxt = decodeURIComponent(res.d.OrignText)
      if (tempMallId && +tempMallId != store.getters.mid) {
        store.commit('base/setMid', tempMallId)
      }
      // 如果有查询参数,拼接到解析后的地址
      if (queryParams) {
        deCodeTxt += deCodeTxt.includes('?') ? queryParams.replace('?', '&') : queryParams
      }
      console.log(deCodeTxt, 'deCodeTxt')

      return deCodeTxt
      // this.goRoutePage({ url: deCodeTxt, routeType: 'replaceAll' })
    } else {
      return url
    }
  } else {
    return url
  }
}
//特殊处理处理小票二维码过长的问题https://m-crm.joycity.mobi/a/code/v2/9/pos?mid=10023&fn=UtKaANhkw%2FbXpK0VCPp82t6wygizcEcYVu2UVYEm8z5RRzWGZvD3NzmI5Y9plabS1xgwAcQ3iQ0%3D
const hanlderPostURL = (url) => {
  url = url.startsWith('pos?') ? url : decodeURIComponent(url)
  //如果是pos 开始则拼接为正常的业务地址
  const values = getUrlDetails(url)
  const mid = values.mid
  if (mid != store.getters.mid) {
    store.commit('base/setMid', mid)
  }
  if (url.startsWith('pos?')) {
    return `${store.getters.domain}v/user/point/index/index?${values.value}`
  }

  return url
}
const getUrlDetails = (url) => {
  // 获取 pos 后的所有内容
  const posContent = url.split('?')[1]
  // 获取 mid 对应的值
  const params = posContent.split('&')
  const paramsObj = {}

  let midValue = null
  for (let i = 0; i < params.length; i++) {
    const pair = params[i].split('=')
    paramsObj[pair[0]] = pair[1]
    if (pair[0] === 'mid') {
      midValue = pair[1]
      // break
    }
  }

  return {
    value: posContent,
    mid: midValue,
    paramsObj,
  }
}
export default {
  handlerCodeV2URL,
  getUrlDetails,
}
