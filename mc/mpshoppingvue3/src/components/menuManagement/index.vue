<template>
  <div class="menu-management">
    <el-menu
      :default-active="activeIndex"
      class="el-menu-vertical-demo"
      @open="handleOpen"
      @close="handleClose"
    >
      <template v-for="menuBox in menuData" :key="menuBox.title">
        <el-sub-menu :index="menuBox.title">
          <template #title>
            <span>{{ menuBox.title }}</span>
          </template>
          <el-menu-item
            v-for="menuNav in menuBox.menuNavs"
            :key="menuNav.title"
            :index="menuNav.url"
          >
            {{ menuNav.title }}
          </el-menu-item>
        </el-sub-menu>
      </template>
    </el-menu>
  </div>
</template>

<script lang="ts" setup>
import store from '@/store'
import menu from '@/utils/menunew'
const activeIndex = ref('')
const menuData = ref<any[]>([])

const handleOpen = (key: string, keyPath: string[]) => {
  console.log(key, keyPath)
}

const handleClose = (key: string, keyPath: string[]) => {
  console.log(key, keyPath)
}
onMounted(async () => {
  menuData.value  = menu[store.getters.appId || 'group']
})
</script>

<style scoped>
.menu-management {
  width: 250px;
}
</style>
