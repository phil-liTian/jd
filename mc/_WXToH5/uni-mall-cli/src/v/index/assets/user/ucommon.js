// 多端用户公共方法
const ucommon = {
  /**
   * 经典注册展示（支付宝、微信）
   * @param {type}
   * 0: 快捷  1:短信  2:密码
   */
  async regShow(type = 0) {
    return new Promise(async (resolve) => {
      // 3个异步在前，使得4个接口同时执行
      ucommon.getMall.call(this)
      ucommon.getPageSource.call(this)
      ucommon.getMallConfig.call(this)
      // 用户协议、注册及开卡配置，需要同步获取图形验证码开关
      await ucommon.getMallCardSetting.call(this)
      if (type === 1) {
        await this.showloginpg()
      }
      this.viewHidden = false
      resolve()
    })
  },
  //获取对外接口数据
  async getPageSource() {
    const res = await this.$axios({
      url: `${process.env.VUE_APP_API_LITEAPP}/lapp/gethomepage`,
      data: {
        MallID: this.mid,
        Platform: 11,
        pageType: 3,
        AppId: this.$store.getters.appId,
      },
    })
    if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
      const page = JSON.parse(res.d)
      this.imgUrl = page.ExItemList[0].Blocks[0].Contents[0].photoSrc
    }
  },
  // 获取商场配置(用户协议/开卡配置)
  getMallCardSetting() {
    return new Promise(async (resolve) => {
      const res = await this.$axios({
        url: 'api/user/MallCardSetting/GetForOpenCard',
        data: {
          MallID: this.mid,
        },
      })
      if (res.m === 1) {
        let desc = this.mallUserAgreementDiyDesc
        let agreementDesc = this.agreementDesc
        let privateDesc = ''
        if (res.d.IsDefaultUserAgreementContent) {
          if (res.d.UserAgreementVer === 1) {
            if (!this.$common.isNullOrEmpty(res.d.UserAgreementName)) {
              agreementDesc = `《${res.d.UserAgreementName}》`
            }
            if (!this.$common.isNullOrEmpty(res.d.PrivacyAgreementName)) {
              privateDesc = `《${res.d.PrivacyAgreementName}》`
            }
          } else if (res.d.UserAgreementVer === 2) {
            desc = !this.$common.isNullOrEmpty(res.d.UserAgreementDiyDesc) ? res.d.UserAgreementDiyDesc : desc
          }
        }
        this.isDefaultUserAgreementContent = res.d.IsDefaultUserAgreementContent
        this.isGraphicVcode = res.d.IsRegVerifiCode
        this.isRegVerifiCodePlat = res.d.IsRegVerifiCodePlat
        this.mallUserAgreementDiyDesc = desc
        this.agreementDesc = agreementDesc
        this.privateDesc = privateDesc
        // 用户协议版本 0：不展示用户协议；1：标准版用户协议；2：自定义文案
        this.mallUserAgreementVer = res.d.UserAgreementVer
        // 是否默认选中用户协议
        this.isAgreementChecked = res.d.IsDefultCheckedUserAgreement
        this.openType = this.isDefaultUserAgreementContent ? (this.isAgreementChecked ? 'getPhoneNumber' : '') : 'getPhoneNumber'

        // 必填和选填信息
        this.mallCardSetting.openCardList = res.d.RequiredFieldsList
        // 是否有猫酷密码
        this.mallCardSetting.hasPwd = res.d.HaveAppPassword
        // 是否注册即开卡
        this.mallCardSetting.isRegisterOpenCard = res.d.IsRegisterOpenCard
        this.mallCardSetting.IsBindCard = res.d.IsBindCard
      } else {
        this.$common.showToast('获取商场配置失败')
      }
      resolve(res)
    })
  },

  /**
   * 国际手机号区号
   */
  async getMallConfig() {
    const res = await this.$axios({
      url: 'api/home/MallConfig/GetByMallID',
      data: {
        MallID: this.mid,
      },
    })
    if (res.m === 1 && !this.$common.isNullOrEmpty(res.d) && !!res.d.IsInternationalMobileNumber) {
      const result = res.d.InternationalMobileCodeList
      result.map((item) => {
        item.name = `${item.Code}(${item.Name})`
      })
      this.areaCode = result
    }
  },
  // 商场logo、名称
  async getMall() {
    const res = await this.$axios({
      url: 'api/home/mall/get',
      data: {
        ID: this.mid,
      },
    })
    if (res.d.Name) {
      this.mallName = res.d.Name
    }
    if (res.d.Logo) {
      this.mallLogo = this.formatImgUrl(res.d.Logo)
    } else {
      this.mallLogo = 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png'
    }
  },
  /**
   * 根据UID查询是否有会员卡
   * @param {*} opts
   */
  async getMallCardConf() {
    return new Promise(async (resolve) => {
      const res = await this.$axios({
        url: 'api/user/user/GetMallCardForMember',
        data: {
          MallID: this.mid,
          UserID: this.$store.getters.uid,
        },
      })
      resolve(res)
    })
  },
}
export default ucommon
