<template>
  <div class="box" v-show="show">
    <div class="content">
      <template v-for="i in numArr" :key="i">
        <div class="item" @click="setNum(i)">{{ i }}</div>
      </template>
    </div>
  </div>
  <div class="mask" v-show="show" @click="show = false"></div>
</template>
<script setup lang="ts">
const show = ref(false)
const numArr: number[] = []
const onShow = () => {
  show.value = true
}
const val = defineModel()
defineExpose({
  onShow,
})
const setNum = (num) => {
  val.value = num
  show.value = false
}
for (let k = 1; k < 32; k++) {
  numArr.push(k)
}
</script>
<style lang="scss">
.mask {
  position: fixed;
  inset: 0;
}
.box {
  position: absolute;
  background-color: #fff;
  z-index: 100;
  border-radius: 5px;
  overflow: hidden;
  box-shadow: 8px 8px 16px rgba(0, 0, 0, 0.4);
  .content {
    display: grid;
    grid-template-columns: repeat(6, 1fr);
    .item {
      width: 50px;
      height: 50px;
      text-align: center;
      line-height: 50px;
      cursor: pointer;
    }
    .item:hover {
      color: rgb(79, 176, 255);
    }
  }
}
</style>
