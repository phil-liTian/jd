/*
 * @Author: phil
 * @Date: 2025-06-11 17:12:43
 */
import { defineComponent, computed } from 'vue';
import WeatherCard from '../../jt-weather-card/index.vue';
import '../style/weatherModal.less';

export const WeatherModal = defineComponent({
	name: 'WeatherModal',
	emits: ['update:visible'],
	props: {
		item: {
			type: Object,
			default: () => ({})
		},
		visible: {
			type: Boolean,
			default: false
		},
		onClose: {
			type: Function,
			default: () => {}
		},
		adCode: {
			type: String,
			default: ''
		}
	},
	setup(props, { emit }) {
		const show = computed({
			get: () => {
				return props.visible;
			},
			set: (val) => {
				emit('update:visible', val);
			}
		});

		const handleClose = () => {
			show.value = false;
		};

		return () =>
			show.value && (
				<div class="weather-modal">
					<img
						onClick={handleClose}
						class="close-img"
						src="https://i1.mallcoo.cn/sp_mall/8606k2e6-3fc6-4ec7-b33c-7f695d5d638b.png"
						alt=""
					/>
					<WeatherCard weather={props.item} adCode={props.adCode} />
				</div>
			);
	}
});
