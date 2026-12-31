const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
import {isDoubleMember} from '../../../extra/apis/user/index'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
        loginStatus: false,
    },
    autologinCallback () {
        this.data.loginStatus = true
        this.checkDoubleMember()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    checkDoubleMember () {
        if(!common.isLogin()) {
            const {domain, mallId} = getApp().globalData
            common.goAuthPage(`${domain}a/custom/${mallId}/doubleMemberRedirect?callbackUrl=${this.options.callbackUrl}`,112,null,'reLaunch')
            return
        }
        isDoubleMember().then(res => {
            const ismember = res.d
            if (ismember) {
                common.goRoutePage(decodeURIComponent(this.options.callbackUrl), 'reLaunch')
            } else {
                const {domain, mallId} = getApp().globalData
                const url = `${domain}a/custom/${mallId}/member?callbackUrl=${this.options.callbackUrl}&_ops_id=112`
                common.goRoutePage(url, 'reLaunch')
            }
        })
    },
    onShow () {
        if(!this.data.loginStatus) {
            return
        }
        this.checkDoubleMember()
    },

  })
)
