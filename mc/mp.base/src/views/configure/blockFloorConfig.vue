
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="rform" label-width="120px" size="large" :model="formData" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="街区">
                  <el-select v-model="formData.blockSelected" style="width: 100%" clearable placeholder="请选择街区">
                    <el-option v-for="item in blockList" :value="item.blockId" :label="item.name" :key="item.blockId"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div class="mg-operation-box dis_flex">
          <el-button plain type="primary" :icon="Plus" @click="handleAdd">添加楼层</el-button>
        </div>
        <div class="mg-result-box">
          <el-table :data="tableData.pageData" ref="multipleTable" stripe v-loading="tableData.listLoading">
            <el-table-column prop="floorId" label="楼层ID" width="120">
              <template v-slot="scope">
                <el-input v-model="scope.row.floorId" clearable></el-input>
              </template>
            </el-table-column>
            <el-table-column prop="name" label="楼层名称" width="200">
              <template v-slot="scope">
                <el-input v-model="scope.row.name" clearable></el-input>
              </template>
            </el-table-column>
            <el-table-column prop="name" label="楼层主题" width="200">
              <template v-slot="scope">
                <el-input v-model="scope.row.theme" clearable></el-input>
              </template>
            </el-table-column>
            <el-table-column prop="hasPark" label="是否有停车场" width="200">
              <template v-slot="scope">
                <el-select v-model="scope.row.hasPark" style="width: 100%" clearable placeholder="请选择是否有停车场">
                  <el-option value="true" label="是" :key="1"></el-option>
                  <el-option value="false" label="否" :key="0"></el-option>
                </el-select>
              </template>
            </el-table-column>
            <el-table-column prop="hasShop" label="是否有商户" width="200">
              <template v-slot="scope">
                <el-select v-model="scope.row.hasShop" style="width: 100%" clearable placeholder="请选择是否有商户">
                  <el-option value="true" label="是" :key="1"></el-option>
                  <el-option value="false" label="否" :key="0"></el-option>
                </el-select>
              </template>
            </el-table-column>
            <el-table-column prop="isEntrance" label="是否为入口楼层" width="200">
              <template v-slot="scope">
                <el-select v-model="scope.row.isEntrance" style="width: 100%" clearable placeholder="请选择是否为入口楼层">
                  <el-option value="true" label="是" :key="1"></el-option>
                  <el-option value="false" label="否" :key="0"></el-option>
                </el-select>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200">
              <template v-slot="scope">
                <el-button type="text" :icon="Delete" size="small" @click="handleDelete(scope.row.floorId)">删除楼层</el-button>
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
  <el-dialog title="温馨提示" v-model="isShowDialog" width="30%" :before-close="closeHandle">
    <span>确定要{{ msg }}吗?</span>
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
import { getBlockList, blockFloorList, saveBlockFloor } from '@/api/configure'
import { ElMessage } from 'element-plus'
import { Search, Download, Upload, Setting, Plus, Refresh, Delete } from '@element-plus/icons-vue'
import _ from 'lodash'

export default defineComponent({
  name: 'blockFloorConfig',
  setup() {
    const router = useRouter()
    const store = useStore()
    let formData = reactive({
      blockSelected: '',
    })
    let blockList = ref([
      {
        blockId: 0,
        name: '',
      },
    ])
    let currentIndex = 0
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
        blockList.value = res.d.data
        getblockFloorListData()
      }
    }
    let getblockFloorListData = async () => {
      let projectId = 1
      let blockID = blockList.value[currentIndex].blockId
      let res: any = await blockFloorList({ projectId, blockID })
      if (res.m == 1) {
        tableData.pageData = res.d.data
      }
    }
    let handleAdd = async () => {
      let insertData = {
        floorId: '',
        hasPark: '',
        name: '',
        hasShop: '',
        isEntrance: '',
        theme: '',
      }
      tableData.pageData.push(insertData)
    }
    let handleDelete = (id: string) => {
      delId = id
      isShowDialog.value = true
    }
    let confirmHandle = () => {
      let pageData = tableData.pageData
      let index = pageData.findIndex((item) => {
        return item.floorId == delId
      })
      pageData.splice(index, 1)
      isShowDialog.value = false
    }
    let handleSave = async () => {
      let postData = {
        floors: tableData.pageData,
        projectId: 1,
      }
      let res: any = await saveBlockFloor({ ...postData })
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
      Download,
      Plus,
      Delete,
      delId,
      blockList,
      currentIndex,
      formData,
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
.mg-operation-box {
  border: 0;
}
.dis_flex {
  display: flex;
  justify-content: flex-end;
}
</style>
