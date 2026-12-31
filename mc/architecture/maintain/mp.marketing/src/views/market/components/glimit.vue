<template>
  <el-form ref="eform" label-width="170px" size="large" :model="emform" :rules="rules">
    <el-form-item label="活动商品限购" prop="quotaInfoDetailReq.quotaLimitType">
      <el-radio-group v-model="emform.quotaInfoDetailReq.quotaLimitType" @change="typeChangeHandle" :disabled="isEdit || pageTitle == '编辑活动'">
        <el-radio :label="1">按商品种类</el-radio>
        <el-radio :label="2">按购买机会</el-radio>
      </el-radio-group>
    </el-form-item>
    <template v-if="emform.quotaInfoDetailReq.quotaLimitType == 1">
      <el-form-item label="" prop="quotaInfoDetailReq.quotaNum" key="quotaLimitType1">
        <el-input
          v-model="emform.quotaInfoDetailReq.quotaNum"
          placeholder="请输入购买上限"
          :disabled="isEdit || pageTitle == '编辑活动'"
          clearable
          class="wd-400"
          maxlength="20"
        ></el-input>
        <span class="mg-l-15 tip-text">种</span>
        <p style="line-height: normal; color: #909294; width: 100%; margin: 5px 0px">仅支持配置不同团购商品的购买上限，单个团购的限购可在新增团购时配置</p>
      </el-form-item>
    </template>
    <template v-if="emform.quotaInfoDetailReq.quotaLimitType == 2">
      <el-form-item label="" prop="quotaInfoDetailReq.quotaNum" key="quotaLimitType2">
        <el-input
          v-model="emform.quotaInfoDetailReq.quotaNum"
          placeholder="请输入购买上限"
          :disabled="isEdit || pageTitle == '编辑活动'"
          clearable
          class="wd-400"
          maxlength="20"
        ></el-input>
        <span class="mg-l-15 tip-text">件</span>
        <p style="line-height: normal; color: #909294; width: 100%; margin: 5px 0px">配置团购额外购买机会上限，0代表无初始购买机会，1次机会只能买1件商品（注意：团购本身的限购会与购买机会双重判断）</p>
      </el-form-item>
      <el-form-item label="额外参与机会说明" prop="quotaInfoDetailReq.extChanceDesc">
        <el-input
          v-model="emform.quotaInfoDetailReq.extChanceDesc"
          clearable
          :rows="3"
          class="wd-400"
          type="textarea"
          :disabled="isEdit"
          placeholder="请输入额外参与机会获得的方式，该文案会在用户端显示"
          resize="none"
          maxlength="100"
        />
        <p style="line-height: normal; color: #909294; width: 100%; margin: 5px 0px">目前额外参与机会支持智能营销（IMS）和邀请有礼等方式发放</p>
      </el-form-item>
    </template>
    <el-form-item label="参与活动商品" prop="quotaGoodReqs">
      <el-button type="primary" size="mini" @click="addPHandle" :disabled="isEdit">添加商品</el-button>
    </el-form-item>

    <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading" :row-class-name="rowStyleHandle">
      <el-table-column prop="goodsId" label="编号" width="120"></el-table-column>
      <el-table-column prop="Name" label="团购名称" min-width="250"></el-table-column>
      <el-table-column prop="CategoryName" label="团购分类" width="130"></el-table-column>
      <el-table-column prop="Type" label="团购类型" width="100"></el-table-column>
      <el-table-column prop="Price" label="团购价" width="130"></el-table-column>
      <el-table-column prop="Stock" label="当前库存" width="130"></el-table-column>
      <el-table-column prop="StartTime" label="团购生效时间" min-width="200"></el-table-column>
      <el-table-column prop="EndTime" label="团购失效时间" min-width="200"></el-table-column>
      <el-table-column label="状态" width="100">
        <template v-slot="{ row }">
          <span :class="StatusClass[row.Status]">{{ Status[row.Status] }}</span>
        </template></el-table-column
      >
      <el-table-column label="上下架" width="100">
        <template v-slot="{ row }">
          {{ ShelfStatus[row.ShelfStatus] }}
        </template>
      </el-table-column>
      <el-table-column label="操作" width="100">
        <template v-slot="scope">
          <el-button type="text" size="small" @click="deleteHandle(scope)" :disabled="isEdit">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-form-item class="mg-t-30">
      <el-button type="primary" @click="saveHandle" :disabled="isEdit">保存</el-button>
    </el-form-item>
  </el-form>

  <el-dialog title="选择商品列表" v-model="isShowPDialog" width="70%" :before-close="closeHandle">
    <TuanDetail ref="rtuan" v-if="isShowPDialog" :selectedData="emform.quotaGoodReqs" :activityRuleId="form.activityInfoReq.activityRuleId" />
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowPDialog = false">取 消</el-button>
        <el-button type="primary" @click="selectConfirmHandle">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, computed, inject, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'
import _ from 'lodash'
import { quotaInfoGoodsSave, getGoodsList } from '@/api/market'
import { Status, StatusClass, ShelfStatus } from '@/utils/tuan'
import TuanDetail from './tuandetail.vue'

export default defineComponent({
  components: {
    TuanDetail,
  },
  props: {
    quotaGoodReqs: {
      type: Array,
      default: () => [],
    },
    quotaInfoDetailReq: {
      type: Object,
      default: () => ({}),
    },
  },
  setup(props) {
    const router = useRouter()
    const store = useStore()
    const route = useRoute()
    const rform = inject('rform')
    const form: any = inject('form')

    let activityid = route.query.id || ''
    let pageTitle = activityid ? '编辑活动' : '新增活动'
    let edit = route.query.isedit || 2
    let isEdit: boolean = edit == 1 ? true : false
    let quotaGoodReqP: any = reactive(props.quotaGoodReqs)
    let quotaInfoDetailReqP: any = reactive(props.quotaInfoDetailReq)

    let emform = reactive({
      quotaGoodReqs: [],
      quotaInfoDetailReq: { extChanceDesc: '', quotaLimitType: 1, quotaNum: 0 },
    })

    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 20,
      pageData: [],
      listLoading: false,
    })

    let isShowPDialog = ref(false)

    let rtuan = ref(null)

    let rules = reactive({
      'quotaInfoDetailReq.quotaLimitType': [{ required: true, message: '请选择活动商品限购', trigger: 'change' }],
      'quotaInfoDetailReq.quotaNum': [{ required: true, message: '请输入限购数量', trigger: 'blur' }],
      quotaGoodReqs: [{ required: true, message: '请选择参与活动商品', trigger: 'blur' },
        {
          validator: (rule: any, value: any, callback: any) => {
            if (!value || !value.length) {
              callback(new Error('请选择参与活动商品'))
            } else {
              const i = value.findIndex((f: any) => f.isDelete === 0)
              const item = value.find((f: any) => f.isDelete === undefined)
              if (i === -1 && !item) {
                callback(new Error('请选择参与活动商品'))
              }
              callback()
            }
            callback()
          },
        },],
    })

    let addPHandle = () => {
      isShowPDialog.value = true
    }

    let rowStyleHandle = (scope: any) => {
      let { isDelete } = scope.row
      if (isDelete == 1) {
        return 'isDelete-row'
      }
      return ''
    }

    let selectConfirmHandle = () => {
      let data: any[] = [...(rtuan as any).value.selectedValue]
      let deletedata: any[] = [...(rtuan as any).value.deleteData]
      let { quotaGoodReqs = [] } = emform
      let goodsidarr: any[] = quotaGoodReqs.map((item: any) => item.goodsId)
      let goodsiddeletearr: any[] = quotaGoodReqs.map((item: any) => {
        if (item.isDelete == 1) {
          return item.goodsId
        }
      })
      data.forEach((item) => {
        item.goodsId = item.ID
        delete item.ID
      })
      isShowPDialog.value = false
      let goods = data.filter((item) => !goodsidarr.includes(item.goodsId))
      let deletegoods = data.filter((item) => goodsiddeletearr.includes(item.goodsId)) || []
      let deletegoodsids = deletegoods.map((item: any) => item.goodsId)

      ;(table as any).pageData.push(...goods, ...deletegoods)
      ;(emform as any).quotaGoodReqs.push(...goods)
      ;(emform as any).quotaGoodReqs.forEach((item: any) => {
        if (item.id && deletegoodsids.includes(item.goodsId)) {
          item.isDelete = 0
        }
      })

      //以下是弹框里复选框操作取消的删除
      //删除表格数据让其不显示
      _.remove(table.pageData, function (item: any) {
        return deletedata.includes(item.goodsId)
      })

      //直接删除不存在id的数据
      _.remove(quotaGoodReqs, function (item: any) {
        return !item.id && deletedata.includes(item.goodsId)
      })

      //标记删除之前已经存在的团购商品（存在id）
      quotaGoodReqs.forEach((item: any) => {
        if (item.id && deletedata.includes(item.goodsId)) {
          item.isDelete = 1
        }
      })
    }

    //点击列表'删除'按钮
    let deleteHandle = (scope: any) => {
      let { $index } = scope
      let { goodsId } = scope.row
      let { quotaGoodReqs } = emform
      let gindex = quotaGoodReqs.findIndex((item: any) => item.goodsId == goodsId)
      let o: any = quotaGoodReqs[gindex]
      let id = o.id

      if (id) {
        o.isDelete = 1
        ;(table.pageData[$index] as any).isDelete = 1
      } else {
        quotaGoodReqs.splice($index, 1)
        table.pageData.splice($index, 1)
      }
    }

    let eform = ref(null)
    let saveHandle = () => {
      ;(rform as any).value.validate((rvalid: boolean) => {
        ;(eform as any).value.validate(async (evalid: boolean) => {
          if (!rvalid || !evalid) {
            return
          }

          let { activitytime, ...f } = form

          let data = { ...(f as object), ...emform }
          let res: any = await quotaInfoGoodsSave(data)
          if (res.m == 1) {
            ElMessage.success({
              message: '保存成功',
              type: 'success',
              duration: 1500,
              onClose: () => {
                router.push({
                  name: 'MarketIndex',
                  query: { mallID: store.getters.mallId },
                })
              },
            })
          }
        })
      })
    }

    let getActivityInfo = async () => {
      if (!activityid) {
        return
      }

      emform.quotaGoodReqs = quotaGoodReqP ? _.cloneDeep(quotaGoodReqP) : []
      emform.quotaInfoDetailReq = _.cloneDeep(quotaInfoDetailReqP)

      let mallId = store.getters.mallId

      let tuanIdList = emform.quotaGoodReqs.map((item: any) => item.goodsId)
      let result: any = await getGoodsList({ mallId, tuanIdList })

      if (result.m == 1 && result.d) {
        let resultdata = result?.d || []
        resultdata.forEach((item: any) => {
          item.goodsId = item.ID
          delete item.ID
        })
        table.pageData = resultdata
      }

      emform.quotaGoodReqs.forEach((f: any) => {
        let o = table.pageData.find((item: any) => item.goodsId == f.goodsId)
        if(!o) {
          f.isDelete = 1
        }
      })
    }

    let typeChangeHandle = (val: any) => {
      emform.quotaInfoDetailReq.quotaNum = 0
    }

    getActivityInfo()
    watch(props, (newval, oldval) => {
      //getActivityInfo()
    })

    onMounted(() => {
      //getActivityInfo()
    })

    return {
      isEdit,
      pageTitle,
      emform,
      form,
      table,
      rules,
      saveHandle,
      eform,
      isShowPDialog,
      addPHandle,
      selectConfirmHandle,
      Status,
      StatusClass,
      ShelfStatus,
      rtuan,
      deleteHandle,
      rowStyleHandle,
      typeChangeHandle,
    }
  },
})
</script>
<style lang="scss" scoped>
:deep(.isDelete-row) {
  display: none;
}
.tip-text {
  color: #606266;
}
</style>
