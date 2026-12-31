<template>
  <el-form ref="eform" label-width="170px" size="large" :model="emform" :rules="rules">
    <el-form-item label="购买权益限制" prop="baseConfigInfoId">
      <el-button type="primary" size="mini" @click="addEHandle">配置权益</el-button><span class="mg-l-15" style="color: #444">可在团购详情中进行详细说明</span>
      <div style="color: #409eff; line-height: normal" v-if="isShowHasE">已配置权益，可点击按钮查看</div>
    </el-form-item>
    <el-form-item label="参与活动商品" prop="activityGoodsReq">
      <el-button type="primary" size="mini" @click="addPHandle" :disabled="isEdit">添加商品</el-button>
    </el-form-item>
    <el-form-item label="活动规则说明" prop="activityRuleDesc">
      <el-input
        v-model="emform.activityRuleDesc"
        clearable
        :rows="3"
        class="wd-400"
        type="textarea"
        :disabled="isEdit"
        placeholder="请输入活动规则说明"
        resize="none"
        maxlength="100"
      />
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
    <TuanDetail ref="rtuan" v-if="isShowPDialog" :selectedData="emform.activityGoodsReq" :activityRuleId="form.activityInfoReq.activityRuleId" :gLimitedRuleId="form.activityInfoReq.gLimitedRuleId" />
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowPDialog = false">取 消</el-button>
        <el-button type="primary" @click="selectConfirmHandle">确 定</el-button>
      </span>
    </template>
  </el-dialog>
  <!--车场-->
  <el-dialog v-model="isShowPayDialog" width="1000px">
    <template #title>
      <div style="height: 20px; font-size: 18px">
        <span class="mg-r-10" style="color: #303030; font-weight: bold">{{ dialogtitle.BusiTypeName }}</span
        ><span class="mg-r-10" style="color: #303030; font-weight: bold"> {{ dialogtitle.SceneName }}</span>
        <span v-if="dialogtitle.SceneName" style="color: #606266">{{ activityid }}</span>
      </div>
    </template>
    <iframe
      v-if="isShowPayDialog"
      :src="paysrc"
      ref="iframewindowPay"
      style="width: 100%; min-height: 500px; border: 0 none; overflow-y: scroll"
      @load="loadPayHandle"
    ></iframe>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowPayDialog = false">关闭</el-button>
        <el-button type="primary" @click="confirmPayHandle" :disabled="isConfirmDisabled" v-if="!isEdit">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, computed, inject, watch, toRefs } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'
import _ from 'lodash'
import { rightsInterestsGoodsSave, getGoodsList } from '@/api/market'
import { Status, StatusClass, ShelfStatus } from '@/utils/tuan'
import TuanDetail from './tuandetail.vue'

export default defineComponent({
  components: {
    TuanDetail,
  },
  props: {
    baseConfigInfoId: {
      type: String,
      default: '',
    },
    activityGoodsReq: {
      type: Array,
      default: () => [],
    },
    activityRuleDesc: {
      type: String,
      default: '',
    },
  },
  setup(props) {
    const router = useRouter()
    const store = useStore()
    const route = useRoute()
    const rform = inject('rform')
    const form: any = inject('form')

    let activityid = route.query.id || ''
    let edit = route.query.isedit || 2
    let isEdit: boolean = edit == 1 ? true : false
    let activityGoodsReqP: any = ref(props.activityGoodsReq)
    let baseConfigInfoIdP = ref(props.baseConfigInfoId)

    let activityRuleDesc = ref(props.activityRuleDesc)

    let emform: any = reactive({
      activityGoodsReq: [],
      baseConfigInfoId: '',
      activityRuleDesc: '',
    })

    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 20,
      pageData: [],
      listLoading: false,
    })

    //是否显示已配置权益文案
    let isShowHasE = ref(false)
    let isShowPDialog = ref(false)
    let isShowPayDialog = ref(false)
    let isConfirmDisabled = ref(false)
    let iframewindowPay = ref(null)
    let dialogtitle = reactive({ SceneName: '', BusiTypeName: '' })

    let paysrc = computed(
      () =>
        `${process.env.VUE_APP_PAY_IFRAMESRC}?mallID=${store.getters.mallId}&BusinessID=${activityid}&SceneID=${'1'}&BusiType=${'3'}&ID=${
          emform.baseConfigInfoId
        }&v=${Date.now()}`
    )
    let rtuan = ref(null)

    let rules = reactive({
      baseConfigInfoId: [{ required: true, message: '请配置购买权益限制', trigger: 'blur' }],
      activityGoodsReq: [
        { required: true, message: '请选择参与活动商品', trigger: 'blur' },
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
        },
      ],
      activityRuleDesc: [{ required: true, message: '请输入活动规则说明', trigger: 'blur' }],
    })

    let addPHandle = () => {
      isShowPDialog.value = true
    }

    //添加配置权益
    let addEHandle = () => {
      isShowPayDialog.value = true
    }

    //页面给优惠券核心配置弹框发信息
    let loadPayHandle = () => {
      let MallID = store.getters.mallId
      ;(iframewindowPay as any).value.contentWindow.postMessage(
        {
          type: 'mp-pagemessage',
          fromSource: { MallID },
        },
        '*'
      )
    }

    let getPayMessage = () => {
      window.addEventListener('message', (e) => {
        let { type, fromSource } = e.data
        if (type == 'mp-paymessage') {
          let { resResult, titledata } = fromSource || {}
          let d: any = resResult?.d || {}
          let eid: string = d?.ID

          if (eid) {
            emform.baseConfigInfoId = eid
            isShowHasE.value = true
          }

          if (titledata) {
            let { BusiTypeName, SceneName } = titledata
            dialogtitle.SceneName = SceneName
            dialogtitle.BusiTypeName = BusiTypeName
          }
        }
        if (type == 'mp-paypoststart') {
          isConfirmDisabled.value = true
        }
        if (type == 'mp-paypostend') {
          isConfirmDisabled.value = false
          isShowPayDialog.value = false
        }
      })
    }

    let confirmPayHandle = () => {
      ;(iframewindowPay as any).value.contentWindow.postMessage(
        {
          type: 'mp-wantmessage',
        },
        '*'
      )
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
      let { activityGoodsReq = [] } = emform
      let goodsidarr: any[] = activityGoodsReq && activityGoodsReq.length ? activityGoodsReq.map((item: any) => item.goodsId) : []
      let goodsiddeletearr: any[] =
        activityGoodsReq && activityGoodsReq.length
          ? activityGoodsReq.map((item: any) => {
              if (item.isDelete == 1) {
                return item.goodsId
              }
            })
          : []
      data.forEach((item) => {
        item.goodsId = item.ID
        delete item.ID
      })
      isShowPDialog.value = false
      let goods = data.filter((item) => !goodsidarr.includes(item.goodsId))
      let deletegoods = data.filter((item) => goodsiddeletearr.includes(item.goodsId))
      let deletegoodsids = deletegoods && deletegoods.length ? deletegoods.map((item: any) => item.goodsId) : []

      ;(table as any).pageData.push(...goods, ...deletegoods)
      ;(emform as any).activityGoodsReq.push(...goods)
      ;(emform as any).activityGoodsReq.forEach((item: any) => {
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
      _.remove(activityGoodsReq, function (item: any) {
        return !item.id && deletedata.includes(item.goodsId)
      })

      //标记删除之前已经存在的团购商品（存在id）
      activityGoodsReq.forEach((item: any) => {
        if (item.id && deletedata.includes(item.goodsId)) {
          item.isDelete = 1
        }
      })
    }

    //点击列表'删除'按钮
    let deleteHandle = (scope: any) => {
      let { $index } = scope
      let { goodsId } = scope.row
      let { activityGoodsReq } = emform
      let gindex = activityGoodsReq.findIndex((item: any) => item.goodsId == goodsId)
      let o: any = activityGoodsReq[gindex]
      let id = o.id

      if (id) {
        o.isDelete = 1
        ;(table.pageData[$index] as any).isDelete = 1
      } else {
        emform.value.activityGoodsReq.splice($index, 1)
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

          form.activityInfoReq.activityRuleDesc = emform.activityRuleDesc
          let { activitytime, ...f } = form
          let { activityRuleDesc, ...em } = emform

          let data = { ...(f as object), ...em }
          let res: any = await rightsInterestsGoodsSave(data)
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

      emform.activityGoodsReq = activityGoodsReqP.value || []
      emform.baseConfigInfoId = baseConfigInfoIdP.value
      emform.activityRuleDesc = activityRuleDesc.value

      let mallId = store.getters.mallId
      let tuanIdList = emform.activityGoodsReq.map((item: any) => item.goodsId)
      let result: any = await getGoodsList({ mallId, tuanIdList })

      if (baseConfigInfoIdP.value) {
        isShowHasE.value = true
      }

      if (result.m == 1 && result.d) {
        let resultdata = result?.d || []
        resultdata.forEach((item: any) => {
          item.goodsId = item.ID
          delete item.ID
        })
        table.pageData = resultdata
      }

      emform.activityGoodsReq.forEach((f: any) => {
        let o = table.pageData.find((item: any) => item.goodsId == f.goodsId)
        if(!o) {
          f.isDelete = 1
        }
      })
    }

    getActivityInfo()
    watch(props, (newval, oldval) => {
      activityGoodsReqP.value = props.activityGoodsReq
      baseConfigInfoIdP.value = props.baseConfigInfoId

      //getActivityInfo()
    })

    onMounted(() => {
      //getActivityInfo()
      getPayMessage()
    })

    return {
      isEdit,
      emform,
      form,
      table,
      rules,
      saveHandle,
      eform,
      paysrc,
      isShowPDialog,
      isShowPayDialog,
      isConfirmDisabled,
      iframewindowPay,
      isShowHasE,
      confirmPayHandle,
      loadPayHandle,
      addEHandle,
      addPHandle,
      selectConfirmHandle,
      Status,
      StatusClass,
      ShelfStatus,
      rtuan,
      deleteHandle,
      rowStyleHandle,
      activityid,
      dialogtitle,
    }
  },
})
</script>
<style lang="scss" scoped>
:deep(.isDelete-row) {
  display: none;
}
</style>
