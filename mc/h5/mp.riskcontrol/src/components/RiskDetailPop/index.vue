<template>
  <!-- 最外层容器，适配popover宽度 -->
  <div class="risk-detail-wrapper">
    <el-table
      :data="riskLevelList"
      stripe
      fit
      size="small"
      :show-header="true"
      :cell-style="{ padding: '12px 20px' }"
      :header-cell-style="{ background: '#ffffff', color: '#303133', padding: '5px 20px' }"
    >
      <!-- 第一列：用户风险等级 -->
      <el-table-column prop="levelInfo" label="用户风险等级" width="140">
        <template #default="{ row }">
          <div class="level-tag" :class="row.tagClass">
            <span class="tag-num">{{ row.level }}</span>
            <span class="tag-text">{{ row.levelName }}</span>
          </div>
        </template>
      </el-table-column>

      <!-- 第二列：风险描述 -->
      <el-table-column prop="desc" label="风险描述" width="360">
        <template #default="{ row }">
          <div class="desc-content">
            <div class="desc-title">{{ row.title }}</div>
            <div class="desc-text">{{ row.desc }}</div>
          </div>
        </template>
      </el-table-column>

      <!-- 第三列：典型特征（示例） -->
      <el-table-column prop="feature" label="典型特征（示例）" width="300">
        <template #default="{ row }">
          <div class="feature-content" :class="row.tagClass">
            <div class="feature-title">典型行为表现：</div>
            <div class="feature-list">
              <div class="feature-list-li" v-for="(item, idx) in row.featureList" :key="idx">
                {{ item }}
              </div>
            </div>
          </div>
        </template>
      </el-table-column>

      <!-- 第四列：系统处置建议 -->
      <el-table-column v-if="props.showSuggest" prop="suggest" label="系统处置建议" width="220">
        <template #default="{ row }">
          <div class="suggest-content">
            <div v-html="row.suggest"></div>
          </div>
        </template>
      </el-table-column>
    </el-table>
  </div>
</template>

<script setup lang="ts">
  import { ref } from 'vue';

  const props = defineProps({
    showSuggest: {
      type: Boolean,
      default: false,
    },
  });

  // 1:1 完全还原图片文案、等级顺序、内容
  const riskLevelList = ref([
    // 5级 高风险-黑产
    {
      level: 5,
      levelName: '高风险',
      tagClass: 'level-5',
      title: '黑产',
      desc: '存在明确的黑产牟利或恶意技术攻击行为，严重破坏系统规则并获取规则外的权益。或处于系统黑名单内。',
      featureList: [
        '为 10 个不同的车牌缴费并使用权益',
        '在系统产生行为时的IP为云服务厂商 IP 段',
        '处于系统黑名单内',
      ],
      featureClass: 'feature-content-red',
      suggest: '<div class="highlight-title"><span class="highlight-red">全部</span> 拦截</div>',
    },
    // 4级 中高风险-疑似黑产
    {
      level: 4,
      levelName: '中高风险',
      tagClass: 'level-4',
      title: '疑似黑产',
      desc: '用户表现出明显的群体性、工具化操作特征，其身份信息与交互链路存在多处伪装痕迹，具有极高的欺诈风险。',
      featureList: [
        '有 2 笔拍照积分伪造票据记录',
        '手机号为虚拟号段',
        '同一手机号使用多个微信号登录',
      ],
      featureClass: 'feature-content-orange',
      suggest:
        '<div class="highlight-title"><span class="highlight-orange">全部/部分</span> 拦截</div>',
    },
    // 3级 中风险-羊毛党
    {
      level: 3,
      levelName: '中风险',
      tagClass: 'level-3',
      title: '羊毛党',
      desc: '用户存在明显的非正常获利倾向，通过利用业务规则偏差或反复变更身份信息，获取超出常规范围的营销资源。',
      featureList: [
        '停车使用权益缴费，但为异地缴费',
        '同一手机号反复注册、注销',
        '短期多地登录',
        '短期内大量退单',
      ],
      featureClass: 'feature-content-yellow',
      suggest:
        '<div class="highlight-title">触发 <span class="highlight-yellow">强制验证</span></div>(如：行为验证-复杂图形)',
    },
    // 2级 中低风险-待观察用户
    {
      level: 2,
      levelName: '中低风险',
      tagClass: 'level-2',
      title: '待观察用户',
      desc: '用户行为偏离常规画像，触发单点预警信号，需通过持续监测以排除潜在风险或识别身份异常。',
      featureList: ['异地登录', '新注册用户主动领取大量权益'],
      featureClass: 'feature-content-blue',
      suggest:
        '<div class="highlight-title">触发一次 <span class="highlight-blue">轻量验证</span></div>(如：行为验证-简单图形)',
    },
    // 1级 安全用户
    {
      level: 1,
      levelName: '安全',
      tagClass: 'level-1',
      title: '安全用户',
      desc: '用户行为特征高度符合正常业务逻辑，无任何风险信号，或处于系统白名单保护内。',
      featureList: ['无任何异常操作记录', '处于系统白名单保护内'],
      featureClass: 'feature-content-gray',
      suggest: '<div class="highlight-title"><span>全流程无任何拦截或验证</span></div>',
    },
  ]);
</script>

<style lang="scss">
  .risk-detail-wrapper {
    width: 100%;
    /* 风险等级标签样式 1:1还原 */
    .level-tag {
      display: flex;
      align-items: center;
      gap: 6px;
      width: 100%;
    }
    .tag-num {
      width: 22px;
      height: 22px;
      border-radius: 4px;
      color: #fff;
      font-size: 12px;
      font-weight: bold;
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .tag-text {
      font-size: 13px;
    }

    /* 各级别标签颜色完全对应原图 */
    .level-5 .tag-num {
      background: #ff4d3f;
    }
    .level-5 .tag-text {
      color: #303133;
      font-weight: bold;
    }

    .level-4 .tag-num {
      background: #ff8b17;
    }
    .level-4 .tag-text {
      color: #303133;
      font-weight: bold;
    }

    .level-3 .tag-num {
      background: #e0ba08;
    }
    .level-3 .tag-text {
      color: #303133;
      font-weight: bold;
    }

    .level-2 .tag-num {
      background: #46aaff;
    }
    .level-2 .tag-text {
      color: #303133;
      font-weight: bold;
    }

    .level-1 .tag-num {
      background: #70d339;
    }
    .level-1 .tag-text {
      color: #303133;
      font-weight: bold;
    }

    /* 风险描述列样式 */
    .desc-content {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }
    .desc-title {
      font-size: 14px;
      font-weight: bold;
      color: #303133;
    }
    .desc-text {
      font-size: 12px;
      color: #909399;
      line-height: 1.5;
    }

    /* 典型特征列样式 */
    .feature-content {
      display: flex;
      flex-direction: column;
      gap: 4px;
      line-height: 1;
    }
    .feature-title {
      font-size: 14px;
      font-weight: bold;
      line-height: 1;
    }
    .level-5 .feature-title,
    .level-5 .feature-list {
      color: #ff4d3f;
    }
    .level-4 .feature-title,
    .level-4 .feature-list {
      color: #ff8b17;
    }
    .level-3 .feature-title,
    .level-3 .feature-list {
      color: #e0ba08;
    }
    .level-2 .feature-title,
    .level-2 .feature-list {
      color: #46aaff;
    }
    .level-1 .feature-title,
    .level-1 .feature-list {
      color: #70d339;
    }

    .feature-list {
      line-height: 1;
      color: #333;
      .feature-list-li {
        position: relative;
        font-size: 12px;
        line-height: 1.5;
        padding-left: 10px;
        &::before {
          content: '*';
          position: absolute;
          left: 0px;
          top: 4px;
          transform: scale(1.5);
          font-size: 12px;
        }
      }
    }

    /* 处置建议列样式 */
    .suggest-content {
      font-size: 13px;
      line-height: 1.5;
    }
    .highlight-title {
      font-size: 14px;
      font-weight: bold;
    }
    .highlight-red {
      color: #f53f3f;
    }
    .highlight-orange {
      color: #ff7d00;
    }
    .highlight-yellow {
      color: #e6b800;
    }
    .highlight-blue {
      color: #409eff;
    }
  }
</style>
