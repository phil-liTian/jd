<template>
  <div class="bg">
    <!-- <div class="header">
      <img class="back" @click="back" src="https://i1.mallcoo.cn/sp_mall/7dsdk391-a9b5-489f-b4f3-23ee9976d942.png" />
      <span class="title">写留言</span>
    </div> -->
    <textarea class="textarea" v-model="message" maxlength="200"></textarea>
    <div :class="sucess ? 'addbt dis' : 'addbt'" @click="addMessage">确认留言</div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useAppStore } from '@/stores/app'
import { AddMessage } from '@/api/manager'
const appStore = useAppStore()
import { useRoute, useRouter } from 'vue-router'
import { showToast } from 'vant'
import 'vant/es/toast/style'
const router = useRoute()
const use_Router = useRouter()
const message = ref('')
const sucess = ref(false)

const addMessage = async () => {
  if (sucess.value || !message.value) {
    return
  }
  const res: any = await AddMessage({
    MallID: appStore.mid,
    Content: message.value,
  })
  if (res.m == 1) {
    showToast('留言成功')
    sucess.value = true
    use_Router.back()
  } else {
    showToast(res.e)
  }
}

// const back = () => {
//   use_Router.back()
// }
onMounted(() => {
  // 初始进入后加载数据
})
</script>

<style lang="scss">
.header {
  width: 100%;
  background-color: #fff;
  padding: 12px 0;
  position: relative;
  .back {
    width: 11px;
    height: 20px;
    margin-left: 14px;
  }
  .title {
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    font-size: 18px;
    color: #333;
    font-weight: 500;
  }
}
.textarea {
  background: #f6f6f6;
  border: 1px solid rgba(234, 234, 234, 1);
  margin: 10px;
  width: 94%;
  height: 205px;
}
.addbt {
  position: fixed;
  left: 0;
  bottom: 0;
  width: 100%;
  background: #ff8500;
  font-size: 16px;
  color: #ffffff;
  padding: 12px 0 30px;
  text-align: center;
  z-index: 10;
  &.dis {
    background: #ccc;
  }
}
</style>
