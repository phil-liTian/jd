import master from '../../utils/app/master'
const router = require('../../utils/route/route.js')


Page(
  master.build({
    // 充电
    toCharge() {
      console.log('toCharge');
      
      router.goRoutePage(`https://m.mallcoo.cn/a/liteapp/13022/navigateToMiniProgram?appId=wx215704b67d86b274&path=pages/index/index?_needLogin%3D1%26_needTicket%3D1%26env%3Drelease`, '', false, true)
    }
  })
)