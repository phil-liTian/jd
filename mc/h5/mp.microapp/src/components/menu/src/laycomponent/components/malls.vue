<template>
  <el-popover placement="top-start" :width="180" trigger="click" popper-class="malls-prop">
    <template #reference>
      <div class="malls-box">
        <div class="malls-select-btn">
          <span class="malls-s-t">
            <span class="malls_names">{{ `${mallName || '选择项目'}` }}</span>
          </span>
          <el-icon>
            <Switch />
          </el-icon>
        </div>
      </div>
    </template>
    <template #default>
      <el-input
        v-model="searchKeyword"
        placeholder="请输入关键字"
        clearable
        @input="filterMalls"
        style="margin-bottom: 10px"
      />
      <el-scrollbar height="240px" v-if="filteredMallsList.length">
        <div
          class="malls-p"
          v-for="(item, index) in filteredMallsList"
          :key="index"
          @click="selectMall(item)"
        >
          {{ item.name }}
        </div>
      </el-scrollbar>
      <div v-else class="no-results">没有匹配的项目</div>
    </template>
  </el-popover>
</template>

<script lang="ts" setup>
import { onMounted, ref, computed } from 'vue'
import { Switch } from '@element-plus/icons-vue'
import { useRoute } from 'vue-router'
import microApp from '@micro-zoe/micro-app'
import { useStore } from 'vuex'

const route = useRoute()
const store = useStore()

const mallName = ref('')
const mallsNumber = ref(0)
const mallsList = ref([])
const searchKeyword = ref('')

const filteredMallsList = computed(() => {
  if (!searchKeyword.value) return mallsList.value
  return mallsList.value.filter((mall) =>
    mall.name.toLowerCase().includes(searchKeyword.value.toLowerCase()),
  )
})

const selectMall = (item: any) => {
  const { name, projectID } = item
  mallName.value = name
  location.href = `/a/console/dashboard/index/${projectID}?projectID=${projectID}`
}

const filterMalls = () => {
  // 这个函数可以为空，因为我们使用了计算属性来过滤列表
}
debugger
const getProject = async () => {
  const list = await store.dispatch('user/getProjectList')
  if (list?.length) {
    mallsList.value = list
    microApp.setGlobalData({ mallsList: mallsList.value })
    mallsNumber.value = mallsList.value.length
    if (route.query.projectID) {
      const item = mallsList.value.find((f) => f.projectID === Number(route.query.projectID))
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
  flex-direction: column;
  justify-content: center;
  margin-left: 10px;

  .malls-select-btn {
    width: 178px;
    height: 30px;
    background: #f7f8fc;
    border: 1px solid rgba(212, 220, 237, 1);
    border-radius: 4px;
    padding: 5px 12px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    cursor: pointer;
    color: #244159;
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
  width: 240px !important;
  .el-input {
    margin-bottom: 10px;
  }

  .malls-p {
    cursor: pointer;
    transition: all 0.15s;
    padding: 0 8px;
    line-height: 32px;

    &:hover {
      color: var(--ec-color-primary);
    }
  }

  .no-results {
    text-align: center;
    color: #999;
    padding: 10px 0;
  }
}
</style>
