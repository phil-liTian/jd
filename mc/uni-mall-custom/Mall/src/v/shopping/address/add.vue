<template>
  <view>
    <mc-head backdelta="1" homeurl="123" :title="pageTitle"></mc-head>
    <view class="recordslist" :style="wrapStyle">
      <!-- #ifdef MP-WEIXIN  -->
      <view class="alinkcolor wxlink" @tap="getWXAddress" v-if="isShowWxAddress"> <view class="uiconfont uicon-wxlogo"></view>导入微信地址 </view>
      <!-- #endif  -->
      <!-- #ifdef   MP-ALIPAY -->
      <view class="alinkcolor alilink" @tap="getWXAddress" v-if="isShowWxAddress"> <view class="uiconfont uicon-alipay"></view>导入支付宝地址 </view>
      <!-- #endif  -->
      <view class="item">
        <label>收货人</label>
        <input type="text" placeholder="名字" placeholder-class="place-holder" maxlength="30" @input="inputVal('userName', $event)" placeholder-style="font-weight:normal" :value="userName" />
      </view>
      <view class="item">
        <label>手机号码</label>
        <input type="number" placeholder="11位手机号" maxlength="11" placeholder-class="place-holder" @input="inputVal('mobile', $event)" placeholder-style="font-weight:normal" :value="mobile" />
      </view>
      <!-- <picker mode="region" bindchange="bindRegionChange" value="{{defaultRegion}}" custom-item="" > -->
      <view class="item item1" @tap="getSelecedData">
        <label>选择地区</label>
        <view class="box_flex">
          <view :class="address ? '' : 'place-holder'">{{ address ? address : '地区信息' }}</view>
          <view :class="'editfull ' + (isedit ? 'dis_none' : 'dis_block')">请先完善地区信息</view>
        </view>
        <view class="arrow-r"></view>
      </view>
      <!-- </picker> -->
      <view class="item additem">
        <label>详细地址</label>
        <textarea
          class="address-textarea"
          v-if="textareaFocus"
          placeholder="街道门牌信息"
          :value="inforaddress"
          disable-default-padding="true"
          @blur="toggleTextareaFocus"
          :focus="textareaFocus"
          placeholder-class="place-holder"
          maxlength="50"
          @input="inputVal('inforaddress', $event)"
          placeholder-style="font-weight:normal"
          auto-height
        ></textarea>
        <view v-else :class="'address-textarea ' + (inforaddress ? '' : 'place-holder')" @click.stop="toggleTextareaFocus">{{ inforaddress ? inforaddress : '街道门牌信息' }}</view>
      </view>
      <view class="item">
        <label>邮政编码</label>
        <input type="number" placeholder="邮政编码" maxlength="6" placeholder-class="place-holder" placeholder-style="font-weight:normal" @input="inputVal('postCode', $event)" :value="postCode" />
      </view>
    </view>
    <!--设置默认地址-->
    <view class="setdefault">
      <label>设为默认地址</label>
      <view :class="'track ' + (isFrequent ? '' : 'track-gray')" @tap="switchtap"><view :class="'indicator ' + (isFrequent ? 'switch-on' : 'switch-off')"></view></view>
    </view>

    <!--固底-->
    <view class="fixb_btn">
      <button class="btn1" v-if="pageTitle == '编辑收货地址'" @tap="deleteItem">删除</button>
      <button :class="'btn2 ' + btndisable" @tap="submitBtn">保存并使用</button>
    </view>
    <!-- 删除提示框 -->
    <mc-modal ref="mcModal"> </mc-modal>
    <mc-address-picker ref="addressPicker" :initAddress="defaultRegion" @getdata="getAreaData" @initFinish="defaultFinish"></mc-address-picker>
  </view>
</template>

<script>
  let regionData = []
  export default {
    data() {
      return {
        address: '',
        userName: '',
        mobile: '',
        inforaddress: '',
        postCode: '',
        //邮政编码
        regionCode: [],
        // [110000, 110100, 110102], //地区编码
        isFrequent: true,
        //默认值
        addrId: '',
        pageTitle: '',
        callbackUrl: '',
        userAddressListUrl: '',
        isShowWxAddress: true,
        btndisable: '',
        //弹框提示
        defaultRegion: {},
        textareaFocus: false,
        isedit: true,
        //是否显示完善信息提示
        pageType: 0, //0 订单确认页 1 发票地址选择
        invoiceData: '',
        initAddr: '',
        areaPicker: {
          _bottom: '',
          address: '',
        },
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      let addrId = options.id
      let pageTitle
      const wxAddress = options.wxAddress
      let callbackUrl = options.callbackUrl
      if (this.$common.isNullOrEmpty(callbackUrl)) {
        callbackUrl = ''
      } else {
        callbackUrl = '?callbackUrl=' + callbackUrl
      }
      if (this.$common.isNullOrEmpty(addrId)) {
        pageTitle = '新增收货地址'
        addrId = ''
        if (!this.$common.isNullOrEmpty(wxAddress)) {
          const res = wxAddress
          this.userName = res.userName
          this.mobile = res.mobile
          this.inforaddress = res.address
          this.postCode = res.zipcode
          this.isFrequent = res.isFrequent
          this.isShowWxAddress = false
          this.getRegionCodeFromName([res.provinceName, res.cityName, res.countyName, res.townName], (regioncodes) => {
            res.provinceName = regioncodes.length > 0 && regioncodes[0] ? res.provinceName : ''
            res.cityName = regioncodes.length > 1 && regioncodes[1] ? res.cityName : ''
            res.countyName = regioncodes.length > 2 && regioncodes[2] ? res.countyName : ''
            res.townName = regioncodes.length > 3 && regioncodes[3] ? res.townName : ''
            this.address = res.provinceName + res.cityName + res.countyName + (res.townName || '')
            this.defaultRegion = {
              City: res.cityName,
              CityCode: regioncodes[1],
              County: res.countyName,
              CountyCode: regioncodes[2],
              Town: res.townName || '',
              TownCode: regioncodes[3] || '',
              Provice: res.provinceName,
              ProvinceCode: regioncodes[0],
            }
            this.checkBtn()
            this.regionCode = regioncodes
          })
        } else {
          this.defaultRegion = {}
          this.btndisable = 'disabled'
        }
        if (!this.$common.isNullOrEmpty(options.isFrequent)) {
          var isFrequent
          if (options.isFrequent == 'false') {
            isFrequent = false
          }
          if (options.isFrequent == 'true') {
            isFrequent = true
          }
          this.isFrequent = isFrequent
        }
      } else {
        pageTitle = '编辑收货地址'
        this.addrId = addrId
        this.getdata()
      }
      this.addrId = addrId
      this.pageTitle = pageTitle
      if (!this.$common.isNullOrEmpty(this.pageTitle)) {
        this.$common.setNavigationBarTitle({
          title: this.pageTitle,
        })
      }
      this.pageType = this.$common.isNullOrEmpty(options.pageType) ? 0 : options.pageType
      this.userAddressListUrl = `/v/shopping/address/manage${callbackUrl}`
    },
    methods: {
      toggleTextareaFocus: function () {
        this.textareaFocus = !this.textareaFocus
      },
      defaultFinish(e) {
        this.isedit = e.detail.isFinish
      },
      getWXAddress() {
        uni.chooseAddress({
          success: (res) => {
            if (res != null) {
              this.userName = res.userName
              this.mobile = res.telNumber
              this.inforaddress = res.detailInfo
              this.postCode = res.postalCode
              this.getRegionCodeFromName([res.provinceName, res.cityName, res.countyName, res.townName], (regionCodes) => {
                res.provinceName = regionCodes.length > 0 && regionCodes[0] ? res.provinceName : ''
                res.cityName = regionCodes.length > 1 && regionCodes[1] ? res.cityName : ''
                res.countyName = regionCodes.length > 2 && regionCodes[2] ? res.countyName : ''
                res.townName = regionCodes.length > 3 && regionCodes[3] ? res.townName : ''
                this.defaultRegion = {
                  City: res.cityName,
                  CityCode: regionCodes[1],
                  County: res.countyName,
                  CountyCode: regionCodes[2],
                  Town: res.townName || '',
                  TownCode: regionCodes[3] || '',
                  Provice: res.provinceName,
                  ProvinceCode: regionCodes[0],
                }
                this.address = res.provinceName + res.cityName + res.countyName + (res.townName || '')
                this.regionCode = regionCodes
                this.checkBtn()
              })
            }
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
      //
      inputVal: function (obkey, e) {
        this[obkey] = e.detail.value
        this.checkBtn()
      },
      checkBtn: function () {
        if (this.$common.isNullOrEmpty(this.userName) || this.$common.isNullOrEmpty(this.mobile) || this.$common.isNullOrEmpty(this.inforaddress) || this.$common.isNullOrEmpty(this.address) || this.$common.isNullOrEmpty(this.postCode)) {
          this.btndisable = 'disabled'
        } else {
          this.btndisable = ''
        }
      },
      async submitBtn() {
        if (this.$common.isNullOrEmpty(this.userName)) {
          this.$common.showToast('请填写收货人')
          return false
        }
        if (!this.$common.isMobile(this.mobile)) {
          this.$common.showToast('请填写正确的手机号')
          return false
        }
        if (this.$common.isNullOrEmpty(this.address)) {
          this.$common.showToast('请选择省市区')
          return false
        }
        if (this.$common.isNullOrEmpty(this.inforaddress) || !this.isedit) {
          this.$common.showToast('请先完善地区信息')
          return false
        }
        if (this.$common.isNullOrEmpty(this.postCode)) {
          this.$common.showToast('请填写邮编')
          return false
        }
        const data = {
          id: this.addrId,
          userName: this.userName,
          mobile: this.mobile,
          zipcode: this.postCode,
          provinceId: this.regionCode[0] || 0,
          cityId: this.regionCode[1] || 0,
          districtId: this.regionCode[2] || 0,
          townId: this.regionCode[3] || 0,
          address: this.inforaddress,
          isFrequent: this.isFrequent,
        }

        if (this.addrId > 0) {
          const res = await this.$axios({ url: `api/shopping/UserInfo/UpdateById?_mid=${this.$store.getters.mid}&postData=${JSON.stringify(data)}`, data: {} })
          if (res?.m === 1) {
            this.$common.showToast('修改成功')
            if (getCurrentPages().length > 2) {
              const pages = getCurrentPages()[getCurrentPages().length - 3]
              if (this.pageType == 0) {
                pages.$vm.addrId = this.addrId
                pages.$vm.getdata()
              } else if (this.pageType == 1) {
                pages.$vm.invoiceData.AddrId = this.addrId
                pages.$vm.invoiceData.Mobile = this.mobile
                pages.$vm.invoiceData.UserName = this.userName
                pages.$vm.invoiceData.Address = this.address + this.inforaddress
                pages.$vm.getdata()
                pages.$vm.checkBtn()
              }
            }
            setTimeout(() => {
              uni.navigateBack({
                deltal: 2,
              })
            }, 1500)
          } else {
            this.$common.showToast(res?.e || '修改失败请重试！')
          }
        } else {
          const url = `api/shopping/UserInfo/AddUserAddress?_mid=${this.$store.getters.mid}&id=0&userName=${this.userName}
                      &mobile=${this.mobile}&zipcode=${this.postCode}&provinceId=${this.regionCode[0]}&cityId=${this.regionCode[1]}&districtId=${this.regionCode[2]}
                      &townId=${this.regionCode[3]}&address=${this.inforaddress}&isFrequent=${this.isFrequent}`
          const res = await this.$axios({ url: url, data: {} })
          if (res?.m === 1) {
            this.$common.showToast('保存成功')
            if (getCurrentPages().length > 2) {
              const pages = getCurrentPages()[getCurrentPages().length - 3]
              if (this.pageType == 0) {
                pages.$vm.addrId = res.d
                pages.$vm.getdata()
              } else if (this.pageType == 1) {
                pages.$vm.invoiceData.AddrId = res.d
                pages.$vm.invoiceData.Mobile = this.mobile
                pages.$vm.invoiceData.UserName = this.userName
                pages.$vm.invoiceData.Address = this.address + this.inforaddress
                pages.$vm.getdata()
                pages.$vm.checkBtn()
              }
            }
            setTimeout(() => {
              uni.navigateBack({
                deltal: 2,
              })
            }, 1800)
          } else {
            this.$common.showToast('省市区信息有误，请重新选择！')
          }
        }
      },
      tempHandleAddr: function (addr) {
        if (addr.Province === '北京') {
          addr.Province = '北京市'
        }
        if (addr.Province === '天津') {
          addr.Province = '天津市'
        }
        if (addr.Province === '上海') {
          addr.Province = '上海市'
        }
        if (addr.Province === '重庆') {
          addr.Province = '重庆市'
        }
        return addr
      },
      //根据地质id获取用户相关消息
      async getdata() {
        uni.showLoading({
          title: '',
        })
        const res = await this.$axios({ url: `api/shopping/UserInfo/GetByUidAndId?_mid=${this.$store.getters.mid}&addrId=${this.addrId}`, data: {} })
        if (res.m === 1 && res?.d) {
          uni.hideLoading()
          let addr = res.d.addr //这边临时处理省级数据
          addr = this.tempHandleAddr(addr)
          const regionCode = []
          regionCode.push(addr.ProvinceID)
          regionCode.push(addr.CityID)
          regionCode.push(addr.DistrictID)
          regionCode.push(addr.TownID)
          this.isFrequent = addr.IsFrequent
          this.userName = addr.UserName
          this.mobile = addr.Mobile
          this.inforaddress = addr.Address
          this.postCode = addr.ZipCode
          this.regionCode = regionCode
          this.address = addr.Province + addr.City + addr.District + (addr.Town || '')
          this.defaultRegion = {
            City: addr.City,
            CityCode: regionCode[1],
            County: addr.District,
            CountyCode: regionCode[2],
            Town: addr.Town || '',
            TownCode: regionCode[3] || '',
            Provice: addr.Province,
            ProvinceCode: regionCode[0],
          }
        } else {
          uni.hideLoading()
          this.$common.goRoutePage({ url: this.userAddressListUrl })
        }
      },
      //开关
      switchtap: function () {
        this.isFrequent = !this.isFrequent
      },
      /**
       * 点击选择地区
       */
      getSelecedData: function () {
        this.$refs.addressPicker.show()
      },
      getAreaData: function (e) {
        const region = e.detail.areaData
        const address = region.Provice + region.City + region.County + region.Town
        this.address = address
        this.isedit = true
        this.regionCode = [region.ProvinceCode, region.CityCode, region.CountyCode, region.TownCode]
        this.checkBtn()
      },
      async getRegionData(callback) {
        if (regionData.length < 1) {
          const res = await this.$axios({ url: `api/home/Region/GetListV2?_mid=${this.$store.getters.mid}`, data: {} })
          if (res.m === 1 && res?.d) {
            regionData = res.d
            callback(regionData)
          } else {
            this.$common.showToast(res?.e || '网络异常,请重试')
          }
        } else {
          callback(regionData)
        }
      },
      //通过区划名称获取
      getRegionCodeFromName(names, callback) {
        const result = []
        this.getRegionData((data) => {
          for (var province in data) {
            if (data[province].name.substring(0, 2) == names[0].substring(0, 2)) {
              result.push(data[province].code)
              for (var city in data[province].sub) {
                if (data[province].sub[city].name.substring(0, 2) == names[1].substring(0, 2)) {
                  result.push(data[province].sub[city].code)
                  for (var region in data[province].sub[city].sub) {
                    if (data[province].sub[city].sub[region].name.substring(0, 2) == names[2].substring(0, 2)) {
                      result.push(data[province].sub[city].sub[region].code)
                      for (var town in data[province].sub[city].sub[region].sub) {
                        if (data[province].sub[city].sub[region].sub[town].name.substring(0, 2) == names[2].substring(0, 2)) {
                          result.push(data[province].sub[city].sub[region].sub[town].code)
                        }
                      }
                    }
                  }
                }
              }
            }
          }
          callback(result)
        })
      },

      bindRegionChange(e) {
        const region = e.detail.value
        this.address = region[0] + region[1] + region[2] + region[3]
        this.postCode = e.detail.postcode
        this.regionCode = e.detail.code
        this.checkBtn()
      },
      /**
       * 点击地址选择框的确定按钮
       */
      cfmbtap: function () {
        this.initAddr = this.areaPicker.address
        this['areaPicker._bottom'] = '-100%'
      },
      /**
       * 点击地址选择框的取消按钮
       */
      canceltap: function () {
        this['areaPicker._bottom'] = '-100%'
        this['areaPicker.address'] = this.initAddr
      },
      //删除
      deleteItem: function () {
        if (parseInt(this.addrId) < 1) {
          this.$common.showToast('数据出错，请重试')
        } else {
          this.$showModal({
            name: 'mcModal',
            title: '确定删除该地址',
            cancelText: '再想想',
            confirmText: '确定删除',
            success: (res1) => {
              if (res1.confirm) {
                this.handleModal()
              }
            },
          })
        }
      },
      //删除弹框
      async handleModal(e) {
        const res = await this.$axios({ url: `api/shopping/userinfo/DeleteById?_mid=${this.$store.getters.mid}&addrId=${this.addrId}`, data: {} })
        if (res.m === 1) {
          if (this.$common.getCookie('shoppingAddressID') == this.itemID) {
            this.$common.removeCookie('shoppingAddressID')
          }
          this.$common.showToast('删除成功')
          if (getCurrentPages().length > 2) {
            const pages = getCurrentPages()[getCurrentPages().length - 3]
            if (this.pageType == 0) {
              pages.$vm.addrId = this.addrId
              pages.$vm.getdata()
            } else if (this.pageType == 1) {
              if (pages.$vm.invoiceData.AddrId == this.addrId) {
                pages.$vm.invoiceData.Mobile = ''
                pages.$vm.invoiceData.UserName = ''
                pages.$vm.invoiceData.Address = ''
                pages.$vm.invoiceData.AddrId = 0
                pages.$vm.checkBtn()
              }
            }
          }
          setTimeout(() => {
            uni.navigateBack({
              deltal: 1,
            })
          }, 1800)
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .recordslist {
    padding: 0 32rpx;
    background: #fff;
    .item {
      padding: 40rpx 0;
      border-bottom: 1rpx $border-gray-color solid;
      display: flex;
      align-items: center;
      font-size: 32rpx;
      position: relative;
      &.item1 {
        align-items: flex-start;
      }
      .arrow-r {
        position: absolute;
        top: 50%;
        right: 5rpx;
        width: 16rpx;
        height: 16rpx;
        transform: rotate(45deg) translate(0, -50%);
      }
      label {
        margin-right: 40rpx;
        width: 128rpx;
        vertical-align: middle;
        white-space: nowrap;
      }
      input {
        font-weight: bold;
        flex: 1;
      }
      .editfull {
        color: $redtip-color;
        font-weight: bold;
        background: rgba(247, 106, 73, 0.12);
        border-radius: 8rpx;
        padding: 10rpx 16rpx;
        display: flex;
        width: 224rpx;
        margin-top: 12rpx;
        font-size: 24rpx;
      }
    }
    .additem {
      .address-textarea {
        word-break: break-all;
        flex: 1;
      }
    }
  }
  .setdefault {
    background: #fff;
    margin-top: 16rpx;
    padding: 25rpx 32rpx;
    font-size: 32rpx;
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
  .track {
    display: inline-block;
    position: relative;
    width: 102rpx;
    height: 60rpx;
    border-radius: 40px;
    background-image: $btn-bg;
  }
  .track-gray {
    background-image: none;
    background: #ccc;
  }
  .switch-on,
  .switch-off {
    background-color: #fff;
    width: 56rpx;
    height: 56rpx;
    border-radius: 100%;
    position: absolute;
    top: 3rpx;
    transition: left 0.3s ease;
    box-shadow: 0 1rpx 1rpx 1rpx rgba(0, 0, 0, 0.3);
  }
  .switch-on {
    left: 45rpx;
  }
  .switch-off {
    left: 2rpx;
  }
  .alinkcolor {
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 32px;
    font-size: 28rpx;
    text-align: center;
    margin: 16rpx 0;
    padding: 18rpx 0;
    .uiconfont {
      font-size: 36rpx;
      margin-right: 8rpx;
    }
  }
  .wxlink {
    border: 1px solid #07c160;
    color: #07c160;
  }
  .alilink {
    border: 1px solid #027aff;
    color: #027aff;
  }
  .addboxes {
    position: fixed;
    bottom: 0;
    width: 100%;
    background-color: #fff;
    padding: 16rpx 32rpx;
    button {
      border-radius: 44rpx;
      padding: 21rpx 30rpx 22rpx;
      color: #444;
      margin: 0;
      font-size: 32rpx;
    }
    .allbtn {
      background-image: $btn-bg;
      color: #fff;
    }
  }
</style>
