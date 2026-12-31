const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
const ApiRootUrl_User = `${getApp().globalData.domain}api/user`
const ApiRootUrl_Home = `${getApp().globalData.domain}api/home`
const statistics = require('../../utils/statistics/statistics.js')

const wxcard = {
  async open (self, wxMNPOpenID) {
    const mchId = await this.getWxMchInfo(self)
    if (mchId === undefined) return
    const authScene = common.getQueryString(self.data.redirectUrl || '', 'auth_scene') || ''
    const transactionId = common.getQueryString(self.data.redirectUrl || '', 'transaction_id') || ''
    let pluginUrl = `plugin://businessCirclePlugin/index?openid=${wxMNPOpenID}&mch_id=${mchId}&member_status=0&card_open_nav=back`
    if (authScene) {
      pluginUrl += `&auth_scene=${authScene}`
    }
    if (transactionId) {
      pluginUrl += `&transaction_id=${transactionId}`
    }

    wx.navigateTo({
      url: pluginUrl,
    })
    // 解决回退,监听
    self.setData({ 'wxCard.isWxCardOpen': true })
  },
  //获取微信商圈商户号
  getWxMchInfo: function (self) {
    return new Promise(function (resolve) {
      if (self.data.wxCard.mch_id) {
        return resolve(self.data.wxCard.mch_id)
      }
      var url = `${getApp().globalData.domain}api/businesscircle/mppay/GetWxMchInfo`
      var data = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(url, data, {
        successCallback: function (res) {
          resolve(res.d?.MchId)
        },
        errorCallback: function () {
          resolve()
        },
      })
    })
  },
  // 获取后台微信卡开关
  async getWxCard (self) {
    // 未申请插件不让使用
    try {
      await requirePlugin.async('businessCirclePlugin')
    } catch (e) {
      return
    }
    return new Promise((resolve) => {
      common.invokeAPI(
        `${ApiRootUrl_User}/WeixinMember/GetConfig`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: async (res) => {
            try {
              const isOpen = res.d?.IsOpen
              // 集团版判断是否登录，满足注册开卡及支持微信卡，走微信卡流程
              if (self.data.isRegisterOpenCard && isOpen) {
                self.setData({
                  flow: 'wxcard',
                  btnName1: '快捷注册登录并授权自动积分',
                  btnName2: '手机号登录',
                  useUserAuthorize: false,
                  'quickLogin.wxcardOpen': true,
                })
                const mchId = await this.getWxMchInfo(self)
                if (mchId === undefined) return
                self.setData({ 'wxCard.mch_id': mchId })
              }
            } catch (e) {
            } finally {
              resolve()
            }
          },
          errorCallback: function () {
            resolve()
          },
        }
      )
    })
  },
  // 获取微信组件信息
  async getLoginStatus (self) {
    const MiniAuthCode = await common.getcodeSync().catch(() => {})
    const extraParams = self.getVerifyGraphicParams(true)
    const riskVerifyParams = self.getRiskVerifyData()
    const tdVerifyHeaderParams = await self.getTdVerifyData()
    const ip = await common.getIP()
    return new Promise((resolve, reject) => {
      common.invokeAPI(
        `${ApiRootUrl_User}/WeixinMember/${self.data.loadGraphicPlugin ? 'LoginV2_Encrypt_Slide_Risk' : 'LoginV2_Encrypt_Risk'}`,
        {
          MallID: getApp().globalData.mallId,
          MiniAuthCode,
          MiniAppID: getApp().globalData.appId,
          AuthCode: self.data.wxOpenCode,
          WeChatMiniProgramUnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
          LightUID: common.getCookie('_light_uid'),
          Scene: 1,
          ip: ip,
          ...extraParams,
          ...riskVerifyParams,
        },
        {
          ...tdVerifyHeaderParams,
          successCallback: res => {
            self.resetRiskVerifyData()
            resolve(res)
          },
          errorCallback: res => {
            if (res.m !== 353 && res.m !== 354) {
              self.setData({ 'wxCard.isWxCardOpen': false })
            }
            self.resetRiskVerifyData()
            if (res.m === -1) {
              wx.hideLoading()
              self.setData({ viewHidden: true })
              self.fnBlackList(res)
              resolve(null)
            } else if (res.m === 353 || res.m === 354) {
              // 触发风控验证
              wx.hideLoading()
              self.triggerRiskVerify({
                success: () => {
                  wx.showLoading({
                    title: '正在处理中...',
                    mask: true,
                  })
                  resolve(this.getLoginStatus(self))
                },
                fail: () => {
                  self.setData({ viewHidden: true, 'wxCard.isWxCardOpen': false })
                  wx.hideLoading()
                  // 取消验证后重新拿一次code
                  common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
                  reject()
                },
              })
            } else {
              if (res.m > 40000) {
                // code异常
                common.showToast('登录失败，请稍后重试')
                setTimeout(() => {
                  common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
                  resolve(null)
                }, 1000)
              } else if (res.m === 2501 || res.m === 0) {
                // code异常
                common.showToast(res.e)
                setTimeout(() => {
                  common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
                  resolve(null)
                }, 1000)
              } else {
                wx.hideLoading()
                self.setData({ viewHidden: true })
                setTimeout(() => {
                  common.showToast(res.e)
                  resolve(null)
                }, 500)
              }
            }
          },
        }
      )
    })
  },
  async login (self) {
    try {
      const res = await this.getLoginStatus(self)
      if (!res) return
      if (res?.d?.Mobile) {
        self.setData({ 'wxCard.isWxCardOpen': false })
        const token = res.d.Token
        const mobile = res.d.Mobile
        common.setCookie(siteCommon.Cookie_Mobile, mobile)
        if (token) {
          common.setCookie(siteCommon.Cookie_TokenName, `${token},${res.d.ProjectType}`)
          common.setCookie(siteCommon.Cookie_UidName, res.d.UserID)
          await self.acceptCurrentAgreement({ detail: self.data.acceptAgreementData })
          common.goRoutePage(self.data.redirectUrl, 'reLaunch')
        } else {
          // 对微信返回的开卡字段数据源处理
          // 将省市区字段名City调整为猫酷业务对应的ProvincialAreas
          res.d.OpenCardFieldList =
            res.d.OpenCardFieldList?.map(item => {
              if (item.Name === 'City') {
                item.Name = 'ProvincialAreas'
              }
              return item
            }) || []
          // 根据生日计算并添加年龄字段
          const birthdayObj = res.d.OpenCardFieldList.find(item => item.Name === 'Birthday')
          if (birthdayObj) {
            res.d.OpenCardFieldList.push({
              Name: 'Age',
              Value: common.getAgeByBirthday(birthdayObj.Value),
            })
          }
          // 转化微信测返回的用户信息
          let userInfo = {}
          if (res.d.OpenCardFieldList?.length) {
            for (let i = 0; i < res.d.OpenCardFieldList.length; i++) {
              const item = res.d.OpenCardFieldList[i]

              if (item.Name === 'ProvincialAreas') {
                if (item.Value) {
                  userInfo[item.Name] = await this.getCodesByNames(item.Value)
                } else {
                  userInfo[item.Name] = ''
                }
              } else {
                userInfo[item.Name] = item.Value
              }
            }
          }
          userInfo = JSON.stringify(userInfo)
          common.setCookie(siteCommon.Cookie_User_OBC_Settings, userInfo)
          // 获取开绑卡配置
          const openOrBindConfig = self.data.mallCardSetting
          // 比对
          let isToObc = false
          if (openOrBindConfig.IsThirdCRM && openOrBindConfig.IsBindCard && (await this.getThirdCardList(self, userInfo, mobile))) {
            isToObc = true
          } else {
            if (openOrBindConfig.RequiredFieldsList.length) {
              isToObc = this.compareWxAndMcByCardField(
                res.d.OpenCardFieldList,
                openOrBindConfig.RequiredFieldsList.filter(item => item.IsMust)
              )
            } else {
              this.openCard(self, userInfo)
              return false
            }
          }
          if (isToObc) {
            // 去完善开卡资料页完善字段后开卡
            const obcUrl =
              `${getApp().globalData.domain 
              }a/user/${ 
                getApp().globalData.mallId 
              }/obc?${self._formatParams()}&wxCard=1&acceptAgreementData=${JSON.stringify(self.data.acceptAgreementData)}`
            common.goRoutePage(obcUrl, 'redirectTo')
          } else {
            // 直接拿微信开卡字段开卡
            this.checkMallCard(self, userInfo, mobile)
          }
        }
      } else {
        let time = self.data.wxCard.waitTimeLoading
        if (time > 0) {
          setTimeout(() => {
            this.login(self)
          }, 300)
        } else {
          // 删用户后,立即去开卡,必现获取不到任何信息的情况
          self.setData({ viewHidden: true, 'wxCard.waitTimeLoading': 3, isConfirmAgreement: false, acceptAgreementData: {} })
          wx.hideLoading()
        }
      }
    } catch (e) {}
  },
  // 根据省市区中文获取对应code
  getCodesByNames (names = '') {
    const nameArr = names.split(',') || []
    return new Promise(function (resolve) {
      common.invokeAPI(
        `${ApiRootUrl_Home}/RegionV2/Search`,
        {
          provinceName: nameArr[0],
          cityName: nameArr[1],
          dintinctName: nameArr[2],
        },
        {
          successCallback: function (res) {
            let codes = {}
            if (res.d) {
              codes = {
                ProvinceID: res.d.provinceCode,
                Province: res.d.provinceName,
                CityID: res.d.cityCode,
                City: res.d.cityName,
                DistrictsID: res.d.dintinctCode,
                Districts: res.d.dintinctName,
              }
            }
            resolve(JSON.stringify(codes))
          },
          errorCallback: function () {
            resolve('{}')
          },
        }
      )
    })
  },
  // 获取第三方线下卡列表
  getThirdCardList (self, userInfo, mobile) {
    return new Promise(resolve => {
      const postData = {
        MallID: getApp().globalData.mallId,
        Mobile: mobile,
        BindSearchType: 1,
        UserInfo: userInfo,
      }
      common.invokeAPI(api.UserGetThirdCardList, postData, {
        successCallback: function (res) {
          if (res.m === 1) {
            const cardList = res.d?.ThirdCardList
            // 存在线下卡
            if (cardList?.length) {
              resolve(true)
            } else {
              resolve(false)
            }
          } else {
            resolve(false)
          }
        },
        errorCallback: function () {
          resolve(false)
        },
      })
    })
  },
  // 比较 微信会员卡开完卡返回字段集合 和 猫酷需要开卡字段集合 判断是否跳转去完善开卡资料页
  compareWxAndMcByCardField (wxArr = [], mcArr = []) {
    if (!mcArr.length) {
      // 不需要完善开卡字段
      return false
    }
    if (wxArr.length < mcArr.length) {
      // 微信提供的开卡字段数量 小于 猫酷所需开卡字段数量 一定需要用户去完善 （大部分情况在这里已经拦截了）
      return true
    }
    for (let i = 0; i < mcArr.length; i++) {
      // 遍历猫酷开卡字段集合
      const findObj = wxArr.find(item => {
        // 查找每个猫酷开卡字段在微信开卡字段集合中对应的对象
        return item.Name === mcArr[i].Name
      })
      if (!findObj) {
        // 如果存在没有查到的直接判定需要用户去完善开卡资料
        return true
      }
      if (mcArr[i].IsMust && !findObj.Value) {
        // 如果猫酷卡字段必填，但是相应微信卡字段没有提供值 直接判定需要用户去完善开卡资料
        return true
      }
    }
    return false
  },
  // 避免下一环节提交显示资料不完整，需提前验证卡信息
  checkMallCard (self, userInfo, mobile) {
    const that = this
    const cardSetting = self.data.mallCardSetting
    let postData = {
      MallID: getApp().globalData.mallId,
      Mobile: mobile,
      mcSetting: userInfo,
    }
    common.invokeAPI(api.UserCheckMallCard, postData, {
      successCallback: function (res) {
        that.openCard(self, userInfo)
      },
      errorCallback: function (res) {
        self.setData({
          disabled: false,
        })
        common.showToast(res.e)
      },
    })
  },
  // 注册开卡
  async openCard (self, userInfo) {
    const MiniAuthCode = await common.getcodeSync().catch(() => {})
    const riskVerifyParams = self.getRiskVerifyData()
    const tdVerifyHeaderParams = await self.getTdVerifyData()
    const ip = await common.getIP()
    common.invokeAPI(
      `${ApiRootUrl_User}/WeixinMember/OpenOrBindCardV2_Encrypt_Risk`,
      {
        MallID: getApp().globalData.mallId,
        MiniAuthCode,
        MiniAppID: getApp().globalData.appId,
        userInfo,
        SNSType: 3,
        DataSource: 11,
        InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
        BusinessSourceID: self.data.params.businessSourceID,
        BusinessSourceData: self.data.params.businessSourceData,
        LightUID: common.getCookie('_light_uid'),
        ip,
        ...riskVerifyParams,
      },
      {
        ...tdVerifyHeaderParams,
        successCallback: async res => {
          self.resetRiskVerifyData()
          self.setData({ 'wxCard.isWxCardOpen': false })
          const token = res.d?.Token
          if (token) {
            common.setCookie(siteCommon.Cookie_TokenName, `${token},${res.d.ProjectType}`)
            common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
            await self.acceptCurrentAgreement({ detail: self.data.acceptAgreementData })
            // 动作埋点-开卡成功-携带外部渠道
            const ss = wx.getLaunchOptionsSync().query?.ss
            if (ss) {
              statistics.trackOpts.utm.sceneSource = ss
              statistics.trackOpts.user.uid = common.getUid()
              common.saAddEventArg({
                eventarg: '49de4b',
              })
            }
            // 跳过成功页，直接返回
            if (self.data.params.isGoSuccessPage == 0) {
              common.goRoutePage(self.data.redirectUrl, 'reLaunch')
              return
            }
            wx.hideLoading()
            self.selectComponent('#mcCardResult').show({ wxCard: 1 })
          }
        },
        errorCallback: res => {
          self.resetRiskVerifyData()
          if (res.m === -1) {
            wx.hideLoading()
            self.setData({ viewHidden: true })
            self.fnBlackList(res)
          } else if (res.m === 353 || res.m === 354) {
            // 触发风控验证
            wx.hideLoading()
            self.triggerRiskVerify({
              success: () => {
                wx.showLoading({
                  title: '正在处理中...',
                  mask: true,
                })
                this.openCard(self, userInfo)
              },
              fail: () => {
                // 取消验证后重新拿一次code
                common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
              },
            })
          } else {
            if (res.m > 40000) {
              // code异常
              common.showToast('登录失败，请稍后重试')
              setTimeout(() => {
                common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
              }, 1000)
            } else if (res.m === 2501 || res.m === 0) {
              // code异常
              common.showToast(res.e)
              setTimeout(() => {
                common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
              }, 1000)
            } else {
              wx.hideLoading()
              self.setData({ viewHidden: true })
              setTimeout(() => {
                common.showToast(res.e)
              }, 500)
            }
          }
        },
      }
    )
  },
}
module.exports = wxcard
