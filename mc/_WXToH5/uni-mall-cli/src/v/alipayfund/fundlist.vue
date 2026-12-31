<template>
  <view>
    <mc-head backdelta="1" homeurl="123" :title="`${basicConfig.name}列表`" backgroundValue="transparent"></mc-head>
    <view :class="['storedlist', 'gl_hd', { fixedcss: isShowInfor }]" :style="wrapStyle">
      <view class="storedinner">
        <!-- 卡类型选择 -->
        <view class="tab" v-if="categoryList.length" id="top">
          <view class="prokind">
            <scroll-view style="height: 100rpx" class="swiper-box" scroll-x="true" :current="indexNum" :scroll-into-view="scrollIntoId" scroll-with-animation="true">
              <view v-for="(item, index) in categoryList" :key="index" :class="'sitem ' + (indexNum == index ? 'cur' : '')" :data-index="index" :id="'scrollid' + index" @click.stop="checkviolation">
                {{ item.name }}
              </view>
            </scroll-view>
          </view>
        </view>
        <!-- 卡列表 -->
        <scroll-view scroll-y class="list" v-if="showView" :style="'height:' + windowHeight + 'px;'">
          <template v-if="!noData">
            <view class="itembox" v-if="list.length">
              <view class="itembox_tit">已开通</view>
              <view v-for="(itemlist, itemlistidx) in list" :key="itemlistidx" @click="handlerBdetail(itemlist)" class="item" v:for-index="itemlistidx">
                <image class="bgimg" :src="itemlist.bgImgUrl"></image>
                <image class="btnimg" src="https://i1.mallcoo.cn/sp_mall/73j0m643-aa35-470c-84e3-d69d37e4447b.png"></image>
                <view class="invalid"></view>
                <view class="infor-box">
                  <view class="inf_tit">{{ itemlist.name }}</view>
                  <view class="inf_rig"> </view>
                </view>
                <view class="btm">
                  <view class="btm_money">
                    <view class="price">{{ itemlist.overAmount }}</view>
                    <view class="num">元</view>
                  </view>
                  <view v-if="itemlist.hasOpened" class="btn btn_curb" @click.stop="HandleNormBtn('info', itemlist.id)">详情说明</view>
                  <view v-if="itemlist.serviceType === 1" class="btn btn_curc" @click="gotoPage" :data-url="`v/alipayfund/fundDetails?id=${itemlist.fundId}`">转入</view>
                </view>
              </view>
            </view>
            <view class="itembox" v-if="noOpendList.length">
              <view class="itembox_tit">待开通</view>
              <view v-for="(itemlist1, itemlistidx1) in noOpendList" :key="itemlistidx1" class="item" v:for-index="itemlistidx1">
                <image class="bgimg" :src="itemlist1.bgImgUrl"></image>
                <image class="btnimg" src="https://i1.mallcoo.cn/sp_mall/73j0m643-aa35-470c-84e3-d69d37e4447b.png"></image>
                <view class="invalid"></view>
                <view class="infor-box">
                  <view class="inf_tit">{{ itemlist1.name }}</view>
                  <view class="inf_rig"> </view>
                </view>
                <view class="btm">
                  <view class="btn btn_curb" @click="HandleNormBtn('info', itemlist1.id)">详情说明</view>
                  <view class="btn btn_curc" @click="HandleNormBtn('pay', itemlist1.id)">去开通</view>
                </view>
              </view>
            </view>
            <view class="itembox" v-if="invalidList.length">
              <view class="itembox_tit">已失效</view>
              <view v-for="(itemlist1, itemlistidx1) in invalidList" :key="itemlistidx1" class="item" v:for-index="itemlistidx1">
                <image class="bgimg" :src="itemlist1.bgImgUrl"></image>
                <image class="btnimg" src="https://i1.mallcoo.cn/sp_mall/73j0m643-aa35-470c-84e3-d69d37e4447b.png"></image>
                <view class="invalid"></view>
                <view class="infor-box">
                  <view class="inf_tit">{{ itemlist1.name }}</view>
                  <view class="inf_rig"> </view>
                </view>
                <view class="btm">
                  <view class="btn btn_curb" @click="HandleNormBtn('info', itemlist1.id)">详情说明</view>
                  <!-- <view class="btn btn_curc" @click="HandleNormBtn('pay', itemlist1.id)">去开通</view> -->
                </view>
              </view>
            </view>
          </template>
          <!--暂无数据-->
          <view class="nodataimg item" v-if="noData">
            <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"> </image>
            <view class="tit">空空如也哦~</view>
          </view>
        </scroll-view>
      </view>
    </view>

    <!-- 授权弹窗 -->
    <mc-modal ref="authDialog">
      <view class="authcontent">
        <view class="closeico" @click="closepop"></view>
        <view class="t1"
          >感谢您选择{{ basicConfig.name }}服务，我们非常注重您的个人信息安全和隐私保护。依据最新法律要求，使用我们产品前，请仔细阅读并同意<text
            class="fc_default"
            @click="gotoPage"
            data-url="v/general/customeagreement?agreementType=alipayfund"
            >《服务协议和隐私政策》</text
          >，以便我们向您提供更优质的服务！ 为保障产品正常使用，需点击下方接受并授权按钮，我们承诺将尽全力保护您的个人信息及合法权益，再次感谢您的信任！</view
        >
        <view class="t2">*根据法律规定，您若不同意将无法使用储值卡相关功能</view>
      </view>
    </mc-modal>
    <temp-dialog :isShow="isShowInfor" :content="templateDetail" @HandleCanle="HandlePayCancle"></temp-dialog>
  </view>
</template>

<script>
  import tempDialog from './components/templateDialog.vue'
  import { mapGetters } from 'vuex'
  import { SceneWallet } from 'ep-open-tool-mini'
  export default {
    components: { tempDialog },
    data() {
      return {
        list: [],
        noOpendList: [],
        invalidList: [],
        noData: false,
        pageIndex: 1,
        pageSize: 10,
        showView: false,
        authdata: '',
        //基础信息
        agreeUrl: 'v/general/customeagreement?agreementType=alipayfund',
        templateDetail: {},
        isShowInfor: false,
        categoryList: [],
        indexNum: 0,
        scrollIntoId: '',
        basicConfig: {},
        pgtype: '',
      }
    },
    props: {},
    computed: {
      ...mapGetters(['platform', 'domain', 'mid']),
    },
    onLoad: function (options) {
      this.pgtype = options?.pgtype || ''
      this.getscrollHeight()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getList()
      this.getCategoryList()
      this.getbaseinfo()
    },

    methods: {
      checkauth() {
        const baseInfo = this.basicConfig
        const authdata = this.authdata
        if (baseInfo.comLicen && !authdata?.grant) {
          //出授权弹框
          this.$showModal({
            name: 'authDialog',
            title: '服务协议和隐私政策',
            confirmText: '接受并授权',
            cancelText: '不同意',
            success: (res) => {
              if (res.confirm) {
                this.confirmAuth()
              } else {
                this.cancelAuth()
              }
            },
          })
        }
      },
      async getCategoryList() {
        const res = await this.$axios({
          url: `api/alipaypvc/category/getList`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.d?.bizCode === 1 && res.d.data?.length) {
          const result = res.d.data
          result.splice(0, 0, { id: 0, name: '全部' })
          this.categoryList = result
        }
      },
      async getbaseinfo() {
        const res = await this.$axios({
          url: `api/alipaypvc/mallConfig/getByMallId`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.d?.bizCode === 1 && res.d.data) {
          const result = res.d.data
          this.$common.setCookie(`${this.$store.getters.mid}_fundname`, result.name)
          this.basicConfig = result
          this.$common.setNavigationBarTitle({
            title: `${result.name}列表`,
          })
          this.getAuthState()
        }
      },
      async getAuthState() {
        const res = await this.$axios({
          url: `api/alipaypvc/grantRecord/getByUser`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          this.authdata = res.d.data
          this.checkauth()
        }
      },
      async HandleNormBtn(type, id) {
        //info
        if (type === 'info') {
          //模板详情弹框
          const res = await this.$axios({
            url: `api/alipaypvc/fundTemplate/getOne`,
            data: {
              id,
              mallId: this.$store.getters.mid,
            },
          })
          if (res.d?.bizCode === 1 && res.d?.data) {
            const result = res.d.data
            result.payLadder = result.payLadder.filter((item) => {
              return !this.$common.isNullOrEmpty(item.amount)
            })
            result.payLadder = result.payLadder.map((item) => {
              return { Name: item.amount, cur: false, promotion: 0, ...item }
            })
            let count = 0
            result.payLadder?.forEach((items) => {
              let gamecount = 0
              let quancount = 0
              const quanList = []
              items.sendCoupons?.forEach((item) => {
                quancount += item.sendCount
                quanList.push({ ID: item.picmId, showCustomText: true })
              })
              items.sendLottery?.forEach((item) => {
                gamecount += item.sendCount
              })
              items.gamecount = gamecount
              items.quancount = quancount
              items.itemcount = items.neeSendPoints + items.needSendCoupon + items.needSendLottery
              items.itemcount = items.itemcount > 0 ? 1 : 0
              count = count + items.itemcount
              items.quanList = quanList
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
            result.detailDesc = result.detailDesc.replace(/<p>(.*?)<\/p>/g, '<div>$1</div>')
            //适配支付宝
            result.payBonusMinMoney = result.payLadder?.find((item) => item.itemcount > 0)?.amount
            result.diatit = result.name
            this.templateDetail = result
            this.isShowInfor = true
          }
        } else {
          const returnUrl = `alipays://platformapi/startapp?appId=${this.$store.getters.appId}&page=v/alipayfund/fundlist?query=`
          const res = await this.$axios({
            url: `api/alipaypvc/userFund/createUserFund`,
            data: {
              identityType: 'ALIPAY_USER_ID',
              identity: this.$store.getters.miniOpenId,
              mallId: this.$store.getters.mid,
              realName: '',
              templateId: id,
              returnUrl,
            },
          })
          if (res.d?.bizCode === 1) {
            //跳转签约
            // this.$common.goRoutePage({ url: res.d.data.bindUrl, isH5: true })
            SceneWallet.goToSign({
              bizScene: res.d.data.bizScene,
              bindToken: res.d.data.bindToken,
              skipResult: false,
              returnUrl, // 回跳链接目前支持schema 和https 的形式
            })
          } else if (res.d?.bizCode === 1051) {
            this.getList()
          } else {
            this.$common.showToast(res.d?.msg || '调用失败，请重试！')
          }
        }
      },
      getscrollHeight() {
        setTimeout(async () => {
          const res1 = await this.$common.queryElementInfoSync('#top')
          const res2 = await this.$common.queryElementInfoSync('#bottom')
          this.windowHeight = this.windowHeight - res1?.height + 50
        }, 1000)
      },
      async getList() {
        uni.showLoading({ mask: true })
        const categoryId = this.categoryList?.length ? this.categoryList[this.indexNum]?.id : 0
        const res = await this.$axios({
          url: `api/alipaypvc//fundTemplate/getListV2`,
          data: {
            mallId: this.$store.getters.mid,
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            categoryId,
          },
        })

        uni.hideLoading()

        if (res.m === 1) {
          if (res?.d?.data?.length > 0) {
            const result = res.d.data
            result.forEach((item) => {
              item.bgImgUrl = this.$common.isNullOrEmpty(item.bgImgUrl) ? 'https://i1.mallcoo.cn/sp_mall/77k60f18-39c1-4e3b-ad25-52b972bec9df.png' : this.$common.formatImgUrl(item.bgImgUrl, 319 * 2, 84 * 2, 0, 100, 'png')
              item.overAmountDesc = this.$common.numSeparateFormat(item.overAmount)
            })
            const opendList = result.filter((item) => {
              return item.hasOpened && !item.disabled
            })
            const noOpendList = result.filter((item) => {
              return !item.hasOpened
            })
            const invalidList = result.filter(item=>{
              return item.disabled
            })
            this.list = opendList // {opendList:opendList || [],noOpendList:noOpendList || []}
            this.noOpendList = noOpendList
            this.invalidList = invalidList
            this.showView = true
            this.noData = false
            if (opendList.length === 1 && this.pgtype === 'mywallet') {
              //从查看明细过来且只有一个的时候跳转到详情页
              this.$common.goRoutePage({ url: `v/alipayfund/fundDetails?id=${opendList[0].fundId}`, routeType: 'replace' })
            }
            // this.pageIndex += 1
          } else {
            this.list = []
            this.noOpendList = []
            this.invalidList = []
            this.noData = true
            this.showView = true
          }

          this.showView = true
          this.$forceUpdate()
        } else {
          this.noData = true
          this.list = []
          this.noOpendList = []
          this.invalidList = []
          this.$common.showToast(res?.d?.msg)
          this.showView = true
        }
      },

      //选项卡
      checkviolation: function (e) {
        const index = e != undefined ? e.currentTarget.dataset.index : this.indexNum
        this.indexNum = index
        setTimeout(() => {
          if (index >= 1) {
            this.scrollIntoId = 'scrollid' + (index - 1)
          } else {
            this.scrollIntoId = 'scrollid0'
          }
        }, 500)
        this.refreshList()
      },
      refreshList() {
        uni.stopPullDownRefresh()
        this.pageIndex = 1
        this.list = { opendList: [], noOpendList: [] }
        this.showView = false
        this.getList()
      },
      HandlePayCancle() {
        this.isShowInfor = false
      },

      //关闭授权弹框
      closepop() {
        this.$hideModal({ name: 'authDialog' }) //强制返回
        this.cancelAuth()
      },
      //不同意授权
      cancelAuth() {
        if (getCurrentPages().length === 1) {
          //说明当前是第一页
          this.$common.goHomePage()
        } else {
          //返回上一页
          uni.navigateBack({
            delta: 1,
          })
        }
      },
      //同意授权
      async confirmAuth() {
        const res = await this.$axios({
          url: `api/alipaypvc/GrantRecord/Confirm`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (!(res.m === 1 && res.d.bizCode === 1)) {
          this.cancelAuth()
        }
      },
      handlerBdetail(item) {
        if (item.serviceType === 2) {
          this.$common.goRoutePage({ url: `v/alipayfund/fundDetails?id=${item.fundId}` })
        }
      },
    },
    onReachBottom() {
      // this.getList()
    },

    onPullDownRefresh() {
      // uni.stopPullDownRefresh()
      // this.list = []
      // this.pageIndex = 1
      // this.refreshList()
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage(e) {},
  }
</script>
<style lang="scss" scoped>
  @import './assets/common';
  .gl_hd::before {
    height: 200rpx;
  }
  .storedlist {
    .tab {
      position: relative;
      height: 100rpx;
      .prokind {
        z-index: 11;
        position: absolute;
        left: 32rpx;
        right: 0;
        .swiper-box {
          height: 100rpx;
          width: calc(100% - 64rpx);
          white-space: nowrap;

          .sitem {
            font-size: $h4-font-size;
            line-height: 100rpx;
            text-align: center;
            position: relative;
            color: #fff;
            display: inline-block;
            padding: 0 40rpx;
            white-space: nowrap;

            &.cur {
              color: #fff;
              font-weight: 500;
            }
            &.cur::after {
              content: '';
              display: block;
              position: absolute;
              bottom: 0;
              left: 50%;
              transform: translate(-50%, 0);
              border-radius: 3px;
              width: 40rpx;
              height: 3px;
              background-color: #fff;
            }
          }
        }
      }

      .prokind::-webkit-scrollbar {
        width: 10rpx;
        height: 4rpx;
      }

      //滚动条样式
      .prokind::-webkit-scrollbar-thumb {
        background: rgba(221, 221, 221, 0.8);
      }
    }
    .list {
      border-radius: 16rpx;
      margin-bottom: 30rpx;
      padding-bottom: calc(112rpx + var(--safe-bottom));
      margin-top: 32rpx;
      .itembox {
        background: #fff;
        border: 1px solid rgba(0, 0, 0, 0.04);
        border-radius: 16prx;
        margin: 0 12rpx;
        padding: 40rpx 16rpx 12rpx;
        border-radius: 16rpx;
        margin-bottom: 32rpx;
        .itembox_tit {
          font-size: 36rpx;
          color: #000;
          font-weight: 600;
          margin-bottom: 24rpx;
        }
      }
      .item {
        position: relative;
        margin-bottom: 78rpx;
        .invalid {
          position: absolute;
          top: 0;
          border-radius: 16rpx;
          width: calc(100% - 56rpx); //638
          height: 168rpx;
          margin: 0 28rpx;
          background-image: linear-gradient(90deg, rgba(0, 0, 0, 0.59) 0%, rgba(0, 0, 0, 0.5) 96%);
        }
        .bgimg {
          border-radius: 16rpx;
          width: calc(100% - 56rpx); ////638
          height: 168rpx;
          margin: 0 28rpx;
        }
        .btnimg {
          position: absolute;
          bottom: 0;
          left: 0;
          right: 0;
          width: 686rpx;
          height: 120rpx;
          top: 100rpx;
          z-index: 1;
          border-radius: 16rpx;
          box-shadow: 0 4rpx 10rpx 0 rgba(0, 0, 0, 0.2);
        }
        .infor-box {
          // padding: 32rpx;
          position: absolute;
          width: calc(100% - 160rpx);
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
        .btm {
          position: absolute;
          right: 0; // 20rpx;
          left: 0; // 32rpx;
          bottom: -24rpx;
          padding: 32rpx 32rpx 0;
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
            padding: 0 24rpx;
            &_curb {
              font-size: 24rpx;
              color: #444;
              background: #f9f9f9;
              border: 1px solid rgba(5, 5, 5, 0.1);
            }
            &_curc {
              border: 2rpx solid rgba(245, 166, 35, 0.5);
              color: #fff;
              background: $btn-bg;
              padding: 0 48rpx;
              font-size: 24rpx;
              font-weight: 600;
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
          }
        }
      }
    }
  }
  .btn_cur {
    margin-right: 24rpx;
    height: 80rpx;
    line-height: 80rpx;
    border: 0 solid rgba(5, 5, 5, 0.1);
    border-radius: 48rpx;
    font-size: 28rpx;
    flex: 1;
    background-image: $btn-bg;
    color: #fff;
  }

  .nodataimg {
    padding: 220rpx 0;
  }

  .discolum {
    display: flex;
    flex-direction: column;
  }
  .codetext {
    width: 100%;
    word-wrap: break-word;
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
  /deep/.pop_panel {
    z-index: 2;
  }
  /deep/.mask {
    z-index: 1;
  }
  //充值弹框
  /deep/.mc-modal-dialog {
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
      height: 600rpx;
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
        border-radius: 8rpx;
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
            align-content: center;
            .rig_tit_count {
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
  }
  .fixedcss {
    position: fixed;
    width:100%;
  }
</style>
