<template>
  <div class="app-container">
    <!-- 容器 -->
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="发布时间">
              <el-date-picker
                v-model="searchData.DateTime"
                type="daterange"
                range-separator="至"
                style="width: 100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="奖品名称">
              <el-input v-model="searchData.PrizeName" placeholder="商品名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="奖品类型">
              <el-select v-model="searchData.PrizeType" clearable placeholder="请选择">
                <el-option :value="1" label="实物"></el-option>
                <el-option :value="2" v-if="isShowVPrize == true" label="虚拟商品"></el-option>
                <el-option :value="3" label="券"></el-option>
                <el-option :value="4" label="积分"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="操作人">
              <el-input v-model="searchData.Updator" placeholder="操作人账号"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.Name" placeholder="活动名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="状态">
              <el-select v-model="searchData.Status" clearable placeholder="请选择">
                <el-option :value="0" label="未发布"></el-option>
                <el-option :value="1" label="已发布"></el-option>
                <el-option :value="2" label="已下架"></el-option>
                <el-option :value="3" label="已完成"></el-option>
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
          v-if="checkPermission('Lipstic_Add')"
          type="primary"
          @click="addDialog"
          class="mg-b-10"
          icon="el-icon-plus"
          >新增口红机</el-button
        >
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <el-table-column prop="ID" label="活动ID" width="60"></el-table-column>
          <el-table-column prop="Name" label="活动名称" min-width="140"></el-table-column>
          <el-table-column
            prop="PublishTime"
            label="发布时间"
            width="140"
          ></el-table-column>
          <el-table-column prop="StartTime" label="活动时间" min-width="140">
            <template slot-scope="scope">
              <p>{{ scope.row.StartTime }}</p>
              <p>{{ scope.row.EndTime }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="PrizeType" label="奖品类型" min-width="140">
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
            width="80"
          ></el-table-column>
          <el-table-column
            prop="UsedChance"
            label="中奖人数"
            min-width="80"
          ></el-table-column>
          <el-table-column prop="Bonus" label="参与积分" width="80"></el-table-column>
          <el-table-column
            prop="IncoumeCount"
            label="总参与次数"
            min-width="100"
          ></el-table-column>
          <el-table-column
            prop="IncomeBonus"
            label="总消耗积分数"
            min-width="100"
          ></el-table-column>

          <el-table-column prop="Status" label="活动状态" min-width="80">
            <template slot-scope="scope">{{ convertStatus(scope.row.Status) }}</template>
          </el-table-column>
          <el-table-column prop="UpdateTime" label="最后操作时间" min-width="140">
            <template slot-scope="scope">{{ converTime(scope.row) }}</template>
          </el-table-column>
          <el-table-column prop="Updator" label="操作人" min-width="100">
            <template slot-scope="scope">{{ converUpdator(scope.row) }}</template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="200">
            <template slot-scope="scope">
              <el-button
                v-if="
                  (scope.row.Status == 0 || scope.row.Status == 2) &&
                  checkPermission('Lipstic_Publish')
                "
                @click="publishOp(scope.row.ID)"
                type="text"
                size="small"
                >【发布】</el-button
              >
              <el-button
                v-if="scope.row.Status == 1 && checkPermission('Lipstic_ShelfOff')"
                @click="shelfOffOp(scope.row.ID)"
                type="text"
                size="small"
                >【下架】</el-button
              >

              <el-button
                v-if="scope.row.Status == 2 && checkPermission('CloseLipstic')"
                @click="confirmCloseLipstic(scope.row.ID)"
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
                      v-if="scope.row.Status != 3 && checkPermission('Lipstic_Add')"
                      @click="updateOp(scope.row)"
                      type="text"
                      size="small"
                      >【编辑】</el-button
                    >
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status == 3"
                      @click="findDetail(scope.row.ID)"
                      type="text"
                      size="small"
                      >【详情】</el-button
                    >
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="
                        scope.row.Status != 3 && checkPermission('Lipstic_ChangeCount')
                      "
                      type="text"
                      size="small"
                      @click="showPrizeCount(scope.row)"
                      >【奖品数量】</el-button
                    >
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status == 2 || scope.row.Status == 3"
                      @click="showShelf(scope.row.ShelfOffReason)"
                      type="text"
                      size="small"
                      >【下架说明】</el-button
                    >
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status == 0 && checkPermission('DelLipstic')"
                      @click="confirmDelLipstic(scope.row.ID)"
                      type="text"
                      size="small"
                      >【删除】</el-button
                    >
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status != 0"
                      type="text"
                      size="small"
                      @click="getWinList(scope.row)"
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
        <el-dialog
          title="调整配额"
          :visible.sync="dialogPrizeCountVisible"
          style="width: 50%; margin: 0 auto"
        >
          <el-form :model="formData">
            <el-form-item label-width="100px" label="奖品数量">{{
              formData.PrizeCount
            }}</el-form-item>
            <el-form-item label-width="100px" label="中奖人数">{{
              formData.UsedChance
            }}</el-form-item>
            <el-form-item label="调整配额" label-width="100px">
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
import Pagination from "@/components/Pagination";
import {
  closeLipstic,
  delLipstic,
  addApi,
  getPageListApi,
  publishApi,
  updateApi,
  shelfOffApi,
  getByIDApi,
  changeCountApi,
} from "@/api/lottery/lipstick";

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
      searchData: { mallID: 10008 },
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
      dialogVisible1: false,
      dialogPrizeCountVisible: false,
    };
  },
  created() {
    this.getList();
  },
  mounted() {},
  methods: {
        clear() {
      this.searchData.DateTime = null;
      this.searchData.PrizeName = "";
      this.searchData.PrizeType = "";
      this.searchData.Name = "";
       this.searchData.Updator = "";
      this.searchData.Status = "";
      this.searchData = Object.assign({}, this.searchData);
    },
    showShelf(msg) {
      this.$alert(msg, "下架原因", {
        confirmButtonText: "确定",
        callback: (action) => {},
      });
    },
    async confirmDelLipstic(id) {
      this.$confirm("活动尚未发布，删除后该活动无法恢复，是否确认删除", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          this.delLipstic(id);
        })
        .catch(() => {});
    },
    async delLipstic(id) {
      debugger;
      let res = await delLipstic({ ID: id });
      if (res.m == 1) {
        this.$message.success("删除成功");
        this.getList();
      } else {
        this.$message.error(res.e);
      }
    },
    async confirmCloseLipstic(id) {
      this.$confirm("关闭后该活动状态变更为已完成，是否确认关闭", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          this.closeLipstic(id);
        })
        .catch(() => {});
    },
    async closeLipstic(id) {
      let res = await closeLipstic({ ID: id });
      if (res.m == 1) {
        this.$message.success("关闭成功");
        this.getList();
      } else {
        this.$message.error(res.e);
      }
    },
    async saveChangePrizeCount() {
      this.$confirm("若调整奖品数量，请避开活动高峰期，避免超发", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          changeCountApi(this.formData).then((res) => {
            if (res.m == 1) {
              this.dialogPrizeCountVisible = false;
              this.$message.success("调整成功");
              this.getList();
            } else {
              this.$message.error(res.e);
            }
          });
        })
        .catch(() => {});
    },
    async showPrizeCount(row) {
      this.dialogPrizeCountVisible = true;
      let res = await getByIDApi({ id: row.ID });
      this.formData = res.d;
    },
    convertStatus(status) {
      switch (status) {
        case 1:
          return "已发布";
          break;
        case 2:
          return "已下架";
          break;
        case 3:
          return "已完成";
          break;
        default:
          return "未发布";
          break;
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
    getWinList(row) {
      this.$router.push({
        name: "LipstickWinList",
        query: { lotteryID: row.ID, mallID: this.$route.query.mallID, lotteryType: 2 },
      });
    },
    //下架
    async shelfOffOp(id) {
      this.$prompt("填写下架原因:", "", {
        inputValidator: (value) => {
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
          var res = await shelfOffApi({ ID: id, ShelfOffReason: value });
          if (res.m == 1) {
            this.$message.success("下架成功");
            this.getList();
          } else {
            this.$message.error(res.e);
          }
        })
        .catch(async () => {});
    },
    updateOp(row) {
      if (row.Status == 1) {
        this.$confirm("该活动已发布, 请谨慎编辑", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
        })
          .then(() => {
            this.redirectAdd(row.ID);
          })
          .catch(() => {});
      } else {
        this.redirectAdd(row.ID);
      }
    },
    redirectAdd(id) {
      this.$router.push({
        name: "LipstickAdd",
        query: { id: id, mallID: this.$route.query.mallID },
      });
    },
    //详情
    findDetail(id) {
      this.$router.push({
        name: "LipstickAdd",
        query: { id: id, isDetail: "true", mallID: this.$route.query.mallID },
      });
    },
    async publishOp(id) {
      let res = await publishApi({ id: id });
      if (res.m == 1) {
        this.$message.success("发布成功");
      } else if (res.m == 2001) {
        this.$message.warning("活动开始时间已过，请编辑后再发布");
      } else {
        this.$message.error("发布失败");
      }
      this.getList();
    },
    rowSelected(e) {},
    test() {
      this.$refs.prizeRef.showDialog();
    },

    addDialog() {
      this.$router.push({
        name: "LipstickAdd",
        query: { mallID: this.$store.getters.mallInfo.MallID },
      });
    },
    convertPrizeType(state) {
      switch (state) {
        case 1:
          return "实物";
        case 2:
          return "虚拟商品";
        case 3:
          return "券";
        default:
          return "积分";
      }
    },

    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.CreateStartTime = this.searchData.DateTime[0];
        this.searchData.CreateEndTime = this.searchData.DateTime[1];
      } else {
        this.searchData.CreateStartTime = "";
        this.searchData.CreateEndTime = "";
      }
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getTableData(this.searchData);
    },
    async getTableData(data) {
      let res = await getPageListApi(data);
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
  },
};
</script>
<style scoped></style>
