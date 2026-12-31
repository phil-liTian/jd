<template>
  <!-- 页面元素 -->
  <el-tooltip v-if="commonJs._point('DS_F0011')" effect="dark" content="添加页面元素" placement="bottom">
    <i class="add-btn iconfont iconjia1" @click="dialogVisible = !dialogVisible" />
  </el-tooltip>
  <el-dialog v-model="dialogVisible" title="添加页面元素" width="600" @close="dialogVisible = false">
    <div class="ele-list">
      <div class="ele-item" v-for="item in pageElesArr" :key="item.type" @click="tabClick(item)">
        <i class="iconfont" :class="item.icon"></i>
        <span>{{ item.name }}</span>
      </div>
    </div>
  </el-dialog>
  <!-- 筛选器/文本 -->
  <addEditEleDrawer v-if="drawer" :propsitem="additem" @addbookmark="addbookmark" @close="close" />
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { pageElesArr } from '@/jsondatas/cnChartData'
import addEditEleDrawer from './addEditEleDrawer.vue'
import commonJs from '@/script/common'
const router = useRouter()
const route = useRoute()

const emit = defineEmits(['addbookmark'])

const dialogVisible = ref(false)
const drawer = ref(false)
const additem = ref(false)

const tabClick = (item) => {
  if (item.type === 'cnchart') {
    router.push({
      path: `/analysis/complexreport`,
      query: { ...route.query },
    })
  } else {
    if (item.type === 'filter') {
    }
    if (item.type === 'text') {
    }
    dialogVisible.value = false
    drawer.value = true
    additem.value = item
  }
}

const addbookmark = () => {
  emit('addbookmark')
}
const close = () => {
  drawer.value = false
}

onMounted(() => {})
</script>

<style lang="scss" scoped>
.add-btn {
  display: block;
  cursor: pointer;
  @include high_color1($highcolor-cheng);
}
.ele-list {
  width: 80%;
  margin-left: 10%;
  display: flex;
  justify-content: center;
  padding-bottom: 50px;
  .ele-item {
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    @include theme_color2($highcolor-cheng);
    i {
      width: 66px;
      height: 66px;
      font-size: 26px;
      @include theme_color2($highcolor-cheng);
      border: 1px solid #ccc;
      border-radius: 4px;
      margin: 10px;
      display: flex;
      justify-content: center;
      align-items: center;
      cursor: pointer;
    }
    &:hover {
      i {
        @include high_border1($highcolor-cheng);
        @include high_color1($highcolor-cheng);
      }
      span {
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>
