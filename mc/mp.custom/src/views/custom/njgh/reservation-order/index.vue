<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getReservationOrderList" :ResetFun="resetFun" :PageSize="20">
        <template #SearchContent>
          <el-form ref="form" label-width="110px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="ID">
                  <el-input placeholder="请输入" v-model="searchData.id" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="预约编号">
                  <el-input placeholder="请输入" v-model="searchData.orderNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户ID">
                  <el-input placeholder="请输入" v-model="searchData.userId" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="请输入" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="游览类型">
                  <el-input placeholder="请输入" v-model="searchData.columnName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="预约参观日期">
                  <el-date-picker
                    v-model="dateRange"
                    type="daterange"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="预约时段">
                  <el-input placeholder="请输入" v-model="searchData.timeSlotText" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="门票状态">
                  <el-select v-model="searchData.orderStatus" placeholder="请选择" clearable style="width: 100%">
                    <el-option label="待核销" :value="2" />
                    <el-option label="已核销" :value="3" />
                    <el-option label="已取消" :value="4" />
                    <el-option label="已过期" :value="5" />
                    <el-option label="已退款" :value="6" />
                    <el-option label="部分取消" :value="7" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="预约下单时间">
                  <custom-datetime :value="searchData" beginKey="createTimeStart" endKey="createTimeEnd" :useTime="true" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="支付完成时间">
                  <custom-datetime :value="searchData" beginKey="payTimeStart" endKey="payTimeEnd" :useTime="true" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="退款完成时间">
                  <custom-datetime :value="searchData" beginKey="refundTimeStart" endKey="refundTimeEnd" :useTime="true" />
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #TableContent>
          <el-table-column prop="id" label="ID" width="80" align="center" />
          <el-table-column prop="orderNo" label="预约编号" min-width="250" show-overflow-tooltip />
          <el-table-column prop="userId" label="用户ID" width="100" align="center" />
          <el-table-column prop="mobile" label="手机号" width="120" align="center" />
          <el-table-column prop="columnName" label="游览类型" min-width="100" show-overflow-tooltip />
          <el-table-column prop="ticketName" label="票种" min-width="100" show-overflow-tooltip />
          <el-table-column label="票种人数" width="90" align="center">
            <template slot-scope="scope">
              <el-link
                v-if="scope.row.personCount"
                type="primary"
                :underline="false"
                class="person-link"
                @click="showSubOrderCodes(scope.row)"
              >
                {{ scope.row.personCount }}人
              </el-link>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column prop="reserveDate" label="预约参观日期" width="110" align="center" />
          <el-table-column prop="timeSlotText" label="预约时段" min-width="120" align="center" />
          <el-table-column label="订单金额" width="90" align="right">
            <template slot-scope="scope">
              {{ scope.row.amount != null ? `¥${scope.row.amount}` : '-' }}
            </template>
          </el-table-column>
          <el-table-column label="订单状态" width="90" align="center">
            <template slot-scope="scope">
              <el-tag :type="getStatusTagType(scope.row.orderStatus)" :effect="scope.row.orderStatus === 2 ? 'dark' : 'light'" size="small" :class="{ 'tag-partial-cancel': scope.row.orderStatus === 7 }">
                {{ getStatusText(scope.row) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="预约下单时间" min-width="160" align="center">
            <template slot-scope="scope">
              {{ scope.row.createTime ? formatTime(scope.row.createTime) : '-' }}
            </template>
          </el-table-column>
          <el-table-column label="支付完成时间" min-width="160" align="center">
            <template slot-scope="scope">
              {{ scope.row.payTime ? formatTime(scope.row.payTime) : '-' }}
            </template>
          </el-table-column>
          <el-table-column label="退款完成时间" min-width="160" align="center">
            <template slot-scope="scope">
              {{ scope.row.refundTime ? formatTime(scope.row.refundTime) : '-' }}
            </template>
          </el-table-column>
          <el-table-column label="退款金额" width="90" align="right">
            <template slot-scope="scope">
              {{ scope.row.refundAmount != null ? `¥${scope.row.refundAmount}` : '-' }}
            </template>
          </el-table-column>
          <el-table-column label="最后更新时间" min-width="160" align="center">
            <template slot-scope="scope">
              {{ scope.row.updateTime ? formatTime(scope.row.updateTime) : '-' }}
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <!-- 子单码列表弹框 -->
    <el-dialog
      title="码列表"
      :visible.sync="codeDialogVisible"
      width="600px"
      :close-on-click-modal="false"
    >
      <div v-if="currentOrder" class="sub-order-header">
        <span>预约编号：{{ currentOrder.orderNo }}</span>
        <span style="margin-left: 20px;">票种人数：{{ currentOrder.personCount || 0 }}人</span>
      </div>
      <el-table :data="codeList" v-loading="codeLoading" border stripe size="small" style="margin-top: 12px;">
        <el-table-column type="index" label="序号" width="60" align="center" />
        <el-table-column label="UCode" min-width="220">
          <template slot-scope="scope">
            <span class="ucode-item">{{ maskUCode(scope.row.uniqueCode || scope.row.code) }}</span>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="90" align="center">
          <template slot-scope="scope">
            <el-tag :type="getCodeStatusTagType(scope.row.status)" size="small">
              {{ scope.row.statusText || codeStatusTextMap[scope.row.status] || '-' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="核销时间" width="160" align="center">
          <template slot-scope="scope">
            {{ scope.row.verifyTime ? formatTime(scope.row.verifyTime) : '-' }}
          </template>
        </el-table-column>
      </el-table>
      <div slot="footer">
        <el-button size="small" @click="codeDialogVisible = false">关 闭</el-button>
      </div>
    </el-dialog>
  </div>
</template>


<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { getReservationOrderList, getSubOrderCodeList } from "@/api/njgh-api";

export default {
  components: {
    customTable,
    "custom-datetime": customDateTime
  },
  data() {
    return {
      searchData: {
        id: "",
        orderNo: "",
        userId: "",
        mobile: "",
        columnName: "",
        timeSlotText: "",
        orderStatus: null,
        reserveDateStart: null,
        reserveDateEnd: null,
        createTimeStart: null,
        createTimeEnd: null,
        payTimeStart: null,
        payTimeEnd: null,
        refundTimeStart: null,
        refundTimeEnd: null,
      },
      dateRange: null,
      // 码列表弹框
      codeDialogVisible: false,
      codeLoading: false,
      codeList: [],
      currentOrder: null,
      // 码记录状态文案兜底映射（2待核销/3已核销/4已取消/6已退款）
      codeStatusTextMap: {
        2: "待核销",
        3: "已核销",
        4: "已取消",
        6: "已退款"
      },
    };
  },
  watch: {
    dateRange(val) {
      if (val && val.length === 2) {
        this.searchData.reserveDateStart = val[0];
        this.searchData.reserveDateEnd = val[1];
      } else {
        this.searchData.reserveDateStart = null;
        this.searchData.reserveDateEnd = null;
      }
    },

  },
  methods: {
    getReservationOrderList: getReservationOrderList,
    resetFun() {
      this.searchData = {
        id: "",
        orderNo: "",
        userId: "",
        mobile: "",
        columnName: "",
        timeSlotText: "",
        orderStatus: null,
        reserveDateStart: null,
        reserveDateEnd: null,
        createTimeStart: null,
        createTimeEnd: null,
        payTimeStart: null,
        payTimeEnd: null,
        refundTimeStart: null,
        refundTimeEnd: null,
      };
      this.dateRange = null;
    },
    getStatusText(row) {
      const map = {
        2: "待核销",
        3: "已核销",
        4: "已取消",
        5: "已过期",
        6: "已退款",
        7: "部分取消"
      };
      const text = map[row.orderStatus];
      // 后端文案为"未知"或为空时，以前端映射兜底
      if (text && (!row.orderStatusText || row.orderStatusText === "未知")) {
        return text;
      }
      return row.orderStatusText || text || "-";
    },
    getStatusTagType(status) {
      const map = {
        2: "",
        3: "success",
        4: "info",
        5: "info",
        6: "danger",
        7: "warning"
      };
      return map[status] || "info";
    },
    formatTime(time) {
      if (!time) return "-";
      if (typeof time === "string") return time;
      if (time instanceof Array && time.length >= 5) {
        const [y, m, d, h, mi] = time;
        return `${y}-${String(m).padStart(2, "0")}-${String(d).padStart(2, "0")} ${String(h).padStart(2, "0")}:${String(mi).padStart(2, "0")}`;
      }
      return String(time);
    },
    // 点击票种人数，弹框展示子单码列表
    showSubOrderCodes(row) {
      if (!row || !row.id) return;
      this.currentOrder = row;
      this.codeDialogVisible = true;
      this.codeLoading = true;
      this.codeList = [];
      getSubOrderCodeList({ SubOrderId: row.id })
        .then(res => {
          if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
            this.codeList = res.d.data || [];
          } else {
            const msg = (res && res.d && res.d.msg) || (res && res.e) || "获取码列表失败";
            this.$message.error(msg);
          }
        })
        .catch(() => {
          this.$message.error("获取码列表失败");
        })
        .finally(() => {
          this.codeLoading = false;
        });
    },
    // 码记录状态标签类型（2待核销/3已核销/4已取消/6已退款）
    getCodeStatusTagType(status) {
      const map = {
        2: "",
        3: "success",
        4: "info",
        6: "danger"
      };
      return Object.prototype.hasOwnProperty.call(map, status) ? map[status] : "info";
    },
    // UCode 脱敏：保留前4后4，中间用 **** 遮蔽
    maskUCode(code) {
      if (!code) return "-";
      const str = String(code);
      if (str.length <= 8) {
        // 长度不足时，保留前2后2
        if (str.length <= 4) return str;
        return str.substring(0, 2) + "****" + str.substring(str.length - 2);
      }
      return str.substring(0, 4) + "****" + str.substring(str.length - 4);
    }
  }
};
</script>
<style lang="scss" scoped>
.sub-order-header {
  font-size: 14px;
  color: #606266;
}
/* 票种人数可点击样式：蓝色 + 手型 + 悬停下划线 */
.person-link.el-link--primary {
  cursor: pointer;
}
.person-link.el-link--primary:hover {
  text-decoration: underline;
}
.ucode-item {
  line-height: 22px;
  font-family: monospace;
}
/* 部分取消状态：深橙实心标签，与默认的浅色 warning 标签区分 */
.tag-partial-cancel.el-tag {
  background-color: #d4890f;
  border-color: #d4890f;
  color: #fff;
}
</style>