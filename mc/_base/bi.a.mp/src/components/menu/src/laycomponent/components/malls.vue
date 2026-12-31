<template>
  <el-popover placement="top-start" :width="180" trigger="hover" popper-class="malls-prop">
    <template #reference>
      <div class="malls-box">
        <div class="malls-select-btn">
          <span class="malls-s-t">
            <span class="malls_names">{{ `${mallName || '选择项目'}` }}</span>
            <!-- <span v-if="mallName">{{ `（${mallsNumber}）` }}</span> -->
          </span>
          <el-icon>
            <Switch />
          </el-icon>
        </div>
      </div>
    </template>
    <template #default>
      <el-scrollbar height="240px" v-if="mallsList.length">
        <div class="malls-p" v-for="(item, index) in mallsList" key="index" @click="selectMall(item)">
          {{ item.name }}
        </div>
      </el-scrollbar>
    </template>
  </el-popover>
</template>

<script lang="ts" setup>
import { onMounted, computed, ref } from 'vue'
import { Switch } from '@element-plus/icons-vue'
import { useRoute } from 'vue-router'
import storeApp from '@/stores/app'
const appStore = storeApp()

const route = useRoute()

const mallName = ref('')
const mallsNumber = ref(0)
const mallsList = ref([])
const selectMall = (item: any) => {
  const { name, id } = item
  mallName.value = name
  location.href = `/a/console/dashboard/index/${id}?projectID=${id}`
}
const getProject = async () => {
  const list = await appStore.getProjectList()
  if (list?.length) {
    mallsList.value = list
    mallsNumber.value = mallsList.value.length
    if (route.query.projectID) {
      const item = mallsList.value.find((f) => f.id === Number(route.query.projectID))
      mallName.value = item?.name || ''
    }
  }
}

onMounted(() => {
  getProject()
})
</script>

<style lang="scss">
.malls-box {
  height: 50px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-left: 10px;

  .malls-select-btn {
    width: 178px;
    height: 30px;
    @include theme_bg1($theme-light);
    @include theme_border_color($theme-border-light);
    border-radius: 4px;
    padding: 5px 12px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    cursor: pointer;
    @include theme_color2($theme-light);
  }

  .malls_names {
    display: inline-block;
    max-width: 120px;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: nowrap;
  }

  .malls-s-t {
    display: flex;
    align-items: center;
    width: 140px;
  }
}

.malls-prop {
  .malls-p {
    cursor: pointer;
    transition: all 0.15s;
    padding: 6px 8px;
    @include theme_color2($theme-light);
    &:hover {
      @include high_color1($highcolor-cheng);
    }
  }
}
</style>
