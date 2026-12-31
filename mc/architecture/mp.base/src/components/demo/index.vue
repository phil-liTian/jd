<!--
 * @Author: phil
 * @Date: 2025-08-19 15:58:53
-->
<template>
	<div class="jd-demo">
		<jd-form :schemas="formSchema"></jd-form>
	</div>
</template>

<script setup>
import { schemas as formSchema } from './form.config';
defineComponent({
	name: 'JdDemo'
});
</script>

<style scoped lang="scss">
.jd-demo {
	width: 100%;
	height: 100%;
}
</style>
