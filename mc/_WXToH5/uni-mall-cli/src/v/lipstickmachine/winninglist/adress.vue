<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="填写地址"></mc-head>
    <view @tap="hideAreaPicker">
      <view class="recordslist" :style="wrapStyle" v-if="isShow">
        <view class="fitem">
          <text class="fname">联系人</text>
          <input type="text" placeholder="姓名（必填）" class="rinput" @blur="changeShippingName" placeholder-class="place-holder" :value="editAddress.ShippingName" />
        </view>
        <view class="fitem">
          <text class="fname">手机号码</text>
          <input type="number" placeholder="手机号码（必填）" class="rinput" @blur="changeMobile" placeholder-class="place-holder" :value="editAddress.Mobile" />
        </view>
        <view class="fitem">
          <text class="fname">邮政编码</text>
          <input type="text" placeholder="邮政编码（选填）" class="rinput" @blur="changePost" placeholder-class="place-holder" :value="editAddress.Post" />
        </view>
        <view class="fitem" @tap="openAreaPicker" id="provincialAreas">
          <text class="fname" id="provincialAreas">选择地区</text>
          <view :class="'rlink box_flex ' + (initAddr ? '' : 'place-holder')" id="provincialAreas">{{ initAddr ? initAddr : '地区信息（必填）' }}</view>
        </view>
        <view class="fitem dis_block">
          <text class="fname">详细地址</text>
          <view class="textareaBox">
            <textarea type="text" maxlength="60" auto-height placeholder="街道门牌信息（必填）" class="areabox" placeholder-class="place-holder" @input="changeAddress" :value="editAddress.Address"></textarea>
          </view>
        </view>
      </view>
      <!-- <view :class="'setdefault ' + (!isDefaultAddress ? '' : 'cur')" @tap="changeIsDefault" v-if="isDefaultShow"> <text class="uiconfont uicon-duihao Sicon-check"></text>设为默认地址</view> -->
      <view class="fixb_btn">
        <button :class="isDisabled ? 'disabled' : 'btn2'" v-bind:disabled="isDisabled" @tap="btnSave">确定</button>
        <!--灰掉加disabled-->
      </view>
    </view>
    <mc-area-picker @cancelAreaPicker="closeAreaPicker" :isHidden="hiddenAreaPicker" :loadData="loadAreaData" :defaultValue="initAddrCode" @confirmAreaPicker="selecteAddress" @areaWrong="areaCodesWrong"></mc-area-picker>
    <!-- <mc-area-picker
      class="areaPicker"
      @cancelAreaPicker="closeAreaPicker"
      :isHidden="hiddenAreaPicker"
      @confirmAreaPicker="selecteAddress"
    ></mc-area-picker> -->
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        isDefaultAddress: false,
        //是否是默认地址   false表示不是
        isDefaultShow: false,
        //默认地址是否显示   false表示不显示
        shippingName: '',
        //联系人
        mobile: '',
        //手机号
        post: '',
        //邮政编码
        provincialAreas: '',
        //地区信息
        address: '',
        //地址
        editAddress: {
          ShippingName: '',
          Mobile: '',
          Post: '',
          Address: '',
        },
        isPickerShow: false,
        isShow: true,
        isDisabled: true,
        hidebg: false,
        initAddr: '',
        initAddrCode: '',
        showAreaPicker: false,
        loadAreaData: false, //读取省市区数据
        hiddenAreaPicker: true,
        areaPicker: {
          address: '',
          codes: '',
        },
        addressTemp: '',
        processing: false,
      }
    },
    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'appId', 'uid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    created: function (options) {
      this.options = this.$Route.query
      uni.showLoading({
        title: '加载中',
        mask: true,
      })
      const id = this.$Route.query.id

      if (this.isNum(id) && id > 0) {
        this.getShippingAddress()
      } else {
        const addType = this.$Route.query?.addType

        if (this.isNum(addType) && addType == 1) {
          //addtype=1的时候默认地址选中，并且默认地址不显示
          this.isDefaultAddress = true
          this.isDefaultShow = false
          this.isShow = true
        } else {
          this.isDefaultShow = true
          this.isShow = true
        }
        this.loadAreaData = true
      }

      uni.hideLoading()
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
      //选中的地址
      selecteAddress(a) {
        const address = a.detail.address
        const codes = a.detail.codes
        this.initAddr = address
        this.initAddrCode = codes
        this.$set(this.areaPicker, 'address', address)
        this.$set(this.areaPicker, 'codes', codes)
        this.hiddenAreaPicker = true
      },
      closeAreaPicker() {
        this.hiddenAreaPicker = true
      },
      openAreaPicker(e) {
        // this.areaPickerID = e.currentTarget.dataset.id
        this.hiddenAreaPicker = false
      },
      /**
       * 历史省市区数据存在问题
       */
      areaCodesWrong: function (e) {
        const isAreaWrong = e?.detail?.isAreaWrong
        if (isAreaWrong) {
          this.$set(this.areaPicker, 'address', '')
          this.$set(this.areaPicker, 'codes', '')
          this.initAddrCode = ''
        } else {
          if (this.addressTemp) {
            this.initAddr = this.addressTemp
          }
        }
      },
      /**
       * 获取地址信息
       */
      async getShippingAddress() {
        const res = await this.$axios({
          url: 'api/user/user/GetShippingAddress',
          data: {
            ID: this.options.id,
            UID: this.uid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.ID > 0) {
            let codes = ''
            if (res.d.ProvincialAreasNew) {
              const json = JSON.parse(res.d.ProvincialAreasNew)
              const districtsID = json.DistrictsID ? json.DistrictsID : ''
              codes = json.ProvinceID + ' ' + json.CityID + ' ' + districtsID
            }
            this.shippingName = res.d.ShippingName
            //联系人
            this.mobile = res.d.Mobile
            //手机号
            this.post = res.d.Post
            //邮政编码
            this.provincialAreas = res.d.ProvincialAreas
            //地区信息
            this.address = res.d.Address
            //地址
            this.editAddress = res.d
            this.isDefaultAddress = res.d.IsDefaultAddress
            this.isDefaultShow = !res.d.IsDefaultAddress
            //this.initAddr = res.d.ProvincialAreas
            this.addressTemp = res.d.ProvincialAreas
            this.initAddrCode = codes
            // "areaPicker.address": res.d.ProvincialAreas,
            this.isShow = true
            this.isDisabled = false
            this.areaPicker.address = res.d.ProvincialAreas
            this.areaPicker.codes = codes
            this.loadAreaData = true
          }
        } else {
          this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
        }
      },

      /**
       *    //是否为数字
       */
      isNum: function (value) {
        var tNum = /^[0-9]*$/

        if (value !== undefined && value !== '' && tNum.test(value)) {
          return true
        } else return false
      },

      /**
       * 点击默认地址
       */
      changeIsDefault: function () {
        this.isDefaultAddress = !this.isDefaultAddress
      },

      /**
       * 点击选择地区
       */
      // getSelecedData: function () {
      //   this.hideAreaPicker = false
      // },

      /**
       * 修改名称
       */
      changeShippingName: function (e) {
        var value = e.detail.value
        this.shippingName = value
        this.isDisabled = !this.isNullOrEmptyData()
      },

      /**
       * 修改手机号
       */
      changeMobile: function (e) {
        var value = e.detail.value
        this.mobile = value
        this.isDisabled = !this.isNullOrEmptyData()
      },

      /**
       * 修改邮政编码
       */
      changePost: function (e) {
        var value = e.detail.value
        this.post = value
        this.isDisabled = !this.isNullOrEmptyData()
      },

      /**
       * 修改地址
       */
      changeAddress: function (e) {
        var value = e.detail.value
        this.address = value
        this.isDisabled = !this.isNullOrEmptyData()
      },

      /**
       * 数据验证
       */
      dataValidate: function () {
        if (this.$common.isNullOrEmpty(this.shippingName)) {
          this.$common.showToast('收件人姓名不能为空')
          return false
        } else if (this.shippingName.length > 10) {
          this.$common.showToast('收件人姓名不能超过10个字')
          return false
        }

        if (this.$common.isNullOrEmpty(this.mobile)) {
          this.$common.showToast('联系电话不能为空')
          return false
        }

        if (!this.$common.isNullOrEmpty(this.mobile) && !this.$common.isMobile(this.mobile)) {
          this.$common.showToast('请输入正确的手机号码')
          return false
        }

        if (!this.$common.isNullOrEmpty(this.post) && !this.isNum(this.post)) {
          this.$common.showToast('请输入正确的邮政编码')
          return false
        }

        if (!this.$common.isNullOrEmpty(this.post) && this.post.length > 6) {
          this.$common.showToast('邮政编码不能超过6位数')
          return false
        }

        if (this.$common.isNullOrEmpty(this.areaPicker.address)) {
          this.$common.showToast('省市区不能为空')
          return false
        }

        if (this.$common.isNullOrEmpty(this.address)) {
          this.$common.showToast('详细地址不能为空')
          return false
        } else if (this.address.length > 60) {
          this.$common.showToast('详细地址不能超过60个字')
          return false
        }

        return true
      },

      /**
       * 点击确认
       */
      async btnSave() {
        if (this.processing) {
          this.$common.showToast('请勿重复提交')
          return
        }
        if (this.dataValidate()) {
          this.processing = true
          const areas = this.areaPicker.address.trim()
          const codes = this.areaPicker.codes.trim()
          let provincialAreasNew = ''
          if (codes) {
            if (codes.split(' ').length < 3) {
              provincialAreasNew = '{"ProvinceID":' + codes.split(' ')[0] + ',"CityID":' + codes.split(' ')[1] + ',"Province":"' + areas.split(' ')[0] + '","City":"' + areas.split(' ')[1] + '"}'
            } else {
              provincialAreasNew =
                '{"ProvinceID":' +
                codes.split(' ')[0] +
                ',"CityID":' +
                codes.split(' ')[1] +
                ',"DistrictsID":' +
                codes.split(' ')[2] +
                ',"Province":"' +
                areas.split(' ')[0] +
                '","City":"' +
                areas.split(' ')[1] +
                '","Districts":"' +
                areas.split(' ')[2] +
                '"}'
            }
          }
          var infoData = {
            ID: this.options.id,
            UID: this.uid,
            ShippingName: this.shippingName,
            Mobile: this.mobile,
            Post: this.post,
            ProvincialAreas: areas,
            ProvincialAreasNew: provincialAreasNew,
            Address: this.address.trim(),
            IsDefaultAddress: this.isDefaultAddress,
          }
          this.$emit('success', infoData)
          
        }
      },

      /**
       * 大致判断数据是不是都填写完成
       */
      isNullOrEmptyData: function () {
        if (this.$common.isNullOrEmpty(this.shippingName)) {
          return false
        }

        if (this.$common.isNullOrEmpty(this.mobile)) {
          return false
        }

        if (this.$common.isNullOrEmpty(this.areaPicker.address)) {
          return false
        }

        if (this.$common.isNullOrEmpty(this.address)) {
          return false
        }

        return true
      },

      /**
       *
       */
      hideAreaPicker: function (evet) {
        if (evet.target.id === 'provincialAreas') {
          return
        } // this.cfmbtap();
      },
    },
  }
</script>

<style scoped lang="scss">
  @import '@/static/css/_variables.scss';

/*积分换礼首页*/
.body{
  position: relative;
  z-index: 99;
  width: 100vw;
  height: 100vh;
  background: #fff;
}
.iconPar .uiconfont::before {
  color: #ddd;
  font-size: 32rpx;
}

.intswiper {
  height: 320rpx;

  image {
    width: 100%;
    height: 320rpx !important;
    border-radius: 20rpx;
  }
}

.vipicon {
  display: inline-block;
  vertical-align: top;
  width: 72rpx;
  height: 28rpx;
  margin-right: 12rpx;
  margin-top: 4rpx;
  background: url(https://i1.mallcoo.cn/sp_mall/6ecbpfcb-d879-43d4-8651-1a7bc613355e.png) no-repeat;
  background-size: 72rpx auto;
}

.marketprice {
  text-decoration: line-through;
  font-size: 27rpx;
  color: $gray-300;
  margin-left: 10rpx;
  display: inline-block;
}

.nav-sear {
  width: 100%;
  line-height: 72rpx;
  padding: 6rpx 0;
  display: table;
  background-color: $block-bg-white;
  min-height: 88rpx;
  position: relative;
  z-index: 100;

  .section {
    display: table-cell;
    width: 33.3%;
    color: $gray-400;
    position: relative;
    text-align: center;
    vertical-align: middle;

    >text {
      display: block;
    }

    .uiconfont {
      padding-right: 10rpx;
    }

    .section-txt {
      max-width: 110rpx;
      display: inline-block;
      overflow: hidden;
      white-space: nowrap;
      vertical-align: top;
    }
  }

  .cur,
  .cur .seciton-icon:before {
    color: $theme-color;
  }
}

.all-mask {
  position: fixed;
  top: 0px;
  bottom: 0;
  left: 0;
  width: 100%;
  background-color: rgba(0, 0, 0, 0.5);
  z-index: 0;
}

.intgr-shoplist {
  padding: 0 $padlr_normal;
  background-color: $block-bg-white;

  .inter-itme {
    width: 48%;
    display: inline-block;
    background-color: $block-bg-white;
    padding-bottom: 20rpx;
    margin-bottom: 20rpx;

    &:nth-child(2n + 1) {
      margin-right: 2%;
    }

    &:nth-child(2n + 2) {
      margin-left: 2%;
    }

    .pic {
      position: relative;
      display: flex;
      align-items: center;
      justify-content: center;

      image {
        width: 100%;
        border-radius: 20rpx;
      }

      .soldout {
        background: rgba(0, 0, 0, .4);
        border-radius: 32px;
        width: 144rpx;
        line-height: 64rpx;
        text-align: center;
        color: #fff;
        position: absolute;
        left: 50%;
        top: 50%;
        transform: translate(-50%, -50%);
        display: none;
      }
    }

    .des {
      padding-top: 20rpx;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      font-size: $h4-font-size;
      color: $gray-500;
      line-height: 34rpx;
      word-break: break-all;
      text-align: justify;
    }

    .price {
      padding: 14rpx 20rpx 0 0;
      color: $gray-500;
      font-size: 27rpx;

      text {
        font-size: 32rpx;
        padding-right: 5rpx;
      }
    }

    &.disabled {
      .pic image {
        opacity: 0.4;
      }

      .soldout {
        display: block !important;
      }
    }
  }
}

#loadALl {
  margin: 20rpx 0;
  text-align: center;
  font-size: $h3-font-size;
}

/*有图的tag列表*/
.tag-all {
  position: absolute;
  top: 88rpx;
  left: 0;
  width: 100%;
  z-index: 1002;
  max-height: 440rpx;
  overflow: scroll;
  background-color: #f4f4f4;
  -webkit-overflow-scrolling: touch;

  .list .item {
    width: 33.3%;
    display: inline-block;
    background-color: $block-bg-white;
    font-size: 28rpx;
    text-align: center;
    vertical-align: top;
    position: relative;
    border-top: 1rpx $border-gray-color solid;
    border-right: 1rpx $border-gray-color solid;
    height: 216rpx;

    &:nth-child(1) .pic {
      display: none;
    }

    &:nth-child(1) .tag-des {
      padding: 101rpx 0 102rpx;
    }

    &.cur .tag-des {
      color: $theme-color;
    }

    &:nth-child(3n + 3) {
      border-right: 0;
    }

    image {
      width: 100rpx;
      height: 100rpx;
      vertical-align: middle;
      margin: 36rpx auto 0;
      text-align: center;
    }
  }

  .tag-des {
    display: inline-block;
    padding: 20rpx 0;
    width: 70%;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
}

.tag-all .list1 {
  .item {
    height: auto;
  }

  .pic {
    display: none;
  }

  .item .tag-des,
  .item:nth-child(1) .tag-des {
    padding: 50rpx 0;
  }
}

/*头部*/
.intgr-top {
  background-color: $block-bg-white;
  overflow: hidden;
  padding: 32rpx 32rpx 0;
  position: relative;
  z-index: 1;

  &+.hd_nav {
    overflow: inherit;
  }
}

.intgr-log-tit {
  margin-top: 20rpx;
  color: $gray-400;
  font-size: $h3-font-size;
}

.interhd {
  height: 220rpx;
  background-image: $btn-bg;
  position: relative;
  color: $white;
  padding: 60rpx 0 100rpx;
  overflow: hidden;

  .inner {
    justify-content: space-between;
  }

  .rain-body {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 220rpx;
    overflow: hidden;
  }
}

.interhd {
  .ltext {
    margin-left: 36rpx;

    text {
      font-weight: bold;
    }
  }

  .rorder {
    background-color: $block-bg-white;
    border-radius: 50rpx 0 0 50rpx;
    color: $theme-color;
    padding: 15rpx 16rpx 9rpx 24rpx;

    .uicon-arrow {
      transform: rotate(180deg);
      display: inline-block;
      vertical-align: middle;

      &::before {
        font-size: 24rpx;
      }
    }
  }
}

.disabled [class^='Sicon']:before {
  color: #ddd !important;
}

.intgr-conpu {
  border-left: 1rpx #eee solid;
}

.up-down {
  position: absolute;
  right: 50rpx;
  top: 50%;
  transform: translate(0, -50%);
  margin-top: -2rpx;

  .icon-up-down {
    display: block;
    width: 14rpx;
    height: 14rpx;
    border-left: 1rpx solid #e5e5e5;
    border-bottom: 1rpx solid #e5e5e5;

    &:first-child {
      transform: rotate(135deg);
    }

    &:last-child {
      transform: rotate(-45deg);
      margin-top: -6rpx;
    }
  }
}

.d-san .icon-up-down:first-child {
  border-color: $theme-color;
}

.s-san .icon-up-down:last-child {
  border-color: $theme-color;
}

/*积分换礼详情*/
.intgr-img image {
  width: 100%;
}

.intgr-des {
  padding-bottom: 120rpx;

  .intgr-box {
    padding: 30rpx 32rpx 32rpx;
    background-color: $block-bg-white;
    position: relative;

    .tit {
      margin-bottom: 30rpx;

      .name {
        padding-right: 20rpx;
        line-height: 44rpx;
        color: $black;
        font-weight: bold;
      }
    }
  }

  .sharebar {
    border-left: 1rpx $border-gray-color solid;
    border-top: none;
    border-bottom: none;
    border-right: none;
    text-align: center;
    padding: 0 30rpx;
    font-size: $font-size-base;
    color: $gray-500;
    margin-right: -24rpx;

    .Siconv2-share {
      display: block;
      margin-bottom: 4rpx;
      margin-top: -10rpx;

      &:before {
        color: $gray-500;
      }
    }
  }
}

.membGrde {
  padding: 34rpx 32rpx;
  color: $black;
  background-color: $block-bg-white;
  line-height: 32rpx;
  font-weight: bold;

  .grde-text {
    font-weight: normal;
    font-size: $h5-font-size;
    color: $gray-300;
    float: right;
  }

  .arrow-r {
    margin-left: 20rpx;
  }
}

.intgr-des .event_bar {

  .event_title {
    color: $black;
  }

  .event_icon {
    margin-right: 32rpx;
    width: 56rpx;
    height: 56rpx;
    line-height: 50rpx;
    border: 1rpx $theme-color solid;
    color: $theme-color;
    border-radius: 100%;
    text-align: center;
  }

  .inner {
    padding-right: 80rpx;
    flex: 1;
  }

  .event_time {
    margin-top: 16rpx;
  }
}

.intgr-det,
.intgr-info {
  background-color: $block-bg-white;
  padding: 30rpx 32rpx 24rpx;
}

.intgr-det .tit,
.intgr-info .tit {
  line-height: 36rpx;
  padding-bottom: 16rpx;
  color: $black;
  font-weight: bold;
}

.intgr-det .xheditorReset,
.intgr-info .xheditorReset {
  color: $gray-300;
}

.acbox {
  background-color: $block-bg-white;
  padding: 20rpx 32rpx;

  .tit {
    margin-bottom: 36rpx;
    color: $black;
    font-weight: bold;
  }
}

.pay-footer {
  position: fixed;
  bottom: 0;
  left: 0;
  width: 100%;
  z-index: 1;
  background-color: $block-bg-white;
  padding: 15rpx 32rpx;
  border-top: 1rpx #f2f2f2 solid;
  justify-content: space-between;
  padding-bottom: calc(15rpx + var(--safe-bottom));

  .payinner {
    justify-content: flex-end;
    flex: 1;
  }

  .bgDefa-corFF {
    width: 224rpx;
    height: 80rpx;
    color: $white;
    background-image: $btn-bg;
    border-radius: 44px;
    margin: 0;
    @include flexform();
  }

  .goodisget {
    background-image: $lg-btn-bg;
  }

  .goodnotget {
    background-image: none;
    background: #f9f9f9;
    border: 1rpx solid rgba(5, 5, 5, 0.1);
    color: $gray-500;
  }
}

.pay-inner-pirc {
  color: #333;
  margin-right: 20rpx;

  text {
    font-size: 27rpx;
    margin-left: 5rpx;
  }

  .fc_default {
    font-size: 32rpx;
  }
}

/*确认兑换*/
.marl10 {
  margin-left: 20rpx;
}

.grp {
  padding-bottom: 140rpx;
}

.flm-inner .pic {
  margin-right: 36rpx;

  image {
    width: 160rpx;
    height: 160rpx;
    border-radius: 10rpx;
  }
}

.flm-inner .flm-box {
  .tit {
    word-break: break-all;
  }

  .price {
    margin-top: 30rpx;
  }

  .spgrp-pirce {
    margin-top: 50rpx;

    .vipicon {
      margin: 10rpx 0 0 10rpx;
    }
  }
}

.spgrp-pirce .type {
  color: $gray-400;
  line-height: 24rpx;
  padding-top: 20rpx;
}

.grp-item {
  background-color: $block-bg-white;

  .flm-inner {
    padding: 20rpx 32rpx;
  }
}

.flm-con .tit {
  padding: 20rpx 32rpx;
  font-size: $h4-font-size;
  color: $gray-400;
}

.flm-list {
  font-size: 32rpx;
  background-color: $block-bg-white;

  .sitem {
    padding: 38rpx 24rpx;
    border-bottom: 1rpx $border-gray-color solid;
    overflow: hidden;

    &:after {
      content: '';
      display: block;
      clear: both;
      zoom: 1;
      overflow: hidden;
    }

    &:last-child {
      border: none;
    }

    text {
      color: $gray-400;

      em {
        padding-right: 10rpx;
      }
    }
  }

  [class^='ftype'] {
    margin: 0 20rpx;
    color: $white;
  }
}

.flm-pay-type {
  .sitem {
    height: 114rpx;
    line-height: 112rpx;
    padding: 0 $padlr_normal;
  }

  .sbar {
    line-height: normal;
    padding: 26rpx 32rpx;
    height: inherit;
    border-bottom: 1rpx $border-gray-color solid;

    /deep/.mc_count {
      margin-top: 0;
      margin-right: 0;

      text {
        width: 48rpx;
        height: 48rpx;
        border-radius: 8rpx;
        background-color: #eee;
      }

      .num {
        width: 68rpx;
        height: 48rpx;
        background: transparent;
        color: $gray-400;
      }

      text:before,
      .plus:after {
        background-color: #999;
      }

      .minus_disabled:before,
      .plus_disabled:before,
      .plus_disabled:after {
        background-color: #fff !important;
      }
    }

    .numchose {
      margin-bottom: 14rpx;
      margin-top: 4rpx;
    }

    .sword {
      margin-top: 32rpx;
    }
  }
}

.flm-pay-type .totalbox {
  padding-bottom: 6rpx;
  border-bottom: 1rpx $border-gray-color solid;

  .taddr {
    font-size: $h4-font-size;
    text-align: right;
    float: right;
    color: $gray-400;
    width: calc(100% - 140rpx);
    margin-bottom: 32rpx;
  }

  .sitem {
    border: 0;
    height: auto;
    line-height: inherit;
    padding-top: 40rpx;
  }

  .note {
    font-size: $h5-font-size;
    padding: 32rpx;
    line-height: 32rpx;
    color: $gray-300;
  }
}

.goodstop {
  position: relative;
  background-color: $block-bg-white;
  padding: 35rpx 32rpx;

  &:before {
    content: '';
    position: absolute;
    left: 0;
    right: 0;
    top: 0;
    background-repeat: repeat-x;
    height: 8rpx;
    background-size: auto 8rpx;
    background-image: url(data:image/jpeg;base64,/9j/4QAYRXhpZgAASUkqAAgAAAAAAAAAAAAAAP/sABFEdWNreQABAAQAAABkAAD/4QMvaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wLwA8P3hwYWNrZXQgYmVnaW49Iu+7vyIgaWQ9Ilc1TTBNcENlaGlIenJlU3pOVGN6a2M5ZCI/PiA8eDp4bXBtZXRhIHhtbG5zOng9ImFkb2JlOm5zOm1ldGEvIiB4OnhtcHRrPSJBZG9iZSBYTVAgQ29yZSA1LjYtYzA2NyA3OS4xNTc3NDcsIDIwMTUvMDMvMzAtMjM6NDA6NDIgICAgICAgICI+IDxyZGY6UkRGIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyI+IDxyZGY6RGVzY3JpcHRpb24gcmRmOmFib3V0PSIiIHhtbG5zOnhtcD0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wLyIgeG1sbnM6eG1wTU09Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9tbS8iIHhtbG5zOnN0UmVmPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VSZWYjIiB4bXA6Q3JlYXRvclRvb2w9IkFkb2JlIFBob3Rvc2hvcCBDQyAyMDE1IChXaW5kb3dzKSIgeG1wTU06SW5zdGFuY2VJRD0ieG1wLmlpZDozQzJENjc4MEE0MkQxMUU4QUNGMzhCMzlCNzg5Q0JFRiIgeG1wTU06RG9jdW1lbnRJRD0ieG1wLmRpZDozQzJENjc4MUE0MkQxMUU4QUNGMzhCMzlCNzg5Q0JFRiI+IDx4bXBNTTpEZXJpdmVkRnJvbSBzdFJlZjppbnN0YW5jZUlEPSJ4bXAuaWlkOjNDMkQ2NzdFQTQyRDExRThBQ0YzOEIzOUI3ODlDQkVGIiBzdFJlZjpkb2N1bWVudElEPSJ4bXAuZGlkOjNDMkQ2NzdGQTQyRDExRThBQ0YzOEIzOUI3ODlDQkVGIi8+IDwvcmRmOkRlc2NyaXB0aW9uPiA8L3JkZjpSREY+IDwveDp4bXBtZXRhPiA8P3hwYWNrZXQgZW5kPSJyIj8+/+4ADkFkb2JlAGTAAAAAAf/bAIQAAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQICAgICAgICAgICAwMDAwMDAwMDAwEBAQEBAQECAQECAgIBAgIDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMD/8AAEQgACAB4AwERAAIRAQMRAf/EAIIAAAEFAQAAAAAAAAAAAAAAAAAEBgcICQoBAAIDAQEBAAAAAAAAAAAAAAAIAwYHBQQJEAACAgIBAwMEAwAAAAAAAAABAgMEBQYRABIHIRMUMSIyCGFxQhEAAgECBQMCBQUAAAAAAAAAAQIDBAUAESExBkESB1FCYYEyUhOhInIjCP/aAAwDAQACEQMRAD8A7OfNv7LU9Z+Xq2gT18jsK99fIZ5fbsY7CP6q8NMHvhyGUjP1J5ghb0bvYMi7PwXxfNdOy7ciVo7boUi1DyjoW6pGfkzDbtGRKqeYv9DUvHvy8a4M6T34ZrLUjJoqc7FY91lmHU6xxnQ97dyrnndu3Mlbs38hasXb1yaSxat2pXns2J5WLSTTTSM0kkjseSSST0x8EENNCtPToscCKAqqAFUDYADQAYRCrrKq4VUlbXSPNWSuWd3Ys7sTmWZjmSSdyThL1LjzYdmm6Tse+5uDA6zj5L12Xh5pDzHUoVgwWS5fskFK1WLn1J5ZjwqhnIU8i93y2ceoWuF0kEcA0A3Z26Ki7sx9NhuSACRZuJ8Qv/Nrwlk47A01Y2rHZI0zyMkr7Ig9TqTkqhmIU6feIvCOueLKK2EEeX2qzCEyOfmiAaMMB7lLFRt3GlRB+p59yYjlzx2oiq8y53c+WT/jOcNoRs0iB39GkPub09q7KM8yfo74s8O2DxrRide2q5NImUtSy7Z7xwg5/jj9T9cm7nLtVZr6ouNgwdGDDV3Dc9f0bES5nYbq1a68pXgTiS7fsBe5atGt3K087/2EQfc7KoJHKu95t9jozWXBwsY2G7OftUdT+g3JA1x3uO8au/Kbitts8ReY6sx0SNfudvao+ZJ0UE5DGc3k/wAubB5JvFZ2bG69WlL47BQSlolI5CWr8gC/NvFT+RASMEhFHLFl25Py24cknyk/rt6n9kQOn8mPub47DYAa5uTwfx7aOF0vdEBNeHXKSdhr8VjGvYmfQHNt2JyAETdVTF/wdGDFoPD/AOv1zZ/i7HucU+O109k9PFnvgyGbT0ZJJD9stHGSD/XpLMv4dqlZOtO4hwCa59txvIaO3bqmzyDoT1VD6/Uw2yBDYw3yJ5cprH+SzcbZJrxqry6NHCeoHR5B6aqh+ruIKYvlRo08ZTr4/HVYKVGpEkFWpViSGvBCg4WOKKMKiKP4HW7QQQ00K09OqpAgyVVGQAHQAYVKqqqmtqHq6yR5aqRizOxJZidySdThV1LiDB0YMf/Z);
  }

  &:after {
    bottom: 0;
  }

  .word {
    vertical-align: middle;
    font-size: 16rpx;
    float: right;
  }

  .addicon {
    width: 44rpx;
    height: 44rpx;
    text-align: center;
    background-color: #ddd;
    border-radius: 100%;
  }

  .Sicon-addr-3:before {
    display: inline-block;
    font-size: 20rpx;
    color: $white;
    vertical-align: top;
    margin-top: 10rpx;
  }

  .box_flex {
    padding: 0 $padlr_normal;
    overflow: hidden;
  }

  .getgoodsadress {
    margin-top: 20rpx;
    word-break: break-all;
  }

  .name .getgoods {
    font-weight: bold;
    color: $gray-500;
  }

  .arrow-r {
    display: inline-block;
  }
}

/*兑换详情*/
.cor-blue {
  color: #2395ff;
}

.groupcodebox {
  padding: 0 $padlr_normal;
  background-color: $block-bg-white;

  .gitem {
    font-size: $h4-font-size;
    padding: 36rpx 0;
    color: $gray-400;
    align-items: center;

    &:not(:last-child) {
      border-bottom: 1rpx $border-gray-color solid;
    }
  }

  .state text {
    display: inline-block;
    margin-top: 10rpx;
  }

  .Sicon-code {
    font-size: 40rpx;
    margin-left: 26rpx;

    &:before {
      color: $gray-300;
    }
  }
}

.flm-detaillist {
  padding: 20rpx 0;
  background-color: $block-bg-white;

  .item {
    display: flex;
    padding: 14rpx 32rpx;

    .con {
      flex: 1;
      margin-left: 150rpx;
      text-align: right;
      word-break: break-all;
    }
  }
}

.sp-grp {
  background-color: $block-bg-white;

  button {
    background-color: transparent;
    -webkit-appearance: none;
  }

  .refsuc {
    display: block;
    position: relative;
    padding: 34rpx 32rpx;
    font-size: 28rpx;

    &:after {
      content: '';
      position: absolute;
      right: 15px;
      top: 50%;
      transform: translateY(-50%) rotate(-45deg);
      width: 8px;
      height: 8px;
      border-width: 1rpx;
      border-style: solid;
      border-color: transparent #c6cad3 #c6cad3 transparent;
    }
  }
}

.depop image {
  display: block;
  width: 320rpx;
  margin: 28rpx auto;
}

.flm-footer {
  position: fixed;
  padding: 20rpx 32rpx;
  padding-bottom: calc(20rpx + var(--safe-bottom));
  width: 100%;
  bottom: 0;
  left: 0;
  background-color: $block-bg-white;
  box-shadow: 0 -2px 0 0 #f4f4f4;

  button {
    flex: 1;
    border-radius: 48rpx;
    line-height: 80rpx;
    font-size: $h3-font-size;
  }

  .cancel {
    background-color: #f9f9f9;
    border: 1rpx #eee solid;
    color: $gray-500;
    margin-right: 32rpx;
  }

  .pay {
    background-image: $btn-bg;
    color: $white;
  }
}

/*兑换记录*/
.prokind {
  background-color: $block-bg-white;
  z-index: 11;
  position: fixed;
  left: 0;
  right: 0;
  border-bottom: 1rpx #eee solid;

  .inner {
    padding: 0 $padlr_normal;
    width: 80%;
    white-space: nowrap;

    &>view {
      display: inline-block;
      line-height: 88rpx;
      font-size: $h4-font-size;
      text-align: center;
      color: $gray-300;
      margin-right: 100rpx;
    }

    &>view.cur {
      color: $black;
    }

    &>view.cur:after {
      content: '';
      display: block;
      margin: 0 auto;
      height: 6rpx;
      width: 40rpx;
      border-radius: 8rpx;
      background-color: $theme-color;
    }
  }
}

.group-sitem {
  padding: 32rpx;
  margin-bottom: 16rpx;
  background-color: $block-bg-white;

  .pic image {
    width: 240rpx;
    height: 240rpx;
    border-radius: 10rpx;
  }

  .inner {
    position: relative;

    .pic {
      position: relative;
      margin-right: 32rpx;
    }

    .con {
      border-bottom: 1rpx $border-gray-color solid;
      position: relative;
      height: 240rpx;
    }
  }

  .state {
    font-size: $h5-font-size;
    padding-top: 22rpx;

    .kind {
      float: right;
      margin-top: 8rpx;
      color: $theme-color;
    }
  }

  .con {
    .prices {
      position: absolute;
      left: 0;
      right: 0;
      bottom: 10rpx;

      .vipicon {
        margin-top: 10rpx;
        margin-left: 10rpx;
      }
    }

    .tit {
      font-size: $h3-font-size;
      overflow: hidden;
      text-overflow: ellipsis;
      display: -webkit-box;
      -webkit-line-clamp: 2;
      -webkit-box-orient: vertical;
      text-align: justify;

      .kind {
        display: inline-block;
        vertical-align: top;
        margin-top: 4rpx;
        margin-left: 10rpx;
        color: $theme-color;
      }
    }
  }
}

/*收货地址*/
.goodsitepg {
  .magetop {
    display: block;
    background-color: $block-bg-white;
    padding: 32rpx;
    margin: 16rpx 0;
    color: $gray-500;

    .arrow-r {
      display: inline-block;
      margin-top: 4px;
    }
  }

  .additem {
    padding: 10px 0 20px;
    text-align: center;
    display: block;
  }
}

.addresslist .item {
  background-color: $block-bg-white;
  border-bottom: 1rpx $border-gray-color solid;
  padding: 32rpx 148rpx 32rpx 32rpx;
  position: relative;

  .tit {
    margin-bottom: 5px;

    .name {
      font-weight: bold;
    }
  }

  .Sicon-checker {
    display: none;
  }

  &.cur .Sicon-checker {
    display: block;
    position: absolute;
    right: 30rpx;
    top: 50%;
    margin-top: -30rpx;
  }

  .uiconfont:before {
    display: inline-block;
    vertical-align: top;
    color: $theme-color;
    margin-top: 1rpx;
    margin-right: 18rpx;
  }

  .addtext {
    line-height: 40rpx;
    word-break: break-all;
    .tag {
      color: $theme-color;
      background: rgba(245, 166, 35, 0.1);
      padding: 1rpx 9rpx;
      margin-right: 20rpx;
    }
  }
}

/*管理地址*/
.addresslist {
  .aitem {
    padding: 32rpx 0 0;

    .tit {
      padding: 0 $padlr_normal;
    }

    .addtext {
      padding: 0 32rpx 32rpx;
    }
  }

  .editbtns {
    border-top: 1rpx $border-gray-color solid;

    button {
      font-size: $h4-font-size;
      padding: 21rpx 0;
      flex: 1;
    }

    .del {
      color: $gray-300;
      position: relative;

      &:before {
        content: '';
        display: block;
        position: absolute;
        top: 50%;
        right: 0;
        transform: translate(0, -50%);
        width: 1rpx;
        height: 32rpx;
        background: #eee;
      }
    }

    .edit {
      color: $theme-color;
    }
  }
}

/*填写地址*/
.recordslist {
  background-color: $block-bg-white;

  .fitem {
    display: flex;
    padding: 38rpx 0;
    margin: 0 32rpx;
    border-bottom: 1rpx $border-gray-color solid;
    overflow: hidden;
    vertical-align: middle;
    font-size: $h3-font-size;

    .fname {
      display: inline-block;
      margin-top: 3px;
      width: 180rpx;
    }

    &:after {
      content: '';
      display: block;
      clear: both;
      zoom: 1;
      overflow: hidden;
    }

    &:last-child {
      border: none;
    }
  }

  .textareaBox {
    min-height: 36rpx;
    margin: 32rpx 0;

    .areabox {
      text-align: justify;
      border: 0;
      width: 100%;
      height: 75rpx;
    }
  }
}

.rinput {
  color: #444;
  background-color: transparent;
}

.rlink {
  position: relative;
  margin-top: 6rpx;

  .rinput {
    padding-right: 30rpx;
  }

  &:after {
    position: absolute;
    right: 8rpx;
    top: 28%;
    display: inline-block;
    content: '';
    width: 16rpx;
    height: 16rpx;
    border: #c6cad3 solid;
    border-width: 0 1rpx 1rpx 0;
    transform: rotate(-45deg);
  }
}

.setdefault {
  padding: 46rpx 32rpx;
  color: $gray-300;

  .Sicon-check {
    display: inline-block;
    margin-right: 20rpx;
    color: $white;
    vertical-align: top;
    width: 30rpx;
    height: 30rpx;
    line-height: 35rpx;
    border-radius: 50%;
    background-color: #fff;
    text-align: center;
  }

  &.cur .Sicon-check {
    background-color: $theme-color;
  }

  & text:before {
    display: inline-block;
    transform: scale(0.5);
  }
}
</style>
