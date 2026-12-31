<template>
  <view>
    <mc-head backdelta="1" homeurl="123" :title="templateDetail.templateName" backgroundValue="transparent"></mc-head>
    <view class="storedlist gl_hd" :style="wrapStyle" v-show="showpage">
      <view class="storedinner">
        <view class="itembox">
          <image class="bgimg" :src="templateDetail.bgImgUrl"></image>
          <image class="btnimg" src="https://i1.mallcoo.cn/sp_mall/73j0m643-aa35-470c-84e3-d69d37e4447b.png"></image>
          <view class="invalid"></view>
          <view class="infor-box">
            <view class="inf_tit">{{ templateDetail.name }}</view>
            <view class="inf_rig" @click="HandleNormBtn('info')">详情说明<view class="uiconfont uicon-arrow-right-copy"></view> </view>
          </view>
          <view class="info_btm">
            <!-- <template v-if="templateDetail.tempStatus != 2">
              <view class="">已于{{ templateDetail.moneyActivateEndTime }}失效</view>
            </template>
            <template v-else> -->
            <view class="btm_money">
              <view class="price">{{ fundDetail.overAmount }}</view>
              <view class="num">元</view>
            </view>
            <view class="btn btn_curb" @click="HandleNormBtn('scan')"> <view class="uiconfont uicon-scancode"></view> 去使用</view>
            <!-- </template> -->
          </view>
        </view>
        <view class="money_box" v-if="templateDetail.showZhuanru">
          <view class="mbox_tit">
            <view class="mbox_tit_lf">选择转入金额</view>
            <view class="mbox_tit_rig" @click="gotoPage" data-url="v/alipayfund/orderList">转入明细<view class="uiconfont uicon-arrow-right-copy"></view></view>
          </view>
          <view class="pricelist">
            <view v-for="(item, index) in priceList" :key="index" :class="'priceitem ' + (item.cur ? 'priceitem_cur' : '') + ' ' + (index == priceList.length - 1 ? 'priceimte_last' : '')" @click="handlePriceSelected" :data-index="index">
              {{ templateDetail.customPayMoney ? (index != priceList.length - 1 ? item.Name + '元' : '') : item.Name + '元' }}
              <input
                class="inputc"
                type="number"
                :data-index="index"
                v-if="index == priceList.length - 1 && templateDetail.customPayMoney"
                :disabled="index != priceList.length - 1"
                :adjust-position="true"
                maxlength="7"
                :max="templateDetail.customMaxMoney"
                :min="templateDetail.customMinMoney"
                @focus="handleFocus"
                @blur="handleBlur"
                @input="handleInput($event, index)"
                :value="item.Name"
              />
              <view class="pri-mark pri-mark_cur" v-if="templateDetail.isActive && item.itemcount > 0 && baseInfo.tagName != ''"> {{ baseInfo.tagName }} </view>
            </view>
          </view>
          <view :class="['mbox_btns', { nogift: !(templateDetail.showGiftDesc || templateDetail.showTime) }]">
            <view class="pricebtm" v-if="templateDetail.showGiftDesc" :style="!templateDetail.showTime ? 'border-bottom:0' : ''">
              <view class="price-promotion">
                <image class="priceproinfoimg" src="https://i1.mallcoo.cn/sp_mall/77j2scc9-3e72-4480-ac4c-541afb90caf8.png"></image>
                <view class="price_desc">
                  <view class="">{{ templateDetail.giftDesc }}</view>
                  <view v-if="templateDetail.limitDesc != ''" style="margin-top: 8rpx">{{ templateDetail.limitDesc }}</view>
                </view>
              </view>
              <view class="pricebtm_info" @click="HandleNormBtn('giftshow')">奖励详情 </view>
            </view>
            <view v-if="templateDetail.showGiftDesc" class="priceline"></view>
            <view class="pricebtn_time" v-if="templateDetail.showTime">{{ templateDetail.timedesc }}</view>
            <view class="mbox_btmbtn" @click="HandlePayConfirm">立即转入</view>
          </view>
        </view>
        <view class="list">
          <view class="tp_item" @click="gotoPage" data-url="v/alipayfund/consumeRecord">
            <view class="tp_item_lf">消费记录 </view>
            <view class="tp_item_rig"> 全部 <view class="uiconfont uicon-arrow-right-copy"> </view> </view>
          </view>
          <template v-if="!!consumeList && consumeList.length">
            <view class="item" v-for="item in consumeList" :key="item.id">
              <view class="item_line">
                <view class="item_tp_lf"
                  >{{ item.shopName }}
                  <view class="b-btn">{{ item.mallName }}</view>
                </view>
                <view :class="['item_tp_rig', { green: item.operateType == 2 }]"> {{ item.operateType === 2 ? `+${item.walletFee}` : `-${item.walletFee}` }}</view>
              </view>
              <view class="item_line">
                <view class="">{{ item.walletFeeChangeDate }} </view>
                <view class="item_btm_rig">余额：{{ item.overAmount }} </view>
              </view>
            </view>
          </template>
          <template v-else>
            <!--暂无数据-->
            <view class="nodataimg item">
              <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"> </image>
              <view class="tit">空空如也哦~</view>
            </view>
          </template>
        </view>
      </view>
      <mc-modal ref="payModal">
        <view class="pay_modal1">
          <image class="pay_img" src="https://i1.mallcoo.cn/sp_mall/7el8fbc3-1b72-498f-a905-b43acdbfd8e4.png"></image>
          <view class="pay_contentview" v-if="paymodelLimitObj.coupon.length">
            <view class="pay_cont_tit">以下转入奖励已发放完毕</view>
            <view class="pay_cont_sub" v-for="(item, index) in paymodelLimitObj.coupon" :key="index">
              <view class="pay_cont_subdot"></view>
              <view>转入金额满{{ item.amount }}元送奖励</view>
            </view>
          </view>
          <view class="pay_contentview" v-if="paymodelLimitObj.limit.length">
            <view class="pay_cont_tit">以下转入奖励已达单人领取上限</view>
            <view class="pay_cont_sub" v-for="(item, index) in paymodelLimitObj.limit" :key="index">
              <view class="pay_cont_subdot"></view>
              <view>转入金额满{{ item.amount }}元送奖励</view>
            </view>
          </view>
        </view>
      </mc-modal>
      <temp-dialog ref="tempdia" :isShow="isShowInfor" :content="templateDetail" @HandleCanle="HandlePayCancle"></temp-dialog>
    </view>
  </view>
</template>
<script>
  import dayjs from 'dayjs'
  const isBetween = require('dayjs/plugin/isBetween')
  dayjs.extend(isBetween)
  import tempDialog from './components/templateDialog.vue'
  export default {
    components: { tempDialog },
    data() {
      return {
        showMoney: false,
        showInfoAnmotion: false,
        //展示转入弹框
        isShowInfor: false,
        //是否展示 详细说明
        priceList: [
          { Name: '50', cur: true, promotion: 0 },
          { Name: '100', cur: false, promotion: 0 },
          { Name: '500', cur: false, promotion: 0 },
          { Name: '1000', cur: false, promotion: 0 },
          { Name: '2000', cur: false, promotion: 0 },
        ],
        currentPriceIndex: -1,
        payDialogContent: {},
        id: 0, //开通的专用金id
        fundDetail: {},
        templateDetail: {},
        consumeList: [],
        fundname: '',
        inputFocus: false,
        paymodelLimitObj: { coupon: [], limit: [] },
        tpId: '',
        baseInfo: {},
        showpage: false,
      }
    },
    onLoad: function (options) {
      this.id = options?.id || 0
      this.tpId = options?.tpId || 0
      this.getData()
    },
    methods: {
      async getData() {
        const res = await this.$axios({
          url: `api/alipaypvc/userFund/getOne`,
          data: {
            id: this.id,
            mallId: this.$store.getters.mid,
          },
        })
        if (res.d?.bizCode === 1) {
          this.fundDetail = res.d.data
          this.$common.setNavigationBarTitle({
            title: `${res.d.data.templateName}`,
          })
          this.tpId = res.d.data.templateId
          await this.getbaseinfo()
          this.getTemplateDetail()
          this.getCunsumeList()
        }
      },
      //获取基础配置
      async getbaseinfo() {
        const res = await this.$axios({
          url: `api/alipaypvc/mallConfig/getByMallId`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.d?.bizCode === 1 && res.d?.data) {
          const result = res.d.data
          result.tagName = this.$common.isNullOrEmpty(result.tagName) ? '' : result.tagName
          this.baseInfo = result
        }
      },
      async getCunsumeList() {
        const res = await this.$axios({
          url: `api/alipaypvc/fundConsumeRecord/getList`,
          data: {
            mallId: this.$store.getters.mid,
            orderId: '',
            pageIndex: 1,
            pageSize: 6,
            templateId: this.tpId,
          },
        })
        if (res.d?.bizCode === 1) {
          this.consumeList = res.d.data
        }
      },
      async getTemplateDetail() {
        uni.showLoading({ mask: true })
        const res = await this.$axios({
          url: `api/alipaypvc/fundTemplate/getOne`,
          data: {
            id: this.fundDetail.templateId,
            mallId: this.$store.getters.mid,
          },
        })
        uni.hideLoading()
        if (res.d?.bizCode === 1 && res?.d?.data) {
          const result = res.d?.data
          let count = 0
          result.payLadder = result.payLadder.filter((item) => {
            return !this.$common.isNullOrEmpty(item.amount)
          })
          result.payLadder = result.payLadder.map((item) => {
            return { Name: item.amount, cur: false, promotion: 0, ...item }
          })
          result.payLadder?.forEach((items) => {
            let gamecount = 0
            let quancount = 0
            const quanList = []
            items.sendCoupons = items.needSendCoupon ? items.sendCoupons : []
            items.sendLottery = items.needSendLottery ? items.sendLottery : []
            items.sendPoints = items.neeSendPoints ? items.sendPoints : 0
            items.sendCoupons?.forEach((item) => {
              quancount += item.sendCount
              quanList.push({ ID: item.picmId, showCustomText: true,quanText:`x${item.sendCount}` })
            })
            items.sendLottery?.forEach((item) => {
              gamecount += item.sendCount
            })
            items.gamecount = gamecount
            items.quancount = quancount
            items.quanList = quanList
            items.itemcount = items.neeSendPoints + items.needSendCoupon + items.needSendLottery
            items.itemcount = items.itemcount > 0 && result.payBonus ? 1 : 0
            count = count + items.itemcount
            let limitDesc = '不限制'
            if (!this.$common.isNullOrEmpty(items.limitPerUser) && items.limitPerUser > 0) {
              if (!this.$common.isNullOrEmpty(items.receiveCount) && items.receiveCount > 0) {
                limitDesc = items.receiveCount == items.limitPerUser ? '已领完' : `可享${items.receiveCount}/${items.limitPerUser}次`
              } else {
                limitDesc = `可享${items.limitPerUser}次`
              }
            }

            items.limitDesc = limitDesc
          })
          result.count = count
          let fitshops = ''
          switch (result.verifiType) {
            case 1:
              fitshops = '全场通用（单商场）'
              break
            case 3:
              fitshops = '全场通用（集团）'
              break
            case 2:
            case 4:
              fitshops = result.joinShops?.map((item) => item.name).join(';')
              break
          }
          result.fitshops = fitshops
          this.priceList = result.payLadder?.length ? result.payLadder : this.priceList
          if (result.customPayMoney) {
            this.priceList = this.priceList.concat({ Name: '其他金额', cur: false, promotion: 0 })
          }
          result.detailDesc = result.detailDesc.replace(/<p>(.*?)<\/p>/g, '<div>$1</div>')
          //适配支付宝
          result.payBonusMinMoney = result.payLadder?.find((item) => item.itemcount > 0)?.amount
          // this.$common.isNullOrEmpty(result.payBonusMinMoney) ? 0 : result.payBonusMinMoney
          result.diatit = this.fundDetail.templateName
          result.timedesc = this.$common.isNullOrEmpty(result.startTime) ? '' : `活动参与有效期：${result.startTime}-${result.endTime}`
          result.giftDesc = ''
          let isActive = true
          if (!this.$common.isNullOrEmpty(result.startTime)) {
            const start = dayjs(result.startTime)
            const end = dayjs(result.endTime)
            isActive = dayjs().isBetween(start, end, null, '[]')
          }
          result.isActive = isActive
          result.showTime = result.timedesc != '' && isActive && result.payBonus
          result.showGiftDesc = result.giftDesc !== '' && result.isActive
          result.showZhuanru = result.serviceType === 1 && ((this.baseInfo.hasGroup && result.groupTemplate) || (!this.baseInfo.hasGroup && !result.groupTemplate))
          this.templateDetail = result
        }
        this.showpage = true
      },
      handleShowMoney() {
        this.showMoney = !this.showMoney
      },
      //item 底部btn 处理
      HandleNormBtn(e) {
        if (e === 'pay') {
          //转入
          this.payDialogContent = {
            tit: '',
            subtit: '',
            cancleBtn: '',
            //为空时候不显示
            confirmBtn: '立即转入',
            isShowBottomBtn: true,
            // isShowBottomBtn: this.templateDetail.hasPromotion && this.templateDetail.pricePromotionInfo != '' ? false : true, //显示底部按钮
            //显示底部按钮
            isShowClose: true, //是否展示X 关闭
          }
          setTimeout(() => {
            this.showInfoAnmotion = true
          }, 500)
        } else if (e === 'info') {
          // 详细说明 == 1
          this.isShowInfor = true
          // this.isShowPayDialog = false
        } else if (e === 'giftshow') {
          this.$refs.tempdia.showGiftdata(this.templateDetail.giftAll)
        } else if (e === 'scan') {
          //扫码功能
          this.$common.scanCode({
            scanType: ['barCode', 'qrCode'],
            success: (result) => {
              this.$common.checkIntegral(result, this.$common)
            },
          })
        }
      },
      handleFocus(e) {
        this.inputFocus = true
      },
      handleBlur(e) {
        this.inputFocus = false
        if (this.$common.isNullOrEmpty(this.priceList[this.priceList.length - 1].Name)) {
          this.priceList[this.priceList.length - 1].Name = '其他金额'
        } else {
          this.handleshowGift(parseInt(e.detail.value))
        }
      },
      //转入金额输入
      handleInput(e, index) {
        console.log(e)
        this.currentPriceIndex = index
        if (index == this.priceList.length - 1 && !this.$common.isNullOrEmpty(this.priceList[index].Name) && '其他金额'.indexOf(this.priceList[index].Name) > -1 && this.templateDetail.customPayMoney) {
          this.pricelist[index].Name = ''
        }
        //  if (!this.inputFocus) {
        if (this.$common.isNullOrEmpty(e.detail.value) && !this.inputFocus) {
          this.priceList[this.priceList.length - 1].Name = '其他金额'
          this.priceList[this.priceList.length - 1].promotion = 0
        } else {
          const promotionInfo = 0
          const value = e.detail.value
          this.priceList[index].Name = value
          this.priceList[index].promotion = promotionInfo
        }
        //  }
      },

      //价格选择
      handlePriceSelected(e) {
        const curindex = e.currentTarget.dataset.index
        this.priceList.forEach((item, index) => {
          if (index == curindex) {
            item.cur = true
          } else {
            item.cur = false
          }

          if (index == curindex && index == this.priceList.length - 1 && !this.$common.isNullOrEmpty(item.Name) && this.templateDetail.customPayMoney) {
            item.Name = ''
          }
        })
        this.currentPriceIndex = curindex
        if ( curindex !== this.priceList.length - 1) {
          this.handleshowGift(this.templateDetail.payLadder[curindex].amount)
        }
      },
      //根据选择价格展示权益
      handleshowGift(checkMoney) {
        //checkMoney 传入的梯度值
        console.log(this.templateDetail, 'gggggg')
        debugger
        if (!this.templateDetail.count > 0) {
          this.templateDetail.giftDesc = ''
          return
        }
        let payladders = this.templateDetail.payLadder
        let onlyMaxBonus = this.templateDetail.onlyMaxBonus // 是否仅支持最大的权益
        //  payladder = payladder.
        let giftDesc = ''
        let limitDesc = ''
        if (onlyMaxBonus) {
          let payladder = payladders
            .filter((item) => item.amount <= checkMoney && item.itemcount > 0)
            .reduce((closest, item) => {
              return closest === null || checkMoney - item.amount < checkMoney - closest.amount ? item : closest
            }, null)
          if (!this.isNullOrEmpty(payladder)) {
            if (payladder.neeSendPoints && payladder.sendPoints > 0) {
              giftDesc = `单笔转入满${payladder.amount}元可获得${payladder.sendPoints}积分`
            }
            if (payladder.needSendLottery && payladder.sendLottery?.length) {
              giftDesc = `单笔转入满${payladder.amount}元可获取抽奖机会${payladder.gamecount}次`
            }
            if (payladder.needSendCoupon && payladder.sendCoupons?.length) {
              giftDesc = `单笔转入满${payladder.amount}元可获取优惠券${payladder.quancount}张`
              limitDesc = payladder.limitDesc
            }
            this.templateDetail.giftAll = payladder
          }
        } else {
          let quanArr = []
          let points = 0
          let gamesArr = []
          let quanList = []
          payladders = payladders.filter((item) => item.amount <= checkMoney)
          if (!this.$common.isNullOrEmpty(payladders)) {
            payladders?.forEach((items) => {
              if (items.neeSendPoints) {
                points += items.sendPoints
              }
              if (items.needSendLottery) {
                gamesArr = gamesArr.concat(items.sendLottery)
              }
              if (items.needSendCoupon) {
                quanArr = quanArr.concat(items.sendCoupons)
                quanList = quanList.concat({...items.quanList,quanText:`x${item.sendCount}`})
              }
            })
            const quanSum = quanArr.reduce((acc, item) => acc + item.sendCount, 0)
            const gameSum = gamesArr.reduce((acc, item) => acc + item.sendCount, 0)
            if (points > 0) {
              giftDesc = `单笔转入满${checkMoney}元可获得${points}积分`
            }
            if (gamesArr?.length) {
              giftDesc = `单笔转入满${checkMoney}元可获取抽奖机会${gameSum}次`
            }
            if (quanArr?.length) {
              giftDesc = `单笔转入满${checkMoney}元可获取优惠券${quanSum}张`
            }
            this.templateDetail.giftAll = {neeSendPoints:points>0, sendPoints: points,needSendLottery:gamesArr?.length ,sendLottery: gamesArr,needSendCoupon:quanArr?.length, sendCoupons: quanArr, quanList, }
          }
        }
        this.templateDetail.showGiftDesc = giftDesc !== '' && this.templateDetail.isActive
        this.templateDetail.giftDesc = giftDesc
        this.templateDetail.limitDesc = limitDesc
        console.log(this.templateDetail, 'ffffffffff')
      },
      //确认支付
      async HandlePayConfirm() {
        if (this.currentPriceIndex < 0) {
          uni.showToast({ title: `请选择转入金额或者自定义金额` })
          return
        }
        let amount = this.priceList[this.currentPriceIndex].Name
        if (this.$common.isNullOrEmpty(amount) || amount === '其他金额') {
          uni.showToast({ title: `请选择转入金额或者自定义金额` })
          return
        }
        amount = parseFloat(amount)
        if (amount < 0) {
          uni.showToast({ title: `请选择转入金额或者自定义金额` })
          return
        }
        //开启自定义金额后需要判断转入最大值 最小值
        let amountSource = 1
        if (this.templateDetail.customPayMoney && this.currentPriceIndex == this.priceList.length - 1) {
          amountSource = 2
          if (amount > parseFloat(this.templateDetail.customMaxMoney)) {
            uni.showToast({ title: `转入金额需小于${this.templateDetail.customMaxMoney}` })
            return
          }
          if (amount < parseFloat(this.templateDetail.customMinMoney)) {
            uni.showToast({ title: `转入金额需大于${this.templateDetail.customMinMoney}` })
            return
          }
        }
        const data = {
          mallId: this.$store.getters.mid,
          amount,
          templateId: this.fundDetail.templateId,
          amountSource,
        }
        uni.showLoading()
        // this.isShowPayDialog = false
        this.showInfoAnmotion = false
        this.isShowInfor = false
        const res1 = await this.$axios({
          url: `api/alipaypvc/order/submitPreCheck`,
          data,
        })
        if (res1.d?.bizCode === 1) {
          data.ignorePayBonusCheck = false
          this.confirmPay(data)
        } else if (res1.d?.bizCode === 1065) {
          const limit = res1.d.data.payLadderErrorSpecs
          let couponLimit = []
          let perLimit = []
          limit?.forEach((item) => {
            //单人领取上线
            if (item.perUserLimit) {
              perLimit = perLimit.concat(item)
            }
            //券领取上线
            if (item.overStockCoupons?.length) {
              couponLimit = couponLimit.concat(item)
            }
          })
          this.paymodelLimitObj = { coupon: couponLimit, limit: perLimit }
          uni.hideLoading()
          this.$showModal({
            name: 'payModal',
            title: '',
            content: '',
            cancelText: '继续转入',
            confirmText: '再想想',
            success: (res) => {
              if (!res.confirm) {
                data.ignorePayBonusCheck = true
                this.confirmPay(data)
              } else {
                uni.hideLoading()
                this.HandlePayCancle()
              }
            },
          })
        } else {
          uni.hideLoading()
          this.$common.showToast(res1?.d?.msg || '转入失败')
        }
      },
      async confirmPay(data) {
        const res = await this.$axios({
          url: `api/alipaypvc/order/submit`,
          data,
        })
        uni.hideLoading()
        if (res.d?.bizCode === 1) {
          const result = res.d.data
          my.tradePay({
            // 调用统一收单交易创建接口（alipay.trade.create），获得返回字段支付宝交易号 trade_no
            orderStr: result.orderStr,
            success: (res1) => {
              if (res1?.resultCode == 6001) {
                this.$common.goRoutePage({ url: `v/alipayfund/orderList` })
              } else {
                this.$common.goRoutePage({ url: `v/alipayfund/payresult?id=${result.id}&orderno=${result.orderNo}` })
              }
            },
            fail: (error) => {
              console.error('调用 my.tradePay 失败: ', JSON.stringify(error))
            },
          })
        } else {
          this.$common.showToast(res?.d?.msg || '转入失败')
        }
      },
      HandlePayCancle() {
        // this.isShowPayDialog = false
        this.showInfoAnmotion = false
        this.isShowInfor = false
      },
      handleCopyAccount(accountNo) {
        this.$common.setClipboardData(accountNo).then(() => {
          this.$common.showToast('复制成功')
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import './assets/common';
  .gl_hd::before {
    height: 680rpx;
  }
  .storedlist {
    margin: 0 32rpx;
    .itembox {
      position: relative;
      margin-bottom: 64rpx;
      width: 100%;
      .invalid {
        position: absolute;
        top: 0;
        border-radius: 16rpx;
        width: calc(100% - 56rpx); // 638rpx;
        height: 168rpx;
        margin: 0 28rpx;
        background-image: linear-gradient(90deg, rgba(0, 0, 0, 0.59) 0%, rgba(0, 0, 0, 0.5) 96%);
      }
      .bgimg {
        border-radius: 16rpx;
        width: calc(100% - 56rpx); // 638rpx;
        height: 168rpx;
        margin: 0 28rpx;
      }
      .btnimg {
        position: absolute;
        bottom: 0;
        left: -1;
        right: 0;
        width: 101%; // 686rpx;
        height: 120rpx;
        top: 100rpx;
        z-index: 1;
        border-radius: 16rpx;
      }
      .infor-box {
        // padding: 32rpx;
        position: absolute;
        width: calc(100% - 48rpx - 32rpx);
        left: 40rpx;
        top: 32rpx;
        display: flex;
        justify-content: space-between;
        .inf_tit {
          font-size: 30rpx;
          color: #fff;
          font-weight: 600;
        }
        .inf_rig {
          display: flex;
          color: #fff;
          .uiconfont {
            font-size: 24rpx;
            color: #fff;
          }
        }
        .num {
          font-size: 22rpx;
          color: #fff;
        }
        .price {
          font-size: 30rpx;
          color: #fff;
          font-weight: 600;
        }
      }
      .info_btm {
        position: absolute;
        right: 10rpx;
        left: 10rpx;
        bottom: -32rpx;
        padding: 16rpx;
        display: flex;
        justify-content: flex-end;
        z-index: 2;
        .btm_money {
          display: flex;
          align-items: center;
          justify-content: center;
          margin-right: auto;
          .num {
            font-size: 24rpx;
            color: #444;
            font-weight: 600;
          }
          .price {
            font-size: 40rpx;
            color: #444;
            font-weight: 600;
          }
        }
        .btn {
          color: $theme-color;
          font-size: 24rpx;
          line-height: 56rpx;
          font-weight: 600;
          display: flex;
          justify-content: center;
          align-items: center;
          color: #444;
          border-radius: 28rpx;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
          z-index: 1;
          margin-left: 16rpx;
          padding: 0 32rpx;
          &_curb {
            border: 0;
            color: #fff;
            background-image: linear-gradient(107deg, #f5a623 0%, #ff722b 100%);
          }
          &_curc {
            border: 2rpx solid rgba(245, 166, 35, 0.5);
            color: #f5a623;
          }
          &:last-child() {
            margin-right: 0;
          }
          &_disable {
            background: #f9f9f9;
          }
          &_animation {
            border: none;
          }
          .uiconfont {
            color: #fff;
            font-size: 24rpx;
            margin-right: 8rpx;
          }
        }
      }
    }
    .money_box {
      padding: 32rpx 22rpx 44rpx;
      background-repeat: no-repeat;
      background-size: cover;
      background-position: center;
      background-image: url('https://i1.mallcoo.cn/sp_mall/70v2694f-7460-4ef9-a05c-d2e5b430dcd3.png');
      border-radius: 16rpx;
      margin-bottom: 24rpx;
      .mbox_tit {
        display: flex;
        align-items: center;
        justify-content: space-between;
        &_lf {
          font-size: 36rpx;
          color: #444;
          font-weight: 600;
        }
        &_rig {
          font-size: 24rpx;
          color: #999;
          display: flex;
          .uiconfont {
            font-size: 24rpx;
            margin-left: 4rpx;
          }
        }
      }
      .pricelist {
        display: grid;
        grid-template-columns: repeat(3, 1fr);
        gap: 16rpx;
        margin-top: 24rpx;
        .priceitem {
          background-color: #fff;
          border-radius: 16rpx;
          border: 2rpx solid #f0f0f0;
          font-size: 40rpx;
          height: 128rpx;
          color: #444;
          text-align: center;
          display: flex;
          justify-content: center;
          align-items: center;
          position: relative;
          &_cur {
            background: #fefaf2;
            border: 4rpx solid #f4a700;
            color: #f4a700;
            font-weight: 700;
          }
          &:first-child {
            // margin-right: 30rpx;
          }
          &_last {
            color: #999;
            font-size: 28rpx;
          }
          .inputc {
            width: 100%;
            height: 100%;
            background: #ffff;
            border-radius: 22rpx;
            border: none;
            &::placeholder {
              color: #909399;
            }
          }
          .pri-mark {
            border-radius: 16rpx 16rpx 0 16rpx;
            background-color: #f9efed;
            font-size: 20rpx;
            color: #e12119;
            min-width: 100rpx;
            padding: 5rpx 10rpx;
            position: absolute;
            right: 0;
            top: 0rpx;
            &_cur {
              background-image: linear-gradient(116deg, #fd4529 0%, #ff2c4e 93%);
              color: #fff;
              right: -1rpx;
            }
          }
        }
      }

      .mbox_btns {
        &.nogift {
          padding-top: 0;
          border-radius: 44rpx;
        }
        margin-top: 24rpx;
        background-image: linear-gradient(90deg, #feeaf8 0%, #feeef2 51%, #fff2ee 100%);
        border-radius: 24rpx 24rpx 44rpx 44rpx;
        padding-top: 20rpx;
        // min-height: 180rpx;
        //转入底部按钮
        .pricebtm {
          display: flex;
          align-items: center;
          justify-content: space-between;
          width: 100%;
          padding: 0 20rpx;
          // height: 156rpx;
          .price-promotion {
            font-size: 24rpx;
            color: #fa2c19;
            font-size: 600;
            display: flex;
            align-items: center;
            z-index: 100;
            width: 80%;
            white-space: wrap;
            .price_desc {
              display: flex;
              flex-direction: column;
            }
            .priceproinfoimg {
              width: 32rpx;
              height: 32rpx;
              margin-right: 12rpx;
              margin-top: -6rpx;
            }
          }
          .pricebtm_info {
            display: flex;
            align-items: center;
            font-size: 22rpx;
            color: #fa2c19;
            border: 1px solid rgba(250, 44, 25, 0.3);
            border-radius: 200px;
            padding: 10rpx 12rpx;
          }
        }
        .priceline {
          margin: 24rpx 24rpx 0;
          // margin-top: 24rpx;
          background: rgba(250, 44, 25, 0.1);
          height: 1rpx;
        }
        .pricebtn_time {
          margin: 20rpx;
          font-size: 20rpx;
          color: #999;
        }

        .mbox_btmbtn {
          // position: absolute;
          // bottom: 0rpx;
          // left: 0;
          // right: 0;
          border-radius: 44rpx;
          height: 88rpx;
          width: 100%;
          display: flex;
          align-items: center;
          justify-content: center;
          background-image: linear-gradient(97deg, #f5a623 0%, #ff722b 100%);
          font-size: 32rpx;
          color: #fff;
        }
      }
    }
    .list {
      background: #ffffff;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.08);
      border-radius: 16rpx;
      padding: 0 24rpx;
      .tp_item {
        display: flex;
        padding: 32rpx 0;
        margin: 0 16rpx;
        border-bottom: 1px solid rgba(0, 0, 0, 0.1);
        .tp_item_lf {
          font-size: 30rpx;
          color: #444;
          font-weight: 600;
        }
        .tp_item_rig {
          margin-left: auto;
          font-size: 24rpx;
          color: #999;
          display: flex;
          align-items: center;
          .uiconfont {
            font-size: 24rpx;
            margin-left: 10rpx;
          }
        }
      }
      .item {
        padding: 32rpx 0;
        margin: 0 16rpx;
        .item_line {
          display: flex;
          font-size: 24rpx;
          color: #999;
          .item_tp_lf {
            font-size: 30rpx;
            color: #444;
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            .b-btn {
              margin-left: 10rpx;
              background: rgba(192, 196, 204, 0.1);
              border: 1rpx solid #c0c4cc;
              border-radius: 6rpx;
              padding: 4rpx;
              font-size: 20rpx;
              color: #909399;
              width: fit-content;
              line-height: 24rpx;
            }
          }
          .item_tp_rig {
            font-size: 36rpx;
            color: #444;
            font-weight: 700;
            margin-left: auto;
            &.green {
              color: #67c23a;
            }
          }
          .item_btm_rig {
            margin-left: auto;
          }
        }
      }
    }
  }
  .dio_infor-box {
    .mid {
      display: flex;
      max-height: 550rpx;
      flex-direction: column;
      overflow-y: scroll;
      .mid-line {
        display: flex;
        margin-bottom: 40rpx;
        &.fitheight {
          height: 300rpx;
        }
        &.descheight {
          height: 530rpx;
          overflow-y: scroll;
        }
        .lef {
          font-size: 28rpx;
          color: #909399;
          letter-spacing: 1.24rpx;
          width: 180rpx;
          white-space: nowrap;
        }
        .rig {
          width: 85%;
          font-size: 26rpx;
          color: #333333;
          margin-left: 24rpx;
          &.giftrig {
            width: 100%;
            overflow-x: hidden;
          }
          .gift_btns {
            display: flex;
            overflow-x: scroll;

            .btns_line {
              background-image: linear-gradient(90deg, #feeaf8 0%, #feeef2 51%, #fff2ee 100%);
              border-radius: 8rpx;
              display: flex;
              align-items: center;
              justify-content: center;
              padding: 12rpx 16rpx;
              font-size: 24rpx;
              color: #fa2c19;
              margin-right: 16rpx;
              margin-bottom: 16rpx;
              white-space: nowrap;
              .line_img {
                width: 28rpx;
                height: 28rpx;
                margin-right: 10rpx;
              }
            }
          }
          .gift_detail {
            font-size: 24rpx;
            color: #f5a623;
            margin-bottom: 24rpx;
            display: flex;
            .uiconfont {
              font-size: 24rpx;
              margin-left: 12rpx;
            }
          }
          .gift_info {
            font-size: 22rpx;
            color: #999;
          }
        }
      }
    }
  }
  ::v-deep .pop_panel {
    z-index: 2;
  }
  ::v-deep .mask {
    z-index: 1;
  }
  //转入弹框
  ::v-deep .mc-modal-dialog {
    width: 680rpx;
    .mc-modal-header {
      padding: 40rpx 0 20rpx;
    }
    .mc-modal-closebtn {
      top: 40rpx;
    }
  }

  .modal {
    width: 100%;
    height: 100%;
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    z-index: 9000;
    .inner {
      position: relative;
      background: #f4f4f4;
      border-radius: 16rpx;
      padding: 24rpx;
      width: calc(100% - 80rpx);
      height: 800rpx;
      overflow-y: scroll;
      .inner_tit {
        font-size: 32rpx;
        color: #444;
        font-weight: 600;
        text-align: center;
        margin-bottom: 24rpx;
      }
      .inner_sub {
        font-size: 24rpx;
        color: #999;
        margin-bottom: 12rpx;
      }
      .inner_item {
        background: #fff;
        border-radius: 16rpx;
        padding: 32rpx;
        margin-bottom: 24rpx;
        display: flex;
        align-content: center;
        .item_lf {
          width: 64rpx;
          height: 64rpx;
          border-radius: 32rpx;
          margin-right: 32rpx;
        }
        .item_rig {
          font-size: 32rpx;
          color: #444;
          display: flex;
          flex-direction: column;
          justify-content: center;
          .item_rig_tit {
            display: flex;
            align-items: center;
            .rig_tit_count {
              margin-left: 16rpx;
              font-size: 24rpx;
              color: #999;
            }
          }
          .item_rig_sub {
            font-size: 24rpx;
            color: #999;
          }
        }
      }
    }
    .uiconfont {
      font-size: 80rpx;
      color: #fff;
      margin: 60rpx auto 0 auto;
    }
  }
  .mask {
    width: 100%;
    height: 100%;
    height: 100vh;
    position: fixed;
    top: 0;
    bottom: 0;
    left: 0;
    right: 0;
    background-color: rgba(0, 0, 0, 0.4);
    display: block;
    z-index: 1;
  }
  ::v-deep .fixb_btn {
    background: none !important;
  }
  .pay_modal1 {
    display: flex;
    flex-direction: column;
    align-items: center;
    padding: 48rpx 0;
    .pay_img {
      width: 136rpx;
      height: 104rpx;
      margin-bottom: 32rpx;
    }
    .pay_contentview {
      background: rgba(0, 0, 0, 0.06);
      border-radius: 12rpx;
      padding: 32rpx 24rpx 8rpx;
      width: 90%;
      margin-bottom: 16rpx;
      .pay_cont_tit {
        font-size: 28rpx;
        color: #444;
        margin-bottom: 24rpx;
      }
      .pay_cont_sub {
        display: flex;
        align-items: center;
        font-size: 26rpx;
        color: $theme-color;
        margin-bottom: 24rpx;
        .pay_cont_subdot {
          width: 10rpx;
          height: 10rpx;
          background: $theme-color;
          border-radius: 5rpx;
          margin-right: 12rpx;
        }
      }
    }
    .pay_cont {
      font-size: 32rpx;
      color: #444;
      &:last-child {
        margin-bottom: 32rpx;
      }
    }
  }
</style>
