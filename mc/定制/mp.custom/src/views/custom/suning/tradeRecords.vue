<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getMemberTradeRecordList">
        <template #SearchContent>
          <el-form ref="form" label-width="110px" size="large">
            <el-row>
              <el-col :span="6">
                <el-form-item label="手机号" prop="mobile">
                  <el-input v-model="searchData.mobile" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="消费时间">
                  <custom-date-time ref="customTradeTime"  v-model="searchData" beginKey="startTime"
                    endKey="endTime"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
        </template>
        <template #TableContent>
          <el-table-column prop="recordNo" label="记录ID"  width="130"></el-table-column>
          <el-table-column prop="userName" label="用户名"></el-table-column>
          <el-table-column prop="mobile" label="手机号" width="110"></el-table-column>
          <el-table-column prop="cardNo" label="卡号" width="130"></el-table-column>
          <el-table-column prop="orderNo" label="订单号" width="158"></el-table-column>
          <el-table-column prop="shopName" label="商户" width="140"></el-table-column>
          
          <el-table-column label="核销券"  width="160">
            <template slot-scope="scope1">
              <span v-if="scope1.row.coupons!=null&&scope1.row.coupons.length>0">
                <div v-html="couponInit(scope1.row.coupons)"></div>
              </span>
                <span v-else>无</span>
            </template>
          </el-table-column>
          <el-table-column label="交易状态">
            <template slot-scope="scope1">
              <span :class="`status${scope1.row.tradeStatus}`">
                {{ ExecStatus[scope1.row.tradeStatus+1] }}</span>
            </template>
          </el-table-column>
          <el-table-column label="猫酷单号" width="120">
            <template slot-scope="scope1">
              <span v-if="scope1.row.tradeStatus>0">
                {{ scope1.row.mcRefId }}</span>
                <span v-else>--</span>
            </template>
          </el-table-column>
          <el-table-column label="付款金额">
            <template slot-scope="scope1">
              <span v-if="scope1.row.tradeStatus>0">
                {{ scope1.row.payAmount }}</span>
                <span v-else>--</span>
            </template>
          </el-table-column>
          <el-table-column label="消费积分">
            <template slot-scope="scope1">
              <span v-if="scope1.row.tradeStatus>0">
                {{ scope1.row.bonus }}</span>
                <span v-else>--</span>
            </template>
          </el-table-column>
          <el-table-column label="消费时间" width="150">
            <template slot-scope="scope1">
              <span v-if="scope1.row.tradeStatus>0">
                {{ $moment(scope1.row.tradeTime).format("YYYY-MM-DD HH:mm:ss") }}</span>
                <span v-else>--</span>
            </template>
          </el-table-column>
          <el-table-column label="退款条件">
            <template slot-scope="scope1">
              <div v-if="scope1.row.canDirectRefund">
                <el-button  type="text"  @click="changeStatus(scope1.row.ID,true)" style="color:#E6A23C;">可直接退</el-button>
              </div>
              <el-button v-else type="text"  @click="changeStatus(scope1.row.ID,false)">按条件退</el-button>
            </template>
          </el-table-column>
          <el-table-column label="退款备注" width="150">
            <template slot-scope="scope1">
              <el-tooltip class="item" effect="dark" :content="scope1.row.reason" placement="top-start">
                <span style="font-size: 12px;">{{ (scope1.row.reason && scope1.row.reason.length)>8?scope1.row.reason.substr(0,8)+"...":scope1.row.reason }}</span>
              </el-tooltip>
            </template>
          </el-table-column>

          <el-table-column label="创建时间" width="150">
            <template slot-scope="scope1">
              {{ $moment(scope1.row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
            </template>
          </el-table-column>
          <el-table-column label="更新时间" width="150">
            <template slot-scope="scope1">
              {{ $moment(scope1.row.UpdateTime).format("YYYY-MM-DD HH:mm:ss") }}
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLog(row.recordNo)">查看日志</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog width="40%" title="直接退款配置" :visible.sync="refundDialogVisible" append-to-body>
      <el-form ref="refundModel" :model="refundModel" label-width="150px" size="large">
        <el-form-item label="是否可直接退款" prop="direct">
          <el-switch v-model="refundModel.direct"></el-switch>
        </el-form-item>

        <el-form-item label="操作备注">
          <el-input v-model="refundModel.reason" label="标注直接退款，请填写备注信息"></el-input>
        </el-form-item>
      </el-form>

      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="
          refundDialogVisible = false;
        ">取 消</el-button>
        <el-button size="small" type="primary" @click="saveRefund">确 定</el-button>
      </span>
    </el-dialog>

    <el-dialog title="日志记录" :visible.sync="LogDialogVisible">
      <el-table :data="logsData">
        <el-table-column property="opMsg" label="操作内容"></el-table-column>
        <el-table-column  label="操作时间" width="160">
          <template slot-scope="{ row }">
            {{ $moment(row.opTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { getMemberTradeRecordList, setDirectRefund, recordOpLogs } from "@/api/suning";
import { mapGetters } from "vuex";
import moment from "moment";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        mobile: '',
        startTime: moment(new Date()).add('day', -30).format('YYYY-MM-DD 00:00:00'),
        endTime: moment(new Date()).format('YYYY-MM-DD 23:59:59')
      },
      ExecStatus: {
        0: "交易关闭",
        1: "交易中",
        2: "交易完成",
        3: "已退款"
      },
      refundDialogVisible: false,
      refundModel: {
        id:0,
        reason: '',
        direct: false
      },
      LogDialogVisible:false,
      logsData:[]
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getMemberTradeRecordList: getMemberTradeRecordList,

    changeStatus: function (id, status) {
      this.refundModel.id=id;
      this.refundModel.reason="";
      this.refundModel.direct=status
      this.refundDialogVisible=true
    },
    showLog:function(recordNo){
      recordOpLogs({refId:recordNo}).then(response => {
        this.logsData = response.d.data
        this.LogDialogVisible = true
      })
      
    },
    saveRefund: function () {
      setDirectRefund(this.refundModel).then(response => {
        if (response.m == 1 && response.d.bizCode == 1) {
          this.$message({
            type: "success",
            message: "保存成功!"
          });
          this.$refs.customTab.getList()
          this.refundDialogVisible = false
        } else {
          this.$message.error(response.d.msg);
        }
      });
    },
    couponInit:function(coupons){
      return coupons.map(v=>v.couponName).join('<br>')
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
.status0 {
  color: #ffb848;
}

.status1 {
  color: green;
}

.status2 {
  color: #f2a0c3;
}
</style>