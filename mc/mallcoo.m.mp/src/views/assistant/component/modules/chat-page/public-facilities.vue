<template>
  <div class="main">
    <div class="header">
      <div class="left" @click="showPhoneList">
        <img class="left_img" :src="messageObj.icon" mode="aspectFit|aspectFill|widthFix" />
        <div class="left_title">{{ messageObj.name }}</div>
        <div class="left_phone">
          <img class="phone_img" src="https://i1.mallcoo.cn/sp_mall/73p17444-70f2-4914-9d7b-26868eb11243.png" />
          电话
        </div>
      </div>
      <div class="right" @click="gotoPage" :data-url="`${domain}a/content/${mallId}/service/index`">
        <div class="tips">更多服务</div>
        <img class="img" src="https://i1.mallcoo.cn/sp_mall/72kfe661-b2d5-4291-9e54-34f56f29878e.png" />
      </div>
    </div>
    <div class="bottom" @touchmove.stop>
      <div class="bottom_left" :style="listHeight ? 'height:' + listHeight : ''">
        <div class="left_main" v-if="floorListArray.length > 0">
          <div
            @click="changeFloor"
            :data-id="'全部'"
            :data-index="-1"
            :class="['floor_items', currentFloorIndex == -1 ? 'actives' : currentFloorIndex == 0 ? 'actives_up' : '']"
          >
            全部
          </div>
          <div
            @click="changeFloor"
            :data-id="item.floorID"
            :data-index="index"
            :key="index"
            :class="[
              'floor_items',
              currentFloorIndex == index ? 'actives' : currentFloorIndex == index - 1 ? 'actives_down' : currentFloorIndex == index + 1 ? 'actives_up' : '',
            ]"
            v-for="(item, index) in floorListArray"
          >
            {{ item.floorName }}
          </div>
        </div>
      </div>
      <div class="bottom_right" :style="listHeight ? 'height:' + listHeight : ''">
        <div ref="bottom_top_main">
          <template v-for="(aItem, index) in showArray">
            <div class="location_main" :key="index" v-if="(currentFloorId == aItem.floorID || currentFloorId == '全部') && index < 3">
              <div class="location_title">
                <div class="location_title_floor">
                  <img class="location_img" src="https://i1.mallcoo.cn/sp_mall/71p17c38-4082-4c12-993b-536816c31fe1.png" />
                  {{ aItem.blockName ? aItem.blockName + " " : "" }}{{ aItem.floorName }}
                </div>
                <div
                  class="nav"
                  v-if="aItem.hasLocationInfo"
                  @click="gotoPage"
                  :data-url="`${domain}a/map/${mallId}/shop/p0#p=p1&mode=shop&fid=${aItem.floorID}&searchType=3&searchVal=${aItem.shopID}`"
                >
                  <img
                    class="nav_img"
                    src="https://i1.mallcoo.cn/sp_mall/7cp7f5e8-b973-4dd8-9d98-ba0669155f1b.png"
                    mode="aspectFit|aspectFill|widthFix"
                    lazy-load="false"
                    binderror=""
                    bindload=""
                  />
                  到这去
                </div>
              </div>
              <div class="location_desc">{{ aItem.frontTitle }}</div>
            </div>
          </template>
        </div>
        <div id="bottom_bt_main">
          <template v-for="(aItem, index) in showArray">
            <div class="location_main" v-if="(currentFloorId == aItem.floorID || currentFloorId == '全部') && index >= 3" :key="index">
              <div class="location_title">
                <div class="location_title_floor">
                  <img class="location_img" src="https://i1.mallcoo.cn/sp_mall/71p17c38-4082-4c12-993b-536816c31fe1.png" />
                  {{ aItem.blockName ? aItem.blockName + " " : "" }}{{ aItem.floorName }}
                </div>
                <div
                  class="nav"
                  v-if="aItem.hasLocationInfo"
                  @click="gotoPage"
                  :data-url="`${domain}a/map/${mallId}/shop/p0#p=p1&mode=shop&fid=${aItem.floorID}&searchType=3&searchVal=${aItem.shopID}`"
                >
                  <img
                    class="nav_img"
                    src="https://i1.mallcoo.cn/sp_mall/7cp7f5e8-b973-4dd8-9d98-ba0669155f1b.png"
                    mode="aspectFit|aspectFill|widthFix"
                    lazy-load="false"
                    binderror=""
                    bindload=""
                  />
                  到这去
                </div>
              </div>
              <div class="location_desc">{{ aItem.frontTitle }}</div>
            </div>
          </template>
        </div>
      </div>
    </div>
    <div class="bottom_text">
      <span class="" v-if="message.ui.content" decode>{{ message.ui.content }}</span>
      <div class="text_loading" v-if="!message.ui.content && message.timeNum > message.timeNow && message.ui.mcObj.success">
        <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
      </div>
    </div>
    <action-sheet v-model="selectTelShow" :actions="actions" @select="callPhone" />
  </div>
</template>

<script>
import { formatImgUrl } from "@/utils/img"
import { ActionSheet } from "vant"
export default {
  components: { ActionSheet },
  props: {
    message: {
      type: Object,
      default() {
        return {
          ui: {
            content: "",
            mcObj: {
              success: false,
            },
          },
        }
      },
    },
  },
  data() {
    return {
      newMessageId: 0,
      messageObj: {},
      currentFloorId: "全部",
      currentFloorIndex: -1,
      unread: false,
      scrollId: "",
      listHeight: 0,
      showArray: [],
      domain: process.env.VUE_APP_WEIXIN_DOMAIN,
      mallId: 0,
      floorListArray: [],
      listArray: [],
      selectTelShow: false,
      actions: [],
    }
  },
  computed: {},
  watch: {},
  methods: {
    showPhoneList() {
      this.selectTelShow = true
    },
    callPhone(item) {
      console.log(item)
      let link = document.createElement("a")
      link.href = "tel:" + item.name
      link.click()
    },
    changeFloor(e) {
      this.currentFloorId = e.currentTarget.dataset.id
      this.currentFloorIndex = e.currentTarget.dataset.index
    },
    gotoPage(e) {
      this.$emit("gotoPage", e.currentTarget.dataset.url)
    },
    getHeight() {
      let clientHeight = this.$refs["bottom_top_main"].clientHeight
      this.listHeight = `calc(${clientHeight}px + 25px + 18px)`
    },
    handleData(data) {
      data.icon = data.icon.includes("http") ? data.icon : formatImgUrl(data.icon)
      if (this.showArray.length > 0) return data
      let listArray = []
      let floorListArray = []
      data.locationModels.forEach(element => {
        floorListArray.push(element)
        element.locationModelItems.forEach(item => {
          listArray.push(item)
        })
      })
      this.showArray = listArray
      this.listArray = listArray
      this.floorListArray = floorListArray
      this.actions = data.serviceLineItems.map(item => {
        return {
          name: item.callNum,
        }
      })
      this.$nextTick(() => {
        this.getHeight()
      })
      return data
    },
  },
  created() {
    this.mallId = this.$route.query.mallId
    // this.getList()
    console.log(this.message)

    this.messageObj = this.handleData(this.message.ui.mcObj.convenience)
  },
  mounted() {},
  beforeCreate() {},
  beforeMount() {},
  beforeUpdate() {},
  updated() {},
  beforeDestroy() {},
  destroyed() {},
  activated() {},
}
</script>
<style lang="scss" scoped>
@function r2p($args) {
  @return ($args/2);
}

.main {
  width: 75.2vw;
  background: #fff;
  border-radius: r2p(24px);
  overflow: hidden;

  .header {
    padding: r2p(15px) r2p(24px);
    display: flex;
    align-items: center;
    justify-content: space-between;
    border-bottom: 1px solid rgba(236, 236, 236, 1);

    .left {
      display: flex;
      align-items: center;

      .left_img {
        width: r2p(46px);
        height: r2p(46px);
      }

      .left_title {
        font-family: PingFangSC-Regular;
        font-size: r2p(32px);
        color: #191919;
        letter-spacing: 0;
        line-height: r2p(46px);
        font-weight: 400;
        margin-left: r2p(12px);
      }

      .left_phone {
        display: flex;
        align-items: center;
        justify-content: center;
        font-family: PingFangSC-Regular;
        font-size: r2p(18px);
        color: #f5a623;
        letter-spacing: 0;
        margin-left: r2p(12px);
        font-weight: 400;
        background: rgba(244, 167, 0, 0.1);
        border-radius: r2p(14px);
        width: r2p(67px);
        height: r2p(28px);
        line-height: r2p(25px);

        .phone_img {
          width: r2p(13px);
          height: r2p(15px);
          margin-right: r2p(3px);
        }
      }
    }

    .right {
      display: flex;
      align-items: center;

      .tips {
        font-family: PingFangSC-Regular;
        font-size: r2p(20px);
        color: #999999;
        letter-spacing: 0;
        text-align: center;
        font-weight: 400;
        margin-right: r2p(3px);
      }

      .img {
        width: r2p(10px);
        height: r2p(15px);
      }
    }
  }

  .bottom {
    display: flex;
    min-height: 160px;

    .bottom_left {
      width: r2p(75px);
      background: #f7f7f7;
      overflow: auto;

      .left_main {
        background: #fff;
      }

      .actives_up {
        border-radius: 0 0 r2p(12px) 0;
      }

      .actives_down {
        border-radius: 0 r2p(12px) 0 0;
      }

      .floor_items {
        width: r2p(75px);
        height: r2p(69px);
        font-family: PingFangSC-Regular;
        font-size: r2p(24px);
        letter-spacing: 0;
        text-align: center;
        background: #f7f7f7;
        line-height: r2p(38px);
        color: #999999;
        font-weight: 400;
        display: flex;
        align-items: center;
        justify-content: center;
      }

      .actives {
        background: #fff;
        color: #333333;
      }
    }

    .bottom_right {
      flex: 1;
      padding: r2p(18px);
      overflow: auto;

      .location_main {
        padding: r2p(18px);
        border-bottom: 1px solid rgba(236, 236, 236, 1);
        border-radius: r2p(12px);
        margin-bottom: r2p(20px);

        .location_desc {
          font-family: PingFangSC-Regular;
          font-size: r2p(24px);
          color: #444444;
          letter-spacing: 0;
          font-weight: 400;
          line-height: 1.2;
          margin-top: r2p(20px);
        }
      }

      .location_title {
        display: flex;
        align-items: center;
        justify-content: space-between;

        .nav {
          font-family: PingFangSC-Semibold;
          font-size: r2p(20px);
          color: #f4a700;
          letter-spacing: 0;
          font-weight: 600;
          display: flex;
          align-items: center;
          justify-content: space-between;

          .nav_img {
            width: r2p(19px);
            height: r2p(21px);
            margin-right: r2p(7px);
          }
        }

        .location_img {
          width: r2p(18px);
          height: r2p(26px);
          margin-right: r2p(18px);
        }

        font-family: PingFangSC-Regular;
        font-size: r2p(24px);
        color: #000000;
        letter-spacing: 0;
        line-height: r2p(28px);
        font-weight: 400;
      }
    }
  }
}

.bottom_right_scroll_view {
  max-height: r2p(450px);
}

.bottom_text {
  font-family: PingFangSC-Regular;
  font-size: r2p(30px);
  color: #333333;
  letter-spacing: 0;
  line-height: r2p(40px);
  font-weight: 400;
  padding-top: r2p(16px);
  border-top: r2p(1px) solid #e5e6e8;
  // border: none;
  padding: r2p(16px);
}

.text_loading {
  width: r2p(40px);
  height: r2p(40px);

  image {
    width: 100%;
    height: 100%;
  }
}

.location_title_floor {
  display: flex;
}
</style>
