<template>
  <div v-if="news && news.isShow && news.detailUrl" class="news">
    <div class="left">
      <span>
        <img src="../assets/images/news.png" alt />
        <p>{{ news.majorType }}</p>
        ：</span
      >
      <p>{{ news.title }}</p>
      <a :href="news.detailUrl" target="_blank">查看详情</a>
    </div>
    <el-icon @click="closeNews()"><Close /></el-icon>
  </div>
</template>
<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted } from 'vue'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
import { getNews, closingNews } from '@/api/baseapi'

const props = defineProps<{
  system: string
}>()
const news = ref(null)

const init = () => {
  getNewsInfo()
}
const getNewsInfo = async () => {
  let res: any = await getNews({ project: props.system })
  if (res.data) {
    news.value = res.data
    globalStore.setNews(news.value)
  }
}
const closeNews = async () => {
  await closingNews(news.value.id)
  news.value = null
  globalStore.setNews(news.value)
}
onMounted(() => {
  init()
})
</script>
<style lang="scss" scoped>
.news {
  border: 1px solid #f1924e;
  border-radius: 2px;
  background: #fff5ed;
  height: 38px;
  padding: 9px;
  position: fixed;
  top: 75px;
  margin-left: 15px;
  width: calc(100% - 282px);
  transition: 0.3s ease-in-out;
  display: flex;
  align-items: center;
  i {
    cursor: pointer;
  }
  .left {
    flex: 1;
    display: flex;
    align-items: center;
    span {
      display: flex;
      align-items: center;
      img {
        margin-right: 5px;
      }
    }
    a {
      margin-left: 10px;
      color: #1676cd;
      text-decoration: none;
      cursor: pointer;
    }
  }
}

[data-theme='dark'][data-pagetype='dashboard'] .news {
  border: 1px solid rgba(255, 133, 0, 0.1);
  background: rgba(255, 133, 0, 0.1);
  .left {
    p {
      color: #ddd;
    }
  }
}
</style>
