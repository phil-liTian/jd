<template>
  <div class="arrow-line" :class="{ 'arrow-line--hasArrow': props.showArrow }">
    <slot></slot>
  </div>
</template>

<script setup lang="ts">
interface Props {
  showArrow: boolean
}
const props = withDefaults(defineProps<Props>(), {
  showArrow: true,
})
</script>

<style lang="scss" scoped>
$line-color: #7389a7;
$line-height: 100px;

.arrow-line {
  position: relative;
  height: $line-height;
  user-select: none;

  &::before {
    content: '';
    position: absolute;
    top: 0;
    left: 50%;
    height: 100%;
    border: 1px solid $line-color;
    transform: translateX(-50%);
    z-index: 0;
  }

  &.arrow-line--hasArrow {
    &::after {
      content: '';
      position: absolute;
      transform: translateX(-50%);
      left: 50%;
      bottom: 0;
      width: 0;
      height: 0;
      border-width: 10px 6px 0;
      border-style: solid;
      border-color: $line-color transparent transparent;
    }
  }
}
</style>
