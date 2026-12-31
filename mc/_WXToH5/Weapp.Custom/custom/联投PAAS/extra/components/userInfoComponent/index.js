import commonBehavior from '../commonBehavior.js'
import { getUserAndMallCard2, getMallCardInfo, getGrowthValueCondition, getUserBalance, getUserAuthcode, getMyCouponCount } from '../../apis/common.js'
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import QRCode from './weapp-qrcode.js';

Component({
  behaviors: [commonBehavior],
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer (value) {
        if (!value) {
          return
        }
        const isLogin = common.isLogin()
        this.setData({
          isLogin: common.isLogin(),
        })
        if (isLogin) {
          this.getUserAndMallCard2();
          this.getMallCardInfo();
          this.getMyCouponCount();
          this.getUnreadMsg();
        }
      },
    },
    data: {
      type: Object,
      value: {},
      observer: function (val) {
        this.setData({
          data: val
        })
      }
    }
  },
  data: {
    data:{},
    giftList: {},
    userData: '',
    cardData: '',
    userAvatar: '',
    balanceData: {
      balance: 0,
      codeStr: '',
      codrImg: ''
    }, // 余额/二维码
    couponCount: 0, // 优惠券数量
    activeTab: 'consume', // 默认消费类型
    progressPercentage: 0, // 会员进度百分比
    memberLevelData: {}, // 会员等级数据
    memberLevels: {
      current: { value: 0, name: '' },
      minValue: { value: 0, name: '' },
      maxValue: { value: 0, name: '' },
    },
    codeJson: {
      codeHide: true,
      qrCodeStyle: '',
      RefreshTime: 60
    }, // 余额二维码相关
    uid: '', // userId
    isLogin: common.isLogin(),
    autoRefreshTimer: null, // 自动刷新定时器
    showProgressContainer: false, // 控制进度条容器显示
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    IsEmployeeAndNoBindInfo: false, // 控制是员工但是没有绑定用户信息（false:未开通，true:开通）
    unopenedCard: false, // 是否开卡（false:已开，true:未开）
    giftHide: false, // 控制礼包显示隐藏
    giftMemerberHide: false, // 控制完善个人资料礼包显示隐藏
  },

  methods: {
    // 获取用户和商城卡信息
    getUserAndMallCard2: function () {
      let self = this;
      getUserAndMallCard2({ MallId: getApp().globalData.mallId })
        .then(res => {
          if (res != null && res.d != null) {
            const tempUrl = common.formatImgUrl(res.d.Avatar, 120, 120);
            self.setData({
              userAvatar: tempUrl || getApp().globalData.defaultImgUrl,
              userData: {
                name: res.d.NickName,
                Mobile: res.d.Mobile,
                CardNo: res.d.CardNo,
                CardTitle: res.d.CardTitle,
                Bonus: res.d.Bonus,
                IsEmployee: res.d.IsEmployee, //是否员工（1: 是 2:否 0: 未知）
              },
            })
            if (res.d.IsEmployee == 1) {
              self.getUserBalance(); // 查余额
            }
          }
        })
        .catch(err => {
          self.setData({
            userAvatar: getApp().globalData.defaultImgUrl,
          })
          console.error('getUser And MallCard2 error', err);
        });
    },

    // 获取会员卡信息
    getMallCardInfo: function () {
      let self = this;
      getMallCardInfo({ MallId: getApp().globalData.mallId })
        .then(res => {
          if (res != null && res.d != null) {
            self.setData({
              cardData: {
                CardTitle: res.d.CardTitle,
                CardLevel: res.d.CardLevel,
              },
            })
            const tempUrl = common.formatImgUrl(res.d.CardPhoto, 686, 216);
            self.setData({
              'cardData.CardPhoto': tempUrl,
              uid: res.d.UID,
            })
            if(self.data.uid) {
              self.getMemberLevel(); // 根据uid调会员等级接口
            }
          }
        }).catch(err => {
          console.error('get Mall CardInfo error', err)
          //如果没有会员卡的话，就跳转到开卡页面
          // if (err.m == 403 || err.m == 416) {
            self.setData({
              unopenedCard: true,
            })
          // }
        })
    },

    gotoOBC: function (message) {
      let self = this;
      let localurl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/selfintegral';
      var url = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(localurl);
      common.goRoutePage(url, "reLaunch");
    },

    // 获取优惠券数量
    async getMyCouponCount() {
      try {
        const params = {
          MallId: getApp().globalData.mallId,
          SearchType: 1,
        }
        const res = await getMyCouponCount(params);
        this.setData({
          couponCount: res.d
        })
      } catch (error) { 
        console.error(error)
      }
    },

    // 获取员工余额
    async getUserBalance() {
      try {
        const params = {
          MallID: getApp().globalData.mallId,
        }
        const res_balance = await getUserBalance(params, { notShowError: true });
        if (res_balance.d) {
          this.setData({
            'balanceData.balance': res_balance.d.Balance,
          })
        }
      } catch (error) {
        console.error(error);
        this.setData({
          IsEmployeeAndNoBindInfo: true,
        })
      }
    },

    // 获取二维码
    async getUserAuthcode() {
      try {
        const params = {
          MallID: getApp().globalData.mallId,
        }
        const res_code = await getUserAuthcode(params);
        if (res_code.d && res_code.d.AuthCode) {
          this.setData({
            'balanceData.codeStr': res_code.d.AuthCode,
          }, () => {
            this.generateQRCode();
          });
        }
      } catch (error) {
        console.error(error)
      }
    },

    // 生成二维码
    generateQRCode() {
      try {
        wx.showToast({
          title: '数据加载中',
          icon: 'none'
        });
        // 确保尺寸一致，使用rpx转px
        const rpxToPx = wx.getSystemInfoSync().windowWidth / 750;
        const qrcodeSize = 400 * rpxToPx;
        const qrcode = new QRCode('qrcode', {
          text: this.data.balanceData.codeStr,
          width: qrcodeSize,
          height: qrcodeSize,
          colorDark: '#000000',
          colorLight: '#ffffff',
          correctLevel: QRCode.CorrectLevel.H,
          usingIn: this
        });
        qrcode.makeCode(this.data.balanceData.codeStr, () => {
          console.log('codeStr success');
          wx.hideToast();
        });
      } catch (error) {
        wx.hideToast();
        wx.showToast({
          title: '数据加载异常',
          icon: 'none'
        });
      }
    },

    // 更新进度条
    updateMemberLevels() {
      try {
        // 首先判断是否应该显示进度条
        const { memberLevelData } = this.data;
        if (!memberLevelData || Object.keys(memberLevelData).length === 0) {
          this.setData({ showProgressContainer: false });
          return;
        }
        
        // 获取规则数据
        const consumeRules = memberLevelData.ConsumeGrowthRule || [];
        const assetRules = memberLevelData.AssetGrowthRule || [];
        const hasConsumeRules = consumeRules.length > 0;
        const hasAssetRules = assetRules.length > 0;
        
        // 判断不动产成长值是否存在且有效
        const currentAssetValue = memberLevelData.CurrentAssetGrowthValue;
        const hasAssetValue = currentAssetValue !== undefined && 
                            currentAssetValue !== null && 
                            parseFloat(currentAssetValue) >= 0;
        
        // 确定显示哪种类型的进度条
        let activeTab = 'consume'; // 默认显示消费
        let showProgress = false;

        if (hasConsumeRules) {
          // 有消费规则时，默认显示消费（无论是否有不动产）
          activeTab = 'consume';
          showProgress = true;
        } else if (!hasConsumeRules && hasAssetValue && hasAssetRules) {
          // 没有消费规则但有不动产成长值且AssetGrowthRule有数据时，展示不动产
          activeTab = 'asset';
          showProgress = true;
        } else {
          // 没有消费规则，且（没有不动产成长值 或 没有不动产规则）时，不展示
          showProgress = false;
        }

        this.setData({
          activeTab: activeTab,
          showProgressContainer: showProgress
        });

        if (!showProgress) return;
        
        this.setData({
          memberLevels: {
            current: { value: 0, name: "" },
            minValue: { value: 0, name: "" },
            maxValue: { value: 0, name: "" },
          },
        })
        
        // 获取当前值和规则
        const currentValue =
          parseInt(
            activeTab === "consume"
              ? memberLevelData.CurrentConsumeGrowthValue
              : memberLevelData.CurrentAssetGrowthValue,
          ) || 0
        const growthRules =
          (activeTab === "consume"
            ? memberLevelData.ConsumeGrowthRule
            : memberLevelData.AssetGrowthRule) || []
        const currentCardLevel = memberLevelData.CurrentCardLevel
      
        if (growthRules.length === 0) {
          this.setData({ showProgressContainer: false });
          return;
        }
        
        // 按GrowthValue排序用于找最小值
        const sortedByGrowth = [...growthRules].sort((a, b) => a.GrowthValue - b.GrowthValue)
        // 按CardLevel排序用于找最大值
        const sortedByLevel = [...growthRules].sort((a, b) => a.CardLevel - b.CardLevel)
        
        // 找到小于或等于当前成长值的最大的等级（作为minValue）
        let minLevelRule = null
        for (let i = sortedByGrowth.length - 1; i >= 0; i--) {
          if (sortedByGrowth[i].GrowthValue <= currentValue) {
            minLevelRule = sortedByGrowth[i]
            break
          }
        }
        
        // 找到大于当前CardLevel的最接近的等级（作为maxValue）
        let maxLevelRule = null
        for (let i = 0; i < sortedByLevel.length; i++) {
          if (sortedByLevel[i].CardLevel > currentCardLevel) {
            maxLevelRule = sortedByLevel[i]
            break
          }
        }
        
        let minValue,
          maxValue,
          currentName = "",
          minName = "",
          maxName = ""
        
        // 获取当前等级名称
        const currentRule = sortedByLevel.find(
          rule => rule.CardLevel === currentCardLevel,
        )
        currentName = currentRule ? currentRule.CardTitle : ""
        
        // 设置最小值（基于成长值）
        if (minLevelRule) {
          minValue = minLevelRule.GrowthValue
          minName = minLevelRule.CardTitle
        } else {
          minValue = 0
          minName = ""
        }
        
        // 设置最大值（基于卡等级）
        if (maxLevelRule) {
          maxValue = maxLevelRule.GrowthValue
          maxName = maxLevelRule.CardTitle
        } else if (currentRule) {
          // 已达到最高等级，使用当前等级
          maxValue = currentRule.GrowthValue
          maxName = currentRule.CardTitle
        } else {
          // 异常情况，使用默认值
          maxValue = currentValue > 0 ? currentValue : 100
          maxName = ""
        }

        // 兼容处理：当左侧最小值大于或等于右侧最大值时，左侧最小值应该取前一个等级
        if (minValue >= maxValue && sortedByGrowth.length > 1) {
          const currentMinIndex = sortedByGrowth.findIndex(rule => rule.GrowthValue === minValue);
          // 如果不是第一个元素，则取前一个作为最小值
          if (currentMinIndex > 0) {
            minValue = sortedByGrowth[currentMinIndex - 1].GrowthValue;
            minName = sortedByGrowth[currentMinIndex - 1].CardTitle;
          }
        }
        
        this.setData({
          memberLevels: {
            current: { value: currentValue, name: currentName },
            minValue: { value: minValue, name: minName },
            maxValue: { value: maxValue, name: maxName },
          },
        })
        
        // 计算进度百分比
        this.calculateProgressPercentage();
      } catch (error) {
        console.error('error', error)
        this.setData({ showProgressContainer: false });
      }
    },

    // 新增计算进度百分比的方法
    calculateProgressPercentage() {
      const { memberLevels } = this.data;
      let progressPercentage = 0;
      if (memberLevels.maxValue.value > memberLevels.minValue.value) {
        const currentProgress = memberLevels.current.value - memberLevels.minValue.value;
        const totalProgress = memberLevels.maxValue.value - memberLevels.minValue.value;
        progressPercentage = Math.min(100, Math.max(0, (currentProgress / totalProgress) * 100));
      } else if (memberLevels.current.value >= memberLevels.maxValue.value) {
        progressPercentage = 100;
      }
      this.setData({
        progressPercentage: Math.round(progressPercentage)
      });
    },

    // 获取会员卡等级
    async getMemberLevel() {
      const params = {
        MallID: getApp().globalData.mallId,
        UserID: this.data.uid,
      }
      const res = await getGrowthValueCondition(params);
      if (res && res.d) {
        this.setData({
          memberLevelData: res.d
        })
        this.updateMemberLevels(); // 更新会员等级数据
      }
    },

     //获取消息中心2.0未读消息
    getUnreadMsg() {
      let that = this;
      common.invokeAPI(
        `${api.ApiRoutUrl_Msg2}notifyMessage/getUnReadMessageCount`, {
        mallId: getApp().globalData.mallId,
      },
        {
          successCallback: function (res) {
            if (res.d != null) {
              that.setData({
                unreadingCount: res.d.count,
              })
            }
          },
          fail: function () {
            that.setData({
              unreadingCount: 0,
            })
          }
        },
      )
    },

    // 打开余额弹窗
    openBalancePopup() {
      if (!common.isLogin()) return;
      this.getUserAuthcode();
      this.setData({
        'codeJson.codeHide': false
      });
      // 启动60秒自动刷新
      this.autoRefreshTimer = setInterval(() => {
        this.getUserAuthcode();
      }, 60000);
    },
    // 关闭余额弹窗
    codeClose() {
      this.setData({
        'codeJson.codeHide': true
      })
      // 清除定时器
      if (this.autoRefreshTimer) {
        clearInterval(this.autoRefreshTimer);
        this.autoRefreshTimer = null;
      }
    },

    // 跳转会员成长等级
    toMemberLevel() {
      //如果没有会员卡的话，就跳转到开卡页面
      if (this.data.unopenedCard) {
        this.gotoOBC();
      } else {
        const gotoUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/memberLevel/index`;
        common.goRoutePage(gotoUrl);
      }
    },
    toMemberCard() {
      const { cardData } = this.data
      if (cardData?.CardTitle) {
        this.selectComponent('#memberQrcode').openQrcode()
      }
    },
    // 跳转积分列表
    toPointList() {
      const gotoUrl = getApp().globalData.domain + `v/user/point/list/index?mid=${getApp().globalData.mallId}`
      common.goRoutePage(gotoUrl);
    },
    // 跳转优惠券
    toCouponRecords() {
      const gotoUrl = getApp().globalData.domain + `v/coupon/mycoupon/index?mid=${getApp().globalData.mallId}`
      common.goRoutePage(gotoUrl);
    },
    // 跳转头像
    toUserInfo() {
      const gotoUrl = getApp().globalData.domain + `a/user/${getApp().globalData.mallId}/Info`
      common.goRoutePage(gotoUrl);
    },

     //关闭礼包
    giftDel: function() {
      this.setData({
        giftHide: true,
      })
    },

    //关闭完善个人资料礼包
    giftMemerberDel: function() {
      this.setData({
        giftMemerberHide: true,
      })
    },
  },

  detached() {
    if (this.data.autoRefreshTimer) {
      clearInterval(this.data.autoRefreshTimer);
    }
  }
})