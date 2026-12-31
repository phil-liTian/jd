<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-operation-box dis_flex">
          <el-button text type="primary" :icon="Plus" @click="handleAdd">添加街区</el-button>
        </div>
        <div class="mg-result-box">
          <el-table :data="tableData.pageData" ref="multipleTable" stripe v-loading="tableData.listLoading">
            <el-table-column prop="blockId" label="街区ID" width="200">
              <template v-slot="scope">
                <el-input v-model="scope.row.blockId" clearable></el-input>
              </template>
            </el-table-column>
            <el-table-column prop="name" label="街区名称" width="200">
              <template v-slot="scope">
                <el-input v-model="scope.row.name" clearable></el-input>
              </template>
            </el-table-column>
            <el-table-column prop="description" label="街区描述" width="300">
              <template v-slot="scope">
                <el-input v-model="scope.row.description" clearable></el-input>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200">
              <template v-slot="scope">
                <el-button type="text" size="small" :icon="Delete" @click="handleDelete(scope.row.blockId)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="tableData.total > 0"
            :total="tableData.total"
            :current-page="tableData.pageIndex"
            :page-size="tableData.pageSize"
            layout="total, prev, pager, next, jumper"
            @current-change="paginationFunc"
          />
        </div>
        <div class="mg-operation-box">
          <el-button type="primary" @click="handleSave">保存</el-button>
          <el-button plain type="primary">取消</el-button>
        </div>
      </div>
    </div>
  </div>
  <el-dialog title="删除街区" v-model="isShowDialog" width="30%" :before-close="closeHandle">
    <span>确定要删除该街区吗?</span>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowDialog = false">取 消</el-button>
        <el-button type="primary" @click="confirmHandle" :disabled="isDisabled">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, reactive, onMounted, ref } from 'vue'
import { useRouter, onBeforeRouteLeave } from 'vue-router'
import { useStore } from 'vuex'
import { getBlockList, saveBlock } from '@/api/configure'
import { ElMessage } from 'element-plus'
import { Search, Download, Upload, Setting, Plus, Refresh, Delete } from '@element-plus/icons-vue'
import _ from 'lodash'

export default defineComponent({
  name: 'blockConfig',
  setup() {
    const router = useRouter()
    const store = useStore()
    const arr: any[] = []
    let tableData = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: arr,
      listLoading: false,
    })
    let delId = ''
    let isShowDialog = ref(false)
    let isDisabled = ref(false)

    let getBlockListData = async () => {
      let projectId = 1
      let res: any = await getBlockList({ projectId })
      if (res.m == 1) {
        tableData.pageData = res.d.data
      }
    }
    let handleAdd = async () => {
      let insertData = {
        blockId: '',
        projectId: '',
        name: '',
        description: '',
      }
      tableData.pageData.push(insertData)
    }
    let handleDelete = (id: string) => {
      delId = id
      isShowDialog.value = true
    }
    let confirmHandle = ()=>{
      let pageData = tableData.pageData
      let index = pageData.findIndex((item) => {
        return item.blockId == delId
      })
      pageData.splice(index, 1)
      isShowDialog.value = false
    }
    let handleSave = async () => {
      let postData = {
        blocks: tableData.pageData,
        projectId: 1,
      }
      let res: any = await saveBlock({ ...postData })
      if (res.m == 1) {
        console.log('保存成功')
      } else {
        console.log('保存失败')
      }
    }
    onMounted(async () => {
      getBlockListData()
    })

    return {
      Plus,
      Delete,
      delId,
      tableData,
      handleAdd,
      handleDelete,
      handleSave,
      confirmHandle,
      isShowDialog,
      isDisabled,
    }
  },
})
</script>
<style lang="scss">
.dis_flex {
  display: flex;
  justify-content: flex-end;
}
.mg-operation-box {
  border: 0;
}
</style>
