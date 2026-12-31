<template>
  <div class="custom-banner-manager">
    <!-- 添加轮播图按钮 -->
    <div class="manager-header">
      <el-button type="primary" @click="handleAdd" icon="el-icon-plus">
        添加轮播图
      </el-button>
    </div>

    <!-- 轮播图列表 -->
    <el-table :data="bannerList" class="banner-table" v-loading="loading">
      <el-table-column prop="Title" label="标题">
        <template slot-scope="{ row }">
          <span>{{ row.Title || '-' }}</span>
        </template>
      </el-table-column>
      
      <el-table-column prop="Photo" label="缩略图">
        <template slot-scope="{ row }">
          <img 
            v-if="row.Photo" 
            :src="formatImgUrl(row.Photo, 80, 80)" 
            style="width: 60px; height: 60px; object-fit: cover; border-radius: 4px;"
          />
          <span v-else>-</span>
        </template>
      </el-table-column>
      
      <el-table-column prop="SystemDesc" label="打开内容">
        <template slot-scope="{ row }">
          <el-tooltip :content="row.SystemDesc || row.Url || '-'" placement="top">
            <span class="text-ellipsis">{{ row.SystemDesc || row.Url || '-' }}</span>
          </el-tooltip>
        </template>
      </el-table-column>
      
      <el-table-column label="位置顺序" align="center">
        <template slot-scope="{ $index }">
          <el-button
            type="primary"
            icon="el-icon-top"
            circle
            size="small"
            :disabled="$index === 0"
            @click="moveUp($index)"
            title="上移"
          >
          </el-button>
          <el-button
            type="primary"
            icon="el-icon-bottom"
            circle
            size="small"
            :disabled="$index === bannerList.length - 1"
            @click="moveDown($index)"
            title="下移"
          >
          </el-button>
        </template>
      </el-table-column>
      
      <el-table-column label="操作" align="center">
        <template slot-scope="{ row, $index }">
          <el-button type="text" size="small" @click="handleEdit(row, $index)">
            编辑
          </el-button>
          <el-button type="text" size="small" @click="handleDelete($index)" style="color: #f56c6c;">
            删除
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <!-- 编辑轮播图 Dialog -->
    <el-dialog
      :title="dialogTitle"
      :visible.sync="dialogVisible"
      width="600px"
      :close-on-click-modal="false"
      @close="handleDialogClose"
      v-if="dialogVisible"
    >
      <el-form 
        ref="bannerForm" 
        :model="bannerForm" 
        label-width="100px"
        :rules="bannerRules"
      >
        <el-form-item label="标题：" prop="Title">
          <el-input 
            v-model="bannerForm.Title" 
            placeholder="请输入轮播图标题"
            maxlength="50"
            show-word-limit
          />
        </el-form-item>
        
        <el-form-item label="图片：" prop="Photo">
          <custom-upload
            :height="recommendedSize.height"
            :width="recommendedSize.width"
            :check="false"
            :ShowSty="{
              width: Math.round(recommendedSize.width / 4),
              height: Math.round(recommendedSize.height / 4)
            }"
            fKey="Photo"
            v-model="bannerForm"
          />
          <div class="upload-tip">
            建议上传图片尺寸为 {{ recommendedSize.width }}×{{ recommendedSize.height }}px 的图片
          </div>
        </el-form-item>
        
        <el-form-item label="打开内容：" prop="SystemId">
          <custom-system
            ref="customSystem"
            :sysId="bannerForm.SystemId"
            v-model="bannerForm.SystemId"
          />
        </el-form-item>
      </el-form>
      
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="handleSave" :loading="saveLoading">
          保 存
        </el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { formatImgUrl } from "@/utils";
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";

export default {
  name: "custom-banner-manager",
  components: {
    customUpload,
    customSystem
  },
  props: {
    // 轮播图数据
    value: {
      type: Array,
      default: () => []
    },
    // 推荐图片尺寸
    recommendedSize: {
      type: Object,
      default: () => ({
        width: 750,
        height: 1020
      })
    },
    // 是否显示加载状态
    loading: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      bannerList: [],
      dialogVisible: false,
      dialogTitle: '',
      saveLoading: false,
      currentEditIndex: -1,
      bannerForm: {
        Title: '',
        Photo: '',
        SystemId: '',
        Url: '',
        SystemDesc: '',
        CmsType: 0,
        ResDesc: ''
      },
      bannerRules: {
        Photo: [
          { required: true, message: '请上传轮播图图片', trigger: 'blur' }
        ]
      }
    };
  },
  computed: {
    // 双向绑定
    bannerData: {
      get() {
        return this.value || [];
      },
      set(val) {
        this.$emit('input', val);
      }
    }
  },
  watch: {
    value: {
      handler(newVal) {
        this.bannerList = [...(newVal || [])];
      },
      immediate: true,
      deep: true
    },
    // bannerList: {
    //   handler(newVal) {
    //     this.$emit('input', [...newVal]);
    //     this.$emit('change', [...newVal]);
    //   },
    //   deep: true
    // }
  },
  methods: {
    formatImgUrl,
    
    // 添加轮播图
    handleAdd() {
      this.currentEditIndex = -1;
      this.bannerForm = {
        Title: '',
        Photo: '',
        SystemId: '',
        Url: '',
        SystemDesc: '',
        CmsType: 0,
        ResDesc: ''
      };
      this.dialogTitle = '添加轮播图';
      this.dialogVisible = true;
      // 确保组件渲染完成后再清空验证
      this.$nextTick(() => {
        if (this.$refs.bannerForm) {
          this.$refs.bannerForm.clearValidate();
        }
      });
    },
    
    // 编辑轮播图
    handleEdit(row, index) {
      this.currentEditIndex = index;
      this.bannerForm = {
        Title: row.Title || '',
        Photo: row.Photo || '',
        SystemId: row.SystemId || '',
        Url: row.Url || '',
        SystemDesc: row.SystemDesc || '',
        CmsType: row.CmsType || 0,
        ResDesc: row.ResDesc || ''
      };
      this.dialogTitle = '编辑轮播图';
      this.dialogVisible = true;
      // 确保组件渲染完成后再设置数据
      this.$nextTick(() => {
        if (this.$refs.bannerForm) {
          this.$refs.bannerForm.clearValidate();
        }
      });
    },
    
    // 删除轮播图
    handleDelete(index) {
      this.$confirm('确定要删除这个轮播图吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        this.bannerList.splice(index, 1);
        this.$message.success('删除成功');
        this.$emit('change', [...this.bannerList]);
      }).catch(() => {});
    },
    
    // 上移
    moveUp(index) {
      if (index > 0) {
        const temp = this.bannerList[index];
        this.$set(this.bannerList, index, this.bannerList[index - 1]);
        this.$set(this.bannerList, index - 1, temp);
      }
      this.$emit('change', [...this.bannerList]);
    },
    
    // 下移
    moveDown(index) {
      if (index < this.bannerList.length - 1) {
        const temp = this.bannerList[index];
        this.$set(this.bannerList, index, this.bannerList[index + 1]);
        this.$set(this.bannerList, index + 1, temp);
      }
      this.$emit('change', [...this.bannerList]);
    },
    
    // 保存轮播图
    async handleSave() {
      this.$refs.bannerForm.validate(async (valid) => {
        if (!valid) {
          return;
        }
        this.saveLoading = true;
        try {
          let bannerData = {
            Title: this.bannerForm.Title,
            Photo: this.bannerForm.Photo,
            SystemId: this.bannerForm.SystemId,
            Url: '',
            SystemDesc: ''
          };
          // 尝试获取系统功能数据
          try {
            // 检查 custom-system 组件是否存在
            if (!this.$refs.customSystem) {
              throw new Error('custom-system 组件未找到');
            }
            // 检查组件是否有 getSysfunctionData 方法
            if (typeof this.$refs.customSystem.getSysfunctionData !== 'function') {
              throw new Error('custom-system 组件缺少 getSysfunctionData 方法');
            }
            
            
            // 获取系统功能数据
            const sysData = await this.$refs.customSystem.getSysfunctionData();
            console.log("接口返回值",sysData)
            // 检查返回的数据是否完整
            if (!sysData) {
              throw new Error('系统功能数据返回为空');
            }
            bannerData.SystemId = sysData.SysId;
            if (!sysData.Url) {
              throw new Error('系统功能数据缺少 Url 字段');
            }
            bannerData.Url = sysData.Url;
            bannerData.SystemDesc = sysData.ResDesc || sysData.Url;
          } catch (sysError) {
            // 如果没有系统功能数据，只保存基础信息
            bannerData.Url = this.bannerForm.Url || '';
            bannerData.SystemDesc = this.bannerForm.Title || '';
            bannerData.SystemId = this.bannerForm.SystemId || '';
          }
          console.log('保存轮播图数据:', bannerData);
          if (this.currentEditIndex >= 0) {
            // 编辑模式
            this.$set(this.bannerList, this.currentEditIndex, bannerData);
          } else {
            // 添加模式
            this.bannerList.push(bannerData);
          }
          
          this.dialogVisible = false;
          
        } catch (error) {
          console.error('保存轮播图失败:', error);
          this.$message.error(`保存失败：${error.message}`);
        } finally {
          console.log('保存加载状态结束');
          //this.dialogVisible = false;
          this.saveLoading = false;
          this.$emit('change', [...this.bannerList]);
        }
      });
    },

    
    // 关闭对话框
    handleDialogClose() {
      if (this.$refs.bannerForm) {
        this.$refs.bannerForm.resetFields();
      }
      this.bannerForm = {
        Title: '',
        Photo: '',
        SystemId: '',
        Url: '',
        SystemDesc: '',
        CmsType: 0,
        ResDesc: ''
      };
    }
  }
};
</script>

<style lang="scss" scoped>
.custom-banner-manager {
  .manager-header {
    margin-bottom: 20px;
  }
  
  .banner-table {
    .text-ellipsis {
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      max-width: 200px;
      display: inline-block;
    }
    
    // 位置顺序按钮样式
    &::v-deep .el-table__body {
      .el-button--primary {
        margin: 0 2px;
        padding: 5px;
        font-size: 12px;
        
        &:hover:not(:disabled) {
          background-color: #409EFF;
          border-color: #409EFF;
        }
        
        &:disabled {
          background-color: #f5f7fa;
          border-color: #e4e7ed;
          color: #c0c4cc;
        }
      }
    }
  }
  
  .upload-tip {
    margin-top: 8px;
    color: #909399;
    font-size: 12px;
  }
}
</style>