<template>

  <view class="info-view">
    <view class="info-top">
      <button open-type="chooseAvatar" class="btn-img" plain @chooseavatar="chooseavatar">
        <image :src="avatar" class="img-head" mode="aspectFill"></image>

      </button>

      <button open-type="chooseAvatar" class="upload-btn" plain @chooseavatar="chooseavatar">
      </button>
    </view>

    <view class="info-bottom">
      <view class="info-item">
        <view class="item-title">昵称</view>
        <view class="right-view">
          <input class="item-value" type="nickname" v-model="nickname" placeholder="请输入" @input="nicknameInput"
                 maxlength="11"
                 placeholder-style="color:#c7c7c7"/>
          <view class="arrow-right"></view>
        </view>
      </view>
      <view class="info-item">
        <view class="item-title">生日</view>
        <picker mode="date" :value="date" :start="startDate" :end="endDate" @change="bindDateChange">
          <view class="right-view">
            <view class="choose-view" :class="!birthday?'choose-view0':''">{{ birthday || '请选择' }}</view>
            <view class="arrow-right"></view>
          </view>

        </picker>
      </view>
      <view class="info-item">
        <view class="item-title">性别</view>
        <picker @change="bindPickerChange" :value="index" :range="genderList" range-key="name">
          <view class="right-view">
            <view class="choose-view" :class="gender == 0?'choose-view0':''">{{
                gender == 1 ? '男' : gender == 2 ? '女' : '请选择'
              }}
            </view>
            <view class="arrow-right"></view>
          </view>
        </picker>
      </view>
    </view>

    <view class="btn-view">
      <Button class="ok-btn cu-btn" @tap="submit">提交</Button>
    </view>

  </view>

</template>

<script>
import {finshUserInfo} from "@/common/requestUtil/api";
import {throttle} from "@/common/util";

function getDate(type) {
  const date = new Date();

  let year = date.getFullYear();
  let month = date.getMonth() + 1;
  let day = date.getDate();

  if (type === 'start') {
    year = year - 100;
  } else if (type === 'end') {
    year = year;
  }
  month = month > 9 ? month : '0' + month;

  day = day > 9 ? day : '0' + day;

  return `${year}-${month}-${day}`;
}

import {HOSTURL} from 'common/requestUtil/request.js'

export default {
  data() {
    return {
      userInfo: '',
      nickname: '',
      default: "https://jtminio.chudaoyi.com/hbjt-prod/wcghnyajae9w9xz3d4va.png",
      avatar: '',
      index: 0,
      genderList: [{name: '男'}, {name: '女'}],
      gender: 0,

      birthday: '',
      date: getDate({
        format: true
      }),
      startDate: getDate('start'),
      endDate: getDate('end'),
    }
  },

  onLoad() {
    this.setUserInfo()
  },
  methods: {
    submit: throttle(function () {
      if (this.default == this.avatar) {
        uni.showToast({
          title: '请上传头像',
          icon: 'none'
        });
        return
      }
      if (!this.birthday) {
        uni.showToast({
          title: '请选择生日',
          icon: 'none'
        });
        return
      }
      if (!this.gender) {
        uni.showToast({
          title: '请选择性别',
          icon: 'none'
        });
        return
      }

      let data = {
        avatar: this.avatar,
        gender: this.gender,
        nickname: this.nickname,
        birthday: this.birthday
      }

      finshUserInfo(data).then(res => {
        uni.showToast({
          title: '修改成功',
        });

        setTimeout(() => {
          uni.navigateBack();
        }, 1000);

      });
    }),

    nicknameInput(event) {
      let value = event.target.value
      let regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.$nextTick(function () {
            this.nickname = value.replace(/\s+/g, '').replace(regStr, '');
          }
      )
    },

    chooseavatar(e) {
      let that = this;

      uni.uploadFile({
        url: HOSTURL + 'storage/upload',
        method: 'POST',
        filePath: e.detail.avatarUrl,
        name: 'file',
        header: {'X-Litemall-Token': wx.getStorageSync('token')},
        success: response => {
          let res = JSON.parse(response.data)
          that.avatar = res.data.url
        },
        fail: function (res) {
          uni.showToast({
            title: '上传失败',
            icon: 'none'
          });
        }
      });
    },

    chooseImg() {
      let that = this;
      uni.chooseImage({
        count: 1,
        success: res => {
          uni.uploadFile({
            url: HOSTURL + 'storage/upload',
            method: 'POST',
            filePath: res.tempFilePaths[0],
            name: 'file',
            header: {'X-Litemall-Token': wx.getStorageSync('token')},
            success: response => {
              let res = JSON.parse(response.data)
              that.avatar = res.data.url
            },
            fail: function (res) {
              uni.showToast({
                title: '上传失败',
                icon: 'none'
              });
            }
          });
        }
      });
    },

    setUserInfo() {
      this.userInfo = uni.getStorageSync('userInfo')
      this.avatar = this.userInfo.avatar ? this.userInfo.avatar : this.default
      this.nickname = this.userInfo.nickname ? this.userInfo.nickname : this.hideMobile(this.userInfo.mobile)
      this.gender = this.userInfo.gender
      this.birthday = this.userInfo.birthday ? this.userInfo.birthday : ''
      this.date = this.userInfo.birthday ? this.userInfo.birthday : '1990-01-01'
    },

    hideMobile(tel) {
      return tel?.substring(0, 3) + '****' + tel?.substring(7, 11)
    },

    bindPickerChange: function (e) {
      this.index = e.detail.value
      this.gender = parseInt(e.detail.value) + 1
    },
    bindDateChange: function (e) {
      this.date = e.detail.value
      this.birthday = e.detail.value
    },
  },

}
</script>

<style lang="scss" scoped>
.info-view {
  .info-top {
    background: #FFFFFF;
    height: 408rpx;
    display: flex;
    flex-direction: column;
    align-items: center;
    border-bottom-left-radius: 20rpx;
    border-bottom-right-radius: 20rpx;

    .img-head {
      width: 200rpx;
      height: 200rpx;
      border-radius: 50%;
    }

    .btn-img {
      margin-top: 60rpx;
      padding: 0;
      width: 200rpx;
      height: 200rpx;
      border: none;
    }

    .upload-btn {
      border: none;
      margin-top: 38rpx;
      width: 160rpx;
      height: 50rpx;
      background-image: url("//img10.360buyimg.com/imgzone/jfs/t1/143670/37/36880/1997/64af92c5F4b01ed42/0d695de0db359e8e.png");
      background-repeat: no-repeat;
      background-size: 100% 100%;
    }
  }

  .info-bottom {
    margin-top: 20rpx;
    background: #FFFFFF;
    border-radius: 20rpx;
    padding: 0 30rpx;

    .info-item {
      height: 88rpx;
      line-height: 88rpx;
      border-bottom: #e6e6e6 solid 1rpx;
      display: flex;
      justify-content: space-between;
      align-items: center;

      &:last-child {
        border-bottom: none;
      }

      .item-title {
        font-size: 30rpx;
      }

      .item-value {
        font-size: 26rpx;
        text-align: right;
        height: 88rpx;
      }

      .right-view {
        display: flex;
        align-items: center;

        .choose-view {
          width: 200rpx;
          text-align: right;
        }

        .choose-view0 {
          color: #c7c7c7;
        }

        .arrow-right {
          width: 10rpx;
          height: 17rpx;
          background-image: url("//img10.360buyimg.com/imgzone/jfs/t1/99199/24/27926/217/64af921aF05d96bce/fe5bede9f8b549c5.png");
          background-repeat: no-repeat;
          background-size: 100% 100%;
          margin-left: 15rpx;
        }
      }

    }
  }

  .btn-view {
    position: absolute;
    width: 100%;
    background: #FFFFFF;
    bottom: 0;
    display: flex;

    .ok-btn {
      width: 500rpx;
      height: 70rpx;
      background: #3388ff;
      border-radius: 10rpx;
      margin: 20rpx calc(50% - 250rpx) calc(env(safe-area-inset-bottom) + 38rpx);
    }

  }

}

</style>
