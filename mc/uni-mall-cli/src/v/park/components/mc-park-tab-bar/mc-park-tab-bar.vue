<template>
  <view id="parkMenu" :class="'global_nav' + (pFixed ? '' : ' global_nav_absolute')" v-if="buttonList.length">
    <view v-for="(item, index) in buttonList" :key="index" class="item" :data-id="item.SubFunction.ID" :data-url="highBtnId == item.SubFunction.ID ? '' : item.ButtonUrl" @click="switchTab">
      <template v-if="item.isNormal">
        <text :class="'default-icon ' + item.className + ' ' + (highBtnId == item.SubFunction.ID ? 'hightlight_icon' : '')"></text>
        <view :class="'tit ' + (highBtnId == item.SubFunction.ID ? 'hightlight' : '')">{{ item.ButtonShowName }}</view>
      </template>
      <template v-else>
        <view :class="'img-icon ' + (highBtnId == item.SubFunction.ID ? '' : 'dislight')" :style="'background-image:url(' + item.ButtonIcon + ');'"></view>
        <view :class="'tit ' + (highBtnId == item.SubFunction.ID ? 'hightlight' : '')">{{ item.ButtonShowName }}</view>
      </template>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        buttonList: [],
        pid: -1,
        buttonFactory: [
          'mc/59/q8/x6/e4-2d57-4b57-aa8f-2695c3ed900d.png,mc/63/08/h8/e8-7e66-46b1-a1f2-f0b13479497b.png,mc/6b/04/ha/5e-8d6a-4339-87eb-b14af7117613.png', //0车牌缴费|扫码缴费
          'mc/58/q6/x6/41-bac2-495b-b418-1d004b980637.png,mc/6a/03/ha/91-4c80-4aa4-923d-3cb43663edce.png', //1记车位
          'mc/5a/q8/x0/8d-b559-4060-b6a2-8b472d49c865.png,mc/62/02/h1/57-aee9-4afb-a9b4-70780a488e86.png', //2车位寻车|视频寻车
          'mc/35/ca/b8/7c-dd16-4cca-8890-1d3f12ccd7f8.jpg,mc/6b/00/hf/ed-9a5e-4b58-8666-018def3fed3c.png', //3自定义链接
          'mc/52/ta/u2/09-c28f-44c9-9685-13d7e94ad73b.png,mc/69/03/hd/32-0ca4-4162-8960-ac01f8d8ddec.png', //4车辆管理
          '', //5预定车位
          'mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png,mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png', //6缴费记录
        ],
      }
    },
    props: {
      pFixed: {
        type: Boolean,
        default: true,
      },
      parkId: {
        type: [Number, String],
        default: -1,
      },
      highBtnId: {
        type: [Number, String],
        default: 0,
      },
    },
    watch: {
      parkId: {
        immediate: true,
        handler(newVal) {
          if (newVal == -1 || newVal === undefined || newVal === '') return
          this.pid = newVal
          this.getMenu()
        },
      },
    },
    computed: {
      ...mapGetters(['mid']),
    },
    methods: {
      async getMenu() {
        if (this.pid == 0) {
          const res = await this.$axios({
            url: 'api/park/Park/IndexList',
            data: {
              MallID: this.mid,
            },
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            this.pid = res.d[0].ID
            this.getButtonList()
          } else {
            this.buttonList = []
            this.$emit('load', { bottom: 0, menus: [] })
          }
        } else {
          this.getButtonList()
        }
      },
      async getButtonList() {
        const res = await this.$axios({
          url: 'api/park/Park/ParkBaseInfoWithoutDesc',
          data: {
            ParkID: this.pid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d) && res.d.ParkingButtonList != null && Array.isArray(res.d.ParkingButtonList)) {
          const list = res.d.ParkingButtonList
          list.forEach((item) => {
            item.className = this.getMenuIconCss(item.ParkingButtonType, item.ButtonIcon, item.SubFunction.ID, item.ButtonUrl)
            item.isNormal = this.buttonFactory[item.ParkingButtonType].indexOf(item.ButtonIcon) > -1

            if (!item.isNormal) {
              item.ButtonIcon = this.$common.formatImgUrl(item.ButtonIcon, 300, 300, 1, 60, '_raw')
            }

            const url = item.ButtonUrl
            const hash = url.split('#')[1]
            const urlNow = url.split('#')[0]
            const suffix = `_ops_id=5&_ops_data=${encodeURIComponent(item.ButtonShowName)}`
            let gotourl = !this.$common.isNullOrEmpty(urlNow.match(/\?.*/)) ? `${urlNow}&${suffix}` : `${urlNow}?${suffix}`
            gotourl = hash ? `${gotourl}#${hash}` : gotourl
            item.ButtonUrl = gotourl
          })
          this.buttonList = list.filter((item) => item.IsUsed)
          if (this.buttonList.length) {
            this.$nextTick(async () => {
              const menuDomRes = await this.$common.queryElementInfoSync('#parkMenu', this)
              if (menuDomRes !== null) {
                const menus = list.map((item) => {
                  return {
                    id: item.SubFunction.ID,
                    url: item.ButtonUrl,
                  }
                })
                this.$emit('load', { bottom: menuDomRes.height, menus })
              }
            })
          } else {
            this.$emit('load', { bottom: 0, menus: [] })
          }
        } else {
          this.buttonList = []
          this.$emit('load', { bottom: 0, menus: [] })
        }
      },
      getMenuIconCss(index, buttonIcon, subFunctionID, buttonUrl) {
        let str = ''

        switch (index) {
          case 0:
            if (this.buttonFactory[index].indexOf(buttonIcon) >= 0) {
              if (subFunctionID === 6) {
                str = 'Sicon-picon1' //车牌缴费
              } else if (subFunctionID === 7) {
                str = 'Sicon-picon5' //扫码缴费
              }
            } else {
              str = this.$common.formatImgUrl(buttonUrl)
            }
            break

          case 1:
            if (this.buttonFactory[index].indexOf(buttonIcon) >= 0) {
              str = 'Sicon-picon6' //车牌缴费
            } else {
              str = this.$common.formatImgUrl(buttonUrl)
            }

            break

          case 2:
            if (this.buttonFactory[index].indexOf(buttonIcon) >= 0) {
              str = 'Sicon-picon2' //车位寻车|视频寻车
            } else {
              str = buttonUrl
            }

            break

          case 3:
            if (this.buttonFactory[index].indexOf(buttonIcon) >= 0) {
              str = 'Sicon-picon7' //自定义链接
            } else {
              str = this.$common.formatImgUrl(buttonUrl)
            }

            break

          case 4:
            if (this.buttonFactory[index].indexOf(buttonIcon) >= 0) {
              str = 'Sicon-picon4' //车辆管理
            } else {
              str = this.$common.formatImgUrl(buttonUrl)
            }

            break

          case 5:
            if (this.buttonFactory[index].indexOf(buttonIcon) >= 0) {
              str = 'Sicon-picon6' //预定车位
            } else {
              str = this.$common.formatImgUrl(buttonUrl)
            }

            break

          case 6:
            if (this.buttonFactory[index].indexOf(buttonIcon) >= 0) {
              str = 'Sicon-picon3' //缴费记录
            } else {
              str = this.$common.formatImgUrl(buttonUrl)
            }

            break

          default:
        }
        return str
      },
      switchTab(e) {
        const { url } = e.currentTarget.dataset
        this.$common.goRoutePage({ url, routeType: 'replace' })
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import './icomoon.scss';

  .global_nav {
    padding: 14rpx 0 calc(14rpx + var(--safe-bottom));
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    background-color: #fdfdfd;
    display: flex;
    box-shadow: 0 -8rpx 8rpx -8rpx #e9e9e9;
    z-index: 2;
    .item {
      flex: 1;
      width: 80rpx;
      height: 100%;
      text-align: center;
      .tit {
        font-size: 20rpx;
        color: $level2-font-color;
        line-height: 20rpx;
        margin-top: 10rpx;
        text-align: center;
      }
      .hightlight_icon {
        color: $theme-color;
      }
      .hightlight {
        color: $theme-color;
        &::before {
          color: $theme-color;
        }
      }
      .img-icon {
        width: 40rpx;
        height: 40rpx;
        margin: 0 auto;
        background-size: 100% auto;
      }
      .default-icon {
        font-size: 36rpx;
        width: 40rpx;
        height: 40rpx;
      }
      .dislight {
        filter: grayscale(100%);
      }
    }
    &.global_nav_absolute {
      position: absolute;
    }
  }
</style>
