<template>
  <view>
    <mc-head title="公共服务"></mc-head>
    <view class="service_index" :style="wrapStyle">
      <view class="container">
          <view class="sidebar-fixed" :style="'height:'+sidebarHeight+'px;'">
              <scroll-view class="sidebar" scroll-y="true" style="height : 100%;"> <!-- Sidebar icons -->
                  <view :class="'icon ' + (item.isChecked ? 'cur' : '')" v-for="(item, index) in svLists" :data-svid="item.ItemID" :data-index="index" :key="index" @click="gotoDetail">
                      <image :src="item.Icon"></image>
                      <view class="icon-name">
                          {{item.Name}}
                      </view>
                  </view>
              </scroll-view>
          </view>
          <view class="content">
              <scroll-view v-if="svData.IsUseBlock" class="swiper-box" scroll-x="true" :current='indexNum' :scroll-left="scrollLeft" scroll-with-animation="true">
                  <view class="block-selector">
                      <view :class="'block-btn '+ (item.isChecked ? 'block-btn-cur' : '')" v-for="item in svData.BlockModels" :key="index" :data-bindex="index" :data-bid="item.ID" @click="gotoBlockDetail">{{item.Name}}</view>
                  </view>
              </scroll-view>
              <scroll-view v-if="svData.IsUseFloor" class="swiper-box" scroll-x="true" :current='indexNum' :scroll-left="scrollLeft" scroll-with-animation="true">
                  <view class="floor-selector">
                      <view :class="'floor-button ' + (allTopFloorListChecked ? 'active' : '')" @click="gotoFloorDetail">全部</view>
                      <view class="'floor-button ' + (item.isChecked ?'active' : '')" v-for="item in svData.FloorItems" :key="index" :data-flindex="index" :data-flid="item.ID" @click="gotoFloorDetail">{{item.Name}}</view>
                  </view>
              </scroll-view>
              <view class="floor-content">
                  <image v-if="svData.Photo!=''" class="floor-content-img" :src="svData.Photo" mode="widthFix"></image>
                  <view class="floor-item">
                      <view class="floor-title">
                          <view class="floor-title-left">{{svData.Name}}</view>
                          <image class="floor-title-img" :src="svData.Icon"></image>
                      </view>
                      <view class="floor-remark">{{svData.Remark}}</view>

                      <view bindtap='openPhoneModal'>
                          <view class="floor-tell" v-for="item in svData.ServiceLineItems" :key="index">
                              <view class="floor-tell-icon iconfont icontubiao210"></view>
                              <text>{{item.CallNum}}</text>
                          </view>
                          <mc-phonemodal :isShow="isShowPhoneModal" :phone="svData.strPhoneArr" bind:close="closePhoneModal"></mc-phonemodal>
                      </view>
                      <view class="item" v-for="item in svData.floorList" :data-flid="item.FloorID" :key="index">
                          <view class="floor-line" v-if="!item.isHideFloorID">
                              <view class="line"></view>
                              <view class="title">{{item.FloorName}}</view>
                              <view class="line"></view>
                          </view>
                          <view class="room-list">
                              <view class="room-item">
                                  <view class="location-item">
                                      <view class="item-icon-left iconfont iconlocation"></view>
                                      <view class="room-item-name">{{svData.Name}}</view>
                                      <view class="item-icon-right iconfont iconbianzu" v-if="item.IsHasLocationInfo || item.ShopID == 0"></view>
                                      <view class="room-item-status" v-if="item.IsHasLocationInfo || item.ShopID == 0" :data-url="item.mapUrl" data-tap="gotoPage" @tap="tapProxy">到这去</view>
                                  </view>
                                  <view class="flitem-introduce">{{item.FrontTitle}}</view>
                              </view>
                          </view>
                      </view>
                      <view class="sv-nodes" v-if="svData.RelatedServiceType && svData.RelatedServiceType!=0">
                          <view class="sv-nodes-title">相关服务</view>
                          <view class="sv-nodes-content" v-if="svData.RelatedServiceType==1">{{svData.RelatedServiceContent}}</view>
                          <image :src="svData.RelatedServiceContent" mode="widthFix" v-if="svData.RelatedServiceType==2"></image>
                      </view>

                      <!-- 加载中，加载完毕，暂无数据 -->
                      <view v-if="hasNoDataText" style="height:calc(100% - 88rpx);background:#f4f4f4;">
                          <view class="inner" style="top:30%;">
                              <image src="https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/no-data.png"></image>
                              <view class="state font16">空空如也哦...</view>
                          </view>
                      </view>
                  </view>
              </view>
          </view>
      </view>
  </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        svLists: [],//业态列表
        svData: [],//详细信息
        svDataFloorList: [],//初始化的具体地理信息
        scrollLeft: 0,
        itemID: 0,//业态id
        hasNoDataText: false,//暂无数据
        allTopFloorListChecked: true,//楼层全部高亮
        curBlockID: 0, //当前显示的街区id
        sidebarHeight: this.$store.getters.windowHeight - this.$store.getters.statusBarHeight - 44,
        topValue: this.$store.getters.systemInfo.statusBarHeight + 44,
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'appId']),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      //获取页面高度用于scroll分页加载
      this.svLists=[],
      this.itemID=options.convenienceId ? options.convenienceId : 0
    },

    onShow(){
      this.getList()
    },

    methods: {
      //获取左边类别列表
      async getList() {
        const res = await this.$axios({
          url: 'api/content/Common/GetMallServiceModules',
          data: {
            MallID: this.$store.getters.mid,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var list = res.d;
          var curItemIdIndex = 0
          if(list && Array.isArray(list)) {
            list.forEach((item, index) => {
              let arrdata = item;
              let img = this.$common.formatImgUrl(arrdata.Icon, 106, 106, 3, 100, 'png');
              arrdata.Icon = img;
              if (index == 0 && this.itemID == 0) {
                curItemIdIndex = index
                arrdata.isChecked = true;
              } else if(arrdata.ItemID == this.itemID) {
                curItemIdIndex = index
                arrdata.isChecked = true;
              }else {
                arrdata.isChecked = false;
              }
              list[index] = arrdata;
            })
          }
          this.svLists=list
          this.itemID=list.length > 0 ? list[curItemIdIndex].ItemID : 0
          
          this.gotoDetail()
        } else {
          if (res.Code === 320) {
            this.$common.goAuthPage({ url: this.pageUrl })
            return false
          }
          if(res.e){
            this.$common.showToast(res.e)
          }
        }
      },

      //显示服务详情
      async gotoDetail(e) {
        let itemID = 0;
        if (typeof e === 'undefined') {
          itemID = this.itemID;
        } else {
          itemID = e.currentTarget.dataset.svid;
        }
        
        //修改左侧类别选中项的属性值
        let svLists = this.svLists;
        for (let i = 0; i < svLists.length; i++) {
          var arrdata = svLists[i];
          if (itemID == arrdata.ItemID) {
            arrdata.isChecked = true;
          } else {
            arrdata.isChecked = false;
          }
          svLists[i] = arrdata;
        }
        this.svLists=svLists
        this.allTopFloorListChecked=true
        //获取当前业态下的所有楼层信息
        const res = await this.$axios({
          url: 'api/content/Common/GetMallModuleItem',
          data: {
            MallID: this.$store.getters.mid,
            ItemID: itemID,
          },
        })
        if (res != null && res.d != null) {
          let item = res.d;
          //修改选中街区的属性
          let bindex = 0;
          let bid = 0;
          let topBlockModels = item.BlockModels;
          for (let i = 0; i < topBlockModels.length; i++) {
            if (bindex == i) {
              bid = topBlockModels[i].ID
              topBlockModels[i].isChecked = true;
              item.FloorItems = topBlockModels[i].FloorItems;
            } else {
              topBlockModels[i].isChecked = false;
            }
          }
          item.BlockModels = topBlockModels;
          if (item.IsUseBlock) {
          }
          //拼接电话号码
          let strPhoneArr = item.ServiceLineItems.map(item => {
            // 移除CallNum中的所有连字符
            return item.CallNum.replace(/-/g, '');
          }).join(',');
          item.strPhoneArr = strPhoneArr;
          let floorList = item.IsUseFloor ? item.LocationItems.sort((a, b) => a.FloorID - b.FloorID) : [];
          floorList = this.dealFloorListData(floorList);
          item.floorList = floorList.length > 0 ? floorList.filter(a => a.BlockID == bid) : [];
          item.Photo = !this.$common.isNullOrEmpty(item.Photo) ? this.$common.formatImgUrl(item.Photo, 640, 300, 1) : '';
          item.Icon = this.$common.formatImgUrl(item.Icon, 106, 106, 3, 100, 'png')
          item.RelatedServiceContent = item.RelatedServiceType == 2 ? this.$common.formatImgUrl(item.RelatedServiceContent, 640, 300, 1) : item.RelatedServiceContent;
          this.curBlockID=bid,
          this.svData=item,
          this.itemID=itemID,
          this.svDataFloorList=floorList
          console.log(item)
        }else{
          if (res.Code == 320) { this.$common.goAuthPage(this.pageUrl); return false; }
          this.$common.showToast(res.e);
        }
      },
      //处理公共设施地理位置数据
      dealFloorListData(locations) {
        // 辅助对象，用于跟踪每个FloorID的出现次数
        const floorIDCount = {};
        // 遍历数组，为具有相同FloorID的第二条数据添加isHideFloorID属性
        if (!!locations) {
          return locations.map(item => {
            //地图的URL
            if (item.IsHasLocationInfo) {
              item.mapUrl = this.domain + 'a/map/' + this.$store.getters.mid + '/shop/p0#p=p1&mode=shop&fid=' + item.FloorID + '&searchType=3&searchVal=' + item.ShopID
            }else if(item.ShopID == 0) {
              item.mapUrl = this.domain + 'a/map/' + this.$store.getters.mid + '/shop/p0#p=p1&mode=shop&fid=' + item.FloorID + '&searchType=0&searchVal=' + item.Facility
            }
            // 如果当前FloorID未出现过，初始化计数为1 ShopID
            if (!floorIDCount[`${item.BlockID}-${item.FloorID}`]) {
              floorIDCount[`${item.BlockID}-${item.FloorID}`] = 1;
              return item;
            } else {
              // 如果FloorID已出现过，增加计数
              floorIDCount[`${item.BlockID}-${item.FloorID}`] += 1;
              // 当计数为2时，表示这是第二次出现，添加isHideFloorID属性
              if (floorIDCount[`${item.BlockID}-${item.FloorID}`] >= 2) {
                return { ...item, isHideFloorID: true };
              } else {
                return item;
              }
            }
          });
        } else {
          return null;
        }
      },
      //点击街区显示该街区所有楼层及设施
      gotoBlockDetail(e) {
        let bindex = 0;//街区index
        let bid = 0;
        let fid = 0;
        let curData = this.svData;
        let curFloorList = this.svDataFloorList;
        if (typeof e === 'undefined') {

        } else {
          bindex = e.currentTarget.dataset.bindex;
          bid = e.currentTarget.dataset.bid;
        }
        this.allTopFloorListChecked= true
        //修改街区选中心的属性值
        let topBlockModels = this.svData.BlockModels;
        curFloorList=curFloorList.filter(item => item.BlockID == bid);
        for (let i = 0; i < topBlockModels.length; i++) {
          if (bindex == i) {
            topBlockModels[i].isChecked = true;
            curData.FloorItems = topBlockModels[i].FloorItems.length>0?topBlockModels[i].FloorItems.map(item => {
              // 返回一个新的对象，其中isChecked属性被设置为false
              return { ...item, isChecked: false };
            }):[];
            curData.floorList = curData.floorList.length > 0 ? curData.floorList.filter(item => item.BlockID == topBlockModels[i].ID) : curFloorList;
          } else {
            topBlockModels[i].isChecked = false;
            curData.floorList = curFloorList;
          }
        }
        //初始化楼层的数据
        let thisFloorList = curData.floorList.map((item, index) => {
          // 给第一条数据添加属性isCheck: true
          if (index === 0) {
            return { ...item, isCheck: true };
          } else {
            // 给其他数据添加属性isCheck: false
            return { ...item, isCheck: false };
          }
        });
        curData.floorList = thisFloorList;

        curData.BlockModels = topBlockModels;
        this.curBlockID=bid,
        this.svData=curData
      },
      //点击楼层显示该楼层所有设施
      gotoFloorDetail(e) {
        let findex = 0;//楼层id
        let fid = 0;
        let bid = this.curBlockID;
        let curData = this.svData;
        let curFloorList = this.svDataFloorList;
        if (typeof e === 'undefined') {

        } else {
          fid = e.currentTarget.dataset.flid;
          findex = e.currentTarget.dataset.flindex;
          bid = this.curBlockID;
        }
        //修改选中楼层的属性
        let topFloorList = this.svData.FloorItems;
        for (let i = 0; i < topFloorList.length; i++) {
          if (findex === i) {
            topFloorList[i].isChecked = true;
            this.allTopFloorListChecked=false
          } else {
            topFloorList[i].isChecked = false;
          }
        }
        //当点击全部楼层时，高亮显示全部
        if (this.$common.isNullOrEmpty(findex)) {
          this.allTopFloorListChecked=true
        }

        curData.FloorItems = topFloorList;
        curFloorList=curFloorList.filter(item => item.BlockID == bid);
        let floorList = !this.$common.isNullOrEmpty(fid) ? curFloorList.filter(item => item.FloorID == fid) : curFloorList;
        curData.floorList = floorList;
        this.svData=curData
      },
      // 打开电话弹窗
      openPhoneModal() {
        this.isShowPhoneModal= true
      },
      // 关闭电话弹窗
      closePhoneModal() {
        this.isShowPhoneModal=false
      },
    },
  }
</script>
<style scoped>
  page {
    background:#fff;
    height: 100%;
    background-size: cover;
  }
</style>
<style lang="scss" scoped>
.service_index {
  border-top: 1px solid #ececec;
}
.service_index .servicelist .item text {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.service_index .hdpic {
  width: 100%;
  height: 400rpx;
}

.service_index .container {
  display: flex;
  font-family: sans-serif;
}

.sidebar-fixed {
  position: fixed;
  left: 0;
  z-index: 2;
}

.sidebar {
  width: 160rpx;
  background-color: $bg-pg;
  padding: 1rpx 0;
  color: $text-lv2;
  .icon {
    width: 160rpx;
    padding: 20rpx 0;
    text-align: center;
  }
  .icon-name {
    margin-top: 5rpx;
  }
  .cur {
    background-color: $bg-preblock;
  }
  .icon image {
    width: 80rpx;
    height: 80rpx;
  }
}

.content {
  height: 100%;
  margin-left: 160rpx;
}

.block-selector {
  display: flex;
  justify-content: space-between;
  margin: 0 20rpx 10rpx 0;
  color: #999;
  font-weight: 400;
  .block-btn {
    font-size: 32rpx;
    min-width: 118rpx;
    margin-right: 20rpx;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .block-btn-cur {
    position: relative;
    color: $text-lv1;
    font-weight: 500;
    height: 74rpx;
    &::after{
      content: '';
      display: block;
      position: absolute;
      left: 50%;
      bottom: 0;
      transform: translate(-50%, 0);
      border-radius: 3px;
      width: 60rpx;
      height: 3px;
      background-image: $bg-btn;
    }
  }
}

.swiper-box {
  width: 550rpx;
  height: 74rpx;
  white-space: nowrap;
  margin-left: 20rpx;
  &:nth-child(1){
    border-bottom: 1px solid $line-split;
  }
}
.floor-selector {
  display: flex;
  justify-content: space-between;
  padding: 20rpx 10rpx 10rpx 0;
}

.floor-button {
  padding: 5px 15px;
  border-radius: 15px;
  font-size: 28rpx;
  width: 120rpx;
  text-align: center;
  color: $text-lv2;
}

.floor-button.active {
  background-image: $bg-btn;
  color: $text-btn;
}

.floor-content {
  padding: 30rpx;
  .floor-content-img {
    width: 100%;
    height:auto;
    border-radius:16rpx;
  }
}

.floor-item {
  margin-bottom: 10px;
  .item {
    padding: 8rpx 0;
  }
  .floor-remark{
    color:#999;
    font-size: 28rpx;
    padding-bottom: 30rpx;
    white-space: pre-wrap;
    width: 530rpx;
  }
  .floor-tell{
    display: flex;
    font-size: 28rpx;
    padding-bottom: 20rpx;
    .floor-tell-icon{
      color:#DDD;
      padding-right: 10rpx;
    }
    text{
      color: $theme-color;
    }
  }
  .sv-nodes {
    padding: 10rpx 20rpx;
    color: #999;
    .sv-nodes-title {
      font-size: 28rpx;
      color: #444;
      line-height: 50rpx;
    }
    image {
      width: 100%;
      height: auto;
    }
  }
}

.floor-title {
  display: flex;
  align-items: center;
  font-weight: bold;
  font-size: 32rpx;
  margin: 20rpx 0;
  justify-content: space-between;
  .floor-title-left {
    white-space: nowrap; /* 防止自动换行 */
    overflow: hidden; /* 隐藏超出容器的文本 */
    text-overflow: ellipsis;
    width: 450rpx;
  }
  .floor-title-img {
    width: 40rpx;
    height: 40rpx;
    float: right;
  }
}

.floor-line {
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 10px 0;
  .line {
    flex: 1;
    height: 1px;
    background-color: $line-split;
  }
  .title {
    font-size: 24px;
    color: $text-lv1;
    padding: 0 10px;
    position: relative;
    z-index: 1;
  }
}

.room-list {
  padding: 10px;
  position: relative;
  border-radius: 12rpx;
  background: $bg-preblock;
  width: 530rpx;
  min-height: 140rpx;
  box-shadow: 0px 0rpx 32rpx 0rpx rgba(0, 0, 0, 0.06);
  display: flex;
  flex-direction: column;
  justify-content: center;
  margin-top: 10rpx;
  color: $text-lv1;
  font-size: 28rpx;
  font-weight: 400;
  .room-item {
    position: relative;
    justify-content: center;
    flex-direction: column;
    border-radius: 12rpx;
    padding: 0 10rpx;
    min-height: 140rpx;
    z-index: 1;
    .location-item {
      display: flex;
      .item-icon-left {
        color: $theme-color;
        font-size: 40rpx;
        margin: -4rpx;
      }
      .room-item-name {
        font-size: 28rpx;
        word-break: break-all;
        width: 322rpx;
        white-space: nowrap; /* 防止自动换行 */
        overflow: hidden; /* 隐藏超出容器的文本 */
        text-overflow: ellipsis;
        margin: 0 6rpx;
      }
      .item-icon-right {
        color: $theme-color;
        font-size: 26rpx;
        margin: 3rpx 6rpx 0 0;
      }

      .room-item-status {
        font-size: 24rpx;
        color: $theme-color;
        font-weight: 600;
      }
    }
    .flitem-introduce {
      color: $text-lv2;
      margin: 10rpx 0;
      width: 480rpx;
    }
  }
}

</style>
