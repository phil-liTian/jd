import ucommon from './ucommon'
import ublacklist from './ublacklist'
const alicard = {
  async initLoad() {
    // 自动登录
    const { d } = await this.$store.dispatch('user/aliCardLogin', { LoginType: 1 })

    if (d.Token) {
      const res = await this.$store.dispatch('user/getOpenCardStatus')
      if (res.d.IsMember) {
        this.aliCardstate = 2
        alicard.aliOnComplated.call(this)
        return
      }
    }
    uni.hideLoading()
    // 注册
    await ucommon.regShow.call(this)
  },
  initShow() {},
  async openAliCard() {
    const that = this
    // 没猫酷卡，走支付宝领卡流程
    await this.$store.dispatch('user/registry', {
      loginType: 2,
      cb: async function (res) {
        /**
         * 全屏交互下回调缺陷, 统一走onshow监听，已废弃
         * a.侧滑回退无法监听
         * b.支付宝领卡异步等待无法回调
         * c.正常领卡成功，在成功页、业务页onshow之前就执行了回调
         * d.无法监听左上角退出10001 是否完成领卡
         *
         * 目前支付宝已更新为半屏交互，以上问题目前可以忽略，直接在回调下处理
         */
        that.isAliShowAct = true
        alicard.aliCallback.call(that)
        that.viewHidden = true
      },
    })
    uni.hideLoading()
  },
  async aliCallback() {
    if (!this.isAliShowAct) {
      return
    }
    // 开卡回调不准确，统一尝试登录，获取结果, LoginType, 1|静默登录 2|快捷登录
    const { d, m, e } = await this.$store.dispatch('user/aliCardLogin', { LoginType: 2 })
    if (m === -1) {
      //黑名单拦截
      ublacklist.fnBlackList.call(this, d, e)
      //加延迟是为了展示完黑名单弹框后再跳走
      setTimeout(() => {
        if (getCurrentPages().length > 1) {
          const pages = getCurrentPages() // 获取当前页面栈
          const currentPage = pages[pages.length - 1] // 获取当前页面实例
          const url = currentPage.route
          this.$common.goRoutePage({ url, routeType: 'replace' })
        } else {
          this.$common.goRoutePage({ url: '/v/index/index', routeType: 'replaceAll' })
        }
      }, 3000)
      return
    }
    // 登录失败
    if (!d?.Token) {
      if (getCurrentPages.length > 1) {
        uni.navigateBack()
      } else {
        this.$common.goRoutePage({ url: '/v/index/index', routeType: 'replaceAll' })
      }
      return
    }
    // 开卡成功后触发协议接口
    await this.submitAgreementData()
    if (d?.Token && this.skipSuccessPage) {
      // 跳过成功页
      alicard.aliOnComplated.call(this)
      return
    }
    // 开卡中
    this.aliCardstate = 1
    if (d?.Token) {
      // 倒计时5s
      alicard.aliStatusCountTime.call(this)
      // 多次尝试获取状态
      alicard.getOpenCardStatus.call(this)
    }
  },
  // 猫酷开卡完成去个人中心
  aliOnComplated() {
    this.aliDisableAuto = true
    const $route = getCurrentPages()[getCurrentPages().length - 2]
    const url = this.opts.redirectUrl || $route?.$page?.fullPath || '/v/home/user/index'
    this.$common.goRoutePage({ url, routeType: 'replaceAll' })
  },
  async getOpenCardStatus() {
    const res = await this.$store.dispatch('user/getOpenCardStatus')
    if (res.d.IsMember) {
      // 成功生成猫酷会员卡(true隐含有异步结果)
      this.aliCardstate = 2
      alicard.aliSucCountTime.call(this)
    } else {
      // 未生成猫酷卡,轮询5s验证异步状态 0不存在 1处理中 2成功 3失败
      if (res.d.SyncState === 0 || res.d.SyncState === 1) {
        // 超时失败
        if (this.waitTimeLoading <= 0) {
          this.aliCardstate = 3
          return
        }
        // 处理中,继续请求
        setTimeout(() => {
          alicard.getOpenCardStatus.call(this)
        }, 1000)
      } else {
        // 获取到失败状态
        this.aliCardstate = 3
      }
    }
  },
  // 开卡状态倒计时
  aliStatusCountTime() {
    const timesInterval = setInterval(() => {
      let times = this.waitTimeLoading
      if (times === 0) {
        clearInterval(timesInterval)
        return false
      } else {
        times--
      }
      this.waitTimeLoading = times
    }, 1000)
  },
  // 开卡成功倒计时
  aliSucCountTime() {
    this.timesInterval = setInterval(() => {
      let times = this.waitTimeSuccess

      if (times === 0) {
        clearInterval(this.timesInterval)
        if (!this.aliDisableAuto) {
          alicard.aliOnComplated.call(this)
        }
        return false
      } else {
        times--
      }
      this.waitTimeSuccess = times
    }, 1000)
  },
  gotoUser() {
    this.aliDisableAuto = true
    this.goRoutePage({ url: '/v/home/user/index', routeType: 'replaceAll' })
  },
}
export default alicard
