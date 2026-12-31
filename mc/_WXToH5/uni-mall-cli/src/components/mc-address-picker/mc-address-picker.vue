<template>
  <!--components/mc-address-picker/mc-address-picker.wxml-->
  <view v-if="isShow">
    <view class="address-mask" v-if="isVisible" catchtouchmove="preventTouchMove" @click="hide"></view>

    <view :class="'address-picker-modal ' + (isVisible ? 'in' : '')" catchtouchmove="preventTouchMove">
      <view class="address-picker-header">
        <view class="title">请选择所在地区</view>
        <view class="closebtn" @click="hide"></view>
      </view>
      <view class="address-picker-body">
        <scroll-view scroll-x class="address-nav">
          <view :class="'address-nav-item ' + (selectedEle == 'provinceData' ? 'address-nav-item--selected' : '') + ' ' + (areaData.Provice ? 'address-nav-item--nobold' : '')" data-type="province" @click="handlePicker">{{
            areaData.Provice ? areaData.Provice : '请选择'
          }}</view>
          <view v-if="areaData.Provice" :class="'address-nav-item ' + (selectedEle == 'cityData' ? 'address-nav-item--selected' : '') + ' ' + (areaData.City ? 'address-nav-item--nobold' : '')" data-type="city" @click="handlePicker">{{
            areaData.City ? areaData.City : '请选择'
          }}</view>
          <view
            v-if="areaData.City"
            :class="'address-nav-item ' + (selectedEle == 'countyData' ? 'address-nav-item--selected' : '') + ' ' + (areaData.County && !hideLastCol ? 'address-nav-item--nobold' : '')"
            data-type="county"
            @click="handlePicker"
            >{{ areaData.County && !hideLastCol ? areaData.County : '请选择' }}</view
          >
          <view
            v-if="areaData.County && !hideLastCol"
            :class="'address-nav-item ' + (selectedEle == 'townData' ? 'address-nav-item--selected' : '') + ' ' + (areaData.Town && !hideLastCol ? 'address-nav-item--nobold' : '')"
            data-type="town"
            @click="handlePicker"
            >{{ areaData.Town && !hideLastCol ? areaData.Town : '请选择' }}</view
          >
        </scroll-view>

        <scroll-view scroll-y class="address-col" :scroll-top="scrollTop">
          <block v-if="selectedEle == 'provinceData'">
            <view v-for="(item, index) in provinceData" :key="index" class="address-col-item" :data-idx="index" data-type="province" @click="handleSelect">
              <view class="col-item-name">{{ item.Name }}</view
              ><view :class="'uiconfont iconduihao ' + (item.selected ? 'iconduihao--checked' : '')"></view>
            </view>
          </block>
          <block v-if="selectedEle == 'cityData'">
            <view v-for="(item, index) in cityData" :key="index" class="address-col-item" :data-idx="index" data-type="city" @click="handleSelect">
              <view class="col-item-name">{{ item.Name }}</view
              ><view :class="'uiconfont iconduihao ' + (item.selected ? 'iconduihao--checked' : '')"></view>
            </view>
          </block>
          <block v-if="selectedEle == 'countyData'">
            <view v-for="(item, index) in countyData" :key="index" class="address-col-item" :data-idx="index" data-type="county" @click="handleSelect">
              <view class="col-item-name">{{ item.Name }}</view
              ><view :class="'uiconfont iconduihao ' + (item.selected ? 'iconduihao--checked' : '')"></view>
            </view>
          </block>
          <block v-if="selectedEle == 'townData'">
            <view v-for="(item, index) in townData" :key="index" class="address-col-item" :data-idx="index" data-type="town" @click="handleSelect">
              <view class="col-item-name">{{ item.Name }}</view
              ><view :class="'uiconfont iconduihao ' + (item.selected ? 'iconduihao--checked' : '')"></view>
            </view>
          </block>
        </scroll-view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        scrollTop: 0,
        isShow: false,
        isVisible: false,
        selectedEle: '',
        hideLastCol: false,
        areaData: {
          Provice: '',
          City: '',
          County: '',
          town: '',
          ProvinceCode: '',
          CityCode: '',
          CountyCode: '',
          townCode: '',
          Town: '',
          TownCode: '',
        },
        provinceData: [],
        //省
        cityData: [],
        //市
        countyData: [],
        //区
        townData: [],
        //镇
        curIndex: 0, //当前选中项
        dataName: '',
      }
    },

    components: {},
    props: {
      initAddress: {
        type: Object,
        default: () => {},
      },
    },
    watch: {
      initAddress: {
        handler: function (newVal, oldVal) {
          if (Object.keys(newVal).length) {
            this.areaData = newVal
            this.hideLastCol = false
            this.initAddressf()
          }
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      hide: function () {
        this.isVisible = false
        this.scrollTop = ''
        setTimeout(() => {
          this.isShow = false
        }, 300)
      },
      show: function () {
        this.initAddressData()
        this.isShow = true
        this.scrollTop = this.curIndex * 40
        this.isVisible = true
      },
      preventTouchMove: function () {
        return false
      },
      initAddressf: function () {
        this.initAddressData((res) => {
          res = {
            dataArr: res || [],
          }
          const nowR = res.dataArr.filter((item) => item.selected)
          const nowItem = res.dataArr
          const isFinish = (nowItem.length > 0 && nowR.length > 0) || nowItem.length == 0
          this.hideLastCol = isFinish && this.selectedEle != 'townData'
          this.$emit('initFinish', {
            detail: {
              isFinish: isFinish,
            },
          })
        })
      },
      //切换nav时获取数据
      handlePicker: function (e) {
        const type = e.currentTarget.dataset.type
        if (type == 'province') {
          this.getRegionData(0, 'provinceData', this.areaData.ProvinceCode)
        } else if (type == 'city') {
          this.getRegionData(this.areaData.ProvinceCode, 'cityData', this.areaData.CityCode)
        } else if (type == 'county') {
          this.getRegionData(this.areaData.CityCode, 'countyData', this.areaData.CountyCode)
        } else if (type == 'town') {
          this.getRegionData(this.areaData.CountyCode, 'townData', this.areaData.TownCode)
        }
      },
      handleSelect: function (e) {
        const dataset = e.currentTarget.dataset
        const i = dataset.idx
        const type = dataset.type
        if (type == 'province') {
          const Name = this.provinceData[i].Name
          const ID = this.provinceData[i].ID
          this.provinceData.forEach((item, index) => {
            if (item.selected) {
              this.provinceData[index].selected = false
            }
          })
          this.cityData = []
          this.areaData.Provice = Name
          this.areaData.ProvinceCode = ID
          this.areaData.City = ''
          this.areaData.CityCode = ''
          this.areaData.County = ''
          this.areaData.CountyCode = ''
          this.areaData.Town = ''
          this.areaData.TownCode = ''
          this.provinceData[i].selected = true
          this.getRegionData(ID, 'cityData', this.areaData.CityCode)
        } else if (type == 'city') {
          //选择当前列某一项时加select状态
          const Name = this.cityData[i].Name
          const ID = this.cityData[i].ID
          this.cityData.forEach((item, index) => {
            if (item.selected) {
              this.cityData[index].selected = false
            }
          })
          this.countyData = []
          this.areaData.CityCode = ID
          this.areaData.County = ''
          this.areaData.CountyCode = ''
          this.areaData.Town = ''
          this.areaData.TownCode = ''
          this.cityData[i].selected = true
          //获取当前选中项的子列数据并展示
          this.getRegionData(ID, 'countyData', this.areaData.CountyCode, (data) => {
            if (!data.length) {
              this.hideLastCol = true
              this.areaData.City = Name
              this.hide()
              this.$emit('getdata', {
                detail: {
                  areaData: this.areaData,
                },
              })
            } else {
              this.hideLastCol = false
              this.areaData.City = Name
            }
          })
        } else if (type == 'county') {
          const Name = this.countyData[i].Name
          const ID = this.countyData[i].ID
          this.countyData.forEach((item, index) => {
            if (item.selected) {
              this.countyData[index].selected = false
            }
          })
          this.areaData.CountyCode = ID
          this.areaData.Town = ''
          this.areaData.TownCode = ''
          this.countyData[i].selected = true
          this.getRegionData(ID, 'townData', this.areaData.TownCode, (data) => {
            if (!data.length) {
              this.hideLastCol = true
              this.areaData.County = Name
              this.hide()
              this.$emit('getdata', {
                detail: {
                  areaData: this.areaData,
                },
              })
            } else {
              this.hideLastCol = false
              this.areaData.County = Name
            }
          })
        } else if (type == 'town') {
          const Name = this.townData[i].Name
          const ID = this.townData[i].ID
          this.townData.forEach((item, index) => {
            if (item.selected) {
              this.townData[index].selected = false
            }
          })
          this.areaData.Town = Name
          this.areaData.TownCode = ID
          this.townData[i].selected = true
          this.hide()
          this.$emit('getdata', {
            detail: {
              areaData: this.areaData,
            },
          })
        }
      },
      async getRegionData(parentID, dataName, childrenID, callback, isInit) {
        isInit = isInit || false
        const res = await this.$axios({ url: `api/shopping/Region/GetChildren?parentID=${parentID}`, data: {} })
        if (!this.$common.isNullOrEmpty(res.d.r)) {
          this.curIndex = 0
          res.d.r.forEach((item, index) => {
            if (item.ID == childrenID) {
              item.selected = true
              this.curIndex = index
            } else {
              item.selected = false
            }
          })
          this.selectedEle = dataName
          this[dataName] = res.d.r
          this.scrollTop = this.curIndex * 40
        } else if (isInit && dataName == 'townData') {
          this.getRegionData(this.areaData.CityCode, 'countyData', this.areaData.CountyCode, callback)
          return
        }
        if (typeof callback == 'function') {
          callback(res.d.r || [])
        }
      },
      async getFinishResult(parentID, dataName, childrenID, callback) {
        var that = this
        const res = await this.$axios({ url: `api/shopping/Region/GetChildren?parentID=${parentID}`, data: {} })
        if (!this.$common.isNullOrEmpty(res.d.r)) {
          res.d.r.forEach((item) => {
            if (item.ID == childrenID) {
              item.selected = true
              that.curIndex = index
            } else {
              item.selected = false
            }
          })
        }

        if (typeof callback == 'function') {
          callback({
            dataArr: res.d.r || [],
          })
        }
      },
      initAddressData: function (callback) {
        let code, beforeCode, name
        if (this.areaData.Town) {
          beforeCode = this.areaData.CountyCode
          code = this.areaData.TownCode
          name = 'townData'
        } else if (this.areaData.County) {
          if (this.areaData.City == this.areaData.County) {
            beforeCode = this.areaData.CityCode
            code = this.areaData.CountyCode
            name = 'countyData'
            this.hideLastCol = true
          } else {
            beforeCode = this.areaData.CountyCode
            code = this.areaData.TownCode
            name = 'townData'
          }
        } else if (this.areaData.City) {
          if (this.areaData.Province == this.areaData.City) {
            beforeCode = this.areaData.ProvinceCode
            code = this.areaData.CityCode
            name = 'cityData'
            this.hideLastCol = true
          } else {
            beforeCode = this.areaData.CityCode
            code = this.areaData.CountyCode
            name = 'countyData'
          }
        } else if (this.areaData.ProvinceCode) {
          beforeCode = this.areaData.ProvinceCode
          code = this.areaData.CityCode
          name = 'cityData'
        } else {
          beforeCode = 0
          code = this.areaData.ProvinceCode
          name = 'provinceData'
        }

        this.getRegionData(beforeCode, name, code, callback, true)
      },
    },
  }
</script>
<style lang="scss" scoped>
  .address-mask {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 99;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);
  }

  .address-picker-modal {
    position: fixed;
    z-index: 100;
    left: 0;
    bottom: 0;
    width: 100%;
    transform: translate3d(0, 100%, 0);
    transition: transform 0.3s ease-out;
    &.in {
      transform: translate3d(0, 0, 0);
      transition: transform 0.3s ease-in-out;
    }
    .address-picker-header {
      position: relative;
      height: 96rpx;
      line-height: 96rpx;
      text-align: center;
      border-radius: 24rpx 24rpx 0 0;
      font-size: 32rpx;
      background: #fff;
      .title {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        padding: 0 96rpx;
      }
      .closebtn {
        position: absolute;
        top: 0;
        right: 0;
        width: 96rpx;
        height: 96rpx;
        color: #ccc;
        &::before,
        &::after {
          content: '';
          position: absolute;
          top: 50%;
          left: 50%;
          width: 2rpx;
          height: 36rpx;
          margin-left: -1rpx;
          margin-top: -18rpx;
          background: #ccc;
        }
        &::before {
          transform: rotate(-45deg);
        }
        &::after {
          transform: rotate(45deg);
        }
      }
    }
    .address-picker-body {
      padding-top: 38rpx;
      background: #fff;
    }
    .address-nav {
      padding: 0 42rpx;
      margin-bottom: 26rpx;
      max-width: 100%;
      -webkit-overflow-scrolling: touch;
      white-space: nowrap;
      &::-webkit-scrollbar {
        display: none;
      }
      .address-nav-item {
        display: inline-block;
        position: relative;
        padding: 18rpx 0;
        margin-right: 80rpx;
        font-size: 28rpx;
        font-weight: bold;
        &--nobold {
          font-weight: normal;
        }
        &--selected {
          &::after {
            content: '';
            position: absolute;
            left: 50%;
            bottom: 0;
            transform: translateX(-50%);
            background: $theme-color;
            width: 40rpx;
            height: 6rpx;
            border-radius: 4px;
            border-radius: 4px;
          }
        }
      }
    }
    .address-col {
      height: 45vh;
      -webkit-overflow-scrolling: touch;
      &::-webkit-scrollbar {
        display: none;
      }
      .address-col-item {
        display: flex;
        align-items: center;
        padding: 24rpx 48rpx;
      }
      .col-item-name {
        max-width: 95%;
        min-width: 0;
        margin-right: 20rpx;
        text-overflow: ellipsis;
        white-space: nowrap;
        overflow: hidden;
        font-size: 26rpx;
      }
      .iconduihao {
        font-size: 30rpx;
        color: transparent;
        &--checked {
          color: $theme-color;
        }
      }
    }
  }
</style>
