<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large" :model="searchData">
            <el-row :gutter="24">
              <!-- 使用环境筛选项 -->
              <!--
              <el-col :span="8">
                <el-form-item label="使用环境">
                  <el-select v-model="searchData.env" clearable placeholder="请选择使用环境">
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              -->
              <el-col :span="8">
                <el-form-item label="项目状态">
                  <el-select v-model="searchData.status" clearable placeholder="请选择状态">
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="0" label="冻结"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目业态">
                  <el-select v-model="searchData.projectBusinessType" clearable placeholder="请选择项目业态">
                    <el-option
                      v-for="(label, key) in BusinessTypeT"
                      :key="key"
                      :value="parseInt(key)"
                      :label="label"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input v-model="searchData.keyword" placeholder="请输入关键字" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="default" :icon="Search" round @click="searchHandle">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button size="default" type="primary" @click="addProHandle">新增项目</el-button>
        </div>

        <div class="mg-result-box">
          <el-table :data="table.pageData" border ref="multipleTable" stripe v-loading="table.listLoading">
            <el-table-column prop="id" label="项目ID" width=""></el-table-column>
            <el-table-column prop="pjName" label="项目名称" width=""></el-table-column>
            <el-table-column prop="thirdPartyProjectIds" label="第三方项目ID" width="">
              <template v-slot="scope">
                {{ Array.isArray(scope.row.thirdPartyProjectIds) ? scope.row.thirdPartyProjectIds.join(', ') : scope.row.thirdPartyProjectIds }}
              </template>
            </el-table-column>
            <el-table-column prop="projectBusinessType" label="项目业态" width="">
              <template v-slot="scope">{{ BusinessTypeT[scope.row.projectBusinessType] }}</template>
            </el-table-column>
            <el-table-column prop="mallID" label="关联mallID" width=""></el-table-column>
            <el-table-column prop="creater" label="创建人" width=""></el-table-column>
            <el-table-column prop="createTime" label="创建时间" width="200">
              <template v-slot="scope">
                {{ parseTime(scope.row.createTime) }}
              </template>
            </el-table-column>
            <!-- 使用环境列 -->
            <!--
            <el-table-column prop="" label="使用环境" width="">
              <template v-slot="scope">{{ TestT[scope.row.env] }}</template>
            </el-table-column>
            -->
            <el-table-column prop="" label="状态" width="">
              <template v-slot="scope">
                <el-link :type="StatusO[scope.row.status]" disabled :underline="false">{{ StatusT[scope.row.status] }}</el-link>
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作">
              <template v-slot="scope">
                <el-button type="text" size="small" @click="editHandle(scope.row)" class="mg-r-10">编辑</el-button>
                <el-button type="text" size="small" @click="freeHandle(scope.row)" v-if="scope.row.status == 1">冻结</el-button>
                <el-button type="text" size="small" @click="freeHandle(scope.row)" v-if="scope.row.status == 0">解冻</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="table.total > 0"
            :total="table.total"
            :current-page="table.pageIndex"
            :page-size="table.pageSize"
            layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleSizeChange"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>

  <!-- 启用提醒弹窗 -->
  <el-dialog title="温馨提示" v-model="enableDialogVisible" width="30%" @close="enableDialogVisible = false" :show-close="false">
    <div class="tac">确认解冻该项目吗？</div>
    <template #footer class="dialog-footer">
      <el-button @click="enableDialogVisible = false">取 消</el-button>
      <el-button type="primary" @click="updateStatusHandle(1)">确 定</el-button>
    </template>
  </el-dialog>

  <!-- 冻结提醒弹窗 -->
  <el-dialog title="温馨提示" v-model="disableDialogVisible" width="30%" @close="disableDialogVisible = false" :show-close="false">
    <div class="tac">确认冻结该项目吗？</div>
    <template #footer class="dialog-footer">
      <el-button @click="disableDialogVisible = false">取 消</el-button>
      <el-button type="primary" @click="updateStatusHandle(0)">确 定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, reactive, onMounted, ref, computed } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import { getList, getCityList, updateStatus, getBaseData } from '@/api/project'
import { StatusO, StatusT, GroupTypeO, TestT } from '@/utils/common'
import { useBusinessType } from '@/utils/businessType'
import { parseTime } from '@/utils/index'
export default defineComponent({
  setup() {
    const store = useStore()
    const router = useRouter()

    const { businessTypeMap: BusinessTypeT, loadBusinessType } = useBusinessType()

    let searchData = reactive({
      env: '',
      MediaEncryptedEvent: '',
      status: '',
      projectType: '',
      keyword: '',
      createtime: '',
      creater: '',
      projectBusinessType: '',
    })

    let table = reactive({
      pageIndex: 1,
      prePageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: [],
      listLoading: true,
    })

    const oo = reactive({
      cityoptions: [],
      typeoptions: [],
    })

    let getListHandle = async () => {
      let { pageIndex, pageSize, prePageIndex } = table
      let [createTimeStart, createTimeEnd] = searchData.createtime
      table.listLoading = true
      let params = { ...searchData, createTimeStart, createTimeEnd, pageIndex, pageSize, prePageIndex }
      let res: any = await getList(params)
      table.listLoading = false
      if (res.m == 1) {
        table.pageData = res?.d?.data?.list
        table.total = res?.d?.data?.totalCount
      }
    }

    let paginationFunc = (cur: number) => {
      table.pageIndex = cur
      table.prePageIndex = cur
      getListHandle()
    }

    let handleSizeChange = (size: number) => {
      table.pageSize = size
      table.pageIndex = 1
      table.prePageIndex = 1
      getListHandle()
    }

    let searchHandle = () => {
      table.pageIndex = 1
      table.prePageIndex = 1
      getListHandle()
    }

    let editHandle = (row: any) => {
      let { id } = row
      console.log('-----id', id)
      router.push({
        name: 'ProjectConfig',
        query: { projectId: id },
      })
    }
    let manageHandle = () => {}

    let addProHandle = () => {
      router.push({
        name: 'ProjectDetail',
      })
    }

    let disableDialogVisible = ref(false)
    let enableDialogVisible = ref(false)
    let projectID = ref('')

    let visibleHandle = (status: number) => {
      switch (status) {
        case 1:
          disableDialogVisible.value = true
          break
        case 0:
          enableDialogVisible.value = true
          break
      }
    }
    let freeHandle = (row: any) => {
      let { status, id } = row
      visibleHandle(status)
      projectID.value = id
    }

    let updateStatusHandle = async (status: number) => {
      let data = { projectId: projectID.value, status }
      let res: any = await updateStatus(data)
      if (res.m != 1) {
        return
      }
      let { bizCode, msg } = res?.d
      if (bizCode == 1) {
        ElMessage.success({
          message: '操作成功',
          type: 'success',
          duration: 1500,
          onClose: () => {
            disableDialogVisible.value = false
            enableDialogVisible.value = false

            getListHandle()
          },
        })
      } else {
        ElMessage({
          message: msg,
          type: 'error',
          duration: 1500,
        })
      }
    }

    // let getCityListHandle = async () => {
    //   let res: any = await getCityList({ depth: 2 })
    //   if (res.m == 1) {
    //     oo.cityoptions = res.d.data || []
    //   }
    // }

    // let getBaseDataHandle = async () => {
    //   let res: any = await getBaseData({ code: 1 })
    //   if (res.m == 1) {
    //     oo.typeoptions = res.d.data || []
    //   }
    // }

    let filterTypeHandle = computed(() => (id: number) => {
      const o: any = oo.typeoptions.find((item: any) => item.id == id) || {}
      return o.name || ''
    })

    onMounted(async () => {
      // await getBaseDataHandle()
      // await getCityListHandle()
      await loadBusinessType()
      await getListHandle()
    })
    return {
      oo,
      disableDialogVisible,
      enableDialogVisible,
      updateStatusHandle,
      freeHandle,
      manageHandle,
      editHandle,
      Search,
      StatusO,
      GroupTypeO,
      TestT,
      StatusT,
      BusinessTypeT,
      searchData,
      table,
      parseTime,
      filterTypeHandle,
      paginationFunc,
      handleSizeChange,
      searchHandle,
      addProHandle,
    }
  },
})
</script>
<style lang="scss">
.tac {
  text-align: center;
}
</style>
