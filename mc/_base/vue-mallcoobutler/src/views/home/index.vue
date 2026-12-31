<template>
  <div class="warp">
    <van-cell-group inset :title="item.GroupName" v-for="(item, index) in menuList" :key="index">
      <van-grid square :column-num="3">
        <van-grid-item v-for="(items, indexs) in item.MenuList" @click="menueItemHandler(items)" :key="indexs" :icon="items.Icon" :text="items.MenuShowName" />
      </van-grid>
    </van-cell-group>
    <div :class="['mtreatpop', noticUp ? 'mtreatpop1' : 'mtreatpop2']">
      <div class="mtreatedpanel" @click="noticUp = !noticUp">
        <div class="mtreating">
          <van-icon name="todo-list-o" class="mp-betreated"></van-icon>您的待处理事项
          <div class="treatnum">{{ noticeObj.totalCount }}</div>
          <div class="mp-arrow" v-if="!noticUp">
            <van-icon name="arrow-down" />
          </div>
        </div>
      </div>
      <div class="mbd">
        <div class="retype" v-for="(item, index) in noticeObj.totalData" @click="handleClickNoticeItem(item.LinkUrl)">
          <div class="tit bg1" :style="item.HeaderList[0]?.KeyStyle">
            <template v-for="(hitem, hindex) in item.HeaderList" :kye="hindex">
              <div>{{ hitem.Key }}</div>
              <span>{{ hitem.Value }}</span>
            </template>
          </div>
          <div class="bd">
            <div class="bar" v-for="(citem, cindex) in item.ContentList" :key="cindex">
              <span :style="citem.KeyStyle">{{ citem.Key }}</span>
              <van-rate v-model="citem.Key" disabled allow-half v-if="citem.MessageType == 5" />
              <span :style="citem.valueStyle">{{ citem.Value }}</span>
            </div>
          </div>
          <div class="fd">
            <template v-for="(fitem, findex) in item.FooterList" :key="findex">
              <a v-if="fitem.MessageType == 2 || fitem.MessageType == 3" :data-tel="fitem.Value">{{ fitem.Key }}</a>
              <a :data-href="fitem.Value">{{ fitem.Key }}</a>
            </template>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { waitListGet } from './getAllMessage'
const use_Router = useRouter()
const menuList = ref<any>([])
const noticeObj = ref<any>({ totalCount: 0 })
const noticUp = ref(true)
onMounted(async () => {
  getMenuList()
  noticeObj.value = await waitListGet()
})
const getMenuList = async () => {
  const res: any = await homeMenuGetMenuAPI({ Channel: 1 })
  if (res?.m === 1) {
    menuList.value = res.d
  }
}
const menueItemHandler = (e: any) => {
  let url = e.MenuUrl
  if (!!url && url.indexOf('{mallId}') !== -1) {
    const mallId = useUserStore().mid
    url = url.replace(/{mallId}/gi, mallId)
  }
  if (!!url && url.indexOf('{platform}') !== -1) {
    url = url.replace(/{platform}/gi, 4)
  }
  if (!!url && url.indexOf('{shopId}') !== -1) {
    url = url.replace(/{shopId}/gi, useUserStore().sid)
  }
  if (e.SystemType === '1') {
    openNewPage(url)
  } else if (e.SystemType === '2') {
    scanQRCode(1, 1, '', function (res: any) {
      if (res.result.match(new RegExp('^https://v.douyin.com.*$'))) {
        //抖音团购券编码后无法跳转
        url = url.replace(/{code}/gi, res.result)
        openNewPage(url)
      } else {
        url = url.replace(/{code}/gi, encodeURIComponent(res.result))
        openNewPage(url)
      }
    })
  }
}
const handleClickNoticeItem = (url: string) => {
  openNewPage(url)
}
</script>
<style lang="scss" scoped>
.warp {
  // margin-top: 12px;
  padding-bottom: 60px;
  .vancellel {
    position: absolute;
    right: 10px;
    top: 18px;
    width: 40px;
    height: 40px;
    border-radius: 20px;
    background: #3182b0;
    color: #fff;
    text-align: center;
    line-height: 40px;
    z-index: 10;
  }
}
.van-cell {
  background: #1989fa;
  color: #fff;
}
.mtreatpop {
  position: fixed;
  z-index: 100;
  width: 100%;
  height: 60px;
  bottom: 0;
  -webkit-transition: height 0.3s ease;
  -o-transition: height 0.3s ease;
  -moz-transition: height 0.3s ease;
  transition: height 0.3s ease;
  background-color: transparent;
  .mtreatedpanel {
    padding-top: 20px;

    .mtreating {
      width: 100%;
      padding: 10px;
      background-color: #56b9f2;
      color: #fff;
      .mp-betreated {
        margin-right: 10px;
        font-size: 20px;
        vertical-align: middle;
      }
      .treatnum {
        float: right;
        margin-top: -30px;
        margin-right: 20px;
        width: 46px;
        line-height: 46px;
        text-align: center;
        border-radius: 100%;
        background-color: #3182b0;
        color: #fff;
        font-size: 22px;
      }
      .mp-arrow {
        font-size: 12px;
        text-align: center;
      }
    }
  }
  .mbd {
    overflow: hidden;
    -webkit-transition: height 0.3s ease;
    -o-transition: height 0.3s ease;
    -moz-transition: height 0.3s ease;
    transition: height 0.3s ease;
    .retype {
      border-radius: 10px;
      margin: 10px;
      overflow: hidden;
      background-color: #fff;
      .tit {
        color: #fff;
        padding: 10px;
        font-size: 14px;
        display: flex;
        justify-content: space-between;
        &.bg1 {
          background-color: #56b9f2;
        }
        &.bg2 {
          background-color: #ffaa4c;
        }
        &.bg3 {
          background-color: #fc8278;
        }
        &.bg4 {
          background-color: #c3c3c3;
        }
      }
      .bd {
        padding: 15px 20px 0;
        border-bottom: 1px #edeff7 solid;
        color: #666;
        .bar {
          display: flex;
          justify-content: space-between;
          align-items: flex-end;
          margin-bottom: 15px;
        }
      }
      .fd {
        display: flex;
        a {
          flex: 1;
          text-align: center;
          padding: 12px 10px;
          position: relative;
          &:not(:first-child):after {
            position: absolute;
            left: 0;
            top: 10px;
            content: '';
            width: 1px;
            height: 20px;
            background-color: #ddd;
          }
          &.cur {
            color: #56b9f2;
          }
        }
      }
    }
  }
}
.mtreatpop1 {
  left: 0;
  right: 0;
  height: 60px;
  .mtreatedpanel {
    height: 100%;
  }
}
.mtreatpop2 {
  background-color: #edeff7;
  position: fixed;
  top: 0;
  height: 100%;
}
.mtreatpop2 .mp-darrow {
  display: block;
  margin-bottom: -5px;
}
.mtreatpop2 .mtreatedpanel {
  background-color: #303a48;
}
.mtreatpop2 .mbd,
.mtreatpop2 #mbd {
  position: relative;
  height: -moz-calc(100vh - 80px);
  height: calc(100vh - 80px);
  overflow: scroll;
}
.mtreatpop2 .mnote {
  text-align: center;
  padding: 10px 0;
}
.mtreatpop2 #thelist {
  padding-bottom: 50px;
}
</style>
