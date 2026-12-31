/*
 * @Author: phil
 * @Date: 2025-05-15 20:11:41
 */
import { store } from '../index';
import { defineStore } from 'pinia';

export interface WaypointItem {
	lat: number;
	lng: number;
	id: number;
	text: string;
}

interface AppState {
	mallId: string | number;
	wayPoint: WaypointItem[];
	location: { lat?: number; lng?: number };
}

export const useAppStore = defineStore('app', {
	state: (): AppState => ({
		wayPoint: [],
		location: {},
		mallId: '50004'
	}),
	getters: {
		// 途径点
		getWayPoint: (state) => state.wayPoint,
		// 有效途径点
		getValidWayPoint: (state) => {
			return state.wayPoint.filter((v) => v.lat && v.lng);
		},
		// 当前位置
		getLocation: (state) => state.location,
		getMallId: (state) => state.mallId
	},
	actions: {
		setWayPoint(wayPoint: WaypointItem[]) {
			this.wayPoint = wayPoint;
		},

		setLocation(location: { lat: number; lng: number }) {
			this.location = location;
		},

		setMallId(mallId: string | number) {
			this.mallId = mallId;
		}
	}
});

export const useAppStoreWithOut = () => {
	return useAppStore(store);
};
