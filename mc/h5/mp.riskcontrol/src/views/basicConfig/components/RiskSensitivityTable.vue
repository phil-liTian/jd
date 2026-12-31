<template>
  <div class="sensitivity-table">
    <div class="sensitivity-table-header">
      <div>
        定义对用户 “多次违规” 行为的敏感程度。敏感度越高，越少的风险行为即可触发风险等级提升。
      </div>
      <div>下方表格为当前敏感度设置下的示例参考数据</div>
    </div>
    <div class="sensitivity-table-body">
      <div class="risk-sensitivity-table">
        <el-table
          :data="tableData"
          border
          class="risk-table"
          :header-cell-style="{
            background: '#f2f6fc',
            color: '#303133',
            fontWeight: '400',
            padding: '14px 5px',
          }"
        >
          <el-table-column label="用户命中风险策略得分" align="center">
            <template #header>
              <div class="col-header">用户命中风险策略得分</div>
            </template>
            <el-table-column label="" width="240">
              <template #header>
                <div class="col-desc">
                  数字代表用户命中策略后的得分<br />多个数字表示此用户命中多个风险策略
                </div>
              </template>
              <template #default="{ row }">
                <div class="score-list">
                  <span v-for="(s, idx) in row.scores" :key="idx" class="score-tag">
                    {{ s }}
                  </span>
                </div>
              </template>
            </el-table-column>
          </el-table-column>

          <el-table-column align="center">
            <template #header>
              <div class="col-header">用户风险等级</div>
            </template>
            <el-table-column
              label="用户风险等级"
              align="center"
              prop="low"
              :class-name="sensitivityType === 'low' ? 'highlight-col highlight-col-low' : ''"
            >
              <template #header>
                <div :class="['col-header', sensitivityType === 'low' ? 'active-header' : '']">
                  低敏感度
                </div>
              </template>
              <template #default="{ row }">
                <span :class="['risk-level', sensitivityType === 'low' ? 'active-level' : '']">
                  {{ row.low }}级
                </span>
              </template>
            </el-table-column>

            <el-table-column
              align="center"
              prop="medium"
              :class-name="sensitivityType === 'medium' ? 'highlight-col highlight-col-medium' : ''"
            >
              <template #header>
                <div :class="['col-header', sensitivityType === 'medium' ? 'active-header' : '']">
                  中敏感度
                </div>
              </template>
              <template #default="{ row }">
                <span :class="['risk-level', sensitivityType === 'medium' ? 'active-level' : '']">
                  {{ row.medium }}级
                </span>
              </template>
            </el-table-column>

            <el-table-column
              align="center"
              prop="high"
              :class-name="sensitivityType === 'high' ? 'highlight-col highlight-col-high' : ''"
            >
              <template #header>
                <div :class="['col-header', sensitivityType === 'high' ? 'active-header' : '']">
                  高敏感度
                </div>
              </template>
              <template #default="{ row }">
                <span :class="['risk-level', sensitivityType === 'high' ? 'active-level' : '']">
                  {{ row.high }}级
                </span>
              </template>
            </el-table-column>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref } from 'vue';

  type SensitivityType = 'low' | 'medium' | 'high';

  /* —— 1. 类型定义 —— */
  interface TableRow {
    scores: number[];
    high: number;
    medium: number;
    low: number;
  }

  const props = defineProps<{
    sensitivityType: SensitivityType;
  }>();

  /**
   * 计算用户最终风险等级
   * @param {number[]} scores 合并后的风险分数列表
   * @param {number} [sensitivity=0.3] 风险分数叠加敏感度
   * @param {number} [globalK=0.5] 全局缓冲系数K
   * @param {boolean} [debug=false] 是否打印核心计算逻辑示例
   * @returns {number} 最终风险等级
   */
  function calculateRiskLevel(scores, sensitivity = 0.3, globalK = 0.5, debug = false) {
    const MIN_RISK_SCORE = 2;
    const MAX_RISK_SCORE = 5;

    // 1. 入参格式化与校验
    const validScores = (Array.isArray(scores) ? scores : []).filter(score => {
      return Number.isInteger(score) && score >= MIN_RISK_SCORE && score <= MAX_RISK_SCORE;
    });

    // 2. 系数校验
    const validSensitivity =
      typeof sensitivity === 'number' && sensitivity > 0 && sensitivity <= 1 ? sensitivity : 0.3;
    const validGlobalK = typeof globalK === 'number' && globalK > 0 && globalK <= 1 ? globalK : 0.5;

    // 3. 无有效分数时返回最低风险等级
    if (validScores.length === 0) {
      if (debug) console.log('⚠️ 无有效风险分数，返回最低等级 2');
      return MIN_RISK_SCORE;
    }

    // —— 4. 核心计算逻辑 ——
    const baseScore = Math.max(...validScores);

    // 移除一个最大值
    const maxScoreIndex = validScores.indexOf(baseScore);
    const remainingScores = [...validScores];
    remainingScores.splice(maxScoreIndex, 1);

    const cumulativePenalty = remainingScores.reduce((total, current) => total + current, 0);
    const penaltyRaw = cumulativePenalty * validSensitivity * validGlobalK;
    const penaltyValue = Math.ceil(penaltyRaw); // 向上取整

    let finalRiskScore = baseScore + penaltyValue;
    let clampedRiskScore = Math.min(Math.max(finalRiskScore, MIN_RISK_SCORE), MAX_RISK_SCORE);

    // —— 5. 调试打印 (核心逻辑示例) ——
    if (debug) {
      console.log('========== 核心计算逻辑推演 ==========');
      console.log(`1. 输入有效分数: [${validScores.join(', ')}]`);
      console.log(`2. 确定基础分 (最大值): ${baseScore}`);
      console.log(`3. 剩余分数列表 (移除一个最大值): [${remainingScores.join(', ')}]`);
      console.log(`4. 计算累计惩罚: ${remainingScores.join(' + ')} = ${cumulativePenalty}`);
      console.log(
        `5. 计算惩罚值: ${cumulativePenalty} * ${validSensitivity} * ${validGlobalK} = ${penaltyRaw}`
      );
      console.log(`6. 惩罚值向上取整: ⌈${penaltyRaw}⌉ = ${penaltyValue}`);
      console.log(`7. 计算最终得分: ${baseScore} + ${penaltyValue} = ${finalRiskScore}`);
      console.log(`8. 边界限制 [2-5]: 输出 ${clampedRiskScore}`);
      console.log('======================================');
    }

    return clampedRiskScore;
  }

  /* —— 3. 数据状态与赋值方法 —— */

  // 初始为空数组
  let tableData = ref<TableRow[]>([]);

  // 系数配置映射
  const SENSITIVITY_MAP = {
    low: 0.2,
    medium: 0.3,
    high: 0.5,
  };

  /**
   * 初始化并填充 tableData
   * @param sourceList 原始分数列表数组
   */
  function populateTableData(sourceList: number[][]) {
    // 重置为空
    let data: TableRow[] = [];
    sourceList.forEach(scores => {
      const row: TableRow = {
        scores: scores,
        low: calculateRiskLevel(scores, SENSITIVITY_MAP.low),
        medium: calculateRiskLevel(scores, SENSITIVITY_MAP.medium),
        high: calculateRiskLevel(scores, SENSITIVITY_MAP.high),
      };
      data.push(row);
    });
    tableData.value = data;
  }

  /* —— 4. 使用示例 —— */

  // 你的原始数据源 (只包含 scores)
  const rawDataSources = [
    [2],
    [2, 2, 2, 2, 2],
    [3],
    [3, 2],
    [3, 3, 2],
    [3, 3, 3, 2],
    [3, 2, 2, 2, 2],
    [4, 3],
    [4, 4, 4],
    [4, 3, 3, 2, 2],
    [5, 3],
    [5, 4, 3, 2],
  ];

  // 调用方法进行赋值
  populateTableData(rawDataSources);
</script>

<style scoped lang="scss">
  // 主题色变量
  $color-high: #ff4749;
  $color-medium: #fa7f14;
  $color-low: #34cbbf;
  $color-primary: #409eff;
  $color-text-primary: #333;
  $color-text-secondary: #999;
  $color-text-tertiary: #909399;
  $color-bg-light: #f5f7fa;
  $color-bg-lighter: #f2f6fc;
  $color-bg-tag: #f3f3f3;
  $color-border: #dcdfe6;

  // 高亮列样式混入
  @mixin highlight-column($color, $bg-opacity: 0.08) {
    &::before {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      border-left: 1px solid $color;
      border-right: 1px solid $color;
    }

    &.is-leaf::before {
      border-top: 1px solid $color;
      border-radius: 4px 4px 0 0;
    }

    background-color: rgba($color, $bg-opacity) !important;

    .active-header,
    .active-level {
      font-size: 14px;
      color: $color;
    }
  }

  // 底部边框混入
  @mixin bottom-border($color) {
    &::before {
      border-bottom: 1px solid $color;
      border-radius: 0 0 4px 4px;
    }
  }

  .sensitivity-table {
    border: 1px solid $color-border;
    border-radius: 4px;
    overflow: hidden;

    &-header {
      background: $color-bg-lighter;
      border-radius: 4px 4px 0 0;
      padding: 12px 40px;
      font-size: 14px;
      line-height: 1.5;
      color: $color-text-tertiary;
    }

    &-body {
      padding: 20px;
    }
  }

  .risk-sensitivity-table {
    border-radius: 4px;
    overflow: hidden;
    position: relative;
    &::before {
      content: '';
      position: absolute;
      top: 0;
      right: 0;
      bottom: 0;
      left: 0;
      border: 1px solid var(--el-border-color-lighter);
      border-radius: 4px;
      z-index: 2;
    }
  }

  .risk-table {
    width: 100%;

    :deep(.el-table__header-wrapper th) {
      background-color: $color-bg-light;
    }

    .col-header {
      font-weight: 500;
      color: $color-text-primary;
    }

    .col-desc {
      font-size: 12px;
      color: $color-text-secondary;
      line-height: 1.4;
    }

    .score-list {
      display: flex;
      flex-wrap: wrap;
      gap: 8px;
    }

    .score-tag {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      padding: 2px 6px;
      background-color: $color-bg-tag;
      border-radius: 4px;
      font-size: 13px;
      width: 24px;
      height: 24px;
      color: $color-text-primary;
    }

    .risk-level {
      font-size: 14px;
      color: $color-text-primary;
    }

    .active-header,
    .active-level {
      color: $color-primary;
    }

    // 隐藏非高亮列的悬停效果
    :deep(.el-table__row:hover > td, .el-table__row--hover > .el-table__cell) {
      &:not(.highlight-col) {
        background-color: transparent !important;
      }
    }

    // 最后一行底部边框
    :deep(.el-table__body .el-table__row:last-child > .el-table__cell.highlight-col) {
      &[class*='high'] {
        @include bottom-border($color-high);
      }
      &[class*='medium'] {
        @include bottom-border($color-medium);
      }
      &[class*='low'] {
        @include bottom-border($color-low);
      }
    }

    // 高亮列样式
    :deep(.highlight-col) {
      &[class*='high'] {
        @include highlight-column($color-high);
      }
      &[class*='medium'] {
        @include highlight-column($color-medium);
      }
      &[class*='low'] {
        @include highlight-column($color-low);
      }
    }
  }
</style>
