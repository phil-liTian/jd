import master from '../../../utils/app/master'
import common from '../../../utils/common'
import siteCommon from '../../../utils/config/site'

Page(master.build({
  async onLoad () { 
    const openId = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    const RSA = await require.async('../../../newPackage/portal/sdk/jsencrypt.min')
    const rsa = new RSA.JSEncrypt()
    rsa.setPublicKey('MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA1DCuRI/Gmzt7RHaiey6SHz1qCy5ZneTgDBRSQHlZxWWX9euajt/Y5UsNPtk1556P5DOfrpLlgj8U8oVxL1KOcKd88x+UGnApScPri8O/dk/ppC1afXYsMYxyTSTjXw19QnVHIq3meS84ay5e7C7ik+QNDhHQPsLbSughSQjBHNpkJCFpr42SXy8D36JldlDLuxLzf1M2nI9RO6qTQtBvUX64wH/9VcNvjetsM99DNMRWNllKt9VjqUB00rNQxY23oC5NPKPg3W4laHwNai0d25qLGGeqA00ryo9KPp4yMfOznwMa6VGbQxqBxaN6lwKTN9aPrees4DIY9sRP5ewBAQIDAQAB')
    var encrypted = rsa.encrypt(Date.now() + openId)
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.options.cu + encrypted)
    common.goRoutePage(decodeURIComponent(this.options.cu) + encrypted , 'redirectTo')

  },
}))