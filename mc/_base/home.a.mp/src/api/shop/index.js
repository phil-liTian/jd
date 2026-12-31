import { request } from "@/utils/request";
const root = "/dataMaintenance";
export const migrationMalls = data => request({ url: root + "/shopMigration/malls", data });
export const migrationShops = data => request({ url: root + "/shopMigration/shops", data });
export const previewMigration = data => request({ url: root + "/shopMigration/preview", data });
export const createMigrationTask = data => request({ url: root + "/shopMigration/createTask", data });
export const startMigrationTask = data => request({ url: root + "/start", data });
export const pauseMigrationTask = data => request({ url: root + "/pause", data });
export const getMigrationTask = data => request({ url: root + "/getTask", data });
