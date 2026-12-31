<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getOrderList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="车牌号">
                  <el-input placeholder="车牌号" v-model="searchData.plateNo" clearable></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="订单编号">
                  <el-input placeholder="订单编号" v-model="searchData.orderNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="78">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="订单状态">
                  <el-select v-model="searchData.orderStatus" clearable placeholder="状态" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('HJ_Month_Car_Order_List_Export')" @click="Export()"
                     type="primary">订单导出
          </el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="orderNo" width="180" label="订单编号"/>
          <el-table-column prop="cardNo" width="150" label="用户卡号"/>
          <el-table-column prop="mobile" width="120" label="手机号"/>
          <el-table-column prop="plateNo" width="130" label="车牌"/>
          <el-table-column prop="title" width="130" label="套餐类型"/>
          <el-table-column prop="day" width="120" label="费用时长(天)"/>
          <el-table-column prop="payAmount" width="120" label="订单总金额"/>
          <el-table-column prop="startDateStr" width="180" label="生效时间"/>
          <el-table-column prop="endDateStr" width="180" label="失效时间"/>
          <el-table-column prop="createTime" width="180" label="创建时间"/>
          <el-table-column prop="payChannelStr" width="140" label="支付方式"/>
          <el-table-column prop="payTimeStr" width="180" label="支付时间"/>
          <el-table-column prop="payStatusStr" width="140" label="支付状态"/>
          <el-table-column prop="orderStatusStr" width="140" label="订单状态"/>
          <el-table-column prop="operation" width="140" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志</el-button>
            </template>
          </el-table-column>
        </template>

      </customTable>
    </div>


    <el-dialog title="日志记录" :visible.sync="dialogLogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>


  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
const orderStatusList = ['', '已完成', '已取消', '待支付', '待生效', '生效中', '退款中', '已退款', '退款失败']
const payStatusList = ['', '超时取消', '缴费失败','缴费成功']
import {mapGetters} from "vuex";
import {
  getOrderList,
  exportOrderList,
  getOrderLogs
} from "@/api/hjParkingRental";

export default {
  components: {
    customTable,
    customDateTime
  },

  data() {
    return {
      logsData: [],
      statusTypes: [
        {
          value: 1,
          label: "已完成"
        },
        {
          value: 2,
          label: "已取消"
        },
        {
          value: 3,
          label: "待支付"
        },
        {
          value: 4,
          label: "待生效"
        },
        {
          value: 5,
          label: "生效中"
        },
        {
          value: 6,
          label: "退款中"
        },
        {
          value: 7,
          label: "已退款"
        },
        {
          value: 8,
          label: "退款失败"
        }
      ],
      dialogLogVisible: false,
      searchData: {
        plateNo: "",
        orderNo: "",
        mobile: "",
      },
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getOrderStatus() {
      console.log(arguments);
    },
    async getOrderList(argumens) {
      const res = await getOrderList(argumens)
      if (res.d.data.data) {
        res.d.data.data = res.d.data.data.map((item) => {
          item.orderStatusStr = orderStatusList[item.orderStatus];
          item.payStatusStr = payStatusList[item.payStatus];
          return {
            ...item
          }
        })
      }
      return res
    },
    Export() {
      let data = {...this.searchData};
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/HJCar/ExportOrderList?${parm}`;
    },
    showLogs(oid) {
      getOrderLogs({id: oid}).then(response => {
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
    resetFun() {
      this.searchData = {
        plateNo: "",
        orderNo: "",
        mobile: "",
      }
    },

  },

}
</script>

<style scoped></style>
