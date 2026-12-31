import { customV3BaseUrl, customV3Options } from './apiConfig'
import instance from './instance'

export const getDoorConfig = data => instance(`${customV3BaseUrl}/zhaoshang/GetDoorConfig`, data, false, customV3Options)
export const openDoor = data => instance(`${customV3BaseUrl}/zhaoshang/OpenDoor `, data, false, customV3Options)
export const getOpenDoorRecordList = data => instance(`${customV3BaseUrl}/zhaoshang/GetOpenDoorRecordList `, data, false, customV3Options)
export const getDoorPopup = data => instance(`${customV3BaseUrl}/zhaoshang/GetDoorPopup`, data, false, customV3Options)
export const markPopupClicked = data => instance(`${customV3BaseUrl}/zhaoshang/MarkPopupClicked`, data, false, customV3Options)