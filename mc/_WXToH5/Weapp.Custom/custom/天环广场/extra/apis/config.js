const { getCustomConfig } = require('./common')


const getAppConfig = (key) => {
  return getCustomConfig({ key})
    .then(res => {
      const raw = res && res.d && res.d.data && res.d.data.configValuesJson
      if (!raw) return {}
      try {
        return JSON.parse(raw) || {}
      } catch (e) {
        console.warn(`[${key}] JSON 解析失败`, e)
        return {}
      }
    })
    .catch(err => {
      console.warn(`[${key}] 读取失败`, err)
      return {}
    })
}

module.exports = {
  getAppConfig,
}
