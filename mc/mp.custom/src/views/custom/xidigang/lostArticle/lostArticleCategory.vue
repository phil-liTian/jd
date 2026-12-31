<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="分类名称">
                  <el-input v-model="searchData.Name" clearable placeholder="分类名称"></el-input>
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
          <el-button size="small" type="primary" plain @click="editConfig('/a/custom/xidigang/lostArticleConfig')">全局配置</el-button>
          <el-button size="small" type="primary" plain @click="addCategory()">新增分类</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column
              prop="Id"
              label="分类编号"
              width="300"
              align="center"
            ></el-table-column>
            <el-table-column prop="Name" label="分类名称"> </el-table-column>
            <el-table-column prop="Parameters" label="属性">
              <template slot-scope="{ row }">
                {{
                  row.Parameters && row.Parameters.length > 0
                    ? row.Parameters.map(x => x.FieldDesc).join(",")
                    : "无"
                }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" width="200" label="操作" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="editCategory(row)">编辑</el-button>
                <el-button type="text" size="small" @click="delCategory(row.Id, row.Name)"
                  >删除</el-button
                >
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
      title="编辑分类"
      :visible.sync="dialogFormVisible"
      v-if="dialogFormVisible"
      :close-on-click-modal="false"
      :close-on-press-escape="false"
      width="60%"
    >
      <el-form :model="formData" label-width="100px" size="large" ref="formData">
        <el-form-item
          label="分类名称："
          class="wd-700"
          prop="Name"
          :rules="[{ required: true, message: '请填写分类名称', trigger: 'blur' }]"
        >
          <el-input v-model="formData.Name" autocomplete="off"></el-input>
        </el-form-item>
        <el-form-item label="属性：" class="wd-700" prop="Parameters">
          <el-button type="primary" size="small" icon="el-icon-plus" plain @click="addParameter()"
            >新增属性</el-button
          >
        </el-form-item>
        <el-form-item label="" prop="Parameters">
          <el-table :data="formData.Parameters" ref="categoryTable" stripe border>
            <el-table-column label="前端展示名称">
              <template slot-scope="{ row }">
                {{ row.FieldDesc }}
              </template>
            </el-table-column>
            <el-table-column label="前端提示">
              <template slot-scope="{ row }">
                {{ row.PlaceHolder }}
              </template>
            </el-table-column>
            <el-table-column label="字段类型">
              <template slot-scope="{ row }">
                {{ fieldTypeEnum[row.FieldType] }}
              </template>
            </el-table-column>
            <el-table-column label="选项">
              <template slot-scope="{ row }">
                <span v-if="row.FieldType == 2">--</span>
                <span v-if="row.FieldType == 3">{{ row.FieldOptions.join(",") }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="operation" width="100" label="操作" align="center">
              <template slot-scope="{ row, $index }">
                <el-button type="text" size="small" @click="editParameter(row, $index)"
                  >编辑</el-button
                >
                <el-button type="text" size="small" @click="formData.Parameters.splice($index, 1)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogFormVisible = false">取 消</el-button>
        <el-button type="primary" @click="saveCategory()">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      title="编辑属性"
      :visible.sync="dialogParametersVisible"
      v-if="dialogParametersVisible"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item
          label="前端展示名称："
          prop="FieldDesc"
          class="wd-700"
          :rules="[{ required: true, message: '请填写前端展示名称', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.FieldDesc"></el-input>
        </el-form-item>
        <el-form-item label="前端提示：" prop="PlaceHolder" class="wd-700">
          <el-input v-model="dialogFormData.PlaceHolder"></el-input>
        </el-form-item>
        <el-form-item
          label="字段类型:"
          prop="FieldType"
          :rules="[{ required: true, message: '请填写字段类型', trigger: 'blur' }]"
        >
          <el-select v-model="dialogFormData.FieldType">
            <el-option
              :label="value"
              :value="parseInt(key)"
              v-for="(value, key) in fieldTypeEnum"
              :key="key"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <div v-if="dialogFormData.FieldType == 3">
          <el-form-item label="选项：" class="wd-700">
            <el-button type="primary" size="small" icon="el-icon-plus" plain @click="addOption()"
              >新增选项</el-button
            >
          </el-form-item>
          <el-form-item
            label=""
            v-for="(item, index) in dialogFormData.FieldOptions"
            :key="index"
            :prop="'FieldOptions[' + index + ']'"
            class="wd-700"
            style="margin-bottom: 5px"
            :rules="[{ required: true, message: '请填写选项', trigger: 'blur' }]"
          >
            <el-input v-model="dialogFormData.FieldOptions[index]" style="width: 70%"></el-input>
            <el-link
              type="primary"
              @click="dialogFormData.FieldOptions.splice(index, 1)"
              style="margin-left: 20px"
              >删除</el-link
            >
          </el-form-item>
        </div>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogParametersVisible = false">取 消</el-button>
        <el-button type="primary" @click="saveParameter">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import {
  getServiceRegisterCategoryList,
  updateServiceRegisterCategoryStatus,
  updateServiceRegisterCategory,
  getServiceRegisterConfig
} from "@/api/hj-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        Name: "",
        Type: 4
      },
      formData: {
        Name: "",
        Parameters: [],
        Type: 4
      },
      dialogFormData: {
        FieldType: 2,
        FieldDesc: "",
        PlaceHolder: "",
        FieldOptions: []
      },
      dialogParametersVisible: false,
      dialogFormVisible: false,
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      fieldTypeEnum: {
        2: "文本",
        3: "单选"
      },
      configId: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    getServiceRegisterConfig({ Type: 4, MallID: this.mallId }).then(res => {
      if (res.m == 1) {
        if (res.d.bizCode == 1) {
          if (res.d.data) {
            this.configId = res.d.data.Id;
          }
        } else {
        }
      } else {
      }
    });
  },
  methods: {
    saveCategory() {
      this.$refs.formData.validate(async valid => {
        updateServiceRegisterCategory({ ...this.formData, Type: 4 })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("操作成功!");
                this.getList(1);
                this.dialogFormVisible = false;
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          })
          .catch(() => {});
      });
    },
    editParameter(row, Index) {
      this.dialogFormData = _.cloneDeep({ ...row, Index });
      this.dialogParametersVisible = true;
    },
    addOption() {
      this.dialogFormData.FieldOptions.push("");
    },
    saveParameter() {
      this.$refs.dialogFormData.validate(async valid => {
        if (this.dialogFormData.Index == -1) {
          this.formData.Parameters.push(
            _.cloneDeep({
              ...this.dialogFormData
            })
          );
        } else {
          let parameters = this.formData.Parameters;
          parameters[this.dialogFormData.Index] = _.cloneDeep({
            ...this.dialogFormData
          });
          this.formData.Parameters = _.cloneDeep(parameters);
        }

        this.dialogParametersVisible = false;
      });
    },
    addParameter() {
      this.dialogFormData = _.cloneDeep({
        FieldType: 2,
        FieldDesc: "",
        PlaceHolder: "",
        FieldOptions: [],
        Index: -1
      });
      this.dialogParametersVisible = true;
    },
    editConfig(path) {
      const routeData = this.$router.resolve({
                path: path
            });
      window.open(`${routeData.href}?mallId=${this.mallId}`, "_blank");
    },
    addCategory() {
      if (this.configId) {
        this.formData = _.cloneDeep({
          Id: "",
          Name: "",
          Parameters: []
        });
        this.dialogFormVisible = true;
      } else {
        getServiceRegisterConfig({ Type: 4, MallID: this.mallId }).then(res => {
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              if (res.d.data) {
                this.configId = res.d.data.Id;
                this.formData = _.cloneDeep({
                  Id: "",
                  Name: "",
                  Parameters: []
                });
                this.dialogFormVisible = true;
              } else {
                this.$message.error("请先配置全局配置");
              }
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        });
      }
    },
    editCategory(row) {
      row.Parameters = row.Parameters || [];
      this.formData = _.cloneDeep(row);
      this.dialogFormVisible = true;
    },
    delCategory(id, name) {
      this.$confirm(`将对【${name}】执行删除操作, 是否确认?`, "禁用", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateServiceRegisterCategoryStatus({ Id: id, Status: -1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("删除成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getServiceRegisterCategoryList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    }
  }
};
</script>
  <style scoped>
</style>
    