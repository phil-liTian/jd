<template>
  <div>
    <el-form v-if="showSearch" ref="form" size="large" label-width="100px" class="mg-b-20">
      <el-row>
        <el-col v-if="isGroup" :span="8">
          <el-form-item label="可用项目">
            <el-select
              v-model="searchData.projectId"
              style="width: 100%"
              clearable
              filterable
              placeholder="请选择项目"
            >
              <el-option
                v-for="item in groupProjects"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <template v-if="projectId">
          <el-col :span="8">
            <el-form-item label="商户">
              <el-select
                v-model="searchData.shopIds"
                style="width: 100%"
                clearable
                multiple
                filterable
                placeholder="请选择商户"
              >
                <el-option
                  v-for="item in shopsList"
                  :key="item.id"
                  :value="item.id"
                  :label="item.name"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="消费时间：">
              <el-date-picker
                v-model="consTime"
                type="daterange"
                value-format="yyyy-MM-dd HH:mm:ss"
                :default-time="['00:00:00', '23:59:59']"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                :picker-options="pickerOptions"
                @change="consPickHandle"
              />
            </el-form-item>
          </el-col>
        </template>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item>
            <el-button size="small" icon="el-icon-search" round @click="searchHandle"
              >搜索</el-button
            >
            <QueryControll
              :biz-type="1"
              :get-month="updateMonth"
              style="display: inline; padding-left: 10px"
            />
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
    <el-table ref="multipleTable" v-loading="history.loading" :data="history.tableData" stripe>
      <el-table-column prop="memberPoolName" label="会员池" />
      <el-table-column prop="cardNo" label="会员卡号" />
      <el-table-column prop="mobile" label="手机号" />
      <el-table-column prop="projectName" label="项目" />
      <el-table-column prop="shopName" label="商户" />
      <el-table-column prop="amount" label="积分金额" />
      <el-table-column prop="tradeTime" label="消费时间" width="170" />
      <el-table-column
        prop="bonus"
        label="获得积分"
      />/*项目层里的会员详情页有录入时间，集团层里用户详情页没有录入时间（共用一个消费积分记录组件）*/
      <template v-if="projectId">
        <el-table-column prop="createTime" label="录入时间" width="170" />
      </template>
      <el-table-column prop="bonusPoolName" label="积分池" />
      <el-table-column label="状态">
        <template slot-scope="{ row }">
          <span
            :class="
              row.discardStatus !== null && row.discardStatus == 2
                ? statusClass[row.discardStatus]
                : row.auditStatus
                ? statusClass[row.auditStatus]
                : ''
            "
          >
            {{
              row.discardStatus !== null && row.discardStatus == 2
                ? "已作废"
                : row.auditStatus !== null
                ? auditStatus[row.auditStatus]
                : ""
            }}
          </span>
        </template>
      </el-table-column>
      <el-table-column label="操作">
        <template slot-scope="{ row }">
          <el-button type="text" @click="showDetail(row)">详情</el-button>
        </template>
      </el-table-column>
    </el-table>
    <div v-if="history.total" class="pg-pagination-box">
      <el-pagination
        :current-page.sync="history.currentPage"
        :page-size="history.pageSize"
        layout="total, prev, pager, next"
        :total="history.total"
        @current-change="handleCurrentChange"
      />
    </div>
    <el-dialog
      title="消费积分明细"
      :visible.sync="dialogVisible"
      width="1000px"
      top="50px"
      :before-close="dialoghandleClose"
      :close-on-click-modal="false"
    >
      <public-page
        v-if="dialogVisible && message"
        :message="message"
        :channels="channels"
        :audit-status="auditStatus"
      />
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialoghandleClose">取 消</el-button>
        <el-button type="primary" @click="dialoghandleClose">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getConsBonusHistory } from "@/api/user/index";
import { channels, statusClass, auditStatus } from "@/utils/enum";
import { getShopsList, getBonusLogDetail } from "@/api/memberpool";
import publicPage from "../../views/bonus/components/publicpage";
import QueryControll from "@/components/user/querycontroll";
import { validTime } from "@/utils/index";

let _this = null;

export default {
  name: "ConsBonusHistory",
  components: {
    publicPage,
    QueryControll
  },
  props: {
    groupProjects: {
      type: Array,
      value: []
    },
    isGroup: {
      type: Boolean,
      value: false
    },
    showSearch: {
      type: Boolean,
      value: true,
      default:true
    }
  },
  data() {
    return {
      dialogVisible: false,
      message: [],
      searchData: {
        projectId: "",
        shopIds: [],
        createTimeStart: "",
        createTimeEnd: ""
      },
      consTime: [],
      shopsList: [],
      channels,
      history: {
        pageIndex: 1,
        pageSize: 10,
        currentPage: 1,
        prePageIndex: 1,
        total: 0,
        loading: true,
        tableData: []
      },
      statusClass,
      auditStatus,
      // 允许查询最近X个月的数据
      queryMonth: "",
      pickerOptions: {
        disabledDate(time) {
          return validTime(time, _this.queryMonth);
        }
      }
    };
  },
  created() {
    _this = this;
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "userId", "memberId"])
  },
  mounted() {
    if (!this.isGroup) {
      this.searchData.projectId = this.projectId;
    }

    this.getShopsList();
    this.getConsBonusHistory();
  },
  methods: {
    updateMonth(month) {
      this.queryMonth = month;
    },
    // 显示消费积分明细
    showDetail(row) {
      getBonusLogDetail({
        id: row.id
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.message = res.data;
            this.dialogVisible = true;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {});
    },
    dialoghandleClose() {
      this.dialogVisible = false;
    },
    consPickHandle(res) {
      this.searchData.tradeTimeStart = (res && res[0]) || "";
      this.searchData.tradeTimeEnd = (res && res[1]) || "";
    },
    handleCurrentChange(currentpage) {
      this.history.pageIndex = currentpage;
      this.history.prePageIndex = currentpage;
      this.getConsBonusHistory();
    },
    getShopsList() {
      let { groupId, projectId, isGroup } = this,
        data = isGroup ? { groupId } : { groupId, projectId };
      getShopsList(data).then(res => {
        const { bizCode, data, msg } = res;
        this.shopsList = data;

        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
    },
    searchHandle() {
      this.history.total = 0;
      this.history.loading = true;
      this.history.tableData = [];
      this.history.prePageIndex = 1;
      this.history.pageIndex = 1;
      this.getConsBonusHistory();
    },
    getConsBonusHistory() {
      let { userId, groupId, memberId, projectId } = this,
        { pageIndex, pageSize, prePageIndex } = this.history,
        data = {
          pageIndex,
          pageSize,
          prePageIndex,
          userId,
          groupId,
          memberId,
          projectId,
          ...this.searchData
        };

      getConsBonusHistory(data).then(res => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};

        this.history.tableData = list;
        this.history.total = totalCount;
        this.history.loading = false;

        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
    }
  }
};
</script>
