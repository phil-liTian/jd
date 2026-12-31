<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" label-width="140px">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="中奖时间">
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
                  <el-input
                    v-model="searchData.Name"
                    placeholder="奖品名称"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.Status"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="0" label="未领取"></el-option>
                    <el-option :value="1" label="已领取"></el-option>
                    <el-option :value="2" label="已发货"></el-option>
                    <el-option :value="3" label="已回库"></el-option>
                    <el-option :value="4" label="已完成"></el-option>
                    <el-option :value="5" label="已过期"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="活动名称">
                  <el-input v-model="searchData.LotteryName"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户昵称">
                  <el-input
                    v-model="searchData.UserName"
                    placeholder="用户昵称"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.UserMobile"
                    placeholder="手机号"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="活动类型">
                  <el-select
                    v-model="searchData.LotteryType"
                    style="width: 100%"
                    clearable
                  >
                    <el-option :value="1" label="幸运抽奖"></el-option>
                    <el-option :value="2" label="口红机"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button
                @click="searchFuc"
                type="primary"
                icon="el-icon-search"
                round
                >搜索</el-button
              >
              <el-button
                @click="searchFuc"
                type="info"
                icon="el-icon-delete-solid"
                round
                >清空</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="pg-operation-box">
          <el-button type="primary">新建登录配置</el-button>
        </div>
        <div class="pg-edit-box wd-650">
          <el-form ref="form" :model="form" label-width="230px">
            <el-form-item label="长文本标签长文本标签长文本标签">
              <el-input v-model="form.name"></el-input>
            </el-form-item>
            <el-form-item label="活动区域">
              <el-select v-model="form.region" placeholder="请选择活动区域">
                <el-option label="区域一" value="shanghai"></el-option>
                <el-option label="区域二" value="beijing"></el-option>
              </el-select>
              <el-popover
                placement="top-start"
                title="标题"
                width="200"
                trigger="hover"
                content="这是一段内容,这是一段内容,这是一段内容,这是一段内容。"
              >
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <el-form-item label="活动时间">
              <el-col :span="11">
                <el-date-picker
                  type="date"
                  placeholder="选择日期"
                  v-model="form.date1"
                  style="width: 100%"
                ></el-date-picker>
              </el-col>
              <el-col class="line" :span="2">-</el-col>
              <el-col :span="11">
                <el-time-picker
                  placeholder="选择时间"
                  v-model="form.date2"
                  style="width: 100%"
                ></el-time-picker>
              </el-col>
            </el-form-item>
            <el-form-item label="即时配送">
              <el-switch v-model="form.delivery"></el-switch>
            </el-form-item>
            <el-form-item label="头像">
              <el-upload
                class="avatar-uploader"
                action="https://jsonplaceholder.typicode.com/posts/"
                :show-file-list="false"
                :on-success="handleAvatarSuccess"
              >
                <img v-if="imageUrl" :src="imageUrl" class="avatar" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
              </el-upload>
            </el-form-item>
            <el-form-item label="活动性质">
              <el-checkbox-group v-model="form.type">
                <el-checkbox
                  label="美食/餐厅线上活动"
                  name="type"
                ></el-checkbox>
                <el-checkbox label="地推活动" name="type"></el-checkbox>
                <el-checkbox label="线下主题活动" name="type"></el-checkbox>
                <el-checkbox label="单纯品牌曝光" name="type"></el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="特殊资源">
              <el-radio-group v-model="form.resource">
                <el-radio label="线上品牌商赞助"></el-radio>
                <el-radio label="线下场地免费"></el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="活动形式">
              <el-input type="textarea" v-model="form.desc"></el-input>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="onSubmit">立即创建</el-button>
              <el-button>取消</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="pg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
          >
            <el-table-column
              prop="date"
              label="日期"
              width="180"
            ></el-table-column>
            <el-table-column
              prop="name"
              label="姓名"
              width="180"
            ></el-table-column>
            <el-table-column prop="address" label="地址">
              <template slot-scope="scope">
                {{ scope.row.address }}
                <el-tag type="success" effect="dark" class="mg-l-10"
                  >正常</el-tag
                >
                <span class="status-blue mg-l-10">正常</span>
                <span class="status-red mg-l-10">正常</span>
                <span class="status-orange mg-l-10">正常</span>
                <span class="status-green mg-l-10">正常</span>
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作">
              <template>
                <el-button type="text" size="small">查看</el-button>
                <el-button type="text" size="small" @click="deleteHandle"
                  >删除</el-button
                >
                <el-button type="text" size="small" @click="editHandle"
                  >编辑222</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="pg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>

    <!--查看物流信息-->
    <el-dialog
      :title="'物流信息'"
      :visible.sync="dialogExpInfoVisible"
      width="500px"
    >
      <el-form v-model="formData" label-width="100px">
        <el-form-item label="快递公司：" prop="ExpComany"
          >菜鸟快递</el-form-item
        >
        <el-form-item label="快递单号：" prop="ExpNo">kdfd232323</el-form-item>
        <el-form-item prop="password" label="描述：">
          <el-input
            ref="password"
            type="text"
            placeholder="请输入描述"
            name="password"
            tabindex="2"
            auto-complete="off"
          />
        </el-form-item>
        <el-form-item label="活动区域:">
          <el-select v-model="formData.region" placeholder="请选择活动区域">
            <el-option label="区域一" value="shanghai"></el-option>
            <el-option label="区域二" value="beijing"></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogFormVisible = false">取 消</el-button>
        <el-button type="primary" @click="dialogFormVisible = false"
          >确 定</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination

export default {
  components: { Pagination },
  data() {
    return {
      form: {
        name: "",
        region: "",
        date1: "",
        date2: "",
        delivery: false,
        type: [],
        resource: "",
        desc: "",
      },
      searchData: {
        // LotteryType: 1,
        PrizeType: 1,
      },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        ID: [{ required: true, message: "必填", trigger: "change" }],
        ExpNo: [{ required: true, message: "必填", trigger: "blur" }],
      },
      dialogVisible: false,
      dialogExpVisible: false,
      dialogExpInfoVisible: false,
      ExpData: { ExpNo: "" },
      dialogOPVisible: false,
      tableOP: {
        pageData: [],
        listLoading: true,
      },
      imageUrl: "",
      expOptions: [],
      expOptions_2: [],
      lotteryID: 0,
      tableData: [
        {
          date: "2016-05-02",
          name: "王小虎",
          province: "上海",
          city: "普陀区",
          address: "上海市普陀区金沙江路 1518 弄",
          zip: 200333,
          tag: "家",
        },
        {
          date: "2016-05-04",
          name: "王小虎",
          province: "上海",
          city: "普陀区",
          address: "上海市普陀区金沙江路 1517 弄",
          zip: 200333,
          tag: "公司",
        },
        {
          date: "2016-05-01",
          name: "王小虎",
          province: "上海",
          city: "普陀区",
          address: "上海市普陀区金沙江路 1519 弄",
          zip: 200333,
          tag: "家",
        },
        {
          date: "2016-05-03",
          name: "王小虎",
          province: "上海",
          city: "普陀区",
          address: "上海市普陀区金沙江路 1516 弄",
          zip: 200333,
          tag: "公司",
        },
      ],
    };
  },
  created() {
    var productID = this.$route.query.productID;
    if (productID) {
      this.getTableData({ productID: productID });
    } else if (this.$route.query.lotteryID) {
      this.lotteryID = this.$route.query.lotteryID;
      this.getTableData({ lotteryID: this.lotteryID });
    } else {
      this.getList();
    }
    //this.getExpressCompany();
  },
  mounted() {
    // this.getActivity()
  },
  methods: {
    onSubmit() {},
    handleAvatarSuccess() {},
    deleteHandle() {
      this.$confirm("此操作将永久删除该文件, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          this.$message({
            type: "success",
            message: "删除成功!",
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除",
          });
        });
    },
    editHandle() {
      this.dialogExpInfoVisible = true;
    },
    async backStoreDesc(row) {
      this.$alert(row.RemarkBack, "回库说明", { showConfirmButton: false });
    },
    async showExpInfo(row) {
      this.formData = row;
      this.dialogExpInfoVisible = true;
    },
    async activityChange(e) {
      this.searchData.LotteryID = e;
    },
    async getActivity() {
      let res = await getSelectListApi({});
      if (res.m == 1) {
        this.activities = res.d;
        if (this.lotteryID) {
          this.searchData.ID = this.lotteryID;
        }
      }
    },
    async getExpressCompany() {
      let res = await getExpressCompanyApi({});
      this.expOptions_2 = res.d;
    },
    async getOperateRecord(id) {
      this.dialogOPVisible = true;
      let res = await getOperateRecordApi({ id: id });
      if (res.d) {
        this.tableOP.pageData = res.d;
      }
      this.tableOP.listLoading = false;
    },
    async backtoStore(id) {
      this.$prompt("填写原因:", "", {
        inputValidator: (value) => {
          if (!value) {
            return "输入不能为空";
          }
        },
        confirmButtonText: "递交",
        inputErrorMessage: "原因必填",
        inputPlaceholder: "原因（必填）",
      })
        .then(async ({ value }) => {
          var res = await backtoStoreApi({ ID: id, RemarkBack: value });
          if (res.m == 1) {
            this.$message.success("回库成功");
            this.getList();
          } else {
            this.$message.error(res.Message);
          }
        })
        .catch(async () => {});
    },
    async expDialog(id) {
      let res = await getByIDApi({ id: id });
      if (res.d) {
        this.ExpData.ExpNo = res.d.ExpNo;
        this.ExpData.ExpCode = res.d.ExpCode;
      }
      this.ExpData.ID = id;

      this.expOptions = this.expOptions_2;
      this.dialogExpVisible = true;
    },
    async btnExp() {
      this.$refs.Form.validate((valid) => {
        if (valid) {
          this.updateExpress();
        }
      });
    },
    async updateExpress() {
      let res = await updateExpressApi(this.ExpData);
      if (res.m == 1) {
        this.dialogExpVisible = false;
        this.$message.success("发货成功");
        this.getList();
      } else {
        this.$message.success("发货失败");
      }
    },
    convertLotteryType(satus) {
      switch (satus) {
        case 1:
          return "幸运抽奖";
          break;
        case 2:
          return "口红机";
          break;
        case 3:
          return "砸金蛋";
          break;
        default:
          return "未知";
          break;
      }
    },
    convertStatus(satus) {
      switch (satus) {
        case 0:
          return "未领取";
          break;
        case 1:
          return "已领取";
          break;
        case 2:
          return "已发货";
          break;
        case 3:
          return "已回库";
          break;
        case 4:
          return "已完成";
          break;
        default:
          return "已过期";
          break;
      }
    },
    convertPrizeType(type) {
      switch (type) {
        case 1:
          return "实物";
          break;
        case 2:
          return "虚拟商品";
          break;
        case 3:
          return "券";
          break;
        default:
          return "积分";
          break;
      }
    },
    convertStockEventType(state) {
      switch (state) {
        case 1:
        case 2:
        case 5:
          return "增加";
        default:
          return "减少";
      }
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    async getList() {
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
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>