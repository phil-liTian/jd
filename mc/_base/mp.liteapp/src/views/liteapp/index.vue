<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-tabs v-model="activeName" @tab-click="tabChangeHandle" class="search-tabs">
        <el-tab-pane label="基础属性" name="first">基础属性</el-tab-pane>
        <el-tab-pane label="用户协议管理" name="second">用户协议管理</el-tab-pane>
        <el-tab-pane label="外部平台隐私协议" name="third">外部平台隐私协议</el-tab-pane>
        <el-tab-pane label="高级属性" name="fourth">高级属性</el-tab-pane>
      </el-tabs>
      <div class="mg-result-box">
        <div class="mg-b-20">
          <p class="tab-tip mg-b-5">按应用所在平台合规要求，向平台提供项目隐私信息收集与隐私协议</p>
          <p class="tab-tip">如不提供可能导致该平台小程序无法更新，或被强制下架等问题，请尽快配置</p>
        </div>
        <el-table :data="table.pageData" ref="multipleTable" stripe>
          <el-table-column prop="miniAppType" label="平台" width="180">
            <template #default="{ row: { miniAppType } }">
              {{ MiniAppType[miniAppType] }}
            </template>
          </el-table-column>
          <el-table-column prop="appId" label="平台应用ID" width="180"></el-table-column>
          <el-table-column prop="fieldCount" label="隐私字段数量" width="180">
            <template #default="{ row: { fieldCount } }">
              {{ fieldCount ? `${fieldCount}个` : '未配置' }}
            </template>
          </el-table-column>
          <el-table-column prop="privacyType" label="隐私协议类型" width="180">
            <template #default="{ row: { privacyType } }">
              {{ PrivacyType[privacyType] || '未配置' }}
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="最后修改时间" width=""></el-table-column>
          <el-table-column prop="updater" label="最后修改人" width=""></el-table-column>

          <el-table-column label="操作">
            <template #default="scope">
              <span class="mg-r-10">
                <el-button type="text" size="small" @click="editFieldHandle(scope.row)">配置隐私字段</el-button>
              </span>
              <span>
                <el-button type="text" size="small" @click="editAgreementHandle(scope.row)">配置隐私协议</el-button>
              </span>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <el-pagination
          v-show="table.total > 0"
          :total="table.total"
          v-model:page="table.pageIndex"
          v-model:limit="table.pageSize"
          layout="total, prev, pager, next, jumper"
          @current-change="paginationFunc"
        />
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, onMounted, reactive } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import { getPrivacySettingList } from '@/api/liteapp'
import { PrivacyType, MiniAppType } from '@/utils/common'
import config from '@/utils/config'
export default defineComponent({
  setup() {
    const store = useStore()
    const router = useRouter()

    let routes = store.getters.routes
    let routes_map = store.getters.routes_map
    let menus = store.getters.menus

    let mallId = store.getters.mallId
    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: [],
      listLoading: true,
    })

    let hostname = config.mpDomain
    let Url = [
      `${hostname}a/mp/Mall/BasicSetting?mallID=${mallId}&groupID=4`,
      `${hostname}a/mp/Agreement/UserAgreementConfig?mallID=${mallId}&groupID=4`,
      '',
      `${hostname}a/mp/Mall/MallConfig?mallID=${mallId}&groupID=4`,
    ]

    let tabChangeHandle = (val: any) => {
      let index: string = val.index
      let url = Url[+index]
      //window.open(url)

      if (index != '2') {
        location.href = url
      }
    }

    let editAgreementHandle = (row: any) => {
      let appId: string = row.appId
      let miniAppType: number = row.miniAppType
      let miniAppId: number = row.miniAppId
      router.push({
        name: 'EeditAgreement',
        query: { appId, miniAppType, miniAppId, mallID: mallId },
      })
    }

    let editFieldHandle = (row: any) => {
      let appId: string = row.appId
      let miniAppId: number = row.miniAppId
      let miniAppType: number = row.miniAppType
      router.push({
        name: 'EditField',
        query: { appId, miniAppType, miniAppId, mallID: mallId },
      })
    }

    let getList = async () => {
      if (!mallId) {
        return
      }
      let res: any = await getPrivacySettingList({ mallId })
      table.pageData = res?.d?.privacySettingList
    }

    onMounted(() => {
      getList()
    })

    return {
      PrivacyType,
      MiniAppType,
      routes,
      routes_map,
      menus,
      activeName: 'third',
      tabChangeHandle,
      editFieldHandle,
      editAgreementHandle,
      table,
    }
  },
})
</script>
<style lang="scss">
.tab-tip {
  color: #909294;
}
</style>
