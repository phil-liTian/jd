<template>
  <div style="padding: 10px">
    <el-container style="background: #fff">
      <el-header>
        <h1>查询</h1>
        <el-divider />
      </el-header>
      <el-main>
        <el-form label-width="130" ref="formHeadersRef" :model="formHeaders">
          <el-row>
            <el-col :span="8">
              <el-form-item label="商户名称:" prop="ShopName">
                <el-input v-model="formHeaders.ShopName" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="数字化门店状态:" prop="nfcShopStatus">
                <el-select v-model="formHeaders.nfcShopStatus" placeholder="请选择">
                  <el-option label="全部" :value="null"></el-option>
                  <el-option label="已同步" :value="1"></el-option>
                  <el-option label="已更新" :value="2"></el-option>
                  <el-option label="已删除" :value="3"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="绑定状态:" prop="bindStatus">
                <el-select v-model="formHeaders.bindStatus" placeholder="请选择">
                  <el-option label="全部" :value="null"></el-option>
                  <el-option label="已绑定" :value="1"></el-option>
                  <el-option label="待绑定" :value="2"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="商户状态:" prop="mpShopStatus">
                <el-select v-model="formHeaders.mpShopStatus" placeholder="请选择">
                  <el-option label="全部" :value="null"></el-option>
                  <el-option label="正常" :value="1"></el-option>
                  <el-option label="删除" :value="2"></el-option>
                  <el-option label="冻结" :value="3"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="数字化门店名称:" prop="nfcShopName">
                <el-input v-model="formHeaders.nfcShopName" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="数字化门店ID:" prop="nfcShopId">
                <el-input v-model="formHeaders.nfcShopId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-space :size="24">
              <el-button plain round @click="formBtnHanlder('search')" :icon="Search" type="primary">查询</el-button>
              <el-button plain round @click="formBtnHanlder('reset')" :icon="RefreshLeft" type="primary">重置</el-button>
            </el-space>
          </el-form-item>
          <el-form-item label-width="0">
            <h1 style="margin-right: 12px">NFC设备商户列表</h1>
            <el-button  @click="formBtnHanlder('sync')" type="primary">同步数字化商户信息</el-button>
            <el-button  icon="Download" @click="formBtnHanlder('exoport')" type="primary">导出</el-button>
          </el-form-item>
          <el-form-item label-width="0">
            <el-table center :data="tableData.data" stripe highlight-current-row>
              <el-table-column width="180" label="数字化门店ID" property="digitalShopId" />
              <el-table-column width="180" label="数字化门店名称" property="digitalShopName" />
              <el-table-column width="180" label="数字化门店地址" show-overflow-tooltip property="digitalShopAddress" />
              <el-table-column width="180" label="商户ID" property="shopId" />
              <el-table-column width="180" label="商户名称" property="shopName" />
              <el-table-column width="180" label="项目名称" property="mallName" />
              <el-table-column label="业态" property="typeName" />
              <el-table-column width="150" label="数字化门店状态" property="nfcShopStatusDes" />
              <el-table-column width="130" label="绑定状态" property="nfcShopBindStatusDes" />
              <el-table-column label="商户状态" property="mpShopStatusDes" />

              <el-table-column width="200" label="操作" property="">
                <template v-slot="scope">
                  <el-space>
                    <el-button v-if="scope.row.nfcShopStatus === 3" @click="tableBtnsHandler('delete', scope.row)" type="primary" link>删除</el-button>
                    <el-button v-if="scope.row.nfcShopBindStatus === 1" @click="tableBtnsHandler('bind', scope.row)" type="primary" link>重新绑定</el-button>
                    <el-button v-if="scope.row.nfcShopBindStatus === 2" @click="tableBtnsHandler('bind', scope.row)" type="primary" link>绑定</el-button>
                    <el-button @click="tableBtnsHandler('logs', scope.row)" type="primary" link>查看日志</el-button>
                  </el-space>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item label-width="0">
            <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
          </el-form-item>
        </el-form>
      </el-main>
    </el-container>
  </div>
  <el-dialog center title="绑定商户" v-model="dialogObj.shopObj.show">
    <el-form>
      <!-- <el-form></el-form> -->
      <el-form-item label="请选择要绑定的商户">
        <el-select style="width: 300px" filterable v-model="dialogObj.shopObj.shopId" placeholder="请选择">
          <el-option v-for="(item, index) in shopList" :value="item.value" :label="item.label"></el-option>
        </el-select>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="dialogObj.shopObj.show = false">取消</el-button>
      <el-button type="primary" @click="dialogBntshandler">确定</el-button>
    </template>
  </el-dialog>
  <el-dialog center title="日志" v-model="dialogObj.logsObj.show">
    <el-table center :data="dialogObj.logsObj.data" stripe highlight-current-row>
      <el-table-column label="操作人ID" property="operatorID" />
      <el-table-column label="操作人名称" property="operatorName" />
      <el-table-column label="操作时间" property="operatorTime" />
      <el-table-column label="备注" property="remarks" />
    </el-table>
    <template #footer>
      <el-button type="primary" @click="dialogObj.logsObj.show = false">关闭</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import { dayjs } from 'element-plus'
import { Search, Download, RefreshLeft } from '@element-plus/icons-vue'
import checkPermission from '@/utils/permission'
const route = useRoute()
const router = useRouter()
const formHeadersRef = ref<FormInstance>()
const shopList = ref<any>()
const isDisabled = ref(false)
const groupId = ref(route.query.mgroupID || 0)
const dialogObj = ref<any>({
  logsObj: { show: false, data: null },
  shopObj: { show: false, shopId: '', itemData: null },
})
const formHeaders = ref<any>({
  bindStatus: null, //1已绑定2，待绑定
  mallId: route.query?.mallID,
  groupId:groupId.value,
  lastId: 0,
  mpShopStatus: '', //：1, 正常；2, 删除；3, 冻结；
  nfcShopId: '',
  nfcShopName: '',
  nfcShopStatus: '', //1, 已同步；2, 已更新；3, 已删除
  shopId: '',
  ShopName:'',
  pageIndex: 1,
  pageSize: 10,
})

const tableData = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  getList()
}
//获取列表数据
const getList = async () => {
  const res: any = await alipayGetNFCShopListAPI({ ...formHeaders.value })
  if (res?.bizCode === 1 && res?.data) {
    res.data?.data.forEach((item: any) => {
      let applyDesc = '/'
      if (item.applyRefundChannel === 1) {
        applyDesc = '用户申请退款'
      } else if (item.applyRefundChannel == 2) {
        applyDesc = '客服申请退款'
      }
      item.applyRefundChannelDesc = applyDesc
    })
    tableData.value = res.data
  }
}

onMounted(() => {
  // getMallList()
  getList()
  // getShopList()
})
const getShopList = async () => {
  const para: any = {}
  para.mallId = route.query.mallID
  para.status = 1
  para.groupId = groupId.value
  const res: any = await getShopListByMallId(para)
  if (res.bizCode === 1 && res?.data) {
    const result = res.data
    shopList.value = result.map((item: any) => {
      return { value: item.id, label: `${item.name}[${item.id}]` }
    })
  }
}
const formBtnHanlder = async (type: string) => {
  if (type === 'search') {
    handleSearch()
  } else if (type === 'reset') {
    if (!formHeadersRef.value) return
    formHeadersRef.value.resetFields()
    handleSearch()
  } else if (type === 'exoport') {
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'success',
    })
      .then(() => {
        // 跳转到下载中心
        var url = `${config.local}/a/home/export/list?mgroupID=${groupId.value}`
        window.open(url)
        console.log('跳转到下载中心')
      })
      .catch(() => {})
    const res: any = await alipayDownloadNFCShopListAPI({
      ...formHeaders.value,
      pageIndex: tableData.value.pageIndex,
      pageSize: tableData.value.pageSize,
    })
  } else if (type === 'sync') {
    const loading = ElLoading.service({
      lock: true,
      text: 'Loading',
      background: 'rgba(0, 0, 0, 0.7)',
    })
    if (isDisabled.value) {
      ElMessage.success('信息已同步，请稍后再进行同步操作')
      loading.close()
      return
    }
    isDisabled.value = true

    const res: any = await alipaySyncNFCShopAPI({ mallId: route.query.mallID ,groupId:groupId.value})
    if (res?.bizCode == 1) {
      ElMessage.success('同步成功')
    }
    loading.close()
    // 5分钟后重新启用按钮
    setTimeout(() => {
      isDisabled.value = false
    }, 300000)
  }
}

const tableBtnsHandler = async (type: any, data: any) => {
  if (type === 'delete') {
    //删除
    ElMessageBox.confirm('确定要删除？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '再想想',
      type: 'warning',
    }).then(async () => {
      //点击确认
      const res: any = await alipayDelNFCShopAPI({ id: data.id, mallId: route.query.mallID,groupId:groupId.value })
      if (res?.bizCode === 1) {
        ElMessage.success('操作成功')
        getList()
      }
    })
  } else if (type === 'bind') {
    //重新绑定
    dialogObj.value.shopObj = {
      show: true,
      shopId: data.mpShopId,
      itemData: data,
    }
  } else if (type === 'logs') {
    //查看日志
    const res: any = await alipayGetNFCShopLogListAPI({ id: data.id, mallId: route.query.mallID,groupId:groupId.value })
    if (res?.bizCode === 1) {
      dialogObj.value.logsObj.show = true
      dialogObj.value.logsObj.data = res.data
    }
  }
}
const handleSearch = () => {
  formHeaders.value.pageIndex = 1
  tableData.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}
const dialogBntshandler = async () => {
  const res: any = await alipayGetBindMpShopInfoAPI({ id: dialogObj.value.shopObj.itemData.id, mallId: route.query.mallID, mpShopId: dialogObj.value.shopObj.shopId,groupId:groupId.value })
  if (res?.bizCode === 1) {
    ElMessage.success('操作成功')
    dialogObj.value.shopObj.show = false
    getList()
  }
}
</script>
<style lang="scss"></style>
