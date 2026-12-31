<template>
  <headSave />
  <div class="cnchart-main" v-if="isLoadOk">
    <RouterView />
  </div>
</template>

<!-- 复杂报表搭建 数据准备和报表编辑-->
<script setup lang="ts">
import { ref, reactive, provide, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import headSave from './components/headSave.vue'
import { getBookmark, getPocket } from '@/api/biapi'
import storeSheet from '@/stores/sheet'
const sheetStore = storeSheet()
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const route = useRoute()

/**
 * 初始时 如果链接有 bookmarkID（卡片定义id） 和 pocketID （临时定义id）则获取数据并以临时定义为当前展示数据
 */
const bookmarkId = route.query.bookmarkID
const pocketID = route.query.pocketID

const isLoadOk = ref(false)
const init = async () => {
  await getBookmarkInfo()
  await globalStore.setComplexreportCardList()
}
const getBookmarkInfo = async () => {
  if (bookmarkId && pocketID) {
    await Promise.all([getBookmark(bookmarkId), getPocket(pocketID)]).then((v) => {
      sheetStore.setCnCardParams(v[0].data)
      sheetStore.setCnCardPocketParams(JSON.parse(v[1].data))
    })
  } else if (pocketID) {
    await Promise.all([getPocket(pocketID)]).then((v) => {
      sheetStore.setCnCardPocketParams(JSON.parse(v[0].data))
    })
  } else if (bookmarkId) {
    await Promise.all([getBookmark(bookmarkId)]).then((v) => {
      let bookmarkdata = v[0].data
      bookmarkdata.definition = JSON.parse(bookmarkdata.definition)
      sheetStore.setCnCardParams(bookmarkdata)
    })
  }
  isLoadOk.value = true
}
onMounted(() => {
  sheetStore.setCnCardParams(null)
  sheetStore.setCnCardPocketParams(null)
  init()
})
</script>

<style lang="scss" scoped>
.cnchart-main {
  margin: 10px 10px 0 15px;
  height: calc(100% - 60px);
}
</style>
