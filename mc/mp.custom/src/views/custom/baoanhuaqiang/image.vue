<template>
  <div class="mg-box">
    <div class="mg-con-box">
      <div class="image-container" v-loading="loading">
        <!-- 走马灯展示图片 -->
        <div v-if="!loading && !error && imageList && imageList.length > 0">
          <el-carousel
            :interval="4000"
            :arrow="imageList.length > 1 ? 'hover' : 'never'"
            :indicator-position="imageList.length > 1 ? 'outside' : 'none'"
            height="700px"
            class="image-carousel"
          >
            <el-carousel-item v-for="(image, index) in imageList" :key="index">
              <div class="carousel-image-container">
                <el-image
                  fit="contain"
                  :preview-src-list="imageList"
                  :src="image"
                  :alt="`图片${index + 1}`"
                  @error="handleImageError"
                  @load="handleImageLoad"
                  class="carousel-image"
                />
              </div>
            </el-carousel-item>
          </el-carousel>
        </div>

        <!-- 无图片提示 -->
        <div v-else-if="!loading && !error" class="no-images">
          <i class="el-icon-picture-outline"></i>
          <p>暂无图片数据</p>
        </div>

        <!-- 错误提示 -->
        <div v-if="error" class="error-message">
          <el-alert :title="error" type="error" :closable="false" show-icon> </el-alert>
          <el-button @click="fetchImageData" type="primary" style="margin-top: 10px;">
            重新加载
          </el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getOwnerVerifyRecordDetail } from "@/api/baoanhuaqiang-api";
import { formatImgUrl } from "@/utils";
export default {
  name: "ImageDisplay",
  data() {
    return {
      loading: false,
      error: null,
      imageList: [],
      recordId: null
    };
  },
  created() {
    this.init();
  },
  watch: {
    $route() {
      this.init();
    }
  },
  methods: {
    init() {
      // 从路由参数或查询参数获取ID
      this.recordId = this.$route.params.id || this.$route.query.id;
      if (this.recordId) {
        this.fetchImageData();
      } else {
        this.error = "缺少必要的ID参数";
      }
    },

    async fetchImageData() {
      if (!this.recordId) {
        this.error = "缺少必要的ID参数";
        return;
      }

      this.loading = true;
      this.error = null;

      try {
        const response = await getOwnerVerifyRecordDetail({
          id: this.recordId
        });

        if (response.d.bizCode === 1) {
          this.processImageData(response.d.data);
        } else {
          this.error = response.msg || "获取数据失败";
        }
      } catch (error) {
        console.error("获取图片数据失败:", error);
        this.error = "网络请求失败，请稍后重试";
      } finally {
        this.loading = false;
      }
    },

    processImageData(data) {
      // 根据接口文档，affixes字段包含附件地址（图片地址）
      this.imageList = [];

      if (data && data.affixes && Array.isArray(data.affixes)) {
        // 过滤空值并去重，然后使用formatImgUrl格式化图片URL
        const filteredUrls = [...new Set(data.affixes)].filter(url => url && url.trim());
        this.imageList = filteredUrls.map(url => formatImgUrl(url));
        console.log("%c ===>", "font-size:20px;color:#5c5c;", this.imageList);
      }
    },

    handleImageError(event) {
      console.error("图片加载失败:", event.target.src);
      // 可以设置默认图片或隐藏
      event.target.style.display = "none";
    },

    handleImageLoad(event) {
      console.log("图片加载成功:", event.target.src);
    }
  }
};
</script>

<style scoped>
.mg-box {
  padding: 20px;
}

.mg-tit-bar {
  margin-bottom: 20px;
}

.mg-tit-bar h1 {
  font-size: 24px;
  color: #333;
  margin: 0;
}

.mg-con-box {
  background: #fff;
  border-radius: 8px;
  padding: 20px;
}

.image-container {
  min-height: 200px;
}

.image-carousel {
  border-radius: 8px;
  overflow: hidden;
}

.carousel-image-container {
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #f5f5f5;
}

.carousel-image {
  width: 100%;
  height: 100%;
  object-fit: contain;
  display: block;
}

.image-count {
  text-align: center;
  margin-top: 15px;
  color: #666;
  font-size: 14px;
}

.no-images {
  text-align: center;
  padding: 60px 20px;
  color: #999;
}

.no-images i {
  font-size: 48px;
  margin-bottom: 15px;
  display: block;
}

.no-images p {
  margin: 0;
  font-size: 16px;
}

.error-message {
  text-align: center;
  padding: 20px;
}

/* 走马灯指示器样式优化 */
.image-carousel ::v-deep .el-carousel__indicators {
  margin-top: 15px;
}

.image-carousel ::v-deep .el-carousel__indicator {
  width: 12px;
  height: 12px;
}

.image-carousel ::v-deep .el-carousel__indicator.is-active .el-carousel__button {
  background-color: #409eff;
}

.image-carousel ::v-deep .el-carousel__button {
  width: 12px;
  height: 12px;
  border-radius: 50%;
  background-color: rgba(0, 0, 0, 0.3);
}

/* 走马灯箭头样式优化 */
.image-carousel ::v-deep .el-carousel__arrow {
  background-color: rgba(0, 0, 0, 0.5);
  border: none;
  width: 40px;
  height: 40px;
}

.image-carousel ::v-deep .el-carousel__arrow:hover {
  background-color: rgba(0, 0, 0, 0.7);
}

/* 响应式设计 */
@media (max-width: 768px) {
  .mg-box {
    padding: 10px;
  }

  .mg-con-box {
    padding: 15px;
  }

  .image-carousel {
    height: 300px !important;
  }

  .image-carousel ::v-deep .el-carousel__arrow {
    width: 30px;
    height: 30px;
  }
}
</style>
