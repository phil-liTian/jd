<template>
  <view>
    <mc-head title="收货地址"></mc-head>
    <view class="goodsitepg padb60" :style="wrapStyle">
      <view @tap="gotoPage" class="magetop font16" :data-url="addressManageindex">管理我的地址<text class="arrow-r fr"></text></view>
      <view class="addresslist">
        <view v-for="(item, index) in additems" :key="index" :class="'item dis_flex ' + (indexT == item.ID ? 'cur' : ' ')" :data-index="item.ID" @tap="itemtap">
          <view class="box_flex">
            <view class="tit font16">
              <text class="name">{{ item.ShippingName }}</text>
              <text class="f_color999 fr font14">{{ item.formatMobile }}</text>
            </view>
            <view class="f_color666 addtext font14"><text class="tag" v-if="item.IsDefaultAddress">默认</text>{{ item.ProvincialAreas + ' ' + item.Address }}</view>
          </view>
          <text class="uiconfont uicon-duihao Sicon-checker"></text>
        </view>
      </view>
      <view @tap="gotoPageAddressSubmit" class="fc_default font14 additem mart10">+新增地址</view>
    </view>
    <view class="fixb_btn">
      <button class="btn2" @tap="click">确定</button>
      <!--灰掉加disabled-->
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        iscur: false,
        indexT: 0,
        additems: [],
        mallId: '',
        isOnShow: false, //判断是否执行了onshow
        addressManageindex: '',
      }
    },
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'appId']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.addressManageindex = '/v/marketing/gift/address/manageindex'
      this.mallId = this.mid
      this.getShippingAddressList(true)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      var cookie_address = this.$common.getCookie('_SelShippingAddress')

      if (cookie_address != null) {
        var addObj = JSON.parse(cookie_address)
        this.indexT = addObj.ID
      }

      this.mallId = this.mid

      if (this.isOnShow) {
        //判断是否执行了onshow事件，如果执行过了则重新获取列表
        this.getShippingAddressList()
      } else {
        //如果还没有执行则设置isonshow为true
        this.isOnShow = true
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

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      //选择地址
      itemtap: function (e) {
        const ind = e.currentTarget.dataset.index
        this.indexT = ind
      },

      /**
       * 获取地址列表
       */
      async getShippingAddressList(isgoPage) {
        //isgopage为true则表示需要当列表为空的时候跳转到编辑页
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const res = await this.$axios({
          url: 'api/user/user/GetShippingAddressList',
          data: {},
        })
        uni.hideLoading()
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.length <= 0 && isgoPage) {
            this.$common.goRoutePage({
              url: '/v/marketing/gift/address/fillindex?addType=1&id=' + 0,
            })
          } else {
            const addList = []

            for (let i = 0; i < res.d.length; i++) {
              const additem = res.d[i]
              additem.formatMobile = this.formatMobile(additem.Mobile)
              addList.push(additem)
            }

            this.additems = addList
          }
        } else {
          uni.hideLoading()
          // this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
        }
      },

      /**
       * 点击确定
       */
      click: function () {
        if (this.indexT === 0 || this.indexT == null) {
          this.$common.showToast('请选择收货地址')
          return
        }

        const addItem = this.additems.find((item) => item.ID === this.indexT)
        this.$common.setCookie('_SelShippingAddress', JSON.stringify(addItem))
        uni.navigateBack({
          delta: 1,
        })
      },

      /**
       * 影藏电话号码中间四位
       */
      formatMobile: function (mobile) {
        if (this.$common.isNullOrEmpty(mobile)) {
          return mobile
        } else {
          const reg = /(\d{3})\d{4}(\d{4})/
          return mobile.replace(reg, '$1****$2')
        }
      },

      /**
       * 跳转新增地址页
       */
      gotoPageAddressSubmit: function () {
        if (this.additems.length > 0) {
          this.$common.goRoutePage({
            url: '/v/marketing/gift/address/fillindex',
          })
        } else {
          this.$common.goRoutePage({
            url: '/v/marketing/gift/address/fillindex?addType=1&id=' + 0,
          })
        }
      },
    },
  }
</script>
<style scoped lang="scss">
  @import '../assets/css/_gift.scss';
  page {
    background-color: #f4f4f4;
  }
</style>
