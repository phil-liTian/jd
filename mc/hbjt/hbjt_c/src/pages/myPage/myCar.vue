<template>
  <view class="my-car-body">
    <scroll-view
        class="scroll-my-car-list"
        :scroll-y="true"
        :show-scrollbar="false">
      <view class="scroll-body">
        <view
            v-for="item in carList"
            class="my-car-detail">
          <image :src="carImgList[item.vehicleType]" class="car-info-img"></image>
          <view class="car-information">
            <view class="information-plate-number">{{`${item.plateNumber.substring(0,2)}  ${item.plateNumber.substring(2,item.plateNumber.length)}`}}</view>
            <view class="information-tag">
              <view class="new-energy" v-if="item.newEnergy === 1">新能源</view>
              <view class="passenger-car">{{tabLists[item.vehicleType]}}</view>
            </view>
          </view>
          <view class="operation-btn">
            <button class="cu-btn update-btn" @tap="updateInfo(item)">修改</button>
            <button class="cu-btn delete-btn" @click="delItmem(item)">删除</button>
          </view>
        </view>
        <view v-if="carList.length < 10" class="add-the-car" @tap="createCar">
          <view class="add-symbol-and-text">
            <view class="add-symbol"></view>
            添加爱车
          </view>
          <view>为了更好的享受高速服务，请录入您的爱车基础信息</view>
        </view>
      </view>
    </scroll-view>
  </view>
</template>

<script>
import {delMyLoveCar, getMyLoveCar} from "@/common/requestUtil/api";

export default {
  name: "myCar",
  data(){
    return{
      carList:[],
      carImgList:{
        1:'https://hbjt-test.oss-cn-beijing.aliyuncs.com/DefaultPicture/xiaokeche.png',
        2:'https://hbjt-test.oss-cn-beijing.aliyuncs.com/DefaultPicture/huoche.png',
        3:'https://hbjt-test.oss-cn-beijing.aliyuncs.com/DefaultPicture/qitakeche.png'
      },
      tabLists: {
        1: '小客车',
        2: '货车',
        3: '其他客车',
      },
    }
  },
  methods:{
    getList(){
      uni.showLoading();
      const _this = this;
      getMyLoveCar({
        userId:uni.getStorageSync('userId'),
      }).then((res) => {
        if(res.errno === 0){
          _this.carList = res.data.records;
        }
      }).finally(()=>{
        uni.hideLoading();
      })
    },
    delItmem(item){
      const _this = this;
      uni.showModal({
        title: '提示',
        content: '确认删除车辆信息？',
        success: function (res) {
          if (res.confirm) {
            delMyLoveCar({
              userId:uni.getStorageSync('userId'),
              id:item.id
            }).then((res) => {
              if(res.errno === 0){
                uni.showToast({
                  title:'删除成功',
                  icon:'success'
                })
                _this.getList();
              }
            })
          } else if (res.cancel) {
          }
        }
      });
    },
    createCar(){
      uni.navigateTo({
        url: '/pages/myPage/createCarInfo'
      })
    },
    updateInfo(item){
      uni.navigateTo({
        url: `/pages/myPage/updateCarInfo?id=${item.id}`
      })
    }
  },
  onShow() {
    this.getList();
  }
}
</script>

<style lang="scss" scoped>
.my-car-body{
  .scroll-my-car-list{
    width: 100vw;
    height: 100vh;
    .scroll-body{
      display: flex;
      flex-direction: column;
      align-items: center;
      padding: 30rpx 0 100rpx;
      .my-car-detail{
        position: relative;
        width: 710rpx;
        height: 200rpx;
        background: #FFFFFF;
        border-radius: 20rpx;
        margin: 0 auto 20rpx;
        padding: 30rpx;
        display: flex;
        .car-info-img{
          width: 140rpx;
          height: 140rpx;
          border-radius: 15rpx;
        }
        .car-information{
          margin-left: 23rpx;
          display: flex;
          flex-direction: column;
          .information-plate-number{
            font-size: 32rpx;
            font-family: PingFang SC;
            font-weight: bold;
            color: #131313;
          }
          .information-tag{
            display: flex;
            align-items: center;
            margin-top: 23rpx;

            view{
              min-width: 65rpx;
              height: 26rpx;
              border-radius: 6rpx;
              display: flex;
              align-items: center;
              justify-content: center;
              font-size: 18rpx;
              color: #FFFFFF;
              background: #17BA08;
              margin-right: 10rpx;
              padding: 0 10rpx;
            }
            .passenger-car{
              background: #FFA043;
            }
          }
        }
        .operation-btn{
          position: absolute;
          display: flex;
          align-content: center;
          right: 30rpx;
          bottom: 30rpx;
          button{
            font-size: 20rpx;
            font-weight: bold;
            color: #FFFFFF;
            padding: 0;
          }
          .update-btn{
            width: 88rpx;
            height: 46rpx;
            background: #3388FF;
            border-radius: 10rpx;
          }
          .delete-btn{
            width: 88rpx;
            height: 46rpx;
            border: 1rpx solid #666666;
            border-radius: 10rpx;
            margin-left: 10rpx;
            background: #ffffff;
            color: #666666;
          }
        }
      }
      .add-the-car{
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        width: 710rpx;
        height: 160rpx;
        background: #FFFFFF;
        color: #666666;
        border-radius: 20rpx;
        .add-symbol-and-text{
          display: flex;
          align-items: center;
          font-size: 32rpx;
          font-weight: bold;
          color: #3388FF;
          margin-bottom: 4rpx;
          .add-symbol{
            position: relative;
            width: 24rpx;
            height: 24rpx;
            margin-right: 10rpx;
          }
          .add-symbol:before{
            content: '';
            position: absolute;
            width: 24rpx;
            height: 4rpx;
            background: #3388FF;
            border-radius: 2rpx;
            top: calc(50% - 2rpx);
            left: calc( 50% - 12rpx);
          }
          .add-symbol:after{
            content: '';
            position: absolute;
            width: 4rpx;
            height: 24rpx;
            background: #3388FF;
            border-radius: 2rpx;
            top: calc(50% - 12rpx);
            left: calc(50% - 2rpx);
          }
        }



      }
    }
  }
}
</style>
