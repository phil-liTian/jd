<template>
  <div class="app-container">
    <div class="bonus-list-main pg-box">
      <page-head name="消费积分记录" />
      <el-form
        v-show="!searchNumber"
        ref="form"
        v-model="formData"
        class="memberpool-search-form search-form"
        size="large"
        label-width="170px"
        :rules="rules"
        :model="formData"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="会员卡号" prop="cardNo">
              <el-input
                v-model="formData.cardNo"
                maxlength="20"
                placeholder="请输入"
                clearable
                @input="inputHandle"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号" prop="mobile">
              <el-input
                v-model="formData.mobile"
                maxlength="30"
                placeholder="请输入"
                clearable
                @input="inputHandle"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="会员等级" prop="cardNo">
              <el-select
                v-model="formData.cardTypeId"
                clearable
                placeholder="请选择"
                style="width: 100%"
              >
                <el-option
                  v-for="item in cardLevelConfigList"
                  :key="item.id"
                  :label="item.title"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label="交易方" prop="shopIds">
              <el-select
                v-model="formData.shopIds"
                multiple
                filterable
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in options"
                  :key="index"
                  :value="item.id"
                  :label="item.name"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item class="large-box" label="消费时间" prop="tradeTime">
              <el-date-picker
                v-model="formData.tradeTime"
                style="width: 100%"
                clearable
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                :default-time="['00:00:00', '23:59:59']"
                :picker-options="pickerOptions"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="交易流水号" prop="tradeSerialNo">
              <el-input
                v-model="formData.tradeSerialNo"
                maxlength="200"
                placeholder="请输入"
                clearable
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label="消费录入渠道" prop="consBonusOrigin">
              <el-select
                v-model="formData.consBonusOrigin"
                placeholder="请选择"
                filterable
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in channelsOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="录入时间" prop="createTime">
              <el-date-picker
                v-model="formData.createTime"
                style="width: 100%"
                clearable
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                :default-time="['00:00:00', '23:59:59']"
                :picker-options="pickerOptions"
              />
            </el-form-item>
          </el-col>
        </el-row>

        <el-row>
          <el-col :span="12">
            <el-form-item label prop>
              <el-button
                round
                size="small"
                icon="el-icon-search"
                @click="searchTable()"
              >搜索</el-button>
              <el-button type="text" size="small" @click="seniorHandle">高级筛选</el-button>
              <QueryControll
                :biz-type="1"
                :get-month="updateMonth"
                style="display: inline; padding-left: 10px"
              />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div v-if="searchNumber" class="pg-search-box pd-l-20 pd-b-20">
        <span class="pg-search-num mg-r-10">当前有{{ searchNumber }}个搜索条件</span>
        <el-button type="info" icon="el-icon-delete-solid" round @click="clearHandle">
          清空
        </el-button>
        <el-button type="text" size="small" @click="isShow = true">高级选项</el-button>
      </div>
      <div class="pg-operation-box">
        <el-button
          v-if="checkPermission('ProjectConsBonusHistoryListExport') && table.total > 0"
          icon="el-icon-download"
          plain
          size="small"
          type="primary"
          @click="exportHandle"
        >导出</el-button>
        <span v-if="showConsBonusSumInfo" >
          累计积分金额：{{ amountSum }} 
          <span style="display: inline-block; width: 20px;"></span>
          累计获得积分：{{ bonusSum }}
          <span style="display: inline-block; width: 20px;"></span>
          累计消费金额(退货后剩余)：{{ realAmountSum }}
          <span style="display: inline-block; width: 20px;"></span>
          累计积分值(累计可退)：{{ realBonusSum }}
        </span>
      </div>
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table
            v-if="table.data && table.data.length"
            ref="multipleTable"
            :data="table.data"
            stripe
          >
            <el-table-column prop="memberPoolName" label="会员池" min-width="200" />
            <el-table-column prop="cardNo" label="会员卡号" width="140" />
            <el-table-column prop="mobile" label="手机号" width="120" />
            <el-table-column prop="cardTypeTitle" label="会员等级" width="120" />
            <el-table-column prop="projectName" label="项目" width="120" />
            <el-table-column prop="shopName" label="交易方" width="120" />
            <el-table-column prop="commericalTypeName" label="业态" width="120" />
            <el-table-column prop="tradeTime" label="消费时间" width="160" />
            <el-table-column prop="amount" label="积分金额" width="120" />
            <el-table-column prop="totalAmount" label="订单总金额" width="120" />
            <el-table-column prop="bonus" label="获得积分" width="120" />
            <el-table-column prop="realAmount" label="剩余可退金额" width="120" />
            <el-table-column prop="realBonus" label="剩余可退积分" width="120" />
            <el-table-column
              prop="bonusCalculateDetail"
              label="积分计算详情"
              min-width="200"
              show-overflow-tooltip
            />
            <el-table-column prop="bonusPoolName" label="积分池" width="120" />
            <el-table-column prop="consBonusOrigin" label="录入渠道" width="120">
              <template slot-scope="{ row }">
                <span>{{ consBonusOriginFilter(row.consBonusOrigin) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="consumeSceneName" label="消费场景" width="120" />
            <el-table-column prop="createTime" label="录入时间" width="160" />
            <el-table-column prop="tradeSerialNo" label="交易流水号" width="180" />
            <!-- <el-table-column prop="payType" label="支付方式" width="120">
              <template slot-scope="{ row }">
                <span>{{ payTypeFilter(row.payType) }}</span>
              </template>
            </el-table-column> -->
            <el-table-column prop="deviceId" label="Pos机号" width="120" />
            <el-table-column prop="updater" label="操作人" width="120" />
            <el-table-column prop="cbgRemark" label="备注" width="120" />
            <el-table-column prop="auditStatus" label="状态" width="120" fixed="right">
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
            <el-table-column label="操作" width="160" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" @click="showDetail(row)">详情</el-button>
                <template v-if="checkPermission('ReturnCommodityBonus')">
                  <el-button
                    v-if="(row.auditStatus == 0 || row.auditStatus == 1) && row.discardStatus == 1"
                    type="text"
                    @click="showReturns(row)"
                  >退货退积分</el-button>
                </template>
                <template v-if="checkPermission('BonusDiscard')">
                  <el-button
                    v-if="row.discardStatus == 1 && (row.auditStatus == 0 || row.auditStatus == 1)"
                    type="text"
                    @click="showDiscard(row)"
                  >作废</el-button>
                </template>
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>

      <div class="pg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="pageIndex"
          :limit.sync="pageSize"
          @pagination="pagination"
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

      <!-- 消费积分作废组件 -->
      <DiscardDialog
        :visible="discardDialogVisible"
        :cons-bonus-history-id="consBonusHistoryId"
        :member-pool-id="disMemberPoolId"
        :project-id="disProjectId"
        :user-id="disUserId"
        @dialogVisibleEvent="showDiscardDialog"
        @refreshListEven="getList"
      />
    </div>

    <el-drawer
      ref="drawer"
      size="600px"
      title="消费积分列表-高级筛选"
      :before-close="handleClose"
      :visible.sync="isShow"
      direction="rtl"
      custom-class="demo-drawer"
    >
      <div slot="title" class="demo-title">消费积分列表-高级筛选</div>
      <div class="demo-drawer__content" :style="{ height: contentHeight + 'px' }">
        <el-form
          ref="filterform"
          :model="filterFormData"
          label-width="140px"
          size="large"
          :rules="rules2"
        >
          <p class="line-tag mg-b-20">用户信息</p>
          <el-form-item label="会员卡号" prop="cardNo">
            <el-input
              v-model="filterFormData.cardNo"
              maxlength="20"
              class="wd-350"
              placeholder="请输入"
              clearable
              @input="inputHandle"
            />
          </el-form-item>
          <el-form-item label="手机号" prop="mobile">
            <el-input
              v-model="filterFormData.mobile"
              maxlength="30"
              class="wd-350"
              placeholder="请输入"
              clearable
              @input="inputHandle"
            />
          </el-form-item>
          <el-form-item label="会员等级" prop="cardTypeId">
            <el-select
              v-model="filterFormData.cardTypeId"
              clearable
              placeholder="请选择"
              class="wd-350"
            >
              <el-option
                v-for="item in cardLevelConfigList"
                :key="item.id"
                :label="item.title"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <p class="line-tag mg-b-20">消费信息</p>
          <el-form-item label="消费时间" prop="tradeTime">
            <el-date-picker
              v-model="filterFormData.tradeTime"
              class="wd-350"
              clearable
              type="datetimerange"
              value-format="yyyy-MM-dd HH:mm:ss"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              :default-time="['00:00:00', '23:59:59']"
              :picker-options="pickerOptions"
            />
          </el-form-item>
          <el-form-item label="消费录入渠道" prop="consBonusOrigin">
            <el-select
              v-model="filterFormData.consBonusOrigin"
              placeholder="请选择"
              filterable
              class="wd-350"
              clearable
            >
              <el-option
                v-for="(item, index) in channelsOptions"
                :key="index"
                :label="item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="交易流水号" prop="tradeSerialNo">
            <el-input
              v-model="filterFormData.tradeSerialNo"
              maxlength="200"
              class="wd-350"
              placeholder="请输入"
              clearable
            />
          </el-form-item>
          <el-form-item label="积分金额" prop="amount">
            <el-input-number
              v-model="filterFormData.amountStart"
              :controls="false"
              placeholder="请输入"
              style="width: 140px"
            />
            <span style="margin: 0 10px">-</span>
            <el-input-number
              v-model="filterFormData.amountEnd"
              :controls="false"
              placeholder="请输入"
              style="width: 140px"
            />
          </el-form-item>
          <!-- <el-form-item label="支付方式" prop="payType">
            <el-select
              v-model="filterFormData.payType"
              placeholder="请选择"
              filterable
              class="wd-350"
              clearable
            >
              <el-option
                v-for="(item, index) in payTypeOptions"
                :key="index"
                :label="item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item> -->
          <el-form-item label="交易方" prop="shopIds">
            <el-select
              v-model="filterFormData.shopIds"
              multiple
              filterable
              class="wd-350"
              clearable
            >
              <el-option
                v-for="(item, index) in options"
                :key="index"
                :value="item.id"
                :label="item.name"
              />
            </el-select>
          </el-form-item>
          <p class="line-tag mg-b-20">其他</p>
          <el-form-item label="积分状态" prop="status">
            <el-select
              v-model="filterFormData.status"
              placeholder="请选择"
              filterable
              class="wd-350"
              clearable
            >
              <el-option
                v-for="(item, index) in statusOptions"
                :key="index"
                :label="item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="录入时间" prop="createTime">
            <el-date-picker
              v-model="filterFormData.createTime"
              class="wd-350"
              clearable
              type="datetimerange"
              value-format="yyyy-MM-dd HH:mm:ss"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              :default-time="['00:00:00', '23:59:59']"
            />
          </el-form-item>
        </el-form>
      </div>
      <div class="demo-drawer__footer pd-r-20">
        <el-button type="primary" size="medium" @click="confirmHandle">确 定</el-button>
        <el-button size="medium" @click="cancelHandle">取 消</el-button>
      </div>
    </el-drawer>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import {
  getBonusLogList,
  getConsBonusSum,
  getBonusLogDetail,
  getStoresList,
  exportProjectConsBonusHistorys,
  getConsumeByConsBonusHistoryId
} from "@/api/memberpool";
import { parseTime, validTime } from "@/utils/index";
import publicPage from "./components/publicpage";
import { auditStatus, statusClass, channels, payType } from "@/utils/enum";
import { validateMobile } from "@/utils/validate";
import QueryControll from "@/components/user/querycontroll";
import DiscardDialog from "@/components/discarddialog/discarddialog";
import { getCardListByGroup } from "@/api/logs";
import { getMemberCardConfigs } from "@/api/member";

let _this = null;
const formDataSource = {
  cardNo: "",
  mobile: "",
  tradeTime: "",
  createTime: "",
  shopIds: []
};

export default {
  name: "Changeloglist",
  components: {
    Pagination,
    publicPage,
    QueryControll,
    DiscardDialog
  },
  data() {
    const checkCreateTime = (rule, value, callback) => {
      if (
        this.formData.mobile ||
        this.formData.cardNo ||
        (this.formData.tradeTime && this.formData.tradeTime != []) ||
        (this.formData.createTime && this.formData.createTime != []) ||
        this.esSearch
      ) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入"));
        }
      }
    };
    const checkCreateTimeV2 = (rule, value, callback) => {
      if (
        this.filterFormData.mobile ||
        this.filterFormData.cardNo ||
        this.filterFormData.tradeTime ||
        this.filterFormData.createTime ||
        this.esSearch
      ) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入"));
        }
      }
    };
    return {
      formData: { ...formDataSource },
      filterFormData: { ...formDataSource },
      rules: {
        tradeTime: [{ validator: checkCreateTime, trigger: "blur" }],
        createTime: [{ validator: checkCreateTime, trigger: "blur" }]
      },
      rules2: {
        tradeTime: [{ validator: checkCreateTimeV2, trigger: "blur" }],
        createTime: [{ validator: checkCreateTimeV2, trigger: "blur" }]
      },
      options: [],
      cardLevelConfigList: [],
      table: {
        loading: true,
        data: [],
        total: 0
      },
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
      dialogVisible: false,
      message: null,
      channels: channels,
      payType: payType,
      auditStatus,
      statusClass,
      amountSum: 0, // 累计积分金额
      bonusSum: 0,       // 累计获得积分
      realAmountSum: 0, // 累计消费金额(退货后剩余)
      realBonusSum: 0,       // 累计积分值(累计可退)
      showConsBonusSumInfo: false, // 控制显示的开关
      discardDialogVisible: false,
      consBonusHistoryId: 0,
      disMemberPoolId: 0,
      disProjectId: 0,
      disUserId: 0,
      // 允许查询最近X个月的数据
      queryMonth: "",
      pickerMinDate: null,
      pickerMaxDate: null,
      day31: 31 * 24 * 3600 * 1000,
      datePickLimit: true,
      pickerOptions: {
        onPick: ({ maxDate, minDate }) => {
          if (minDate && _this.pickerMinDate) {
            _this.pickerMinDate = null;
          } else if (minDate) {
            _this.pickerMinDate = minDate.getTime();
          }
        },
        disabledDate(time) {
          if (_this.pickerMinDate && _this.datePickLimit && !_this.esSearch) {
            return (
              time.getTime() > _this.pickerMinDate + _this.day31 ||
              time.getTime() < _this.pickerMinDate - _this.day31 ||
              validTime(time, _this.queryMonth)
            );
          }
          return validTime(time, _this.queryMonth);
        }
      },
      // 积分状态
      statusOptions: [
        { id: 1, name: "正常" },
        { id: 2, name: "已作废" },
        { id: 3, name: "异常已通过" },
        { id: 4, name: "异常已关闭" },
        { id: 5, name: "异常待处理" }
      ],
      isShow: false,
      searchNumber: 0,
      contentHeight: window.innerHeight - 158
    };
  },
  created() {
    _this = this;
    this.formData.cardNo = this.$route.query.cardno;
    this.initCreateTimeRange();
    this.getList();
    this.getOptions();
    this.getMemberCardConfigsAsync();
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "esSearch"]),
    channelsOptions() {
      return Object.keys(this.channels).map(m => {
        return {
          id: m,
          name: this.channels[m]
        };
      });
    },
    payTypeOptions() {
      return Object.keys(this.payType).map(m => {
        return {
          id: m,
          name: this.payType[m]
        };
      });
    }
  },
  methods: {
    inputHandle(val) {
      if (!this.esSearch) {
        if (val && val != "") {
          this.formData.createTime = null;
          this.filterFormData.createTime = null;
          this.datePickLimit = false;
        } else {
          this.initCreateTimeRange();
          this.formData.tradeTime = null;
          this.filterFormData.tradeTime = null;
          this.datePickLimit = true;
        }
      }
    },
    // 初始化开卡时间范围为31天
    initCreateTimeRange() {
      if (!this.esSearch) {
        const dayEnd = new Date(
          new Date(new Date().toLocaleDateString()).getTime() + 24 * 60 * 60 * 1000 - 1
        );
        const dayStart = new Date(
          new Date(new Date().toLocaleDateString()).setDate(dayEnd.getDate() - 31)
        );
        this.formData.createTime = [dayStart, dayEnd];
        this.filterFormData.createTime = [dayStart, dayEnd];
      } else {
        this.datePickLimit = false;
      }
    },
    // 高级筛选
    seniorHandle() {
      this.filterFormData = { ...this.formDataSource, ...this.formData };
      this.isShow = true;
    },
    handleClose() {
      this.isShow = false;
    },
    cancelHandle() {
      this.handleClose();
    },
    clearHandle() {
      this.searchNumber = 0;
      this.filterFormData = { ...formDataSource };
      this.formData = { ...formDataSource };
      this.initCreateTimeRange();
      this.searchTable();
    },
    calHandle() {
      const { filterFormData } = this,
        arr = ["tradeTime", "tradeTimeEnd", "createTime", "createTimeEnd"];

      let number = 0;
      let amountCount = 0;

      for (const prop in filterFormData) {
        if (
          filterFormData[prop] !== "" &&
          filterFormData[prop] !== undefined &&
          !arr.includes(prop)
        ) {
          if (prop == "shopIds") {
            if (filterFormData[prop].length > 0) {
              number++;
            }
          } else {
            number++;
            if (prop == "amountStart" || prop == "amountEnd") {
              amountCount++;
            }
          }
        }
      }
      if (amountCount == 2) {
        number--;
      }

      this.searchNumber = number;
    },
    createTimeHandle(res) {
      this.filterFormData.createTimeStart = (res && res[0]) || "";
      this.filterFormData.createTimeEnd = (res && res[1]) || "";
    },
    tradeTimeHandle(res) {
      this.filterFormData.tradeTimeStart = (res && res[0]) || "";
      this.filterFormData.tradeTimeEnd = (res && res[1]) || "";
    },
    // 高级查询
    confirmHandle() {
      this.$refs.filterform.validate(valid => {
        if (!valid) {
          return false;
        }

        this.filterFormData.tradeTimeStart =
          this.filterFormData.tradeTime && this.filterFormData.tradeTime[0]
            ? parseTime(this.filterFormData.tradeTime[0])
            : "";
        this.filterFormData.tradeTimeEnd =
          this.filterFormData.tradeTime && this.filterFormData.tradeTime[1]
            ? parseTime(this.filterFormData.tradeTime[1])
            : "";

        this.filterFormData.createTimeStart =
          this.filterFormData.createTime && this.filterFormData.createTime[0]
            ? parseTime(this.filterFormData.createTime[0])
            : "";
        this.filterFormData.createTimeEnd =
          this.filterFormData.createTime && this.filterFormData.createTime[1]
            ? parseTime(this.filterFormData.createTime[1])
            : "";

        this.handleClose();
        this.calHandle();

        this.total = 0;
        this.loading = true;
        this.tableData = [];
        this.prePageIndex = 1;
        this.pageIndex = 1;
        this.currentPage = 1;

        const { pageIndex, pageSize, currentPage, groupId, prePageIndex } = this,
          data = {
            ...this.filterFormData,
            pageIndex,
            pageSize,
            currentPage,
            prePageIndex,
            groupId,
            projectId: this.$store.getters.projectId
          };
        this.getList(data);
      });
    },
    // 查询会员卡等级配置列表
    async getMemberCardConfigsAsync() {
      if (this.cardLevelConfigList.length == 0) {
        const res = await getMemberCardConfigs({
          groupId: this.groupId,
          projectId: this.projectId
        });
        if (res.bizCode == 1) {
          this.cardLevelConfigList = res.data;
        } else {
          this.$message.error("会员等级加载失败");
        }
      }
    },
    updateMonth(month) {
      this.queryMonth = month;
    },
    dialoghandleClose() {
      this.dialogVisible = false;
    },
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
    showReturns(row) {
      if (row.realAmount == 0) {
        this.$message({
          showClose: true,
          message: "没有剩余可退金额了",
          type: "warning",
          duration: 2000
        });
        return;
      }

      getConsumeByConsBonusHistoryId({ consBonusHistoryId: row.id }).then(res => {
        if (res && res.bizCode == 1) {
          var env = "";
          if (location.hostname.indexOf("-t") > -1) {
            env = "-t";
          }
          if (location.hostname.indexOf("-p") > -1) {
            env = "-p";
          }

           window.location.href =
            `${process.env.VUE_APP_USERCENTER_DOMAIN}/Bonus/ReturnCommodityBonus/?mallID=${row.projectId}&tradeID=${res.data.refId}&groupID=${this.$route.query.groupID}`;
        }
      });
    },
    showDiscardDialog(visible) {
      this.discardDialogVisible = visible;
    },
    showDiscard(row) {
      this.consBonusHistoryId = row.id;
      this.disMemberPoolId = row.memberPoolId;
      this.disProjectId = row.projectId;
      this.disUserId = row.userId;
      this.discardDialogVisible = true;
    },
    getOptions() {
      getStoresList({
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.options = res.data;
          }
        })
        .catch(err => {});
    },
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.getList();
    },
    searchTable() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }
        this.table.data = [];
        this.pageIndex = 1;
        this.pageSize = 10;
        this.table.loading = true;
        this.getList();
      });
    },
    getList(submitdata) {
      this.table.loading = true;

      const searchData = this.searchNumber > 0 ? { ...this.filterFormData } : { ...this.formData };

      const tradeTimeStart =
        searchData.tradeTime && searchData.tradeTime[0] ? parseTime(searchData.tradeTime[0]) : "";
      const tradeTimeEnd =
        searchData.tradeTime && searchData.tradeTime[1] ? parseTime(searchData.tradeTime[1]) : "";

      const createTimeStart =
        searchData.createTime && searchData.createTime[0]
          ? parseTime(searchData.createTime[0])
          : "";
      const createTimeEnd =
        searchData.createTime && searchData.createTime[1]
          ? parseTime(searchData.createTime[1])
          : "";

      const defaultdata = {
        cardNo: searchData.cardNo,
        mobile: searchData.mobile,
        shopIds: searchData.shopIds,
        tradeTimeStart: tradeTimeStart,
        tradeTimeEnd: tradeTimeEnd,
        createTimeStart: createTimeStart,
        createTimeEnd: createTimeEnd,
        groupId: this.$store.getters.groupId,
        tradeSerialNo: searchData.tradeSerialNo,
        consBonusOrigin: searchData.consBonusOrigin,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        prePageIndex: this.pagePreIndex,
        projectId: this.$store.getters.projectId,
        cardTypeId: searchData.cardTypeId,
        amountStart: searchData.amountStart,
        amountEnd: searchData.amountEnd,
        payType: searchData.payType,
        status: searchData.status
      };

      submitdata = submitdata || defaultdata;

      getBonusLogList(submitdata)
        .then(res => {
          // console.log(res)
          this.table.loading = false;
          if (res && res.bizCode == 1) {
            this.pagePreIndex = this.pageIndex;
            this.table.data = res.data.list;
            this.table.total = res.data.totalCount;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.table.loading = false;
          this.table.data = [];
          this.table.total = 0;
        });

        if(searchData.cardNo || searchData.mobile || searchData.shopIds.length > 0 || (searchData.tradeTime && searchData.tradeTime.length === 2 && this.daysBetween(searchData.tradeTime[0], searchData.tradeTime[1]) <= 31)) {
          getConsBonusSum(submitdata)
            .then(res => {
              // console.log(res)
            if (res && res.bizCode == 1) {
              this.amountSum = res.data.amountSum;
              this.bonusSum = res.data.bonusSum;
              this.realAmountSum = res.data.realAmountSum;
              this.realBonusSum = res.data.realBonusSum;
              this.showConsBonusSumInfo = true;
            } else {
              this.amountSum = 0;
              this.bonusSum = 0;
              this.realAmountSum = 0;
              this.realBonusSum = 0;
              this.showConsBonusSumInfo = false;
            }
          })
          .catch(err => {
            // this.$message.error(res.msg);
          }); 
        } else {
          this.showConsBonusSumInfo = false;
        }
    },
    // 计算两个日期之间的天数差
    daysBetween(d1, d2){
        const oneDay = 24 * 60 * 60 * 1000; // hours*minutes*seconds*milliseconds
        const firstDate = new Date(d1);
        const secondDate = new Date(d2);
        return Math.round(Math.abs((firstDate - secondDate) / oneDay));
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: -1
        })
        .then(res => {
          if (res.type) {
            this.exportConsBonusHistorys(res.type);
          }
        });
    },
    async exportConsBonusHistorys(exportCount) {
      const searchData = this.searchNumber > 0 ? { ...this.filterFormData } : { ...this.formData };

      const bonusTimeStart =
        searchData.tradeTime && searchData.tradeTime[0] ? parseTime(searchData.tradeTime[0]) : "";
      const bonusTimeEnd =
        searchData.tradeTime && searchData.tradeTime[1] ? parseTime(searchData.tradeTime[1]) : "";
      const createTimeStart =
        searchData.createTime && searchData.createTime[0]
          ? parseTime(searchData.createTime[0])
          : "";
      const createTimeEnd =
        searchData.createTime && searchData.createTime[1]
          ? parseTime(searchData.createTime[1])
          : "";

      const submitdata = {
        cardNo: searchData.cardNo,
        mobile: searchData.mobile,
        shopIds: searchData.shopIds,
        cardTypeId: searchData.cardTypeId,
        tradeTimeStart: bonusTimeStart,
        tradeTimeEnd: bonusTimeEnd,
        createTimeStart: createTimeStart,
        createTimeEnd: createTimeEnd,
        tradeSerialNo: searchData.tradeSerialNo,
        consBonusOrigin: searchData.consBonusOrigin,
        groupId: this.$store.getters.groupId,
        pageIndex: this.pageIndex,
        pageSize: exportCount,
        prePageIndex: this.pagePreIndex,
        projectId: this.$store.getters.projectId,
        amountStart: searchData.amountStart,
        amountEnd: searchData.amountEnd,
        payType: searchData.payType,
        status: searchData.status
      };
      let res = await exportProjectConsBonusHistorys(submitdata),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          let that = this,
            { groupId, projectId } = this;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              that.$router.push({
                name: "exportProjectList",
                query: { orgId: groupId, projectId, appId: 5 }
              });
            })
            .catch(() => {});
        } else {
          this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
        }
      }else{
        this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
      }
    },
    consBonusOriginFilter(val) {
      if (!val) return "";
      return this.channels[val];
    },
    payTypeFilter(val) {
      if (!val) return "";
      return this.payType[val];
    }
  }
};
</script>

<style lang="scss" scoped>
.bonus-list-main {
  .memberpool-search-form {
    padding: 20px 20px 0;
  }
  .under-line {
    color: #409eff;
    text-decoration: underline;
  }
  .green {
    color: #67c23a;
  }
  .red {
    color: #f56c6c;
  }
  ::v-deep .el-dialog__footer {
    border-top: 1px solid #e4e7ed !important;
  }
}

.demo-drawer__content {
  height: 800px;
  overflow-y: scroll;
}
.demo-drawer__footer {
  text-align: right;
}
.demo-title {
  font-size: 18px;
  color: #444;
}

.wd-158 {
  width: 158px;
}
</style>
