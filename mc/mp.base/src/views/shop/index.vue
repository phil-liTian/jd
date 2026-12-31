<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="150px" size="large" :model="searchData">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="营业状态">
                  <el-select style="width: 100%" v-model="searchData.businessStatus" clearable placeholder="请选择营业状态">
                    <el-option :value="1" label="装修中"></el-option>
                    <el-option :value="2" label="营业中"></el-option>
                    <el-option :value="3" label="暂停营业"></el-option>
                    <el-option :value="4" label="闭店"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="展示状态">
                  <el-select style="width: 100%" v-model="searchData.showStatus" clearable placeholder="请选择展示状态">
                    <el-option :value="1" label="上架"></el-option>
                    <el-option :value="2" label="下架"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="数据状态">
                  <el-select style="width: 100%" v-model="searchData.bizStatus" clearable placeholder="请选择数据状态">
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="2" label="冻结"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="业态">
                  <el-select style="width: 100%" v-model="searchData.commercialTypeId" clearable filterable placeholder="请选择业态">
                    <el-option :value="item.code" :label="item.name" v-for="item in oo.categoryoptions" :key="item.id"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商户类型">
                  <el-select style="width: 100%" v-model="searchData.shopType" clearable filterable placeholder="请选择商户类型">
                    <el-option :value="item.id" :label="item.name" v-for="item in oo.shopoptions" :key="item.id"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关键信息状况">
                  <el-select style="width: 100%" v-model="searchData.queryInformation" clearable placeholder="请选择数据状态">
                    <el-option :value="0" label="完整"></el-option>
                    <el-option :value="1" label="缺落位"></el-option>
                    <el-option :value="2" label="缺logo"></el-option>
                    <el-option :value="3" label="缺头图"></el-option>
                    <el-option :value="4" label="缺电话"></el-option>
                    <el-option :value="5" label="缺简介"></el-option>
                    <el-option :value="6" label="缺必填项"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="街区">
                  <el-select style="width: 100%" v-model="searchData.blockId" clearable filterable placeholder="请选择街区">
                    <el-option :value="item.blockId" :label="item.name" v-for="item in oo.blockoptions" :key="item.id"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="楼层">
                  <el-select style="width: 100%" v-model="searchData.floorId" clearable filterable placeholder="请选择楼层">
                    <el-option :value="item.floorId" :label="item.name" v-for="item in oo.flooroptions" :key="item.id"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="铺号">
                  <el-input v-model="searchData.doorNo" placeholder="请输入铺号" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input v-model="searchData.keyWord" placeholder="ID/名称/别名/拼音" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="自定义编号">
                  <el-input v-model="searchData.shopCode" placeholder="请输入自定义编号" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="default" :icon="Search" round @click="searchHandle">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <a href="/template/商户数据导入模板.xls" download="商户数据导入模板.xls">
            <el-button plain size="default" type="primary">下载模板 </el-button>
          </a>
          <el-button plain size="default" type="primary" @click="addProHandle" class="mg-l-10">新增</el-button>
          <el-button plain size="default" type="primary" @click="batchFreeHandle" class="mg-l-10">批量冻结商户</el-button>

          <a href="/template/商户数据更新导入模板.xls" download="商户数据更新导入模板.xls" class="mg-l-10">
            <el-button plain size="default" type="primary">下载批量更新模板</el-button>
          </a>
        </div>

        <div class="mg-result-box">
          <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading" @selection-change="selectionHandle">
            <el-table-column type="selection" width="55" />
            <el-table-column prop="id" label="ID" width=""></el-table-column>
            <el-table-column prop="name" label="商户名称" width=""></el-table-column>
            <el-table-column prop="commercialTypeName" label="业态"> </el-table-column>
            <el-table-column prop="" label="楼层/铺位号" show-overflow-tooltip>
              <template v-slot="scope">{{ floorHandle(scope.row.floorAndDoorNo) }}</template>
            </el-table-column>
            <el-table-column prop="logo" label="Logo" width="">
              <template v-slot="scope">
                <img :src="`${parseFilePath(scope.row.logo).prev}`" style="width: 40px; height: 40px" v-if="scope.row.logo" />
              </template>
            </el-table-column>
            <el-table-column prop="photo" label="头图" width="">
              <template v-slot="scope">
                <img :src="`${parseFilePath(scope.row.photo).prev}`" style="width: 40px; height: 40px" v-if="scope.row.photo" />
              </template>
            </el-table-column>
            <el-table-column label="关键信息状况" width="">
              <template v-slot="scope">
                {{ scope.row.createrId && scope.row.createrId }}
              </template>
            </el-table-column>
            <el-table-column prop="" label="营业状态" width="">
              <template v-slot="scope">
                {{ filterBusinessHandle(scope.row.businessStatus) }}
              </template>
            </el-table-column>
            <el-table-column prop="" label="展示状态" width="">
              <template v-slot="scope">{{ ShowStatusO[scope.row.showStatus] }}</template>
            </el-table-column>
            <el-table-column prop="" label="数据状态" width="">
              <template v-slot="scope">
                <el-link :type="StatusO[scope.row.bizStatus]" disabled :underline="false">{{ StatusT[scope.row.bizStatus] }}</el-link>
              </template>
            </el-table-column>
            <el-table-column prop="" label="排序权重" width="">
              <template v-slot="scope">
                <el-link type="primary" @click="updateWeightHandle(scope.row)">{{ scope.row.weight }}</el-link>
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="最后修改" width=""></el-table-column>
            <el-table-column prop="operation" label="操作">
              <template v-slot="scope">
                <el-button type="text" size="small" @click="manageHandle(scope.row)">调整状态</el-button>
                <el-button type="text" size="small" @click="editHandle(scope.row)">编辑</el-button>
                <el-button type="text" size="small" @click="deleteHandle(scope.row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="table.total > 0"
            :total="table.total"
            :current-page="table.pageIndex"
            page-size="table.pageSize"
            layout="total, prev, pager, next, jumper"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>

  <!-- 修改排序权重 -->
  <el-dialog title="修改排序权重" v-model="isShowDialog" width="40%" @close="isShowDialog = false">
    <el-form ref="weightref" label-width="170px" size="large" :model="weightform" :rules="weightrules">
      <el-form-item label="排序权重" prop="weight">
        <el-input-number v-model="weightform.weight" class="mx-4" :min="0" clearable controls-position="right" />
      </el-form-item>
    </el-form>
    <template #footer class="dialog-footer">
      <el-button @click="isShowDialog = false">取 消</el-button>
      <el-button type="primary" @click="confirmWeightHandle">确 定</el-button>
    </template>
  </el-dialog>

  <!-- 删除 -->
  <el-dialog title="温馨提示" v-model="isShowDeleteDialog" width="30%" @close="isShowDeleteDialog = false">
    <span
      >确认要删除<el-link type="danger" :underline="false">{{ shopname }}</el-link
      >吗？
    </span>
    <template #footer class="dialog-footer">
      <el-button @click="isShowDeleteDialog = false">取 消</el-button>
      <el-button type="primary" @click="confirmDeleteHandle">确 定</el-button>
    </template>
  </el-dialog>

  <!-- 冻结商户 -->
  <el-dialog title="批量冻结商户" v-model="isShowBatchDialog" width="40%" @close="isShowBatchDialog = false">
    <span>确认要冻结选中的商户吗？ </span>
    <p><el-switch v-model="batchform.isSyncStaus" /><span class="mg-l-5">默认将商户营业状态批量更新为闭店、商户展示状态调整为下架</span></p>
    <div style="line-height: normal">
      <el-link type="danger" :underline="false" class="el-link-tip">注意：</el-link>

      <el-link type="danger" :underline="false" class="el-link-tip"
        >1.数据状态为冻结时，商户账号无法再登录、用户端不再展示该商户（无论展示状态是否为上架），且商户数据不可被接口查询或更改；</el-link
      >

      <el-link type="danger" :underline="false" class="el-link-tip"
        >2.冻结时默认将商户营业状态批量更新为闭店、商户展示状态调整为下架，如无需调整请关闭开关。</el-link
      >
    </div>
    <template #footer class="dialog-footer">
      <el-button @click="isShowBatchDialog = false">取 消</el-button>
      <el-button type="primary" @click="confirmBatchHandle">确 定</el-button>
    </template>
  </el-dialog>

  <!-- 调整状态 -->
  <el-dialog title="调整状态" v-model="isShowStatusDialog" width="50%" @close="isShowStatusDialog = false">
    <el-form ref="statusref" label-width="70px" size="large" :model="statusform">
      <el-form-item label="">
        <span>当前营业状态：</span>
        <span class="wd-100"
          >{{ curtxt.bussinesstxt }}
          <el-popover placement="top-start" width="500px" trigger="hover">
            <div>
              指商户营业状态，串联商户整个营业生命周期，从开店装修到退租闭店。

              <p>装修中：指商户尚未开业经营；</p>

              <p>营业中：指商户处于正常经营状态；</p>

              <p>暂停营业：指商户因特殊原因暂时停止营业，包括因疫情、节庆等状况暂时停止营业的情况；</p>

              <p>闭店：指商户彻底停止营业，如退租撤店、欠租关店等情况；</p>
            </div>
            <template #reference>
              <el-icon class="el-icon-question mg-l-10"><QuestionFilled /></el-icon>
            </template> </el-popover
        ></span>

        <span
          >最新营业状态：
          <el-select v-model="statusform.businessStatus" clearable placeholder="请选择营业状态">
            <el-option :value="1" label="装修中"></el-option>
            <el-option :value="2" label="营业中"></el-option>
            <el-option :value="3" label="暂停营业"></el-option>
            <el-option :value="4" label="闭店"></el-option> </el-select
        ></span>
        <el-link type="danger" :underline="false" class="el-link-tip">注意：营业状态为闭店时，建议展示状态调整为下架，数据状态调整为冻结。</el-link>
      </el-form-item>
      <el-form-item label=" ">
        <span>当前展示状态：</span>
        <span class="wd-100"
          >{{ curtxt.showtxt
          }}<el-popover placement="top-start" width="500px" trigger="hover">
            <div>指商户在用户端商户列表上下架展示的状态，“上架”为展示，“下架”则不展示。</div>
            <template #reference>
              <el-icon class="el-icon-question mg-l-10"><QuestionFilled /></el-icon>
            </template> </el-popover
        ></span>
        <span
          >最新展示状态：
          <el-select v-model="statusform.showStatus" clearable placeholder="请选择展示状态">
            <el-option :value="1" label="上架"></el-option>
            <el-option :value="2" label="下架"></el-option> </el-select
        ></span>
      </el-form-item>
      <el-form-item label=" ">
        <span>当前数据状态：</span>
        <span class="wd-100"
          >{{ curtxt.biztxt
          }}<el-popover placement="top-start" width="500px" trigger="hover">
            <div>
              指商户数据在系统中的状态。 “冻结”状态下，商户账号无法再登录、用户端不再展示该商户（无论展示状态是否为上架），且商户数据不可被接口查询或更改。
              “冻结”状态商户建议将营业状态同步调整为“闭店”。
            </div>
            <template #reference>
              <el-icon class="el-icon-question mg-l-10"><QuestionFilled /></el-icon>
            </template> </el-popover
        ></span>
        <span
          >最新数据状态：
          <el-select v-model="statusform.bizStatus" clearable placeholder="请选择数据状态">
            <el-option :value="1" label="正常"></el-option>
            <el-option :value="2" label="冻结"></el-option> </el-select
        ></span>
        <div style="line-height: normal">
          <div>
            <el-link type="danger" :underline="false" class="el-link-tip">注意：</el-link>
          </div>
          <el-link type="danger" :underline="false" class="el-link-tip"
            >1.数据状态为冻结时，商户账号无法再登录、用户端不再展示该商户（无论展示状态是否为上架），且商户数据不可被接口查询或更改；</el-link
          >

          <el-link type="danger" :underline="false" class="el-link-tip"> 2.冻结时默认展示状态调整为下架，且营业状态调整为闭店，如无需调整请手动纠正。</el-link>
        </div></el-form-item
      >
    </el-form>
    <template #footer class="dialog-footer">
      <el-button @click="isShowStatusDialog = false">取 消</el-button>
      <el-button type="primary" @click="confirmStatusHandle">确 定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, reactive, onMounted, ref, toRefs } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Search, QuestionFilled } from '@element-plus/icons-vue'
import { getBaseData } from '@/api/project'
import { getCategoryList, getShopList, updateWeight, deleteShop, updateShopStatus, batchShopStatus } from '@/api/shop'
import { getBlockList, floorList } from '@/api/configure'
import { StatusO, StatusT, GroupTypeO, TestO, ShowStatusO, BusinessOptions } from '@/utils/common'
import { parseFilePath } from '@/utils/index'
export default defineComponent({
  components: {
    QuestionFilled,
  },
  setup() {
    const store = useStore()
    const router = useRouter()
    const projectId = store.getters.projectId

    let searchData = reactive({
      businessStatus: '',
      showStatus: '',
      bizStatus: '',
      commercialTypeId: '',
      shopType: '',
      queryInformation: '',
      blockId: '',
      floorId: '',
      doorNo: '',
      keyWord: '',
      shopCode: '',
    })

    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: [],
      listLoading: true,
    })

    const oo = reactive({
      flooroptions: [],
      blockoptions: [],
      categoryoptions: [],
      shopoptions: [],
    })

    let getListHandle = async () => {
      let { pageIndex, pageSize } = table

      table.listLoading = true
      let res: any = await getShopList({ ...searchData, pageIndex, pageSize, projectId: store.getters.projectId })
      table.listLoading = false
      if (res.m == 1) {
        table.pageData = res?.d?.data?.list
        table.total = res?.d?.data?.totalCount
      }
    }

    let paginationFunc = (cur: number) => {
      table.pageIndex = cur
      getListHandle()
    }

    let searchHandle = () => {
      table.pageIndex = 1
      getListHandle()
    }

    let isShowDeleteDialog = ref(false)
    let isShowStatusDialog = ref(false)
    let isShowDialog = ref(false)

    let filterBusinessHandle = (businessStatus: number) => {
      const o: any = BusinessOptions.find((item: any) => item.value == businessStatus) || {}
      return o.name || ''
    }

    //编辑商户
    let editHandle = (row: any) => {
      let { id } = row
      router.push({
        name: 'ShopDetail',
        query: {
          id,
        },
      })
    }

    let curtxt = reactive({
      bussinesstxt: '',
      showtxt: '',
      biztxt: '',
    })

    //调整状态
    let statusformob = reactive({
      statusform: {
        bizStatus: '',
        businessStatus: '',
        showStatus: '',
        id: '',
      },
    })

    //调整状态
    let manageHandle = (row: any) => {
      isShowStatusDialog.value = true
      let { businessStatus, showStatus, bizStatus, id } = row
      curtxt.bussinesstxt = filterBusinessHandle(businessStatus)
      curtxt.showtxt = ShowStatusO[showStatus]
      curtxt.biztxt = StatusT[bizStatus]
      statusformob.statusform = { businessStatus, showStatus, bizStatus, id }
    }

    //确认调整状态
    let confirmStatusHandle = async () => {
      let res: any = await updateShopStatus(statusformob.statusform)
      let { m, e } = res
      if (m == 1) {
        ElMessage.success({
          message: '调整成功',
          type: 'success',
          duration: 1000,
          onClose: () => {
            isShowStatusDialog.value = false

            getListHandle()
          },
        })
      }
    }
    let shopname = ref('')
    let weightform = reactive({
      weight: 0,
      id: '',
    })
    let weightrules = reactive({
      weight: [{ required: true, message: '请输入权重', trigger: 'blur' }],
    })
    //删除商铺
    let deleteHandle = (row: any) => {
      let { name, id } = row
      shopname.value = name
      weightform.id = id
      isShowDeleteDialog.value = true
    }

    let confirmDeleteHandle = async () => {
      let { id } = weightform
      let res: any = await deleteShop({ id })
      if (res.m == 1) {
        ElMessage.success({
          message: '删除成功',
          type: 'success',
          duration: 1500,
          onClose: () => {
            isShowDeleteDialog.value = false
            getListHandle()
          },
        })
      }
    }

    let addProHandle = () => {
      router.push({
        name: 'ShopDetail',
      })
    }

    //修改权重
    const updateWeightHandle = (row: any) => {
      let { id } = row
      weightform.id = id
      isShowDialog.value = true
    }

    const confirmWeightHandle = async () => {
      let res: any = await updateWeight(weightform)
      if (res.m == 1) {
        ElMessage.success({
          message: '修改成功',
          type: 'success',
          duration: 1500,
          onClose: () => {
            isShowDialog.value = false

            getListHandle()
          },
        })
      }
    }

    let getBaseDataHandle = async () => {
      let res: any = await getBaseData({ code: 3 })
      if (res.m == 1) {
        oo.shopoptions = res.d.data || []
      }
    }

    //查询街区
    let getBlockListHandle = async () => {
      let res: any = await getBlockList({ projectId })
      if (res.m == 1) {
        oo.blockoptions = res?.d?.data || []
      }
    }

    //查询楼层
    let floorListHandle = async () => {
      let res: any = await floorList({ projectId })
      if (res.m == 1) {
        oo.flooroptions = res?.d?.data || []
      }
    }

    let getCategoryListHandle = async () => {
      let res: any = await getCategoryList({ projectId, code: 0 })
      if (res.m == 1) {
        oo.categoryoptions = res?.d?.data || []
      }
    }

    //楼层铺号
    let floorHandle = (arr: []) => {
      if (!arr || !arr.length) {
        return ''
      }
      let newarr = arr.map((item: any) => {
        return item.floorName + '/' + item.doorNo
      })

      return newarr.join(',')
    }

    let batchform = reactive({
      ids: [],
      bizStatus: 2,
      isSyncStaus: true,
    })
    let isShowBatchDialog = ref(false)
    let selectionHandle = (row: any) => {
      batchform.ids = row.map((item: any) => item.id)
    }

    //批量冻结
    let batchFreeHandle = () => {
      let { ids } = batchform
      if (!ids.length) {
        ElMessage({
          offset: 200,
          duration: 1000,
          message: '请选择商户',
          type: 'warning',
        })
        return
      }
      isShowBatchDialog.value = true
    }

    //确认批量冻结
    let confirmBatchHandle = async () => {
      let res: any = await batchShopStatus(batchform)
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
            isShowBatchDialog.value = false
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

    onMounted(async () => {
      await getBaseDataHandle()
      await getCategoryListHandle()
      await getBlockListHandle()
      await floorListHandle()
      getListHandle()
    })
    return {
      ...toRefs(statusformob),
      weightrules,
      weightform,
      floorHandle,
      updateWeightHandle,
      confirmWeightHandle,
      confirmDeleteHandle,
      confirmStatusHandle,
      oo,
      curtxt,
      shopname,
      deleteHandle,
      isShowDeleteDialog,
      isShowStatusDialog,
      isShowDialog,
      manageHandle,
      editHandle,
      Search,
      StatusO,
      ShowStatusO,
      GroupTypeO,
      TestO,
      StatusT,
      BusinessOptions,
      filterBusinessHandle,
      searchData,
      table,
      paginationFunc,
      searchHandle,
      addProHandle,
      isShowBatchDialog,
      batchform,
      parseFilePath,
      selectionHandle,
      batchFreeHandle,
      confirmBatchHandle,
    }
  },
})
</script>
<style lang="scss"></style>
