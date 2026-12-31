<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getStackingCouponConfigList">
        <template #SearchContent>
          <el-form ref="form" label-width="110px" size="large">
            <el-row>
              <el-col :span="6">
                <el-form-item label="券名称" prop="couponName">
                  <el-input v-model="searchData.couponName" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="6">
                <el-form-item label="券规则ID" prop="ruleID">
                  <el-input v-model="searchData.ruleID" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col> -->
              <el-col :span="6">
                <el-form-item label="券规则编号" prop="ruleNo">
                  <el-input v-model="searchData.ruleNo" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="6">
                <el-form-item label="叠加状态" prop="status">
                  <el-select v-model="searchData.status" filterable clearable placeholder="请选择">
                    <el-option label="可叠加" :value="1"> </el-option>
                    <el-option label="不可叠加" :value="0"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
          <el-button type="primary" @click="addStackingConfig(0)"><i class="el-icon-plus"></i>新增</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="couponName" label="券名称"></el-table-column>
          <el-table-column prop="ruleNo" label="券编号"></el-table-column>
          <el-table-column prop="typeName" label="券类型"></el-table-column>
          <el-table-column prop="execStatus" label="叠加状态">
            <template slot-scope="scope1">
              <span :class="`status${scope1.row.canStack ? 1 : 0}`">
                {{ ExecStatus[scope1.row.canStack] }}</span>
            </template>
          </el-table-column>
          <el-table-column label="有效期">
            <template slot-scope="scope1">
              <span v-if="scope1.row.periodType">
                永久有效</span>
              <span v-else>
                {{ $moment(scope1.row.startTime).format("YYYY-MM-DD HH:mm:ss") }}<br>{{
          $moment(scope1.row.endTime).format("YYYY-MM-DD HH:mm:ss") }}
              </span>
            </template>
          </el-table-column>
          <el-table-column label="状态">
            <template slot-scope="scope1">
              <span :class="`status${scope1.row.bizStatus}`">
                {{ DataStatus[scope1.row.bizStatus] }}</span>
            </template>
          </el-table-column>
          <el-table-column label="创建人">
            <template slot-scope="scope1">
              {{ scope1.row.creator }}<br>
              {{ $moment(scope1.row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
            </template>
          </el-table-column>
          <el-table-column label="更新人">
            <template slot-scope="scope1">
              {{ scope1.row.updator }}<br>
              {{ $moment(scope1.row.updateTime).format("YYYY-MM-DD HH:mm:ss") }}
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="addStackingConfig(row.id)">编辑</el-button>
              <el-button type="text" v-if="row.bizStatus==0" size="small" @click="changeStatus(row.id,1)">启用</el-button>
              <el-button type="text"  v-if="row.bizStatus==1" size="small" @click="changeStatus(row.id,0)">冻结</el-button>
              <el-button type="text" v-if="row.bizStatus==0" size="small" @click="changeStatus(row.id,-1)">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog width="40%" title="叠加券配置" :visible.sync="StackingCouponCnfDialogVisible" append-to-body>
      <el-form ref="stackingCouponCnfModel" :model="stackingCouponCnfModel" label-width="220px" size="large">
        <el-form-item label="券模板" prop="ruleNo" :rules="{ required: true, message: '请选择券模板', trigger: 'blur' }">
          <el-link type="primary" @click="selectCoupon">
            {{
          stackingCouponCnfModel.ruleID ? ("[" + stackingCouponCnfModel.ruleNo + "]" +
            stackingCouponCnfModel.couponName)
            : "请选择"
        }}
          </el-link>
        </el-form-item>

        <el-form-item label="是否可叠加" prop="canStack">
          <el-switch v-model="stackingCouponCnfModel.canStack"></el-switch>
        </el-form-item>

        <el-form-item label="使用数量上限/订单" v-if="stackingCouponCnfModel.canStack"
          :rules="{ required: true, message: '请输入上限数量', trigger: 'blur' }" prop="stackableNum">
          <el-input-number v-model="stackingCouponCnfModel.stackableNum" :min="1" :step="1" :precision="0"
            label="描述文字"></el-input-number>
        </el-form-item>

        <el-form-item label="是否永久有效" prop="periodType">
          <el-switch v-model="stackingCouponCnfModel.periodType"></el-switch>
        </el-form-item>

        <el-form-item label="有效期" v-if="!stackingCouponCnfModel.periodType"
          :rules="{ required: true, message: '请选择有效期', trigger: 'blur' }" prop="periodTime">
          <el-date-picker v-model="stackingCouponCnfModel.periodTime" type="datetimerange" range-separator="至"
            start-placeholder="开始日期" end-placeholder="结束日期">
          </el-date-picker>
        </el-form-item>
      </el-form>

      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="
          StackingCouponCnfDialogVisible = false;
        ">取 消</el-button>
        <el-button size="small" type="primary" @click="saveStackingConfig">确 定</el-button>
      </span>
    </el-dialog>

    <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectCouponVisible" append-to-body>
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="doSelectCoupon"> </coupon>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import { getStackingCouponConfigList, saveStackingCouponConfig, getStackingCouponConfig,changeStackingCouponConfigStatus } from "@/api/suning";
import coupon from "@/components/Coupon";
import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    coupon
  },
  data() {
    return {
      searchData: {
        couponName: '',
        ruleNo: null,
        status: null
      },
      ExecStatus: {
        true: "可叠加",
        false: "不可叠加"
      },
      DataStatus:{
        0: "已冻结",
        1: "启用"
      },
      StackingCouponCnfDialogVisible: false,
      stackingCouponCnfModel: {id:0, ruleNo: null,periodTime:null, stackableNum: 1, periodType: true, canStack: true },
      showSelectCouponVisible: false,
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&type=1&ruleType=1&blevelType=2&orgurl='
      },
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getStackingCouponConfigList: getStackingCouponConfigList,
    addStackingConfig: function (id) {
      this.stackingCouponCnfModel = {id:id,periodTime:null, ruleNo: null, stackableNum: 1, periodType: true, canStack: true }
      if (id&&id>0) {
        // 查详情
        getStackingCouponConfig({ id: id }).then(response => {
          if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
            if(!response.d.data.periodType){
              response.d.data.periodTime = [response.d.data.startTime,response.d.data.endTime]
            }
            this.stackingCouponCnfModel = response.d.data
            this.StackingCouponCnfDialogVisible = true
          }
        })
      }
      else{
        this.StackingCouponCnfDialogVisible = true
      }
    },
    selectCoupon: function () {
      this.showSelectCouponVisible = true
    },
    doSelectCoupon: function (data) {
      console.log(data)
      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      this.stackingCouponCnfModel.ruleID = data.returnItem.ID
      this.stackingCouponCnfModel.ruleNo = data.returnItem.RuleNo
      this.stackingCouponCnfModel.type = data.returnItem.Type
      this.stackingCouponCnfModel.typeName = data.returnItem.TypeName
      this.stackingCouponCnfModel.couponName = data.returnItem.Name
      this.stackingCouponCnfModel.subName = data.returnItem.Subtitle
      this.stackingCouponCnfModel.mallOrShopName = data.returnItem.MallOrShopName
      this.showSelectCouponVisible = false
    },
    saveStackingConfig: function () {
      // 校验必填项
      this.$refs["stackingCouponCnfModel"].validate(valid => {
        if (valid) {
          console.log(this.stackingCouponCnfModel)
          if (!this.stackingCouponCnfModel.periodType) {
            this.stackingCouponCnfModel.periodType = false;
            // 日期拆分
            var periodTimes = this.stackingCouponCnfModel.periodTime
            this.stackingCouponCnfModel.startTime = this.$moment(periodTimes[0]).format("YYYY-MM-DDTHH:mm:ss")
            this.stackingCouponCnfModel.endTime = this.$moment(periodTimes[1]).format("YYYY-MM-DDTHH:mm:ss")
          }
          // 保存
          console.log(this.stackingCouponCnfModel)
          saveStackingCouponConfig(this.stackingCouponCnfModel).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.$refs.customTab.getList()
                this.StackingCouponCnfDialogVisible = false
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e);
            }

          })

        }
      })

    },
    changeStatus:function(id,status)
    {
      var opTips = status==1?'启用':(status==-1?'删除':'冻结')
      this.$confirm("此操作将会"+opTips+"该配置吗, 请确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          changeStackingCouponConfigStatus({ id: id,status:status }).then(response => {
            if (response.m == 1 && response.d.bizCode==1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.$refs.customTab.getList()
            } else {
              this.$message.error(response.d.msg);
            }
          });
        })
        .catch(() => {});
    }
  },
  mounted() {
    this.searchData.batchNo = this.$route.query.batchNo || "";
  }
};
</script>
<style scoped>
.status-1 {
  color: #ffb848;
}

.status1 {
  color: green;
}

.status0 {
  color: #f2a0c3;
}
</style>
