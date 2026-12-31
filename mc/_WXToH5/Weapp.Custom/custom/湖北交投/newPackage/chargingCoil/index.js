const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const initPageData = require('../../utils/page/initPageData.js')
const { requestPostClaimCoupon, requestPostChargingCoupon } = require('../../extra/http/request.js')

const juanMap = (num) => {
    if (num === 0) {
        return '使用'
    } else if (num === 1) {
        return '已失效'
    } else if (num === -1) {
        return '已使用'
    }else if (num === 2) {
        return '已过期'
    }
}
let timer = null
Page(
    master.build({
        data: {
            // url:'https://m.mallcoo.cn/a/liteapp/13022/navigateToMiniProgram?appId=wx215704b67d86b274&path=/pages/loadHome/index?_needLogin%3D1%26_needTicket%3D1%26env%3Drelease',
            url: 'https://m.mallcoo.cn/a/liteapp/13022/navigateToMiniProgram?appId=wx215704b67d86b274&path=/page_my/pages/cardPackage/energyCard?_needLogin%3D1%26_needTicket%3D1%26env%3Drelease%26tabCur%3D2',
            navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
            bottomHeight: 0,
            isLogin: common.isLogin(),
            bottomTexts: [
                '领取资格：仅活动期间（8.20～9.10）注册新会员可领取优惠券；活动期间（8.20～9.10）每位新会员限领一次，一次可领取充电消费满30元减5元优惠券*2；',
                '发券数量：限量1000张，先到先得、领完即止；',
                '券适用范围：新能源公司所辖充电站；',
                '券有效期：发放后72小时内；',
            ],
            isClaim: false,
            claimList:[],
        },
        async safeAreaHandle () {
            let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
            this.setData({
                bottomHeight: (screenHeight - bottom) * pixelRatio,
            })
        },
        onLoad () {
            this.safeAreaHandle()
        },
        onUnload () {
            clearInterval(timer)
        },
        onReady () {
            setTimeout(()=>{
                this.toast = this.selectComponent('#toast')
                console.log(this.toast)
            },1000)

        },
        // 领取优惠券
        async getCoupon () {
            if (!this.data.isLogin) {
                this.gotoLogin()
            }
            try{
                await requestPostClaimCoupon()
                this.loop()
            }catch(err){
                this.toast.show({
                    message: err,
                    duration: 2000, // 可选，默认2000ms
                })
            }

        },
        onShow () {
            this.loop()
            this.setData({
                isLogin: common.isLogin(),
            })
            initPageData.setPage(this)
        },
        onHide (){
            clearInterval(timer)
        },
        timeFormat (time) {
            time = time.toString().length===10?(time *1000):time
            const date = new Date(time)
            const month = date.getMonth() + 1
            const day = String(date.getDate()).padStart(2, '0')
            const hours = String(date.getHours()).padStart(2, '0')
            const minutes = String(date.getMinutes()).padStart(2, '0')
            return `${month}月${day}日 ${hours}:${minutes} 过期`
        },
        //查询领卷状态
        async getStatus () {
            let { coupons } = await requestPostChargingCoupon()
            coupons = coupons.map(i=>{
                return {
                    ...i,
                    statusName:juanMap(i.status),
                    timeFormat:this.timeFormat(i.endTime),
                }
            })
            this.setData({
                claimList:coupons,
            })
        },
        async loop (){
            await this.getStatus()
            console.log(this.data.claimList,'claimList')
            if(this.data.claimList.length>0){
                let count = 1000*60*10
                timer = setInterval(this.getStatus,count)
            }
        },
        //点击优惠券
        handlerClaim (e){
            const {item} = e.currentTarget.dataset
            if(item.status === 0){
                this.gotoPage(e)
            }else{
                this.toast.show({
                    message: `优惠卷${item.statusName}`,
                    duration: 2000,
                })
            }
        },
    })
)