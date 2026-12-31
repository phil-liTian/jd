<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{
            this.searchData.type == 1
              ? "便民服务订单列表"
              : this.searchData.type == 2
              ? "礼品包装订单列表"
              : this.$route.meta.title
          }}
        </h1>
      </div>

      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="getReceiveServiceItemOrderList"
        :ResetFun="resetFun"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="150px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    placeholder="用户手机号"
                    v-model="searchData.mobile"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="支付状态">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.orderStatus"
                    placeholder="支付状态"
                    clearable
                  >
                    <el-option
                      v-for="item in orderStatusStr"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="支付时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="timeStart"
                    endKey="timeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="名称">
                  <el-input placeholder="名称" v-model="searchData.title" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
          <!-- <el-button plain size="small" @click="gotoGlobalConfig()" type="primary"
            >全局配置</el-button
          >
          <el-button plain size="small" @click="gotoEdit()" type="primary">新增</el-button> -->
        </template>

        <template #TableContent>
          <el-table-column prop="orderNo" label="订单编号" width="180" fixed> </el-table-column>
          <el-table-column prop="itemName" label="名称" width="150"> </el-table-column>
          <el-table-column prop="num" label="数量" width="60"> </el-table-column>
          <el-table-column prop="address" label="领取地点" max-width="250"> </el-table-column>
          <el-table-column prop="payAmount" label="支付金额" width="100">
            <template slot-scope="{ row }">
              {{ row.payType == 1 ? row.payAmount : row.payBonus }}
            </template>
          </el-table-column>
          <el-table-column prop="payTypeStr" label="支付方式" width="120"> </el-table-column>
          <el-table-column prop="orderStatusStr" label="支付状态" width="120">
            <template slot-scope="{ row }">
              <el-tag v-if="row.orderStatus >= 1" :type="orderStatusCssInit(row.orderStatus)">{{
                row.orderStatusStr
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="orderRefundStatusStr" label="退款状态" width="120">
            <template slot-scope="{ row }">
              <el-tag
                v-if="row.orderRefundStatus >= 1"
                :type="orderRefundStatusCssInit(row.orderRefundStatus)"
                >{{ row.orderRefundStatusStr }}</el-tag
              >
            </template>
          </el-table-column>

          <el-table-column prop="payTimeStr" label="支付时间" width="150"> </el-table-column>
          <el-table-column prop="updateTimeStr" label="最后操作时间" width="150"> </el-table-column>
          <el-table-column prop="mobile" label="联系人电话" width="150"> </el-table-column>
          <el-table-column prop="memberCardInfo.title" label="会员等级" width="120">
          </el-table-column>
          <el-table-column prop="cardNo" label="会员卡号" width="180"></el-table-column>

          <el-table-column label="操作" width="200" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showDetail(row.id)">查看详情</el-button>
              <el-button type="text" size="small" @click="showLogs(row.id)">操作记录</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog title="操作记录" :visible.sync="dialogLogVisible">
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

    <el-dialog
      title="订单详情"
      :visible.sync="dialogDetailVisible"
      width="60%"
      v-if="dialogDetailVisible"
    >
      <el-form :model="detailData" label-width="180px">
        <el-form-item label="项目类型：" class="wd-700">
          {{ searchData.type == 1 ? "便民服务" : searchData.type == 2 ? "礼品包装" : "" }}
        </el-form-item>
        <el-form-item label="数量：" class="wd-700"> {{ detailData.num }} </el-form-item>
        <el-form-item label="客服台地址：" class="wd-700"> {{ detailData.address }} </el-form-item>
        <el-form-item label="服务详情：" class="wd-700"> {{ detailData.itemRemark }} </el-form-item>
        <el-row v-for="(coupon, index) in detailData.couponInfoList" :key="index">
          <el-form-item label="券名称：" class="wd-700"> {{ coupon.couponName }} </el-form-item>
          <el-form-item label="有效期：" class="wd-700"> {{ coupon.couponYXQ }} </el-form-item>
        </el-row>
        <el-form-item label="订单号：" class="wd-700"> {{ detailData.orderNo }} </el-form-item>
        <el-form-item label="下单时间：" class="wd-700">
          {{ detailData.createTimeStr }}
        </el-form-item>
        <el-form-item
          label="支付渠道："
          class="wd-700"
          v-if="detailData.payChannelStr != null && detailData.payChannelStr.length > 0"
        >
          {{ detailData.payChannelStr }}
        </el-form-item>
        <el-form-item
          label="支付单号："
          class="wd-700"
          v-if="detailData.payOrderID != null && detailData.payOrderID.length > 0"
        >
          {{ detailData.payOrderID }}
        </el-form-item>
        <el-form-item label="支付金额：" class="wd-700">
          {{
            detailData.payType == 1 ? detailData.payAmount + " 元" : detailData.payBonus + "积分"
          }}
        </el-form-item>
        <el-form-item label="支付状态：" class="wd-700">
          {{ detailData.orderStatusStr }}
        </el-form-item>
        <el-row v-if="detailData.orderRefundStatus != null && detailData.orderRefundStatus > 0">
          <el-form-item label="退款单号：" class="wd-700">
            {{ detailData.refundOrderID }}
          </el-form-item>
          <el-form-item label="退款状态：" class="wd-700">
            {{ detailData.orderRefundStatusStr }}
          </el-form-item>
        </el-row>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogDetailVisible = false">关闭</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { mapGetters } from "vuex";
import {
  GetReceiveServiceItemOrderList,
  GetReceiveServiceItemOrderDetail,
  GetReceiveServiceItemOrderLogs
} from "@/api/hj-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      formData: {},
      searchData: {
        type:1,
        title: "",
        mobile: "",
        orderStatus: "",
        timeStart: "",
        timeEnd: ""
      },
      detailData: {},
      logsData: [],
      dialogLogVisible: false,
      dialogDetailVisible: false,
      orderStatusStr: [
        {
          value: 1,
          label: "已完成"
        },
        {
          value: 2,
          label: "待支付"
        },
        {
          value: 3,
          label: "支付成功"
        },
        {
          value: 4,
          label: "支付失败"
        },
        {
          value: 5,
          label: "支付取消"
        }
      ]
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.searchData.type = this.$route.query.type || "1";
    document.title =
      this.searchData.type == 1
        ? "便民服务订单列表"
        : this.searchData.type == 2
        ? "礼品包装订单列表"
        : this.$route.meta.title;
  },
  methods: {
    getReceiveServiceItemOrderList: GetReceiveServiceItemOrderList,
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/HJ/ExportConvenientRecordList?${parm}`;
    },
    resetFun() {
      this.searchData.title = "";
      this.searchData.mobile = "";
      this.searchData.timeStart = "";
      this.searchData.timeEnd = "";
      this.searchData.orderStatus = "";
    },
    orderStatusCssInit(status) {
      if (status == 2) return "info";
      else if (status == 1 || status == 3) return "success";
      else if (status == 4 || status == 5) return "danger";
      return "info";
    },
    orderRefundStatusCssInit(status) {
      if (status == 2) return "info";
      else if (status == 1) return "success";
      else if (status == 4) return "success";
      return "error";
    },
    showLogs(oid) {
      GetReceiveServiceItemOrderLogs({ id: oid }).then(response => {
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
    showDetail(oid) {
      GetReceiveServiceItemOrderDetail({ id: oid }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            var data = res.d.data;
            this.detailData = _.cloneDeep(data);
            this.dialogDetailVisible = true;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
</style>
