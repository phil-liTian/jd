<!--
 * @Author: phil
 * @Date: 2025-05-20 21:23:26
-->
<template>
	<div>
		<div class="title" :data-name="name">
			<slot name="header"></slot>
		</div>
		<transition name="fade">
			<div v-if="isShow" >
				<slot></slot>
			</div>
		</transition>
	</div>
</template>

<script setup>
import { inject, onMounted, computed } from 'vue';

defineOptions({
	name: 'JtTab'
});

const props = defineProps({
	title: {
		type: String,
		default: ''
	},
	name: {
		type: [String, Number],
		default: ''
	}
});
const activeTabIndex = inject('activeTabIndex');
const tabList = inject('tabList', []);

const name = computed(()=>{
	if(props.name || props.name === 0){
		return props.name
	}
	return tabList.value.findIndex(item => item.title === props.title)
})
// console.log(tabList.value.findIndex(item => item.title === props.title),'fffff')
const isShow = computed(() => {
	return activeTabIndex.value == name.value;
});
const init = () => {
	if (props.name && props.name !== 0) {
		const currentData = tabList.value.find((item) => {
			return item.title === props.title;
		});
		name.value = currentData.name;
	}
};
init();
onMounted(() => {});
</script>

<style lang="less" scoped>
// .fade-enter-active, .fade-leave-active {
//     transition: opacity .2s;
// }
// .fade-enter-from, .fade-leave-to {
//     opacity: 0;
// }
// .fade-enter-to, .fade-leave-from {
//     opacity: 1;
// }
</style>
