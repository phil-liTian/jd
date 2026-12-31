<script lang="tsx">
import { defineComponent } from 'vue';

export default defineComponent({
	name: 'jdStatus',
	props: {
		title: {
			type: String,
			default: ''
		},
		color: {
			type: String,
			default: '#52C41A'
		},
		fontSize: {
			type: String,
			defalut: '14px'
		},
		url: {
			type: String,
			default: ''
		}
	},
	setup(props, { slots }) {
		const defaultUrl = 'https://i1.mallcoo.cn/sp_mall/852bj59d-af48-4ef3-8e56-7fed47bb1d2b.png'
		return () => {
			return (
				<div class="jd-status">
					{slots.prefix ? slots.prefix() : props.url ? <img class="head-img" src={props.url || defaultUrl}></img> : <div class="round"></div>}
					{slots.text ? slots.text() : <div class="texts"> {props.title} </div>}
				</div>
			);
		};
	}
});
</script>
<style lang="less" scoped>
.jd-status {
	display: flex;
	align-items: center;

	.round {
		width: 8px;
		height: 8px;
		border-radius: 50%;
		background: v-bind(color);
		margin-right: 7px;
	}

	.texts {
		font-size: v-bind(fontSize);
		font-weight: 400;
	}

	.head-img {
		width: 24px;
		height: 24px;
		margin-right: 8px;
		border-radius: 50%;
	}
}
</style>
