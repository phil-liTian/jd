<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1 style="font-size: 18px">{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" :model="formData" label-width="120px" :rules="rules">
          <div class="portlet-title">储值卡基础管理</div>

          <el-form-item label="储值卡隐私协议" label-width="170px" prop="agreement">
            <quill-editor
              id="ydg01"
              ref="text"
              v-model="formData.agreement"
              class="myQuillEditor wd-600"
            />
          </el-form-item>

          <el-form-item label="首页头图设置：">
            <el-button type="primary" size="small" icon="el-icon-plus" @click="addCategoryList"
              >添加图片</el-button
            >
          </el-form-item>
          <el-form-item label="" prop="imageList" style="width: 1000px">
            <el-table :data="formData.imageList" style="width: 100%">
              <el-table-column prop="" label="编号">
                <template slot-scope="{ $index }">
                  {{ $index + 1 }}
                </template>
              </el-table-column>
              <el-table-column prop="title" label="标题"> </el-table-column>
              <el-table-column prop="image" label="缩略图">
                <template slot-scope="{ row }">
                  <el-image width="100" height="100" :src="formatImgUrl(row.image, 100, 100)">
                  </el-image>
                </template>
              </el-table-column>
              <el-table-column prop="IDNum" label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.imageList)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.imageList.length - 1"
                    @click="moveDownFuncItem($index, formData.imageList)"
                  ></el-button>
                </template>
              </el-table-column>
              <el-table-column prop="url" label="打开内容" width="180"> </el-table-column>
              <el-table-column label="操作" width="120">
                <template slot-scope="{ row, $index }">
                  <el-button type="text" size="small" @click="editCategoryItem(row, $index)"
                    >编辑</el-button
                  >
                  <el-button type="text" size="small" @click="formData.imageList.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
        </el-form>

        <el-divider></el-divider>
        <div class="top20">
          <el-button type="primary" @click="saveConfig()" size="medium" class="wd-80"
            >保 存</el-button
          >
          <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
        </div>
      </div>
    </div>

    <el-dialog
      :visible.sync="dialogAddCategoryVisible"
      title="编辑头图"
      v-if="dialogAddCategoryVisible"
    >
      <el-form
        :model="editItemModel"
        v-loading="confirmEditItemLoading"
        label-position="right"
        label-width="180px"
        ref="editItemModel"
        :rules="editItemRules"
      >
        <el-form-item label="标题：" prop="title" style="width: 85%">
          <el-input v-model="editItemModel.title"></el-input>
        </el-form-item>

        <el-form-item label="Icon：" prop="image">
          <custom-upload
            :height="420"
            :width="750"
            :check="false"
            :ShowSty="{
              width: 250,
              height: 120
            }"
            fKey="image"
            v-model="editItemModel"
          ></custom-upload>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传图片宽度尺寸为750*420PX的图片</span
          >
        </el-form-item>

        <el-form-item label="打开内容：" prop="sysID">
          <custom-system
            ref="editSys"
            :sysId="editItemModel.sysID"
            v-model="editItemModel.sysID"
          ></custom-system>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
          <el-button size="small" @click="cancelEdit()">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>
  
  <script>
import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import { formatImgUrl } from "@/utils";

import { GetStoredCardConfigByMallID, SaveStoredCardConfig } from "@/api/jinguanghua-api";

export default {
  components: {
    QuillEditor,
    customUpload,
    customSystem
  },
  data() {
    return {
      rules: {},
      formData: {
        id: 0,
        MallID: 0,
        agreement: "",
        imageList: []
      },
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
      options: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    addCategoryList() {
      this.editItemModel = {
        itemId: "",
        title: "",
        image: "",
        url: "",
        sysID: ""
      };
      this.dialogAddCategoryVisible = true;
    },
    editCategoryItem(row, index) {
      this.editItemModel = row;
      this.editItemModel.update = true;
      this.editItemModel.index = index;
      this.dialogAddCategoryVisible = true;
    },
    //排序-上
    moveUpFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index - 1, 1, modelList[index])[0];
    },
    //排序-下
    moveDownFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index + 1, 1, modelList[index])[0];
    },
    cancelEdit() {
      this.dialogAddCategoryVisible = false;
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
            this.formData.imageList.push(itemModel);
          } else {
            this.formData.imageList.forEach((item, index) => {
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
    saveConfig() {
      //   this.$refs.form.validate(valid => {
      //     if (valid) {
      debugger;
      this.formData.MallID = this.mallId;
      SaveStoredCardConfig(this.formData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message.success("保存成功");
            this.getConfig();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
      //     } else {
      //       return false;
      //     }
      //   });
    },
    getConfig() {
      GetStoredCardConfigByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.formData.id = res.d.data.id;
            this.formData.agreement = res.d.data.agreement != null ? res.d.data.agreement : "";
            this.formData.imageList = res.d.data.imageList;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    }
  },
  created() {
    // this.getConfig()
  }
};
</script>
  
  <style scoped>
.mg-search-box {
  margin-left: 60px;
  width: 67%;
}

.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}

.status2 {
  color: rgb(255, 0, 0);
}

.status1 {
  color: rgb(132, 135, 138);
}

.status1 {
  color: #00fb00;
}

.statusfalse {
  color: red;
}

.top20 {
  margin-top: 20px;
  margin-left: 170px;
  margin-bottom: 20px;
}

.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}
</style>