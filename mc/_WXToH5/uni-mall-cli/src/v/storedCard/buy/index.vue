<template>
  <view>
    <mc-head backdelta="1" homeurl="123" :title="ctitle" backgroundValue="transparent"></mc-head>
    <view class="buypg gl_hd" :style="wrapStyle" v-if="cardTempList.length > 0">
      <view class="storedinner">
        <!-- 挑选卡样 -->
        <image :src="curCard.pic_b" class="choseimg"></image>
        <view class="buyitem">
          <view class="tit">挑选卡样</view>
          <scroll-view v-if="cardStyleList.length > 0" class="buyswiper" scroll-x="true" :scroll-left="scrollLeft" scroll-with-animation="true" :current="curindex">
            <view class="procards">
              <view v-for="(item, index) in cardStyleList" :key="index" :class="'pbar ' + (curindex == index ? 'cur' : '')" @click="chosecard" :data-index="index" :data-current="curindex">
                <image :src="item.pic_s" class="img"></image>
              </view>
            </view>
          </scroll-view>
        </view>

        <!-- 挑选储值卡 -->
        <view class="buyitem">
          <view class="tit">挑选{{ czkName }}</view>
          <view class="clist" v-if="cardTempList.length > 0">
            <view v-for="(item, index) in cardTempList" :key="index" class="cbar">
              <view class="clcon" @click="showdetail" :data-id="item.id">
                <view class="img">
                  <image src="https://i1.mallcoo.cn/sp_mall/6dv5v307-bdaf-4136-8ced-e2ca9a0f0093.png"></image>
                </view>
                <view class="ctext">
                  <view class="c1">{{ item.name }}</view>
                  <view class="c2">¥{{ item.faceValue1 }}</view>
                </view>
              </view>
              <view class="addcontrol" @click.stop="showcontrol" :data-index="index" v-if="!item.isshowAdd && item.overStock != 0"></view>
              <view v-if="item.isshowAdd && item.overStock != 0">
                <mc-count v="1" :min="minLimit" :max="item.maxLimit" @callback="(item) => callbackA(item, index)" :data-index="index"></mc-count>
              </view>
              <view v-if="item.overStock == 0" class="sldout">已售罄</view>
            </view>
          </view>

          <view class="nodataimg" v-else>
            <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"></image>
            <view class="tit">暂无{{ czkName }}</view>
          </view>
        </view>
      </view>

      <!-- 购买固底条 -->
      <view :class="'czkfixed ' + (buydata.count > 0 ? '' : 'disabled')">
        <view class="tipbar" v-if="buydata.freePrice > 0">已优惠{{ buydata.freePrice }}元</view>
        <view class="buybox">
          <view class="lcon">
            <text class="newprice">
              <text class="unit">￥</text>
              <text class="num">{{ buydata.totalPrice }}</text>
            </text>
            <text class="oldprice" v-if="buydata.oldPrice > 0">￥{{ buydata.oldPrice }}</text>
          </view>
          <view class="rcon">
            <text class="num">共{{ buydata.count }}份</text>
            <button class="buybtn" data-tap="buynow" @click="tapProxy" data-msgkey="600" :disabled="buydata.count == 0">立即购买</button>
          </view>
        </view>
      </view>

      <!-- 我的钱包 -->
      <view class="walletmenu" @click="gotoPage" data-url="v/storedCard/mywallet/index">我的钱包</view>
    </view>

    <!--卡样详情-->
    <mc-dialog :isShow="isShowInfor" :content="contentobj" @HandleCanle="hideShowInfor">
      <view class="infor-box">
        <view class="top">
          <view class="inforimage"><image src="https://i1.mallcoo.cn/sp_mall/6dv5v307-bdaf-4136-8ced-e2ca9a0f0093.png"></image></view>
          <view class="con">
            <view class="tit">{{ cardDetail.name }}</view>
            <view class="sub">¥{{ cardDetail.faceValue1 }}</view>
          </view>
        </view>
        <scroll-view class="mid" scroll-y>
          <view class="mid-line" v-if="cardDetail.shopname">
            <view class="lef">适用门店</view>
            <view class="rig">{{ cardDetail.shopname }}</view>
          </view>

          <view class="mid-line" v-if="cardDetail.desc">
            <view class="lef">使用说明</view>
            <text class="rig">{{ cardDetail.desc }}</text>
          </view>
        </scroll-view>
        <view class="fixbtn">
          <view class="s_btn_lg" @click="hideShowInfor">知道了</view>
        </view>
      </view>
    </mc-dialog>

    <!--mc-poppay组件-->
    <mc-poppay @closeCB="closepal" ref="popPay"></mc-poppay>
  </view>
</template>

<script>
  import mcDialog from '../components/mc-dialog/mc-dialog'
  export default {
    data() {
      return {
        cardStyleList: [],
        cardTempList: [],
        cardid: '',
        curCard: {
          pic_b: '',
        },
        minLimit: 0,
        maxLimit: 9999,
        scrollLeft: '',
        //自动滑动距离
        isShowInfor: false,
        cardDetail: {
          name: '',
          faceValue1: '',
          shopname: '',
          desc: '',
        },
        //卡详情
        buydata: {
          totalPrice: '0.00',
          //应付总价
          oldPrice: '0.00',
          //原价
          freePrice: 0,
          //优惠
          count: 0, //购买份数
        },
        carTempList: [],
        czkName: '',
        ctitle: '',
        //页面标题读选中卡的名称
        subscribeMessageConfig: [
          {
            msgkey: 600,
            // key值根据msg.js中的来
            template: null,
          },
        ],
        curindex: '',
        contentobj: { confirmBtn: '', cancleBtn: '' },
      }
    },
    components: { mcDialog },
    props: {},

    onLoad() {
      const options = this.$Route.query
      this.cardid = options.id
      this.czkName = options.name
      this.ctitle = options.cname
      this.getList()
      this.getcardStyleList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function (e) {
      return {
        title: `${this.ctitle}`,
        path: this.shareUrl,
        imageUrl: '', //后期需要完善
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    methods: {
      //获取卡样列表
      async getcardStyleList() {
        const res = await this.$axios({
          url: `api/prevaluecard/cardStyle/getStyleList`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        let self = this
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d.data)) {
          const result = res.d.data.cardStyleList
          if (!self.$common.isNullOrEmpty(result)) {
            result.forEach((item) => {
              item.pic_s = self.$common.formatImgUrl(item.pic, 316, 190)
              item.pic_b = self.$common.formatImgUrl(item.pic, 686, 412, 3, 100, 'row')
            })
            const curCard = result.filter((item) => {
              return item.id == self.cardid
            })
            const curindex = result.findIndex((item) => {
              return item.id == self.cardid
            }) //自动滑动到选中卡样
            self.cardStyleList = result
            self.curCard = curCard[0]
            self.curindex = curindex
            self.scrollLeft = 90 * curindex
          }
        }
      },

      //选择卡样
      chosecard(e) {
        const idx = e.currentTarget.dataset.index
        const cardStyleList = this.cardStyleList
        this.scrollLeft = 90 * idx - 24
        this.curindex = e.currentTarget.dataset.index
        this.curCard = cardStyleList[idx]
        this.ctitle = this.cardStyleList[idx].name
      },

      //获取卡模板列表
      async getList() {
        const res = await this.$axios({
          url: `api/prevaluecard/cardTemplate/getList`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d.data)) {
          const result = res.d.data.cardTempList

          if (!this.$common.isNullOrEmpty(result)) {
            result.forEach((item) => {
              item.faceValue1 = this.$common.numFormat(item.faceValue)
              item.isshowAdd = false //默认不显示加减框

              item.vnum = 1
              item.maxLimit = item.overStock < 1 ? 0 : Math.min(item.overStock, item.perUserLimit)
            })
            this.cardTempList = result
          }
        }
      },

      //获取卡模板详情
      async getCardDetail(id) {
        const res = await this.$axios({
          url: `api/prevaluecard/cardTemplate/getDetail`,
          data: {
            mallId: this.$store.getters.mid,
            cardTempId: id,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d.data)) {
          let result = res.d.data.detail

          if (!this.$common.isNullOrEmpty(result)) {
            result.faceValue1 = this.$common.numFormat(result.faceValue)

            if (!this.$common.isNullOrEmpty(result.shopDTOList) && result.shopDTOList.length > 0) {
              const newarr = []
              result.shopDTOList.map((item) => {
                return newarr.push(item.name)
              })
              result.shopname = newarr.join(';')
            }

            this.cardDetail = result
          }
        }
      },

      //储值卡详情弹框
      showdetail(e) {
        const id = e.currentTarget.dataset.id
        this.isShowInfor = true
        this.getCardDetail(id)
      },

      //关闭储值卡详情弹框
      hideShowInfor() {
        this.isShowInfor = false
      },

      //显示加减号
      showcontrol(e) {
        const idx = e.currentTarget.dataset.index //单独赋值，不要修改整个列表

        this.cardTempList[idx].isshowAdd = true
      },

      //数量获取
      callbackA(item, idx) {
        const addnum = item.detail.count
        const cardTempList = this.cardTempList //显示加减框时再去计算

        if (cardTempList[idx].isshowAdd) {
          this.caculateNum(addnum, idx)
        }
      },

      //筛选出已挑选的储值卡并计算总值
      caculateNum(addnum, idx) {
        const cardTempList = this.cardTempList
        const buydata = this.buydata
        const item = cardTempList[idx]

        if (addnum === 0) {
          //如果减到0则加减框隐藏
          item.isshowAdd = false //需单独处理修改的值，否则会死循环

          this.cardTempList[idx].isshowAdd = false
        } else {
          //否则将选择的份数赋值到列表数据中计算总数
          item.vnum = addnum
          this.cardTempList[idx].vnum = addnum
        } //选择的所有储值卡数据

        const newarr = cardTempList.filter((item) => {
          return item.isshowAdd === true
        }) //处理储值卡列表用于购买时数据传入

        this.carTempList = newarr.map((item) => {
          return {
            cardTempId: item.id,
            num: item.vnum,
          }
        })
        let sum = 0
        let tPrice = 0
        let oPrice = 0
        let fPrice = 0
        newarr.forEach((item) => {
          sum += Number(item.vnum)
          oPrice += item.faceValue * item.vnum //如果有优惠

          if (item.hasPromotion) {
            tPrice += parseFloat(item.faceValue - item.promotionCalValue) * item.vnum
            fPrice += parseFloat(item.promotionCalValue) * item.vnum
          } else {
            tPrice = oPrice
          }

          return sum, tPrice, oPrice
        })
        buydata.count = sum //总储值卡份数

        buydata.totalPrice = this.$common.numFormat(tPrice.toFixed(2)) //总储值卡应付总价

        buydata.oldPrice = this.$common.numFormat(oPrice) //总储值卡原价

        buydata.freePrice = fPrice.toFixed(2) //总储值卡优惠金额
      },

      //立刻购买
      async buynow(e) {
        const res = await this.$axios({
          url: `api/prevaluecard/order/submit`,
          data: {
            mallId: this.$store.getters.mid,
            orderType: 1,
            //1|购卡 2|充值
            dataSource: 11,
            //数据来源 11| 微信小程序
            cardStyleId: this.curCard.id,
            //卡样ID
            carTempList: this.carTempList,
            //卡模板集合
            msgAuthApplyId: e?.applyId,
          },
        })

        if (res.m === 1) {
          const result = res.d.data

          if (res.d.bizCode === 1 && res.m === 1 && !this.$common.isNullOrEmpty(result)) {
            this.$refs.popPay.accquireOrderInfo(result.PayOrderID)
          } else {
            this.$common.showToast(res.d.msg)
          }
        }
      },

      //支付关闭
      closepal: function () {
        const orderUrl = `v/storedCard/order/index?orderType=3`
        this.$common.goRoutePage({ url: orderUrl })
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  @import '../assets/common';
  .storedinner {
    padding-bottom: calc(190rpx + var(--safe-bottom));
    padding-left: $padlr_normal;
    padding-right: $padlr_normal;
  }

  .buypg {
    background: $white;
  }
  .buypg {
    .choseimg {
      width: 686rpx;
      height: 412rpx;
      border-radius: 16rpx;
      margin-bottom: 10rpx;
    }
    .buyitem {
      .tit {
        color: $level2-font-color;
        font-size: 28rpx;
        padding: 20rpx 0 10rpx;
      }
      .buyswiper {
        height: 128rpx;
      }
      .procards {
        padding: 10rpx 0;
        white-space: nowrap;
        .pbar {
          margin-right: 24rpx;
          display: inline-block;
          .img {
            width: 180rpx;
            height: 108rpx;
            border-radius: 16rpx;
          }
          &.cur {
            border: 4rpx $theme-color solid;
            border-radius: 22rpx;
            position: relative;
            &:after {
              content: '';
              width: 32rpx;
              height: 32rpx;
              background: $theme-color;
              border-radius: 100%;
              position: absolute;
              right: -14rpx;
              top: -14rpx;
            }
            &:before {
              content: '\e604';
              font-family: 'uiconfont';
              position: absolute;
              right: -8rpx;
              top: -8rpx;
              color: #fff;
              z-index: 1;
              font-size: 20rpx;
            }
          }
        }
      }
      .clist {
        margin-top: -10rpx;
        .cbar {
          border-bottom: 1rpx $border-gray-color solid;
          padding: 28rpx 0;
          display: flex;
          align-items: center;
          .clcon {
            display: flex;
            flex: 1;
          }
          .img {
            width: 90rpx;
            height: 90rpx;
            border-radius: 100%;
            border: 1rpx rgba(0, 0, 0, 0.1) solid;
            display: flex;
            align-items: center;
            justify-content: center;
            margin-right: 18rpx;
            image {
              width: 48rpx;
              height: 48rpx;
            }
          }
          .ctext {
            color: $black;
            flex: 1;
            .c1 {
              font-size: 32rpx;
            }
            .c2 {
              font-size: 28rpx;
              margin-top: 12rpx;
            }
          }
          .addcontrol {
            width: 40rpx;
            height: 40rpx;
            background: url(https://i1.mallcoo.cn/sp_mall/6bvawa8a-b967-4bfc-95bc-3215e4c7dca2.png) no-repeat;
            background-size: 100% auto;
          }
        }
        .sldout {
          background: #c0c4cc;
          font-size: 20rpx;
          text-align: center;
          color: $white;
          border-radius: 8rpx;
          padding: 5rpx 8rpx;
        }
      }
    }
    //重置加减框样式
    .mc_count {
      margin-top: 2rpx;
      .minus,
      .plus {
        width: 36rpx;
        height: 36rpx;
        border-radius: 4rpx;
        background: transparent;
      }
      .minus {
        border: 1rpx #ccc solid;
      }
      .plus {
        background: $theme-color;
        &.plus_disabled {
          background: rgba($black, 0.1);
        }
      }
      .num {
        background-color: transparent;
        width: 64rpx;
        height: 30rpx;
        min-height: 34rpx;
        font-size: 28rpx;
      }
      .minus:before,
      .plus:before,
      .plus:after {
        content: '';
        width: 18rpx;
        height: 2rpx;
      }
      .minus:before {
        background-color: #909399;
      }
      .plus:before,
      .plus:after {
        background-color: $white;
      }
    }
  }

  .czkfixed {
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    z-index: 2;
    .tipbar {
      background: #fff1d3;
      padding: 13rpx $padlr_normal;
      color: $theme-color;
      font-weight: $font-weight-medium;
    }
    .buybox {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 16rpx $padlr_normal;
      padding-bottom: calc(16rpx + var(--safe-bottom));
      background: $white;
      box-shadow: 0 0 20rpx 0 rgba(0, 0, 0, 0.05);
      .lcon {
        display: flex;
        .newprice {
          color: $black;
          font-weight: $font-weight-bold;
          font-size: 40rpx;
          .unit {
            font-size: 24rpx;
            vertical-align: top;
          }
        }
        .oldprice {
          color: $level2-font-color;
          text-decoration: line-through;
          margin-left: 10rpx;
          margin-top: 10rpx;
        }
      }
      .rcon {
        display: flex;
        align-items: center;
        .num {
          color: $level2-font-color;
          margin-right: 20rpx;
        }
        .buybtn {
          display: inline-block;
          background-image: $btn-bg;
          font-size: 28rpx;
          color: #fff;
          width: 240rpx;
          height: 80rpx;
          line-height: 80rpx;
          border-radius: 40rpx;
          text-align: center;
        }
      }
    }
    &.disabled {
      .buybox {
        .lcon .newprice {
          color: rgba($black, 0.2);
        }
        .rcon .buybtn {
          background-image: linear-gradient(90deg, #ddd 0%, #ddd 100%);
        }
      }
    }
  }

  .infor-box {
    .top {
      display: flex;
      align-items: center;
      border-bottom: 2rpx solid rgba(0, 0, 0, 0.1);
      padding-bottom: 28rpx;
      .inforimage {
        width: 90rpx;
        height: 90rpx;
        border-radius: 100%;
        border: 1rpx rgba(0, 0, 0, 0.1) solid;
        display: flex;
        align-items: center;
        justify-content: center;
        margin-right: 18rpx;
        image {
          width: 48rpx;
          height: 48rpx;
        }
      }
      .tit {
        font-size: 32rpx;
        color: #000;
        line-height: 40rpx;
      }
      .sub {
        font-size: 28rpx;
        color: #000;
        line-height: 40rpx;
        margin-top: 6rpx;
      }
    }
    .mid {
      margin: 28rpx 0;
      max-height: 440rpx;
      .mid-line {
        display: flex;
        align-items: baseline;
        margin-bottom: 40rpx;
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
          letter-spacing: 1.16rpx;
          line-height: 40rpx;
          word-break: break-all;
        }
      }
    }
    .fixbtn {
      position: absolute;
      bottom: calc(20rpx + var(--safe-bottom));
      left: 32rpx;
      right: 32rpx;
      z-index: 10;
      .s_btn_lg {
        line-height: 80rpx;
        font-size: 32rpx;
      }
    }
  }
</style>
