import type { IMenuItem } from '@/types';

export interface IOData {
	logo: string;
	changeIndex: number;
	sideChangeMen: IMenuItem[];
	sideMen: IMenuItem[];
	isShowSideChangeMen: boolean;
	activeMenu: string;
	oldActiveMenu: string;
	icons: { [key in IMenuItem['GroupID']]: string };
	keyNum: number;
}
