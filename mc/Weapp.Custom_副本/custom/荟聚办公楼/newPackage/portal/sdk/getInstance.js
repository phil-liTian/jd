const {getModulesByName} = require('../../../extra/apis/common')
const instance = require('./index')
import parseTemplate from '../../../extra/extraUtils/parseTemplate'
async function getConfig () {
  const {mallId} = getApp().globalData
  let publicKey = ''
  let licence = ''
  try {
    publicKey = require(`./${mallId}/key`)
    licence = require(`./${mallId}/licence`)
    return {
      licence: licence,
      key: publicKey,
    }
  }catch (e) {
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
  }
  if(!publicKey || !licence) {
    const res = await getModulesByName({
      templateName: 'portal设置',
    })
    const configItem = res.data?.find(n => n.name === 'portal配置')?.elementList[0] || []
    const {key, licence,clientId} = parseTemplate(configItem, ['key', 'licence','clientId']) || {}
    return {
      licence: {
        clientId,
        licence,
      },
      key: key,
    }
  }
}

export default async function  getInstance (opetions) {
  const {licence, key} = await getConfig()
  return instance.default(opetions, key,licence)
}
