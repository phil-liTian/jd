<template>
  <view>
    <mc-head title="管理地址"></mc-head>
    <view class="goodsitepg" :style="wrapStyle">
      <view v-for="(item, index) in addlist" :key="index" class="addresslist">
        <view class="item aitem marb10">
          <view>
            <view class="tit">
              <text class="name font16">{{ item.ShippingName }}</text>
              <text class="f_color999 fr font14">{{ item.formatMobile }}</text>
            </view>
            <view class="f_color666 addtext font14"><text class="tag" v-if="item.IsDefaultAddress">默认</text>{{ item.ProvincialAreas + ' ' + item.Address }}</view>
          </view>
          <view class="editbtns dis_flex">
            <button class="del" @tap="delShippingAddres" :data-id="item.ID">删除</button>
            <button class="edit" @tap="gotoPage" :data-url="addressFillindex + '?id=' + item.ID"><text class="uiconfont uicon-bianji Siconv2-jedit"></text>编辑</button>
          </view>
        </view>
      </view>
      <view class="fc_default font14 additem" @tap="gotoPageAddressSubmit">+新增地址</view>
    </view>
    <!-- 刷新重试 -->
    <mc-modal ref="mcModalTips"> </mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        addlist: [],
        mallId: '',
        isOnShow: false,
        //判断是否执行了onshow
        delId: null,
        modal: {},
        addressFillindex: '',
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
      this.addressFillindex = '/v/marketing/gift/address/fillindex'
      this.mallId = this.mid
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getShippingAddressList(true)
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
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
      showModalTips() {
        const title = this.modal.title
        const cancelText = this.modal.cancelText
        const confirmText = this.modal.confirmText
        this.$showModal({
          name: 'mcModalTips',
          content: title,
          cancelText,
          confirmText,
          success: (res) => {
            if (res.confirm) {
              this.confirmfunction()
            } else {
              this.cancelfunction()
            }
          },
        })
      },
      /**
       * 获取地址列表
       */
      async getShippingAddressList(isgoPage) {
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

            this.addlist = addList
          }
        } else {
          uni.hideLoading()
          this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
        }
      },

      /**
       * 删除
       */
      delShippingAddres: function (evet) {
        const id = evet.currentTarget.dataset.id

        const modal_info = {
          title: '确定删除此地址吗?',
          cancel: 'cancelfunction',
          confirm: 'confirmfunction',
          confirmText: '确定删除',
          cancelText: '取消',
        }

        this.modal = Object.assign({}, this.modal, modal_info)
        this.showModalTips()
        this.delId = id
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
      gotoPageAddressSubmit: function () {
        if (this.addlist.length > 0) {
          this.$common.goRoutePage({
            url: '/v/marketing/gift/address/fillindex',
          })
        } else {
          this.$common.goRoutePage({
            url: '/v/marketing/gift/address/fillindex?addType=1&id=' + 0,
          })
        }
      },
      confirmfunction() {
        // 防抖函数只创建一次，保证节流状态在多次调用间保持有效
        if (!this._confirmDelete) {
          this._confirmDelete = this.$common.throttle(async () => {
            const id = this.delId
            const res = await this.$axios({
              url: 'api/user/user/DelShippingAddress',
              data: {
                ID: id,
              },
            })
            if (res.m === 1) {
              const addlist = this.addlist

              const addIndex = addlist.findIndex((item) => item.ID == id)

              if (addIndex > -1) {
                addlist.splice(addIndex, 1)
              }

              this.addlist = addlist

              var address = this.$common.getCookie('_SelShippingAddress')

              if (!this.$common.isNullOrEmpty(address)) {
                var addressobj = JSON.parse(address)

                if (addressobj != null && addressobj.ID == id) {
                  // 清掉cookie
                  uni.removeStorage({
                    key: '_SelShippingAddress',

                    success(res) {
                      console.log(res.data)
                    },
                  })
                }
              }
            } else {
              this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
            }
            this.$hideModal({ name: 'mcModalTips' })
            this.delId = null
          })
        }
        this._confirmDelete()
      },
      cancelfunction() {
        this.$common.throttle(() => {
          this.$hideModal({ name: 'mcModalTips' })
          this.delId = null
        })()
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
