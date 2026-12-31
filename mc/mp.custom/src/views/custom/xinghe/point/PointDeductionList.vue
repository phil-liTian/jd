<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getIntegralDeductionRecordList"
        :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="抵现时间：">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="startTime"
                    endKey="endTime"></custom-date-time>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="8">
                <el-form-item label="用户手机号：">
                  <el-input placeholder="用户手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="抵扣状态">
                  <el-select v-model="searchData.status" clearable placeholder="抵扣状态" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号：">
                  <el-input placeholder="会员卡号" v-model="searchData.cardNo" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="会员卡级：" prop="mallCardTypeID" v-if="!isGroup">
                  <el-select v-model="searchData.mallCardTypeID" clearable placeholder="请选择会员卡级" style="width: 100%">
                    <el-option v-for="item in memberCardList" :key="item.id" :label="item.title" :value="item.id">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>


            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
          <el-button plain size="small" @click="gotoMonth()" type="primary">月度报表</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="mallName" width="160" label="项目名称" v-if="isGroup"></el-table-column>
          <el-table-column prop="orderNo" width="160" label="抵扣编号"></el-table-column>
          <el-table-column prop="ruleName" width="120" label="规则名称"></el-table-column>
          <el-table-column prop="ruleID" width="80" label="规则ID"></el-table-column>
          <el-table-column prop="shopName" width="150" label="商户名称"></el-table-column>
          <el-table-column prop="cardNo" width="170" label="会员卡号"></el-table-column>
          <!-- <el-table-column prop="nickName" width="120" label="昵称"></el-table-column> -->
          <!-- <el-table-column prop="mobile" width="120" label="手机号"></el-table-column> -->
          <el-table-column prop="mallCardTitle" width="150" label="卡级"></el-table-column>
          <el-table-column prop="tradeSerialNo" width="160" label="订单编号"></el-table-column>
          <el-table-column prop="createTimeStr" width="150" label="交易时间"></el-table-column>
          <el-table-column prop="amount" width="90" label="交易金额"></el-table-column>
          <el-table-column prop="payTypeStr" width="90" label="支付方式"></el-table-column>
          <el-table-column prop="payAmount" width="90" label="支付金额"></el-table-column>
          <el-table-column prop="useBonus" width="90" label="积分抵扣值"></el-table-column>
          <el-table-column prop="deductionAmount" width="110" label="积分抵扣金额"></el-table-column>
          <el-table-column prop="cashInRatio" width="110" label="积分抵扣比例"></el-table-column>

          <el-table-column prop="status" width="100" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.status)">{{ orderStatusInit(row.status) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="160" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志 </el-button>
              <el-button type="text" size="small" v-if="(row.status == 1 || row.status == 3) && !isGroup"
                @click="submitForm(row.id, row.deductionAmount, row.cashInRatio)">撤销
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog title="日志记录" :visible.sync="dialogLogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>

  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import moment from "moment";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";

import {
  GetIntegralDeductionRecordList,
GetIntegralDeductionRecordLogs,
  RollbackIntegralByAdmin,
  GetMemberCardConfig
} from "@/api/xinghePoint-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    const validatorNumber = (rule, value, callback) => {
      // 包含小数的数字
      let reg = /^[+-]?(0|([1-9]\d*))(\.\d+)?$/g;

      if (value === "") {
        callback(new Error());
      } else if (!reg.test(value)) {
        callback(new Error());
      } else {
        callback();
      }
    };
    return {
      statusTypes: [
        {
          value: 0,
          label: "抵扣失败"
        },
        {
          value: 1,
          label: "抵扣成功"
        },
        {
          value: 2,
          label: "已撤销"
        },
        {
          value: 3,
          label: "部分撤销"
        }
      ],
      rules: {
        refundAmount: [
          {
            required: true,
            validator: validatorNumber,
            message: "请填写撤销金额",
            trigger: "blur"
          }
        ],
      },
      memberCardList: [],
      formData: {},
      dialogLogVisible: false,
      logsData: [],
      isShowEditDialog: false,
      dialogFormData: {},
      searchData: {
        groupID: null,
        ruleID: null,
        mallCardTypeID: null,
        status: null,
        cardNo: "",
        mobile: "",
        startTime: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        endTime: moment(new Date()).format('YYYY-MM-DD 23:59:59'),
      },
      isGroup: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    if (this.$route.path.includes("Group")) {
      // this.searchData.groupID = this.$route.query.mgroupID;
      this.searchData.groupID = this.$route.query.mgroupID ? this.$route.query.mgroupID : this.$route.query.mgroupid;
      this.isGroup = true;
    }
    if(!this.isGroup){
      this.getMemberCardConfig()
    }
    this.searchData.ruleID = this.$route.query.id || null;
  },
  methods: {
    formatImgUrl,
    getIntegralDeductionRecordList: GetIntegralDeductionRecordList,
    Export() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/xinghe/point/downloadOffRecord?${parm}`;
    },
    orderStatusInit(status) {
      if (status == 0) return "抵扣失败";
      else if (status == 1) return "抵扣成功";
      else if (status == 2) return "已撤销";
      else if (status == 3) return "部分撤销";
      return "";
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else if (status == 0) return "info";
      else if (status == 2) return "danger";
      else if (status == 3) return "warning";
      else return "info";
    },
    getMemberCardConfig() {
      GetMemberCardConfig({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
            this.memberCardList = response.d.data;
          }
        })
        .catch(() => { });
    },
    showLogs(oid) {
      GetIntegralDeductionRecordLogs({ id: oid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialogLogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },

    submitForm(oid, amount, ratio) {
      var self = this;
      self.dialogFormData = _.cloneDeep({
        id: oid,
        status: 2,
        refundAmount: amount,
        cashInRatio: ratio
      });

      self
        .$confirm("此操作将会对该订单进行撤销, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          this.dialogFormData.MallID = this.mallId;
          this.isShowEditDialog = false;

          RollbackIntegralByAdmin(self.dialogFormData).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "抵扣撤销成功",
                  type: "success",
                  onClose: () => {
                    window.location.reload();
                  }
                });
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => { });


    },
    gotoMonth(){
      if (this.isGroup) {
        this.$router.push(`GroupMonthPointDeductionList?mgroupID=${this.searchData.groupID}`);
      } else {
        this.$router.push(`MonthPointDeductionList?mallid=${this.mallId}`);
      }
    },
    resetFun() {
      this.searchData = {
        mallCardTypeID: null,
        status: null,
        cardNo: "",
        mobile: "",
        startTime: "",
        endTime: ""
      };
      this.searchData.ruleID = this.$route.query.id || null;
    },
    formatImgUrlList(list) {
      let temp = []
      for (let item of list) {
        temp.push(formatImgUrl(item))
      }
      return temp;
    },
    // formatImgUrl(path, width, height) {
    //   return formatImgUrl(path, width, height);
    // },
  }
};
</script>
<style lang="scss" scoped></style>