<template>
  <component
    :is="reportComponent"
    v-if="reportComponent"
    :report="report"
    :candidate-model-name="candidateModelName"
    :field-labels="fieldLabels"
    @browse-badcases="emit('browseBadcases', $event)"
  />
  <el-empty v-else description="暂不支持该评估类型的报告展示" />
</template>

<script setup lang="ts">
  import { computed } from 'vue';
  import type { Component } from 'vue';
  import type { EvaluationReport } from '@/types/evaluation';
  import ExtractionEvaluationReport from './ExtractionEvaluationReport.vue';

  const props = defineProps<{
    report: EvaluationReport;
    candidateModelName: string;
    fieldLabels: Record<number, string>;
  }>();

  const emit = defineEmits<{
    browseBadcases: [fieldCode: number];
  }>();

  const reportComponents: Record<number, Component> = {
    1: ExtractionEvaluationReport,
  };
  const reportComponent = computed(() => reportComponents[props.report.evaluationType]);
</script>
