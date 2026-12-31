<template>
  <view :class="topclass">
    <text v-for="(item, index) in tabsarrR" :key="index" :class="[item.mclass, curtabs === index ? item.curClass : '']" @click="selectab(index)">{{ item?.name }}</text>
  </view>
</template>
<script lang="ts" setup>
import { ref } from 'vue'
const props = defineProps({
  tabsarr: {
    type: Array,
    default() {},
  },
  curtab: {
    type: [String, Number],
    default: 0,
  },
})
const topclass = ref('')
const tabsarrR = ref<any>(props.tabsarr)
tabsarrR.value.forEach((item: any) => {
  switch (item.type) {
    case 'paneTabs':
      item.mclass = 'tbitem'
      item.curClass = 'cur2'
      topclass.value = 'sectabs'
      break
    case 'chooseTabs':
      item.mclass = 'choosecur'
      item.curClass = 'cur'
      topclass.value = 'sectabs'
      break
    case 'switchBtnsTabs':
      item.mclass = 'switchBtns'
      item.curClass = 'switchCur'
      topclass.value = 'sectabsSwitch'
      break
    default:
      break
  }
})
const emit = defineEmits(['changetabs'])
const curtabs = ref(props.curtab)
function selectab(index: number) {
  curtabs.value = index
  emit('changetabs', { curIndex: index, curType: tabsarrR.value[index].type })
  // if (props?.tabsarr[curtabs.value]?.type === '2') {
  //   emit('newChangetabs', index)
  // } else {
  //   emit('changetabs', curtabs)
  // }
}
</script>
<style lang="scss" scoped>
.sectabs {
  display: flex;
  align-items: center;
  .choosecur {
    text-align: center;
    border-radius: 8px;
    color: #2b2f32;
    border: 1px rgba(43, 47, 50, 0.24) solid;
    padding: 8px;
    min-width: 60px;
    position: relative;
    overflow: hidden;
    &:not(:last-child) {
      margin-right: 12px;
    }
  }
  .cur {
    border-width: 2px;
    border-color: #2b2f32;
    &:after {
      font-family: 'icon';
      content: '\e677';
      position: absolute;
      right: 0;
      bottom: -1px;
      background-color: #2b2f32;
      color: #fff;
      font-weight: bold;
      text-align: center;
      padding: 1px 0 0 2px;
      display: flex;
      align-items: center;
      justify-content: center;
      border-top-left-radius: 80%;
      font-size: 8px;
      font-weight: normal;
    }
  }
  .tbitem {
    padding: 12px 12px 0 0;
    display: flex;
    flex-direction: column;
    align-items: center;
    font-size: 16px;
    color: #fff;
    text-align: center;
    line-height: 16px;
    font-weight: 400;
    position: relative;
  }
  .cur2 {
    color: #fff;
    font-weight: 600;
    &:after {
      position: absolute;
      content: '';
      width: 24px;
      height: 4px;
      top: 34px;
      text-align: center;
      border-radius: 2px;
      background: #fff;
    }
  }
}
.sectabsSwitch {
  background: #12100a;
  border-radius: 8px;
  padding: 0 2px;
  height: 32px;
  margin: 0 auto 25px;
  display: flex;
  align-items: center;
  .switchBtns {
    color: rgba(#fff, 0.5);
    flex: 1;
    text-align: center;
    font-size: 13px;
    padding: 0 5px;
    line-height: 56rpx;
    white-space: nowrap;
    &.switchCur {
      background: #27231c;
      border-radius: 7px;
      font-weight: 500;
      color: #3aa0ff;
    }
  }
}
</style>
