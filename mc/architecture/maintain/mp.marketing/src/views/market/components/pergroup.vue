<template>
  <el-form ref="eform" label-width="170px" size="large" :model="perform" :rules="rules" :disabled="isEdit">
    <el-form-item label="开团周期配置" prop="cycleInfoDetailReq.cycleWeekTimeList" class="cycleconfig-item mg-b-15">
      <el-checkbox-group v-model="perform.cycleInfoDetailReq.cycleWeekTimeList">
        <el-checkbox :label="item.value" v-for="(item, index) in Weeks" :key="index">{{ item.label }}</el-checkbox>
      </el-checkbox-group>
    </el-form-item>
    <el-form-item label="" prop="cycleInfoDetailReq.cycleDayTimeStatus" class="mg-b-15">
      <el-checkbox
        v-model="perform.cycleInfoDetailReq.cycleDayTimeStatus"
        label="设置每日可用时段"
        :true-label="2"
        :false-label="1"
        @change="timeChangeHandle"
      ></el-checkbox>
      <el-button
        type="primary"
        size="mini"
        @click="addTimeHandle"
        class="mg-l-10"
        v-show="perform.cycleInfoDetailReq.cycleDayTimeStatus == mSysfunction.cycleTime"
        >新增</el-button
      >
      <p style="line-height: normal; color: #909294; width: 100%; margin: 0px" class="mg-b-10">若不填写适用时间，则默认可用时段为每日00：00-23：59</p>
      <div v-show="perform.cycleInfoDetailReq.cycleDayTimeStatus == mSysfunction.cycleTime">
        <p v-for="(item, index) in perform.cycleDayTimeReq" :key="index" class="mg-b-10" :class="item.isDelete == 1 ? 'isDelete-row' : ''">
          <el-time-picker
            is-range
            v-model="item.value"
            range-separator="至"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            placeholder="选择时间范围"
            format="HH:mm"
            @focus="focusHandle"
            value-format="HH:mm"
          >
          </el-time-picker>
          <el-button type="text" size="small" class="mg-l-10" @click="deleteTimeHandle(index)">删除</el-button>
        </p>
      </div>
    </el-form-item>
    <el-form-item label="周期开团库存限制" prop="cycleInfoDetailReq.stockLimit">
      <el-switch v-model="perform.cycleInfoDetailReq.stockLimit" :active-value="1" :inactive-value="0" />
    </el-form-item>
    <el-form-item label="活动规则说明" prop="cycleInfoDetailReq.activityRuleDesc">
      <el-input
        v-model="perform.cycleInfoDetailReq.activityRuleDesc"
        clearable
        :rows="3"
        class="wd-400"
        type="textarea"
        placeholder="请输入活动规则说明"
        resize="none"
        maxlength="100"
      />
    </el-form-item>
    <el-form-item label="参与活动商品" prop="cycleGoodReqs">
      <el-button type="primary" size="mini" @click="addPHandle" :disabled="isEdit">添加商品</el-button>
    </el-form-item>
    <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading" :row-class-name="rowStyleHandle">
      <el-table-column prop="goodsId" label="编号" width="120"></el-table-column>
      <el-table-column prop="Name" label="团购名称" min-width="250"></el-table-column>
      <el-table-column prop="CategoryName" label="团购分类" width="130"></el-table-column>
      <el-table-column prop="Type" label="团购类型" width="100"></el-table-column>
      <el-table-column prop="Price" label="团购价" width="130"></el-table-column>
      <el-table-column prop="Stock" label="当前库存" width="130"></el-table-column>
      <el-table-column prop="cycleStock" label="周期团购库存" width="200" v-if="perform.cycleInfoDetailReq.stockLimit == 1">
        <template v-slot="{ row, $index }">
          <el-input-number
            v-model.number="row.cycleStock"
            placeholder="请输入"
            :min="1"
            controls-position="right"
            class="wd-100"
            :precision="0"
            @change="stockChangeHandle(row, $index, $event)"
          />
        </template>
      </el-table-column>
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
      <el-table-column label="操作" width="100" fixed="right">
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
    <TuanDetail ref="rtuan" v-if="isShowPDialog" :selectedData="perform.cycleGoodReqs" :activityRuleId="form.activityInfoReq.activityRuleId" />
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowPDialog = false">取 消</el-button>
        <el-button type="primary" @click="selectConfirmHandle">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, watch, ref, inject } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'
import { Edit, Check, Close } from '@element-plus/icons'
import _ from 'lodash'
import { cycleInfoGoodsSave, getGoodsList } from '@/api/market'
import { Status, StatusClass, ShelfStatus, mSysfunction, Weeks, getHMS, validateArrTime } from '@/utils/tuan'
import TuanDetail from './tuandetail.vue'

export default defineComponent({
  components: {
    Edit,
    Check,
    Close,
    TuanDetail,
  },
  props: {
    cycleGoodReqs: {
      type: Array,
      default: () => [],
    },
    cycleInfoDetailReq: {
      type: Object,
      default: () => ({}),
    },
    cycleDayTimeReq: {
      type: Array,
      default: () => [],
    },
  },
  setup(props) {
    const router = useRouter()
    const store = useStore()
    const route = useRoute()
    const rform = inject('rform')
    const form = inject('form')
    let activityid = route.query.id || ''
    let edit = route.query.isedit || 2
    let isEdit: boolean = edit == 1 ? true : false

    let cycleGoodReqsP: any = reactive(props.cycleGoodReqs)
    let cycleInfoDetailReqP: any = reactive(props.cycleInfoDetailReq)
    let cycleDayTimeReqP: any = reactive(props.cycleDayTimeReq)

    let cycleDayTimeStatus = ref(cycleInfoDetailReqP.cycleDayTimeStatus)

    let perform = reactive({
      cycleGoodReqs: [],
      cycleInfoDetailReq: {
        activityRuleDesc: '',
        cycleDayTimeStatus: 1,
        cycleWeekTimeList: [1, 2, 4, 8, 16, 32, 64],
        stockLimit: 0,
      },
      cycleDayTimeReq: [{ value: ['00:00', '23:59'] }],
    })

    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 20,
      pageData: [],
      listLoading: false,
    })

    let isShowPDialog = ref(false)
    let isConfirmDisabled = ref(false)
    let rtuan = ref(null)

    let rules = reactive({
      'cycleInfoDetailReq.cycleWeekTimeList': [{ required: true, message: '请选择开发周期配置', trigger: 'change' }],
      'cycleInfoDetailReq.activityRuleDesc': [{ required: true, message: '请输入活动规则说明', trigger: 'blur' }],
      cycleGoodReqs: [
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
      let { cycleGoodReqs = [] } = perform
      cycleGoodReqs = cycleGoodReqs ? cycleGoodReqs : []
      let goodsidarr: any[] = cycleGoodReqs.map((item: any) => item.goodsId)
      let goodsiddeletearr: any[] = cycleGoodReqs.map((item: any) => {
        if (item.isDelete == 1) {
          return item.goodsId
        }
      })
      data.forEach((item) => {
        item.goodsId = item.ID
        item.cycleStock = item.Stock
        delete item.ID
      })
      isShowPDialog.value = false
      let goods = data.filter((item) => !goodsidarr.includes(item.goodsId))
      let deletegoods = data.filter((item) => goodsiddeletearr.includes(item.goodsId)) || []
      let deletegoodsids = deletegoods.map((item: any) => item.goodsId)

      ;(table as any).pageData.push(...goods, ...deletegoods)
      ;(perform as any).cycleGoodReqs.push(...goods)
      ;(perform as any).cycleGoodReqs.forEach((item: any) => {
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
      _.remove(cycleGoodReqs, function (item: any) {
        return !item.id && deletedata.includes(item.goodsId)
      })

      //标记删除之前已经存在的团购商品（存在id）
      cycleGoodReqs.forEach((item: any) => {
        if (item.id && deletedata.includes(item.goodsId)) {
          item.isDelete = 1
        }
      })
    }

    //点击列表'删除'按钮
    let deleteHandle = (scope: any) => {
      let { $index } = scope
      let { goodsId } = scope.row
      let { cycleGoodReqs } = perform
      let gindex = cycleGoodReqs.findIndex((item: any) => item.goodsId == goodsId)
      let o: any = cycleGoodReqs[gindex]
      let id = o.id

      if (id) {
        o.isDelete = 1
        ;(table.pageData[$index] as any).isDelete = 1
      } else {
        cycleGoodReqs.splice($index, 1)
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

          let { cycleDayTimeStatus } = perform.cycleInfoDetailReq
          let { cycleDayTimeReq } = perform

          //每日可用时段
          if (cycleDayTimeStatus == mSysfunction.cycleTime) {
            //不去比较删除的数据
            let timearr = perform.cycleDayTimeReq.filter((item: any) => item.isDelete !== 1)

            for (let i = 0; i < timearr.length; i++) {
              if (!timearr[i].value || !timearr[i].value.length) {
                ElMessage({
                  offset: 200,
                  duration: 2000,
                  message: `请填写每日可用时段`,
                  type: 'error',
                })
                return
              }

              if (timearr[i].value[0] == timearr[i].value[1]) {
                ElMessage({
                  offset: 200,
                  duration: 2000,
                  message: `每日可用时段开始时间和结束时间不能一样`,
                  type: 'error',
                })
                return
              }
            }

            let { start, end } = validateArrTime(timearr)
            let { cycleDayTimeReq } = perform
            let startarr: any[] = []
            let endarr: any[] = []
            let arr = []
            arr = cycleDayTimeReq.filter((item: any) => item.isDelete != 1)
            arr.forEach((item: any) => {
              let v1 = item.value[0]
              let v2 = item.value[1]
              startarr.push(v1)
              endarr.push(v2)
            })

            for (let j = 1; j < start.length; j++) {
              let startval = start[j]
              let endval = end[j - 1]
              if (startval <= endval) {
                let starthm = getHMS(startval).hm
                let endhm = getHMS(endval).hm
                let starthms = getHMS(startval).hms
                let endhms = getHMS(endval).hms
                let startindex = startarr.findIndex((item: any) => item == starthm || item == starthms)
                let endindex = endarr.findIndex((item: any) => item == endhm || item == endhms)

                let message =
                  startindex == endindex ? '每日可用时段存在重叠时段' : `每日可用时段第${startindex + 1}行输入错误，与第${endindex + 1}行时段存在重叠`

                ElMessage({
                  offset: 200,
                  duration: 2200,
                  message,
                  type: 'error',
                })
                return
              }
            }
          }

          //时段时间转换成接口需要的startTime,endTime
          cycleDayTimeReq.forEach((item: any) => {
            item.startTime = item.value[0]
            item.endTime = item.value[1]
          })

          let data = { ...(form as object), ...perform }


          let res: any = await cycleInfoGoodsSave(data)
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
      let mallId = store.getters.mallId

      //时段时间转换成组件需要的数据格式
      cycleDayTimeReqP.forEach((item: any) => {
        item.value = [item.startTime, item.endTime]
      })
      perform.cycleGoodReqs = cycleGoodReqsP ? _.cloneDeep(cycleGoodReqsP) : []
      perform.cycleDayTimeReq = cycleDayTimeReqP ? _.cloneDeep(cycleDayTimeReqP) : []
      perform.cycleInfoDetailReq = cycleInfoDetailReqP ? _.cloneDeep(cycleInfoDetailReqP) : []

      let tuanIdList = cycleGoodReqsP ? cycleGoodReqsP.map((item: any) => item.goodsId) : []
      let result: any = await getGoodsList({ mallId, tuanIdList })

      if (result.m == 1) {
        let resultdata = result?.d || []
        resultdata.forEach((item: any) => {
          item.goodsId = item.ID
          if (activityid) {
            let o = cycleGoodReqsP.find((e: any) => e.goodsId == item.ID)
            item.cycleStock = o.cycleStock
          } else {
            item.cycleStock = item.Stock
          }

          delete item.ID
        })
        table.pageData = resultdata
      }

      perform.cycleGoodReqs.forEach((f: any) => {
        let o = table.pageData.find((item: any) => item.goodsId == f.goodsId)
        if(!o) {
          f.isDelete = 1
        }
      })
    }

    let editStockHandle = (row: any, index: number) => {
      let o: any = table.pageData[index]
      let stock = o.cycleStock || o.Stock
      o.cycleStock = stock
      o.isShowEdit = true
    }

    let cancelStockHandle = (row: any, index: number) => {
      let o: any = table.pageData[index]
      let stock = o.cycleStock || o.Stock
      o.cycleStock = stock
      o.isShowEdit = false
    }

    let confirmStockHandle = (row: any, index: number) => {
      let { goodsId } = row
      let { cycleGoodReqs } = perform
      let gindex = cycleGoodReqs.findIndex((item: any) => item.goodsId == goodsId)
      let ao: any = cycleGoodReqs[gindex]

      let o: any = table.pageData[index]
      let cyclestock = o.cycleStock
      let stock = o.Stock
      if (cyclestock > stock) {
        ElMessage({
          offset: 200,
          duration: 2000,
          message: '填写的团购库存超出当前库存',
          type: 'error',
        })
        return
      }
      ao.cycleStock = cyclestock
      //o.cycleStock = cyclestock
      // o.Stock = cyclestock
      o.isShowEdit = false
    }

    //新增可用时段
    let addTimeHandle = () => {
      let { cycleDayTimeReq } = perform
      let arr = cycleDayTimeReq.filter((item: any) => item.isDelete !== 1)
      if (arr.length == 5) {
        ElMessage({
          offset: 200,
          duration: 2000,
          message: '最多只能配置5个时段',
          type: 'warning',
        })
        return
      }
      ;(cycleDayTimeReq as any).push({ value: [], startTime: '', endTime: '' })
    }

    //删除可用时段(修改全天的时候删除现在有问题)
    let deleteTimeHandle = (index: number) => {
      let { cycleDayTimeReq } = perform

      let o: any = cycleDayTimeReq[index]
      let id = o.id
      if (id) {
        o.isDelete = 1
      } else {
        cycleDayTimeReq.splice(index, 1)
      }

      let arr = cycleDayTimeReq.filter((item: any) => item.isDelete !== 1)

      //删除处于编辑全天
      if (cycleDayTimeStatus.value == mSysfunction.cycleDay) {
        if (arr.length == 0) {
          cycleDayTimeReq.forEach((item: any) => {
            if (item.id) {
              item.isDelete = 0
            }
          })
        }
      } else if (cycleDayTimeStatus.value == mSysfunction.cycleTime) {
        //删除处于编辑每日可用时段
        if (arr.length == 0) {
          ;(cycleDayTimeReq as any).push({ value: ['00:00', '23:59'] })
        }
      } else {
        //删除处于新增
        if (arr.length == 0) {
          ;(cycleDayTimeReq as any).push({ value: ['00:00', '23:59'] })
        }
      }

      if (arr.length == 0) {
        perform.cycleInfoDetailReq.cycleDayTimeStatus = mSysfunction.cycleDay
      }
    }

    //如果修改的是每日可用时段
    let cycleTimeHandle = (val: number) => {
      let { cycleDayTimeReq } = perform
      let arr: any[] = []

      //选中使用每日可用时段，值是2
      if (val == mSysfunction.cycleTime) {
        arr = cycleDayTimeReq.filter((item: any) => item.id)
        cycleDayTimeReq.forEach((item: any) => {
          if (item.id) {
            item.isDelete = 0
          }
        })
        ;(perform.cycleDayTimeReq as any) = arr
      } else {
        arr = cycleDayTimeReq.filter((item: any) => item.id)
        arr.forEach((item: any) => {
          if (item.id) {
            item.isDelete = 1
          }
        })
        ;(perform.cycleDayTimeReq as any) = arr
        ;(perform.cycleDayTimeReq as any).push({ value: ['00:00', '23:59'] })
      }
    }

    //如果修改的是全日的
    let cycleDayHandle = (val: number) => {
      let { cycleDayTimeReq } = perform
      let arr: any[] = []

      //选中使用每日可用时段，值是2
      if (val == mSysfunction.cycleTime) {
        cycleDayTimeReq.forEach((item: any) => {
          if (item.id) {
            item.isDelete = 1
          }
        })
        ;(cycleDayTimeReq as any).push({ value: [] })
      } else {
        arr = cycleDayTimeReq.filter((item: any) => item.id)
        arr.forEach((item: any) => {
          if (item.id) {
            item.isDelete = 0
          }
        })
        ;(perform.cycleDayTimeReq as any) = arr
      }
    }

    let cycleAddHandle = (val: number) => {
      if (val == mSysfunction.cycleDay) {
        perform.cycleDayTimeReq = [{ value: ['00:00', '23:59'] }]
      } else {
        perform.cycleDayTimeReq = [{ value: [] }]
      }
    }

    let timeChangeHandle = (val: number) => {
      //修改每日可用时段
      if (cycleDayTimeStatus.value == mSysfunction.cycleTime) {
        cycleTimeHandle(val)
      }
      //修改全天段的
      else if (cycleDayTimeStatus.value == mSysfunction.cycleDay) {
        cycleDayHandle(val)
      } else {
        cycleAddHandle(val)
      }
    }

    //修改周期性库存
    let stockChangeHandle = (row: any, index: number, val: number) => {
      let { goodsId } = row
      let { cycleGoodReqs } = perform
      let gindex = cycleGoodReqs.findIndex((item: any) => item.goodsId == goodsId)
      let ao: any = cycleGoodReqs[gindex]
      let o: any = table.pageData[index]

      ao.cycleStock = o.cycleStock
    }

    getActivityInfo()

    watch(
      () => props,
      (newval, oldval) => {}
    )

    onMounted(async () => {})
    return {
      isEdit,
      eform,
      form,
      table,
      rules,
      saveHandle,
      perform,
      isShowPDialog,
      isConfirmDisabled,
      addPHandle,
      selectConfirmHandle,
      Status,
      StatusClass,
      ShelfStatus,
      rtuan,
      deleteHandle,
      rowStyleHandle,
      mSysfunction,
      editStockHandle,
      cancelStockHandle,
      confirmStockHandle,
      Weeks,
      addTimeHandle,
      deleteTimeHandle,
      timeChangeHandle,
      stockChangeHandle,
    }
  },
})
</script>
<style lang="scss" scoped>
:deep(.isDelete-row) {
  display: none;
}
.cycleconfig-item {
  height: 25px;
  :deep(.el-form-item__label) {
    line-height: 25px;
  }
  :deep(.el-form-item__content) {
    line-height: 25px;
  }
  .el-checkbox {
    height: 25px;
  }
}
.tip-text {
  color: #606266;
}
.stock-number {
  color: #409eff;
}
.stock-icon {
  vertical-align: middle;
  cursor: pointer;
}
.market-title {
  padding: 20px;
  font-size: 16px;
  color: #303133;
  line-height: 18px;
}

:deep(.activity-uploader) {
  line-height: normal;
  .el-upload {
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    &:hover {
      border-color: #409eff;
    }
    .activity-uploader-icon {
      font-size: 28px;
      color: #8c939d;
      width: 282px;
      height: 120px;
      line-height: 120px;
      text-align: center;
    }
  }
  .avatar {
    width: 282px;
    height: 120px;
    display: block;
  }
}
</style>
