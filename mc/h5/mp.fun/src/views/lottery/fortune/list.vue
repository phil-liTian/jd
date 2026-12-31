<template>
  <div class="app-container">
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="发布时间">
              <el-date-picker
                v-model="searchData.ShelfOnTime"
                type="daterange"
                range-separator="至"
                style="width: 100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.Name" placeholder="抽奖名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="截止时间">
              <el-date-picker
                v-model="searchData.FortuneEndTime"
                type="daterange"
                range-separator="至"
                style="width: 100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="活动状态">
              <el-select
                v-model="searchData.ShelfStatus"
                style="width: 100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="-1" label="草稿"></el-option>
                <el-option :value="0" label="下架"></el-option>
                <el-option :value="1" label="上架"></el-option>
                <el-option :value="2" label="已完成"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="开奖状态">
              <el-select
                v-model="searchData.status"
                style="width: 100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="1" label="未开奖"></el-option>
                <el-option :value="2" label="已开奖"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="操作人">
              <el-input v-model="searchData.Updator" placeholder="操作人账号"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="奖品类型">
              <el-select
                v-model="searchData.PrizeType"
                style="width: 100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="1" label="实物"></el-option>
                <el-option :value="2" v-if="isShowVPrize == true" label="虚拟商品"></el-option>
                <el-option :value="3" label="券"></el-option>
                <el-option :value="4" label="积分"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search"
            >搜索</el-button
          >
          <el-button type="primary" @click="clear" icon="el-icon-clear">重置</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-button
          v-if="checkPermission('EditFortune')"
          @click="addDialog(0)"
          class="table-top-btn mg-b-10"
          icon="el-icon-plus"
          type="primary"
          >新增抽奖</el-button
        >
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <el-table-column label="活动ID" width="60" prop="ID">
            <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
          </el-table-column>
          <el-table-column prop="Name" label="活动名称" min-width="140"></el-table-column>
          <el-table-column
            prop="ShelfOnTime"
            label="发布时间"
            width="140"
          ></el-table-column>
          <el-table-column prop="ConditionType" label="活动时间" min-width="140">
            <template slot-scope="scope">
              <p>{{ scope.row.StartTime }}</p>
              <p>{{ scope.row.EndTime }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="PrizeType" label="奖品类型" min-width="80">
            <template slot-scope="scope">{{
              convertPrizeType(scope.row.PrizeType)
            }}</template>
          </el-table-column>
          <el-table-column
            prop="PrizeName"
            label="奖品名称"
            min-width="80"
          ></el-table-column>
          <el-table-column
            prop="PrizeCount"
            label="奖品数量"
            min-width="100"
          ></el-table-column>
          <el-table-column
            prop="WinCount"
            label="中奖人数"
            min-width="100"
          ></el-table-column>
          <el-table-column
            prop="LimitCount"
            label="截止人数"
            min-width="80"
          ></el-table-column>
          <el-table-column prop="ConditionType" label="开奖条件" min-width="140">
            <template slot-scope="scope">{{
              convertConditionType(scope.row.ConditionType)
            }}</template>
          </el-table-column>
          <el-table-column prop="Bonus" label="参与积分" min-width="80"></el-table-column>
          <el-table-column prop="Status" label="开奖状态" min-width="100">
            <template slot-scope="scope">{{ convertStatus(scope.row.Status) }}</template>
          </el-table-column>
          <el-table-column prop="ShelfStatus" label="活动状态" width="80">
            <template slot-scope="scope">{{
              convertShelfStatus(scope.row.ShelfStatus)
            }}</template>
          </el-table-column>
          <el-table-column
            prop="CurrentCount"
            label="参与人数"
            min-width="100"
          ></el-table-column>
          <el-table-column prop="UpdateTime" label="最后操作时间" min-width="140">
            <template slot-scope="scope">{{ converTime(scope.row) }}</template>
          </el-table-column>

          <el-table-column prop="Updator" label="操作人" min-width="100">
            <template slot-scope="scope">{{ converUpdator(scope.row) }}</template>
          </el-table-column>

          <el-table-column fixed="right" label="操作" min-width="160">
            <template slot-scope="scope">
              <el-button
                v-if="scope.row.ShelfStatus == 1 && checkPermission('EditShelf')"
                @click="changeShelfOff(scope.row.ID)"
                type="text"
                size="small"
                >【下架】</el-button
              >
              <el-button
                v-if="
                  scope.row.ShelfStatus == -1 &&
                  scope.row.Status == 1 &&
                  checkPermission('EditShelf')
                "
                @click="changeShelfOn(scope.row.ID)"
                type="text"
                size="small"
                >【上架】</el-button
              >
              <el-button
                v-if="scope.row.ShelfStatus == 0 && checkPermission('CloseFortune')"
                @click="confirmCloseFortune(scope.row.ID)"
                type="text"
                size="small"
                >【关闭】</el-button
              >

              <el-dropdown>
                <span class="el-dropdown-link">
                  操作
                  <i class="el-icon-arrow-down el-icon--right"></i>
                </span>
                <el-dropdown-menu slot="dropdown">
                  <el-dropdown-item>
                    <el-button
                      v-if="
                        scope.row.ShelfStatus != 0 &&
                        scope.row.ShelfStatus != 2 &&
                        scope.row.Status == 1 &&
                        checkPermission('EditFortune')
                      "
                      @click="addDialog(scope.row.ID)"
                      type="text"
                      size="small"
                      >【编辑】</el-button
                    >
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="
                        !(
                          scope.row.ShelfStatus != 0 &&
                          scope.row.ShelfStatus != 2 &&
                          scope.row.Status == 1
                        )
                      "
                      @click="findDetail(scope.row.ID)"
                      type="text"
                      size="small"
                      >【详情】</el-button
                    >
                  </el-dropdown-item>
                  <!-- <el-dropdown-item>
                    <el-button
                      v-if="
                        scope.row.ShelfStatus != 0 &&
                        scope.row.ShelfStatus != 2 &&
                        scope.row.Status == 1 &&
                        checkPermission('AdjustLimitCount')
                      "
                      @click="changeLimitCount(scope.row)"
                      type="text"
                      size="small"
                      >【截止人数】</el-button
                    >
                  </el-dropdown-item> -->
                  <el-dropdown-item>
                    <el-button
                      v-if="
                        scope.row.ShelfStatus != 0 &&
                        scope.row.ShelfStatus != 2 &&
                        scope.row.Status == 1 &&
                        checkPermission('AdjustPrizeCount')
                      "
                      @click="changePrizeCount(scope.row)"
                      type="text"
                      size="small"
                      >【奖品数量】</el-button
                    >
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.ShelfStatus == 0 || scope.row.ShelfStatus == 2"
                      @click="showShelf(scope.row.ShelfOffReason)"
                      type="text"
                      size="small"
                      >【下架说明】</el-button
                    >
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="
                        scope.row.ShelfStatus == -1 &&
                        scope.row.Status == 1 &&
                        checkPermission('DelFortune')
                      "
                      @click="confirmDelFortune(scope.row.ID)"
                      type="text"
                      size="small"
                      >【删除】</el-button
                    >
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status == 2"
                      @click="findWinrecord(scope.row.ID)"
                      type="text"
                      size="small"
                      >【中奖记录】</el-button
                    >
                  </el-dropdown-item>
                </el-dropdown-menu>
              </el-dropdown>
            </template>
          </el-table-column>
        </el-table>

        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
      <div>
        <el-dialog
          title="调整人数上限"
          :visible.sync="dialogLimitCountVisible"
          style="width: 50%; margin: 0 auto"
        >
          <el-form :model="formData">
            <el-form-item label="当前人数上限">{{ formData.LimitCount }}</el-form-item>
            <el-form-item label="调整人数" label-width="100px">
              <el-input-number v-model="formData.ChangeCount"></el-input-number>
            </el-form-item>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button @click="dialogLimitCountVisible = false">取 消</el-button>
            <el-button type="primary" @click="saveChangeLimitCount">确 定</el-button>
          </div>
        </el-dialog>

        <el-dialog
          title="调整奖品数量"
          :visible.sync="dialogPrizeCountVisible"
          style="width: 50%; margin: 0 auto"
        >
          <el-form :model="formData">
            <el-form-item label="当前奖品数量">{{ formData.PrizeCount }}</el-form-item>
            <el-form-item label="调整数量" label-width="100px">
              <el-input-number v-model="formData.ChangeCount"></el-input-number>
            </el-form-item>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button @click="dialogPrizeCountVisible = false">取 消</el-button>
            <el-button type="primary" @click="saveChangePrizeCount">确 定</el-button>
          </div>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  addFortune,
  editFortune,
  delFortune,
  updateShelfStatus,
  getPageList,
  adjustLimitCount,
  adjustPrizeCount,
  closeFortune,
} from "@/api/lottery/fortune";

export default {
  components: { Pagination },
  props:{
    isShowVPrize: {
      type: Boolean,
      default: process.env.VUE_APP_ISSHOW_VPRIZE=='1',
    },    
  },
  data() {
    return {
      searchData: { MallID: this.$route.query.mallID },
      dialogVisible3: false,
      detailVisible: false,
      dialogLimitCountVisible: false,
      dialogPrizeCountVisible: false,
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        Content: [{ required: true, message: "请输入内容", trigger: "blur" }],
      },
      dialogVisible: false,
    };
  },
  created() {
    this.getList();
  },
  mounted() {},
  methods: {
    clear() {
      this.searchData.ShelfOnTime = null;
      this.searchData.Name = "";
      this.searchData.FortuneEndTime = null;
      this.searchData.ShelfStatus = "";
       this.searchData.Updator = "";
      this.searchData.PrizeType = "";
      this.searchData.Status = "";
      this.searchData = Object.assign({}, this.searchData);
    },
    showShelf(msg) {
      this.$alert(msg, "下架原因", {
        confirmButtonText: "确定",
        callback: (action) => {},
      });
    },
    convertPrizeType(type) {
      switch (type) {
        case 1:
          return "实物";
        case 2:
          return "虚拟商品";
        case 3:
          return "券";
        case 4:
          return "积分";
        default:
          break;
      }
    },
    async saveChangeLimitCount() {
      let res = await adjustLimitCount(this.formData);
      if (res.m == 1) {
        this.$message.success("更新成功");
        this.dialogLimitCountVisible = false;
        this.getList();
      } else {
        this.$message.error(res.e);
      }
    },
    async saveChangePrizeCount() {
      let res = await adjustPrizeCount(this.formData);
      if (res.m == 1) {
        this.$message.success("更新成功");
        this.dialogPrizeCountVisible = false;
        this.getList();
      } else {
        this.$message.error(res.e);
      }
    },
    async confirmDelFortune(id) {
      this.$confirm("活动尚未发布，删除后该活动无法恢复，是否确认删除", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          this.delFortune(id);
        })
        .catch(() => {});
    },
    async delFortune(id) {
      let res = await delFortune({ ID: id });
      if (res.m == 1) {
        this.$message.success("删除成功");
        this.getList();
      } else {
        this.$message.error(res.e);
      }
    },
    async confirmCloseFortune(id) {
      this.$confirm("关闭后该活动状态变更为已完成，是否确认关闭", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          this.closeFortune(id);
        })
        .catch(() => {});
    },
    async closeFortune(id) {
      let res = await closeFortune({ ID: id });
      if (res.m == 1) {
        this.$message.success("关闭成功");
        this.getList();
      } else {
        this.$message.error(res.e);
      }
    },

    changeLimitCount(row) {
      this.formData = _.cloneDeep(row);
      this.dialogLimitCountVisible = true;
    },
    changePrizeCount(row) {
      this.formData = _.cloneDeep(row);
      this.dialogPrizeCountVisible = true;
    },

    handleClose() {
      this.dialogVisible = false;
    },
    //新增抽奖活动
    addDialog(id) {
      this.dialogVisible = true;
      this.$router.push({
        name: "fortuneAdd",
        query: { id: id, mallID: this.$route.query.mallID },
      });
    },
    //详情
    findDetail(id) {
      this.dialogVisible = true;
      this.$router.push({
        name: "fortuneAdd",
        query: { id: id, isDetail: "true", mallID: this.$route.query.mallID },
      });
    },
    //查看中奖信息
    findWinrecord(id) {
      this.dialogVisible = true;
      this.$router.push({
        name: "winrecordManage",
        query: { lotteryID: id, mallID: this.$route.query.mallID, lotteryType: 1 },
      });
    },
    //下架
    async changeShelfOff(id) {
      this.$prompt("填写下架原因:", "", {
        inputValidator: (value) => {
          // 点击按钮时，对文本框里面的值进行验证
          if (!value) {
            return "输入不能为空";
          }
          if (value.length > 20) {
            return "限制20个字符";
          }
        },
        confirmButtonText: "递交",
        inputErrorMessage: "下架原因必填",
        inputPlaceholder: "下架原因（必填）",
      })
        .then(async ({ value }) => {
          var res = await updateShelfStatus({
            ID: id,
            ShelfStatus: 0,
            ShelfOffReason: value,
          });
          if (res.m == 1) {
            this.$message.success("下架成功");
            this.getList();
          } else {
            this.$message.error(res.e);
          }
        })
        .catch(async () => {});
    },
    async changeShelfOn(id) {
      let res = await updateShelfStatus({ id: id, ShelfStatus: 1 });
      if (res.m == 1) {
        this.$message.success("上架成功");
        this.getList();
      } else {
        this.$message.error("上架失败");
      }
    },

    convertShelfStatus(state) {
      switch (state) {
        case -1:
          return "草稿";
        case 0:
          return "下架";
        case 1:
          return "上架";
        case 2:
          return "已完成";
      }
    },
    convertConditionType(state) {
      switch (state) {
        case 1:
          return "只判断人数";
        case 2:
          return "只判断时间";
        case 3:
          return "任一条件满足";
      }
    },
    convertStatus(state) {
      switch (state) {
        case 0:
          return "未开始";
        case 1:
          return "未开奖";
        case 2:
          return "已开奖";
      }
    },
    converTime(data) {
      if (data.UpdateTime) {
        return data.UpdateTime;
      } else {
        return data.CreateTime;
      }
    },
    converUpdator(data) {
      if (data.Updator) {
        return data.Updator;
      } else {
        return data.Creator;
      }
    },
    btnSure() {
      this.$refs.categoryForm.validate((valid) => {
        if (valid) {
          if (this.formData.ID > 0) this.edit();
          else this.add();
          this.getList();
        } else {
          return false;
        }
      });
    },

    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    async getList() {
      if (this.searchData.ShelfOnTime) {
        this.searchData.shelfOnStartTime = this.searchData.ShelfOnTime[0];
        this.searchData.shelfOnEndTime = this.searchData.ShelfOnTime[1];
      } else {
        this.searchData.shelfOnStartTime = null;
        this.searchData.shelfOnEndTime = null;
      }
      if (this.searchData.FortuneEndTime) {
        this.searchData.cutOffStartTime = this.searchData.FortuneEndTime[0];
        this.searchData.cutOffEndTime = this.searchData.FortuneEndTime[1];
      } else {
        this.searchData.cutOffStartTime = null;
        this.searchData.cutOffEndTime = null;
      }
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await getPageList(this.searchData);
      if (res.d) {
        this.table.pageData = res.d.DataList;
        this.table.total = res.d.TotalCount;
      } else {
        this.table.pageData = [];
        this.table.total = 0;
      }

      this.table.listLoading = false;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    handleClose3(e) {
      this.$refs["categoryForm"].resetFields();
      this.dialogVisible3 = false;
    },
  },
};
</script>
<style scoped></style>
