<template>
  <view class="operation-car-body" @tap="isBlur = true"
        :style="{'--select-color':formData.newEnergy === 1 ? '#54BC9C' : '#3388FF'}">
    <!--    tab-->
    <scroll-view class="scroll-h" :scroll-x="true" :show-scrollbar="false">
      <view v-for="(tab,index) in tabLists" :key="tab.id" class="tab-item" :id="tab.id"
            :data-current="index"
            @click="chooseTab(tab)">
        <text class="tab-item-title" :class="formData.vehicleType === tab.id ? 'tab-item-title-active' : ''">
          {{ tab.serviceName }}
        </text>
        <view :class="formData.vehicleType === tab.id ? 'line-view' : ''"></view>
      </view>
    </scroll-view>
    <!--    上部-->
    <view class="operation-car-center-mode">
      <!--      车牌填写-->
      <car-number-input
          v-if="formData.plateNumber"
          ref="numberInput"
          @showInput="isBlur=false"
          :isBlur="isBlur"
          :newEnergy="formData.newEnergy"
          @numberInputResult="numberInputResult"
          :defaultStr="formData.plateNumber"></car-number-input>
      <car-number-input v-else></car-number-input>
      <!--      新能源-->
      <view class="operation-car-new-energy center-horizontally" @tap.stop="changeEnergy">
        <view class="pos-rlt" :class="formData.newEnergy === 1 ? 'is-new-energy' : ''"></view>
        此车是新能源车
      </view>
      <!--      动力类型-->
      <view class="center-horizontally mt20">
        <view class="general-title has-red-point pos-rlt">
          动力类型
        </view>
        <view class="center-horizontally-average">
          <block v-if="formData.newEnergy === 2">
            <view
                @tap="changeDynamicType(item)"
                v-for="item in dynamicTypeList"
                :key="item.id"
                :class="formData.dynamicType === item.id ? 'capsule-style-pitch-on' : ''"
                class="capsule-style center-all">
              {{ item.name }}
            </view>
          </block>
          <block v-if="formData.newEnergy === 1">
            <view
                @tap="changeDynamicType(item)"
                v-for="item in dynamicTypeListNewEnergy"
                :key="item.id"
                :class="formData.dynamicType === item.id ? 'capsule-style-pitch-on' : ''"
                class="capsule-style center-all">
              {{ item.name }}
            </view>
          </block>
        </view>
      </view>
      <!--      货车类型-->
      <block v-if="formData.vehicleType === 2">
        <view class="center-horizontally mt20">
          <view class="general-title has-red-point pos-rlt">
            货车类型
          </view>
          <view class="center-horizontally-average">
            <view class="capsule-style center-all" @tap="changeTruckType(item)"
                  v-for="item in truckTypeList"
                  :key="item.id"
                  :class="formData.truckType === item.id ? 'capsule-style-pitch-on' : ''">
              {{ item.name }}
            </view>
          </view>
        </view>
      </block>
      <!--      etc-->
      <view class="center-horizontally mt20">
        <view class="general-title">
          ETC缴费
        </view>
        <view class="center-horizontally etc-style">
          <view class="capsule-style center-all"
                @tap="changeEtcPayment(item)"
                v-for="item in etcPaymentList"
                :key="item.id"
                :class="formData.etcPayment === item.id ? 'capsule-style-pitch-on' : ''">
            {{ item.name }}
          </view>
        </view>
      </view>
    </view>
    <!--    底部-->
    <view class="operation-car-body-bottom" :class="formData.vehicleType === 2 ? 'has-border-radius':''">
      <block v-if="formData.vehicleType === 2  && isBlur">
        <!--      总重量-->
        <view class="bottom-border-general center-horizontally">
          <view class="general-title">总重量</view>
          <view class="center-horizontally right-to-left">
            <input style="text-align: right" type="digit" v-model="formData.totalWeight" placeholder="请输入">
            <text>吨</text>
            <view @tap="openProp(0)">查看示例</view>
          </view>
        </view>
        <!--      核定载重-->
        <view class="bottom-border-general center-horizontally">
          <view class="general-title">核定载重</view>
          <view class="center-horizontally right-to-left">
            <input style="text-align: right" type="digit" v-model="formData.approvedWeight" placeholder="请输入">
            <text>吨</text>
            <view @tap="openProp(1)">查看示例</view>
          </view>
        </view>
        <!--      排放标准-->
        <view class="center-horizontally bottom-border-general">
          <view class="general-title">
            排放标准
          </view>
          <view class="center-horizontally-average">
            <view class="capsule-style center-all mr11"
                  @tap="changeEmissionStandard(item)"
                  v-for="item in emissionStandardList"
                  :key="item.id"
                  :class="formData.emissionStandard === item.id ? 'capsule-style-pitch-on' : ''"
            >{{ item.name }}
            </view>
          </view>
        </view>
        <!--      车牌颜色-->
        <view class="center-horizontally bottom-border-general mt125">
          <view class="general-title">
            车牌颜色
          </view>
          <view class="center-horizontally-average">
            <view class="capsule-style center-all"
                  @tap="changeLicensePlateColor(item)"
                  v-for="item in licensePlateColorList"
                  :key="item.id"
                  :class="formData.licensePlateColor === item.id ? 'capsule-style-pitch-on' : ''"
            >{{ item.name }}
            </view>
          </view>
        </view>
      </block>
      <!--      完成按钮-->
      <button
          :disabled="
          (formData.newEnergy === 1 && formData.plateNumber.replaceAll(' ','').length !== 8) ||
          (formData.newEnergy === 2 && formData.plateNumber.replaceAll(' ','').length !== 7)"
          class="cu-btn accomplish-btn"
          @tap="createCarInfo">完成
      </button>
    </view>
    <!--    弹窗-->
    <view class="fill-in-example center-all" v-if="showProp">
      <image
          src="https://jtminio.chudaoyi.com/hbjt-prod/lmk6o6kv0mb3gkqyszzt.png"
          v-if="showFlag === 0"
          class="example"
          mode="widthFix"></image>
      <image
          src="https://jtminio.chudaoyi.com/hbjt-prod/053lzqzah0gtdh0ji20b.png"
          v-if="showFlag === 1"
          class="example"
          mode="widthFix"></image>
      <image class="x-symbol"
             @tap="showProp = false"
             src="https://jtminio.chudaoyi.com/hbjt-prod/yeyj0qmflpkho78so07h.png"></image>
    </view>
  </view>
</template>

<script>
import carNumberInput from "@/components/car-number-input/car-number-input";
import {getMyLoveCarById, saveOrUpdateMyLoveCar} from "@/common/requestUtil/api";
import {throttle} from "@/common/util";

export default {
  name: "operationCar",
  components: {
    carNumberInput
  },
  data() {
    return {
      tabLists: [
        {
          serviceName: '小客车',
          id: 1,
        }, {
          serviceName: '货车',
          id: 2,
        }, {
          serviceName: '其他客车',
          id: 3,
        }
      ],
      formData: {
        id: '',
        userId: uni.getStorageSync('userId'), //用户Id
        vehicleType: 1, //车辆类型：（1：小客车，2：货车，3：其他客车）
        plateNumber: "", //车牌号
        newEnergy: 2, //是否新能源（1：新能源，2：不是）
        dynamicType: 1, //动力类型（1：汽油，2：柴油，3：油电混动，4：纯电动，5：插电混动）
        truckType: 1, //货车类型（1：微型，2：轻型，3：中型，4：重型）
        etcPayment: 1, //ETC缴费（1：有ETC，2：没有ETC）
        totalWeight: "", //（只有货车有）总重量
        approvedWeight: "", //（只有货车有）核定载重
        emissionStandard: 1, //（只有货车有）排放类型（国一 ~ 国六：1 ~ 6）
        licensePlateColor: 1, //（只有货车有）车牌颜色（1：蓝牌，2：黄牌，3：绿牌，4：黑牌）
      },
      // 单选列表start
      dynamicTypeList: [
        {
          id: 1,
          name: '汽油',
        }, {
          id: 2,
          name: '柴油',
        }, {
          id: 3,
          name: '油电混动',
        },
      ],//动力类型（非新能源）
      dynamicTypeListNewEnergy: [
        {
          id: 4,
          name: '纯电动',
        }, {
          id: 5,
          name: '插电混动',
        }
      ],//动力类型（新能源）
      truckTypeList: [
        {
          id: 1,
          name: '微型',
        }, {
          id: 2,
          name: '轻型',
        }, {
          id: 3,
          name: '中型',
        }, {
          id: 4,
          name: '重型',
        },
      ],//货车类型
      etcPaymentList: [
        {
          id: 1,
          name: '有ETC',
        }, {
          id: 2,
          name: '没有ETC',
        }
      ],//ETC缴费
      emissionStandardList: [
        {
          id: 1,
          name: '国一',
        }, {
          id: 2,
          name: '国二',
        }, {
          id: 3,
          name: '国三',
        }, {
          id: 4,
          name: '国四',
        }, {
          id: 5,
          name: '国五',
        }, {
          id: 6,
          name: '国六',
        },
      ],//（只有货车有）排放类型
      licensePlateColorList: [
        {
          id: 1,
          name: '蓝牌',
        }, {
          id: 2,
          name: '黄牌',
        }, {
          id: 3,
          name: '绿牌',
        }, {
          id: 4,
          name: '黑牌',
        },
      ],//（只有货车有）车牌颜色
      showProp: false,
      showFlag: 0,
      isBlur: true,
      // 单选列表end
    }
  },
  methods: {
    chooseTab(item) {
      this.formData.vehicleType = item.id;
    },
    numberInputResult(e) {
      this.formData.plateNumber = e;
      console.log(this.formData.plateNumber)
    },
    changeEnergy() {
      let formData = this.formData;
      if (formData.newEnergy === 1 && formData.plateNumber.length >= 8) {
        formData.plateNumber = formData.plateNumber.substring(0, formData.plateNumber.length - 1)
      }
      if (formData.newEnergy === 2) {
        this.$refs.numberInput.emitResult();
      }
      formData.newEnergy = formData.newEnergy === 1 ? 2 : 1;
      formData.dynamicType = formData.newEnergy === 1 ? 4 : 1;

    },
    // 选中操作start
    changeDynamicType(item) {
      this.formData.dynamicType = item.id;
    },
    changeTruckType(item) {
      this.formData.truckType = item.id;
    },
    changeEtcPayment(item) {
      if (item.id === this.formData.etcPayment) {
        this.formData.etcPayment = 0;
        return
      }
      this.formData.etcPayment = item.id;
    },
    changeEmissionStandard(item) {
      if (item.id === this.formData.emissionStandard) {
        this.formData.emissionStandard = 0;
        return
      }
      this.formData.emissionStandard = item.id;
    },
    changeLicensePlateColor(item) {
      if (item.id === this.formData.licensePlateColor) {
        this.formData.licensePlateColor = 0;
        return
      }
      this.formData.licensePlateColor = item.id;
    },
    // 选中操作end
    openProp(type) {
      this.showFlag = type;
      this.showProp = true;
    },
    createCarInfo: throttle(function () {
      let param = this.formData;
      if (this.formData.vehicleType !== 2) {//非货车
        param.truckType = 0;
        param.totalWeight = '';
        param.approvedWeight = '';
        param.emissionStandard = 0;
        param.licensePlateColor = 0;
      }
      saveOrUpdateMyLoveCar(param).then((res) => {
        if (res.errno === 0) {
          uni.showToast({
            title: '修改成功',
            icon: "success"
          })
          let timer = setTimeout(() => {
            uni.navigateBack({
              delta: 1
            });
            clearTimeout(timer);
          }, 1000)
        }
        ;
      })
    }),
    getInfo() {
      uni.showLoading();
      const _this = this;
      getMyLoveCarById({id: this.formData.id}).then((res) => {
        if (res.errno === 0) {
          _this.formData = {...res.data};
          if (_this.formData.vehicleType !== 2) {
            _this.formData.truckType = 1;
          }
        }

      }).finally(() => {
        uni.hideLoading();
      })
    },
  },
  onLoad(option) {
    this.formData.id = option.id;
    this.getInfo();
  }


}
</script>

<style lang="scss" scoped>

.operation-car-body {
  height: 100vh;
  background: #F5F5F5;

  .pos-abs {
    position: absolute;
  }

  .pos-rlt {
    position: relative;
  }

  //水平居中
  .center-horizontally {
    display: flex;
    align-items: center;
  }

  //水平居中-平均分布
  .center-horizontally-average {
    display: flex;
    align-items: center;
    justify-content: space-between;
    flex: 1;
  }

  //垂直居中
  .centre-horizontal {
    display: flex;
    flex-direction: column;
    align-items: center;
  }

  //水平垂直居中
  .center-all {
    display: flex;
    align-items: center;
    justify-content: center;
  }

  //底部对齐
  .bottom-align {
    display: flex;
    align-items: baseline;
  }

  //通用title
  .general-title {
    font-family: PingFang SC;
    color: #111111;
    width: 116rpx;
    margin-left: 14rpx;
  }

  .mt20 {
    margin-top: 20rpx;
  }

  .mr11 {
    margin-right: 11rpx !important;
  }

  .mt125 {
    margin-bottom: 125rpx;
    border-bottom: none !important;
  }

  //胶囊
  .capsule-style {
    //width: 160rpx;
    height: 46rpx;
    flex: 1;
    background: #F2F2F2;
    border-radius: 23rpx;
    font-size: 20rpx;
    color: #999999;
    margin-right: 20rpx;
    box-sizing: border-box;

    &:last-child {
      margin: 0 !important;
    }
  }

  .has-red-point:before {
    content: '';
    position: absolute;
    width: 8rpx;
    height: 8rpx;
    background: #F34242;
    border-radius: 50%;
    top: calc(50% - 4rpx);
    left: -17rpx;
  }

  .right-to-left {
    justify-content: flex-end;
    flex: 1;

    text {
      color: #111111;
      margin: 0 20rpx;
    }

    view {
      font-size: 20rpx;
      color: var(--select-color);
    }
  }

  .capsule-style-pitch-on {
    border: 1px solid var(--select-color);
    background: #FFFFFF;
    color: var(--select-color);
  }

  .capsule-style-green {

  }

  display: flex;
  align-items: center;
  flex-direction: column;

  .scroll-h {
    width: 710rpx;
    height: 60rpx;
    margin-top: 20rpx;
    flex-direction: row;
    white-space: nowrap;

    .tab-item {
      display: inline-block;
      flex-wrap: nowrap;
      width: 33.3333333%;
      text-align: center;
    }

    .tab-item-title {
      color: #666666;
      font-size: 26rpx;
      height: 56rpx;
      line-height: 56rpx;
      flex-wrap: nowrap;
      white-space: nowrap;
    }

    .tab-item-title-active {
      color: #131313;
      font-weight: 700;
      font-size: 30rpx;

    }

    .line-view {
      background: var(--select-color);
      height: 4rpx;
      width: 28rpx;
      border-radius: 2rpx;
      margin: 0 auto;
    }
  }

  .operation-car-center-mode {
    margin-top: 25rpx;
    width: 710rpx;
    min-height: 330rpx;
    background: #FFFFFF;
    border-radius: 20rpx;
    padding: 30rpx;

    .operation-car-new-energy {
      margin-top: 20rpx;
      font-size: 22rpx;
      color: #131313;

      view {
        width: 30rpx;
        height: 30rpx;
        background: #FFFFFF;
        border: 2rpx solid #999999;
        border-radius: 50%;
        margin-right: 14rpx;
      }

      .is-new-energy {
        background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/rp5w9zldmyermcfndnlw.png");
        background-size: 100%;
        border-color: var(--select-color);
      }
    }

    .etc-style {
      width: 360rpx;
    }
  }

  .has-border-radius {
    border-radius: 20px 20px 0 0;
  }

  .operation-car-body-bottom {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 750rpx;
    background: #FFFFFF;
    padding: 0 50rpx;

    .accomplish-btn {
      width: 500rpx;
      height: 70rpx;
      background: var(--select-color);
      border-radius: 10rpx;
      margin: 20rpx calc(50% - 250rpx) calc(env(safe-area-inset-bottom) + 38rpx);
    }
  }

  .bottom-border-general {
    height: 90rpx;
    box-sizing: border-box;
    width: 650rpx;
    border-bottom: 1rpx solid #E6E6E6;
  }

  .fill-in-example {
    position: fixed;
    top: 0;
    left: 0;
    width: 100vw;
    height: 100vh;
    background: rgba(0, 0, 0, 0.8);
    flex-direction: column;

    .example {
      width: 750rpx;
      height: 476rpx;
    }

    .x-symbol {
      width: 64rpx;
      height: 64rpx;
      margin-top: 33rpx;
    }
  }
}

</style>
