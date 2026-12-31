<template>
  <view>
    <!--components/mc-provinces-picker/mc-provinces-picker.wxml-->
    <view class="picker-mask" :hidden="proisHidden" @touchmove.stop.prevent="preventTouchMove" @tap="procancelTap"></view>
    <view :class="'picker-modal ' + (!proisHidden ? 'in' : '')">
      <view class="picker-header">
        <text class="btn cancel-btn" @tap="procancelTap">取消</text>
        <text class="btn confirm-btn" @tap="proconfirmTap">确定</text>
      </view>
      <picker-view class="picker-view" indicator-style="height: 50px;" :value="proareaPicker.value" @change="probindChange">
        <picker-view-column v-if="proareaPicker.provinceData">
          <view v-for="(item, index) in proareaPicker.provinceData" :key="index" class="picker-view-column--item" :style="pickStyle">{{ item.name }}</view>
        </picker-view-column>
        <picker-view-column v-if="proareaPicker.cityData">
          <view v-for="(item, index) in proareaPicker.cityData" :key="index" class="picker-view-column--item" :style="pickStyle">{{ item.name }}</view>
        </picker-view-column>
        <picker-view-column v-if="!hideDistrict && proareaPicker.districtData">
          <view v-for="(item, index) in proareaPicker.districtData" :key="index" class="picker-view-column--item" :style="pickStyle">{{ item.name }}</view>
        </picker-view-column>
      </picker-view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        prodefaultCode: '',
        proisHidden: true,
        prohideDistrict: false,
        pickStyle: `height: 50px; line-height: 50px`,
        proareaPicker: {
          areaData: [],
          //省市区接口数据
          provinceData: [],
          //省
          cityData: [],
          //市
          districtData: [],
          //区
          value: [],
          //选择的索引值
          selected: [],
          // 地址Array值
          address: '', // 地址String值(省 市 区)
        },
      }
    },

    components: {},
    props: {
      paramAtoB: {
        type: String,
        default: 'default value',
      },
      multiDropdownData: {
        type: Array,
        default: () => [],
      },
      getMultiDropdownPicker: {
        type: Array,
        default: () => [],
      },
      //是否隐藏区
      hideDistrict: {
        type: Boolean,
        default: false,
      },
      defaultValue: {
        type: String,
        default: '',
      },
    },
    watch: {
      multiDropdownData: {
        handler: function (val) {
          this.proareaPicker.areaData = val
          this.proinitPicker()
        },
        immediate: true,
        deep: true,
      },
      getMultiDropdownPicker: {
        handler: function (val) {},
        immediate: true,
        deep: true,
      },
      hideDistrict: {
        handler: function (val) {
          this.prohideDistrict = val
        },
        immediate: true,
      },
      defaultValue: {
        handler: function (val) {
          this.prodefaultCode = val
        },
        immediate: true,
      },
    },

    mounted() {
      // this.progetData();
    },

    methods: {
      showMultiDropDown() {
        this.proisHidden = false
      },

      //禁止页面滚动
      prostopPageScroll() {
        return
      },

      //确认
      proconfirmTap() {
        this.proisHidden = true
        this.$emit('multiDropdownPicker', {
          detail: {
            address: this.proareaPicker.address,
            codes: this.proareaPicker.codes,
            selected: this.proareaPicker.selected, // 'isHidden': this.proisHidden
          },
        })
      },

      //取消
      procancelTap() {
        this.proisHidden = true
        this.$emit('cancelAreaPicker', {
          // detail: {
          //   address: '',
          //   selected: this.proareaPicker.selected, // 'isHidden': this.proisHidden
          // },
        })
      },
      //获取选择的省市区（预留方法）
      progetSelectedData() {
        return this.proareaPicker.selected
      },

      //格式化省市区数据
      proformatData(data) {
        var resultData = data.map(function (item, index, input) {
          return {
            code: item.code,
            name: item.name,
          }
        })
        return resultData
      },

      //滑动事件
      probindChange(e) {
        const cv = e.detail.value
        const i = cv[0]
        const j = cv[1]
        const k = cv[2]
        const hideDistrict = this.prohideDistrict
        const { value, provinceData, areaData } = this.proareaPicker
        const provinceCondition = hideDistrict ? value[0] !== i && value[1] === j : value[0] !== i && value[1] === j && value[2] === k
        const cityCondition = hideDistrict ? value[0] === i && value[1] !== j : value[0] === i && value[1] !== j && value[2] === k
        const districtCondition = hideDistrict ? false : value[0] === i && value[1] === j && value[2] !== k

        if (provinceCondition) {
          // 滑动省份
          const cityData = this.proformatData(areaData[i].sub)

          const firstCity = areaData[i].sub[0]
          this.proareaPicker.cityData = cityData
          const districtData = firstCity.sub ? this.proformatData(firstCity.sub) : ''
          if (districtData && districtData.length > 0) {
            this.proareaPicker.districtData = districtData
            this.proareaPicker.value = [i, 0, 0]
            this.proareaPicker.address = provinceData[i].name + ' ' + firstCity.name + (hideDistrict ? '' : ' ' + districtData[0].name)
            this.proareaPicker.codes = provinceData[i].code + ' ' + firstCity.code + (hideDistrict ? '' : ' ' + districtData[0].code)
            this.proareaPicker.selected = hideDistrict ? [provinceData[i], firstCity] : [provinceData[i], firstCity, districtData[0]]
          } else {
            this.proareaPicker.districtData = []
            this.proareaPicker.value = [i, 0, 0]
            this.proareaPicker.address = provinceData[i].name + ' ' + firstCity.name
            this.proareaPicker.codes = provinceData[i].code + ' ' + firstCity.code
            this.proareaPicker.selected = [provinceData[i], firstCity]
          }
        } else if (cityCondition) {
          // 滑动城市
          const { provinceData, cityData } = this.proareaPicker
          if (cityData.length <= j) {
            this.$set(this.proareaPicker, 'value', value)
            return
          }

          const districtData = areaData[i].sub[j].sub ? this.proformatData(areaData[i].sub[j].sub) : ''

          if (districtData && districtData.length > 0) {
            this.proareaPicker.districtData = districtData
            this.proareaPicker.value = [i, j, 0]
            this.proareaPicker.address = provinceData[i].name + ' ' + cityData[j].name + (hideDistrict ? '' : ' ' + districtData[0].name)
            this.proareaPicker.codes = provinceData[i].code + ' ' + cityData[j].code + (hideDistrict ? '' : ' ' + districtData[0].code)
            this.proareaPicker.selected = hideDistrict ? [provinceData[i], cityData[j]] : [provinceData[i], cityData[j], districtData[0]]
          } else {
            this.proareaPicker.districtData = []
            this.proareaPicker.value = [i, j, 0]
            this.proareaPicker.address = provinceData[i].name + ' ' + cityData[j].name
            this.proareaPicker.codes = provinceData[i].code + ' ' + cityData[j].code
            this.proareaPicker.selected = [provinceData[i], cityData[j]]
          }
        } else if (districtCondition) {
          // 滑动地区
          const { cityData, districtData } = this.proareaPicker

          if (districtData.length <= k) {
            this.proareaPicker.value = value
            return
          }
          this.proareaPicker.value = cv
          this.proareaPicker.address = provinceData[i].name + ' ' + cityData[j].name + (hideDistrict ? '' : ' ' + districtData[k].name)
          this.proareaPicker.codes = provinceData[i].code + ' ' + cityData[j].code + (hideDistrict ? '' : ' ' + districtData[k].code)
          this.proareaPicker.selected = hideDistrict ? [provinceData[i], cityData[j]] : [provinceData[i], cityData[j], districtData[k]]
        }
      },

      // 初始化省市区
      proinitPicker() {
        const val = this.$common.isNullOrEmpty(this.prodefaultCode) ? '0 0 0' : this.prodefaultCode
        const currentProvinceID = val.split(' ')[0]
        const currentCityID = val.split(' ')[1]
        const currentDistrictID = val.split(' ')[2]
        const hideDistrict = this.prohideDistrict
        const areaData = this.proareaPicker.areaData //省
        const provinceData = this.proformatData(areaData)

        let i = provinceData.findIndex((item) => item.code === currentProvinceID)
        i = i == -1 ? 0 : i
        this.proareaPicker.provinceData = provinceData
        const cityData = this.proformatData(areaData[i].sub)
        let j = cityData.findIndex((item) => item.code === currentCityID)
        j = j == -1 ? 0 : j
        this.proareaPicker.cityData = cityData
        const districtData = areaData[i].sub[j].sub ? this.proformatData(areaData[i].sub[j].sub) : ''
        if (districtData && districtData.length > 0) {
          let k = districtData.findIndex((item) => item.code === currentDistrictID)
          k = k == -1 ? 0 : k
          this.proareaPicker.districtData = districtData
          this.proareaPicker.value = [i, j, k]
          this.proareaPicker.address = provinceData[i].name + ' ' + cityData[j].name + (hideDistrict ? '' : ' ' + districtData[k].name)
          this.proareaPicker.codes = provinceData[i].code + ' ' + cityData[j].code + (hideDistrict ? '' : ' ' + districtData[k].code)
          this.proareaPicker.selected = hideDistrict ? [provinceData[i], cityData[j]] : [provinceData[i], cityData[j], districtData[k]]
        } else {
          this.proareaPicker.value = [i, j, 0]
          this.proareaPicker.address = provinceData[i].name + ' ' + cityData[j].name
          this.proareaPicker.codes = provinceData[i].code + ' ' + cityData[j].code
          this.proareaPicker.selected = [provinceData[i], cityData[j]]
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .picker-mask {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 99;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);
    opacity: 0;
    animation: shows 0.5s forwards;
  }
  @keyframes shows {
    0% {
      opacity: 0;
    }
    100% {
      opacity: 1;
    }
  }

  .picker-modal {
    position: fixed;
    right: 0;
    bottom: -100%;
    left: 0;
    z-index: 100;
    border-top: 1rpx solid $gray-200;
    transition: bottom 0.5s ease;
    padding-bottom: calc(10rpx + var(--safe-bottom));
    background: #fff;
    &.in {
      bottom: 0;
    }
  }
  .picker-header {
    border-bottom: 1rpx $border-gray-color solid;
    background: $bg-gray-color;
    overflow: hidden;
    .btn {
      padding: 24rpx 32rpx;
      text-align: center;
      font-size: $h3-font-size;
      &.cancel-btn {
        float: left;
        color: $black;
      }
      &.confirm-btn {
        float: right;
        color: $theme-color;
      }
    }
  }
  .picker-view {
    position: relative;
    z-index: 100;
    height: 300rpx !important;
    background-color: $block-bg-white;
  }
  .picker-view-column--item {
    text-align: center;
    font-size: $h4-font-size;
    line-height: 50px;
  }
</style>
