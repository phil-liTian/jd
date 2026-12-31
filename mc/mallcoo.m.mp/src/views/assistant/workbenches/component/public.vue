<!-- eslint-disable vue/no-use-v-if-with-v-for -->
<template>
  <div class="main">
    <div class="header">
      <div class="left" @click="showPhoneList">
        <img class="left_img" :src="messageObj.icon" />
        <div class="left_title">{{ messageObj.name }}</div>
        <div class="left_phone">
          <div class="iconfont icona-021_tubiao_dianhua"></div>
          电话
        </div>
      </div>
      <div class="right">
        <div class="tips">更多服务</div>
        <div class="iconfont icona-09_tubiao_xiayibu"></div>
      </div>
    </div>
    <div class="bottom">
      <div
        class="bottom_left"
        :style="{
          height: listHeight || '',
          width: floorListArray.length > 0 ? '' : '16px',
        }"
      >
        <div class="left_main" v-if="floorListArray.length > 0">
          <div
            @click.stop="changeFloor('全部', -1)"
            :class="[
              'floor_items',
              {
                actives: currentFloorIndex === -1,
                actives_up: currentFloorIndex === 0,
              },
            ]"
          >
            全部
          </div>
          <div
            v-for="(item, index) in floorListArray"
            :key="index"
            @click.stop="changeFloor(item.floorID, index)"
            :class="[
              'floor_items',
              {
                actives: currentFloorIndex === index,
                actives_down: currentFloorIndex === index - 1,
                actives_up: currentFloorIndex === index + 1,
              },
            ]"
          >
            {{ item.floorName }}
          </div>
        </div>
      </div>
      <div class="bottom_right_main">
        <div class="bottom_right" :style="{ height: listHeight || '' }" ref="scrollContainer">
          <div id="bottom_top_main" class="bottom_location_main" ref="bottomTopMain">
            <div
              v-for="(aItem, index) in showArray"
              :key="index"
              v-if="(currentFloorId === aItem.floorID || currentFloorId === '全部') && index < 3"
              class="location_main"
              :id="`floorId${aItem.floorID}`"
            >
              <send-btn
                :url="
                  `${domain}a/map/${mallId}/shop/p0#p=p1&mode=shop&fid=${aItem.floorID}&searchType=${aItem.shopID === 0 ? 0 : 3}&searchVal=${
                    aItem.shopID === 0 ? aItem.facility : aItem.shopID
                  }`
                "
              />
              <div class="location_title">
                <div class="location_left">
                  <div class="location_title_sub">
                    <div class="iconfont icona-022_tubiao_weizhi"></div>
                    <div>{{ (aItem.blockName ? aItem.blockName + " " : "") + aItem.floorName }}</div>
                  </div>
                  <div class="location_desc">{{ aItem.frontTitle }}</div>
                </div>
                <div
                  v-if="aItem.hasLocationInfo || aItem.shopID === 0"
                  class="nav"
                  :class="{ btnactive: activeNavItem === `${index}_nav` }"
                  @touchstart="handleTouchStart(`${index}_nav`)"
                  @touchend="handleTouchEnd()"
                >
                  <div class="iconfont icona-023_tubiao_daohang"></div>
                  到这去
                </div>
              </div>
            </div>
          </div>
          <div v-if="showArray.length > 3" id="bottom_bt_main" class="bottom_location_main">
            <div
              v-for="(aItem, index) in showArray"
              :key="index"
              v-if="(currentFloorId === aItem.floorID || currentFloorId === '全部') && index >= 3"
              class="location_main"
            >
              <send-btn
                :url="
                  `${domain}a/map/${mallId}/shop/p0#p=p1&mode=shop&fid=${aItem.floorID}&searchType=${aItem.shopID === 0 ? 0 : 3}&searchVal=${
                    aItem.shopID === 0 ? aItem.facility : aItem.shopID
                  }`
                "
              />
              <div class="location_title">
                <div class="location_left">
                  <div class="location_title_sub">
                    <img class="location_img" src="https://i1.mallcoo.cn/sp_mall/71p17c38-4082-4c12-993b-536816c31fe1.png" />
                    <div>{{ (aItem.blockName ? aItem.blockName + " " : "") + aItem.floorName }}</div>
                  </div>
                  <div class="location_desc">{{ aItem.frontTitle }}</div>
                </div>
                <div
                  v-if="aItem.hasLocationInfo || aItem.shopID === 0"
                  class="nav"
                  :class="{ btnactive: activeNavItem === `${index}_nav_bottom` }"
                  @touchstart="handleTouchStart(`${index}_nav_bottom`)"
                  @touchend="handleTouchEnd()"
                >
                  <div class="iconfont icona-023_tubiao_daohang"></div>
                  到这去
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
    <div class="bottom_text">
      <chat-text :ui="message.ui" :message="message"></chat-text>
    </div>
  </div>
</template>

<script>
// 导入通用工具函数
import common from "@/utils/common.js"
import sendBtn from "./send-btn.vue"
export default {
  name: "PublicFacilities",
  components: {
    "chat-text": () => import("./chat-text.vue"),
    sendBtn,
  },
  props: {
    message: {
      type: Object,
      default: () => ({}),
    },
    newMessageId: {
      type: [String, Number],
      default: 0,
    },
  },
  data() {
    return {
      messageObj: {},
      currentFloorId: "全部",
      currentFloorIndex: -1,
      unread: false,
      scrollId: "",
      listHeight: 0,
      showArray: [],
      listArray: [],
      domain: this.$store?.state?.globalData?.domain || "",
      mallId: this.$store?.state?.globalData?.mallId || "",
      floorListArray: [],
      convenienceId: "",
      rectHeight: 0,
      activeNavItem: null,
    }
  },
  watch: {
    message: {
      handler(newVal) {
        if (newVal?.ui?.mcObj?.convenience) {
          this.handleMessageObj(newVal)
        }
      },
      immediate: true,
      deep: true,
    },
  },
  mounted() {
    if (this.$store?.state?.globalData) {
      this.domain = this.$store.state.globalData.domain
      this.mallId = this.$store.state.globalData.mallId
    }
  },
  methods: {
    showPhoneList() {
      if (!this.messageObj.serviceLineItems || this.messageObj.serviceLineItems.length === 0) {
        return
      }

      const phoneNumbers = this.messageObj.serviceLineItems.map(item => item.callNum)
      const phoneList = phoneNumbers.map((phone, index) => `${index + 1}. ${phone}`).join("\n")
      const selectedIndex = window.confirm(`请选择要拨打的电话：\n${phoneList}\n\n点击确定拨打第一个号码，取消则不拨打`)

      if (selectedIndex) {
        this.callPhone(0)
      }
    },
    callPhone(index) {
      if (this.messageObj.serviceLineItems && this.messageObj.serviceLineItems[index]) {
        const phoneNumber = this.messageObj.serviceLineItems[index].callNum
        window.location.href = `tel:${phoneNumber}`
      }
    },
    changeFloor(id, index) {
      let showArray = []
      if (id === "全部") {
        showArray = this.listArray
      } else {
        showArray = this.listArray.filter(item => item.floorID === id)
      }

      this.currentFloorId = id
      this.currentFloorIndex = index
      this.showArray = showArray
    },
    handleMessageObj(message) {
      const messageCopy = JSON.parse(JSON.stringify(message))
      this.messageObj = this.handleData(messageCopy.ui.mcObj.convenience)
      this.convenienceId = messageCopy.ui.mcObj.convenienceId

      this.$nextTick(() => {
        this.getHeight()
      })
    },
    getHeight() {
      if (this.listHeight !== 0) return
      this.$nextTick(() => {
        const element = this.$refs.bottomTopMain
        if (element) {
          const rect = element.getBoundingClientRect()
          console.log(rect)
          this.rectHeight = rect.height
          this.listHeight = this.showArray.length <= 3 ? `calc(${rect.height}px + 18px)` : `calc(${rect.height}px + 50px + 30px)`

          if (this.message.timeNum > this.newMessageId) {
            this.$emit("setTop")
          }
        }
      })
    },
    handleData(data) {
      data.icon = common.formatImgUrl(data.icon)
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

      return data
    },
    handleTouchStart(itemId) {
      this.activeNavItem = itemId
    },
    handleTouchEnd() {
      setTimeout(() => {
        this.activeNavItem = null
      }, 150)
    },
  },
}
</script>

<style lang="scss" scoped>
// @import "@/static/iconfont.css"; // 替换为CSS导入

.main {
  // width: 301px;
  background: var(--chat-block-bg2);
  border-radius: 16px;
  overflow: hidden;

  .header {
    padding: 12px 16px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    border-bottom: 0.5px solid var(--split-line-color);
    background: transparent;

    .left {
      display: flex;
      align-items: center;

      .left_img {
        width: 24px;
        height: 24px;
        border-radius: 8px;
      }

      .left_title {
        font-family: PingFangSC-Regular;
        font-size: 19px;
        color: var(--text-color1);
        letter-spacing: 0;
        line-height: 24px;
        font-weight: 400;
        margin-left: 8px;
      }

      .left_phone {
        display: flex;
        align-items: center;
        justify-content: center;
        font-family: PingFangSC-Regular;
        font-size: 11px;
        color: var(--text-color1);
        letter-spacing: 0;
        margin-left: 8px;
        font-weight: 400;
        background: var(--btn-bg-color);
        border-radius: 10px;

        .iconfont {
          font-size: 11px;
          margin-right: 2px;
        }

        width: 47px;
        height: 18px;
        line-height: 15px;

        .phone_img {
          width: 7.5px;
          height: 9px;
          margin-right: 2.5px;
        }
      }
    }

    .right {
      display: flex;
      align-items: center;

      .tips {
        font-family: PingFangSC-Regular;
        font-size: 11px;
        color: var(--text-color2);
        font-weight: 400;
      }

      .iconfont {
        font-size: 12px;
        color: var(--text-color2);
      }

      .img {
        width: 5px;
        height: 7.5px;
      }
    }
  }

  .bottom {
    display: flex;

    .bottom_left {
      width: 60px;
      // background: #F7F7F7;
      overflow: auto;

      .left_main {
        // background: #fff;
      }

      .actives_up {
        border-radius: 0 0 12px 0;
      }

      .actives_down {
        border-radius: 0 12px 0 0;
      }

      .floor_items {
        width: 40px;
        margin: 24px auto;
        font-family: PingFangSC-Regular;
        font-size: 17px;
        letter-spacing: 0;
        text-align: center;
        // background: #F7F7F7;
        line-height: 21px;
        padding-bottom: 2px;
        color: var(--text-color2);
        font-weight: 400;
        display: flex;
        align-items: center;
        justify-content: center;
        border-bottom: 2px solid transparent;
      }

      .actives {
        // background: #fff;
        color: var(--main-color);
        border-bottom: 2px solid var(--main-color);
      }
    }

    .bottom_right_main {
      flex: 1;
    }

    .bottom_right {
      flex: 1;
      padding-top: 9px;
      padding-right: 16px;
      // overflow-y: auto;
      max-height: 300px;
      padding-bottom: 0;
      // width: 276px;

      .location_main {
        background: #ffffff;
        box-shadow: 0 1px 4px 0 rgba(245, 166, 35, 0.08);
        border-radius: 12px;
        padding: 12px;
        margin-bottom: 8px;
        position: relative;
        width: 276px;

        .location_desc {
          font-family: PingFangSC-Regular;
          font-size: 11px;
          color: var(--text-color2);
          text-align: justify;
          font-weight: 400;
          margin-top: 2px;
        }
      }

      .location_title {
        display: flex;
        align-items: center;
        justify-content: space-between;

        .location_title_sub {
          display: flex;
          align-items: center;
          // justify-content: space-between;
          font-family: PingFangSC-Medium;
          font-size: 15px;
          color: var(--text-color1);
          font-weight: 500;
          line-height: 21px;

          .iconfont {
            margin-right: 4px;
            font-size: 16px;
          }
        }

        .nav {
          font-family: PingFangSC-Medium;
          font-size: 11px;
          color: var(--text-color1);
          font-weight: 500;
          display: flex;
          align-items: center;
          justify-content: center;
          flex-direction: column;
          width: 45px;
          height: 44px;
          background: var(--chat-block-bg2);
          // border: 1px solid var(--split-line-color);
          border-radius: 12px;
        }

        .location_img {
          width: 9px;
          height: 13px;
          margin-right: 6px;
        }

        font-family: PingFangSC-Regular;
        font-size: 14px;
        color: #191919;
        letter-spacing: 0;
        line-height: 20px;
        font-weight: 400;
      }
    }
  }
}

.bottom_right_scroll_view {
  max-height: 225px;
}

.bottom_text {
  font-family: PingFangSC-Regular;
  font-size: 15px;
  color: #333333;
  letter-spacing: 0;
  line-height: 20px;
  font-weight: 400;
  padding-top: 8px;
  border-top: 0.5px solid #ececec;
  padding: 8px;
}

.text_loading {
  width: 20px;
  height: 20px;

  image {
    width: 100%;
    height: 100%;
  }
}

.btnactive {
  background: rgba($color: #000000, $alpha: 0.1) !important;
}
</style>
