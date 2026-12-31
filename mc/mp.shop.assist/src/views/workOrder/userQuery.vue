<template>
  <div class="user-query-container">
    <UserInfoQuery
      v-model:userInfoData="userInfoData"
      :activeTabName="activeTabName"
      @search="handleSearch"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import UserInfoQuery from './components/UserInfoQuery.vue'

interface UserInfo {
  User: {
    ID: string
    Status: number
    NickName: string
    Mobile: string
    MallID: string
    CreateTime: string
  }
  MallCard?: {
    CardTitle: string
    ApplyTime: string
    Bonus: number
    CardNo: string
    Status: number
    BISyncTime: string
    RefID: string
    UpdateTime: string
  }
  OperateList?: number[]
  JumpList?: number[]
  CustomJumpList?: Array<{ Name: string }>
  ViewableTagList?: string[]
  MSDUserInfoViewModelList?: Array<{ Key: string; Value: string }>
}

const userInfoData = ref<UserInfo | null>(null)
const activeTabName = ref('userInfo')

// 监听数据变化
watch(userInfoData, (newValue) => {
  console.log('用户数据已更新:', newValue)
}, { deep: true })

// 处理搜索事件
const handleSearch = (searchResult: UserInfo | null) => {
  userInfoData.value = searchResult
}
</script>

<style lang="scss" scoped>
.user-query-container {
  padding: 20px;
  background-color: #fff;
  min-height: 100%;
}
</style>