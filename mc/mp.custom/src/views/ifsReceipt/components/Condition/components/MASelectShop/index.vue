<template>
  <div>
    <el-dialog
      :title="title"
      :visible.sync="showModal"
      width="90%"
      top="10vh"
      :before-close="handleCloseModal"
      append-to-body
      :close-on-click-modal="false"
    >
      <div class="custom-tabs" :style="gradientStyle">
        <div class="tabs-header" v-if="subProject.length > 1">
          <div class="tabs-nav-wrap">
            <span v-if="showPrevMore" class="tabs-nav-prev" @click="handlePrev">
              <i class="el-icon-arrow-left"></i>
            </span>
            <span v-if="showNextMore" class="tabs-nav-next" @click="handleNext">
              <i class="el-icon-arrow-right"></i>
            </span>
            <div class="tabs-nav-scroll" ref="navScroll">
              <div class="tabs-nav" ref="nav" :style="{ transform: `translateX(${navOffset}px)` }">
                <div
                  v-for="(item, index) in subProject.slice(0, maxDisplayedTabs)"
                  :key="item.mallID"
                  class="tab-item"
                  :class="{ active: currentMallId === item.mallID + '' }"
                  @click="handleTabClick(item.mallID + '')"
                >
                  {{ item.mallName }}
                </div>
                <el-dropdown
                  v-if="subProject.length > maxDisplayedTabs"
                  @command="handleMoreSelect"
                  trigger="click"
                  class="more-dropdown"
                >
                  <span class="more-text">
                    更多
                    <i class="el-icon-arrow-down el-icon--right"></i>
                  </span>
                  <el-dropdown-menu slot="dropdown">
                    <el-dropdown-item
                      v-for="item in subProject.slice(maxDisplayedTabs)"
                      :key="item.mallID"
                      :command="item.mallID + ''"
                      :class="{ 'is-active': currentMallId === item.mallID + '' }"
                    >
                      {{ item.mallName }}
                    </el-dropdown-item>
                  </el-dropdown-menu>
                </el-dropdown>
              </div>
            </div>
          </div>
        </div>
        <div class="tabs-content">
          <div
            class="custom-scroll-bar"
            v-for="(item, index) in subProject"
            :key="item.mallID"
            v-show="currentMallId === item.mallID + ''"
          >
            <shop-box
              v-if="activeComponents[item.mallID]"
              :mallId="item.mallID"
              :multiple="isMultiple"
              :ref="'shopBox' + index"
              @single-select="handleSingleSelect"
            />
          </div>
        </div>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button round type="primary" @click="handleConfirm" v-if="showConfirmBtn"
          >确 定</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>

<script>
import ShopBox from "./ShopBox.vue";

export default {
  name: "SelectShop",
  components: {
    ShopBox
  },
  props: {
    title: {
      type: String,
      default: "选择商户"
    },
    status: {
      type: [Number, String],
      default: ""
    },
    data: {
      type: Array,
      default: () => []
    },
    showConfirmBtn: {
      type: Boolean,
      default: true
    },
    showCancelBtn: {
      type: Boolean,
      default: true
    },
    showDeleteBtn: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      navOffset: 0,
      showPrevMore: false,
      showNextMore: false,
      activeComponents: {},
      showModal: false,
      currentMallId: "",
      isMultiple: true,
      itemRefs: [],
      maxDisplayedTabs: 5
    };
  },
  computed: {
    // 获取全局store信息
    globalStore() {
      return this.$store.getters || {};
    },
    isGroupProject() {
      return false; // this.globalStore.isGroupProject || false
    },
    mallInfo() {
      return this.globalStore.mallInfo || {};
    },
    // 集团商场
    subProjs() {
      return [];
    },
    // 单商场
    singleProjs() {
      if (this.mallInfo) {
        return [{ mallID: this.mallInfo.MallID, mallName: this.mallInfo.MallName }];
      }
      return [];
    },
    subProject() {
      return this.isGroupProject ? this.subProjs : this.singleProjs;
    },
    gradientStyle() {
      return {
        "--before-opacity": this.showPrevMore ? 1 : 0,
        "--after-opacity": this.showNextMore ? 1 : 0
      };
    }
  },
  watch: {
    subProject: {
      handler() {
        if (this.subProject.length > 0 && !this.currentMallId) {
          this.currentMallId = this.subProject[0].mallID + "";
        }
      },
      immediate: true
    }
  },
  mounted() {
    this.$nextTick(() => {
      setTimeout(() => {
        this.updateNavScroll();
      }, 1000);
    });
    window.addEventListener("resize", this.handleResize);
  },
  beforeDestroy() {
    window.removeEventListener("resize", this.handleResize);
  },
  methods: {
    init(options = {}) {
      this.isMultiple = options.isMultiple !== false;
      this.showModal = true;
      const currentId = this.currentMallId;
      if (currentId) {
        this.$set(this.activeComponents, currentId, true);
        this.scrollTop();
      }
    },

    handleCloseModal() {
      this.showModal = false;
      // 重置选中态
      this.getAllShopBoxRefs().forEach(ref => {
        if (ref && ref.resetSelectData) {
          ref.resetSelectData();
        }
      });
    },

    handleConfirm() {
      this.showModal = false;

      // 获取选中的商户数据
      const shopData = [];
      this.getAllShopBoxRefs().forEach(ref => {
        if (ref && ref.getSelectData) {
          const subArr = ref.getSelectData();
          shopData.push(...subArr);
        }
      });

      // 重置选中态
      this.getAllShopBoxRefs().forEach(ref => {
        if (ref && ref.resetSelectData) {
          ref.resetSelectData();
        }
      });

      this.$emit("select-info", { data: shopData, isMultiple: this.isMultiple });
    },

    scrollTop() {
      // 在下一个事件循环中重置滚动条位置
      this.$nextTick(() => {
        const resultElements = document.querySelectorAll(".s-result");
        resultElements.forEach(el => {
          el.scrollTop = 0;
        });
      });
    },

    handleTabClick(mallId) {
      this.currentMallId = mallId;
      this.$set(this.activeComponents, mallId, true);
      this.scrollTop();
    },

    handleSingleSelect(selectedMallId) {
      if (!this.isMultiple) {
        this.getAllShopBoxRefs().forEach((ref, index) => {
          const mallId = this.subProject[index].mallID;
          if (mallId !== selectedMallId && ref && ref.resetSelectData) {
            ref.resetSelectData();
          }
        });
      }
    },

    handleMoreSelect(mallId) {
      this.currentMallId = mallId;
      this.$set(this.activeComponents, mallId, true);
      this.scrollTop();
    },

    updateNavScroll() {
      if (!this.$refs.nav || !this.$refs.navScroll) return;

      const navWidth = this.$refs.nav.offsetWidth;
      const containerWidth = this.$refs.navScroll.offsetWidth;
      const currentOffset = Math.abs(this.navOffset);

      // 只有当内容宽度大于容器宽度时才显示按钮
      const shouldShowButtons = navWidth > containerWidth;

      this.showPrevMore = shouldShowButtons && currentOffset > 0;
      this.showNextMore = shouldShowButtons && navWidth - containerWidth - currentOffset > 20;

      // 处理边界情况
      if (!shouldShowButtons) {
        this.navOffset = 0;
      } else if (currentOffset > navWidth - containerWidth) {
        // 防止过度滚动
        this.navOffset = -(navWidth - containerWidth);
      }
    },

    handleNext() {
      if (!this.$refs.nav || !this.$refs.navScroll) return;
      const navWidth = this.$refs.nav.offsetWidth;
      const containerWidth = this.$refs.navScroll.offsetWidth;
      const currentOffset = Math.abs(this.navOffset);

      // 每次滚动固定距离或剩余距离
      const scrollDistance = Math.min(
        containerWidth / 2,
        navWidth - containerWidth - currentOffset
      );
      this.navOffset = -(currentOffset + scrollDistance);
      this.updateNavScroll();
    },

    handlePrev() {
      if (!this.$refs.navScroll) return;
      const containerWidth = this.$refs.navScroll.offsetWidth;
      const currentOffset = Math.abs(this.navOffset);

      // 每次滚动固定距离或剩余距离
      const scrollDistance = Math.min(containerWidth / 2, currentOffset);
      this.navOffset = -(currentOffset - scrollDistance);
      this.updateNavScroll();
    },

    handleResize() {
      this.updateNavScroll();
    },

    getAllShopBoxRefs() {
      const refs = [];
      this.subProject.forEach((item, index) => {
        const ref = this.$refs["shopBox" + index];
        if (ref && ref[0]) {
          refs.push(ref[0]);
        }
      });
      return refs;
    }
  }
};
</script>

<style lang="scss" scoped>
.el-dropdown-menu__item {
  &.is-active {
    color: #409eff;
    background-color: #ecf5ff;
  }
}

.custom-tabs {
  .tabs-header {
    border-bottom: 2px solid #e4e7ed;
    position: relative;
  }

  .tabs-nav-wrap {
    overflow: hidden;
    margin-bottom: -1px;
    position: relative;

    &::before,
    &::after {
      content: "";
      position: absolute;
      top: 0;
      bottom: 0;
      width: 30px;
      z-index: 1;
      pointer-events: none;
      transition: opacity 0.3s;
    }

    &::before {
      left: 0;
      background: linear-gradient(to right, #fff, rgba(255, 255, 255, 0));
      opacity: var(--before-opacity);
    }

    &::after {
      right: 0;
      background: linear-gradient(to left, #fff, rgba(255, 255, 255, 0));
      opacity: var(--after-opacity);
    }
  }

  .tabs-nav-scroll {
    overflow: hidden;
    white-space: nowrap;
  }

  .tabs-nav-prev,
  .tabs-nav-next {
    position: absolute;
    cursor: pointer;
    line-height: 40px;
    font-size: 18px;
    color: #909399;
    width: 20px;
    text-align: center;
    z-index: 2;

    &:hover {
      color: #409eff;
    }
  }

  .tabs-nav-prev {
    left: 0;
  }

  .tabs-nav-next {
    right: 0;
  }

  .tabs-nav {
    position: relative;
    transition: transform 0.3s ease-in-out;
    white-space: nowrap;
    display: inline-block;
  }

  .tab-item {
    padding: 0 20px;
    height: 40px;
    box-sizing: border-box;
    line-height: 40px;
    display: inline-block;
    list-style: none;
    font-size: 14px;
    font-weight: 500;
    color: #303133;
    position: relative;
    cursor: pointer;

    &:hover {
      color: #409eff;
    }

    &.active {
      color: #409eff;
      border-bottom: 2px solid #409eff;
    }
  }

  .more-text {
    font-size: 14px;
    color: #303133;
    cursor: pointer;
    display: inline-flex;
    align-items: center;
    padding: 0 20px;
    height: 40px;

    &:hover {
      color: #409eff;
    }
  }
}

.tabs-content {
  padding: 15px 0;
}

.dialog-footer {
  text-align: right;
}
</style>
