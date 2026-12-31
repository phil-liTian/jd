<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getRentalContentList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="内容标题">
                  <el-input placeholder="内容标题" v-model="searchData.title" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="分类类型">
                  <el-select
                    v-model="searchData.configID"
                    clearable
                    placeholder="分类类型"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in followTypeConfig"
                      :key="item.id"
                      :label="item.categoryName"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="展示时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="timeStart"
                    endKey="timeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="showGlobalConfig()" type="primary"
            >全局配置</el-button
          >
          <el-button plain size="small" @click="showConfigList()" type="primary"
            >分类配置</el-button
          >
          <el-button plain size="small" @click="gotoEdit()" type="primary">新增内容</el-button>
          <el-button plain size="small" @click="gotoApply()" type="primary">申请记录</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="100" label="ID"></el-table-column>
          <el-table-column prop="configName" label="分类名称"></el-table-column>
          <el-table-column prop="title" label="内容标题"></el-table-column>
          <el-table-column prop="rank" width="150" label="权重"></el-table-column>
          <el-table-column prop="showTimeStr" label="展示周期">
            <template slot-scope="{ row }">
              <span v-html="row.startTimeStr + '<br/>' + row.endTimeStr"></span>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="bizStatus" width="150" label="状态"></el-table-column> -->
          <el-table-column prop="createTimeStr" label="创建时间/创建人">
            <template slot-scope="{ row }">
              <span>{{ row.createTimeStr }},{{ row.creator }}</span>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="creator" width="200" label="创建人"></el-table-column> -->
          <el-table-column prop="updateTimeStr" label="修改时间/修改人">
            <template slot-scope="{ row }">
              <span>{{ row.updateTimeStr }},{{ row.updator }}</span>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="updator" width="200" label="修改人"></el-table-column> -->
          <el-table-column prop="operation" width="200" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="gotoEdit(row.id)">编辑 </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>

      <el-dialog :visible.sync="dialogGlobalVisible" title="全局配置">
        <el-form
          :model="dialogGlobalForm"
          label-position="right"
          label-width="190px"
          ref="dialogGlobalForm"
          :rules="globalRules"
        >
          <el-form-item label="首页配置大图：" label-width="170px" prop="topPhoto">
            <custom-upload
              :height="712"
              :width="750"
              :check="false"
              :ShowSty="{
                width: 150,
                height: 140
              }"
              fKey="image"
              v-model="dialogGlobalForm"
            ></custom-upload>
            <span
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传图片宽度尺寸为750PX的图片</span
            >
          </el-form-item>

          <el-form-item>
            <el-button type="primary" @click="saveGlobalConfig()">保存</el-button>
            <el-button @click="dialogGlobalVisible = false">取消</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>

      <el-dialog :visible.sync="dialogConfigVisible" title="分类配置">
        <el-form ref="form" :model="formData" label-width="140px" size="mini" width="400px">
          <el-button
            type="primary"
            size="small"
            plain
            icon="el-icon-plus"
            @click="addConfig"
            :style="{ 'margin-bottom': '16px' }"
            >新增</el-button
          >
          <el-table :data="dialogConfigList" class="list-table" stripe>
            <el-table-column prop="id" label="分类ID" width="100"></el-table-column>
            <el-table-column prop="shopRentalType" label="类型" width="180">
              <template slot-scope="{ row }">
                <el-select
                  v-if="row.edit"
                  v-model="row.shopRentalType"
                  clearable
                  placeholder="类型"
                  style="width: 90%"
                >
                  <el-option
                    v-for="item in shopRentalTypes"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  >
                  </el-option>
                </el-select>
                <span v-if="row.edit == false" style="color: blue">{{
                  row.shopRentalTypeStr
                }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="categoryName" label="分类名称">
              <template slot-scope="{ row }">
                <el-input
                  v-if="row.edit"
                  v-model="row.categoryName"
                  placeholder="分类名称"
                  autocomplete="off"
                  style="width: 90%"
                ></el-input>

                <span v-if="row.edit == false">{{ row.categoryName }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="rank" label="权重" width="120">
              <template slot-scope="{ row }">
                <el-input
                  v-if="row.edit"
                  type="number"
                  min="0"
                  v-model="row.rank"
                  autocomplete="off"
                  style="width: 90%"
                ></el-input>
                <span v-if="row.edit == false">{{ row.rank }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="bizStatusStr" label="状态" width="100"></el-table-column>

            <el-table-column prop="" label="操作" width="100" fixed="right">
              <template slot-scope="{ row, $index }">
                <el-button
                  v-if="row.edit == false"
                  type="text"
                  size="default"
                  @click="editConfig(row,$index)"
                  >修改</el-button
                >
                <el-button
                  v-if="row.edit"
                  type="text"
                  size="default"
                  @click="saveConfig(row, $index)"
                  >保存</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button type="primary" @click="addConfig()">新增</el-button>
          <el-button @click="dialogConfigVisible = false">关闭</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import customUpload from "@/components/customUpload";

import { mapGetters } from "vuex";
import {
  GetRentalGlobalConfig,
  SaveRentalConfig,
  GetRentalConfigList,
  GetRentalContentList
} from "@/api/cydyc-api";

export default {
  components: {
    customTable,
    customDateTime,
    customUpload
  },
  data() {
    return {
      shopRentalTypes: [
        {
          value: 1,
          label: "列表"
        },
        {
          value: 2,
          label: "大图"
        }
      ],
      globalRules: {
        image: [
          {
            required: true,
            message: "首页配置图片必填",
            trigger: "blur"
          }
        ]
      },
      formData: {},
      searchData: {
        title: "",
        configID: null,
        timeStart: "",
        timeEnd: ""
      },
      followTypeConfig: [],
      dialogGlobalVisible: false,
      dialogGlobalForm: {
        id: 0,
        image: "",
        mallID: null
      },
      dialogConfigVisible: false,
      dialogConfigList: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getRentalConfigList();
    this.getRentalGlobalConfig();
  },
  methods: {
    getRentalContentList: GetRentalContentList,
    getRentalGlobalConfig() {
      var self = this;
      GetRentalGlobalConfig({}).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.dialogGlobalForm.id = response.d.data.id;
          this.dialogGlobalForm.image = response.d.data.image;
        }
      });
    },
    getRentalConfigList() {
      var self = this;
      GetRentalConfigList({}).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.followTypeConfig = response.d.data;
          response.d.data.forEach(element => {
            element.edit = false;
          })
          this.dialogConfigList = response.d.data
        } else {
          this.followTypeConfig = [];
        }
      });
    },
    saveGlobalConfig() {
      this.$refs.dialogGlobalForm.validate(valid => {
        if (valid) {
          this.$confirm("此操作将会设置首页配置大图, 是否确认?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              this.dialogGlobalForm.mallID = this.mallId;
              SaveRentalConfig(this.dialogGlobalForm).then(res => {
                if (res.m == 1) {
                  if (res.d.bizCode == 1) {
                    this.$message.success("保存成功");
                    this.dialogGlobalVisible = false;
                  } else {
                    this.$message.error(res.d.msg);
                  }
                } else {
                  this.$message.error(res.m);
                }
              });
            })
            .catch(() => {});
        } else {
          return false;
        }
      });
    },
    showGlobalConfig() {
      this.dialogGlobalVisible = true;
    },
    showConfigList() {
      this.dialogConfigVisible = true;
    },
    addConfig() {
      var item = {
        id: 0,
        shopRentalType: 1,
        shopRentalTypeStr: "列表",
        bizStatus: 1,
        bizStatusStr: "正常",
        rank: 0,
        categoryName: "",
        edit: true
      };
      this.dialogConfigList.unshift(item);
    },
    saveConfig(row, index) {
      row.mallID = this.mallId;
      if (row.categoryName == "") {
        this.$message.success("请输入分类名称");
        return;
      }
      debugger;
      SaveRentalConfig(row).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message.success("保存成功");
            this.dialogConfigList = this.dialogConfigList.map(element => {
              if (element.id == row.id) {
                element.edit = false;
                element.id = res.d.data.id;
                element.shopRentalType = res.d.data.shopRentalType;
                element.categoryName = res.d.data.categoryName;
                element.rank = res.d.data.rank;
                element.shopRentalTypeStr = res.d.data.shopRentalTypeStr;
              }
              return element;
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    editConfig(row,index) {
      this.dialogConfigList.splice(index, 1, {
        ...row,
        edit: true
      })
    },
    gotoEdit(id) {
      if (id) {
        this.$router.push(`rentalEdit?mallId=${this.mallId}&id=${id}`);
      } else {
        this.$router.push(`rentalEdit?mallId=${this.mallId}`);
      }
    },
    gotoApply()
    {
      this.$router.push(`rentalApply?mallId=${this.mallId}`);
    }
  }
};
</script>
<style lang="scss" scoped>
</style>
