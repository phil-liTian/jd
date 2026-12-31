<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
        <el-form ref="formData" :rules="rules" :model="formData" label-width="180px">
          <el-form-item label="标题：" prop="title" style="width: 700px">
            <el-input placeholder="请输入标题" v-model="formData.title"></el-input>
          </el-form-item>
          <el-form-item label="分类：" prop="type" style="width: 700px">
            <el-select v-model="formData.type" clearable placeholder="请选择分类" style="width: 100%"
              @change="changeSelectType">
              <el-option v-for="item in serviceTypes" :key="item.value" :label="item.label" :value="item.value">
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="权重：" prop="rank" style="width: 700px">
            <el-input v-model="formData.rank" type="number" min="0"></el-input>
          </el-form-item>
          <el-form-item label="分类权重：" prop="orderank" style="width: 700px">
            <el-input v-model="formData.orderank" type="number" min="0"></el-input>
          </el-form-item>
          <el-form-item label="是否平铺：" prop="tile" style="width: 700px">
            <el-switch v-model="formData.tile"></el-switch>
          </el-form-item>
          <el-form-item label="明细列表：">
            <el-button type="primary" size="small" icon="el-icon-plus" @click="addCategoryList">添加明细</el-button>
          </el-form-item>
          <el-form-item label="" prop="categoryList" style="width: 1000px">
            <el-table :data="formData.categoryList" style="width: 100%">
              <el-table-column prop="" label="编号">
                <template slot-scope="{ $index }">
                  {{ $index + 1 }}
                </template>
              </el-table-column>
              <el-table-column v-if="formData.type <= 5" prop="itemId" label="ID">
              </el-table-column>
              <el-table-column prop="title" label="标题"> </el-table-column>
              <el-table-column prop="image" label="缩略图">
                <template slot-scope="{ row }">
                  <el-image width="60" height="60" :src="formatImgUrl(row.image, 80, 80)">
                  </el-image>
                </template>
              </el-table-column>
              <el-table-column prop="IDNum" label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.categoryList)"></el-button>
                  <el-button type="primary" icon="el-icon-bottom" circle
                    :disabled="$index == formData.categoryList.length - 1"
                    @click="moveDownFuncItem($index, formData.categoryList)"></el-button>
                </template>
              </el-table-column>
              <el-table-column prop="url" label="跳转地址" width="180"> </el-table-column>
              <el-table-column label="操作" width="120">
                <template slot-scope="{ row, $index }">
                  <el-button v-if="row.itemId == '' || row.itemId <= 0" type="text" size="small" @click="editCategoryItem(row, $index)">编辑</el-button>
                  <el-button type="text" size="small" @click="formData.categoryList.splice($index, 1)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>

          <el-form-item style="margin-top: 20px">
            <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
            <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <el-dialog :visible.sync="dialogAddCategoryVisible" title="编辑明细" v-if="dialogAddCategoryVisible">
      <el-form :model="editItemModel" v-loading="confirmEditItemLoading" label-position="right" label-width="180px"
        ref="editItemModel" :rules="editItemRules">
        <el-form-item label="标题：" prop="title" style="width: 85%">
          <el-input v-model="editItemModel.title"></el-input>
        </el-form-item>

        <el-form-item label="Icon：" prop="image">
          <custom-upload :height="80" :width="80" :check="false" :ShowSty="{
            width: 80,
            height: 80
          }" fKey="image" v-model="editItemModel"></custom-upload>
          <span class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽度尺寸为80PX的图片</span>
        </el-form-item>

        <el-form-item label="打开内容：" prop="sysID">
          <custom-system ref="editSys" :sysId="editItemModel.sysID" v-model="editItemModel.sysID"></custom-system>
        </el-form-item>

        <!-- <el-form-item label="打开内容：" prop="url" style="width: 85%">
          <el-input v-model="editItemModel.url"></el-input>
        </el-form-item> -->

        <el-form-item>
          <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
          <el-button size="small" @click="cancelEdit()">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

    <el-dialog title="选择明细" :visible.sync="dialogSelectTableVisible" width="60%">
      <div style="margin-bottom: 20px">
        <el-button type="primary" size="small" @click="confirmSelection()">确定</el-button>
        <el-button type="primary" size="small" @click="cancelSelection()">取消</el-button>
      </div>
      <el-table ref="multipleTable" stripe :data="selectCategoryTableData" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="55"> </el-table-column>
        <el-table-column prop="id" label="ID" width="80"></el-table-column>
        <el-table-column prop="name" label="标题" width="220"> </el-table-column>
        <el-table-column prop="icon" label="ICON" width="160" v-if="formData.type != 5">
          <template slot-scope="{ row }">
            <el-image width="60" height="60" :src="formatImgUrl(row.icon, 80, 80)"> </el-image>
          </template>
        </el-table-column>
        <el-table-column prop="photo" label="缩略图" width="160">
          <template slot-scope="{ row }">
            <el-image width="60" height="60" :src="formatImgUrl(row.photo, 80, 80)"> </el-image>
          </template>
        </el-table-column>
        <el-table-column prop="url" label="打开内容" min-width="280"> </el-table-column>
      </el-table>
      <div class="mg-pagination-box">
        <pagination v-show="selectCategoryTable.total > 0" :total="selectCategoryTable.total"
          :page.sync="selectCategoryTable.pageIndex" :limit.sync="selectCategoryTable.pageSize"
          @pagination="logPaginationFunc" />
      </div>
    </el-dialog>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination

import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
  GetAggregationDetail,
  SaveServiceAggregation,
  GetClassificationDetailList
} from "@/api/hj-api";
import { CompatSource } from "webpack-sources";

export default {
  components: { customUpload, customSystem, Pagination },
  data() {
    return {
      serviceTypes: [
        {
          value: 1,
          label: "便民服务"
        },
        {
          value: 2,
          label: "礼品包装"
        },
        {
          value: 3,
          label: "广播服务"
        },
        {
          value: 4,
          label: "失物招领"
        },
        {
          value: 5,
          label: "物品租借"
        },
        {
          value: 6,
          label: "排队"
        },
        {
          value: 7,
          label: "预约"
        },
        {
          value: 8,
          label: "第三方服务"
        },
        {
          value: 9,
          label: "其他服务"
        }
      ],
      fileList: [],
      formData: {
        id: 0,
        title: null,
        type: "",
        rank: 0,
        orderank: 0,
        tile: true,
        categoryList: []
      },
      selectCategoryTable: {
        type: 1,
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true,
        isSuccess: null
      },
      selectCategoryTableData: [],
      multipleSelection: [],
      dialogSelectTableVisible: false,
      dialogAddCategoryVisible: false,
      editItemModel: {
        itemId: 0,
        title: "",
        image: "",
        url: "",
        sysID: ""
      },
      confirmEditItemLoading: false,
      editItemRules: {
        title: [{ required: true, message: "请输入标题", trigger: "blur" }],
        image: [{ required: true, message: "请选择图片", trigger: "blur" }]
      },
      imageFile: null,
      rules: {
        type: [{ required: true, message: "请选择分类", trigger: "blur" }],
        rank: [{ required: true, message: "请输入权重值", trigger: "blur" }],
        // orderank: [{ required: true, message: "请输入订单权重值", trigger: "blur" }],
        title: [{ required: true, message: "请输入标题", trigger: "blur" }]
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getAggregationDetail();
  },
  methods: {
    confirmSelection() {
      if (this.multipleSelection != null && this.multipleSelection.length > 0) {
        if (this.formData.categoryList == null) {
          this.formData.categoryList = [];
        }
        if (this.formData.type == 5) {
          this.multipleSelection.forEach(item => {
            var model = {
              itemId: item.id,
              title: item.name,
              image: item.photo,
              url: item.url,
              sysID: ""
            };
            this.formData.categoryList.push(model);
          });
        } else {
          this.multipleSelection.forEach(item => {
            var model = {
              itemId: item.id,
              title: item.name,
              image: item.icon,
              url: item.url,
              sysID: ""
            };
            this.formData.categoryList.push(model);
          });
        }
      }
      this.dialogSelectTableVisible = false;
    },
    cancelSelection() {
      this.$refs.multipleTable.clearSelection();
    },
    handleSelectionChange(val) {
      this.multipleSelection = val;
    },
    editCategoryItem(row, index) {
      this.editItemModel = row;
      this.editItemModel.update = true;
      this.editItemModel.index = index;
      this.dialogSelectTableVisible = false;
      this.dialogAddCategoryVisible = true;
    },
    cancelEdit() {
      this.dialogAddCategoryVisible = false;
      this.dialogSelectTableVisible = false;
    },
    async saveEdit() {
      var sysData = await this.$refs.editSys.getSysfunctionData();
      this.$refs.editItemModel.validate(valid => {
        if (valid) {
          var itemModel = {
            itemId: "",
            title: this.editItemModel.title,
            url: sysData.Url,
            sysID: sysData.SysId,
            image: this.editItemModel.image
          };

          if (!this.editItemModel.update) {
            this.formData.categoryList.push(itemModel);
          } else {
            this.formData.categoryList.forEach((item, index) => {
              if (index == this.editItemModel.index) {
                item.title = itemModel.title;
                item.url = itemModel.url;
                item.sysID = itemModel.sysID;
                item.image = itemModel.image;
              }
            });
          }
          this.dialogAddCategoryVisible = false;
        }
      });
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    changeSelectType(e) {
      console.log(e);
      this.formData.categoryList = [];
    },
    addCategoryList() {
      if (this.formData.type <= 0) {
        this.$message.error("请先选择分类");
        return false;
      }

      if (this.formData.type > 5 || this.formData.type == 3 || this.formData.type == 4) {
        this.editItemModel = {
          itemId: "",
          title: "",
          image: "",
          url: "",
          sysID: ""
        };
        this.dialogSelectTableVisible = false;
        this.dialogAddCategoryVisible = true;
      } else {
        this.getLogList(1);
        this.dialogSelectTableVisible = true;
        this.dialogAddCategoryVisible = false;
      }
    },
    logPaginationFunc(e) {
      this.selectCategoryTable.pageIndex = e.page;
      this.selectCategoryTable.pageSize = e.limit;
      this.selectCategoryTable.listLoading = true;
      this.getLogList();
    },
    getLogList(index) {
      if (index) {
        this.selectCategoryTable.pageIndex = index;
        this.selectCategoryTable.listLoading = true;
      }
      GetClassificationDetailList({
        type: this.formData.type,
        pageIndex: this.selectCategoryTable.pageIndex,
        pageSize: this.selectCategoryTable.pageSize
      }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.selectCategoryTable.listLoading = false;
          this.selectCategoryTableData = _.cloneDeep(response.d.data.data); // response.d.data.data;
          this.selectCategoryTable.total = response.d.data.totalCount;
          this.selectCategoryTableData.forEach(item => {
            if (item.type == 5) {
              item.url = `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/Lease/LeaseItemsList?lid=${item.id}`;
            } else if (item.type == 1 || item.type == 2) {
              item.url = `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/wxhj/serviceDetail?id=${item.id}`;

              if (item.noDetail != null && item.noDetail == true) {
                item.url = "";
              }
            }
          });
          this.dialogSelectTableVisible = true;
          this.dialogAddCategoryVisible = false;
        }
      });
    },
    //排序-上
    moveUpFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index - 1, 1, modelList[index])[0];
    },
    //排序-下
    moveDownFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index + 1, 1, modelList[index])[0];
    },
    getAggregationDetail() {
      var self = this;
      if (self.formData.id <= 0) {
        return;
      }
      GetAggregationDetail({ id: self.formData.id }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.formData = response.d.data;
        }
      });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          this.formData.mallID = this.mallId;
          debugger;
          SaveServiceAggregation(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$router.go(-1);
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>

</style>