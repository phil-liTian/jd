<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>权益管理</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="分类名称">
                  <el-input placeholder="分类名称" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="创建时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="TimeStart"
                    endKey="TimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="add()" type="primary">新增分类</el-button>
          <el-button plain size="small" @click="goActivity()" type="primary">活动管理</el-button>
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
            @sort-change="tabSort"
          >
            <el-table-column prop="ActivityName" label="适用活动"></el-table-column>
            <el-table-column prop="LevelName" label="适用等级">
               <template slot-scope="{ row }">
                  {{ `${row.LevelName}【等级${row.Level + 1}】` }}
               </template>
            </el-table-column>
            <el-table-column prop="Name" label="分类名称"></el-table-column>
            <el-table-column prop="TypeName" label="分类类型"></el-table-column>
            <el-table-column prop="Rank" label="排序权重" width="100">
              <template v-slot="scope">
                <el-link type="primary" @click="changeRank(scope.row)">
                  <i class="el-icon-edit">{{ scope.row.Rank }}</i></el-link>
              </template>
            </el-table-column>
            <el-table-column prop="StatusName" label="状态" width="100"></el-table-column>
            <el-table-column label="操作" width="300" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="manageRights(row.Id)"
                  >管理权益</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.Id, 2)"
                  v-if="row.Status == 1"
                  >冻结</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.Id, 1)"
                  v-if="row.Status == 2"
                  >解冻</el-button
                >
                <el-button type="text" size="small" @click="edit(row.Id)">编辑</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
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
    <el-dialog
      title="分类编辑"
      :visible.sync="dialogUpdateVisible"
      width="70%"
      v-if="dialogUpdateVisible"
    >
      <el-form :model="updateFormData" ref="updateFormData"   label-width="180px">
        <el-form-item
          label="分类名称"
          prop="Name"
          :rules="[{ required: true, message: '请填写分类名称', trigger: 'blur' }]"
        >
          <el-input v-model="updateFormData.Name"  class="wd-600"></el-input>
        </el-form-item>
        <el-form-item
          label="分类图标"
          prop="Icon"
        >
          <customUpload
            :ShowSty="{ width: 150, height: 150 }"
            :height="190"
            :width="190"
            :check="true"
            fKey="Icon"
            v-model="updateFormData"
          >
          </customUpload>
        </el-form-item>
        <el-form-item
          label="适用活动"
          prop="ActivityId"
          :rules="[{ required: true, message: '请选择适用活动', trigger: 'change' }]"
        >
          <el-select v-model="updateFormData.ActivityId" placeholder="请选择适用活动" @change="handleActivityChange">
            <el-option
              v-for="item in activityOptions"
              :key="item.Id"
              :label="item.Name"
              :value="item.Id"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          label="适用等级"
          prop="Level"
          :rules="[{ required: true, message: '请选择适用等级', trigger: 'change' }]"
        >
          <el-select v-model="updateFormData.Level" placeholder="请选择适用活动后加载等级" :disabled="!updateFormData.ActivityId">
            <el-option
              v-for="(item,index) in levelOptions"
              :key="index"
              :label="`${item.Name}【等级${index+1}】`"
              :value="index"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          label="分类类型"
          prop="Type"
          :rules="[{ required: true, message: '请选择分类类型', trigger: 'change' }]"
        >
          <el-select v-model="updateFormData.Type" placeholder="请选择分类类型" :disabled="isEditMode">
            <el-option
              v-for="item in typeOptions"
              :key="item.Id"
              :label="item.Name"
              :value="item.Id"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          label="排序"
          prop="Rank"
          :rules="[{ required: true, message: '请填写排序号', trigger: 'blur' }]"
        >
          <el-input v-model.number="updateFormData.Rank" type="number" min="0"  class="wd-600"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogUpdateVisible = false">取 消</el-button>
        <el-button type="primary" @click="doUpdate">确 定</el-button>
      </div>
    </el-dialog>

    <!--修改排序权重-->
    <el-dialog :visible.sync="IsShowChangeRank" title="修改排序权重" width="800px" v-if="IsShowChangeRank">
      <el-form ref="formDataRef" :model="changeRankFormData" label-width="100px">
        <el-form-item label="分类名称：" prop="Name">
          {{ changeRankFormData.Name }}
        </el-form-item>
        <el-form-item label="调整权重：" prop="Rank">
          <el-input-number v-model="changeRankFormData.Rank" :min="0" style="width: 300px" :precision="0" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="IsShowChangeRank = !IsShowChangeRank">取消</el-button>
          <el-button type="primary" @click="doChangeRank()">确认</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload/customCropper";
import {
getXingdongRightsCategoryPageList,
updateXingdongRightsCategory,
getXingdongRightsCategory,
getSelectXingdongActivityList,
getXingdongActivity,
updateXingdongRightsCategoryStatus,
updateXingdongRightsCategoryRank
} from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
import moment from "moment";
import customDateTime from "@/components/customDateTimeV2";
export default {
  components: { Pagination, customDateTime, customUpload },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        Name: "",
        TimeStart: moment(new Date())
          .subtract(3, "month")
          .format("YYYY-MM-DD 00:00:00"),
        TimeEnd: moment(new Date())
          .add(1, "day")
          .format("YYYY-MM-DD 00:00:00")
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      updateFormData: {
        Id: "",
        Name: "",
        ActivityId: "",
        Level: "",
        Type: "",
        Rank: 0,
        Icon: ""
      },
      tableData: [],
      dialogUpdateVisible: false,
      activityOptions: [],
      levelOptions: [],
      typeOptions: [],
      IsShowChangeRank: false,
      changeRankFormData: null
    };
  },
  mounted() {
    this.getList();
    this.loadOptions();
  },
  computed: {
    ...mapGetters(["mallId"]),
    isEditMode() {
      return !!this.updateFormData.Id;
    }
  },
  methods: {
    changeRank(row) {
      this.changeRankFormData = _.cloneDeep(row)
      this.IsShowChangeRank = true
    },
    doChangeRank() {
      this.$confirm("此操作将会改变该分类的排序权重，是否确认操作?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateXingdongRightsCategoryRank({ Id: this.changeRankFormData.Id, Rank: this.changeRankFormData.Rank }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
              this.IsShowChangeRank = false
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => { });
    },
    goActivity() {
      this.$router.push(`activityList?mallid=${this.mallId}`);
    },
    manageRights(id) {
      this.$router.push(`rightsList?mallid=${this.mallId}&categoryId=${id}`);
    },
    async loadOptions() {
      // 加载活动选项 - 使用getSelectXingdongActivityList接口
      const activityRes = await getSelectXingdongActivityList({ mallId: this.mallId });
      if (activityRes.m == 1 && activityRes.d.bizCode == 1) {
        this.activityOptions = activityRes.d.data;
      }

      // 加载类型选项 - 权益类型和猫酷券
      this.typeOptions = [
        { Id: 1, Name: '全民惠券' },
        { Id: 2, Name: '猫酷券' }
      ];
    },
    handleActivityChange(activityId) {
      // 当活动选择变化时，重新加载等级选项
      this.loadLevels(activityId);
    },
    async loadLevels(activityId) {
      if (!activityId) {
        this.levelOptions = [];
        this.updateFormData.LevelId = '';
        return;
      }
      
      // 使用getXingdongActivity接口获取等级数据
      const activityRes = await getXingdongActivity({ Id: activityId });
      if (activityRes.m == 1 && activityRes.d.bizCode == 1 && activityRes.d.data.Levels) {
        this.levelOptions = activityRes.d.data.Levels;
      } else {
        this.levelOptions = [];
      }
      
      // 清空已选择的等级
      this.updateFormData.LevelId = '';
    },
    edit(id) {
      getXingdongRightsCategory({ Id: id }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1) {
          this.updateFormData = _.cloneDeep(response.d.data);
          // 如果有活动ID，加载对应的等级数据
          if (this.updateFormData.ActivityId) {
            this.loadLevels(this.updateFormData.ActivityId);
          }
          this.dialogUpdateVisible = true;
        } else {
          this.$message({
            type: "fail",
            message: response.e || response.d.msg
          });
        }
      });
    },
    updateStatus(id, status) {
      var message = status === 1 ? "冻结" : "解冻";

      this.$confirm(`此操作将会${message}该分类, 是否确认${message}?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateXingdongRightsCategoryStatus({ id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList();
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => {});
    },
    add() {
      this.updateFormData = {
        Id: "",
        Name: "",
        ActivityId: "",
        Level: "",
        Type: "",
        Rank: 0,
        Icon: ""
      };
      this.levelOptions = [];
      this.dialogUpdateVisible = true;
    },
    doUpdate() {
      this.$refs.updateFormData.validate(async valid => {
        if (valid) {
          updateXingdongRightsCategory({ ...this.updateFormData }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getList();
                this.dialogUpdateVisible = false;
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    tabSort(v1) {
      let sorttype = null;
      if (v1.order == "descending") {
        sorttype = 1;
      } else if (v1.order == "ascending") {
        sorttype = 2;
      }
      this.searchData.Sort = sorttype;
      this.getList(1);
    },
    async getList(c) {
      if (c) {
        this.table.pageIndex = 1;
        this.searchData.pageIndex = 1;
      }
      this.table.listLoading = true;

      getXingdongRightsCategoryPageList({ ...this.searchData, mallId: this.mallId }).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}

.max {
  width: 100%;
}

.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
</style>
