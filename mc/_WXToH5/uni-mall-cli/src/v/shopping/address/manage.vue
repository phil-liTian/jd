<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="地址管理"></mc-head>
    <view class="addgoodslist" :style="wrapStyle">
      <mescroll-uni id="pulldown" ref="mescrollRef" :safearea="true" bottom="88" @init="mescrollInit" :up="upOption" @up="upCallback" :down="downOption" @down="downCallback" :top="navigationBarHeight + 'px'">
        <mcswipeaction>
          <mcswipeactionitem v-for="(item, index) in mesitems" :key="index" class="main" :right-options="itemoptions" @click="swipeClick($event, item.ID)">
            <view :class="'main_item main_item_' + index" :data-index="index" :data-classname="'main_item_' + index">
              <view class="item dis_flex">
                <view class="infor box_flex">
                  <view class="inner" @click="mtoggle" :data-itemid="item.ID" :data-isedit="item.isedit" :data-index="index">
                    <view class="tit">
                      <text class="name">{{ item.UserName }}</text>
                      <text class="mobile">{{ item.Mobile }}</text>
                    </view>
                    <view class="addr">
                      <label class="tag" v-if="item.IsFrequent">默认</label>
                      <text>{{ item.addres }}</text>
                    </view>
                  </view>
                  <view :class="'editfull ' + (item.isedit ? 'dis_none' : 'dis_block')" @click.stop="edit" :data-itemid="item.ID">请先完善地区信息<view class="arrow-r"></view></view>
                </view>
                <view class="editbtn" @click="edit" :data-itemid="item.ID">编辑</view>
              </view>
            </view>
          </mcswipeactionitem>
        </mcswipeaction>
      </mescroll-uni>
    </view>
    <!-- 删除提示框 -->
    <mc-modal ref="mcModal"> </mc-modal>
    <!--固底-->
    <view class="addboxes" v-if="mesitems.length < 50">
      <!-- #ifdef MP-WEIXIN || MP-ALIPAY -->
      <button class="btn1" data-tap="getWXAddress" @click="tapProxy" data-eventarg="DSClickImportWechatAddress">
        <!-- #ifdef MP-WEIXIN  -->
        <view class="innericon uiconfont wxlink uicon-wxlogo"></view>导入微信地址
        <!-- #endif  -->
        <!-- #ifdef MP-ALIPAY  -->
        <view class="innericon uiconfont alilink uicon-alipay"></view>导入支付宝地址
        <!-- #endif  -->
      </button>
      <!-- #endif  -->
      <button class="btn2" data-tap="addAddress" @click="tapProxy" data-eventarg="DSClickAddAddress"> <image src="https://i1.mallcoo.cn/sp_mall/6cf2zda1-6629-4b10-8b58-89e662d4860e.png" class="innericon"></image>新增收货地址</button>
    </view>
  </view>
</template>

<script>
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  import mcswipeaction from '@/components/mc-swipeaction/uni-swipe-action/uni-swipe-action.vue'
  import mcswipeactionitem from '@/components/mc-swipeaction/uni-swipe-action-item/uni-swipe-action-item.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        MAX_DIS: -80,
        mesitems: [],
        //弹框提示
        itemID: '',
        callbackUrl: '',
        //新增用户地址
        pageType: 0, //0 确认信息页面 1 发票地址
        currentX: 0,
        upOption: {
          page: {
            size: 50,
          },
          textNoMore: '以上为全部',
          empty: {
            tip: '暂无收货地址哦...',
          },
        },
        downOption: {
          auto: false,
        },
        itemoptions: [
          {
            text: '设为默认',
            style: {
              backgroundColor: '#f4f4f4',
              color: '#999',
            },
          },
          {
            text: '删除',
            style: {
              backgroundColor: '#f76a49',
            },
          },
        ],
      }
    },

    components: { MescrollUni, mcswipeaction, mcswipeactionitem },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const options = this.$Route.query
      let callbackUrl = decodeURIComponent(options.callbackUrl)
      if (this.$common.isNullOrEmpty(callbackUrl)) {
        callbackUrl = `/v/home/shopping/index`
      }
      this.callbackUrl = callbackUrl
      this.pageType = this.$common.isNullOrEmpty(options.pageType) ? 0 : options.pageType
      this.$nextTick(() => {
        this.mescroll.resetUpScroll()
      })
    },
    methods: {
      //获取用户快递消息列表
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.getAddressList()
      },
      async getAddressList() {
        const res = await this.$axios({ url: `api/shopping/UserInfo/GetUserAddressList?_mid=${this.$store.getters.mid}`, data: {} })
        if (res.m === 1 && res?.d?.GetUserAddressList?.length) {
          this.mescroll.endSuccess(50, false)
          const addressList = res.d.GetUserAddressList
          addressList.forEach((item) => {
            item.isedit = true
            item.Mobile = this.$common.mobileDimmed(item.Mobile)
            item.addres = item.Province + item.City + item.District + (item.Town || '') + item.Address
            if (item.IsValid == false) {
              item.isedit = false
            }
          })
          if (addressList.length >= 50) {
            addressList.slice(50)
            this.upOption.textNoMore = '您最多可创建50个收货地址'
          }
          this.mesitems = addressList
        } else {
          this.mesitems = []
          this.mescroll.endSuccess(0, false)
        }
      },
      //编辑
      edit: function (e) {
        const msgId = e.currentTarget.dataset.itemid //修改后让收货地址页面还原
        if (parseInt(msgId) > 0) {
          const url = `/v/shopping/address/add?id=${msgId}&pageType=${this.pageType}&callbackUrl=${encodeURIComponent(this.callbackUrl)}`
          this.$common.goRoutePage({ url })
        } else {
          this.$common.showToast('数据出错，请重试')
        }
      },
      swipeClick(e, msgId) {
        const { content } = e
        if (content.text === '删除') {
          this.deleteItem(msgId)
        } else if (content.text === '设为默认') {
          this.setdefault(msgId)
        }
      },
      //删除
      deleteItem: function (msgId) {
        if (parseInt(msgId) < 1) {
          this.$common.showToast('数据出错，请重试')
        } else {
          this.$showModal({
            name: 'mcModal',
            title: '',
            content: '确定删除该地址',
            cancelText: '再想想',
            confirmText: '确定删除',
            success: (res1) => {
              if (res1.confirm) {
                this.itemID = msgId
                this.handleModal()
              }
            },
          })
        }
      },
      async handleModal() {
        const res = await this.$axios({ url: `api/shopping/userinfo/DeleteById?_mid=${this.$store.getters.mid}&addrId=${this.itemID}`, data: {} })
        if (res?.m === 1) {
          //如果删除的是当前已选中过的收货地址，则将当前选中的地址删除
          if (this.$common.getCookie('shoppingAddressID') === this.itemID) {
            this.$common.removeCookie('shoppingAddressID')
          }
          this.$common.showToast('删除成功')
          this.getAddressList()
          if (getCurrentPages().length > 1) {
            const pages = getCurrentPages()[getCurrentPages().length - 2]
            if (this.pageType == 0) {
              pages.$vm.changeAddress(this.itemID)
            } else if (this.pageType == 1) {
              if (pages.$vm.invoiceData.AddrId == this.itemID) {
                pages.$vm.invoiceData.Mobile = ''
                pages.$vm.invoiceData.UserName = ''
                pages.$vm.invoiceData.Address = ''
                pages.$vm.invoiceData.AddrId = 0
                pages.$vm.getdata()
                pages.$vm.checkBtn()
              }
            }
          }
        }
      },
      //设置为默认地址
      async setdefault(msgid) {
        const res = await this.$axios({ url: `api/shopping/UserInfo/SetDefault?_mid=${this.$store.getters.mid}&addrId=${msgid}`, data: {} })
        if (res.m === 1) {
          const data = this.mesitems
          data.forEach((item) => {
            if (item.ID == msgid) {
              item.IsFrequent = true
            } else {
              item.IsFrequent = false
            }
          })
          this.mesitems = data
        }
      },
      //点击某行为默认选中此行
      mtoggle: function (e) {
        const msgid = e.currentTarget.dataset.itemid
        const itemIndex = e.currentTarget.dataset.index
        const itemdata = this.mesitems[itemIndex]
        if (getCurrentPages().length > 1) {
          const pages = getCurrentPages()[getCurrentPages().length - 2]
          if (this.pageType == 0) {
            pages.$vm.addrId = msgid
            pages.$vm.getdata()
          } else if (this.pageType == 1) {
            pages.$vm.invoiceData.AddrId = msgid
            pages.$vm.invoiceData.Mobile = itemdata.Mobile
            pages.$vm.invoiceData.UserName = itemdata.UserName
            pages.$vm.invoiceData.Address = itemdata.Province + itemdata.City + itemdata.District + itemdata.Town + itemdata.Address
            pages.$vm.getdata()
            pages.$vm.checkBtn()
          }
        } //点击地址这块如果符合四级则切换到确认页，否则进入编辑页
        if (e.currentTarget.dataset.isedit) {
          setTimeout(() => {
            uni.navigateBack({
              deltal: 1,
            })
          }, 1800)
        } else {
          this.edit(e)
        }
      },
      //从微信导入地址
      getWXAddress: function () {
        uni.chooseAddress({
          success: (res) => {
            let isFrequent = true
            if (this.mesitems.length > 0) {
              isFrequent = false
            }
            const data = {
              provinceName: res.provinceName,
              cityName: res.cityName,
              countyName: res.countyName,
              townName: res.townName || '',
              userName: res.userName,
              mobile: res.telNumber,
              zipcode: res.postalCode,
              address: res.detailInfo,
              isFrequent: isFrequent,
            }
            const urls = `/v/shopping/address/add?wxAddress=${JSON.stringify(data)}&pageType=${this.pageType}&callbackUrl=${encodeURIComponent(this.callbackUrl)}`
            this.$common.goRoutePage({ url: urls })
          },
          fail(res) {
            if (res.errMsg.indexOf('cancel') > 0) {
              this.$common.showToast('用户取消')
            } else {
              this.$common.showToast('您已拒绝授权，可删除小程序重新发起授权申请')
            }
          },
        })
      },
      //新增
      addAddress: function () {
        let isFrequent = true
        if (this.mesitems.length > 0) {
          isFrequent = false
        }
        const urls = `/v/shopping/address/add?isFrequent=${isFrequent}&pageType=${this.pageType}&callbackUrl=${encodeURIComponent(this.callbackUrl)}`
        this.$common.goRoutePage({ url: urls })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .addgoodslist {
    padding-bottom: calc(112rpx + var(--safe-bottom));
    .main {
      position: relative;
      border-bottom: 1rpx $border-gray-color solid;
    }
    .main_item {
      width: 100%;
    }
    .item {
      background: #fff;
      padding: 16rpx 32rpx;
      display: flex;
      justify-content: space-between;
      height: 180rpx;
      &.item--vhidden {
        visibility: hidden;
      }
      .infor {
        .inner {
          padding-right: 24rpx;
        }
        .tit {
          font-size: 32rpx;
          font-weight: bold;
          margin-bottom: 22rpx;
          display: flex;
          .name {
            display: inline-block;
            width: 130rpx;
            @extend %ellipsis;
            margin-right: 88rpx;
          }
          .mobile {
            white-space: nowrap;
          }
        }
        .addr {
          color: #666;
          line-height: 30rpx;
          .tag {
            display: inline-block;
            font-size: 20rpx;
            background: #fef6e9;
            color: $theme-color;
            width: 56rpx;
            line-height: 28rpx;
            text-align: center;
            margin-right: 10rpx;
          }
        }
        .editfull {
          color: $redtip-color;
          font-weight: bold;
          background: rgba(247, 106, 73, 0.12);
          border-radius: 24rpx;
          padding: 10rpx 24rpx;
          display: flex;
          width: 260rpx;
          margin-top: 8rpx;
          .arrow-r {
            border-color: $redtip-color;
            width: 10rpx;
            height: 10rpx;
            margin-left: 10rpx;
            display: inline-block;
            vertical-align: middle;
          }
        }
      }
      .editbtn {
        color: #5970a0;
        border-left: 1rpx $border-gray-color solid;
        padding: 10rpx 48rpx;
        white-space: nowrap;
      }
    }
  }

  .addboxes {
    position: fixed;
    bottom: 0;
    width: 100%;
    background-color: #fff;
    padding: 16rpx 32rpx;
    padding-bottom: calc(16rpx + var(--safe-bottom)) !important;
    display: flex;
    justify-content: space-between;
    z-index: 10;
    button {
      border-radius: 44rpx;
      padding: 21rpx 30rpx 22rpx;
      color: #444;
      margin: 0;
      font-size: 32rpx;
      flex: 1;
    }
    .btn1 {
      background: #f9f9f9;
      border: 1rpx #e9e9e9 solid;
      margin-right: 32rpx;
    }
    .btn2 {
      background-image: $btn-bg;
      color: #fff;
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .innericon {
      display: inline-block;
      width: 39rpx;
      height: 32rpx;
      margin-right: 16rpx;
      margin-top: 2rpx;
    }
    .uiconfont {
      font-size: 36rpx;
    }
    .wxlink {
      color: #07c160;
    }
    .alilink {
      color: #027aff;
    }
  }
</style>
