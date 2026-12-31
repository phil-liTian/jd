<template>
  <div class="app-container">
    <div class="memberpool-list-main pg-box">
      <page-head name="异常用户审核"></page-head>
      <div class="pg-search-box">
        <el-form
          ref="form"
          class="memberpool-search-form search-form"
          size="large"
          v-model="formData"
          :rules="rules"
          :model="formData"
          label-width="170px"
        >
          <el-row>
            <!-- <el-col :span="8">
              <el-form-item label="会员卡号" prop="cardNo">
                <el-input v-model="formData.cardNo" maxlength="20" placeholder="请输入" clearable></el-input>
              </el-form-item>
            </el-col>-->
            <el-col :span="8">
              <el-form-item label="手机号" prop="mobile">
                <el-input
                  v-model="formData.mobile"
                  maxlength="30"
                  placeholder="请输入"
                  clearable
                ></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="处理状态" prop="processStatus">
                <el-select
                  v-model="formData.processStatus"
                  placeholder="请选择"
                  style="width: 100%"
                  clearable
                >
                  <el-option :value="1" label="待处理" />
                  <el-option :value="2" label="已处理" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="标记时间" prop="riskTime">
                <el-date-picker
                  style="width: 100%"
                  v-model="formData.riskTime"
                  clearable
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  @change="riskTimeHandle"
                  :default-time="['00:00:00', '23:59:59']"
                ></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item label prop>
                <el-button
                  round
                  size="small"
                  icon="el-icon-search"
                  @click="searchTable()"
                  >搜索</el-button
                >
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
      <!-- <div class="pg-operation-box">
        <el-button icon="el-icon-download" plain size="small" type="primary">导出</el-button>
      </div>-->
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table
            v-if="table.data && table.data.length"
            :data="table.data"
            ref="multipleTable"
            stripe
          >
            <el-table-column
              prop="projectName"
              label="项目名称"
            ></el-table-column>
            <el-table-column prop="mobile" label="手机号"></el-table-column>
            <el-table-column prop="riskTime" label="标记时间"></el-table-column>
            <el-table-column
              prop="riskReason"
              label="标记原因"
            ></el-table-column>
            <el-table-column prop="riskType" label="类型">
              <template slot-scope="{ row }">
                <span>{{ riskType[row.riskType] }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="processStatus" label="处理状态">
              <template slot-scope="{ row }">
                <span>{{ processStatus[row.processStatus] }}</span>
                <span v-if="row.processResult"
                  >({{ processResult[row.processResult] }})</span
                >
              </template>
            </el-table-column>
            <el-table-column prop="processor" label="处理人"></el-table-column>
            <el-table-column
              prop="processTime"
              label="处理时间"
            ></el-table-column>
            <el-table-column prop="processRemark" label="处理备注">
              <template slot-scope="{ row }">
                <el-tooltip
                  class="item"
                  effect="dark"
                  :content="row.processRemark"
                >
                  <span>{{
                    row.processRemark && row.processRemark.slice(0, 13) + "..."
                  }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="160">
              <template slot-scope="{ row }">
                <span
                  v-if="
                    checkPermission('RiskUserAudit') && row.processStatus != 2
                  "
                >
                  <el-button type="text" size="small" @click="dealHandle(row)"
                    >处理</el-button
                  >
                </span>
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length"></EmptyArea>
      </div>
      <div class="pg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="page.pageIndex"
          :limit.sync="page.pageSize"
          @pagination="pagination"
        />
      </div>
    </div>
    <el-dialog
      title="异常用户审核"
      :visible.sync="isShowDealDialog"
      @close = 'hideDealDialog'
      width="1000px"
      top="50px"
    >
      <div :style="{ height: maxHeight, overflow: 'scroll' }">
        <el-form
          ref="adjustform"
          label-width="130px"
          :rules="adjustrules"
          :model="currentUser"
        >
          <h4 class="mg-b-10">用户基础信息</h4>
          <!-- <el-form-item label="用户ID：">
            {{ currentUser.userId }}
            <span v-if="currentUser.blackWhite"
              >（{{ speciType[String(currentUser.blackWhite)] }}用户）</span
            >
            <el-link type="primary" class="mg-l-10" @click="viewUserHandle"
              >查看用户信息</el-link
            >
          </el-form-item> -->
          <el-form-item label="手机号："
            >{{ currentUser.mobile }}
            <span v-if="currentUser.blackWhite"
              >（{{ speciType[String(currentUser.blackWhite)] }}用户）</span
            >
            <el-link type="primary" class="mg-l-10" @click="viewUserHandle"
              >查看用户信息</el-link
            >
          </el-form-item>
          <el-form-item label="姓名：">{{ currentUser.userName }}</el-form-item>

          <h4 class="mg-b-20">当前异常信息及相关行为信息</h4>
          <el-form-item label="发生项目：">{{currentUser.projectName}}</el-form-item>
          <el-form-item label="类型：">{{
            riskType[currentUser.riskType]
          }}</el-form-item>
          <el-form-item label="异常原因：">{{currentUser.riskReason}}</el-form-item>
          <el-form-item label="标记时间：">{{currentUser.riskTime}}</el-form-item>
          <el-form-item prop="smsCode" style="margin-left:-80px">
            <el-table stripe :data="riskConsumeList">
              <el-table-column
                prop="tradeTime"
                label="消费时间"
                min-width="100"
              ></el-table-column>
              <el-table-column
                prop="shopName"
                label="消费商户"
              ></el-table-column>
              <el-table-column prop="amount" label="消费金额">
              </el-table-column>
              <el-table-column prop="bonus" label="获得积分"></el-table-column>
            </el-table>
          </el-form-item>
          <h4 class="mg-b-20">累计未处理异常信息及相关行为信息（含当前）<span class="stit">注：单条异常信息如累计多条行为信息，则列表中仅展示触发时的行为数据，如需查看全部，可单独前往处理该条异常记录</span></h4>
          <el-tabs v-model="activeName" @tab-click="handleClick" style="margin-left: 50px;margin-bottom:10px;">
            <el-tab-pane label="本项目" name="first">
              <el-form-item prop="smsCode" style="margin-left:-150px">
                <el-table stripe :data="tabledialog.data">
                  <el-table-column prop="projectName" label="项目名称" min-width="100" width="150px"></el-table-column>
                  <el-table-column prop="riskType" label="类型" width="150px">
                    <template slot-scope="{ row }">
                      <span>{{ riskType[row.riskType] }}</span>
                    </template>
                  </el-table-column>
                  <el-table-column prop="riskReason" label="异常原因" width="150px"></el-table-column>
                  <el-table-column prop="riskTime" label="标记时间" width="150px"></el-table-column>
                  <el-table-column prop="ConsumeshopName" label="消费商户" width="150px"></el-table-column>
                  <el-table-column prop="Consumeamount" label="消费金额"></el-table-column>
                  <el-table-column prop="Consumebonus" label="获得积分"></el-table-column>
                  <el-table-column prop="ConsumetradeTime" label="消费时间" width="150px"></el-table-column>
                </el-table>
              </el-form-item>
              <div class="pg-pagination-box">
                <pagination
                  v-show="tabledialog.total > 0"
                  :total="tabledialog.total"
                  :page.sync="pagedialog.pageIndex"
                  :limit.sync="pagedialog.pageSize"
                  @pagination="paginationdialog"
                />
              </div>
            </el-tab-pane>
            <el-tab-pane label="非本项目" name="second">
              <el-form-item prop="smsCode" style="margin-left:-150px">
                <el-table stripe :data="tabledialog.data">
                  <el-table-column prop="projectName" label="项目名称" min-width="100"></el-table-column>
                  <el-table-column prop="riskType" label="类型">
                    <template slot-scope="{ row }">
                      <span>{{ riskType[row.riskType] }}</span>
                    </template>
                  </el-table-column>
                  <el-table-column prop="riskReason" label="异常原因"></el-table-column>
                  <el-table-column prop="riskTime" label="标记时间"></el-table-column>
                  <el-table-column prop="ConsumeshopName" label="消费商户"></el-table-column>
                  <el-table-column prop="Consumeamount" label="消费金额"></el-table-column>
                  <el-table-column prop="Consumebonus" label="获得积分"></el-table-column>
                  <el-table-column prop="ConsumetradeTime" label="消费时间"></el-table-column>
                </el-table>
              </el-form-item>
              <div class="pg-pagination-box">
                <pagination
                  v-show="tabledialog.total > 0"
                  :total="tabledialog.total"
                  :page.sync="pagedialog.pageIndex"
                  :limit.sync="pagedialog.pageSize"
                  @pagination="paginationdialog"
                />
              </div>
            </el-tab-pane>
          </el-tabs>
          
          <el-form-item label="审核处理：" prop="auditType">
            <el-radio-group v-model="currentUser.auditType">
              <el-radio :label="1">仅处理当前记录</el-radio>
              <el-radio :label="3">批量处理本项目</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="会员处理：" prop="processResult">
            <el-radio-group v-model="currentUser.processResult">
              <el-radio :label="3">移入黑名单</el-radio>
              <el-radio :label="2">移入白名单</el-radio>
              <el-radio :label="1">暂不处理该会员</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="生效时间：" prop="time" v-if="currentUser.processResult != 1">
            <el-date-picker
              v-model="currentUser.time"
              value-format="yyyy-MM-dd HH:mm:ss"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              :default-time="['00:00:00', '23:59:59']"
              @change="formatTime"
              :picker-options="pickerOptions"
              @focus="handleDatePickerFocus"
            ></el-date-picker>
          </el-form-item>
          <el-form-item label="子规则ID：" prop="ruleIds" v-if="currentUser.processResult == 3">
            <el-select
              v-model="currentUser.ruleIds"
              multiple
              placeholder="请选择"
              style="width:400px"
            >
              <el-option
                v-for="item in options"
                :key="item.value"
                :label="`${item.value} ${item.label}`"
                :value="item.value"
              ></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="处理备注：" class="mg-t-20">
            <el-input
              type="textarea"
              v-model.trim="currentUser.processRemark"
              placeholder="请输入备注"
              maxlength="150"
              rows="5"
              class="wd-500"
            ></el-input>
          </el-form-item>
        </el-form>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="hideDealDialog" size="medium"
          >取 消</el-button
        >
        <el-button type="primary" @click="confirmDealHandle" size="medium"
          >确 定</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { parseTime } from "@/utils/index";
import { validateMobileGj } from "@/utils/validate";
import {
  processStatus,
  riskType,
  processResult,
  speciType,
} from "@/utils/enum";
import {getriskblacklist} from "@/api/riskblack";
import {
  getRiskUserAudit,
  getUserSimple,
  delRiskUserAudit,
} from "@/api/group/index";
import config from "@/utils/config";

export default {
  name: "abUserList",
  components: {
    Pagination,
  },
  data() {
    return {
      formData: {
        mobile: "",
      },
      rules: {
        mobile: [
          { required: false, message: "请输入手机号", trigger: "foucus" },
        ],
      },
      adjustrules: {
        auditType: [
          { required: true, message: "请选择审核处理方式", trigger: "blur" },
        ],
        processResult: [
          { required: true, message: "请选择处理方式", trigger: "blur" },
        ],
      },
      table: {
        loading: true,
        data: [],
        total: 0,
      },
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10,
      },
      tabledialog: {
        loading: true,
        data: [],
        total: 0,
      },
      pagedialog: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10,
      },
      currentUser: {
        time: [], 
      },
      riskConsumeList: [],
      isShowDealDialog: false,
      adjustForm: {},
      riskType,
      speciType,
      processStatus,
      processResult,
      activeName:'first',
      pickerOptions: {
        disabledDate: function(time) {
          // 默认情况下，禁用早于当前时间的日期
          const now = new Date();
          
          // 否则，只禁用早于当前时间的日期
          return time.getTime() < now.getTime();
        },
        shortcuts: [
          {
            text: '今天',
            onClick(picker) {
              const now = new Date();
              const end = new Date();
              end.setHours(23, 59, 59);
              picker.$emit('pick', [now, end]);
            }
          },
          {
            text: '未来一周',
            onClick(picker) {
              const now = new Date();
              const end = new Date();
              end.setTime(end.getTime() + 3600 * 1000 * 24 * 7);
              picker.$emit('pick', [now, end]);
            }
          },
          {
            text: '未来一个月',
            onClick(picker) {
              const now = new Date();
              const end = new Date();
              end.setTime(end.getTime() + 3600 * 1000 * 24 * 30);
              picker.$emit('pick', [now, end]);
            }
          }
        ]
      },
      currentDateTime: new Date(),
    };
  },
  created() {
    this.getList(1);
    this.getsubrules();
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "env"]),
    maxHeight() {
      let h =
        document.body.clientHeight || document.documentElement.clientHeight;
      return `${h * 0.7}px`;
    },
  },
  methods: {
    getsubrules() {
      getriskblacklist({
        groupId: this.$store.getters.groupId,
        projectId:this.$store.getters.projectId,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            this.options = res.data.map((m) => {
              return {
                label: m.ruleName,
                value: m.ruleId,
              };
            });
          }
        })
        .catch((err) => {});
    },

    riskTimeHandle(arr) {
      arr = arr ? arr : [];
      let riskTimeStart = arr[0]
        ? parseTime(arr[0], "{y}-{m}-{d} {h}:{i}:{s}")
        : "";
      let riskTimeEnd = arr[1]
        ? parseTime(arr[1], "{y}-{m}-{d} {h}:{i}:{s}")
        : "";
      this.formData = { ...this.formData, riskTimeStart, riskTimeEnd };
    },

    updateCurrentDateTime() {
      this.currentDateTime = new Date();
    },

    handleDatePickerFocus() {
      // 更新当前时间，确保使用最新的时间作为限制
      this.updateCurrentDateTime();
      
      // 动态更新 pickerOptions
      this.pickerOptions = {
        ...this.pickerOptions,
        disabledDate: (time) => {
          return time.getTime() < this.currentDateTime.getTime();
        }
      };
    },

    // 修改原有的 formatTime 方法
    formatTime(val) {
      if (val && val.length === 2) {
        const now = new Date();
        let startTime = new Date(val[0]);
        let endTime = new Date(val[1]);
        
        // 如果开始时间早于当前时间，则设置为当前时间
        if (startTime < now) {
          startTime = now;
        }
        
        // 如果结束时间早于开始时间，则调整结束时间
        if (endTime < startTime) {
          endTime = new Date(startTime.getTime());
          endTime.setHours(23, 59, 59);
        }
        
        this.currentUser.startTime = this.formatDateTime(startTime);
        this.currentUser.endTime = this.formatDateTime(endTime);
        this.currentUser.time = [this.currentUser.startTime, this.currentUser.endTime];
      } else {
        // 如果没有输入值，则设置为空
        this.currentUser.startTime = '';
        this.currentUser.endTime = '';
        this.currentUser.time = [];
      }
    },
    
    // 添加辅助方法
    formatDateTime(date) {
      const year = date.getFullYear();
      const month = (date.getMonth() + 1).toString().padStart(2, '0');
      const day = date.getDate().toString().padStart(2, '0');
      const hours = date.getHours().toString().padStart(2, '0');
      const minutes = date.getMinutes().toString().padStart(2, '0');
      const seconds = date.getSeconds().toString().padStart(2, '0');
      
      return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`;
    },
    
    viewUserHandle() {
      let { currentUser } = this,
        { host } = window.MallcooApi;

      //3.0 saas 用户详情跳到user.mp的详情页
      //host = `https://user.mp${this.env === "test" ? "-t" : ""}.mallcoo.cn`;
      host = `${config.mpBase}`;
      let url = `${host}/Member/UserInfoDetail?mobile=${encodeURIComponent(encodeURIComponent(currentUser.mobile))}&mallID=${currentUser.projectId}&groupID=5`;

      window.open(url, "_blank");

      // let { groupId, projectId, env, currentUser, version } = this,
      //   { host, memberDetailUrl } = window.MallcooApi;
      // host = host
      //   ? host
      //   : `//mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/a/crm3`;
      // let url = `${host}/user/detail?userId=${currentUser.userId}&orgId=${groupId}&projectId=${currentUser.projectId}`;

      // window.open(url, "_blank");
    },
    //处理
    dealHandle(user) {
      this.currentUser = user;
      this.adjustForm = {};
      let { mobile, riskConsumeList } = user,
        { groupId, projectId } = this;
      this.riskConsumeList = riskConsumeList || [];
      //获取用户信息
      getUserSimple({ groupId, projectId, mobile }).then((res) => {
        let { userName, memberId, blackWhite } = res.data || {};
        this.currentUser.userName = userName;
        this.currentUser.memberId = memberId;
        this.currentUser.blackWhite = blackWhite;
        this.currentUser.projectId = projectId;
        this.currentUser.mobile = mobile;
        this.isShowDealDialog = true;
        this.pagedialog.pageIndex = 1;
        // 在弹框打开后立即调用 getList(2)
        this.getList(2);
      });
    },
    confirmDealHandle() {
      this.$refs.adjustform.validate((bool) => {
        if (!bool) {
          return;
        }
        let { id } = this.currentUser;
        let data = { ...this.currentUser, id };
        // 如果处理结果不是"暂不处理该会员"，且没有设置时间，则清空时间
        if (this.currentUser.processResult !== 1 && (!this.currentUser.time || this.currentUser.time.length === 0)) {
          data.startTime = '';
          data.endTime = '';
        } else {
          // 确保 startTime 和 endTime 被正确设置
          data.startTime = this.currentUser.startTime;
          data.endTime = this.currentUser.endTime;
        }

        console.log('data', data);
        delRiskUserAudit(data).then((res) => {
          let { bizCode, msg } = res;

          if (bizCode == 1) {
            this.$message({
              message: "处理成功",
              duration: 1500,
              type: "success",
              onClose: () => {
                this.isShowDealDialog = false;
                this.currentUser = {};
                this.getList(1);
              },
            });
          } else {
            this.$message({
              message: msg,
              type: "warning",
            });
          }
        });
      });
    },
    hideDealDialog(){
      this.isShowDealDialog = false;
      this.currentUser = {};
    },
    pagination(val) {
      this.page.pageSize = val.limit;
      this.page.pageIndex = val.page;
      this.getList(1);
    },

    paginationdialog(val) {
      this.pagedialog.pageSize = val.limit;
      this.pagedialog.pageIndex = val.page;
      this.getList(2);
    },
    searchTable() {
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return;
        }
        this.table.data = [];
        this.page.pageIndex = 1;
        this.page.pageSize = 10;
        this.getList(1);
      });
    },
    getList(num) {
      let { formData, page, groupId, projectId, pagedialog, currentUser, activeName } = this;
      let data = {};
      if (num == 1) {
        if(currentUser.userId){
          data = {
            ...formData,
            userId: currentUser.userId,
            ...page,
            groupId,
            projectId,
          };
        } else {
          data = {
            ...formData,
            mobile: formData.mobile,
            ...page,
            groupId,
            projectId,
          };
        }
      } else {
        if(currentUser.userId){
          data = {
            ...formData,
            userId: currentUser.userId,
            processStatus:currentUser.processStatus,
            ...pagedialog,
            groupId,
            projectId: activeName === 'first' ? projectId : null,
            notProjectId: activeName === 'second' ? projectId : null,
          };
        } else {
          data = {
            ...formData,
            mobile: formData.mobile,
            processStatus:currentUser.processStatus,
            ...pagedialog,
            groupId,
            projectId: activeName === 'first' ? projectId : null,
            notProjectId: activeName === 'second' ? projectId : null,
          };
        }
      }
      this.table.loading = true;
      getRiskUserAudit(data)
        .then((res) => {
          this.table.loading = false;
          if (res && res.bizCode == 1) {
            this.page.pagePreIndex = this.page.pageIndex;
            this.pagedialog.pagePreIndex = this.pagedialog.pageIndex;
            res.data.list.forEach((item) => {
              //取调整表格里的riskConsumeList第一条数据的3个字段
              if (item.riskConsumeList && item.riskConsumeList.length > 0) {
                item.ConsumeshopName = item.riskConsumeList[0].shopName || '';
                item.Consumebonus = item.riskConsumeList[0].bonus || '';
                item.Consumeamount = item.riskConsumeList[0].amount || '';
                item.ConsumetradeTime = item.riskConsumeList[0].tradeTime || '';
              } else {
                item.ConsumeshopName = '';
                item.Consumebonus = '';
                item.Consumeamount = '';
                item.ConsumetradeTime = ''
              }
            });
            if (num === 1) {
              this.table.data = res.data.list;
              this.table.total = res.data.totalCount;
            } else {
              this.tabledialog.data = res.data.list;
              this.tabledialog.total = res.data.totalCount;
            }
            console.log('tabledialog data:', this.tabledialog.data); // 添加日志
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {
          this.table.loading = false;
          if (num === 1) {
            this.table.data = [];
            this.table.total = 0;
          } else {
            this.tabledialog.data = [];
            this.tabledialog.total = 0;
          }
          console.error('Error in getList:', err); // 添加错误日志
        });
    },

    //弹框中的tab切
    handleClick(tab) {
      this.activeName = tab.name;
      this.pagedialog.pageIndex = 1;
      this.getList(2);
    },
  },
};
</script>

<style lang="scss" scoped>
.add-notice {
  color: #f56c6c;
}
.add-form {
  .add-info {
    border-radius: 2px;
    padding: 10px;
    border: 1px solid #dcdfe6;
    background: #f5f5f5;
  }
}

.type-line {
  margin-bottom: 10px;
  .type-tip {
    line-height: normal;
    color: #999;
  }
}
.mg-b-20{
  margin-bottom:20px;
}

.stit{
  color:#999;font-size:12px;
}
</style>