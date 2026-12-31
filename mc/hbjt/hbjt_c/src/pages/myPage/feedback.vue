<template>
  <view @tap="hideList">
    <view class="feedback-view">

      <view class="item0-view">
        <view class="item-title">意见类型</view>
        <view>
          <view class="item-value" @tap.stop="ifShow">{{ typeName }}
            <view class="arrow-down" :class="showType?'arrow-up':''"></view>
          </view>
          <view class="type-view" v-if="showType">
            <view class="view-name" :class="typeIndex==index?'view-name0':''" v-for="(item,index) in typeList"
                  :key="index" @tap.stop="chooseType(index)">
              {{ item.typeName }}
            </view>
          </view>
        </view>

      </view>

      <view class="item0-view" v-if="ifService">
        <view class="item-title1">服务区</view>
        <view>
          <view class="item-value" @tap.stop="ifShow0">
            <input class="input-item" v-model="serviceAreaName" placeholder="请输入服务区" @input="nameInput"
                   maxlength="20" placeholder-style="color:#c7c7c7" @tap.stop="nameFocus"/>
            <view class="arrow-down" :class="showList?'arrow-up':''"></view>
          </view>

          <view class="type-view type-view0" v-if="showList">
            <view class="address-item" v-for="(item,index) in serviceAreaList" :key="index"
                  @tap.stop="chooseService(item)"
                  v-if="item.show">
              <view>{{ item.serviceAreaName }}
              </view>
            </view>
            <view v-if="!showList0" @tap.stop="nodata">暂无数据</view>


          </view>
        </view>

      </view>

      <view class="view-desc">
        <view class="item-title">意见内容</view>
        <view class="input-body">
          <textarea class="input-desc" :disable-default-padding="true" @focus="showPlaceholder = false"
                    @keyboardheightchange="showPlaceholder = false" @blur="showPlaceholder = true" v-model="content"
                    maxlength="500" @input="contentInput"/>
          <view class="input-placeholder" v-if="content.length < 1 && showPlaceholder">
            <image mode="widthFix"
                   src="https://jtminio.chudaoyi.com/hbjt-prod/3935prqt1hfa67cjz029.png"></image>
            您的意见非常宝贵，请输入
          </view>
        </view>

      </view>

      <view class="item-title1">图片附件</view>
      <view class="up-img-view">
        <uni-file-picker @select="select()" @delete="deletePhoto()" limit="4" title=" "></uni-file-picker>
      </view>

      <view class="tip-class">感谢您提出建议和意见，您的问题会安排客服专员进行处理。</view>

    </view>
    <view class="btn-view">
      <Button class="ok-btn cu-btn ok-btn0" @tap.stop="submit" v-if="canBtn0&&canBtn1">提交</Button>
      <view class="ok-btn ok-btn1" v-else>提交</view>

    </view>
  </view>
</template>

<script>
import {HOSTURL} from "@/common/requestUtil/request";
import {feedbackAdd, getAllServiceAreaList} from "@/common/requestUtil/api";
import {throttle} from "@/common/util";

export default {
  data() {
    return {
      picList: {
        feedbackPic01: '',
        feedbackPic02: '',
        feedbackPic03: '',
        feedbackPic04: '',
      },

      upLoadTimes: 0,
      photoArray: [],
      serviceAreaCode: '',
      feedbackType: '',
      content: '',
      typeList: [
        {type: 1, typeName: '服务区服务'},
        {type: 2, typeName: '小程序使用'}
      ],
      typeName: '请选择意见类型',
      typeIndex: 0,
      showType: false,
      showList: false,
      showList0: true,
      serviceAreaList: [],
      serviceAreaName: '',
      ifService: true,
      canBtn0: false,
      canBtn1: false,
      showPlaceholder: true,
    }
  },

  methods: {
    chooseType(index) {
      this.typeIndex = index
      this.feedbackType = index + 1
      this.typeName = this.typeList[index].typeName
      this.showType = false
      this.canBtn0 = true
    },
    ifShow() {
      this.showType = !this.showType
      this.showList = false
    },
    ifShow0() {
      this.showList = !this.showList
      this.showType = false
    },
    select(e) {
      for (var i = 0; i < e.tempFilePaths.length; i++) {
        this.photoArray.push(e.tempFilePaths[i]);
      }
    },

    deletePhoto(e) {
      for (var i = 0; i < this.photoArray.length; i++) {
        if (this.photoArray[i] == e.tempFilePath) {
          this.photoArray.splice(i, 1);
        }
      }
    },

    nameFocus() {
      this.showList = true
      this.showType = false
    },

    hideList() {
      this.showList = false
      this.showType = false
    },
    nameInput(event) {
      console.log(event)
      let value = event.target.value
      let regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.$nextTick(function () {
            this.serviceAreaName = value.replace(/\s+/g, '').replace(regStr, '');
            this.getArrayByName(this.serviceAreaList, this.serviceAreaName);
          }
      )
    },

    contentInput(event) {
      let value = event.target.value
      let regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.$nextTick(function () {
            this.content = value.replace(/\s+/g, '').replace(regStr, '');
            if (this.content) {
              this.canBtn1 = true
            } else {
              this.canBtn1 = false
            }
          }
      )
    },
    nodata() {
    },

    getArrayByName(list, keyWord) {
      const result = [];
      for (const key in list) {
        if ((list[key].serviceAreaName).indexOf(keyWord) >= 0) {
          list[key].show = true;
          if (list[key].show) {
            result.push(list[key])
          }
        } else {
          list[key].show = false;
        }
      }
      this.showList0 = result.length > 0;
    },

    chooseService(item) {
      this.serviceAreaCode = item.serviceAreaCode
      this.serviceAreaName = item.serviceAreaName
      this.showList = false
    },


    submit: throttle(function () {
      let that = this;
      if (!this.feedbackType) {
        uni.showToast({
          title: '请选择意见类型',
          icon: "none"
        });
        return
      }
      if (!this.content) {
        uni.showToast({
          title: '请输入意见内容',
          icon: "none"
        });
        return;
      }
      if (that.photoArray.length > 0) {
        uni.showLoading({
          title: '上传中',
          mask: true
        });
        for (let i = 0; i < that.photoArray.length; i++) {
          uni.uploadFile({
            url: HOSTURL + 'storage/upload',
            method: 'POST',
            filePath: that.photoArray[i],
            name: 'file',
            header: {'X-Litemall-Token': wx.getStorageSync('token')},
            success: response => {
              let res = JSON.parse(response.data)
              this.picList['feedbackPic0' + (i + 1)] = res.data.url
              that.upLoadTimes++;
              if (that.upLoadTimes == that.photoArray.length) {
                that.feedbackAdd()
              }
            },
            fail: function (res) {
              uni.showToast({
                title: '上传失败',
                icon: 'none'
              });
            },
            complete: function (res) {
              uni.hideLoading();
            }
          });
        }
      } else {
        that.feedbackAdd()
      }

    }),

    feedbackAdd() {

      let data = {
        userId: wx.getStorageSync('userId'),
        serviceAreaCode: this.serviceAreaCode,
        feedbackType: this.feedbackType,
        content: this.content,
        ...this.picList,
      };
      feedbackAdd(data).then(res => {
        uni.hideLoading();
        uni.showToast({
          title: '提交成功，感谢您的支持',
          icon: "none"
        });

        setTimeout(() => {
          uni.navigateBack();
        }, 1000);

      });
    },
    getAllList() {
      let that = this
      getAllServiceAreaList({}).then(res => {
        res.data.forEach(item => {
          item.show = true
        })
        that.serviceAreaList = res.data

      });
    },

  },
  onLoad() {
    this.getAllList()
  }
}
</script>

<style lang="scss" scoped>
.feedback-view {
  padding: 10rpx 20rpx;
  height: 100vh;

  .item-title {

  }

  .item-title1 {
    margin-left: 22rpx;
  }

  .item0-view {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-top: 20rpx;
    position: relative;

    .type-view0 {
      overflow: auto;
      max-height: 500rpx;
      flex-direction: column;

    }

    .type-view {
      width: 560rpx;
      margin-top: 10rpx;
      position: absolute;
      border-radius: 20rpx;
      background: white;
      padding: 20rpx 25rpx;
      box-shadow: 0 10rpx 10rpx 5rpx rgba(0, 0, 0, 0.1);
      z-index: 100;
      display: flex;

      .view-name {
        border-radius: 25rpx;
        width: 180rpx;
        height: 50rpx;
        line-height: 50rpx;
        text-align: center;
        margin-right: 20rpx;
        background: #f2f2f2;
        color: #999999;
        box-sizing: border-box;
      }

      .view-name0 {
        box-sizing: border-box;
        background: white;
        color: #3388ff;
        border: #3388ff solid 1rpx;
      }

      .address-item {
        height: 70rpx;
        line-height: 70rpx;
        border-bottom: 1rpx solid #e6e6e6;

        &:last-child {
          border-bottom: none;
        }

        .address-desc {
          font-size: 24rpx;
          color: #666666;
        }
      }

    }
  }

  .view-desc {
    margin: 20rpx 0;

    .input-body {
      position: relative;

      .input-placeholder {
        pointer-events: none;
        position: absolute;
        top: 30rpx;
        line-height: 30rpx;
        left: 20rpx;
        display: flex;
        align-items: end;
        color: #999999;

        image {
          width: 27rpx;
          height: 27rpx;
          margin-right: 14rpx;
        }

      }


    }

    .input-desc {
      background: white;
      border-radius: 20rpx;
      width: 100%;
      height: 330rpx;
      padding: 30rpx 20rpx;
      margin-top: 20rpx;
      line-height: 30rpx;

    }

    .p-view {
      font-size: 50rpx;

      //width: 16rpx;
      //height: 8rpx;
      //background-image: url("//img10.360buyimg.com/imgzone/jfs/t1/170163/12/38107/175/64b0f241F3adef685/35a8703ef7f78179.png");
      //background-repeat: no-repeat;
      //background-size: 100% 100%;
    }
  }

  .tip-class {
    margin: 20rpx;
    color: #999999;
    font-size: 22rpx;
  }

  .item-title:before {
    content: '*';
    color: #F34242;
    margin-right: 10rpx;
  }

  .item-value {
    background: white;
    width: 560rpx;
    height: 60rpx;
    line-height: 60rpx;
    border-radius: 30rpx;
    font-size: 22rpx;
    padding: 0 20rpx 0 25rpx;
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  .input-item {
    width: 90%;
  }

  .arrow-down {
    width: 16rpx;
    height: 8rpx;
    background-image: url("//img10.360buyimg.com/imgzone/jfs/t1/114415/13/36593/177/64b0f241Ffa21b640/750822f2d67956f9.png");
    background-repeat: no-repeat;
    background-size: 100% 100%;
  }

  .arrow-up {
    width: 16rpx;
    height: 8rpx;
    background-image: url("//img10.360buyimg.com/imgzone/jfs/t1/170163/12/38107/175/64b0f241F3adef685/35a8703ef7f78179.png");
    background-repeat: no-repeat;
    background-size: 100% 100%;
  }

  .up-img-view {
    background: white;
    border-radius: 20rpx;
    padding: 30rpx;
    margin-top: 20rpx;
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
    background: #999999;
    border-radius: 10rpx;
    margin: 20rpx calc(50% - 250rpx) calc(env(safe-area-inset-bottom) + 38rpx);
  }

  .ok-btn0 {
    background: #3388ff;
  }

  .ok-btn1 {
    color: white;
    text-align: center;
    line-height: 70rpx;
    font-size: 28rpx;
  }

}

</style>
