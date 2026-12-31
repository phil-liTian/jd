<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-operation-box dis_flex">
          <el-button plain type="primary" :icon="Download" @click="addActivityHandle">批量打包导出</el-button>
          <el-button plain type="primary" :icon="Plus" @click="handleAdd">添加楼层</el-button>
        </div>
        <el-form>
          <div class="mg-result-box">
            <el-table :data="tableData.pageData" ref="multipleTable" stripe v-loading="tableData.listLoading">
              <el-table-column prop="floorId" label="楼层ID" width="120">
                <template v-slot="scope">
                  <el-input v-model="scope.row.floorId" clearable></el-input>
                </template>
              </el-table-column>
              <el-table-column prop="name" label="楼层名称" width="120">
                <template v-slot="scope">
                  <el-input v-model="scope.row.name" clearable></el-input>
                </template>
              </el-table-column>
              <el-table-column prop="theme" label="楼层主题" width="200">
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
              <el-table-column prop="hasShop" label="是否有商户" width="120">
                <template v-slot="scope">
                  <el-select v-model="scope.row.hasShop" collapse-tags style="width: 100%" clearable placeholder="请选择是否有商户">
                    <el-option value="是" label="是" :key="true"></el-option>
                    <el-option value="否" label="否" :key="false"></el-option>
                  </el-select>
                </template>
              </el-table-column>
              <el-table-column prop="isEntrance" label="是否为入口楼层" width="200">
                <template v-slot="scope">
                  <el-select v-model="scope.row.isEntrance" collapse-tags style="width: 100%" clearable placeholder="请选择是否为入口楼层">
                    <el-option value="true" label="是" :key="1"></el-option>
                    <el-option value="false" label="否" :key="0"></el-option>
                  </el-select>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="200">
                <template v-slot="scope">
                  <el-button type="text" size="small" :icon="Delete" @click="handleDelete(scope.row.floorId)">删除</el-button>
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
            <el-button type="primary" @click="addActivityHandle">保存</el-button>
            <el-button plain type="primary" @click="addActivityHandle">取消</el-button>
          </div>
        </el-form>
      </div>
    </div>
  </div>
  <el-dialog title="温馨提示" v-model="isShowDialog" width="30%" :before-close="closeHandle">
    <span>确定删除该楼层吗?</span>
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
import { floorList, saveFloor } from '@/api/configure'
import { ElMessage } from 'element-plus'
import { Download, Plus, Delete } from '@element-plus/icons-vue'
import _ from 'lodash'
interface msgi {
  [propName: string]: string
}
const msgo: msgi = { '1': '上线', '2': '下线', '3': '删除' }

export default defineComponent({
  name: 'floorConfig',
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

    let getFloorListData = async () => {
      let projectId = 1
      let res: any = await floorList({ projectId })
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
      let res: any = await saveFloor({ ...postData })
      if (res.m == 1) {
        console.log('保存成功')
      } else {
        console.log('保存失败')
      }
    }
    onMounted(async () => {
      getFloorListData()
    })

    return {
      Download,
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
  justify-content: space-between;
}
.mg-operation-box {
  border: 0;
}
</style>
