<template>
  <el-dialog v-model="dialogVisible" :title="title" width="90%" :before-close="handleClose">
    <!-- 查询条件 -->
    <div class="c-mg-search-box">
      <el-form ref="formRef" label-width="120px" size="large" :model="form" class="c-search-form">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="集团券模板编号">
              <el-select
                v-model="form.couponDataStr"
                filterable
                remote
                :remote-method="couponTmpNoInputAssociation"
                :loading="couponDataSelectLoading"
                clearable
                style="width: 100%"
              >
                <el-option v-for="item in couponDataArr" :key="item.id" :value="`id=${item.id}&name=${item.name}&ruleNo=${item.ruleno}`" :label="item.ruleno"
                  >{{ item.ruleno }}[{{ item.name }}]</el-option
                >
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="券类型" prop="type">
              <el-select v-model="form.type" style="width: 100%" clearable>
                <el-option v-for="(item, index) in dictData.cardVoucherTypeDict" :key="index" :value="item.key" :label="item.value" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="券名称">
              <el-select
                v-model="form.couponDataStr"
                filterable
                remote
                :remote-method="couponNameInputAssociation"
                :loading="couponDataSelectLoading"
                clearable
                style="width: 100%"
              >
                <el-option v-for="item in couponDataArr" :key="item.id" :value="`id=${item.id}&name=${item.name}&ruleNo=${item.ruleno}`" :label="item.name"
                  >{{ item.name }}[{{ item.ruleno }}]</el-option
                >
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="核销方" prop="verification">
              <el-select v-model="form.verification" style="width: 100%" clearable>
                <el-option :value="2" label="项目"></el-option>
                <el-option :value="3" label="商户"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button size="default" :icon="Search" round @click="handleSearch()">搜索</el-button>
        </el-form-item>
      </el-form>
    </div>
    <!-- 操作按钮 -->
    <div class="c-mg-operation-box">
      <div>
        <el-button v-for="(item, index) in dictData.cardVoucherTypeDict" :key="index" plain type="primary" @click="handleAdd(item.key)">
          新增{{ item.value }}
        </el-button>
      </div>
    </div>
    <!-- 数据表格 -->
    <div class="c-mg-result-box">
      <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading" highlight-current-row @current-change="handleCurrentChange">
        <el-table-column width="40">
          <template v-slot="scope">
            <el-radio v-model="currentRow.ruleNo" :label="scope.row.ruleNo">&nbsp;</el-radio>
          </template>
        </el-table-column>
        <el-table-column prop="typeName" label="券类型" min-width="100"></el-table-column>
        <el-table-column prop="ruleNo" label="集团券模板编号" min-width="190"></el-table-column>
        <el-table-column prop="name" label="券名称" min-width="120"></el-table-column>
        <el-table-column label="券模板有效期" min-width="180">
          <template v-slot="scope">
            <div>{{ scope.row.startTime?.split(' ')[0] }}生效 , {{ scope.row.endTime?.split(' ')[0] }}失效</div>
          </template>
        </el-table-column>
        <el-table-column prop="yxq" label="券使用有效期" min-width="180"></el-table-column>
        <el-table-column label="适用项目" min-width="100">
          <template v-slot="scope">
            <el-link type="primary" :underline="false" @click="handleLookMall(scope.row)">查看详情</el-link>
          </template>
        </el-table-column>
        <el-table-column label="核销方" min-width="100">
          <template v-slot="scope">
            <div v-if="scope.row.verification === 2">项目</div>
            <div v-if="scope.row.verification === 3">商户</div>
          </template>
        </el-table-column>
        <el-table-column label="券适用商户" min-width="120">
          <template v-slot="scope">
            <el-link v-if="scope.row.verification === 3" type="primary" :underline="false" @click="handleLookShop(scope.row)"
              >查看{{ scope.row.joinShopList?.length || 0 }}个商户</el-link
            >
          </template>
        </el-table-column>
        <el-table-column prop="storeCount" label="总库存" min-width="100"></el-table-column>
        <el-table-column prop="storeOverCount" label="可用库存" min-width="100"></el-table-column>
        <el-table-column label="最后修改" min-width="180">
          <template v-slot="scope">
            <div>
              {{ scope.row.updateTime }}
              ,
              <span v-if="scope.row.updateName">{{ scope.row.updateName }}</span>
              <span v-else>{{ scope.row.createName }}</span>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="c-mg-pagination-box">
      <el-pagination
        v-show="table.total > 0"
        :total="table.total"
        :current-page="table.pageIndex"
        :page-size="table.pageSize"
        layout="total, prev, pager, next, jumper"
        @current-change="handleSearch"
      />
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit">确认</el-button>
      </span>
    </template>
  </el-dialog>

  <!-- 选择商场组件 -->
  <SelectMall ref="selectMallRef" :groupId="groupId" :disabled="true" />

  <!-- 选择商户组件 -->
  <SelectShop ref="selectShopRef" :disabled="true" />
</template>

<script lang="ts">
import { defineComponent, reactive, ref, computed, toRefs, nextTick } from 'vue'
import { useStore } from 'vuex'
import { Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getCouponDataSelect, getSelectCouponTmpList } from '@/api/coupon'
import SelectMall from '@/components/SelectMall/index.vue'
import SelectShop from '@/components/SelectShop/index.vue'

export default defineComponent({
  components: {
    SelectMall,
    SelectShop,
  },
  props: {
    // 集团ID
    groupId: {
      type: [Number, String],
      required: true,
    },
  },
  emits: ['selectCoupon'],
  setup(props, context) {
    const store = useStore()
    const { groupId } = toRefs(props)

    // 字典数据
    let dictData = computed(() => store.getters.couponDictData)
    // dialog显示隐藏
    const dialogVisible = ref(false)
    // dialog标题
    const title = '选择券'
    // 券数据下拉数据源
    const couponDataArr = ref([])
    // 券数据下拉框是否loading中
    const couponDataSelectLoading = ref(false)
    // 表单ref
    const formRef = ref()
    // 查询条件
    const form = reactive({
      couponDataStr: '',
      type: null,
      verification: null,
    })
    // 表格对象
    const table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: [],
      listLoading: false,
    })
    // 选中表格数据
    const currentRow = ref({})
    // 选择商场弹窗组件ref
    const selectMallRef = ref<InstanceType<typeof SelectMall>>()
    // 选择商户弹窗组件ref
    const selectShopRef = ref<InstanceType<typeof SelectShop>>()

    /**
     * 集团券模板编号输入联想
     */
    const couponTmpNoInputAssociation = (query: string) => {
      getCouponDataArr(query, 'RuleNo')
    }

    /**
     * 券名称输入联想
     */
    const couponNameInputAssociation = (query: string) => {
      getCouponDataArr(query, 'Name')
    }

    /**
     * 获取券数据下拉数据源
     */
    const getCouponDataArr = async (query: string, fieldName: string) => {
      if (query) {
        couponDataSelectLoading.value = true

        const para: any = {}
        para.groupId = groupId.value
        para.blevelType = 1
        para.platformType = 1
        para.isOnlyValidData = true
        para.maxSelectSize = 10
        para.fieldName = fieldName
        para.fieldValue = query
        const res: any = await getCouponDataSelect(para)

        couponDataSelectLoading.value = false
        if (res.bizCode === 1) {
          couponDataArr.value = res.data || []
        }
      } else {
        couponDataArr.value = []
      }
    }

    /**
     * 查询列表数据
     */
    const handleSearch = async (pageIndex = 1) => {
      table.listLoading = true

      const para: any = {}
      para.groupId = groupId.value
      para.blevelType = 1
      para.platformType = 1
      para.type = '1,2,3,4,5,6,7'
      para.isOnlyValidData = true
      para.pageIndex = table.pageIndex = pageIndex
      para.pageSize = table.pageSize
      // 查询表单数据
      const couponDataParams = new URLSearchParams(form.couponDataStr)
      const id = parseInt(couponDataParams.get('id') as string)
      const name = couponDataParams.get('name')
      const ruleNo = couponDataParams.get('ruleNo')
      const { verification, type } = form
      para.cvr = {
        groupId: groupId.value,
        state: 3,
        id,
        name,
        ruleNo,
        verification,
        type: type || 0,
      }
      const res: any = await getSelectCouponTmpList(para)

      table.listLoading = false
      if (res.bizCode === 1) {
        table.pageData = res.data?.list || []
        table.total = res.data?.totalCount || 0
      }
    }

    /**
     * 新增
     */
    const handleAdd = (type: string) => {
      window.open(`/a/coupon/template/groupEdit?mgroupID=${groupId.value}&couponType=${type}`)
    }

    /**
     * 查看适用项目
     */
    const handleLookMall = (row: any) => {
      const { joinMallList } = row
      if (selectMallRef.value) {
        selectMallRef.value.checkList = joinMallList.map((item: any) => {
          return item.id
        })
        selectMallRef.value.handleOpen()
      }
    }

    /**
     * 查看适用商户
     */
    const handleLookShop = (row: any) => {
      const { joinMallList, joinShopList } = row
      if (selectShopRef.value) {
        selectShopRef.value.tabList = joinMallList.map((item: any) => {
          // 先过滤出来每个商场的商户集合
          const mallShopList = joinShopList.filter((jtem: any) => {
            return jtem.mallId === item.id
          })
          return {
            id: item.id,
            name: item.name,
            checkList: mallShopList.map((jtem: any) => {
              return jtem.id
            }),
          }
        })
        selectShopRef.value.handleOpen()
      }
    }

    /**
     * 表格单选
     */
    const handleCurrentChange = (val: any) => {
      currentRow.value = val || {}
    }

    /**
     * 打开弹窗
     */
    const handleOpen = () => {
      dialogVisible.value = true
      nextTick(() => {
        formRef.value?.resetFields()
        handleSearch()
      })
    }

    /**
     * 关闭弹窗
     */
    const handleClose = () => {
      dialogVisible.value = false
    }

    /**
     * 提交
     */
    const handleSubmit = () => {
      if (!Object.keys(currentRow.value).length) {
        ElMessage({
          type: 'warning',
          message: '请先选择需要投放的券',
        })
        return
      }
      context.emit('selectCoupon', [currentRow.value])
      handleClose()
    }

    return {
      dialogVisible,
      title,
      Search,
      formRef,
      form,
      table,
      dictData,
      couponDataArr,
      couponDataSelectLoading,
      currentRow,
      selectMallRef,
      selectShopRef,
      couponTmpNoInputAssociation,
      couponNameInputAssociation,
      handleSearch,
      handleAdd,
      handleLookMall,
      handleLookShop,
      handleCurrentChange,
      handleOpen,
      handleClose,
      handleSubmit,
    }
  },
})
</script>
<style scoped lang="scss">
</style>
