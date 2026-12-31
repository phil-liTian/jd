<template>
  <view>
    <mc-head title="填写地址"></mc-head>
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
      <view :class="'setdefault ' + (!isDefaultAddress ? '' : 'cur')" @tap="changeIsDefault" v-if="isDefaultShow"> <text class="uiconfont uicon-duihao Sicon-check"></text>设为默认地址</view>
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
        isShow: false,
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
    onLoad: function (options) {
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
          this.initAddr = ''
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
            this.initAddr = res.d.ProvincialAreas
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
          uni.showLoading({
            title: '上传图片中',
            mask: true,
          })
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
          const res = await this.$axios({
            url: 'api/user/user/RegisterShippingAddress',
            data: infoData,
          })
          if (res.m === 1) {
            uni.hideLoading()
            this.processing = false
            if (!this.$common.isNullOrEmpty(this.options.id)) {
              const id = this.options.id
              var address = this.$common.getCookie('_SelShippingAddress')

              if (!this.$common.isNullOrEmpty(address)) {
                var addressobj = JSON.parse(address)

                if (addressobj != null && addressobj.ID === id) {
                  // 清掉cookie
                  uni.removeStorage({
                    key: '_SelShippingAddress',
                    success(res) {
                      console.log(res.data)
                    },
                  })
                }
              }
            }
            uni.navigateBack({
              delta: 1,
            })
          } else {
            this.processing = false
            this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
          }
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
  @import '../assets/css/_gift.scss';
  page {
    background-color: #f4f4f4;
    overflow: hidden;
  }
</style>
